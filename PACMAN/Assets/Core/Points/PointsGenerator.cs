using UnityEngine;
using UnityEngine.Tilemaps;

public class PointsGenerator : MonoBehaviour
{
    [Header("Tilemap с точками")]
    [SerializeField] private Tilemap pointsTilemap;

    [Header("Префабы")]
    [SerializeField] private GameObject pointPrefab;
    [SerializeField] private GameObject powerPrefab;
    [SerializeField] private Transform pointsParent;

    [Header("Смещение сетки")]
    [SerializeField] private Vector2 gridOffset = new Vector2(0.5f, 0.5f);

    void Start()
    {
        GeneratePoints();
    }

    void GeneratePoints()
    {
        if (pointsTilemap == null || pointPrefab == null)
        {
            return;
        }

        BoundsInt bounds = pointsTilemap.cellBounds;
        int spawned = 0;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int cellPos = new Vector3Int(x, y, 0);
                TileBase tile = pointsTilemap.GetTile(cellPos);

                if (tile == null) continue;

                Vector3 worldPos = pointsTilemap.CellToWorld(cellPos) + new Vector3(gridOffset.x, gridOffset.y, 0);

                GameObject prefab = (tile.name.Contains("Power") || tile.name.Contains("power"))
                    ? powerPrefab
                    : pointPrefab;

                Instantiate(prefab, worldPos, Quaternion.identity, pointsParent);
                spawned++;
            }
        }

        pointsTilemap.gameObject.SetActive(false);
    }
}