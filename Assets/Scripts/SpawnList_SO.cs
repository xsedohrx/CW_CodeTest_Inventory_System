using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SpawnList_SO ", menuName = "Scriptable Objects/SpawnList")]
public class SpawnList_SO : ScriptableObject
{
    public List<Weapon_SO> weapons;
    public List<Item_SO> items;

}
