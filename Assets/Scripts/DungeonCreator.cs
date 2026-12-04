using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class DungeonCreator : MonoBehaviour
{
    public int dungeonWidth, dungeonLength;
    public int roomWidthMin, roomLengthMin;
    public int maxIterations; // how many times the space divides to create rooms
    public int corridorWidth;
    public Material material;
    public Material bossMaterial;
    [Range(0.0f, 0.3f)]
    public float roomBottomCornerModifier;
    [Range(0.7f, 1.0f)]
    public float roomTopCornerModifier;
    [Range(0, 2)]
    public int roomOffset;

    public int seed = 12345;
    private Node root;
    private List<Node> rooms;

    public TagLibrary tagLibrary;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateDungeon();
    }

    private void CreateDungeon()
    {
        DungeonGenerator generator = new DungeonGenerator(dungeonWidth, dungeonLength);
        UnityEngine.Random.InitState(seed);
        var listOFRooms = generator.CalculateDungeon(maxIterations, roomWidthMin, roomLengthMin, roomBottomCornerModifier, roomTopCornerModifier, roomOffset, corridorWidth, seed, tagLibrary);

        for(int i = 0; i < listOFRooms.Count; i++)
        {
            Material mat = material;
            if (listOFRooms[i] is RoomNode room && room.tags.Has(tagLibrary.boss)) { mat = bossMaterial; }
            CreateMesh(listOFRooms[i].BottomLeftAreaCorner, listOFRooms[i].TopRightAreaCorner, mat);
        }



    }

   private void CreateMesh(Vector2 bottomLeftCorner, Vector2 topRightCorner, Material mat)
    {
        Vector3 bottomLeftV = new Vector3(bottomLeftCorner.x,0,bottomLeftCorner.y);
        Vector3 bottomRightV = new Vector3(topRightCorner.x,0,bottomLeftCorner.y);
        Vector3 topLeftV = new Vector3(bottomLeftCorner.x,0, topRightCorner.y);
        Vector3 topRightV = new Vector3(topRightCorner.x,0,topRightCorner.y);

        Vector3[] vertices = new Vector3[]
        {
            topLeftV,
            topRightV,
            bottomLeftV,
            bottomRightV,
        };

        Vector2[] uvs = new Vector2[vertices.Length];
        for(int i = 0; i < uvs.Length; i++)
        {
            uvs[i] = new Vector2(vertices[i].x, vertices[i].z);
        }

        int[] triangles = new int[]
        {
            0,
            1,
            2,
            2,
            1,
            3
        };

        Mesh mesh = new Mesh();
        mesh.vertices = vertices;   
        mesh.uv = uvs;
        mesh.triangles = triangles;

        GameObject dungeonFloor = new GameObject("Mesh", typeof(MeshFilter), typeof(MeshRenderer));
        dungeonFloor.transform.position = Vector3.zero;
        dungeonFloor.transform.localScale = Vector3.one;
        dungeonFloor.GetComponent<MeshFilter>().mesh = mesh;
        dungeonFloor.GetComponent<MeshRenderer>().material = mat;
    }


}
