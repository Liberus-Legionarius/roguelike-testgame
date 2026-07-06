using UnityEngine;

public class DestroyableObject : MonoBehaviour, IHP
{
    [SerializeField] Sprite[] destroyPhases;
    [SerializeField] int maxHp;
    [SerializeField] bool lastSpriteReserved;
    [SerializeField] AudioClip hit;
    public AudioClip Hit
    {
        get => hit;
        set => hit = value;
    }
    int hp;
    SpriteRenderer rend;
    private void Awake()
    {
        rend = GetComponent<SpriteRenderer>();
        HP = maxHp;
    }

    public int HP
    {
        get => hp;
        set
        {
            if (hp > value)
                GameController.SSource.PlayOneShot(hit);
            hp = Mathf.Clamp(value, 0, maxHp);
            if(hp == 0)
            {
                DestroyEffect();
            }
            int curPhase;
            if (destroyPhases.Length > 0)
                curPhase = hp / (maxHp / destroyPhases.Length);
            else curPhase = 0;
            if (lastSpriteReserved)
            {
                if (hp == 0)
                    rend.sprite = destroyPhases[0];
                else rend.sprite = destroyPhases[Mathf.Clamp(curPhase, 1, destroyPhases.Length - 1)];
            }
            else if(destroyPhases.Length > 0) 
                rend.sprite = destroyPhases[Mathf.Clamp(curPhase, 0, destroyPhases.Length - 1)];
        }
    }

    virtual protected void DestroyEffect()
    {
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            HP -= collision.gameObject.GetComponent<BulletController>().Damage;
        }
    }

}
