using UnityEngine;

public class BossRule : GenerationRule
{
    public BossRule() : base(maximum: 1){}
    public override bool Matches(Node room) =>
        room.tags.HasAll(RoomTag.DeadEnd, RoomTag.Large) && !room.tags.Has(RoomTag.Boss) && !room.tags.Has(RoomTag.Treasure);
    

    public override void Apply(Node room) => room.tags.Add(RoomTag.Boss);
   


}
