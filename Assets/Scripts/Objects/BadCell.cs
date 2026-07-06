using UnityEngine;

public class BadCell : MonoBehaviour
{
    [SerializeField] int damage;
    private void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
            PlayerController.Instance.HP -= damage;
    }
}
