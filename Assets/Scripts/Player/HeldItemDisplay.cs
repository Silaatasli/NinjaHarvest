using System.Collections;
using UnityEngine;

public class HeldItemDisplay : MonoBehaviour
{
    [SerializeField] private FarmPlanter farmPlanter;
    [SerializeField] private SpriteRenderer itemRenderer;
    [SerializeField] private float showDelay = 0.2f;
    [SerializeField] private float showDuration = 0.6f;

    private void OnEnable()
    {
        farmPlanter.Harvested += HandleHarvested;
    }

    private void OnDisable()
    {
        farmPlanter.Harvested -= HandleHarvested;
    }

    private void Start()
    {
        itemRenderer.enabled = false;
    }

    private void HandleHarvested(ItemData item)
    {
        StopAllCoroutines();
        StartCoroutine(Show(item.Icon));
    }

    private IEnumerator Show(Sprite icon)
    {
        itemRenderer.enabled = false;
        yield return new WaitForSeconds(showDelay);

        itemRenderer.sprite = icon;
        itemRenderer.enabled = true;
        yield return new WaitForSeconds(showDuration);

        itemRenderer.enabled = false;
    }
}