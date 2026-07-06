using UnityEngine;

public class PatronsController : DropObject
{
    [SerializeField] MagazineType type;
    protected override void Effect()
    {
        PlayerController.Instance.FillGlobalMagazine(type);
        base.Effect();
    }
}
