using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class ClickableText : MonoBehaviour, IPointerUpHandler, IPointerMoveHandler, IPointerExitHandler, IPointerDownHandler, IPointerEnterHandler
{
    [SerializeField] Color colorDef;
    [SerializeField] Color colorActive;
    [SerializeField] Color colorClick;
    [SerializeField] AudioClip click;
    [SerializeField] AudioClip hover;

    public UnityEvent onClick;
    TextMeshProUGUI text;

    private void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        text.color = colorDef;
    }


    public void OnPointerUp(PointerEventData eventData)
    {
        onClick?.Invoke();
        if(click != null) 
            GameController.SSource.PlayOneShot(click);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        text.color = colorClick;
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        text.color = colorActive;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        text.color = colorDef;
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        GameController.SSource.PlayOneShot(hover);
    }
}
