using UnityEngine;

public class ChangedObject : UsingObject
{
    [SerializeField] GameObject[] changeTo;
    private void Awake()
    {
        onUse.AddListener(Change);
    }

    void Change()
    {
        var diff = PlayerController.Instance.transform.position - transform.position;

        int i;

        if (diff.x > 0 && Mathf.Abs(diff.y) < 25)
            i = 0;
        else if (diff.x < 0 && Mathf.Abs(diff.y) < 25)
            i = 1;
        else if (diff.y > 0)
            i = 2;
        else i = 3;

        Instantiate(changeTo[i], transform.position, transform.rotation, transform.parent);
        Destroy(gameObject);
    }
}
