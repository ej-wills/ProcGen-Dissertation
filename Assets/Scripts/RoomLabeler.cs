using NUnit.Framework;
using System;
using System.Collections.Generic;

public static class RoomLabeler
{
    public static void Label(List<Node> rooms, TagLibrary library)
    {
        foreach(var r in rooms)
        {
            if (r.neighbours.Count == 1) r.tags.Add(library.boss);

        }
    }
}