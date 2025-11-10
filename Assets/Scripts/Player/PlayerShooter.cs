using UnityEngine;
using System.Collections;

public class PlayerShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private BulletPool bulletPool;

    [Header("Weapons")]
    [SerializeField] private WeaponConfig startingWeapon;
    [SerializeField] private WeaponConfig[] availableWeapons;

    private PlayerInputHandler input;
    private WeaponStrategy currentWeapon;
    private WeaponConfig currentWeaponConfig;
    private float nextFireTime;
    private int currentWeaponIndex = 0;
    private bool zapOnCooldown;

    private void Awake()
    {
        input = GetComponent<PlayerInputHandler>();
        EquipWeapon(startingWeapon);
    }

    private void Update()
    {
        // Fire
        if (input.IsFiring && Time.time >= nextFireTime && !currentWeapon.IsReloading())
        {
            if (currentWeaponConfig.isZapWeapon)
            {
                if (!zapOnCooldown)
                {
                    currentWeapon.Fire(firePoint);
                    StartCoroutine(ZapCooldown());
                }
            }
            else
            {
                currentWeapon.Fire(firePoint);
                nextFireTime = Time.time + currentWeaponConfig.fireRate;
            }
        }

        // Reload
        if (input.ReloadPressed && !currentWeapon.IsReloading())
        {
            StartCoroutine(currentWeapon.Reload());
        }

        // Switch Weapon
        if (input.SwitchWeaponPressed)
        {
            SwitchToNextWeapon();
        }
    }

    private void EquipWeapon(WeaponConfig weaponConfig)
    {
        currentWeaponConfig = weaponConfig;
        currentWeapon = new WeaponStrategy(weaponConfig, bulletPool);
    }

    private void SwitchToNextWeapon()
    {
        currentWeaponIndex = (currentWeaponIndex + 1) % availableWeapons.Length;
        EquipWeapon(availableWeapons[currentWeaponIndex]);
    }

    private float zapCooldownRemaining;

    private IEnumerator ZapCooldown()
    {
        zapOnCooldown = true;
        zapCooldownRemaining = currentWeaponConfig.zapCooldown;

        while (zapCooldownRemaining > 0)
        {
            zapCooldownRemaining -= Time.deltaTime;
            yield return null;
        }

        zapOnCooldown = false;
        zapCooldownRemaining = 0f;
    }

    public bool IsZapWeaponActive() => currentWeaponConfig.isZapWeapon;
    public float GetZapCooldown() => currentWeaponConfig.zapCooldown;
    public float GetZapCooldownRemaining() => zapCooldownRemaining;

    // UI Helpers
    public string GetCurrentWeaponName() => currentWeaponConfig.weaponName;
    public int GetAmmo() => currentWeapon.GetCurrentAmmo();
    public bool IsReloading() => currentWeapon.IsReloading();

    
}