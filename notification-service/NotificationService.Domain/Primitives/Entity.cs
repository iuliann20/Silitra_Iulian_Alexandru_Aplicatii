namespace NotificationService.Domain.Primitives;

public abstract class Entity : IEquatable<Entity>
{
    protected Entity(Guid id) => Id = id;
    protected Entity() { }
    public Guid Id { get; private init; }

    public static bool operator ==(Entity? a, Entity? b) =>
        a is not null && b is not null && a.Equals(b);
    public static bool operator !=(Entity? a, Entity? b) => !(a == b);

    public bool Equals(Entity? other) =>
        other is not null && other.GetType() == GetType() && other.Id == Id;

    public override bool Equals(object? obj) => obj is Entity e && Equals(e);
    public override int GetHashCode() => Id.GetHashCode() * 41;
}