using UnityEngine;

public class BombBullet : BulletController
{
    [SerializeField] float radius;
    [SerializeField] float power;
    [SerializeField] AudioClip boom;

    protected override void Fly()
    {
        rb.AddForce((direction * speed) - rb.linearVelocity, ForceMode2D.Force);
    }

    protected override void TimeEnds()
    {
        DefaultFunctions.Explode(transform.position, radius, power, damage);
        base.TimeEnds();
    }

    protected override void OnCollision(GameObject go)
    {
        DefaultFunctions.Explode(transform.position, radius, power, damage);
        GameController.SSource.PlayOneShot(boom);
        base.OnCollision(go);
    }
}
