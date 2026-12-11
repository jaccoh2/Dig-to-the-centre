using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public class OreType
{
    public string name;
    public TileBase tile;
    public Color color = Color.white;
    public int value;
    public int minDepth;
    [Range(0f, 1f)] public float chance;
}
