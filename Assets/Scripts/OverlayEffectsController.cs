using System.Collections;
using UnityEngine;

public class OverlayEffectsController : MonoBehaviour
{
    [SerializeField] Color damaged;
    [SerializeField] Color defColor;
    MaterialPropertyBlock block;
    SpriteRenderer spr;

    Coroutine damagedEffect = null;

    private void Awake()
    {
        block = new MaterialPropertyBlock();
        spr = GetComponent<SpriteRenderer>();
    }
    public void Damaged(float lenght)
    {
        if(damagedEffect == null )
        {
            damagedEffect = StartCoroutine(DamagedEffect(lenght));
        }
    }

    IEnumerator DamagedEffect(float lenght)
    {
        spr.material.SetColor("_OverlayColor", damaged);
        yield return new WaitForSeconds(lenght);
        spr.material.SetColor("_OverlayColor", defColor);
        damagedEffect = null;
    }
}
