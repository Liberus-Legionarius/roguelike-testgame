using UnityEngine;
using UnityEngine.Localization;

[CreateAssetMenu(fileName = "GunPart", menuName = "Scriptable Objects/GunPart")]
public class GunPart : GunCharacteristics
{
    [SerializeField] LocalizedString adjTitle;
    [SerializeField] Sprite sprite;
    [SerializeField] float rarity;
    [SerializeField] int priority;

    public Sprite Sprite { get { return sprite; } }
    public float Rarity { get { return rarity; } }
    public int Priority { get { return priority; } }
    public LocalizedString AdjTitle {  get { return adjTitle; } }
}
