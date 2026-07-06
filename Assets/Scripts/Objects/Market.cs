using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Market : UsingObject
{
    [SerializeField] BuyCellGunController[] gunCells;
    [SerializeField] GameObject menu;
    List<Gun> guns = new List<Gun>();

    private void Awake()
    {
        onUse.AddListener(OpenMarket);
    }

    override protected void Start()
    {
        base.Start();
        var lvlController = LevelController.Instance;
        for(int i = 0; i < gunCells.Length; i++)
        {
            guns.Add(lvlController.GiveMeGun);
            gunCells[i].Init(guns[i]);
        }
    }
    override protected void Update()
    {
        base.Update();
        if (Keyboard.current.escapeKey.wasPressedThisFrame && menu.activeSelf)
        {
            OnCloseMarket();
        }
    }

    void OpenMarket()
    {
        GUIController.ToHide.SetActive(false);
        menu.SetActive(true);
        PlayerController.Instance.CanMove = false;
    }

    public void OnCloseMarket()
    {
        GUIController.ToHide.SetActive(true);
        PlayerController.Instance.CanMove = true;
        menu.SetActive(false);
        GunTooltip.Instance.gameObject.SetActive(false);
    }
}
