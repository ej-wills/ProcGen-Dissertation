using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RuleRunner
{
    private readonly System.Random rng;
    public RuleRunner(int seed) { rng = new System.Random(seed); }

    public void Run(List<Node> rooms, List<GenerationRule> rules)
    {
        foreach(var rule in rules)
        {
            while(rule.Uses < rule.maxUses)
            {
                var candidates = rooms.Where(rule.Matches).ToList();
                if (candidates.Count == 0) break;

                var pick = candidates[rng.Next(candidates.Count)];
                rule.Apply(pick);
                rule.Uses++;
            }
        }
    }
}
