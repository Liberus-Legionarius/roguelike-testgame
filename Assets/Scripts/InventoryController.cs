using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryController : MonoBehaviour
{
    [SerializeField] GameObject cell;
    [SerializeField] Transform baseCells;
    [SerializeField] Transform backpackCells;
    [SerializeField] TextMeshProUGUI[] magazines;
    [SerializeField] GameObject gunBase;
    [SerializeField] AudioClip selled;

    List<InventoryCell> allCells = new List<InventoryCell>();

    Dictionary<int, MagazineType> nToType = new Dictionary<int, MagazineType> { { 0, MagazineType.Revolver }, { 1, MagazineType.Pistolet }, { 2, MagazineType.Shotgun }, { 3, MagazineType.Rifle }, { 4, MagazineType.Rocket } };

    PlayerController player;

    public static InventoryCell Selected {  get; set; }

    private void Start()
    {
        Selected = null;
        player = PlayerController.Instance;
        player.OnInventoryChanged += InventoryChanged;
        for (int i = 0; i < baseCells.childCount; i++)
        {
            var cell = baseCells.GetChild(i).GetComponent<InventoryCell>();
            cell.OnSelected += CellSelected;
            cell.OnUnselected += CellUnSelected;
            cell.Id = i;
            allCells.Add(cell);
        }
        float ySize = 150;
        for (int i = 3; i < player.Inventory.Count; i++)
        {
            var c = Instantiate(cell, backpackCells).GetComponent<InventoryCell>();
            var rect = c.GetComponent<RectTransform>();
            if (Screen.width == 1920)
                rect.anchoredPosition = new Vector3((i - 3) % 2 * 400 + 100, -(i - 3) / 2 * 150 - 75);
            else
            {
                rect.anchoredPosition = new Vector3(50, -(i - 3) * 150 - 75);
                rect.sizeDelta = new Vector2(400, rect.sizeDelta.y);
            }
            c.OnSelected += CellSelected;
            c.OnUnselected += CellUnSelected;
            c.Id = i;
            allCells.Add(c);
            ySize += (Screen.width == 1920 && (i - 3) % 2 == 0) || Screen.width == 1600 ? rect.sizeDelta.y : 0;
        }
        backpackCells.GetComponent<RectTransform>().offsetMin = new Vector2(0, -ySize);
        foreach (var cell in allCells)
        {
            cell.group = allCells.ToArray();
        }
        InventoryChanged();
    }

    private void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            OnThrow();
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame)
            player.GetComponent<GUIController>().InventoryOpen();
    }

    void InventoryChanged()
    {
        for (int i = 0; i < magazines.Length;i++)
        {
            magazines[i].text = PlayerController.GlobalMagazine[nToType[i]].ToString();
        }
        foreach(var cell in allCells)
        {
            cell.GetComponent<InventoryCell>().Init(player.Inventory[cell.Id]);
        }
    }

    void CellSelected(InventoryCell cell)
    {
        if(Selected != null)
        {
            player.Inventory[Selected.Id] = cell.GunData;
            player.Inventory[cell.Id] = Selected.GunData;
            Gun g = cell.GunData;
            cell.Init(Selected.GunData);
            Selected.Init(g);
        }
        Selected = cell;

    }

    void CellUnSelected(InventoryCell cell)
    {
        if(Selected == cell)
            Selected = null;
    }
    public void OnThrow()
    {
        if (Selected != null && Selected.GunData != null)
        {
            Selected.GunData = null;
            player.ThrowInventory(Selected.Id);
            Selected.IsSelected = false;
            GameController.SSource.PlayOneShot(selled);
        }
    }
}
