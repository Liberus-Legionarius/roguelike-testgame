using System.Collections;
using System.Threading;
using UnityEngine;

public class PlazmaBullet : BombBullet
{
    [SerializeField] float stopTime;
    bool end = false;
    Vector2 brake;
    protected override void TimeEnds()
    {
        end = true;
        brake = -rb.linearVelocity / stopTime * rb.mass;
    }

    protected override void Fly()
    {
        if(!end) 
            base.Fly();
        else
        {
            rb.AddForce(brake);
            if(rb.linearVelocity.magnitude < 5)
                base.TimeEnds();
        }
    }

    IEnumerator Ending()
    {
        float s = speed / 100;
        while(speed > 0)
        {
            speed -= s;
            yield return new WaitForSeconds(stopTime/100);
        }
        base.TimeEnds();
    }    
    
}
