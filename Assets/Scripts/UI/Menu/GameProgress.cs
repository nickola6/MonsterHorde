using System;
using UnityEngine;

public class GameProgress : MonoBehaviour
{
    [SerializeField] private int _unlockedLevels = 3;

    public event Action<int> LevelChanged;

    public int UnlockedLevels => _unlockedLevels;
    public int LevelIndex { get; private set; }

    public void Next()
    {
        int lastIndex = _unlockedLevels - 1;

        if (LevelIndex >= lastIndex)
            return;

        SetLevelIndex(LevelIndex + 1);
    }

    public void Previous()
    {
        if (LevelIndex <= 0)
            return;

        SetLevelIndex(LevelIndex - 1);
    }

    private void SetLevelIndex(int index)
    {
        LevelIndex = index;

        LevelChanged?.Invoke(LevelIndex);
    }
}
