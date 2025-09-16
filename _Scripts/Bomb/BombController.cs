
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class BombController : MonoBehaviour
{
    [Header("Bomb")]
    [SerializeField] private GameObject bombPrefab;
    [SerializeField] public KeyCode placeBomb = KeyCode.Space;
    [SerializeField] private int bombAmount;
    [SerializeField] public int bombsRemaining;
    public float bombFuseTime;

    [Header("Explosion")]
    [SerializeField] private Explosion explosionPrefab;
    [SerializeField] private float explosionDuration;
    [SerializeField] private LayerMask explosionLayerMask;
    public int explosionRadius;

    [Header("Destructible")]
    [SerializeField] private Destructible destructiblePrefab;
    [SerializeField] private Tilemap destructibleTiles;

    private HashSet<Vector2Int> activeBombPositions = new HashSet<Vector2Int>();

    private void Awake()
    {
        GameObject tilemapObj = GameObject.Find("Destructible");
        destructibleTiles = tilemapObj.GetComponent<Tilemap>();
    }

    private void OnEnable()
    {
        bombsRemaining = bombAmount;
    }

    private void Update()
    {
        if (bombsRemaining > 0 && Input.GetKeyDown(placeBomb))
        {

            StartCoroutine(PlaceBomb());
        }
    }

    public void SetDestructibleTiles(Tilemap tilemap)
    {
        destructibleTiles = tilemap;
    }

    //Đặt bom
    public IEnumerator PlaceBomb()
    {
        Vector2Int position = Vector2Int.RoundToInt(transform.position);

        if (activeBombPositions.Contains(position))
            yield break;

        GameObject bombObj = Instantiate(bombPrefab, (Vector2)position, Quaternion.identity);
        AudioManager.Instance.PlaySFX(SFXType.PlaceBomb);
        Bomb bomb = bombObj.GetComponent<Bomb>();
        bomb.UpdateCell();

        bombsRemaining--;
        activeBombPositions.Add(bomb.CurrentCell);

        StartCoroutine(UpdateBombPosition(bomb));

        yield return new WaitForSeconds(bombFuseTime);

        Vector2Int explodePos = bomb.CurrentCell;

        Explosion explosion = Instantiate(explosionPrefab, (Vector2)explodePos, Quaternion.identity);
        AudioManager.Instance.PlaySFX(SFXType.Explosion);
        explosion.SetActiveRenderer(explosion.start);
        explosion.DestroyAfter(explosionDuration);

        Explode(explodePos, Vector2Int.up, explosionRadius);
        Explode(explodePos, Vector2Int.down, explosionRadius);
        Explode(explodePos, Vector2Int.left, explosionRadius);
        Explode(explodePos, Vector2Int.right, explosionRadius);

        Destroy(bombObj);
        bombsRemaining++;
        activeBombPositions.Remove(explodePos);
    }

    //Cập nhật vị trí bom
    private IEnumerator UpdateBombPosition(Bomb bomb)
    {
        while (bomb != null)
        {
            Vector2Int newCell = Vector2Int.RoundToInt(bomb.transform.position);

            if (newCell != bomb.CurrentCell)
            {
                activeBombPositions.Remove(bomb.CurrentCell);
                bomb.CurrentCell = newCell;
                activeBombPositions.Add(newCell);
            }

            yield return null;
        }
    }

    //Cho phép người chơi đi qua bom
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Bomb"))
        {
            Bomb bomb = collision.GetComponent<Bomb>();
            if (bomb != null)
            {
                bomb.Solidify();
            }
        }
    }

    //Vụ nổ
    private void Explode(Vector2 position, Vector2 direction, int length)
    {
        if (length <= 0)
            return;

        position += direction;

        if (Physics2D.OverlapBox(position, Vector2.one / 2f, 0f, explosionLayerMask))
        {
            ClearDestructible(position);
            return;
        }

        Explosion explosion = Instantiate(explosionPrefab, position, Quaternion.identity);
        explosion.SetActiveRenderer(length > 1 ? explosion.middle : explosion.end);
        explosion.SetDirection(direction);
        explosion.DestroyAfter(explosionDuration);

        Explode(position, direction, length - 1);
    }

    private void ClearDestructible(Vector2 position)
    {
        Vector3Int cell = destructibleTiles.WorldToCell(position);
        TileBase tile = destructibleTiles.GetTile(cell);

        if (tile != null)
        {
            Instantiate(destructiblePrefab, position, Quaternion.identity);
            destructibleTiles.SetTile(cell, null);
        }
    }

    //Nâng cấp số lượng bom
    public void AddBomb()
    {
        bombAmount++;
        bombsRemaining++;
    }

    //Kéo dài thời gian nổ
    public void AddTime(float amount)
    {
        bombFuseTime += amount;
    }

    //Tăng bán kính nổ
    public void AddExplosionRadius()
    {
        explosionRadius += 1;
    }
}

