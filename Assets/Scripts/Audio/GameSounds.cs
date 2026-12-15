using UnityEngine;

[CreateAssetMenu(fileName = "GameSounds", menuName = "NinjaHarvest/Game Sounds")]
public class GameSounds : ScriptableObject
{
    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip dayMusic;
    public AudioClip nightMusic;
    public AudioClip bossMusic;
    public AudioClip victoryJingle;
    public AudioClip gameOverJingle;

    [Header("Player")]
    public AudioClip slash;
    public AudioClip roll;
    public AudioClip playerHurt;
    public AudioClip drink;
    public AudioClip throwShuriken;

    [Header("Monsters")]
    public AudioClip monsterHit;
    public AudioClip monsterDeath;
    public AudioClip bossJump;
    public AudioClip bossLand;
    public AudioClip bossRoar;

    [Header("Farm")]
    public AudioClip harvest;
    public AudioClip plant;
    public AudioClip sunflowerHurt;

    [Header("Gold")]
    public AudioClip coinGain;
    public AudioClip coinSpend;
    public AudioClip denied;

    [Header("Fence")]
    public AudioClip fenceHit;
    public AudioClip fenceBreak;
    public AudioClip fenceRepair;
    public AudioClip upgrade;

    [Header("Day cycle and UI")]
    public AudioClip morning;
    public AudioClip nightAlert;
    public AudioClip uiClick;
}