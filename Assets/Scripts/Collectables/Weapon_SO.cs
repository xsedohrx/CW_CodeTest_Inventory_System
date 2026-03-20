using UnityEngine;

[CreateAssetMenu(fileName = "Weapon_SO", menuName = "Scriptable Objects/Weapons/Weapon")]
public class Weapon_SO : ScriptableObject
{
    public string weaponName;
    public GameObject weaponPrefab;
    public enum WeaponType { MELEE, RANGED, SPELL };
    public WeaponType weaponType;

}
