using System;
using System.Collections.Generic;
using Other;
using System.Linq;

namespace Model
{
    public class Grid : IGrid
    {
        private TwoSidedList2d<List<GridObject>> _objects;

        public event Action ObjectRemoved;
        
        public void Initialize(Array2d<GridObject> objects)
        {
            _objects = new(new Vector2Int(objects.LengthX, objects.LengthY));
            _objects.EnsureIndexInRange(new(objects.LengthX - 1, objects.LengthY - 1));

            for (int x = 0; x < objects.LengthX; x++)
            {
                for (int y = 0; y < objects.LengthY; y++)
                {
                    Vector2Int position = new(x, y);
                    _objects[position] = new();

                    if (objects[x, y] != null)
                    {
                        _objects[position].Add(objects[x, y]);
                        InitObject(objects[x, y]);
                    }
                }
            }
        }

        public void StartObjects()
        {
            for (int x = 0; x <= _objects.MaxIndex.X; x++)
            {
                for (int y = 0; y <= _objects.MaxIndex.Y; y++)
                {
                    Vector2Int position = new(x, y);

                    for (int z = 0; z < _objects[position].Count; z++)
                    {
                        _objects[position][z]?.OnStart();
                    }
                }
            }
        }

        public bool CanBePlaced(GridObject gridObject, Vector2Int position)
        {
            if (_objects.IsInRange(position) == false)
            {
                _objects.EnsureIndexInRange(position);
                FillNulls();
            }

            bool containsSolid = _objects[position].Any(obj => obj.IsSolid);
            return (gridObject.IsSolid && containsSolid) == false;
        }

        public bool ContainsObject(GridObject gridObject)
        {
            List<GridObject>[] cells = _objects.GetAll().Where(cell => cell.Contains(gridObject)).ToArray();
            return cells.Length > 0;
        }

        public void PlaceObject(GridObject gridObject, Vector2Int position)
        {
            if (ContainsObject(gridObject))
            {
                return;
            }

            if (CanBePlaced(gridObject, position))
            {
                _objects[position].Add(gridObject);
                gridObject.OnStart();
                gridObject.PositionChanging += MoveObject;
            }
        }

        public void RemoveObject(GridObject gridObject)
        {
            if (ContainsObject(gridObject))
            {
                Vector2Int index = GetObjectPosition(gridObject);
                gridObject.PositionChanging -= MoveObject;
                _objects[index].Remove(gridObject);
                ObjectRemoved?.Invoke();
            }
        }

        public Vector2Int GetObjectPosition(GridObject gridObject)
        {
            List<GridObject>[] cells = _objects.GetAll().Where(cell => cell.Contains(gridObject)).ToArray();

            if (cells.Length == 0)
            {
                throw new InvalidOperationException("level is not Contains the object");
            }

            return _objects.IndexOf(cells.First());
        }

        public GridObject[] GetObjectsByPosition(Vector2Int position)
        {
            if (_objects.IsInRange(position) == false)
            {
                _objects.EnsureIndexInRange(position);
                FillNulls();
            }

            return _objects[position].ToArray();
        }

        public List<T> GetObjectsOfType<T>() where T : GridObject
        {
            var cellsWithType = _objects.GetAll().Where(cell => cell.Count(obj => obj is T) > 0).ToList();
            List<T> result = new();

            foreach (var cell in cellsWithType)
            {
                result.AddRange(cell.Where(obj => obj is T).Select(obj => obj as T));
            }

            return result;
        }
        
        public void MoveObject(GridObject gridObject, Vector2Int position)
        {
            if (CanBePlaced(gridObject, position))
            {
                Vector2Int previousPosition = GetObjectPosition(gridObject);
                _objects[previousPosition].Remove(gridObject);
                _objects[position].Add(gridObject);
            }
        }

        private void FillNulls()
        {
            for (int y = _objects.MinIndex.Y; y <= _objects.MaxIndex.Y; y++)
            {
                for (int x = _objects.MinIndex.X; x <= _objects.MaxIndex.X; x++)
                {
                    Vector2Int index = new(x, y);

                    if (_objects[index] == null)
                    {
                        _objects[index] = new();
                    }
                }
            }
        }

        private void InitObject(GridObject gridObject)
        {
            gridObject.PositionChanging += MoveObject;
        }
    }
}