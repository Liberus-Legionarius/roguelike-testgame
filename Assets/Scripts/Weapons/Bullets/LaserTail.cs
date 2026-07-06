using UnityEngine;

public class LaserTail : MonoBehaviour
{
    [SerializeField] float lifeTime;

    private void FixedUpdate()
    {
        lifeTime -= Time.deltaTime;
        if(lifeTime < 0 )
            Destroy(gameObject);
    }

    public void Init(float l)
    {
        lifeTime = l;
    }
}
