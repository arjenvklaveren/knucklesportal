namespace KnucklesPortalApi.Core.Components;

public sealed class ComponentService(IComponentRepository componentRepository) : IComponentService
{
  public Task<IReadOnlyList<Component>> GetComponentsAsync(CancellationToken cancellationToken = default) =>
      componentRepository.GetComponentsAsync(cancellationToken);
}
