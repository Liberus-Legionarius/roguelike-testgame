using UnityEngine;

public class KiraActiveSkill : AbstractActiveSkill
{
    [SerializeField] GameObject turret;
    GameObject createdTurret;
    protected override void Active()
    {
        createdTurret = Instantiate(turret, transform.position, Quaternion.identity, null);
    }
    protected override void DisActive()
    {
        if( createdTurret != null )
            Destroy( createdTurret );
    }
}
