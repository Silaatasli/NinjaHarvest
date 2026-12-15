using UnityEngine;

public class GroundTelegraph : MonoBehaviour
{
    [SerializeField] private Transform ring;
    [SerializeField] private Transform fill;

    private float duration;
    private float elapsed;

    public void Show(Vector2 position, float radius, float time)
    {
        transform.position = position;
        ring.localScale = Vector3.one * radius * 2f;
        fill.localScale = Vector3.zero;
        duration = time;
        elapsed = 0f;
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);
        fill.localScale = ring.localScale * t;
    }
}