using KnucklesPortalApi.Core.Skills.Models;

namespace KnucklesPortalApi.Core.Skills.Interfaces
{
  public interface ISkillsService
  {
    Task<IReadOnlyList<Skill>> GetSkillsAsync(CancellationToken cancellationToken = default);
  }
}