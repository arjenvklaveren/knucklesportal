namespace KnucklesPortalApi.Core.Components;

public interface IComponentService
{
  Task<IReadOnlyList<Component>> GetComponentsAsync(CancellationToken cancellationToken = default);
}
