using Unity.VisualScripting;
using UnityEngine;

public class ChestObject : UsingObject
{
    [SerializeField] Sprite opened;
    Gun gun; 
    [SerializeField] GameObject cell;

    SpriteRenderer[] parts;
    SpriteRenderer sr;

    protected override void Start()
    {
        base.Start();
        sr = GetComponent<SpriteRenderer>();
        onUse.AddListener(OpenChest);
        parts = cell.GetComponentsInChildren<SpriteRenderer>();
        gun = LevelController.Instance.GiveMeGun;
        gun.FillGun(ref parts[0], ref parts[1], ref parts[2], ref parts[3], ref parts[4]);
        cell.SetActive(false);
    }

    void OpenChest()
    {
        if (sr.sprite == opened)
        {
            if (gun != null)
            {
                if (!PlayerController.Instance.PutInventory(gun))
                {
                    return;
                }

                foreach (SpriteRenderer s in cell.GetComponentsInChildren<SpriteRenderer>())
                {
                    s.sprite = null;
                }

                gun = null;
                canUse = false;
                Active(false);
            }
        }
        else
        {
            sr.sprite = opened;
            cell.SetActive(true);
        }

    }

}
