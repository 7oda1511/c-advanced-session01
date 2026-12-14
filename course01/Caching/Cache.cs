using System;
using System.Collections.Generic;

namespace course01.Caching
{
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private sealed class CacheEntry
        {
            public TValue Value { get; }
            public DateTime? ExpiresAt { get; }

            public CacheEntry(TValue value, TimeSpan? ttl)
            {
                Value = value;
                ExpiresAt = ttl.HasValue ? DateTime.UtcNow.Add(ttl.Value) : null;
            }

            public bool IsExpired => ExpiresAt.HasValue && DateTime.UtcNow >= ExpiresAt.Value;
        }

        private readonly Dictionary<TKey, CacheEntry> _entries = new();

        public void Add(TKey key, TValue value, TimeSpan? ttl = null)
        {
            _entries[key] = new CacheEntry(value, ttl);
        }

        public bool Contains(TKey key)
        {
            if (!_entries.TryGetValue(key, out var entry))
                return false;

            if (entry.IsExpired)
            {
                _entries.Remove(key);
                return false;
            }

            return true;
        }

        public TValue? Get(TKey key)
        {
            if (Contains(key) && _entries.TryGetValue(key, out var entry))
                return entry.Value;

            return default;
        }

        public bool Remove(TKey key) => _entries.Remove(key);
    }
}