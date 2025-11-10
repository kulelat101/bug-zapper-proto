using UnityEngine;
using TMPro;

public class WeaponUI : MonoBehaviour
{
    [SerializeField] private PlayerShooter shooter;
    [SerializeField] private TMP_Text weaponNameText;
    [SerializeField] private TMP_Text ammoText;
    [SerializeField] private TMP_Text reloadText;

    private void Update()
    {
        weaponNameText.text = shooter.GetCurrentWeaponName();
        ammoText.text = $"Ammo: {shooter.GetAmmo()}";
        reloadText.gameObject.SetActive(shooter.IsReloading());
    }
}