using System.Collections;
using UnityEngine;

public class WeaponSwing : MonoBehaviour
{
    [SerializeField] private PlayerAttack attack;
    [SerializeField] private PlayerMovement movement;
    [SerializeField] private SpriteRenderer playerRenderer;
    [SerializeField] private SpriteRenderer weaponRenderer;
    [SerializeField] private float handDistance = 0.15f;
    [SerializeField] private float arc = 140f;
    [SerializeField] private float duration = 0.15f;

    private Coroutine swing;

    private void Awake()
    {
        weaponRenderer.enabled = false;
    }

    private void OnEnable()
    {
        attack.AttackStarted += HandleAttackStarted;
    }

    private void OnDisable()
    {
        attack.AttackStarted -= HandleAttackStarted;
    }

    private void HandleAttackStarted()
    {
        if (swing != null) StopCoroutine(swing);
        swing = StartCoroutine(Swing());
    }

    private IEnumerator Swing()
    {
        Sprite sprite = attack.Weapon.HandSprite;
        weaponRenderer.sprite = sprite;

        // The hand sprite points down with the hilt on top, so the hilt is placed on the pivot.
        Bounds bounds = sprite.bounds;
        weaponRenderer.transform.localPosition = new Vector3(-bounds.center.x, -bounds.max.y - handDistance, 0f);

        Vector2 facing = movement.Facing;
        weaponRenderer.sortingLayerID = playerRenderer.sortingLayerID;
        weaponRenderer.sortingOrder = playerRenderer.sortingOrder + (facing.y > 0.5f ? -1 : 1);
        weaponRenderer.enabled = true;

        float facingAngle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg + 90f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float angle = facingAngle - arc / 2f + arc * t;
            transform.localRotation = Quaternion.Euler(0f, 0f, angle);
            elapsed += Time.deltaTime;
            yield return null;
        }

        weaponRenderer.enabled = false;
        swing = null;
    }
}