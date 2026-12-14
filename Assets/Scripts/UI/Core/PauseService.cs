using System;
using UnityEngine;

public class PauseService : MonoBehaviour
{
    private const float UnpausedTimeScale = 1f;
    private const float PausedTimeScale = 0f;

    public event Action<bool> PausedChanged;

    public bool IsPaused { get; private set; }

    public void Pause()
    {
        if (IsPaused)
            return;

        IsPaused = true;
        Time.timeScale = PausedTimeScale;

        PausedChanged?.Invoke(IsPaused);
    }

    public void Resume()
    {
        if (IsPaused == false)
            return;

        IsPaused = false;
        Time.timeScale = UnpausedTimeScale;

        PausedChanged?.Invoke(IsPaused);
    }
}
