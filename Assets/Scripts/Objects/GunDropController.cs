using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class GunDropController : DropObject
{
    [SerializeField] SpriteRenderer barrelObj;
    [SerializeField] SpriteRenderer handleObj;
    [SerializeField] SpriteRenderer magazineObj;
    [SerializeField] SpriteRenderer buttObj;
    [SerializeField] SpriteRenderer extraObj;
    Gun gun;
    public Gun Gun { get { return gun; } set => gun = value; }
    public void SetGun(Gun gun)
    {
        this.gun = gun;
        this.gun.CurMagazine = 0;
        gun.FillGun(ref barrelObj, ref handleObj, ref magazineObj, ref buttObj, ref extraObj);
    }
    protected override void Effect()
    {
        if(PlayerController.Instance.PutInventory(gun));
            base.Effect();
    }
}
