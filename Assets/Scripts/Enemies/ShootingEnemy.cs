using UnityEngine;
using UnityEngine.InputSystem;

public class ShootingEnemy : MonoBehaviour, IEnemyAttack, IGunner
{
    [SerializeField] protected GunController gun;
    public GunController Gun { get { return gun; } }
    [SerializeField] GunStructureType[] avaibleGuns;
    [SerializeField] protected int damage;
    [SerializeField] public GameObject gunBase;

    public int Damage { get { return damage; } set { damage = value; } }

    protected float angle;
    PlayerController player;
    int mask;

    private void Awake()
    {
        var death = GetComponent<IEnemyDeath>();
        if (avaibleGuns.Length > 0)
        {
            int n = Random.Range(0, avaibleGuns.Length);
            gun.SetGun(avaibleGuns[n].CreateGun());
            gun.CurGun.CurMagazine = gun.CurGun.Magazine;
        }
    }

    protected virtual void Start()
    {
        player = PlayerController.Instance;
        mask = ~((1 << 3) | (1 << 4) | (1 << 6) | (1 << 7) | (1 << 8) | (1 << 11) | (1 << 12));
        
    }
    public virtual void Attack(PlayerController player)
    {
        if (gun.CurGun.ShootingType == ShootingType.Automat)
            gun.Shooting = true;
        else gun.Fire(angle);
    }

    public virtual bool CanAttack(PlayerController player)
    {
        if (gun.CurGun != null && gun.CurGun.CurMagazine > 0)
        {
            RaycastHit2D hit = Physics2D.Linecast(transform.position, player.transform.position + new Vector3(0, 15), mask);
            if (hit.collider != null && hit.collider.gameObject == player.gameObject)
            {
                return true;
            }
        }
        else if (gun.CurGun != null && gun.CurGun.CurMagazine == 0 && !gun.IsReloading)
            gun.Reload();
        return false;
    }

    private void FixedUpdate()
    {
        angle = GetAngle();

        GunRotate();
    }

    public float GetAngle()
    {
        Vector3 pos = player.transform.position;
        var dir = pos - gun.transform.position;
        float angle = Mathf.Rad2Deg * Mathf.Atan2(dir.y, dir.x);
        if (angle < 0)
            angle = angle + 360;
        return angle;
    }

    public virtual void GunRotate()
    {
        if (angle >= 90 && angle <= 270)
        {
            gun.transform.localScale = new Vector3(1, -1, 1);
        }
        else gun.transform.localScale = new Vector3(1, 1, 1);
        gun.transform.localRotation = Quaternion.AngleAxis(angle, new Vector3(0, 0, 1));
    }

}
