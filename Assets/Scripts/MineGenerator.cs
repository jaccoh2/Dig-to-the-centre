using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MineGenerator : MonoBehaviour
{
    public Tilemap mineTilemap;
    public Tilemap groundTilemap;
    public Transform shaftStart;
    public int shaftWidth = 8;
    public int depth = 100;
    public int rowsPerLayer = 25;
    public Color coreColor = new Color(1f, 0.45f, 0.1f);

    public TileBase wallTile;
    public TileBase[] stoneTiles;
    public OreType[] ores;

    private Dictionary<Vector3Int, MineCell> cells = new Dictionary<Vector3Int, MineCell>();
    private Vector3Int start;

    void Start()
    {
        start = mineTilemap.WorldToCell(shaftStart.position);
        Generate();
    }

    public void Generate()
    {
        mineTilemap.ClearAllTiles();
        cells.Clear();

        for (int row = 0; row < depth; row++)
        {
            for (int column = 0; column < shaftWidth; column++)
            {
                Vector3Int pos = new Vector3Int(start.x + column, start.y - row, 0);
                CreateCell(pos, row);
            }

            PlaceWall(new Vector3Int(start.x - 1, start.y - row, 0));
            PlaceWall(new Vector3Int(start.x + shaftWidth, start.y - row, 0));
        }

        for (int column = -1; column <= shaftWidth; column++)
            PlaceWall(new Vector3Int(start.x + column, start.y - depth, 0));
    }

    void CreateCell(Vector3Int pos, int row)
    {
        int layer = Mathf.Min(row / rowsPerLayer, stoneTiles.Length - 1);

        if (row == depth - 1)
        {
            CreateCore(pos, layer);
            return;
        }

        MineCell cell = new MineCell();
        cell.hardness = layer + 1;
        cell.health = 0.5f + layer * 0.75f;
        cell.ore = PickOre(row);

        if (cell.ore == null)
        {
            mineTilemap.SetTile(pos, stoneTiles[layer]);
        }
        else if (cell.ore.tile != null)
        {
            cell.health += 0.5f;
            mineTilemap.SetTile(pos, cell.ore.tile);
        }
        else
        {
            cell.health += 0.5f;
            cell.color = cell.ore.color;
            mineTilemap.SetTile(pos, stoneTiles[layer]);
        }

        cell.maxHealth = cell.health;
        mineTilemap.SetTileFlags(pos, TileFlags.None);
        mineTilemap.SetColor(pos, cell.color);
        cells[pos] = cell;
    }

    void CreateCore(Vector3Int pos, int layer)
    {
        MineCell cell = new MineCell();
        cell.isCore = true;
        cell.hardness = layer + 1;
        cell.health = 4f;
        cell.maxHealth = cell.health;
        cell.color = coreColor;

        mineTilemap.SetTile(pos, stoneTiles[layer]);
        mineTilemap.SetTileFlags(pos, TileFlags.None);
        mineTilemap.SetColor(pos, cell.color);
        cells[pos] = cell;
    }

    OreType PickOre(int row)
    {
        for (int i = ores.Length - 1; i >= 0; i--)
        {
            if (row >= ores[i].minDepth && Random.value < ores[i].chance)
                return ores[i];
        }

        return null;
    }

    void PlaceWall(Vector3Int pos)
    {
        if (!groundTilemap.HasTile(pos))
            groundTilemap.SetTile(pos, wallTile);
    }

    public MineCell GetCell(Vector3Int pos)
    {
        cells.TryGetValue(pos, out MineCell cell);
        return cell;
    }

    public void RemoveCell(Vector3Int pos)
    {
        cells.Remove(pos);
        mineTilemap.SetTile(pos, null);
    }
}
