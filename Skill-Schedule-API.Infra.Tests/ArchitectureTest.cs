using NetArchTest.Rules;
using Skill_Schedule_API.Infra.Contexts;
using System.Xml.Linq;
using Xunit.Sdk;

namespace Skill_Schedule_API.Infra.Tests;

[TestClass]
public sealed class ArchitectureTest
{
    [TestMethod]
    public void Infra_Should_Not_Have_Code_Dependency_On_Application()
    {
        //Arrange & Act
        bool result = Types
            .InAssembly(typeof(DatabaseContext).Assembly)
            .ShouldNot()
            .HaveDependencyOn("Skill_Schedule_API.Application")
            .GetResult()
            .IsSuccessful;

        //Assert
        Assert.IsTrue(result);
    }

    [TestMethod]
    public void Infra_Project_Should_Not_Reference_Application_Project()
    {
        //Arrange
        string projectPath = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "..",
                "..",
                "..",
                "..",
                "Skill-Schedule-API.Infra",
                "Skill-Schedule-API.Infra.csproj"));

        XDocument document = XDocument.Load(projectPath);

        //Act
        bool hasApplicationProjectReference = document
            .Descendants("ProjectReference")
            .Any(reference =>
                reference.Attribute("Include")?.Value.Contains(
                    "Skill-Schedule-API.Application.csproj",
                    StringComparison.OrdinalIgnoreCase) == true);

        //Assert
        Assert.IsFalse(hasApplicationProjectReference);
    }
}
