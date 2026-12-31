using System;
using System.Collections.Generic;
using System.Text;

namespace ConcurrentInventory.Domain.Common
{
    public abstract class Entity<TId> : IEquatable<Entity<TId>> where TId : notnull
    {
        public TId Id { get; }

        protected Entity(TId id)
        {
            ArgumentNullException.ThrowIfNull(id);

            Id = id;
        }

        public bool Equals(Entity<TId>? other)
        {
            if (ReferenceEquals(this, other))
                return true;

            if (other is null || other.GetType() != GetType())
                return false;

            return EqualityComparer<TId>.Default.Equals(Id, other.Id);
        }

        public override bool Equals(object? obj)
        {
            return obj is Entity<TId> other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(GetType(), Id);
        }
    }
}
