using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MouseController : MonoBehaviour
{
    [SerializeField] Image cursor;


    float stabilisation;
    float ergonomics;
    float defaultSize;
    float maxSize = 500;

    public Sprite CursorSpr
    {
        get => cursor.sprite;
        set
        {
            cursor.sprite = value;
        }
    }

    public static MouseController Instance { get; private set; }
    private void Awake()
    {
        if(Instance == null)
            Instance = this;
    }
    private void Start()
    {
        PlayerController.Instance.OnGunChanged += SetCursor;
        Cursor.visible = false;
    }

    private void FixedUpdate()
    {
        //var s = Mathf.Clamp(cursor.rectTransform.sizeDelta.x - stabilisation*Time.deltaTime, defaultSize, maxSize);
        //cursor.rectTransform.sizeDelta = new Vector2(s, s);
    }

    private void Update()
    {
        cursor.rectTransform.position = Mouse.current.position.value;
    }

    void SetCursor(Gun gun)
    {
        if(gun == null)
        {
            defaultSize = 0;
            cursor.rectTransform.sizeDelta = new Vector2(0,0);
            ergonomics = 0;
            stabilisation = 0;
            return;
        }
        defaultSize = (1 - gun.Accuracy) * maxSize;
        cursor.rectTransform.sizeDelta = new Vector2(defaultSize, defaultSize);
        ergonomics = 1 - gun.Ergonomics + 1;
        stabilisation = gun.Stabilisation;
    }

    public void FireEffect()
    {
        //var s = Mathf.Clamp(cursor.rectTransform.sizeDelta.x * ergonomics, defaultSize, maxSize);
        //cursor.rectTransform.sizeDelta = new Vector2(s, s);
    }


    
}
