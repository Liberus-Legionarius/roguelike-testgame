using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class LootObject : DestroyableObject
{
    [SerializeField] GameObject[] loot;
    [SerializeField] int[] amount;
    [SerializeField] bool willDestroy;
    
    bool wasLooted = false;

    private void Start()
    {
        List<GameObject> l = new List<GameObject>();
        List<int> a = new List<int>();

        for(int i = 0; i< loot.Length; i++)
        {
            if(Random.value < 0.35f)
            {
                l.Add(loot[i]);
                a.Add(amount[i]);
            }    
        }

        loot = l.ToArray();
        amount = a.ToArray();
    }

    protected override void DestroyEffect()
    {
        if (wasLooted)
            return;

        wasLooted = true;   

        for(int i = 0; i< loot.Length; i++)
        {
            int a = Random.Range(amount[i] - 2, amount[i] + 2);
            if (Random.value < 0.5f)
                a = 0;
            a = Mathf.Clamp(a, 0, int.MaxValue);

            for (int j = 0; j < a; j++)
                Instantiate(loot[i], transform.position, transform.rotation, transform);
        }

        if(willDestroy)
            base.DestroyEffect();
        else GetComponent<Collider2D>().enabled = false;
    }
}
