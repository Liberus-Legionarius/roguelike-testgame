using UnityEngine;

public class BoomTimer : MonoBehaviour
{
    [SerializeField] Transform factor;
    [SerializeField] float timeToExplode;
    [SerializeField] float power;
    [SerializeField] float radius;
    [SerializeField] int damage;
    [SerializeField] AudioClip boom;

    float timer = 0;
    void Start()
    {
        float pogreshnost = Random.Range(-0.2f, 0.2f);
        timeToExplode = timeToExplode + timeToExplode * pogreshnost;
    }

    private void FixedUpdate()
    {
        timer += Time.deltaTime;
        float size = timer/ timeToExplode;
        factor.localScale = new Vector3(size, size, 1);
        if(timer >= timeToExplode)
        {
            DefaultFunctions.Explode(transform.position, radius, power, damage);
            if(Random.value < 0.35f)
                GameController.SSource.PlayOneShot(boom);
            Destroy(gameObject);
        }
    }
}
