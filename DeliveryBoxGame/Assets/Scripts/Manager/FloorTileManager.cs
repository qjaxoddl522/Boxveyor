using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FloorTileManager : MonoBehaviour
{
    //타일과 타일맵 크기
    [SerializeField] private int tileSize;
    [SerializeField] private int width;
    [SerializeField] private int height;

    //바닥 타일의 배열과 적용할 타일맵
    [SerializeField] private RuleTile floorTile;
    private Tilemap floorTilemap;

    void Start()
    {
        floorTilemap = GetComponent<Tilemap>();
        
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = floorTile.m_TilingRules[Random.Range(0, floorTile.m_TilingRules.Count)].m_Sprites[0];
                floorTilemap.SetTile(new Vector3Int(x - width / 2, y - height / 2, 0), tile);
            }
        }
    }
}
