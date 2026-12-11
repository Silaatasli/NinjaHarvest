using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public enum GameState { Day, Night, Won, Lost }

    [SerializeField] private float dayDuration = 60f;
    [SerializeField] private float nightDuration = 120f;
    [SerializeField] private int totalNights = 5;

    public event Action<int> DayStarted;
    public event Action<int> NightStarted;
    public event Action GameWon;
    public event Action<string> GameLost;

    public GameState State { get; private set; }
    public int CurrentDay { get; private set; }

    private float timer;

    private void Start()
    {
        StartDay(1);
    }

    private void Update()
    {
        if (State == GameState.Won || State == GameState.Lost)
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
        else if (CurrentDay >= totalNights)
        {
            Win();
        }
        else
        {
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