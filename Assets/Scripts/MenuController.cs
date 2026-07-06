using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [SerializeField] GameObject menu;
    [SerializeField] GameObject endGame;
    [SerializeField] TextMeshProUGUI floorN;
    [SerializeField] Image darkness;
    Vignette vignette;
    Vignette damaged;
    ChromaticAberration auch;
    Volume volRed;

    Coroutine vignetteCntrl = null;
    Coroutine damagedEffectVignette = null;
    Coroutine damagedEffect = null;

    static GameObject endGameStat;

    void Start()
    {
        GetComponents<Volume>()[0].profile.TryGet(out vignette);
        volRed = GetComponents<Volume>()[1];
        volRed.profile.TryGet(out damaged);
        GetComponents<Volume>()[0].profile.TryGet(out auch);
        PlayerController.Instance.OnHPChanged += DamagedEffect;
        PlayerController.Instance.OnDie += Died;
        StartCoroutine(Starting());
        endGameStat = endGame;
    }

    IEnumerator Starting()
    {
        floorN.text = $"{LevelController.CurrentFloor+1}";
        float a = 0;
        var floorT = floorN.transform.parent.GetChild(0).GetComponent<TextMeshProUGUI>();
        while (a <1)
        {
            a += Time.deltaTime;
            floorN.color = new Color(1,1,1,a);
            floorT.color = floorN.color;
            yield return new WaitForEndOfFrame();
        }
        floorN.color = Color.white;
        yield return new WaitForSeconds(1.5f);
        while(a > 0)
        {
            a -= Time.deltaTime;
            floorN.color = new Color(1, 1, 1, a);
            floorT.color = floorN.color;
            yield return new WaitForEndOfFrame();
        }
        floorN.color = new Color(1,1,1,0);
        a = 1;
        while (a > 0)
        {
            a -= Time.deltaTime;
            darkness.color = new Color(0,0,0, a);
            floorT.color = floorN.color;
            yield return new WaitForEndOfFrame();
        }
        darkness.gameObject.SetActive(false);
        PlayerController.Instance.CanMove = true;
    }

    void Died()
    {
        GameController.Deaths++;
        EndGame(LocalizationSettings.StringDatabase.GetLocalizedString("InGame", "Lose"), GameController.Lose);
    }

    public static void EndGame(string endText, AudioClip sound)
    {
        GameController.MSource.Pause();
        GameController.SSource.PlayOneShot(sound);
        GUIController.ToHide.SetActive(false);
        endGameStat.SetActive(true);
        endGameStat.GetComponentInChildren<TextMeshProUGUI>().text = endText;
        PlayerController.Instance.CanMove = false;
        Time.timeScale = 0;
    }

    void DamagedEffect(int prevHp, int hp)
    {
        if ((float)hp < PlayerController.Instance.player.MaxHp * 0.2f)
        {
            if (damagedEffectVignette == null)
                damagedEffectVignette = StartCoroutine(LowHpVignette());
        }
        else
        {
            if (damagedEffectVignette != null)
                StopCoroutine(damagedEffectVignette);
            damagedEffectVignette = null;
            StartCoroutine(HpRefilled());
        }

        if(hp < prevHp)
        {
            if(damagedEffect != null)
            {
                StopCoroutine(damagedEffect);
                damagedEffect = null;
            }
            damagedEffect = StartCoroutine(DamagedEffect());
        }
    }

    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.pKey.wasPressedThisFrame)
        {
            Pause();
        }
    }

    public void Pause()
    {
        if(endGame.activeSelf || (!PlayerController.Instance.CanMove && !menu.activeSelf))
            return;
        if (Time.timeScale == 1)
        {
            Time.timeScale = 0;
            GUIController.ToHide.SetActive(false);
        }
        else
        {
            Time.timeScale = 1;
            GUIController.ToHide.SetActive(true);
        }
        if (vignetteCntrl != null)
            StopCoroutine(vignetteCntrl);
        vignetteCntrl = StartCoroutine(ChangeVignette());
    }

    public void Restart()
    {
        Time.timeScale = 1;
        DefaultFunctions.Restart();
    }

    public void Exit()
    {
        Time.timeScale = 1;
        DefaultFunctions.Exit();
    }

    IEnumerator ChangeVignette()
    {
        menu.SetActive(!menu.activeSelf);
        PlayerController.Instance.CanMove = !menu.activeSelf;

        float intensity = vignette.intensity.GetValue<float>();

        if (!menu.activeSelf)
        {
            while (intensity > 0.4f)
            {
                intensity -= Time.unscaledDeltaTime * 5;
                vignette.intensity.Override(intensity);

                yield return new WaitForSecondsRealtime(0.05f);
            }
            vignette.intensity.Override(0.4f);
        }
        else
        {
            while (intensity < 0.55f)
            {
                intensity += Time.unscaledDeltaTime * 5;
                vignette.intensity.Override(intensity);
                yield return new WaitForSecondsRealtime(0.05f);
            }
            vignette.intensity.Override(0.55f);
        }
        vignetteCntrl = null;
    }

    IEnumerator LowHpVignette()
    {
        while (volRed.weight < 0.35f)
        {
            volRed.weight += Time.deltaTime/2;
            yield return new WaitForEndOfFrame();
        }
    }

    IEnumerator DamagedEffect()
    {
        float cur = 0f;
        while(cur < 1f)
        {
            cur += 0.02f;
            auch.intensity.Override(cur);
            yield return new WaitForSecondsRealtime(0.2f/100);
        }
        while(cur > 0f)
        {
            cur -= 0.02f;
            auch.intensity.Override(cur);
            yield return new WaitForSecondsRealtime(0.2f/100);
        }
    }

    IEnumerator HpRefilled()
    {
        while(volRed.weight > 0)
        {
            volRed.weight -= Time.deltaTime/2;
            yield return new WaitForEndOfFrame();
        }
    }
}
