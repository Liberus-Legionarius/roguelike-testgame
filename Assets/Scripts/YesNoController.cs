using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class YesNoController : MonoBehaviour
{
    [SerializeField] Button yes;
    [SerializeField] Button no;
    [SerializeField] TextMeshProUGUI text;
    public void Init(string txt, Action yesAction)
    {
        yes.onClick.AddListener(yesAction.Invoke);
        text.text = txt;
    }

    private void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
            no.onClick.Invoke();
    }

    public void OnCancel()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
            MainMenuController.YesNo = null;
        Destroy(transform.parent.gameObject);
    }
}
