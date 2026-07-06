using UnityEngine;

public class MoneyController : DropObject
{
    protected override void Effect()
    {
        PlayerController.Instance.Money++;
        base.Effect();
    }
}
