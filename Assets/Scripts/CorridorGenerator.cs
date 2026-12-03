using System;
using System.Collections.Generic;
using System.Linq;

public class CorridorGenerator
{
    public List<Node> CreateCorridor(List<RoomNode> allNodesCollection, int corridorWidth)
    {
       List<Node> corridorList = new List<Node>();
       Queue<RoomNode> structuresToCheck = new Queue<RoomNode>(allNodesCollection.OrderByDescending(node => node.TreeLayerIndex).ToList()); // queue of nodes in order of child depth.

        while (structuresToCheck.Count > 0)
        {
            var node = structuresToCheck.Dequeue(); 
            //checks if a node has a child. if not then skip
            if (node.ChildrenNOdeList.Count == 0)
            {
                continue;
            }

            CorridorNode corridor = new CorridorNode(node.ChildrenNOdeList[0], node.ChildrenNOdeList[1], corridorWidth);
            corridorList.Add(corridor);
        }
        return corridorList;

    }
}