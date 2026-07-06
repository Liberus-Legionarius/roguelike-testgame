using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Localization.Settings;

public class DefaultFunctions
{
    static public int sceneId { get => SceneManager.GetActiveScene().buildIndex; }

    static public void Exit()
    {
        switch(SceneManager.GetActiveScene().buildIndex)
        {
            case 0:
                Application.Quit(); break;
            case 1:
                LevelController.Refresh();
                PlayerController.Instance.Refresh();
                SceneManager.LoadScene(0);
                break;
            default : Application.Quit(); break;
        }
    }

    static public void Restart()
    {
        switch(SceneManager.GetActiveScene().buildIndex)
        {
            case 1:
                LevelController.Refresh();
                PlayerController.Instance.Refresh();
                SceneManager.LoadScene(1);
                break;
            default:
                break;
        }
    }

    static public void Explode(Vector2 position, float radius, float power, int damage)
    {
        radius *= 25;
        var objectsInRadius = Physics2D.OverlapCircleAll(position, radius);
        foreach (var obj in objectsInRadius)
        {
            Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
            if ( rb == null)
                continue;

            Vector2 direction = rb.position - position;
            float distance = direction.magnitude;

            if (distance == 0f) 
                continue;

            float falloff = 1 - (distance / radius);
            Vector2 forceVector = direction.normalized * power * falloff * rb.mass;

            rb.AddForce(forceVector, ForceMode2D.Impulse);

            var player = obj.GetComponent<PlayerController>();
            if (player != null)
                player.HP -= Mathf.RoundToInt(Mathf.Lerp(0, damage, falloff));
        }
    }
    public static void Shuffle<T>(T[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);

            T temp = array[i];
            array[i] = array[j];
            array[j] = temp;
        }
    }

    public static Vector2 GetRandomDir()
    {
        float angle = Random.Range(0f, 360f);
        Vector2 dir = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad));
        return dir.normalized;
    }

    public static (int,int) PositionToCoord(Transform pos, int w, int h, Transform parentPos)
    {
        Vector2 roomPos = (Vector2)parentPos.position - new Vector2(w, h) * 25f / 2f;
        int x = Mathf.RoundToInt((pos.position.x - roomPos.x)/25f);
        int y = 16 - Mathf.RoundToInt((pos.position.y - roomPos.y) / 25f);
        return (x,y);
    }

    public static Vector2 CoordToPosition((int,int) coord, int w, int h, Transform parentPos)
    { 
        Vector2 roomPos = (Vector2)parentPos.position - new Vector2(w, h) * 25f / 2f;
        return new Vector2(coord.Item1 * 25 + roomPos.x + 25f/2f, 16 - (coord.Item2 * 25 + roomPos.y + 25f / 2f));
    }

    public static bool IsNearToPoint(Vector2 pos1, Vector2 pos2 )
    {
        if(Mathf.Abs(pos1.x - pos2.x) <= 5 && Mathf.Abs(pos1.y - pos2.y) <= 5)
            return true;
        return false;
    }

    public static int GetLevel(int xp)
    {
        int xpToLevel = 250;
        int level = 0;
        while (xp >= xpToLevel)
        {
            xp -= xpToLevel;
            xpToLevel *= 2;
            level++;
        }
        return level;
    }

    public static void SetLocale(int i)
    {
        LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[i];
    }
}

public interface IHP
{
    public AudioClip Hit
    {
        get; set;
    }
    public int HP
    {
        get; set;
    }
}
