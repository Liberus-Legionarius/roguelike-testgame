using UnityEngine;
using UnityEngine.Analytics;

public class GunControllerPlayer : GunController
{
    PlayerController player;

    override protected void Start()
    {
        base.Start();
        player = PlayerController.Instance;
        player.OnGunChanged += SetGun;
        playerBullet = true;
    }

    protected override void AfterReload()
    {
        if(magazineType != MagazineType.Infinity)
            CurGun.CurMagazine = Mathf.Clamp(CurGun.CurMagazine, 0, PlayerController.GlobalMagazine[magazineType]);
        player.AfterReload();
    }
    protected override void AfterFire()
    {
        base.AfterFire();
        if(magazineType != MagazineType.Infinity)
            PlayerController.GlobalMagazine[magazineType]--;
        player.AfterFire();
    }

    public override void SetGun(Gun gunData)
    {
        //if(gunData != null) 
            //gunData.ModificateDamage(DefaultFunctions.GetLevel(PlayerController.Instance.XP));
        base.SetGun(gunData);

        if(player != null) 
            player.Speed -= speedDebuff * player.Speed;
    }
}
