using KnucklesPortalApi.Core.Skills.Interfaces;
using KnucklesPortalApi.Core.Skills.Models;

namespace KnucklesPortalApi.Main.Endpoints;

public class SkillsEndpoints : IEndpoint
{
  public void MapEndpoints(IEndpointRouteBuilder endpoints)
  {
    var skillsEndpoints = endpoints.MapGroup("skills");

    skillsEndpoints.MapGet("", GetSkillsAsync)
      .WithName("Get all skills")
      .WithDescription("Get all skills");
  }

  private static async Task<IReadOnlyList<Skill>> GetSkillsAsync(
    ISkillsService skillsService,
    CancellationToken cancellationToken
  )
  {
    return await skillsService.GetSkillsAsync(cancellationToken);
  }
}
