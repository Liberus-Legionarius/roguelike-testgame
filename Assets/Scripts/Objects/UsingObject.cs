using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class UsingObject : MonoBehaviour
{
    [SerializeField] protected GameObject active;
    bool inZone = false;
    [HideInInspector] public UnityEvent onUse = new UnityEvent();
    [SerializeField] AudioClip use;
    protected bool canUse = true;

    GameObject activation;

    protected virtual void Start()
    {
        if(active != null)
        {
            if (!active.scene.IsValid())
                activation = Instantiate(active, transform.position, Quaternion.identity, transform);
            else activation = active;
                activation.SetActive(false);
        }   
    }

    virtual protected void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame && inZone)
        {
            onUse?.Invoke();
            GameController.SSource.PlayOneShot(use);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player" && canUse)
            Active(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            Active(false);
    }

    protected void Active(bool f)
    {
        inZone = f;
        if (activation != null)
        {
            activation.GetComponent<SpriteRenderer>().sortingOrder = GetComponent<SpriteRenderer>().sortingOrder;
            activation.SetActive(f);
        }

    }
}
