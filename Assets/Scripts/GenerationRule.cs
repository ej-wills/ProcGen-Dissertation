using UnityEngine;

public abstract class GenerationRule
{ 
    public int maxUses { get;  }
    public int Uses { get; set;  }

    protected GenerationRule(int maximum = 1) { maxUses = maximum; }

    public abstract bool Matches(Node room); //Does this room qualify
    public abstract void Apply(Node room); // adds tags to room


}
