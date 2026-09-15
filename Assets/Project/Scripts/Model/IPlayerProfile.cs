using System.Collections.Generic;

namespace Model
{
    public interface IPlayerProfile
    {
        string Name { get; }

        int HatID { get; }

        int Score { get; }

        IReadOnlyList<int> LevelRecords { get; }

        int LastOpenedLevel { get; }
    }
}