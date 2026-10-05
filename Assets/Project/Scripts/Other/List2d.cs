using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Other
{
    public class List2d<T> : IEnumerable<T>
    {
        private T[,] _items;

        public List2d() : this(new Vector2Int(20, 20)) { }

        public List2d(Vector2Int capacity)
        {
            if (capacity.X < 0 || capacity.Y < 0) throw new ArgumentOutOfRangeException(nameof(capacity));

            _items = new T[capacity.X, capacity.Y];
            Count = Vector2Int.Zero;
        }

        public List2d(List2d<T> list) : this(list.Capacity)
        {
            Expand(list.Count);

            for (int y = 0; y < list.Count.Y; y++)
            {
                for (int x = 0; x < list.Count.X; x++)
                {
                    Vector2Int index = new(x, y);
                    this[index] = list[index];
                }
            }
        }

        public Vector2Int Count { get; private set; }

        public Vector2Int Capacity => new Vector2Int(_items.GetLength(0), _items.GetLength(1));

        public T this[Vector2Int index]
        {
            get
            {
                if (!IsValidIndex(index)) throw new IndexOutOfRangeException();
                return _items[index.X, index.Y];
            }
            set
            {
                if (!IsValidIndex(index)) throw new IndexOutOfRangeException();
                _items[index.X, index.Y] = value;
            }
        }

        private bool IsValidIndex(Vector2Int index)
        {
            return index.X >= 0 && index.X < Count.X &&
                   index.Y >= 0 && index.Y < Count.Y;
        }

        public void Resize(Vector2Int newCount)
        {
            if (newCount.X < 0 || newCount.Y < 0)
                throw new ArgumentOutOfRangeException(nameof(newCount));

            EnsureCapacity(newCount);

            if (newCount.X < Count.X || newCount.Y < Count.Y)
            {
                for (int x = 0; x < _items.GetLength(0); x++)
                {
                    for (int y = 0; y < _items.GetLength(1); y++)
                    {
                        if (x >= newCount.X || y >= newCount.Y)
                        {
                            _items[x, y] = default!;
                        }
                    }
                }
            }

            Count = newCount;
        }

        public void Expand(Vector2Int delta)
        {
            if (delta.X < 0 || delta.Y < 0)
                throw new ArgumentOutOfRangeException(nameof(delta), "Дельта расширения не может содержать отрицательные компоненты.");

            Resize(new Vector2Int(Count.X + delta.X, Count.Y + delta.Y));
        }

        public void Clear()
        {
            if (default(T) == null)
            {
                Array.Clear(_items, 0, _items.Length);
            }
            
            Count = Vector2Int.Zero;
        }

        public bool Contains(T item)
        {
            return IndexOf(item) != new Vector2Int(-1, -1);
        }

        public Vector2Int IndexOf(T item)
        {
            var comparer = EqualityComparer<T>.Default;

            for (int x = 0; x < Count.X; x++)
            {
                for (int y = 0; y < Count.Y; y++)
                {
                    if (comparer.Equals(_items[x, y], item))
                    {
                        return new Vector2Int(x, y);
                    }
                }
            }

            return new Vector2Int(-1, -1);
        }

        private void EnsureCapacity(Vector2Int minCapacity)
        {
            int newCapX = _items.GetLength(0);
            int newCapY = _items.GetLength(1);

            bool needResize = false;

            if (newCapX < minCapacity.X)
            {
                newCapX = minCapacity.X;
                needResize = true;
            }

            if (newCapY < minCapacity.Y)
            {
                newCapY = minCapacity.Y;
                needResize = true;
            }

            if (needResize)
            {
                T[,] newItems = new T[newCapX, newCapY];
                for (int x = 0; x < Count.X; x++)
                {
                    for (int y = 0; y < Count.Y; y++)
                    {
                        newItems[x, y] = _items[x, y];
                    }
                }

                _items = newItems;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int x = 0; x < Count.X; x++)
            {
                for (int y = 0; y < Count.Y; y++)
                {
                    yield return _items[x, y];
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}