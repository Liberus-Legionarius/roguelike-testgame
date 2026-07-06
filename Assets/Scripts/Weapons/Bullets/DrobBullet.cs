using UnityEngine;

public class DrobBullet : BulletController
{
    [SerializeField] GameObject[] bullets;

    private void Start()
    {
        DefaultFunctions.Shuffle(bullets);
    }
    public override void Init(Gun gun, bool playerBullet, float angle)
    {
        float step = 30 * 1 - gun.Accuracy;
        for(int i = 0; i < bullets.Length; i++)
        {
            var bullet = Instantiate(bullets[i]);
            bullet.transform.position = transform.position;
            float a = angle + Random.Range(-step, step);
            bullet.GetComponent<BulletController>().Init(gun, playerBullet, a);
        }
    }
    public override void Init(int damage, float accuracy, bool playerBullet, float angle)
    {
        float step = 30 * 1 - accuracy;
        for (int i = 0; i < bullets.Length; i++)
        {
            var bullet = Instantiate(bullets[i]);
            bullet.transform.position = transform.position;
            float a = angle + Random.Range(-step, step);
            bullet.GetComponent<BulletController>().Init(damage, accuracy, playerBullet, a);
        }
    }
    protected override void Fly()
    {
        
    }
}
