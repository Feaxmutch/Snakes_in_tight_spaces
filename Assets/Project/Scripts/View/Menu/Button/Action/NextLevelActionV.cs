using Model;

public class NextLevelActionV : ButtonActionV
{
    public override void Perform()
    {
        if (Level.IsActive())
        {
            Level.Stop();
        }

        LevelSelector.Instance.NextLevel();
    }

    public override bool CanPerform()
    {
        int lastOpenedLevel = SaveService.Instance.Profile.LevelRecords.Count - 1;
        int currentLevel = LevelSelector.Instance.LevelIndex;
        return currentLevel < lastOpenedLevel;
    }
}