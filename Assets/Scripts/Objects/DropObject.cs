using UnityEngine;

public class DropObject : MonoBehaviour
{
    [SerializeField] AudioClip taking;
    Rigidbody2D rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(DefaultFunctions.GetRandomDir() * Random.Range(500, 2000));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Effect();
        }
    }

    protected virtual void Effect()
    {
        GameController.SSource.PlayOneShot(taking);
        Destroy(gameObject);
    }
}
