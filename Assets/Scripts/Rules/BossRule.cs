using UnityEngine;

public class BossRule : GenerationRule
{
    private readonly TagLibrary library;
    public BossRule(TagLibrary library) : base(maximum: 1)
    {
        this.library = library;
    }


    public override bool Matches(Node room) =>
        room.tags.HasAll(library.deadEnd, library.large) && !room.tags.Has(library.boss) && !room.tags.Has(library.treasure);
    

    public override void Apply(Node room) => room.tags.Add(library.boss);
   


}
