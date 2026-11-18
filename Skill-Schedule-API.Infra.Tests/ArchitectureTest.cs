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
        // Arrange
        Types types = Types
            .InAssembly(typeof(ProjectService).Assembly);

        // Act
        bool result = types
            .ShouldNot()
            .HaveDependencyOn("SkillScheduleAPI.Infra")
            .GetResult()
            .IsSuccessful;

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Domain_Should_Not_Have_Code_Dependency_On_Application_Infra_Or_Contracts()
    {
        // Arrange
        Types types = Types
            .InAssembly(typeof(Project).Assembly);

        // Act
        bool result = types
            .ShouldNot()
            .HaveDependencyOnAny(
                "SkillScheduleAPI.Application",
                "SkillScheduleAPI.Infra",
                "SkillScheduleAPI.Contracts")
            .GetResult()
            .IsSuccessful;

        // Assert
        Assert.IsFalse(result);
    }

    [TestMethod]
    public void Contracts_Should_Not_Have_Code_Dependency_On_Application_Domain_Or_Infra()
    {
        // Arrange
        Types types = Types
            .InAssembly(typeof(ProjectDto).Assembly);

        // Act
        bool result = types
            .ShouldNot()
            .HaveDependencyOnAny(
                "SkillScheduleAPI.Application",
                "SkillScheduleAPI.Domain",
                "SkillScheduleAPI.Infra")
            .GetResult()
            .IsSuccessful;

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Infra_Should_Not_Have_Code_Dependency_On_Contracts()
    {
        // Arrange
        Types types = Types
            .InAssembly(typeof(DatabaseContext).Assembly);

        // Act
        bool result = types
            .ShouldNot()
            .HaveDependencyOn("SkillScheduleAPI.Contracts")
            .GetResult()
            .IsSuccessful;

        // Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Application_Project_Should_Not_Reference_Infra_Project()
    {
        // Arrange
        XDocument document = LoadProject("Skill-Schedule-API.Application", "SkillScheduleAPI.Application.csproj");

        // Act
        bool hasInfraReference = HasProjectReference(document, "SkillScheduleAPI.Infra.csproj");

        // Assert
        Assert.IsFalse(hasInfraReference);
    }

    [TestMethod]
    public void Infra_Project_Should_Reference_Application_Project()
    {
        // Arrange
        XDocument document = LoadProject("Skill-Schedule-API.Infra", "SkillScheduleAPI.Infra.csproj");

        // Act
        bool hasApplicationReference = HasProjectReference(document, "SkillScheduleAPI.Application.csproj");

        // Assert
        Assert.IsTrue(hasApplicationReference);
    }

    [TestMethod]
    public void Domain_Project_Should_Not_Reference_Outer_Layer_Projects()
    {
        // Arrange
        XDocument document = LoadProject("Skill-Schedule-API.Domain", "SkillScheduleAPI.Domain.csproj");

        // Act
        bool hasApplicationReference = HasProjectReference(document, "SkillScheduleAPI.Application.csproj");
        bool hasInfraReference = HasProjectReference(document, "SkillScheduleAPI.Infra.csproj");
        bool hasContractReference = HasProjectReference(document, "SkillScheduleAPI.Contract.csproj");

        // Assert
        Assert.IsFalse(hasApplicationReference);
        Assert.IsFalse(hasInfraReference);
        Assert.IsFalse(hasContractReference);
    }

    [TestMethod]
    public void Contracts_Project_Should_Not_Reference_Application_Domain_Or_Infra_Projects()
    {
        // Arrange
        XDocument document = LoadProject("Skill-Schedule-API.Contracts", "SkillScheduleAPI.Contract.csproj");

        // Act
        bool hasApplicationReference = HasProjectReference(document, "SkillScheduleAPI.Application.csproj");
        bool hasDomainReference = HasProjectReference(document, "SkillScheduleAPI.Domain.csproj");
        bool hasInfraReference = HasProjectReference(document, "SkillScheduleAPI.Infra.csproj");

        // Assert
        Assert.IsFalse(hasApplicationReference);
        Assert.IsFalse(hasDomainReference);
        Assert.IsFalse(hasInfraReference);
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
