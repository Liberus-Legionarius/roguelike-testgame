using TMPro;
using UnityEngine;

public class ElevatorObject : UsingObject
{
    [SerializeField] TextMeshProUGUI floorNumber;
    [SerializeField] bool isUsable;

    private void Awake()
    {
        onUse.AddListener(ToNextLevel);
    }

    protected override void Start()
    {
        base.Start();

        floorNumber.text = $"{LevelController.CurrentFloor + 1}";
    }

    void ToNextLevel()
    {
        if(isUsable)
        {
            LevelController.Instance.LoadNextFloor();
        }
    }

}