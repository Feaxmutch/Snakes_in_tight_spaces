using System;
using System.Collections;
using System.Collections.Generic;

namespace Other
{
    public class TwoSidedList2d<T> : IEnumerable<T>
    {
        private readonly List2d<T> _items;
        private Vector2Int _offset;

        public TwoSidedList2d() : this(Vector2Int.Zero)
        {
        }

        public TwoSidedList2d(Vector2Int initialCapacity)
        {
            _items = new List2d<T>(initialCapacity);
            _offset = Vector2Int.Zero;
        }

        public Vector2Int Offset => _offset;

        public Vector2Int MinIndex => new Vector2Int(-_offset.X, -_offset.Y);

        public Vector2Int MaxIndex => new Vector2Int(_items.Count.X - _offset.X - 1 , _items.Count.Y - _offset.Y - 1);

        public Vector2Int Count => _items.Count;

        public T this[Vector2Int index]
        {
            get
            {
                Vector2Int internalIndex = ToInternalIndex(index);
                return _items[internalIndex];
            }
            set
            {
                Vector2Int internalIndex = ToInternalIndex(index);
                _items[internalIndex] = value;
            }
        }

        private Vector2Int ToInternalIndex(Vector2Int externalIndex)
        {
            Vector2Int internalIndex = externalIndex + _offset;
            bool xInRange = internalIndex.X.IsInRange(0, _items.Count.X - 1);
            bool yInRange = internalIndex.Y.IsInRange(0, _items.Count.Y - 1);

            if ((xInRange && yInRange) == false)
            {
                throw new IndexOutOfRangeException($"Индекс {externalIndex.X}, {externalIndex.Y} находится за пределами допустимого диапазона двухстороннего списка.");
            }
            
            return internalIndex;
        }

        public void ExpandPositive(Vector2Int delta)
        {
            if (delta.X < 0 || delta.Y < 0)
                throw new ArgumentOutOfRangeException(nameof(delta), "Значения расширения должны быть не отрицательными.");

            _items.Expand(delta);
        }
        public void ExpandNegative(Vector2Int delta)
        {
            if (delta.X < 0 || delta.Y < 0)
                throw new ArgumentOutOfRangeException(nameof(delta), "Значения расширения должны быть не отрицательными.");

            if (delta == Vector2Int.Zero) return;

            Vector2Int oldCount = _items.Count;
            Vector2Int newCount = oldCount + delta;

            _items.Resize(newCount);

            for (int x = newCount.X - 1; x >= 0; x--)
            {
                for (int y = newCount.Y - 1; y >= 0; y--)
                {
                    int prevX = x - delta.X;
                    int prevY = y - delta.Y;

                    if (prevX >= 0 && prevY >= 0 && prevX < oldCount.X && prevY < oldCount.Y)
                    {
                        _items[new Vector2Int(x, y)] = _items[new Vector2Int(prevX, prevY)];
                    }
                    else
                    {
                        _items[new Vector2Int(x, y)] = default!;
                    }
                }
            }

            _offset += delta;
        }

        public bool IsInRange(Vector2Int index)
        {
            Vector2Int min = MinIndex;
            Vector2Int max = MaxIndex;

            return index.X >= min.X && index.X < max.X &&
                   index.Y >= min.Y && index.Y < max.Y;
        }

        public void EnsureIndexInRange(Vector2Int index)
        {
            Vector2Int negExpand = Vector2Int.Zero;
            Vector2Int posExpand = Vector2Int.Zero;

            Vector2Int min = MinIndex;
            Vector2Int max = MaxIndex;

            if (index.X < min.X)
            {
                negExpand = new Vector2Int(min.X - index.X, negExpand.Y);
            }
            else if (index.X >= max.X)
            {
                posExpand = new Vector2Int(index.X - max.X, posExpand.Y);
            }

            if (index.Y < min.Y)
            {
                negExpand = new Vector2Int(negExpand.X, min.Y - index.Y);
            }
            else if (index.Y >= max.Y)
            {
                posExpand = new Vector2Int(posExpand.X, index.Y - max.Y);
            }

            if (negExpand != Vector2Int.Zero)
            {
                ExpandNegative(negExpand);
            }

            if (posExpand != Vector2Int.Zero)
            {
                ExpandPositive(posExpand);
            }
        }

        public Vector2Int IndexOf(T item)
        {
            if (TryFindIndexOf(item, out Vector2Int index))
            {
                return index;
            }

            throw new InvalidOperationException("Элемент не найден в двухстороннем списке.");
        }

        public bool TryFindIndexOf(T item, out Vector2Int externalIndex)
        {
            Vector2Int internalIndex = _items.IndexOf(item);
            if (internalIndex.X != -1 && internalIndex.Y != -1)
            {
                externalIndex = internalIndex - _offset;
                return true;
            }

            externalIndex = new Vector2Int(-1, -1);
            return false;
        }

        public List2d<T> GetAll()
        {
            return new List2d<T>(_items);
        }

        public bool Contains(T item)
        {
            return _items.Contains(item);
        }

        public void Clear()
        {
            _items.Clear();
            _offset = Vector2Int.Zero;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}