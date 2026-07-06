using UnityEngine;
using UnityEngine.UI;

public abstract class AbstractActiveSkill : MonoBehaviour
{
    [SerializeField] float reload;
    [SerializeField] float lenght;
    [SerializeField] Image imgReload;
    bool isActive;
    float timer;
    float Timer
    {
        get => timer;
        set
        {
            if (timer < value)
                imgReload.fillAmount = value / reload;
            else imgReload.fillAmount = value/lenght;
            
            timer = value;
        }
    }

    private void FixedUpdate()
    {
        if(isActive)
        {
            Timer -= Time.deltaTime;
            if(Timer <= 0)
            {
                DisActive();
                isActive = false;
            }
        }
        else
            Timer += Time.deltaTime;

    }
    public void Use()
    {
        if (!isActive)
        { 
            if (Timer >= reload)
            {
                Timer = lenght;
                Active();
                isActive = true;
            }
        }
    }

    protected abstract void Active();
    protected abstract void DisActive();
}
