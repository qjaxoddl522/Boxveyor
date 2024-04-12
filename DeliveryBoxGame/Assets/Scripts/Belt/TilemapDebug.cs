using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapDebug : MonoBehaviour
{
    public Tilemap conveyor;

    void Awake()
    {
        Debug.Log("타일 정보 출력 시작");

        foreach (var pos in conveyor.cellBounds.allPositionsWithin) {
            Vector3Int localPlace = new Vector3Int(pos.x, pos.y, pos.z);
            Vector3 place = conveyor.CellToWorld(localPlace);
            if (conveyor.HasTile(localPlace)) {
                TileBase tile = conveyor.GetTile(localPlace);
                Matrix4x4 matrix = conveyor.GetTransformMatrix(localPlace);
                Vector3 rotation = matrix.rotation.eulerAngles;
                Debug.Log("타일명: " + tile.name + ", 좌표상 위치: " + place + ", 타일맵상 위치: " + localPlace + ", 회전 각도: " + rotation);
            }
        }

        Debug.Log("타일 정보 출력 종료");
    }
}
