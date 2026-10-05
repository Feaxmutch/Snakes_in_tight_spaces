using System;
using System.Collections;
using System.Collections.Generic;

namespace Other
{
    public class TwoSidedList<T> : IEnumerable<T>
    {
        private readonly List<T> _positive = new();
        private readonly List<T> _negative = new();

        public T this[int index]
        {
            get
            {
                if (index >= 0)
                {
                    if (index >= _positive.Count) throw new IndexOutOfRangeException();
                    return _positive[index];
                }
                else
                {
                    int negIndex = -index - 1;
                    if (negIndex >= _negative.Count) throw new IndexOutOfRangeException();
                    return _negative[negIndex];
                }
            }
            set
            {
                if (index >= 0)
                {
                    if (index >= _positive.Count) throw new IndexOutOfRangeException();
                    _positive[index] = value;
                }
                else
                {
                    int negIndex = -index - 1;
                    if (negIndex >= _negative.Count) throw new IndexOutOfRangeException();
                    _negative[negIndex] = value;
                }
            }
        }

        public int Count => _positive.Count + _negative.Count;

        public int FirstIndex => _negative.Count > 0 ? -_negative.Count : 0;
        public int LastIndex => _positive.Count > 0 ? _positive.Count - 1 : (_negative.Count > 0 ? -1 : 0);

        public void Add(T item)
        {
            _positive.Add(item);
        }

        public void ReverseAdd(T item)
        {
            _negative.Add(item);
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = _negative.Count - 1; i >= 0; i--)
            {
                yield return _negative[i];
            }
            for (int i = 0; i < _positive.Count; i++)
            {
                yield return _positive[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}