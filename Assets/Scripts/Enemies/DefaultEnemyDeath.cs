using System.Linq;
using UnityEngine;

public class DefaultEnemyDeath : MonoBehaviour, IEnemyDeath
{
    [SerializeField] GameObject[] possibleDrop;
    [SerializeField] int[] amount;
    [SerializeField] float[] dropChance;
    [SerializeField] int xp;
    public virtual void Death()
    { 
        for(int i = 0; i < possibleDrop.Length; i++)
        {
            if (Random.value < dropChance[i])
            {
                int a = Random.Range(0, amount[i] + 1);
                for (int j = 0; j < a; j++)
                {
                    Instantiate(possibleDrop[i], transform.position, Quaternion.identity, transform.parent);
                }
            }
        }

        if(TryGetComponent(out ShootingEnemy se) && se is not BossShootAndBoomAttack && Random.value < 0.5f)
        {
            var g = Instantiate(se.gunBase, transform.parent);
            g.GetComponent<GunDropController>().SetGun(se.Gun.CurGun);
            g.transform.position = transform.position;
        }

        PlayerController.Instance.XP += xp;

        GameController.EnemiesKilled++;
        
        Destroy(gameObject);
    }
    public void AddDrop(GameObject drop, int n, float chance)
    {
        var d = possibleDrop.ToList();
        d.Add(drop);
        possibleDrop = d.ToArray();

        var nn = amount.ToList();
        nn.Add(n);
        amount = nn.ToArray();

        var c = dropChance.ToList();
        c.Add(chance);
        dropChance = c.ToArray();
    }
}
