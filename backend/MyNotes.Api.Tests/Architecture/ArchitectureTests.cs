using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using MyNotes.Api.Controllers;
using MyNotes.Api.Data.Repositories;
using NetArchTest.Rules;
using Xunit;

namespace MyNotes.Api.Tests.Architecture;

/// <summary>
/// Architecture tests: enforce the boundaries between API layers.
/// When a test fails, the message lists the types that break the rule.
/// </summary>
public class ArchitectureTests
{
    private static readonly Assembly ApiAssembly = typeof(NotesController).Assembly;

    private const string DomainNs = "MyNotes.Api.Domain";
    private const string ContractsNs = "MyNotes.Api.Contracts";
    private const string DataNs = "MyNotes.Api.Data";
    private const string ControllersNs = "MyNotes.Api.Controllers";

    private const string EfCore = "Microsoft.EntityFrameworkCore";
    private const string AspNetCore = "Microsoft.AspNetCore";

    // ---------- Layer boundaries ----------

    [Fact]
    public void Domain_ShouldNotDependOn_AnyOtherLayerOrFramework()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(DomainNs)
            .ShouldNot().HaveDependencyOnAny(ContractsNs, DataNs, ControllersNs, EfCore, AspNetCore)
            .GetResult();

        AssertSuccess(result, "Domain must not depend on other layers, EF Core or ASP.NET Core.");
    }

    [Fact]
    public void Contracts_ShouldNotDependOn_DataOrControllersOrEfCore()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(ContractsNs)
            .ShouldNot().HaveDependencyOnAny(DataNs, ControllersNs, EfCore)
            .GetResult();

        AssertSuccess(result, "Contracts (DTOs) must not depend on the data layer or controllers.");
    }

    [Fact]
    public void Data_ShouldNotDependOn_ControllersOrContracts()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(DataNs)
            .ShouldNot().HaveDependencyOnAny(ControllersNs, ContractsNs, AspNetCore)
            .GetResult();

        AssertSuccess(result, "Data layer must not depend on the HTTP layer (controllers, DTOs, ASP.NET Core).");
    }

    [Fact]
    public void Controllers_ShouldNotUse_DbContextOrEfCoreDirectly()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(ControllersNs)
            .ShouldNot().HaveDependencyOnAny(EfCore, $"{DataNs}.NotesDbContext")
            .GetResult();

        AssertSuccess(result, "Controllers must use repositories, not DbContext / EF Core.");
    }

    [Fact]
    public void Controllers_ShouldDependOn_RepositoryInterfaces_NotImplementations()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(ControllersNs)
            .ShouldNot().HaveDependencyOn(typeof(NoteRepository).FullName!)
            .GetResult();

        AssertSuccess(result, "Controllers must inject INoteRepository, not a concrete implementation.");
    }

    // ---------- Conventions ----------

    [Fact]
    public void ApiControllers_ShouldHaveControllerSuffix_AndLiveInControllersNamespace()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().Inherit(typeof(ControllerBase))
            .Should().HaveNameEndingWith("Controller")
            .And().ResideInNamespace(ControllersNs)
            .GetResult();

        AssertSuccess(result, "Controllers must end with 'Controller' and live in the Controllers namespace.");
    }

    [Fact]
    public void RepositoryImplementations_ShouldHaveRepositorySuffix()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ImplementInterface(typeof(INoteRepository))
            .Should().HaveNameEndingWith("Repository")
            .GetResult();

        AssertSuccess(result, "Repository implementations must end with 'Repository'.");
    }

    [Fact]
    public void Interfaces_ShouldStartWithI()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().AreInterfaces()
            .Should().HaveNameStartingWith("I")
            .GetResult();

        AssertSuccess(result, "Interface names must start with 'I'.");
    }

    private static void AssertSuccess(TestResult result, string rule)
    {
        var failing = result.FailingTypeNames ?? [];
        Assert.True(result.IsSuccessful,
            $"{rule}\nFailing types:\n - {string.Join("\n - ", failing)}");
    }
}
