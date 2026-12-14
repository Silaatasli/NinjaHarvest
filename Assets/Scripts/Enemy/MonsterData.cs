using UnityEngine;

[CreateAssetMenu(fileName = "NewMonster", menuName = "NinjaHarvest/Monster Data")]
public class MonsterData : ScriptableObject
{
    [Header("Stats")]
    [SerializeField] private float maxHealth = 30f;
    [SerializeField] private float moveSpeed = 2f;

    [Header("Senses")]
    [SerializeField] private float detectRange = 5f;

    [SerializeField] private float memoryTime = 2f;

    [Header("Food")]
    [SerializeField] private float eatRange = 0.6f;
    [SerializeField] private float eatDamage = 5f;
    [SerializeField] private float eatInterval = 1f;
    [SerializeField] private float sunflowerAppeal = 40f;
    [SerializeField] private float rethinkInterval = 1f;

    [Header("Wander")]
    [SerializeField] private float wanderRadius = 3f;
    [SerializeField] private float wanderInterval = 3f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 1.1f;
    [SerializeField] private float attackDamage = 10f;
    [SerializeField] private float attackCooldown = 1f;
    [SerializeField] private GameObject attackEffect;
    [SerializeField] private float lungeSpeed = 6f;
    [SerializeField] private float lungeDuration = 0.08f;

    public float MaxHealth => maxHealth;
    public float MoveSpeed => moveSpeed;
    public float DetectRange => detectRange;
    public float EatRange => eatRange;
    public float EatDamage => eatDamage;
    public float EatInterval => eatInterval;
    public float SunflowerAppeal => sunflowerAppeal;
    public float RethinkInterval => rethinkInterval;
    public float WanderRadius => wanderRadius;
    public float WanderInterval => wanderInterval;
    public float AttackRange => attackRange;
    public float AttackDamage => attackDamage;
    public float AttackCooldown => attackCooldown;
    public GameObject AttackEffect => attackEffect;
    public float MemoryTime => memoryTime;
    public float LungeSpeed => lungeSpeed;
    public float LungeDuration => lungeDuration;
}