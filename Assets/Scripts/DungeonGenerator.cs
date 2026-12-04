using UnityEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;


public class DungeonGenerator
{

    List<RoomNode> allNodesCollection = new List<RoomNode>();
    private int dungeonWidth;
    private int dungeonLength;
 
    
    public DungeonGenerator(int dungeonWidth, int dungeonLength)
    {
        this.dungeonWidth = dungeonWidth;
        this.dungeonLength = dungeonLength;

    }


    public List<Node> CalculateDungeon(int maxIterations, int roomWidthMin, int roomLengthMin, float roomBottomCornerModifier, float roomTopCornerModifier, int roomOffset, int corridorWidth, int seed, TagLibrary tagLibrary)
    {
        BinarySpacePartitioner bsp = new BinarySpacePartitioner(dungeonWidth, dungeonLength);
        allNodesCollection = bsp.PrepareNodesCollection(maxIterations, roomWidthMin, roomLengthMin);
        List<Node> roomSpaces = StructureHelper.TraverseGraphToExtractLowestLeaves(bsp.RootNode);

        RoomGenerator roomGenerator = new RoomGenerator(maxIterations, roomLengthMin, roomWidthMin);
        List<RoomNode> roomList = roomGenerator.GenerateRoomInGivenSpaces(roomSpaces, roomBottomCornerModifier, roomTopCornerModifier, roomOffset);

        CorridorGenerator corridorGenerator = new CorridorGenerator();
        var corridorList = corridorGenerator.CreateCorridor(allNodesCollection, corridorWidth);
        
        //tags
        var rooms = roomList.Cast<Node>().ToList();
        foreach (var r in rooms) UnityEngine.Debug.Log($"neighbours: {r.neighbours.Count}");
        RoomLabeler.Label(rooms, tagLibrary);

        var rules = new List<GenerationRule> { new BossRule(tagLibrary) };
        new RuleRunner(seed).Run(rooms, rules);
        
        return new List<Node>(roomList).Concat(corridorList).ToList();
    }
}
