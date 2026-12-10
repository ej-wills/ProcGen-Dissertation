using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

public static class RoomLabeler
{
    public static void Label(List<Node> rooms, TagLibrary library)
    {

        var areas = rooms.Select(r => r.Width * r.Height).OrderBy(a => a).ToList();
        int threshold = areas[(int)(areas.Count * .75f)];

        foreach(var r in rooms)
        {
            if (r.neighbours.Count == 1) r.tags.Add(library.deadEnd);
            if (r.Width * r.Height >= threshold) r.tags.Add(library.large);

        }
    }
}