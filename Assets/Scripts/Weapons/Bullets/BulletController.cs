using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] protected float speed;
    [SerializeField] protected float timeToLife;

    protected int damage;
    public int Damage { get { return damage; } }
    protected bool playerBullet;
    protected Vector2 direction;

    protected Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public virtual void Init(Gun gun, bool playerBullet, float angle)
    {
        this.damage = gun.Damage;
        this.playerBullet = playerBullet;
        float rad = angle * Mathf.Deg2Rad;
        direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        rb.MovePosition(rb.transform.forward * 15);
    }
    public virtual void Init(int damage, float accuracy, bool playerBullet, float angle)
    {
        this.damage = damage;
        this.playerBullet = playerBullet;
        float rad = angle * Mathf.Deg2Rad;
        direction = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        rb.MovePosition(rb.transform.forward * 15);
    }

    private void FixedUpdate()
    {
        Fly();
        timeToLife -= Time.deltaTime;
        if (timeToLife < 0)
        {
            TimeEnds();
        }
    }

    protected virtual void Fly()
    {
        rb.AddForce((direction * speed) - rb.linearVelocity, ForceMode2D.Impulse);
    }

    protected virtual void TimeEnds()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.TryGetComponent(out BulletController b) && !collision.TryGetComponent(out LaserTail l) && collision.gameObject.layer != 4)
        {
            if (!playerBullet && collision.gameObject.layer != 7)
            {
                OnCollision(collision.gameObject);
            }
            else if (playerBullet && collision.gameObject.tag != "Player")
            {
                OnCollision(collision.gameObject);
            }
        }
    }
    protected virtual void OnCollision(GameObject go)
    {
        if(go.TryGetComponent(out IHP hp))
        {
            hp.HP -= damage;
        }
        Destroy(gameObject);
    }
}

