using KnucklesPortalApi.Core.Skills.Interfaces;
using KnucklesPortalApi.Core.Skills.Models;
using KnucklesPortalApi.Core.Skills.Services;
using Moq;

namespace KnucklesPortalApi.Tests.UnitTests.Skills;

public class SkillsServiceTests
{
  [Fact]
  public async Task GetSkillsAsync_ReturnsSkillsFromRepository()
  {
    var expectedSkills = new List<Skill>
    {
      new()
      {
        Id = "csharp",
        Name = "C#",
        Source = "test",
        Description = "Builds APIs with .NET",
        Owner = "backend",
      },
    };
    var repository = new Mock<ISkillsRepository>();
    repository
      .Setup(x => x.GetSkillsAsync(It.IsAny<CancellationToken>()))
      .ReturnsAsync(expectedSkills);
    var service = new SkillsService(repository.Object);

    var skills = await service.GetSkillsAsync();

    Assert.Same(expectedSkills, skills);
    repository.Verify(x => x.GetSkillsAsync(It.IsAny<CancellationToken>()), Times.Once);
  }
}
