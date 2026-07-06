using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class BossController : EnemyController
{
    [SerializeField] AudioResource bossTheme;
    Image healthImg;
    TextMeshProUGUI healthText;
    TextMeshProUGUI nameText;
    private void Start()
    {
        healthImg = GUIController.BossHealthImg;
        healthText = GUIController.BossHealthText;
        nameText = GUIController.BossNameText;
        nameText.text = title.GetLocalizedString();
        healthImg.transform.parent.gameObject.SetActive(true);
        HP = maxhp;
        LevelController.Instance.PlayBossTheme(bossTheme);
    }
    /*protected override bool CanBeDamaged()
    {
        return !attackType.CanAttack(player);
    }*/

    protected override void ExtraHpEffect()
    {
        healthImg.fillAmount = (float)HP / maxhp;
        healthText.text = $"{HP}/{maxhp}";
    }
}
