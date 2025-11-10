using UnityEngine;

[CreateAssetMenu(menuName = "Weapon Config")]
public class WeaponConfig : ScriptableObject
{
    [Header("Basic Info")]
    public string weaponName = "New Weapon";
    public GameObject bulletPrefab;

    [Header("Firing Settings")]
    public float fireRate = 0.2f;

    [Header("Ammo Settings")]
    public int magazineSize = 10;
    public float reloadTime = 2f;

    [Header("Zap Settings")]
    public bool isZapWeapon = false;
    public float zapRange = 5f;          // How far the zap reaches
    public float zapConeAngle = 45f;     // Cone angle in degrees
    public int maxZapTargets = 3;        // Max enemies per zap
    public float zapCooldown = 1.5f;     // Cooldown between zaps
    public float baseDamage = 10f;       // Base damage for zap
    public float damageFalloff = 0.5f;   // Damage reduction per unit distance

    [Header("Visuals")]
    public GameObject zapEffectPrefab;   // Lightning effect prefab
}