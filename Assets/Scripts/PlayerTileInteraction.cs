using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerTileInteraction : MonoBehaviour
{

    public Tilemap AutoCollectionTilemap;
    public PlayerHealth PlayerHealth;
    public TileBase TileToPlace;
    public Tilemap InteractTilemap;
    public void OnTriggerStay2D(Collider2D collision)
    {
        RemoveAutoCollectTileAtPlayerPosition();
    }

    public void OnPickup()
    {
        PickupTile();
    }

    private void PickupTile()
    {
        if (InteractTilemap == null)
        {
            return;
        }
        
        Vector3Int cellPosition = InteractTilemap.WorldToCell(transform.position);
        InteractTilemap.SetTile(cellPosition, null);
    }

    public void OnDrop()
    {
        DropTile();
    }

    private void DropTile()
    {
        if (InteractTilemap == null)
        {
            return;
        }

        if (TileToPlace == null)
        {
            return;
        }
        
        Vector3Int cellPosition = InteractTilemap.WorldToCell(transform.position);
        if (IsCellEmpty(cellPosition))
        {
            InteractTilemap.SetTile(cellPosition, TileToPlace);
        }
    }

    private bool IsCellEmpty(Vector3Int cellPosition)
    {
        if (InteractTilemap.GetTile(cellPosition) == null)
            return true;
        return false;
    }

    private void RemoveAutoCollectTileAtPlayerPosition()
    {
        if (AutoCollectionTilemap == null)
        {
            return;
        }
        
        Vector3Int cellPosition = AutoCollectionTilemap.WorldToCell(transform.position);

        if (AutoCollectionTilemap.HasTile(cellPosition))
        {
            AutoCollectionTilemap.SetTile(cellPosition, null);
            PlayerHealth.ChangeHealth(1);
        }
    }
}
