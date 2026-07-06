using System.Linq;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "GunStructureType", menuName = "Scriptable Objects/GunStructureType")]
public class GunStructureType : GunCharacteristics
{
    [SerializeField] LocalizedString title;
    [SerializeField] GunPart[] acceptableBarrels;
    [SerializeField] GunPart[] acceptableHandle;
    [SerializeField] GunPart[] acceptableMagazine;
    [SerializeField] GunPart[] acceptableButt;
    [SerializeField] GunPart[] acceptableExtra;
    [SerializeField] Vector2 barrelPos;
    public Vector2 BarrelPos { get { return barrelPos; }}
    [SerializeField] Vector2 handlePos;
    public Vector2 HandlePos {  get { return handlePos; }}
    [SerializeField] Vector2 magazinePos;
    public Vector2 MagazinePos { get {return magazinePos; }}
    [SerializeField] Vector2 buttPos;
    public Vector2 ButtPos { get { return buttPos; }}
    [SerializeField] Vector2 extraPos;
    public Vector2 ExtraPos { get { return extraPos; }}
    [SerializeField] Vector2 globalPos;
    public Vector2 GlobalPos { get { return globalPos; }}
    [SerializeField] Vector2 globalPosUI;
    public Vector2 GlobalPosUI { get { return globalPosUI; }}
    [SerializeField ] float sizeUI = 10;
    public float SizeUI { get { return sizeUI; }}


    public Gun CreateGun()
    {
        var gun = CreateInstance<Gun>();
        float rarity = 0;
        var ab = acceptableBarrels.Where(b => b.Rarity >= rarity).ToArray();
        gun.Barrel = ab[Random.Range(0, ab.Length)];
        var ah = acceptableHandle.Where(h => h.Rarity >= rarity).ToArray();
        gun.Handle = ah[Random.Range(0, ah.Length)];
        var am = acceptableMagazine.Where(m => m.Rarity >= rarity).ToArray();
        gun.MagazineType = am[Random.Range(0, am.Length)];
        var abutt = acceptableButt.Where(b => b.Rarity >= rarity).ToArray();
        if(abutt.Length > 0)
            gun.Butt = abutt[Random.Range(0, abutt.Length)];
        var ae = acceptableExtra.Where(e => e.Rarity >= rarity).ToArray();
        if(ae.Length > 0) 
            gun.Extra = ae[Random.Range(0, ae.Length)];

        gun.BarrelPos = BarrelPos;
        gun.HandlePos = HandlePos;
        gun.MagazinePos = MagazinePos;
        gun.ButtPos = ButtPos;
        gun.ExtraPos = ExtraPos;
        gun.GlobalPos = GlobalPos;
        gun.GlobalPosUI = GlobalPosUI;
        gun.SizeUI = SizeUI;
        gun.BaseTitle = title.GetLocalizedString();
        gun.SelectTitle();
        return gun;
    }
    
}
