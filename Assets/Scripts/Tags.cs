using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public enum RoomTag {DeadEnd, Large, Boss, Treasure }

public class Tags
{

    private readonly HashSet<RoomTag> tags = new HashSet<RoomTag>();

    public bool Has(RoomTag t) => tags.Contains(t);
    public void Add(RoomTag t) => tags.Add(t);
    public void Remove(RoomTag t) => tags.Remove(t);
    public bool HasAll(params RoomTag[] ts) => ts.All(tags.Contains);
    public bool HasAny(params RoomTag[] ts) => ts.Any(tags.Contains);



}
