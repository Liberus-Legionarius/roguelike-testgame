using UnityEngine;

public class TrophyStand : UsingObject
{
    Gun trophy;
    [SerializeField] GameObject cell;

    SpriteRenderer[] parts;

    private void Awake()
    {
        parts = cell.GetComponentsInChildren<SpriteRenderer>();
        onUse.AddListener(TakeTrophy);

        trophy = LevelController.Instance.GiveMeGun;

        trophy.FillGun(ref parts[0], ref parts[1], ref parts[2], ref parts[3], ref parts[4]);
    }


    void TakeTrophy()
    {
        if(trophy != null)
        {
            if (!PlayerController.Instance.PutInventory(trophy))
            {
                var g = PlayerController.Instance.TakeInventory();
                PlayerController.Instance.PutInventory(trophy);
                trophy = g;
                trophy.FillGun(ref parts[0], ref parts[1], ref parts[2], ref parts[3], ref parts[4]);
                return;
            }

            foreach (SpriteRenderer s in cell.GetComponentsInChildren<SpriteRenderer>())
            {
                s.sprite = null;
            }

            trophy = null;
        }
        else
        {
            trophy = PlayerController.Instance.TakeInventory();
            trophy.FillGun(ref parts[0], ref parts[1], ref parts[2], ref parts[3], ref parts[4]);
        }
    }
}
