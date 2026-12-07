// using UnityEngine;
// using UnityEngine.Tilemaps;

// public class GridManager : MonoBehaviour
// {
    
//     public static GridManager instance;

//     private void Awake()
//     {
//         instance = this;
//     }

//     [SerializeField] private Tilemap wall ;
//     [SerializeField] private Tilemap table;
//     [SerializeField] private Tilemap floor;

//     public bool IsOnTable(Vector3 position)
//     {
//         return table.HasTile(table.WorldToCell(position));
//     }

//     public bool HasItemOnTable(Vector3 worldPos)
//     {
//         if (!GridManager.instance.IsOnTable(worldPos)) return false;

//         Vector3 cellCenter = GridManager.instance.GetTableCenterWorld(worldPos);
//         Collider2D hit = Physics2D.OverlapBox(cellCenter, new Vector2(0.8f, 0.8f), 0f, ObjectDetector.instance.itemLayer);
        
//         return hit != null;
//     }

//     public Vector3 GetTableCenterWorld(Vector3 position)
//     {
//         if (!IsOnTable(position)) return Vector3.zero;
//         return table.GetCellCenterWorld(table.WorldToCell(position));
//     }

// }