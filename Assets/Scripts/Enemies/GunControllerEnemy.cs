using UnityEngine;

public class GunControllerEnemy : GunController
{
    [SerializeField] float accuracyMod;
    [SerializeField] float damageDec;
    protected override void Start()
    {
        base.Start();
        playerBullet = false;
    }

    public override void SetGun(Gun gunData)
    {
        base.SetGun(gunData);
        accuracy *= accuracyMod;
        damage = Mathf.RoundToInt(damage * damageDec);
    }
}
