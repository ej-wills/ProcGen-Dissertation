using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public enum RoomTag {DeadEnd, Large, Boss, Treasure }

public class Tags
{

    private readonly HashSet<RoomTagAsset> tags = new HashSet<RoomTagAsset>();

    public bool Has(RoomTagAsset t) => t != null && tags.Contains(t);
    public void Add(RoomTagAsset t) {if (this != null) tags.Add(t); }
    public void Remove(RoomTagAsset t) => tags.Remove(t);
    public bool HasAll(params RoomTagAsset[] ts) => ts.All(tags.Contains);
    public bool HasAny(params RoomTagAsset[] ts) => ts.Any(tags.Contains);

    private IEnumerable<RoomTagAsset> All => tags;



}
