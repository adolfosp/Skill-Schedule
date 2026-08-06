using System.Xml.Linq;
using NetArchTest.Rules;
using SkillScheduleAPI.Application.Projects.Services;
using SkillScheduleAPI.Contracts;
using SkillScheduleAPI.Domain;
using SkillScheduleAPI.Infra.Contexts;


namespace SkillScheduleAPI.Infra.Tests;

[TestClass]
public sealed class ArchitectureTest
{
    [TestMethod]
    public void Application_Should_Not_Have_Code_Dependency_On_Infra()
    {
        bool result = Types
            .InAssembly(typeof(ProjectService).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Skill_Schedule_API.Infra")
            .GetResult()
            .IsSuccessful;

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Domain_Should_Not_Have_Code_Dependency_On_Application_Infra_Or_Contracts()
    {
        bool result = Types
            .InAssembly(typeof(Project).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "SkillScheduleAPI.Application",
                "SkillScheduleAPI.Infra",
                "SkillScheduleAPI.Contracts")
            .GetResult()
            .IsSuccessful;

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Contracts_Should_Not_Have_Code_Dependency_On_Application_Domain_Or_Infra()
    {
        bool result = Types
            .InAssembly(typeof(ProjectDto).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(
                "SkillScheduleAPI.Application",
                "SkillScheduleAPI.Domain",
                "SkillScheduleAPI.Infra")
            .GetResult()
            .IsSuccessful;

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Infra_Should_Not_Have_Code_Dependency_On_Contracts()
    {
        bool result = Types
            .InAssembly(typeof(DatabaseContext).Assembly)
            .ShouldNot()
            .HaveDependencyOn("SkillScheduleAPI.Contracts")
            .GetResult()
            .IsSuccessful;

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Application_Project_Should_Not_Reference_Infra_Project()
    {
        XDocument document = LoadProject("Skill-Schedule-API.Application", "Skill-Schedule-API.Application.csproj");

        Assert.IsFalse(HasProjectReference(document, "Skill-Schedule-API.Infra.csproj"));
    }

    [TestMethod]
    public void Infra_Project_Should_Reference_Application_Project()
    {
        XDocument document = LoadProject("Skill-Schedule-API.Infra", "Skill-Schedule-API.Infra.csproj");

        Assert.IsTrue(HasProjectReference(document, "Skill-Schedule-API.Application.csproj"));
    }

    [TestMethod]
    public void Domain_Project_Should_Not_Reference_Outer_Layer_Projects()
    {
        XDocument document = LoadProject("Skill-Schedule-API.Domain", "Skill-Schedule-API.Domain.csproj");

        Assert.IsFalse(HasProjectReference(document, "Skill-Schedule-API.Application.csproj"));
        Assert.IsFalse(HasProjectReference(document, "Skill-Schedule-API.Infra.csproj"));
        Assert.IsFalse(HasProjectReference(document, "Skill-Schedule-API.Contract.csproj"));
    }

    [TestMethod]
    public void Contracts_Project_Should_Not_Reference_Application_Domain_Or_Infra_Projects()
    {
        XDocument document = LoadProject("Skill-Schedule-API.Contracts", "Skill-Schedule-API.Contract.csproj");

        Assert.IsFalse(HasProjectReference(document, "Skill-Schedule-API.Application.csproj"));
        Assert.IsFalse(HasProjectReference(document, "Skill-Schedule-API.Domain.csproj"));
        Assert.IsFalse(HasProjectReference(document, "Skill-Schedule-API.Infra.csproj"));
    }

    private static XDocument LoadProject(string projectFolder, string projectFileName)
    {
        string projectPath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                projectFolder,
                projectFileName));

        return XDocument.Load(projectPath);
    }

    private static bool HasProjectReference(XDocument document, string projectFileName)
        => document
            .Descendants("ProjectReference")
            .Any(reference =>
                reference.Attribute("Include")?.Value.Contains(
                    projectFileName,
                    StringComparison.OrdinalIgnoreCase) == true);
}
