using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeaponHUD : MonoBehaviour
{
    [SerializeField] private PlayerAttack attack;
    [SerializeField] private ShurikenThrower thrower;
    [SerializeField] private Image weaponIcon;
    [SerializeField] private Image shurikenIcon;
    [SerializeField] private TMP_Text shurikenCount;

    private void OnEnable()
    {
        attack.WeaponChanged += HandleWeaponChanged;
        thrower.AmmoChanged += HandleAmmoChanged;
    }

    private void OnDisable()
    {
        attack.WeaponChanged -= HandleWeaponChanged;
        thrower.AmmoChanged -= HandleAmmoChanged;
    }

    private void Start()
    {
        HandleWeaponChanged(attack.Weapon);
        shurikenIcon.sprite = thrower.Icon;
        HandleAmmoChanged(thrower.Ammo);
    }

    private void HandleWeaponChanged(WeaponData weapon)
    {
        weaponIcon.sprite = weapon.Icon;
    }

    private void HandleAmmoChanged(int ammo)
    {
        shurikenCount.text = ammo.ToString();
        shurikenIcon.color = ammo > 0 ? Color.white : new Color(1f, 1f, 1f, 0.35f);
    }
}