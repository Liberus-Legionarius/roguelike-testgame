using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GunController : MonoBehaviour
{
    [SerializeField] SpriteRenderer barrelObj;
    [SerializeField] SpriteRenderer handleObj;
    [SerializeField] SpriteRenderer magazineObj;
    [SerializeField] SpriteRenderer buttObj;
    [SerializeField] SpriteRenderer extraObj;
    [SerializeField] Image reloadImg;
    [SerializeField] TextMeshProUGUI mode;

    protected int damage;
    ShootingType shootingType;
    float fireDelay;
    float fireBurstDelay;
    int fireBurstDuration;
    int magazine;
    protected float speedDebuff;
    float reloadDelay;
    protected float accuracy;
    float ergonomics;
    float stabilisation;
    GameObject bulletType;
    protected bool playerBullet;
    protected MagazineType magazineType;

    public bool Shooting { get; set; }

    float otdacha = 0;

    Gun gunData;
    public Gun CurGun { get => gunData; }

    Coroutine reload;
    Coroutine delay;
    Coroutine firing;

    public bool IsReloading { get => reload != null; }

    IGunner gunner;

    virtual protected void Start()
    {
        gunner = transform.parent.parent.GetComponent<IGunner>();
    }

    private void FixedUpdate()
    {
        otdacha = Mathf.Clamp(otdacha - Time.deltaTime, 0, 30);
        if (shootingType == ShootingType.Automat && Shooting)
        {
            Fire(gunner.GetAngle());
        }
    }

    public void Fire(float angle)
    {
        if (gunData == null)
            return;
        if (CurGun.CurMagazine > 0 && delay == null)
        {
            if (shootingType == ShootingType.Single || shootingType == ShootingType.Automat)
            {
                CurGun.CurMagazine--;
                var bullet = Instantiate(bulletType);
                bullet.transform.position = transform.position + transform.forward * 5;
                float aOffset = Random.Range((1 - accuracy) * -30f - otdacha, (1 - accuracy) * 30 + otdacha);
                otdacha += 1 - ergonomics + 1;
                bullet.GetComponent<BulletController>().Init(damage, accuracy, playerBullet, angle + aOffset);
                delay = StartCoroutine(Delay(fireDelay));
                AfterFire();
            }
            else if (shootingType == ShootingType.Burst && firing == null)
            {
                firing = StartCoroutine(Firing());
            }
        }
        else if (CurGun.CurMagazine == 0)
        {
            if (reload == null)
                Reload();
        }
    }

    IEnumerator Firing()
    {
        for(int i = 0; i < fireBurstDuration; i++)
        {
            if(CurGun.CurMagazine == 0)
            {
                firing = null;
                break;
            }
            CurGun.CurMagazine--;
            var bullet = Instantiate(bulletType);
            bullet.transform.position = transform.position;
            float aOffset = Random.Range((1 - accuracy) * -30f - otdacha, (1 - accuracy) * 30 + otdacha);
            otdacha += 1 - ergonomics + 1;
            bullet.GetComponent<BulletController>().Init(gunData, playerBullet, gunner.GetAngle() + aOffset);
            AfterFire();
            yield return new WaitForSeconds(fireDelay);
        }
        if (CurGun.CurMagazine > 0)
            delay = StartCoroutine(Delay(fireBurstDelay));
        firing = null;
    }

    protected virtual void AfterFire() 
    {
        GameController.SSource.PlayOneShot(CurGun.Firing, 0.45f);
    }

    IEnumerator Delay(float timer)
    {
        if (reload != null)
        {
            StopCoroutine(reload);
            reload = null;
        }

        float a = 0;
        mode.text = "D";
        while (a < timer)
        {
            reloadImg.fillAmount = a / timer;
            a += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        reloadImg.fillAmount = 0;
        mode.text = "";
        delay = null;
    }

    public void Reload()
    {
        if (gunData == null || firing != null)
            return;
        if (reload == null && CurGun.CurMagazine < CurGun.Magazine)
        {
            reload = StartCoroutine(Reloading());
        }
    }

    IEnumerator Reloading()
    {
        if (delay != null)
        {
            StopCoroutine(delay);
            delay = null;
        }
        if (this is GunControllerPlayer)
            GameController.SSource.PlayOneShot(CurGun.Reloading, 0.5f);
        float a = 0;
        mode.text = "R";
        while (a < reloadDelay)
        {
            reloadImg.fillAmount = a / reloadDelay;
            a += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }
        reloadImg.fillAmount = 0;
        CurGun.CurMagazine = gunData.Magazine;
        mode.text = "";
        AfterReload();
        reload = null;
    }


    protected virtual void AfterReload() { }

    public virtual void SetGun(Gun gunData)
    {
        if (reload != null)
        {
            StopCoroutine(reload);
            reload = null;
        }
        if( delay != null)
        {
            StopCoroutine(delay);
            delay = null;
        }
        if (firing != null)
        {
            StopCoroutine(firing);
            firing = null;
        }
        reloadImg.fillAmount = 0;
        mode.text = "";

        this.gunData = gunData;

        if (gunData == null)
        {
            barrelObj.sprite = null;
            handleObj.sprite = null;
            magazineObj.sprite = null;
            buttObj.sprite = null;
            extraObj.sprite = null;
            return;
        }
        damage = gunData.Damage;
        shootingType = gunData.ShootingType;
        fireDelay = gunData.FireDelay;
        fireBurstDelay = gunData.FireBurstDelay;
        fireBurstDuration = gunData.FireBurstDuration;
        magazine = gunData.Magazine;
        speedDebuff = gunData.SpeedDebuff;
        reloadDelay = gunData.ReloadDelay;
        accuracy = gunData.Accuracy;
        ergonomics = gunData.Ergonomics;
        stabilisation = gunData.Stabilisation;
        bulletType = gunData.BulletType;
        magazineType = gunData.TypeOfMagazine;

        gunData.FillGun(ref barrelObj, ref handleObj, ref magazineObj, ref buttObj, ref extraObj);
    }

    public void ChangeOrder(int order)
    {
        barrelObj.sortingOrder = order;
        handleObj.sortingOrder = order;
        magazineObj.sortingOrder = order;
        buttObj.sortingOrder = order;
        extraObj.sortingOrder = order;
    }
}
