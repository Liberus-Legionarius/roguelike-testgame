using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseController : MonoBehaviour
{
    static public BaseController Instance { get; private set; }

    void Start()
    {
        if (Instance == null)
            Instance = this;
        PlayerController.Instance.CanMove = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            Quit();
        }
    }

    public void Enter()
    {
        SceneManager.LoadScene(1);
    }

    public void Quit()
    {
        DefaultFunctions.Exit();
    }
}
