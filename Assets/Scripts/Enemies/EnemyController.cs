using System;
using UnityEngine;
using UnityEngine.Localization;

public class EnemyController : MonoBehaviour, IHP
{
    [SerializeField] protected int maxhp;
    [SerializeField] protected LocalizedString title;
    [SerializeField] AudioClip hit;
    public AudioClip Hit
    {
        get => hit;
        set => hit = value;
    }
    protected IEnemyMove moving;
    protected IEnemyAttack attackType;
    protected IEnemyDeath deathType;
    OverlayEffectsController overlayEffect;

    public event Action<EnemyController> OnEnemyDeath;

    int hp;
    public int HP
    {
        get => hp;
        set
        {
            if(CanBeDamaged())
            {
                if (hp > value)
                {
                    GameController.SSource.PlayOneShot(hit);
                    overlayEffect.Damaged(1);
                }
                hp = Mathf.Clamp(value, 0, maxhp);
            }
                
            if (hp == 0)
            {
                OnEnemyDeath?.Invoke(this);
                deathType.Death();
            }
            ExtraHpEffect();
        }
    }

    public void OtherDeath()
    {
        OnEnemyDeath?.Invoke(this);
    }

    protected virtual bool CanBeDamaged()
    {
        return true;
    }

    protected virtual void ExtraHpEffect()
    {

    }
    

    protected PlayerController player;
    bool[,] room;
    public bool[,] Room { get => room; }

    private void Awake()
    {
        player = PlayerController.Instance;
        moving = GetComponent<IEnemyMove>();
        attackType = GetComponent<IEnemyAttack>();
        deathType = GetComponent<IEnemyDeath>();
        overlayEffect = GetComponent<OverlayEffectsController>();
        timer = 0.75f + UnityEngine.Random.Range(-0.5f, 0.5f);
    }

    float timer;

    private void FixedUpdate()
    {
        if(timer > 0f)
        {
            timer -= Time.deltaTime;
            return;
        }
        moving.Move(player);
        if(attackType.CanAttack(player))
            attackType.Attack(player);
    }

    public void Init(bool[,] room)
    {
        this.room = room;
        hp = maxhp;
        moving.InitMap(room);
    }

}

public interface IEnemyMove
{
    float Speed { get; set; }
    void Move(PlayerController player);
    void InitMap(bool[,] room);
}

public interface IEnemyAttack
{
    int Damage { get; set; }
    void Attack(PlayerController player);
    bool CanAttack(PlayerController player);
}

public interface IEnemyDeath
{
    void Death();
    void AddDrop(GameObject drop, int n, float c);
}
