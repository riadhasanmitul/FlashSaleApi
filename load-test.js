import http from 'k6/http';
import { check, sleep } from 'k6';
import { Trend, Counter } from 'k6/metrics';

// Custom k6 Metric Counters
const successfulOrders = new Counter('successful_orders_created');
const rateLimitedRequests = new Counter('rate_limited_429');
const soldOutRequests = new Counter('sold_out_400');
const cacheReadLatency = new Trend('active_sales_cache_latency');

export const options = {
  stages: [
    { duration: '10s', target: 20 }, // Stage 1: Warmup & Active Sale Reads (20 VUs)
    { duration: '15s', target: 50 }, // Stage 2: Flash Sale Launch Traffic Spike! (50 VUs)
    { duration: '5s', target: 0 },  // Stage 3: Ramp Down
  ],
  thresholds: {
    http_req_duration: ['p(95)<500'], // 95% of requests must complete in under 500ms
    http_req_failed: ['rate<0.05'],   // Less than 5% unhandled HTTP errors allowed
  },
};

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5000';

export function setup() {
  // Setup Stage: Create/Register test user and fetch JWT token
  const userPayload = JSON.stringify({
    email: `loadtest_${Date.now()}@example.com`,
    password: 'Password123!',
  });

  const params = {
    headers: { 'Content-Type': 'application/json' },
  };

  // 1. Register test user
  http.post(`${BASE_URL}/api/v1/auth/register`, userPayload, params);

  // 2. Login to obtain JWT Bearer Token
  const loginRes = http.post(`${BASE_URL}/api/v1/auth/login`, userPayload, params);
  
  if (loginRes.status === 200) {
    const body = JSON.parse(loginRes.body);
    return { token: body.token };
  }

  return { token: null };
}

export default function (data) {
  const authHeaders = {
    headers: {
      'Content-Type': 'application/json',
      'Authorization': `Bearer ${data.token}`,
    },
  };

  // ---------------------------------------------------------------------------
  // STEP 1: High-Volume Active Flash Sale Reads (Redis Cache-Aside Benchmark)
  // ---------------------------------------------------------------------------
  const cacheStart = Date.now();
  const activeSalesRes = http.get(`${BASE_URL}/api/v1/flashsales/active`, authHeaders);
  cacheReadLatency.add(Date.now() - cacheStart);

  check(activeSalesRes, {
    'Active sales query returned 200 OK': (r) => r.status === 200,
  });

  let flashSaleItemId = null;
  if (activeSalesRes.status === 200) {
    try {
      const items = JSON.parse(activeSalesRes.body);
      if (items && items.length > 0) {
        flashSaleItemId = items[0].id;
      }
    } catch (e) {
      // Ignore JSON parse errors on empty arrays
    }
  }

  // Small delay between read and purchase action
  sleep(0.1);

  // ---------------------------------------------------------------------------
  // STEP 2: Flash Sale Order Purchase Spike (Idempotency & Concurrency Check)
  // ---------------------------------------------------------------------------
  if (flashSaleItemId) {
    const idempotencyKey = `k6_req_${__VU}_${__ITER}_${Date.now()}`;

    const purchaseHeaders = {
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${data.token}`,
        'Idempotency-Key': idempotencyKey,
      },
    };

    const purchasePayload = JSON.stringify({
      flashSaleItemId: flashSaleItemId,
      quantity: 1,
      idempotencyKey: idempotencyKey,
    });

    const orderRes = http.post(`${BASE_URL}/api/v1/orders`, purchasePayload, purchaseHeaders);

    // Track response metrics
    if (orderRes.status === 201 || orderRes.status === 200) {
      successfulOrders.add(1);
    } else if (orderRes.status === 429) {
      rateLimitedRequests.add(1);
    } else if (orderRes.status === 400) {
      soldOutRequests.add(1);
    }

    check(orderRes, {
      'Purchase handled cleanly (201/200, 429 Rate Limited, or 400 Sold Out)': (r) =>
        r.status === 201 || r.status === 200 || r.status === 429 || r.status === 400,
    });
  }

  sleep(0.5);
}
