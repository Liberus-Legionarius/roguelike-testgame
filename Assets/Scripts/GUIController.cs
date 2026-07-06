using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class GUIController : MonoBehaviour
{
    [SerializeField] Image hpImg;
    [SerializeField] TextMeshProUGUI hpText;
    [SerializeField] Image staminaImg;
    [SerializeField] TextMeshProUGUI staminaText;
    [SerializeField] TextMeshProUGUI healTxt;
    [SerializeField] GameObject gun;
    [SerializeField] TextMeshProUGUI magazineText;
    [SerializeField] TextMeshProUGUI moneyText;
    [SerializeField] Transform minimap;
    [SerializeField] GameObject[] iconsMiniMap;
    [SerializeField] RectTransform playerIcon;
    [SerializeField] GameObject inventoryMenu;
    [SerializeField] Image bossHealth;
    [SerializeField] TextMeshProUGUI bossHealthText;
    [SerializeField] TextMeshProUGUI bossNameText;
    [SerializeField] TextMeshProUGUI gunTitle;
    [SerializeField] TextMeshProUGUI magazineAll;
    [SerializeField] TextMeshProUGUI[] gunStats;
    [SerializeField] TextMeshProUGUI lvlText;
    [SerializeField] Image xpImg;
    [SerializeField] GameObject toHide;
    [SerializeField] GameObject stats;

    public static GameObject ToHide { get; set; }

    bool[,] walkedRooms = new bool[,] { }; 

    Dictionary <RoomType, int> roomToIcon = new Dictionary<RoomType, int> { { RoomType.Start, 0 }, { RoomType.Corridor, 0 }, { RoomType.Combat, 0 }, { RoomType.Hard, 1 }, { RoomType.Kladovka, 2 }, { RoomType.Market, 3 }, { RoomType.Boss, 4 } };
    Dictionary <Vector2Int, GameObject> idToObj = new Dictionary<Vector2Int, GameObject>();
    PlayerController player;
    static public Image BossHealthImg { get; private set; }
    static public TextMeshProUGUI BossHealthText { get; private set; }
    static public TextMeshProUGUI BossNameText { get; private set; }

    private void Awake()
    {
        BossHealthImg = bossHealth;
        BossHealthText = bossHealthText;
        BossNameText = bossNameText;
        ToHide = toHide;
    }

    private void Start()
    {

        LevelController.Instance.OnMapCreated += GenerateMiniMap;
        RoomController.OnPlayerEnter += ShowSosedy;
        /*
        hpText.text = $"{player.HP}/{player.player.MaxHp}";
        staminaText.text = $"{player.Stamina}/{player.player.MaxStamina}";
        AptechkaChangeGUI(player.Aptechka);
        GunPlace(player.Inventory[player.CurWeapon]);
        MoneyChanged(player.Money);
        XPChange(player.XP);*/
    }

    public void Init()
    {
        player = PlayerController.Instance;
        player.OnHPChanged += HPChangeGUI;
        player.OnStaminaChanged += StaminaChangeGUI;
        player.OnAptechkaChanged += AptechkaChangeGUI;
        player.OnGunChanged += GunPlace;
        player.OnReloadChanged += MagazineUpdate;
        player.OnMoneyChanged += MoneyChanged;
        player.OnXPChanged += XPChange;
    }

    private void OnDestroy()
    {
        LevelController.Instance.OnMapCreated -= GenerateMiniMap;
        RoomController.OnPlayerEnter -= ShowSosedy;
    }

    void HPChangeGUI(int prevHP, int hp)
    {
        hpImg.fillAmount = player.HpPercent;
        hpText.text = $"{hp}/{player.MaxHp}";
    }

    void StaminaChangeGUI(float prevS, float stamina)
    {
        staminaImg.fillAmount = player.StaminaPercent;
        staminaText.text = $"{Mathf.RoundToInt(stamina)}/{player.player.MaxStamina}";
    }

    void AptechkaChangeGUI(int apt)
    {
        healTxt.text = $"{apt}";
        if (apt > 0)
            healTxt.color = Color.white;
        else healTxt.color = Color.gray;
    }

    void GunPlace(Gun gunData)
    {
        if (gunData == null)
        {
            Gun.FillUIGun(gun);
            gunTitle.text = "";
            stats.SetActive(false);
            return;
        }
        else stats.SetActive(true);
        gunData.FillUIGun(ref gun);
        gunTitle.text = gunData.Title;
        gunStats[0].text = gunData.Damage.ToString();
        gunStats[1].text = gunData.FireDelay.ToString();
        gunStats[2].text = gunData.ReloadDelay.ToString();
        gunStats[3].text = gunData.Magazine.ToString();
        gunStats[4].text = gunData.Accuracy.ToString();
    }

    void MagazineUpdate(int cur, int total)
    {
        if (cur != -1 && total != -1)
        {
            magazineText.text = $"{cur}/{total}";
            var type = player.Inventory[player.CurWeapon] != null ? player.Inventory[player.CurWeapon].TypeOfMagazine : MagazineType.Null;
            magazineAll.text = type != MagazineType.Infinity && type != MagazineType.Null ? $"{PlayerController.GlobalMagazine[type]}" : "";
        }
        else
        {
            magazineText.text = "";
            magazineAll.text = "";
        }
    }

    void MoneyChanged(int money)
    {
        moneyText.text = $"{money} M";
    }

    void GenerateMiniMap(RoomType[,] map)
    {
        idToObj.Clear();
        for(int i = 0; i < minimap.childCount; i++)
        {
            Destroy(minimap.GetChild(i).gameObject);
        }
        float size = 220f / map.GetLength(0);
        playerIcon.sizeDelta = new Vector2(size/2, size/2);
        playerIcon.anchoredPosition = new Vector2(size/4, size/4);
        Vector2 pos = new Vector2(15,-15);
        walkedRooms = new bool[map.GetLength(0),map.GetLength(1)];
        Vector2Int start = new Vector2Int();
        for(int i = 0; i < map.GetLength(0); i++)
        {
            for(int j = 0;  j < map.GetLength(1); j++)
            {
                if (roomToIcon.TryGetValue(map[i,j], out int n))
                {
                    var r = Instantiate(iconsMiniMap[n], minimap).GetComponent<RectTransform>();
                    r.anchoredPosition = pos;
                    r.sizeDelta = new Vector2 (size, size);
                    idToObj.Add(new Vector2Int(i, j), r.gameObject);
                    if (map[i, j] == RoomType.Start)
                    {
                        walkedRooms[i, j] = true;
                        start = new Vector2Int(i, j);
                    }
                    else
                    {
                        r.gameObject.SetActive(false);
                    }
                }
                pos += new Vector2(size, 0);
                
            }
            pos = new Vector2(15, pos.y - size);
        }

    }

    void ShowSosedy(Vector2Int id)
    {
        GameObject go;
        if(idToObj.TryGetValue(id + Vector2Int.right, out go))
        {
            go.SetActive(true);
        }
        if (idToObj.TryGetValue(id + Vector2Int.left, out go))
        {
            go.SetActive(true);
        }
        if (idToObj.TryGetValue(id + Vector2Int.up, out go))
        {
            go.SetActive(true);
        }
        if (idToObj.TryGetValue(id + Vector2Int.down, out go))
        {
            go.SetActive(true);
        }
        playerIcon.SetParent(idToObj[id].transform, false);
    }

    public void InventoryOpen()
    {
        if(inventoryMenu.activeSelf)
        {
            ToHide.SetActive(true);
            inventoryMenu.SetActive(false);
            GunTooltip.Instance.gameObject.SetActive(false);
            InventoryController.Selected = null;
            player.CanMove = true;
            if (player.Gun.CurGun != null)
                MagazineUpdate(player.Gun.CurGun.CurMagazine, player.Gun.CurGun.Magazine);
            else MagazineUpdate(-1, -1);
        }
        else if(player.CanMove)
        {
            ToHide.SetActive(false);
            inventoryMenu.SetActive(true);
            player.CanMove = false;
        }
    }

    void XPChange(int xp)
    {
        int lvl = DefaultFunctions.GetLevel(xp);
        int tolvl = 250;
        int curXp = xp;
        for(int i = 0; i < lvl; i++)
        {
            curXp -= tolvl;
            tolvl *= 2;
        }
        xpImg.fillAmount = (float)curXp / tolvl;
        lvlText.text = lvl.ToString();
    }

    private void OnDisable()
    {
        RoomController.OnPlayerEnter -= ShowSosedy;
    }

}
