using System.Collections.Generic;

namespace ObjectPoolSystem
{
    public abstract class AGenericPool<T> where T : IPoolable<T>
    {
        private readonly Queue<T> _storedObjects = new();
        private readonly HashSet<T> _usedObjects = new();

        private readonly int _initialSize;
        private readonly int _extentionSize;
        private readonly int _maxSize;

        public AGenericPool(int initialSize,
                            int extentionSize,
                            int maxSize)
        {
            if (initialSize > maxSize)
            {
                maxSize = initialSize;
            }

            _initialSize = initialSize;
            _extentionSize = extentionSize;
            _maxSize = maxSize;
        }

        private int CurrentPoolSize => _storedObjects.Count + _usedObjects.Count;

        public bool TryGetObject(out T poolable)
        {
            if (_storedObjects.TryDequeue(out poolable))
            {
                _usedObjects.Add(poolable);
                return true;
            }

            if (CurrentPoolSize < _maxSize)
            {
                ExtendPoolSize();
                return TryGetObject(out poolable);
            }

            return false;
        }

        protected void Initialize()
        {
            AddObjects(_initialSize);
        }

        private void ReturnObject(T poolable)
        {
            if (_usedObjects.Remove(poolable))
            {
                _storedObjects.Enqueue(poolable);
            }
        }

        private void ExtendPoolSize()
        {
            int availablePoolExtand = _maxSize - CurrentPoolSize;

            if (availablePoolExtand >= _extentionSize)
            {
                AddObjects(_extentionSize);
            }
            else
            {
                AddObjects(availablePoolExtand);
            }
        }

        private void AddObjects(int count)
        {
            for (int i = 0; i < count; i++)
            {
                T instance = CreateObject();
                instance.OnObjectDisabled += ReturnObject;
                _storedObjects.Enqueue(instance);
            }
        }

        protected abstract T CreateObject();
    }
}