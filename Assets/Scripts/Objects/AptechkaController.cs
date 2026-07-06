using UnityEngine;

public class AptechkaController : DropObject
{
    protected override void Effect()
    {
        PlayerController.Instance.Aptechka++;
        base.Effect();
    }
}
