using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "Character", menuName = "Scriptable Objects/Character")]
public class Character : ScriptableObject
{

    [SerializeField] float speed;
    [SerializeField] int maxHp;
    [SerializeField] int maxStamina;
    [SerializeField] float damageDelay;
    [SerializeField] int inventorySize;
    [SerializeField] Gun baseWeapon;
    [SerializeField] float staminaDelay;
    [SerializeField] float staminaRegenerate;
    [SerializeField] int closeDamage;

    
    public float Speed { get { return speed; } }
    public int MaxHp { get { return maxHp; } }
    public int MaxStamina {  get { return maxStamina; } }
    public float DamageDelay { get { return damageDelay; } }
    public int InventorySize { get { return inventorySize; } }
    public Gun BaseWeapon { get { return baseWeapon; } }
    public float StaminaDelay {  get { return staminaDelay; } }
    public float StaminaRegenerate { get => staminaRegenerate; }
    public int CloseDamage { get => closeDamage; }
    
}
