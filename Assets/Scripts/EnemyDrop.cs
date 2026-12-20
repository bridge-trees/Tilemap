using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemyDrop : MonoBehaviour
{
    private Tilemap InteractTilemap;
    public TileBase TileToPlace;

    public void Awake()
    {
        InteractTilemap = GameObject.Find("Grid/AutoPickup").GetComponent<Tilemap>();
    }

    public void SpawnTileOnEnemyDeath()
    {
        Vector3Int cellPosition = InteractTilemap.WorldToCell(transform.position);
        InteractTilemap.SetTile(cellPosition, TileToPlace);
    }
}
