using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UISpriteAnimation : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 8f;

    private Image image;
    private float timer;
    private int index;

    private void Awake()
    {
        image = GetComponent<Image>();
    }

    private void Update()
    {
        if (frames.Length == 0) return;

        timer += Time.unscaledDeltaTime;
        if (timer >= 1f / framesPerSecond)
        {
            timer -= 1f / framesPerSecond;
            index = (index + 1) % frames.Length;
            image.sprite = frames[index];
        }
    }
}