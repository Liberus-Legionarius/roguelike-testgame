using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryCell : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] GameObject gunCell;
    [SerializeField] public InventoryCell[] group;
    [SerializeField] Sprite[] frameOn;
    [SerializeField] Sprite[] frameDef;
    [SerializeField] Sprite bgOn;
    [SerializeField] Sprite bgDef;
    [SerializeField] Sprite bgSelected;
    [SerializeField] AudioClip hover;
    [SerializeField] AudioClip click;

    bool mouseisOver = false;
    bool isSelected = false;
    public bool IsSelected
    {
        get => isSelected;
        set
        {
            GameController.SSource.PlayOneShot(click);
            isSelected = value;
            if(isSelected)
            {
                OnSelected?.Invoke(this);
                bgImg.sprite = bgSelected;
                foreach(var cell in group)
                {
                    if(cell != this)
                        cell.IsSelected = false;
                }
            }
            else
            {
                if(mouseisOver)
                    bgImg.sprite = bgOn;
                else bgImg.sprite = bgDef;
                OnUnselected?.Invoke(this);
            }
        }
    }
    int id;
    public int Id { get { return id; } set => id = value; }

    Image[] frameObjs;

    Gun gunData;
    public Gun GunData 
    {  
        get { return gunData; } 
        set 
        { 
            gunData = value;
            if (gunData == null)
                Gun.FillUIGun(gunCell);
            else gunData.FillUIGun(ref gunCell);
        } 
    }

    public Action<InventoryCell> OnSelected;
    public Action<InventoryCell> OnUnselected;


    Image bgImg;

    private void Start()
    {
        frameObjs = GetComponentsInChildren<Image>().Where(x => x.gameObject != gameObject).ToArray();
        bgImg = GetComponent<Image>();
    }

    public void Init(Gun gun)
    {
        GunData = gun;
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        GameController.SSource.PlayOneShot(hover);
        mouseisOver = true;
        if (IsSelected)
            return;
        for (int i = 0; i < frameOn.Length; i++)
        {
            frameObjs[i].sprite = frameOn[i];
        }
        bgImg.sprite = bgOn;
        if(gunData != null)
        {
            var t = GunTooltip.Instance;
            t.gameObject.SetActive(true);
            t.GunData = gunData;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        GunTooltip.Instance.gameObject.SetActive(false);
        mouseisOver = false;
        if (IsSelected)
            return;
        for (int i = 0; i < frameOn.Length; i++)
        {
            frameObjs[i].sprite = frameDef[i];
        }
        bgImg.sprite = bgDef;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        IsSelected = !IsSelected;
    }

}
