using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameSounds sounds;
    [SerializeField] private MonsterSpawner spawner;
    [SerializeField] private float volume = 0.5f;
    [SerializeField] private float fadeTime = 1f;

    private AudioSource source;
    private Coroutine fade;
    private float userVolume;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        userVolume = AudioPrefs.Music;
    }

    public void SetVolume(float value)
    {
        userVolume = value;
        if (fade == null) source.volume = volume * userVolume;
    }

    private void OnEnable()
    {
        gameManager.DayStarted += HandleDayStarted;
        gameManager.NightStarted += HandleNightStarted;
        gameManager.GameWon += HandleGameWon;
        gameManager.GameLost += HandleGameLost;
        spawner.BossSpawned += HandleBossSpawned;
    }

    private void OnDisable()
    {
        gameManager.DayStarted -= HandleDayStarted;
        gameManager.NightStarted -= HandleNightStarted;
        gameManager.GameWon -= HandleGameWon;
        gameManager.GameLost -= HandleGameLost;
        spawner.BossSpawned -= HandleBossSpawned;
    }

    private void Start()
    {
        if (gameManager.State == GameManager.GameState.Menu)
        {
            PlayMusic(sounds.menuMusic);
        }
    }

    private void HandleDayStarted(int day) => PlayMusic(sounds.dayMusic);

    private void HandleNightStarted(int night) => PlayMusic(sounds.nightMusic);

    private void HandleGameWon() => PlayJingle(sounds.victoryJingle);

    private void HandleBossSpawned(RaccoonBossAI boss)
    {
        PlayMusic(sounds.bossMusic);
        boss.Health.Died += HandleBossDied;
    }

    private void HandleBossDied()
    {
        if (gameManager.State == GameManager.GameState.Night) PlayMusic(sounds.nightMusic);
    }

    private void HandleGameLost(string reason) => PlayJingle(sounds.gameOverJingle);

    private void PlayMusic(AudioClip clip)
    {
        if (source.clip == clip && source.isPlaying) return;
        if (fade != null) StopCoroutine(fade);
        fade = StartCoroutine(FadeTo(clip, true));
    }

    private void PlayJingle(AudioClip clip)
    {
        if (fade != null) StopCoroutine(fade);
        fade = StartCoroutine(FadeTo(clip, false));
    }

    private IEnumerator FadeTo(AudioClip clip, bool loop)
    {
        float start = source.volume;
        for (float t = 0f; t < fadeTime && source.isPlaying; t += Time.unscaledDeltaTime)
        {
            source.volume = Mathf.Lerp(start, 0f, t / fadeTime);
            yield return null;
        }

        source.clip = clip;
        source.loop = loop;
        source.volume = volume * userVolume;
        source.Play();
        fade = null;
    }
}