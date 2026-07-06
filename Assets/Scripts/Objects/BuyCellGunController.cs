using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class BuyCellGunController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] TextMeshProUGUI gunPrice;
    [SerializeField] GameObject gunUi;
    [SerializeField] Color canBuy;
    [SerializeField] Color cannotBuy;
    [SerializeField] AudioClip buyed;
    [SerializeField] AudioClip hover;

    Gun gun;
    PlayerController player;
    Button button;

    private void OnEnable()
    {
        if (player == null)
        {
            player = PlayerController.Instance;
            player.OnMoneyChanged += CheckPrice;
        }
        if(button == null)
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(OnBuy);
        }
        CheckPrice(player.Money);
    }

    public void Init(Gun gunData)
    {
        gun = gunData;
        gunPrice.text = $"{gun.Price}M";
        gun.FillUIGun(ref gunUi);
    }

    void CheckPrice(int money)
    {
        if(gun != null && money < gun.Price)
        {
            button.interactable = false;
            gunPrice.color = cannotBuy;
        }
        else if(gun != null)
        {
            button.interactable = true;
            gunPrice.color = canBuy;
        }
        else
        {
            button.interactable = false;
            gunPrice.color = cannotBuy;
            gunPrice.text = "X";
        }
    }

    void OnBuy()
    {
        if(gun != null && player.Money >= gun.Price)
        {
            if (!player.PutInventory(gun))
                return;
            player.Money -= gun.Price;
            gun = null;
            Gun.FillUIGun(gunUi);
            GameController.SSource.PlayOneShot(buyed);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(gun != null)
        {
            var t = GunTooltip.Instance;
            t.gameObject.SetActive(true);
            t.GunData = gun;
        }
        GameController.SSource.PlayOneShot(hover);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        GunTooltip.Instance.gameObject.SetActive(false);
    }
}
