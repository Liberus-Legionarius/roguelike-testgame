using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

public static class GameController
{
    static AudioSource mSource;
    static AudioSource sSource;
    static public AudioSource MSource
    {
        get => mSource;
        set
        {
            mSource = value;
            mSource.volume = MVolume * GVolume;
        }
    }
    static public AudioSource SSource
    {
        get => sSource;
        set
        {
            sSource = value;
            sSource.volume = SVolume * GVolume;
        }
    }

    static public AudioClip Win
    {
        get; set;
    }

    static public AudioClip Lose
    {
        get; set;
    }

    static int xp;
    public static int XP 
    { 
        get => xp; 
        set
        {
            xp = value;
            saveData.xp = xp;
            File.WriteAllText(Path.Combine(Application.persistentDataPath, $"save{CurSave + 1}.json"), JsonConvert.SerializeObject(saveData));
        }
    }

    static int enemiesKilled;
    public static int EnemiesKilled
    {
        get => enemiesKilled;
        set
        {
            enemiesKilled = value;
            saveData.enemiesDied = enemiesKilled;
            if (saveData.enemiesDied >= 150)
                ChangeAchievStatus(Achievments.A_Bloodbath, true);
            File.WriteAllText(Path.Combine(Application.persistentDataPath, $"save{CurSave + 1}.json"), JsonConvert.SerializeObject(saveData));
        }
    }

    static int floorsPassed;
    public static int FloorsPassed
    {
        get => floorsPassed;
        set
        {
            floorsPassed = value;
            saveData.floorsPassed = floorsPassed;
            File.WriteAllText(Path.Combine(Application.persistentDataPath, $"save{CurSave + 1}.json"), JsonConvert.SerializeObject(saveData));
        }
    }

    static int levelsPassed;
    public static int LevelsPassed
    {
        get => levelsPassed;
        set
        {
            levelsPassed = value;
            saveData.levelsPassed = levelsPassed;
            File.WriteAllText(Path.Combine(Application.persistentDataPath, $"save{CurSave + 1}.json"), JsonConvert.SerializeObject(saveData));
        }
    }

    static int deaths;
    public static int Deaths
    {
        get => deaths;
        set
        {
            deaths = value;
            saveData.deaths = deaths;
            File.WriteAllText(Path.Combine(Application.persistentDataPath, $"save{CurSave + 1}.json"), JsonConvert.SerializeObject(saveData));
        }
    }

    static int curSave;
    public static int CurSave
    {
        get => curSave;
        set
        {
            curSave = value;
            if(File.Exists(Path.Combine(Application.persistentDataPath, $"save{CurSave + 1}.json")))
            {
                saveData = JsonConvert.DeserializeObject<SaveData>(File.ReadAllText(Path.Combine(Application.persistentDataPath, $"save{CurSave + 1}.json")));
                xp = saveData.xp;
                foreach(var achiev in saveData.achievmentsStat)
                {
                    achievments[achiev.Key] = achiev.Value;
                }
                levelsPassed = saveData.levelsPassed;
                floorsPassed = saveData.floorsPassed;
                enemiesKilled = saveData.enemiesDied;
                deaths = saveData.deaths;
                SetLastSave();
            }
        }
    }

    static Dictionary<Achievments, bool> achievments = new Dictionary<Achievments, bool>() { { Achievments.A_FirstStep, false }, { Achievments.A_LevelPassed, false }, { Achievments.A_Bloodbath, false }, { Achievments.A_More, false }, { Achievments.A_Impossible, false } };

    public static void ChangeAchievStatus(Achievments achiev, bool f)
    {
        if(f && !achievments[achiev])
        {
            achievments[achiev] = f;
            saveData.achievmentsStat = achievments;
            saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(Path.Combine(Application.persistentDataPath, $"save{CurSave + 1}.json")));
        }
    }

    static Languages lang;
    public static Languages Lang
    {
        get => lang;
        set
        {
            lang = value;
            settingsData.language = lang;
            DefaultFunctions.SetLocale((int)value);
            File.WriteAllText(Path.Combine(Application.persistentDataPath, "settings.json"), JsonConvert.SerializeObject(settingsData));
        }
    }

    static float gvolume;
    public static float GVolume
    {
        get => gvolume;
        set
        {
            gvolume = value;
            settingsData.globalVolume = gvolume;
            File.WriteAllText(Path.Combine(Application.persistentDataPath, "settings.json"), JsonConvert.SerializeObject(settingsData));
            MSource.volume = gvolume * mvolume;
            SSource.volume = gvolume * svolume;
        }
    }

    static float svolume;
    public static float SVolume
    {
        get => svolume;
        set
        {
            svolume = value;
            settingsData.soundsVolume = svolume;
            File.WriteAllText(Path.Combine(Application.persistentDataPath, "settings.json"), JsonConvert.SerializeObject(settingsData));
            SSource.volume = gvolume * svolume;
        }
    }

    static float mvolume;
    public static float MVolume
    {
        get => mvolume;
        set
        {
            mvolume = value;
            settingsData.musicVolume = mvolume;
            File.WriteAllText(Path.Combine(Application.persistentDataPath, "settings.json"), JsonConvert.SerializeObject(settingsData));
            MSource.volume = gvolume * mvolume;
        }
    }

     

    static SaveData saveData;
    static SettingsData settingsData;

    public static void LoadSettings()
    {
        if (File.Exists(Path.Combine(Application.persistentDataPath, "settings.json")))
            settingsData = JsonConvert.DeserializeObject<SettingsData>(File.ReadAllText(Path.Combine(Application.persistentDataPath, "settings.json")));
        else
        {
            settingsData = new SettingsData();
            File.WriteAllText(Path.Combine(Application.persistentDataPath, "settings.json"), JsonConvert.SerializeObject(settingsData));
        }
        CurSave = settingsData.lastSave;
        Lang = settingsData.language;
        GVolume = settingsData.globalVolume;
        SVolume = settingsData.soundsVolume;
        MVolume = settingsData.musicVolume;
    }
    static void SetLastSave()
    {
        settingsData.lastSave = CurSave;
        File.WriteAllText(Path.Combine(Application.persistentDataPath, "settings.json"), JsonConvert.SerializeObject(settingsData));
    }

}


[Serializable]
public class SaveData
{
    public int xp;
    public int enemiesDied;
    public int floorsPassed;
    public int levelsPassed;
    public int deaths;
    public Dictionary<Achievments, bool> achievmentsStat;

    public SaveData() : this(0, 0, 0, 0, 0, new Dictionary<Achievments, bool> { { Achievments.A_FirstStep, false }, { Achievments.A_LevelPassed, false }, { Achievments.A_Bloodbath, false }, { Achievments.A_More, false}, { Achievments.A_Impossible, false } }) { }

    public SaveData(int xp, int enemiesDied, int floorsPassed, int levelsPassed, int deaths, Dictionary<Achievments, bool> achievmentsStat)
    {
        this.xp = xp;
        this.enemiesDied = enemiesDied;
        this.floorsPassed = floorsPassed;
        this.levelsPassed = levelsPassed;
        this.deaths = deaths;
        this.achievmentsStat = achievmentsStat;
    }
}

[Serializable]
class SettingsData
{
    public int lastSave;
    public float globalVolume;
    public float soundsVolume;
    public float musicVolume;
    public Languages language;

    public SettingsData()
    {
        lastSave = 0;
        globalVolume = 1;
        soundsVolume = 1;
        musicVolume = 1;
        language = Languages.English;
    }
}


public enum Languages { English, Ukrainian, Russian }
[JsonConverter(typeof(StringEnumConverter))]
public enum Achievments { A_FirstStep, A_LevelPassed, A_Bloodbath, A_More, A_Impossible }