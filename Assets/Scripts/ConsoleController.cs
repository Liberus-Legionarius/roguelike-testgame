using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class ConsoleController : MonoBehaviour
{
    [SerializeField] GameObject console;
    [SerializeField] TMP_InputField input;
    [SerializeField] TextMeshProUGUI output;
    [SerializeField] Cheat[] cheats;
    [SerializeField] GameObject gunBase;
    [SerializeField] GunStructureType[] guns;
    [SerializeField] GameObject[] objs;

    private void Update()
    {
        if(Keyboard.current.backquoteKey.wasReleasedThisFrame)
        {
            if(console.activeSelf)
                console.SetActive(false);
            else console.SetActive(true);
            PlayerController.Instance.CanMove = !console.activeSelf;
        }

        if (!console.activeSelf)
            return;
        if(Keyboard.current.enterKey.wasReleasedThisFrame && input.text.Length > 0)
        {
            var c = input.text.Split(' ');
            if (c.Length > 1)
            {
                var chs = cheats.Where(x => c[0] == x.command).ToArray();
                if (chs.Length > 0)
                {
                    chs[0].result.Invoke();
                    input.text = "";

                }
                else output.text = output.text + "\n<color=red>Unknown command</color>";
            }
            else if(c.Length > 0 && cheats.Where(x => c[0] == x.command).ToArray().Length > 0)
                output.text = output.text + "\n<color=yellow>Incorrect arguments</color>";
            else output.text = output.text + "\n<color=red>Unknown command</color>";
        }
    }

    public void ChangeMoney()
    {
        if (int.TryParse(input.text.Split(' ')[1], out int n))
        {
            output.text = output.text + $"\n<color=green>Added {n} money</color>";
            PlayerController.Instance.Money += n;
        } 
        else output.text = output.text + "\n<color=yellow>Incorrect arguments</color>";
    }

    public void ChangeHP()
    {
        if (int.TryParse(input.text.Split(' ')[1], out int n))
        {
            output.text = output.text + $"\n<color=green>Added {n} HP</color>";
            PlayerController.Instance.HP += n;
        }
        else output.text = output.text + "\n<color=yellow>Incorrect arguments</color>";
        
    }

    public void ChangeAptechka()
    {
        
        if (int.TryParse(input.text.Split(' ')[1], out int n))
        {
            output.text = output.text + $"\n<color=green>Added {n} aid kit</color>";
            PlayerController.Instance.Aptechka += n;
        }
        else output.text = output.text + "\n<color=yellow>Incorrect arguments</color>";
    }

    public void GiveMeGun()
    {
        if (int.TryParse(input.text.Split(' ')[1], out int n) && guns.Length > n)
        {
            Gun g = guns[n].CreateGun();
            output.text = output.text + $"\n<color=green>Added {g.Title}</color>";
            PlayerController.Instance.PutInventory(g);
        }
        else output.text = output.text + "\n<color=yellow>Incorrect arguments</color>";
    }

    public void CreateObj()
    {
        if (int.TryParse(input.text.Split(' ')[1], out int n) && objs.Length > n)
        {
            output.text = output.text + $"\n<color=green>Object created</color>";
            Instantiate(objs[n], PlayerController.Instance.transform.position + new Vector3(25, -25), Quaternion.identity, null);
        }
        else output.text = output.text + "\n<color=yellow>Incorrect arguments</color>";
    }

    public void AddXP()
    {
        if (int.TryParse(input.text.Split(' ')[1], out int n))
        {
            output.text = output.text + $"\n<color=green>Added {n} XP</color>";
            PlayerController.Instance.XP += n;
        }
        else output.text = output.text + "\n<color=yellow>Incorrect arguments</color>";

    }

}

[Serializable]
public class Cheat
{
    public string command;
    public UnityEvent result;
}
