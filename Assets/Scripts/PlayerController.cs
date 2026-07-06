using NUnit.Framework;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class PlayerController : MonoBehaviour, IHP, IGunner
{
    public Character player;
    [SerializeField] GunController gun;
    public GunController Gun { get => gun; }
    [SerializeField] List<Gun> inventory = new List<Gun>();
    [SerializeField] BoxCollider2D closeWeapon;
    [SerializeField] Vector2[] closeWeaponPos;
    [SerializeField] Vector2[] gunPos;
    [SerializeField] GameObject gunBase;
    OverlayEffectsController overlayEffect;
    [SerializeField] AudioClip hit;
    [SerializeField] public AudioClip Hit
    {
        get => hit;
        set => hit = value;
    }
    static Dictionary<MagazineType, int> globalMagazine;
    static public Dictionary<MagazineType, int> GlobalMagazine { get { return globalMagazine; }}
    Camera cam;
    Animator anim;
    Rigidbody2D rb;
    Vector2 move;
    bool canDash = true;
    float angle = -90;
    int hp;
    float stamina;
    int money;
    int curWeapon = 0;
    Coroutine afterDash;
    AbstractActiveSkill activeSkill;
    public int CurWeapon
    {
        get => curWeapon;
        set
        {
            if(Inventory.Count(x => x != null)  > 0)
            {
                if (value < 0)
                    curWeapon = 2;
                else if (value > 2)
                    curWeapon = 0;
                else curWeapon = value;
            }
            
            OnGunChanged?.Invoke(Inventory[curWeapon]);
            if (gun.CurGun != null)
                OnReloadChanged(gun.CurGun.CurMagazine, gun.CurGun.Magazine);
            else OnReloadChanged(-1,-1);
        }
    }

    float timer = 1000;

    public float Stamina
    {
        get => stamina;
        set
        {
            float sPrev = stamina;
            stamina = Mathf.Clamp(value, 0f, player.MaxStamina);
            OnStaminaChanged?.Invoke(sPrev, stamina);
        }
    }

    int maxHp;
    public int MaxHp
    {
        get => maxHp;
        set
        {
            maxHp = Mathf.Clamp(value, player.MaxHp, int.MaxValue);
            OnHPChanged?.Invoke(hp, hp);
        }
    }

    public int HP
    {
        get => hp;
        set
        {
            if(timer > player.DamageDelay || value > hp)
            {
                if(hp > value)
                {
                    timer = 0;
                    overlayEffect.Damaged(player.DamageDelay);
                    GameController.SSource.PlayOneShot(Hit);
                }
                int hpPrev = hp;
                hp = Mathf.Clamp(value, 0, MaxHp);
                if (value <= 0)
                    OnDie?.Invoke();
                OnHPChanged?.Invoke(hpPrev, hp);
            }
        }
    }

    public int Money
    {
        get => money;
        set
        {
            money = Mathf.Clamp(value, 0, int.MaxValue);
            if (money >= 500)
                GameController.ChangeAchievStatus(Achievments.A_More, true);
            OnMoneyChanged?.Invoke(money);
        }
    }
    float speed = 0;
    public float Speed
    {
        get => speed;
        set => speed = value;
    }


    public bool CloseWeaponActive
    {
        get => closeWeapon.gameObject.activeSelf;
        set
        {
            gun.gameObject.SetActive(!value);
            closeWeapon.gameObject.SetActive(value);
        }
    }
    public List<Gun> Inventory { get => inventory; private set => inventory = value; }

    public float HpPercent { get => (float)hp/MaxHp; }
    public float StaminaPercent { get => (float)stamina / player.MaxStamina; }

    int aptechka = 5;
    public int Aptechka
    {
        get => aptechka;
        set
        {
            if (aptechka > value && HP < MaxHp)
                HP += 15;
            else if (aptechka > value && HP == MaxHp)
                aptechka++;
            aptechka = Mathf.Clamp(value, 0, 100);
            OnAptechkaChanged?.Invoke(aptechka);
        }
    }

    int xp = 0;
    public int XP
    {
        get => xp;
        set
        {
            int lvlWas = DefaultFunctions.GetLevel(xp);
            int lvlIs = DefaultFunctions.GetLevel(value);
            xp = value;
            if(lvlWas < lvlIs)
            {
                MaxHp = Mathf.RoundToInt(player.MaxHp * (1 + 0.1f * lvlIs));
            }
            GameController.XP = XP;
            OnXPChanged?.Invoke(value);
        }
    }

    static PlayerData? data = null;


    public event Action<int, int> OnHPChanged;
    public event Action<float, float> OnStaminaChanged;
    public event Action<int> OnAptechkaChanged;
    public event Action<Gun> OnGunChanged;
    public event Action<int, int> OnReloadChanged;
    public event Action<int> OnMoneyChanged;
    public event Action OnInventoryChanged;
    public event Action OnDie;
    public event Action<int> OnXPChanged;


    static public PlayerController Instance {  get; private set; }

    public bool CanMove {  get; set; } = true;
    private void Awake()
    {
        Instance = this;
        if(globalMagazine == null)
            globalMagazine = new Dictionary<MagazineType, int> { { MagazineType.Revolver, 0 }, { MagazineType.Pistolet, 0 }, { MagazineType.Shotgun, 0 }, { MagazineType.Rifle, 0 }, { MagazineType.Rocket, 0 } };
        GetComponent<GUIController>().Init();
        XP = GameController.XP;

        if (MaxHp == 0)
        {
            MaxHp = player.MaxHp;
        }
        if (data == null)
        {
            for (int i = 0; i < player.InventorySize; i++)
            {
                Inventory.Add(null);
            }
            Inventory[0] = player.BaseWeapon;
            player.BaseWeapon.CurMagazine = player.BaseWeapon.Magazine;
            data = new PlayerData(Inventory, MaxHp, player.MaxStamina, 0, Aptechka, 0);
        }
        
        CanMove = false;
        Speed = player.Speed;
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        move = Vector2.zero;
        cam = GetComponentInChildren<Camera>();
        overlayEffect = GetComponent<OverlayEffectsController>();
        activeSkill = GetComponent<AbstractActiveSkill>();

        Money = data.Value.money;
        HP = data.Value.hp;
        Stamina = data.Value.stamina;
        Inventory = data.Value.inventory;
        gun.SetGun(Inventory[data.Value.curGun]);
        CurWeapon = data.Value.curGun;
        gun.CurGun.CurMagazine = inventory[data.Value.curGun].Magazine;
        Aptechka = data.Value.aptechka;
        StartCoroutine(StaminaControl());
    }

    float closeAttckAftermatch = 2f;
    float timerCA = 0;


    public void Save()
    {
        data = new PlayerData(Inventory, HP, Stamina, money, Aptechka, CurWeapon);
        GameController.XP = XP;
    }

    public void Refresh()
    {
        data = null;
        globalMagazine = null;
        GameController.XP = XP;
    }

    public void OnMove(InputValue value)
    {
        if (!CanMove)
            return;
        move = value.Get<Vector2>();
    }

    public void OnDash(InputValue value)
    {
        if (Stamina > 0 && move != Vector2.zero && canDash)
        {
            rb.AddForce(move.normalized * player.Speed * 2000);
            Stamina -= 10;
            if(Stamina < 10)
                canDash = false;
            afterDash = StartCoroutine(AfterDash());
        }
            
    }

    IEnumerator StaminaControl()
    {
        while (true)
        {
            if(!canDash && Stamina >= player.MaxStamina / 5)
            {
                canDash = true;
                Speed = player.Speed;
            }
            else if (!canDash)
            {
                Speed = player.Speed / 2;
            }
            if (CanMove && afterDash == null && Stamina < player.MaxStamina)
            {
                Stamina += player.StaminaRegenerate * Time.deltaTime;
            }
            yield return new WaitForEndOfFrame();
        }
    }

    IEnumerator AfterDash()
    {
        yield return new WaitForSeconds(player.StaminaDelay);
        afterDash = null;
    }

    public void OnFire(InputValue value)
    {
        if (!CanMove || CloseWeaponActive || Inventory[CurWeapon] == null ||(gun.CurGun.TypeOfMagazine != MagazineType.Infinity && globalMagazine[gun.CurGun.TypeOfMagazine] == 0))
            return;
        if (Inventory[CurWeapon].ShootingType == ShootingType.Automat)
        {
            gun.Shooting = value.isPressed;
        }
        else if(value.isPressed)
        {
            gun.Fire(angle);
        }
    }

    public void OnReload()
    {
        if (!CanMove || CloseWeaponActive || (gun.CurGun.TypeOfMagazine != MagazineType.Infinity && globalMagazine[gun.CurGun.TypeOfMagazine] == 0))
            return;
        gun.Reload();
    }

    public void AfterReload()
    {
        OnReloadChanged?.Invoke(gun.CurGun.CurMagazine, Inventory[CurWeapon].Magazine);
    }

    public void OnChangeWeapon(InputValue value)
    {
        if (!CanMove)
            return;
        var delta = value.Get<Vector2>();

        Speed = player.Speed;
        CurWeapon += (int)delta.y;
    }

    public void OnHeal()
    {
        if (!CanMove)
            return;
        if (Aptechka > 0 && MaxHp > HP)
        {
            Aptechka--;
        }
    }
    public void AfterFire()
    {
        OnReloadChanged?.Invoke(gun.CurGun.CurMagazine, Inventory[CurWeapon].Magazine);
    }

    public void OnInventory()
    {
        GetComponent<GUIController>().InventoryOpen();
        OnInventoryChanged?.Invoke();
    }

    public void OnCloseAttack()
    {
        if(timerCA >= closeAttckAftermatch && !anim.GetBool("closeAttack"))
        {
            timerCA = 0;
            anim.SetBool("closeAttack", true);
        }
    }
    public void OnActiveSkill()
    {
        activeSkill.Use();
    }
    void FixedUpdate()
    {
        if (!CanMove)
            return;
        Move();
        GunRotate();

        if (Inventory[CurWeapon] != gun.CurGun)
        {
            OnGunChanged?.Invoke(Inventory[CurWeapon]);
            if(gun.CurGun != null)
                OnReloadChanged?.Invoke(gun.CurGun.CurMagazine, gun.CurGun.Magazine);
            else OnReloadChanged?.Invoke(-1, -1);
        }

        timer += Time.deltaTime;
        timerCA += Time.deltaTime;
    }
    void Update()
    {
        if (!CanMove)
            return;
        angle = GetAngle();
    }

    

    void Move()
    {
        // rb.linearVelocity = move.normalized * player.Speed;
        rb.AddForce(((move.normalized * speed) - rb.linearVelocity) * 100);
        if (move != Vector2.zero)
        {
            anim.SetFloat("isMove", 1);
        }
        else anim.SetFloat("isMove", -1);

        if(angle >= 0 && angle < 180)
        {
            gun.ChangeOrder(GetComponent<SpriteRenderer>().sortingOrder -1);
            anim.SetFloat("axisY", -1);
        }
        else
        {
            gun.ChangeOrder(GetComponent<SpriteRenderer>().sortingOrder + 1);
            anim.SetFloat("axisY", 1);
        }
        Vector3 pos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var dir = pos - transform.position;
        float angleL = Mathf.Rad2Deg * Mathf.Atan2(dir.y, dir.x);
        if (angleL < 0)
            angleL = angleL + 360;

        if (angleL >= 90 && angleL < 270)
        {
            anim.SetFloat("axisX", -1);
            closeWeapon.transform.localPosition = closeWeaponPos[0];
            gun.transform.parent.localPosition = gunPos[0];
        }
        else if(angle < 90 || angle >=270)
        {
            anim.SetFloat("axisX", 1);
            closeWeapon.transform.localPosition = closeWeaponPos[1];
            gun.transform.parent.localPosition = gunPos[1];
        }
        /*if (move != Vector2.zero)
        {
            anim.SetFloat("isMove", 1);
            if (move.x > 0)
                anim.SetFloat("axisX", 1);
            else if (move.x < 0)
                anim.SetFloat("axisX", -1);
        }
        else
        {
            anim.SetFloat("isMove", -1);
            if (angle < 90 || angle > 270)
                anim.SetFloat("axisX", 1);
            else
                anim.SetFloat("axisX", -1);
        }

        if (angle < 180)
        {
            anim.SetFloat("axisY", -1);
        }
        else
        {
            anim.SetFloat("axisY", 1);
        }*/

    }

    public void GunRotate()
    {
        if (angle >= 90 && angle <= 270)
        {
            gun.transform.localScale = new Vector3(1, -1, 1);
        }
        else gun.transform.localScale = new Vector3(1, 1, 1);
        gun.transform.localRotation = Quaternion.AngleAxis(angle, new Vector3(0, 0, 1));
    }

    public float GetAngle()
    {
        Vector3 pos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        var dir = pos - gun.transform.position;
        float angle = Mathf.Rad2Deg * Mathf.Atan2(dir.y, dir.x);
        if (angle < 0)
            angle = angle + 360;
        return angle;
    }


    public bool PutInventory(Gun g)
    {
        for(int i = 0; i < inventory.Count; i++)
        {
            if(inventory[i] == null)
            {
                inventory[i] = g;
                return true;
            }
        }
        return false;
    }

    public Gun TakeInventory()
    {
        var g = Inventory[CurWeapon];
        Inventory[CurWeapon] = null;
        
        OnGunChanged?.Invoke(null);
        return g;
    }

    public void ThrowInventory(int id)
    {
        var g = inventory[id];
        Inventory[id] = null;
        Money += g.Price/2;
        if(id == CurWeapon)
            OnGunChanged?.Invoke(null);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out IHP hp))
        {
            hp.HP -= player.CloseDamage;
        }
    }
    public void FillGlobalMagazine(MagazineType type)
    {
        globalMagazine[type] += (int)type;
        if(gun.CurGun != null)
            OnReloadChanged(gun.CurGun.CurMagazine, Inventory[CurWeapon].Magazine);
        else OnReloadChanged(-1, -1);
    }
}

public interface IGunner
{
    float GetAngle();
    void GunRotate();
}


public struct PlayerData
{
    public List<Gun> inventory;
    public int hp;
    public float stamina;
    public int money;
    public int aptechka;
    public int curGun;

    public PlayerData(List<Gun> i, int h, float s, int m, int a, int g)
    {
        inventory = i; hp = h; stamina = s; money = m; aptechka = a; curGun = g; ;
    }
}

public enum MagazineType { Revolver = 6, Pistolet = 12, Shotgun = 4, Rifle = 5, Rocket = 1, Infinity = int.MaxValue, Null = 0 }
