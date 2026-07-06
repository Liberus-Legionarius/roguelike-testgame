using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class TurretConroller : MonoBehaviour, IGunner
{
    [SerializeField] Transform gun;
    [SerializeField] Animator rotationAnim;
    [SerializeField] GameObject bullet;
    [SerializeField] LayerMask targets;
    [SerializeField] float reload;
    [SerializeField] int damage;
    [SerializeField] float accuracy;
    [SerializeField] bool playerBullet;
    [SerializeField] AudioClip firing;
    float timer;
    float angle = 0;
    Transform goal;

    // Update is called once per frame
    void FixedUpdate()
    {
        timer += Time.deltaTime;
        angle = GetAngle();
        GunRotate();
        if (goal != null && timer >= reload)
            Fire();
    }

    public float GetAngle()
    { 
        Vector3 pos = new Vector3(transform.position.x + 999, transform.position.y + 999);
        Transform g = transform;
        var targets = Physics2D.OverlapCircleAll(transform.position, 999, this.targets);
        foreach(var t in targets)
        {
            if (Physics2D.Linecast(transform.position, t.transform.position, this.targets).collider == t)
            {
                if (Vector3.Distance(transform.position, t.transform.position) < Vector3.Distance(transform.position, pos))
                {
                    pos = t.transform.position;
                    g = t.transform;
                }
            }
        }

        if (pos == new Vector3(transform.position.x + 999, transform.position.y + 999))
        {
            goal = null;
            return this.angle;
        }
        goal = g;

        var dir = pos - gun.transform.position;
        float angle = Mathf.Rad2Deg * Mathf.Atan2(dir.y, dir.x);
        if (angle < 0)
            angle = angle + 360;
        return angle;
    }

    public void GunRotate()
    {
        if(rotationAnim != null)
        {
            if (angle <= 22 || angle >= 339)
                SetRotation(1, 0);
            else if (angle <= 67)
                SetRotation(1, -1);
            else if (angle <= 112)
                SetRotation(0, -1);
            else if (angle <= 157)
                SetRotation(-1, -1);
            else if (angle <= 202)
                SetRotation(-1, 0);
            else if (angle <= 247)
                SetRotation(-1, 1);
            else if(angle <= 292)
                SetRotation(0, 1);
            else SetRotation(1, 1);
        }
        
        gun.transform.localRotation = Quaternion.AngleAxis(angle, new Vector3(0, 0, 1));
    }

    void Fire()
    {
        timer = 0;
        var bullet = Instantiate(this.bullet);
        bullet.transform.position = transform.position + gun.transform.forward * 10;
        float aOffset = Random.Range((1 - accuracy) * -30f, (1 - accuracy) * 30);
        bullet.GetComponent<BulletController>().Init(damage, accuracy, playerBullet, angle + aOffset);
        GameController.SSource.PlayOneShot(firing, 0.65f);
    }

    void SetRotation(float x, float y)
    {
        rotationAnim.SetFloat("axisX", x);
        rotationAnim.SetFloat("axisY", y);
    }


}
