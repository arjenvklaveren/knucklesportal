namespace KnucklesPortalApi.Core.Components;

public interface IComponentRepository
{
  Task<IReadOnlyList<Component>> GetComponentsAsync(CancellationToken cancellationToken = default);
}
