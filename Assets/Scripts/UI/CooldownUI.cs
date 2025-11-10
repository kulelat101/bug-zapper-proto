using UnityEngine;
using UnityEngine.UIElements;

public class CooldownUI : MonoBehaviour
{
    [SerializeField] private PlayerShooter playerShooter;
    private ProgressBar zapCooldownBar;
    private Label weaponNameLabel;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;
        zapCooldownBar = root.Q<ProgressBar>("zapCooldown");
        weaponNameLabel = root.Q<Label>("weaponName");
    }

    private void Update()
    {
        if (playerShooter.IsZapWeaponActive())
        {
            weaponNameLabel.text = playerShooter.GetCurrentWeaponName();
            float remaining = playerShooter.GetZapCooldownRemaining();
            float duration = playerShooter.GetZapCooldown();
            zapCooldownBar.value = Mathf.Clamp01(1f - (remaining / duration));
        }
        else
        {
            zapCooldownBar.value = 1f; // Ready
        }
    }
}