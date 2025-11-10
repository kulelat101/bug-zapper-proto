using UnityEngine;
using System.Collections;
using System.Linq;

public class WeaponStrategy : IWeapon
{
    private WeaponConfig config;
    private BulletPool pool;
    private int currentAmmo;
    private bool isReloading;

    public WeaponStrategy(WeaponConfig config, BulletPool pool)
    {
        this.config = config;
        this.pool = pool;
        currentAmmo = config.magazineSize;
    }

    public void Fire(Transform firePoint)
    {
        if (isReloading || currentAmmo <= 0) return;

        if (config.isZapWeapon)
        {
            ZapEnemies(firePoint);
        }
        else
        {
            // Normal bullet firing
            pool.GetBullet(firePoint.position, firePoint.rotation);
        }

        currentAmmo--;
    }

    private void ZapEnemies(Transform firePoint)
    {
        // Detect all colliders within zap range
        Collider[] hits = Physics.OverlapSphere(firePoint.position, config.zapRange);
        Vector3 forward = firePoint.forward; // Weapon faces forward in 3D

        var targets = hits
            .Where(hit => hit.CompareTag("Enemy"))
            .Where(hit =>
            {
                // Check if enemy is inside the cone
                Vector3 dirToTarget = (hit.transform.position - firePoint.position).normalized;
                float angle = Vector3.Angle(forward, dirToTarget);
                return angle <= config.zapConeAngle / 2f;
            })
            .OrderBy(hit => Vector3.Distance(firePoint.position, hit.transform.position)) // Closest first
            .Take(config.maxZapTargets); // Limit number of zaps

        foreach (var target in targets)
        {
            float distance = Vector3.Distance(firePoint.position, target.transform.position);
            float damage = Mathf.Max(0, config.baseDamage - (distance * config.damageFalloff));

            // Apply damage
            var health = target.GetComponent<EnemyHealth>();
            if (health != null) health.TakeDamage(damage);

            // Visual zap effect using LineRenderer
            if (config.zapEffectPrefab != null)
            {
                GameObject effect = UnityEngine.Object.Instantiate(config.zapEffectPrefab, firePoint.position, Quaternion.identity);
                var lineRenderer = effect.GetComponent<LineRenderer>();
                if (lineRenderer != null)
                {
                    lineRenderer.positionCount = 2;
                    lineRenderer.SetPosition(0, firePoint.position);
                    lineRenderer.SetPosition(1, target.transform.position);
                }
                UnityEngine.Object.Destroy(effect, 0.3f); // Destroy after short duration
            }
        }
    }

    public IEnumerator Reload()
    {
        if (isReloading) yield break;
        isReloading = true;
        yield return new WaitForSeconds(config.reloadTime);
        currentAmmo = config.magazineSize;
        isReloading = false;
    }

    public int GetCurrentAmmo() => currentAmmo;
    public bool IsReloading() => isReloading;
}