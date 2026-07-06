using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class GunTooltip : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI title;
    [SerializeField] TextMeshProUGUI dmg;
    [SerializeField] TextMeshProUGUI fireDelay;
    [SerializeField] TextMeshProUGUI fireType;
    [SerializeField] TextMeshProUGUI accuracy;
    [SerializeField] TextMeshProUGUI reloadTime;
    [SerializeField] TextMeshProUGUI magazineCapacity;
    RectTransform tooltip;


    Gun gundata;
    public Gun GunData
    {
        get => gundata;
        set
        {
            gundata = value;
            title.text = gundata.Title;
            dmg.text = gundata.Damage.ToString();
            fireDelay.text = gundata.FireDelay.ToString();
            fireType.text = LocalizationSettings.StringDatabase.GetLocalizedString("InventoryMagazine", gundata.ShootingType.ToString());
            accuracy.text = gundata.Accuracy.ToString();
            reloadTime.text = gundata.ReloadDelay.ToString();
            magazineCapacity.text = gundata.Magazine.ToString();
        }
    }

    static public GunTooltip Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        gameObject.SetActive(false);
    }

    private void Start()
    {
        tooltip = GetComponent<RectTransform>();
    }

    private void FixedUpdate()
    {
        tooltip.position = Mouse.current.position.ReadValue();
    }
}
