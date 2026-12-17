using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState { Menu, Day, Night, Won, Lost }

    public static bool SkipMenuOnLoad;

    [SerializeField] private float dayDuration = 60f;
    [SerializeField] private float nightDuration = 120f;
    [SerializeField] private int totalNights = 5;
    [SerializeField] private float winDelayAfterBoss = 2f;

    public event Action<int> DayStarted;
    public event Action<int> NightStarted;
    public event Action GameWon;
    public event Action<string> GameLost;

    public GameState State { get; private set; }
    public int CurrentDay { get; private set; }
    public int NightsSurvived { get; private set; }
    public int TotalNights => totalNights;
    public float NightDuration => nightDuration;
    public float TimeLeft => timer;
    public bool IsPaused { get; private set; }
    public bool IsPlaying => State == GameState.Day || State == GameState.Night;

    private float timer;
    private Health boss;

    public bool BossAlive => boss != null && !boss.IsDead;

    public void RegisterBoss(Health bossHealth)
    {
        boss = bossHealth;
        boss.Died += HandleBossDied;
    }

    private void HandleBossDied()
    {
        if (State == GameState.Night && CurrentDay >= totalNights)
        {
            StartCoroutine(WinAfterDelay());
        }
    }

    private IEnumerator WinAfterDelay()
    {
        yield return new WaitForSeconds(winDelayAfterBoss);

        if (State == GameState.Night)
        {
            NightsSurvived = CurrentDay;
            Win();
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        StartDay(1);
    }

    // Ends the current day or night right away (used by the test shortcuts).
    public void SkipPhase()
    {
        if (IsPlaying)
        {
            timer = 0f;
        }
    }

    public void SetPaused(bool paused)
    {
        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
    }

    public void Restart()
    {
        SkipMenuOnLoad = true;
        ReloadScene();
    }

    public void ReturnToMenu()
    {
        SkipMenuOnLoad = false;
        ReloadScene();
    }

    private void ReloadScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void Update()
    {
        if (!IsPlaying)
        {
            return;
        }

        timer -= Time.deltaTime;
        if (timer > 0f)
        {
            return;
        }

        if (State == GameState.Day)
        {
            StartNight();
        }
        else if (BossAlive)
        {
            return;
        }
        else if (CurrentDay >= totalNights)
        {
            NightsSurvived = CurrentDay;
            Win();
        }
        else
        {
            NightsSurvived = CurrentDay;
            StartDay(CurrentDay + 1);
        }
    }

    private void StartDay(int day)
    {
        CurrentDay = day;
        State = GameState.Day;
        timer = dayDuration;
        Debug.Log($"Day {day} started");
        DayStarted?.Invoke(day);
    }

    private void StartNight()
    {
        State = GameState.Night;
        timer = nightDuration;
        Debug.Log($"Night {CurrentDay} started");
        NightStarted?.Invoke(CurrentDay);
    }

    public void Lose(string reason)
    {
        if (State == GameState.Won || State == GameState.Lost)
        {
            return;
        }

        State = GameState.Lost;
        Debug.Log($"Game over: {reason}");
        GameLost?.Invoke(reason);
    }

    private void Win()
    {
        State = GameState.Won;
        Debug.Log("The sunflower bloomed. You win!");
        GameWon?.Invoke();
    }
}