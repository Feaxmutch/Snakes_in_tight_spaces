using System.Linq;
using Model;
using UnityEngine;

public class RecordSaver : MonoBehaviour
{
    [SerializeField] private GameCompleteEvent _completeEvent;

    private void Awake()
    {
        _completeEvent.Invoked += SaveResult;
    }

    private void SaveResult()
    {
        int currentLevel = LevelSelector.Instance.LevelIndex;
        int lastLevelRecord = SaveService.Instance.Profile.LevelRecords.Count - 1;
        bool isLastLevel = currentLevel == lastLevelRecord;
        int currentRecord = SaveService.Instance.Profile.LevelRecords[currentLevel];
        int score = 228; //Заменить на реальный счёт

        if (currentRecord < score)
        {
            SaveService.Instance.SetLevelRecord(currentLevel, score);
        }

        if (currentLevel == lastLevelRecord)
        {
            SaveService.Instance.UnlockNextLevel();
        }

        SaveService.Instance.SaveProgress();
    }
}
