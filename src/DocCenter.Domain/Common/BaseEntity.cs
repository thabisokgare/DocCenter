namespace DocCenter.Domain.Common;

/// <summary>Base type for all aggregate roots / entities. Gives every entity a stable identity.</summary>
public abstract class BaseEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
}
