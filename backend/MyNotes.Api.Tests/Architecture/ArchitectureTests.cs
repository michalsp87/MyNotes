using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using MyNotes.Api.Controllers;
using MyNotes.Api.Data.Repositories;
using NetArchTest.Rules;
using Xunit;

namespace MyNotes.Api.Tests.Architecture;

/// <summary>
/// Testy architektury: pilnują granic między warstwami API.
/// Jeśli któryś test nie przechodzi, komunikat zawiera listę typów łamiących regułę.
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

    // ---------- Granice warstw ----------

    [Fact]
    public void Domain_ShouldNotDependOn_AnyOtherLayerOrFramework()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(DomainNs)
            .ShouldNot().HaveDependencyOnAny(ContractsNs, DataNs, ControllersNs, EfCore, AspNetCore)
            .GetResult();

        AssertSuccess(result, "Domena musi być niezależna od pozostałych warstw, EF Core i ASP.NET Core.");
    }

    [Fact]
    public void Contracts_ShouldNotDependOn_DataOrControllersOrEfCore()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(ContractsNs)
            .ShouldNot().HaveDependencyOnAny(DataNs, ControllersNs, EfCore)
            .GetResult();

        AssertSuccess(result, "DTO (Contracts) nie mogą znać warstwy danych ani kontrolerów.");
    }

    [Fact]
    public void Data_ShouldNotDependOn_ControllersOrContracts()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(DataNs)
            .ShouldNot().HaveDependencyOnAny(ControllersNs, ContractsNs, AspNetCore)
            .GetResult();

        AssertSuccess(result, "Warstwa danych nie może zależeć od warstwy HTTP (kontrolery, DTO, ASP.NET Core).");
    }

    [Fact]
    public void Controllers_ShouldNotUse_DbContextOrEfCoreDirectly()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(ControllersNs)
            .ShouldNot().HaveDependencyOnAny(EfCore, $"{DataNs}.NotesDbContext")
            .GetResult();

        AssertSuccess(result, "Kontrolery mają korzystać z repozytoriów, nie z DbContext / EF Core.");
    }

    [Fact]
    public void Controllers_ShouldDependOn_RepositoryInterfaces_NotImplementations()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ResideInNamespace(ControllersNs)
            .ShouldNot().HaveDependencyOn(typeof(NoteRepository).FullName!)
            .GetResult();

        AssertSuccess(result, "Kontrolery mają wstrzykiwać INoteRepository, a nie konkretną implementację.");
    }

    // ---------- Konwencje ----------

    [Fact]
    public void ApiControllers_ShouldHaveControllerSuffix_AndLiveInControllersNamespace()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().Inherit(typeof(ControllerBase))
            .Should().HaveNameEndingWith("Controller")
            .And().ResideInNamespace(ControllersNs)
            .GetResult();

        AssertSuccess(result, "Kontrolery muszą mieć sufiks 'Controller' i leżeć w namespace Controllers.");
    }

    [Fact]
    public void RepositoryImplementations_ShouldHaveRepositorySuffix()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().ImplementInterface(typeof(INoteRepository))
            .Should().HaveNameEndingWith("Repository")
            .GetResult();

        AssertSuccess(result, "Implementacje repozytoriów muszą mieć sufiks 'Repository'.");
    }

    [Fact]
    public void Interfaces_ShouldStartWithI()
    {
        var result = Types.InAssembly(ApiAssembly)
            .That().AreInterfaces()
            .Should().HaveNameStartingWith("I")
            .GetResult();

        AssertSuccess(result, "Nazwy interfejsów muszą zaczynać się od 'I'.");
    }

    private static void AssertSuccess(TestResult result, string rule)
    {
        var failing = result.FailingTypeNames ?? [];
        Assert.True(result.IsSuccessful,
            $"{rule}\nTypy łamiące regułę:\n - {string.Join("\n - ", failing)}");
    }
}
