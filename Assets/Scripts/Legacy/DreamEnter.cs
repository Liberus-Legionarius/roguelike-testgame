using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DreamEnter : MonoBehaviour
{
    bool inZone = false;

    private void Update()
    {
        if(Keyboard.current.eKey.wasPressedThisFrame && inZone)
        {
            SceneManager.LoadScene(1);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            inZone = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
            inZone = false;
    }
}
