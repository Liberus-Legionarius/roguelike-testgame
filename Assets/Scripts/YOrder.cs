using UnityEngine;

public class YOrder : MonoBehaviour
{
    SpriteRenderer renderer;
    void Start()
    {
        renderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        renderer.sortingOrder = -(int)transform.position.y;
    }
}
