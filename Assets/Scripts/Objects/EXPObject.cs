using UnityEngine;

public class EXPObject : DestroyableObject
{
    [SerializeField] float radius;
    [SerializeField] float power;
    [SerializeField] int damage;

    protected override void DestroyEffect()
    {
        DefaultFunctions.Explode(transform.position, radius, power, damage);
        base.DestroyEffect();
    }
}
