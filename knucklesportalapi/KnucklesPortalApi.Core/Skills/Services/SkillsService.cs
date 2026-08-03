using KnucklesPortalApi.Core.Skills.Interfaces;
using KnucklesPortalApi.Core.Skills.Models;

namespace KnucklesPortalApi.Core.Skills.Services;

public class SkillsService(ISkillsRepository skillsRepository) : ISkillsService
{
  public async Task<IReadOnlyList<Skill>> GetSkillsAsync(CancellationToken cancellationToken = default)
  {
    return await skillsRepository.GetSkillsAsync(cancellationToken);
  }
}
