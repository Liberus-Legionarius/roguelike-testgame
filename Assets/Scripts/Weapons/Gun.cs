using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "Gun", menuName = "Scriptable Objects/Gun")]
public class Gun : GunCharacteristics
{
    [SerializeField] Vector2 barrelPos;
    public Vector2 BarrelPos { get { return barrelPos; } set { barrelPos = value; } }
    [SerializeField] Vector2 handlePos;
    public Vector2 HandlePos { get { return handlePos; } set { handlePos = value; } }
    [SerializeField] Vector2 magazinePos;
    public Vector2 MagazinePos { get { return magazinePos; } set { magazinePos = value; } }
    [SerializeField] Vector2 buttPos;
    public Vector2 ButtPos { get { return buttPos; } set { buttPos = value; } }
    [SerializeField] Vector2 extraPos;
    public Vector2 ExtraPos { get { return extraPos; } set { extraPos = value; } }
    [SerializeField] Vector2 globalPos;
    public Vector2 GlobalPos { get {return globalPos; } set { globalPos = value; } }
    [SerializeField] Vector2 globalPosUI;
    public Vector2 GlobalPosUI { get { return globalPosUI; } set {globalPosUI = value; } }
    [SerializeField] float sizeUI;
    public float SizeUI { get {return sizeUI; } set {sizeUI = value; } }

    [SerializeField] GunPart barrel;
    public GunPart Barrel
    {
        get => barrel;
        set
        {
            barrel = value;
            Apply(barrel);
        }
    }
    [SerializeField] GunPart handle;
    public GunPart Handle
    {
        get => handle;
        set
        {
            handle = value;
            Apply(handle);
        }
    }
    [SerializeField] GunPart magazineType;
    public GunPart MagazineType
    {
        get => magazineType;
        set
        {
            magazineType = value;
            Apply(magazineType);
        }
    }
    [SerializeField] GunPart butt;
    public GunPart Butt
    {
        get => butt;
        set
        {
            butt = value;
            Apply(butt);
        }
    }

    [SerializeField] GunPart extra = null;
    public GunPart Extra
    {
        get => extra;
        set
        {
            extra = value;
            Apply(extra);
        }
    }

    [SerializeField] string title;
    public string Title
    {
        get => title;
        set => title = value;
    }

    public string BaseTitle { get; set; }


    int curMagazine = 0;
    public int CurMagazine
    {
        get => curMagazine;
        set => curMagazine = Mathf.Clamp(value, 0, Magazine);
    }

    public void FillUIGun(ref GameObject go)
    {
        var sprs = go.GetComponentsInChildren<Image>();

        sprs[0].sprite = Barrel.Sprite;
        sprs[0].transform.localPosition = BarrelPos * SizeUI;
        var r = sprs[0].GetComponent<RectTransform>();
        r.sizeDelta = sprs[0].sprite.rect.size * SizeUI;

        sprs[1].sprite = Handle.Sprite;
        sprs[1].transform.localPosition = HandlePos * SizeUI;
        r = sprs[1].GetComponent<RectTransform>();
        r.sizeDelta = sprs[1].sprite.rect.size * SizeUI;

        sprs[2].sprite = MagazineType.Sprite;
        sprs[2].transform.localPosition = MagazinePos * SizeUI;
        r = sprs[2].GetComponent<RectTransform>();
        if (MagazineType.Sprite != null)
        {
            r.sizeDelta = sprs[2].sprite.rect.size * SizeUI; 
        }
        else r.sizeDelta = Vector2.zero;


        r = sprs[3].GetComponent<RectTransform>();
        if (Butt != null && Butt.Sprite != null)
        {
            sprs[3].sprite = Butt.Sprite;
            sprs[3].transform.localPosition = ButtPos * SizeUI;
            r.sizeDelta = sprs[3].sprite.rect.size * SizeUI; 
        }
        else r.sizeDelta = Vector2.zero;


        r = sprs[4].GetComponent<RectTransform>();
        if (Extra != null && Extra.Sprite != null)
        {
            sprs[4].sprite = Extra.Sprite;
            sprs[4].transform.localPosition = ExtraPos * SizeUI;
            r.sizeDelta = sprs[4].sprite.rect.size * SizeUI;
        }
        else r.sizeDelta = Vector2.zero;

        go.GetComponent<RectTransform>().anchoredPosition = GlobalPosUI;
    }

    public static void FillUIGun(GameObject go)
    {
        var sprs = go.GetComponentsInChildren<Image>();
        foreach (Image image in sprs)
        {
            var r = image.GetComponent<RectTransform>();
            r.sizeDelta = Vector2.zero;
        }
    }

    public void FillGun(ref SpriteRenderer b, ref SpriteRenderer h, ref SpriteRenderer m, ref SpriteRenderer butt, ref SpriteRenderer e)
    {
        b.sprite = Barrel.Sprite;
        b.transform.localPosition = BarrelPos;

        h.sprite = Handle.Sprite;
        h.transform.localPosition = HandlePos;

        m.sprite = MagazineType.Sprite;
        m.transform.localPosition = MagazinePos;

        if (Butt != null)
        {
            butt.sprite = Butt.Sprite;
            butt.transform.localPosition = ButtPos;
        }
        else butt.sprite = null;

        if (Extra != null)
        {
            e.sprite = Extra.Sprite;
            e.transform.localPosition = ExtraPos;
        }
        else
        {
            e.sprite = null;
        }
        b.transform.parent.localPosition = GlobalPos;
    }

    public void SelectTitle()
    {
        var variants = new List<GunPart> { Barrel, Handle, MagazineType, Butt, Extra }.Where(x => x != null).ToArray();
        int x = 0;
        for(int i = 0; i < variants.Length; i++)
        {
            if (variants[i].Priority > variants[x].Priority)
                x = i;
        }

        Title = $"{variants[x].AdjTitle.GetLocalizedString()}{BaseTitle}";
    }
}
