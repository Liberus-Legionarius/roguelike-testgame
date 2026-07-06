using UnityEngine;
using UnityEngine.Localization.Settings;

public class BossDeath : MonoBehaviour, IEnemyDeath
{
    [SerializeField] int xp;
    public void Death()
    {
        GetComponentInParent<RoomController>().CreateElevator();
        GUIController.BossHealthImg.transform.parent.gameObject.SetActive(false);
        PlayerController.Instance.XP += xp;
        LevelController.Instance.BossDefeated();
        if (LevelController.Instance.IsLastLevel)
        {
            GameController.ChangeAchievStatus(Achievments.A_LevelPassed, true);
            GameController.LevelsPassed++;
            MenuController.EndGame(LocalizationSettings.StringDatabase.GetLocalizedString("InGame", "Win"), GameController.Win);
        }
        GameController.ChangeAchievStatus(Achievments.A_FirstStep, true);
        GameController.FloorsPassed++;
        GameController.EnemiesKilled++;
        Destroy(gameObject);
    }

    public void AddDrop(GameObject drop, int n, float c)
    { }
}
