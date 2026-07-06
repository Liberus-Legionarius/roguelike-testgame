using UnityEngine;

public class CloseCombatEnemy : MonoBehaviour, IEnemyAttack
{
    [SerializeField] float bouncePower;
    [SerializeField] int damage;
    [SerializeField] Transform weapon;
    public int Damage { get =>  damage; set => damage = value; }
    public float BouncePower { get => bouncePower; }
    bool wasCollision = false;
    Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GetComponent<GroundEnemy>().OnChangedSide += ChangeSide;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            wasCollision = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            wasCollision = false;
        }
    }

    void ChangeSide(float x, float y)
    {
        weapon.localScale = new Vector3(x, 1, 1);
    }

    public bool CanAttack(PlayerController player)
    {
        if(wasCollision)
        {
            return true;
        }
        return false;
    }

    public void Attack(PlayerController player)
    {
        player.HP -= damage;
        rb.AddForce((transform.position - player.transform.position).normalized * bouncePower * 100);
        player.GetComponent<Rigidbody2D>().AddForce((player.transform.position - transform.position).normalized * bouncePower * 100);
    }
}
