using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CropPlant : MonoBehaviour
{
    private CropData data;
    private GameManager gameManager;
    private SpriteRenderer spriteRenderer;
    private int stage;

    public CropData Data => data;
    public bool IsRipe => stage >= data.DaysToGrow;
    public Vector3Int Cell { get; private set; }
    public int Value => data.Produce.Price * (stage + 1) / (data.DaysToGrow + 1);

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(CropData cropData, GameManager manager, Vector3Int cell)
    {
        data = cropData;
        gameManager = manager;
        Cell = cell;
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