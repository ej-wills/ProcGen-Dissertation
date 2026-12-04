using UnityEngine;

[CreateAssetMenu(menuName = "Dungeon/Tag Library")]
public class TagLibrary : ScriptableObject
{
    public RoomTagAsset boss, treasure, deadEnd, large;
}
