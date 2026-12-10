using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Health))]
public class CropPlant : MonoBehaviour
{
    private CropData data;
    private GameManager gameManager;
    private SpriteRenderer spriteRenderer;
    private Health health;
    private FarmField field;
    private int stage;

    public CropData Data => data;
    public bool IsRipe => stage >= data.DaysToGrow;
    public Vector3Int Cell { get; private set; }
    public float HealthRatio => health.Current / health.Max;
    public bool IsDamaged => HealthRatio < 0.5f;
    public ProduceItem HarvestItem => IsDamaged ? data.DamagedProduce : data.Produce;
    public int Value => Mathf.RoundToInt(data.Produce.Price * HealthRatio * (stage + 1) / (data.DaysToGrow + 1));

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        health = GetComponent<Health>();
    }

    public void Init(CropData cropData, GameManager manager, FarmField farmField, Vector3Int cell)
    {
        data = cropData;
        gameManager = manager;
        Cell = cell;
        field = farmField;
        health.Died += HandleDied;
        stage = 0;
        gameManager.DayStarted += HandleDayStarted;
        UpdateSprite();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.DayStarted -= HandleDayStarted;
        }
    }

    private void HandleDied()
    {
        if (field.TryGetCrop(Cell, out CropPlant current) && current == this)
        {
            field.Remove(Cell);
        }

        Destroy(gameObject);
    }

    private void HandleDayStarted(int day)
    {
        if (IsRipe)
        {
            return;
        }

        stage++;
        UpdateSprite();
    }

    private void UpdateSprite()
    {
        spriteRenderer.sprite = data.GetStageSprite(stage);
    }
}