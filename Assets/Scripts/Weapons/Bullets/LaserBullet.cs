using UnityEngine;
using System;
using System.Collections;

public class LaserBullet : BulletController
{
    [SerializeField] GameObject tail;
    [SerializeField] float mod;
    bool stop = false;
    float i = 0.02f;

    private void Start()
    {
        //StartCoroutine(Tail());
    }
    protected override void Fly()
    {


        base.Fly();

    }

    private void Update()
    {
        
    }
    protected override void OnCollision(GameObject go)
    {
        if (go.TryGetComponent(out IHP hp))
        {
            hp.HP -= damage;
        }
    }

    IEnumerator Tail()
    {
        float d = timeToLife / speed;
        while (true)
        {
            var t = Instantiate(tail);
            t.transform.position = transform.position;
            t.transform.rotation = transform.rotation;
            t.GetComponent<LaserTail>().Init(timeToLife + i);
            i += 0.02f;
            yield return new WaitForSeconds(d / mod);
        }
    }
    
}
