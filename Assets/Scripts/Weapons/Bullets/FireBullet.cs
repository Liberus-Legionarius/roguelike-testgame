using UnityEngine;

public class FireBullet : BulletController
{
    [SerializeField] float acurance;
    [SerializeField] Sprite[] spriteVariants;

    private void Start()
    {
        GetComponent<SpriteRenderer>().sprite = spriteVariants[Random.Range(0, spriteVariants.Length)];
    }

    public override void Init(Gun gun, bool playerBullet, float angle)
    {
        float a = Random.Range(-acurance, acurance);
        base.Init(gun, playerBullet, angle + a);
        rb.AddForce(direction * speed, ForceMode2D.Impulse);
        rb.AddTorque(Random.Range(-50,50));
    }
    public override void Init(int damage, float accuracy, bool playerBullet, float angle)
    {
        float a = Random.Range(-acurance, acurance);
        base.Init(damage, accuracy, playerBullet, angle + a);
        rb.AddForce(direction * speed, ForceMode2D.Impulse);
        rb.AddTorque(Random.Range(-50, 50));
    }

    protected override void Fly()
    {
        
    }
}
