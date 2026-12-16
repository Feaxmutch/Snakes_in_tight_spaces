using System;
using Other;

namespace Model
{
    public interface IGridObject
    {
        event Action<Vector2Int> PositionChanged;

        Vector2Int GetPosition();
    }
}
