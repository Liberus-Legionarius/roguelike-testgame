using System.Data.SqlTypes;
using UnityEngine;

[CreateAssetMenu(fileName = "GunCharacteristics", menuName = "Scriptable Objects/GunCharacteristics")]
public class GunCharacteristics : ScriptableObject
{
    [SerializeField] protected int damage;
    public int Damage { get { return damage; } protected set { damage = value; } }
    [SerializeField] protected ShootingType shootingType = ShootingType.Single;
    public ShootingType ShootingType { get { return shootingType; } protected set { shootingType = value; } }
    [SerializeField] protected float fireDelay;
    public float FireDelay { get { return fireDelay; } protected set { fireDelay = value; } }
    [SerializeField] protected float fireBurstDelay;
    public float FireBurstDelay { get { return fireBurstDelay; } protected set { fireBurstDelay = value; } }
    [SerializeField] protected int fireBurstDuration;
    public int FireBurstDuration { get { return fireBurstDuration; } protected set { fireBurstDuration = value; } }
    [SerializeField] protected int magazine;
    public int Magazine { get { return magazine; } protected set { magazine = value; } }
    [SerializeField] protected float speedDebuff;
    public float SpeedDebuff { get { return speedDebuff; } protected set { speedDebuff = value; } }
    [SerializeField] protected float reloadDelay;
    public float ReloadDelay { get { return reloadDelay; } protected set { reloadDelay = value; } }
    [SerializeField] protected float accuracy;
    public float Accuracy { get { return accuracy; } protected set { accuracy = value; } }
    [SerializeField] protected float ergonomics;
    public float Ergonomics { get { return ergonomics; } protected set { ergonomics = value; } }
    [SerializeField] protected GameObject bulletType;
    public GameObject BulletType { get { return bulletType; } protected set { bulletType = value; } }
    [SerializeField] protected float stabilisation;
    public float Stabilisation { get { return stabilisation; } protected set { stabilisation = value; } }
    [SerializeField] protected int price;
    public int Price { get => price; protected set { price = value; } }
    [SerializeField] protected MagazineType typeOfMagazine;
    public MagazineType TypeOfMagazine { get => typeOfMagazine; set => typeOfMagazine = value; }
    [SerializeField] protected AudioClip firing;
    public AudioClip Firing { get => firing; protected set { firing = value; } }
    [SerializeField] protected AudioClip reloading;
    public AudioClip Reloading { get => reloading; protected set { reloading = value; } }

    protected void Apply(GunCharacteristics characteristics)
    {
        Damage += characteristics.Damage;
        ShootingType = characteristics.ShootingType !=ShootingType.Single && ShootingType == ShootingType.Single ? characteristics.ShootingType : ShootingType;
        FireDelay += characteristics.FireDelay;
        FireBurstDelay += characteristics.FireBurstDelay;
        FireBurstDuration += characteristics.FireBurstDuration;
        Magazine += characteristics.Magazine;
        SpeedDebuff += characteristics.SpeedDebuff ;
        ReloadDelay += characteristics.ReloadDelay;
        Accuracy += characteristics.Accuracy;
        Ergonomics += characteristics.Ergonomics;
        BulletType = characteristics.BulletType != null && (Random.value > 0.5f || BulletType == null) ? characteristics.BulletType : BulletType;
        Stabilisation += characteristics.Stabilisation;
        Price += characteristics.Price;
        TypeOfMagazine = TypeOfMagazine != MagazineType.Null ?  characteristics.TypeOfMagazine != MagazineType.Null ? characteristics.TypeOfMagazine : TypeOfMagazine : characteristics.TypeOfMagazine;
        Firing = characteristics.Firing != null ? characteristics.Firing : Firing;
        Reloading = characteristics.Reloading != null ? characteristics.Reloading : Reloading;
    
    }
}

public enum ShootingType { Single, Burst, Automat }