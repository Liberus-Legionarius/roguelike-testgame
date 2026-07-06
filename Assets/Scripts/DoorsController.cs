using UnityEngine;
using UnityEngine.Rendering;

public class DoorsController : MonoBehaviour
{
    public Vector3 tp;

    bool open = true;
    public bool Open { get => open; set => open = value; }

    public Vector3 TeleportPos 
    { 
        get => tp; 
        set
        {
            float power = 100;
            Vector3 offset = Vector3.zero;
            if (Id.x == 2)
                offset = Vector3.right * power;
            else if (Id.x == 0)
                offset = Vector3.left * power;
            else
            {
                 if(Id.y == 2)
                    offset = Vector3.down * power;
                else offset = Vector3.up * power;
            }

            tp = value + offset;
        } 
    }

    public Vector2Int Id { get; private set; }

    public GameObject Orig {  get; private set; }

    EdgeCollider2D block;
    Animator anim;

    private void Start()
    {
        block = GetComponent<EdgeCollider2D>();
        anim = GetComponent<Animator>();
    }

    public void Init(Vector2Int id, GameObject orig)
    {
        Id = id;
        Orig = orig;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && open)
        {
            anim.SetBool("open", true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player" && open)
        {
            anim.SetBool("open", false);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Player" && open)
        {
            PlayerController.Instance.transform.position =TeleportPos;
        }
    }
}
