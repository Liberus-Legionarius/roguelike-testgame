using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Localization;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] GameObject yesNo;
    [SerializeField] TextMeshProUGUI[] savesCreate;
    [SerializeField] TextMeshProUGUI[] savesData;
    [SerializeField] GameObject[] panels;
    [SerializeField] TMP_Dropdown langSelector;
    [SerializeField] Slider[] volumes;
    [SerializeField] TextMeshProUGUI[] stats;
    [SerializeField] Texture2D cursor;
    [SerializeField] LocalizedString gainedXp;
    [SerializeField] LocalizedString areYouSure;
    [SerializeField] RectTransform buttonsPanel;
    [SerializeField] AudioSource music;
    [SerializeField] AudioSource sounds;
    [SerializeField] AudioClip lose;
    [SerializeField] AudioClip win;
    public static GameObject YesNo { get; set; }
    string savesPath;

    private void Start()
    {
        GameController.SSource = sounds;
        GameController.MSource = music;
        GameController.Win = win;
        GameController.Lose = lose;
        if(Screen.width == 1600)
        {
            foreach(var panel in panels)
            {
                panel.transform.Translate(-100, 0, 0);
            }
        }
        else if(Screen.width == 1920)
        {
            buttonsPanel.Translate(60, 50, 0);
            for(int i = 0; i < buttonsPanel.childCount; i++)
            {
                var rect = buttonsPanel.GetChild(i).GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, 75);
                buttonsPanel.GetChild(i).Translate(0,-100,0);
            }
        }
        savesPath = Application.persistentDataPath;
        GameController.LoadSettings();
        bool f = true;
        for(int i = 1; i < 4; i++)
        {
            if(File.Exists(Path.Combine(savesPath, $"save{i}.json")))
            {
                f = false;
                break;
            }
        }
        if (f)
            CreateSave(1);
        else LoadSaves();
        langSelector.value = (int)GameController.Lang;
        volumes[0].value = GameController.GVolume;
        volumes[1].value = GameController.SVolume;
        volumes[2].value = GameController.MVolume;
        stats[0].text = GameController.EnemiesKilled.ToString();
        stats[1].text = GameController.FloorsPassed.ToString();
        stats[2].text = GameController.LevelsPassed.ToString();
        stats[3].text = GameController.Deaths.ToString();
        Cursor.SetCursor(cursor, new Vector2(cursor.width / 2f, cursor.height / 2f), CursorMode.Auto);
    }

    private void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            bool f = true;
            foreach(var panel in panels)
            {
                if(panel.activeSelf)
                {
                    f = false;
                    panel.SetActive(false);
                }
            }
            if(f)
            {
                OnExit();
            }
        }
    }

    void LoadSaves()
    {
        for (int i = 0; i < savesCreate.Length; i++)
        {
            if (File.Exists(Path.Combine(savesPath, $"save{i + 1}.json")))
            {
                savesCreate[i].gameObject.SetActive(false);
                savesData[i].text = $"{gainedXp.GetLocalizedString()}: {JsonUtility.FromJson<SaveData>(File.ReadAllText(Path.Combine(savesPath, $"save{i + 1}.json"))).xp}";
            }
        }
    }

    public void CreateSave(int i)
    {
        var save = new SaveData();
        File.WriteAllText(Path.Combine(savesPath, $"save{i}.json"), JsonUtility.ToJson(save));
        SelectSave(i);
        LoadSaves();
    }

    public void SelectSave(int i)
    {
        GameController.CurSave = i - 1;
        stats[0].text = GameController.EnemiesKilled.ToString();
        stats[1].text = GameController.FloorsPassed.ToString();
        stats[2].text = GameController.LevelsPassed.ToString();
        stats[3].text = GameController.Deaths.ToString();
    }

    public void OnNewGame()
    {
        SceneManager.LoadScene(1);
    }

    public void OnPanel(int n)
    {
        for(int i = 0; i < panels.Length; i++)
        {
            if (i != n)
                panels[i].SetActive(false);
            else panels[i].SetActive(!panels[i].activeSelf);
        }
    }

    public void OnLanguageChange()
    {
        GameController.Lang = (Languages)langSelector.value;
    }

    public void OnVolumeChange(int i)
    {
        switch(i)
        {
            case 0:
                GameController.GVolume = volumes[i].value; break;
            case 1: 
                GameController.SVolume = volumes[i].value; break;
            case 2: 
                GameController.MVolume = volumes[i].value; break;
        }
    }

    public void OnExit()
    {
        if (YesNo != null)
            return;
        var yn = Instantiate(yesNo).GetComponentInChildren<YesNoController>();
        yn.Init(areYouSure.GetLocalizedString(), DefaultFunctions.Exit);
        YesNo = yn.gameObject;
    }
}

