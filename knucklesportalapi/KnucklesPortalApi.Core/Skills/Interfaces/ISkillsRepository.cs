using KnucklesPortalApi.Core.Skills.Models;

namespace KnucklesPortalApi.Core.Skills.Interfaces
{
  public interface ISkillsRepository
  {
    Task<IReadOnlyList<Skill>> GetSkillsAsync(CancellationToken cancellationToken = default);
  }
}