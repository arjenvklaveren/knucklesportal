namespace KnucklesPortalApi.Core.Components;

public class Component
{
  public required string Id { get; set; }
  public required string Name { get; set; }
  public bool IsImportant { get; set; }
  public DateTime CreatedDate { get; set; }
}
