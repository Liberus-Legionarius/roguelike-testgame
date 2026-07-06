using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] Sprite[] frameOn;
    [SerializeField] Sprite[] frameDef;
    [SerializeField] Sprite[] frameBlock;
    [SerializeField] float moveX;
    float startX;
    Coroutine moving;
    Image[] frameObjs;
    bool isMovable = true;
    bool isActive = true;

    private void Start()
    {
        startX = transform.position.x;
        if(moveX == 0 ) 
            isMovable = false;
        else moveX += startX;
        frameObjs = GetComponentsInChildren<Image>().Where(x => x.gameObject != gameObject).ToArray();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isMovable && isActive)
        {

            if (moving != null)
            {
                StopCoroutine(moving);
                moving = null;
            }
            moving = StartCoroutine(Move(moveX));
        }
        if(isActive)
        {
            for (int i = 0; i < frameOn.Length; i++)
            {
                frameObjs[i].sprite = frameOn[i];
            }
        }
        
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (isMovable && isActive)
        {
            if (moving != null)
            {
                StopCoroutine(moving);
                moving = null;
            }
            moving = StartCoroutine(Move(startX));
        }
        if(isActive)
        {
            for (int i = 0; i < frameDef.Length; i++)
            {
                frameObjs[i].sprite = frameDef[i];
            }
        }
        
    }

    IEnumerator Move(float end)
    {
        float start = transform.position.x;

        float t = 0;

        var eV = new Vector2(end, transform.position.y);
        var eS = new Vector2(start, transform.position.y);

        while(t < 1)
        {
            t += Time.deltaTime * 10;
            transform.position = Vector2.Lerp(eS, eV, t);
            yield return new WaitForEndOfFrame();
        }
        moving = null;
    }

    public void Active(bool f)
    {
        isActive = f;
        var t = GetComponentInChildren<ClickableText>();
        var b = GetComponentInChildren<Button>();
        if(!f)
        {
            for (int i = 0; i < frameBlock.Length; i++)
            {
                frameObjs[i].sprite = frameBlock[i];
            }
        }
        else
        {
            for (int i = 0; i < frameDef.Length; i++)
            {
                frameObjs[i].sprite = frameDef[i];
            }
        }
        if(b != null) 
            b.interactable = f;
    }
}
