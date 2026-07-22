using FlashSale.Application.Common.Interfaces;
using FlashSale.Domain.Entities;
using Xunit;

namespace FlashSale.Tests;

public class ArchitectureTests
{
    [Fact]
    public void DomainLayer_ShouldNotDependOn_OuterLayers()
    {
        // Arrange
        var domainAssembly = typeof(Product).Assembly;
        
        // Act & Assert
        var referencedAssemblies = domainAssembly.GetReferencedAssemblies();
        
        Assert.DoesNotContain(referencedAssemblies, a => a.Name != null && a.Name.Contains("Application"));
        Assert.DoesNotContain(referencedAssemblies, a => a.Name != null && a.Name.Contains("Infrastructure"));
        Assert.DoesNotContain(referencedAssemblies, a => a.Name != null && a.Name.Contains("Api"));
    }

    [Fact]
    public void ApplicationLayer_ShouldNotDependOn_InfrastructureOrApi()
    {
        // Arrange
        var applicationAssembly = typeof(IApplicationDbContext).Assembly;
        
        // Act & Assert
        var referencedAssemblies = applicationAssembly.GetReferencedAssemblies();
        
        Assert.DoesNotContain(referencedAssemblies, a => a.Name != null && a.Name.Contains("Infrastructure"));
        Assert.DoesNotContain(referencedAssemblies, a => a.Name != null && a.Name.Contains("Api"));
    }
}
