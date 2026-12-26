using System.Text.Json.Serialization;

namespace Bakery.Model.Common;

/// <summary>
/// Базовая сущность предметной области.
/// Каждая сущность имеет уникальный идентификатор и служебные отметки времени.
/// </summary>
public abstract class Entity : IEquatable<Entity>
{
    protected Entity()
    {
    }

    protected Entity(Guid id, DateTime createdAt)
    {
        Id = id;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
    }

    /// <summary>Уникальный идентификатор сущности.</summary>
    [JsonInclude]
    public Guid Id { get; private set; }

    /// <summary>Момент создания сущности (UTC).</summary>
    [JsonInclude]
    public DateTime CreatedAt { get; private set; }

    /// <summary>Момент последнего изменения сущности (UTC).</summary>
    [JsonInclude]
    public DateTime UpdatedAt { get; private set; }

    /// <summary>Фиксирует факт изменения сущности.</summary>
    public void Touch() => UpdatedAt = DateTime.UtcNow;

    public bool Equals(Entity? other) => other is not null && Id == other.Id;

    public override bool Equals(object? obj) => Equals(obj as Entity);

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(Entity? left, Entity? right) => Equals(left, right);

    public static bool operator !=(Entity? left, Entity? right) => !Equals(left, right);
}
