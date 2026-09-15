using System;
using System.Linq;
using Model;
using UnityEngine;
using YG;

public class SaveService : BootstrapComponent<SaveService>
{
    [SerializeField] private ProfileSnapshot _profileSnapshot;

    private PlayerProfile _profile;

    public IPlayerProfile Profile => _profile;

    protected override void Awake()
    {
        base.Awake();
        Instance = this;
        YG2.onDefaultSaves += OnDefaultSaves;
        YG2.onGetSDKData += OnGetSdk;
    }

    public void SetLevelRecord(int id, int score)
    {
        if (Profile.LastOpenedLevel < id)
        {
            throw new ArgumentOutOfRangeException($"{nameof(Profile.LastOpenedLevel)} is {Profile.LastOpenedLevel} but you try to set new record in to level {id}");
        }

        if (Profile.LevelRecords[id] >= score)
        {
            throw new ArgumentException($"Current level record ({Profile.LevelRecords[id]}) is higher or equal {score}");
        }

        _profile.SetRecord(id, score);
    }

    public void UnlockNextLevel()
    {
        if (Profile.LevelRecords.Last() <= 0)
        {
            throw new InvalidOperationException("Last level have to be complete for unlock next");
        }

        _profile.UnlockNextLevel();
    }

    public void SaveProgress() => YG2.SaveProgress();

    private void OnDefaultSaves()
    {
        _profile = new(YG2.player.name);
        //YG2.SaveProgress();
    }

    private void OnGetSdk()
    {
        if (YG2.player.name == string.Empty || YG2.saves.HatId < 0)
        {
            return;
        }

        _profile = new(YG2.player.name);
        _profile.SetHat(YG2.saves.HatId);

        if ((YG2.saves.LevelRecords?.Count ?? 0) > 0)
        {
            _profile.InitLevelRecords(YG2.saves.LevelRecords);
        }

        YG2.SaveProgress();
    }
}