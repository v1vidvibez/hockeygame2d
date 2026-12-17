using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

// NOTE: If your file is named LightTankcode.cs, change "LightTankController" below to "LightTankcode"
[RequireComponent(typeof(UnitHealth))]
public class LightTankController : MonoBehaviour
{
    [Header("References")]
    public Tilemap hexTilemap;

    [Header("Tank Stats")]
    public int moveRange = 2;
    public float moveSpeed = 5f;
    public int attackRange = 2;
    public int attackDamage = 35;

    [Header("Highlight Colors")]
    public Color selectedTankColor = Color.yellow;
    public Color targetHexColor = Color.green;
    public Color attackHexColor = Color.red;

    private SpriteRenderer spriteRenderer;
    private UnitHealth myHealth;
    private Color originalTankColor;
    private Vector3Int currentCell;
    private bool isSelected = false;
    private bool isMoving = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        myHealth = GetComponent<UnitHealth>();
        originalTankColor = spriteRenderer.color;

        transform.rotation = Quaternion.identity;

        // Snap tank to the nearest hex center on start
        currentCell = hexTilemap.WorldToCell(transform.position);
        transform.position = hexTilemap.GetCellCenterWorld(currentCell);
    }

    void Update()
    {
        // Only allow the player (team 0) to control this tank
        if (isMoving || myHealth.team != 0) return;

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mouseScreenPos = Input.mousePosition;
            mouseScreenPos.z = -Camera.main.transform.position.z;

            Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
            mouseWorldPos.z = 0;

            Vector3Int clickedCell = hexTilemap.WorldToCell(mouseWorldPos);

            // 1. Left-clicking the tank's own hex selects or deselects it
            if (clickedCell == currentCell)
            {
                ToggleSelection(!isSelected);
                return;
            }

            // 2. If the tank is selected, check for Attack first, then Move
            if (isSelected)
            {
                int distance = GetHexDistance(currentCell, clickedCell);
                UnitHealth targetUnit = GetUnitAtCell(clickedCell);

                // ATTACK: Clicked an enemy within attack range
                if (targetUnit != null && targetUnit.team != myHealth.team)
                {
                    if (distance <= attackRange)
                    {
                        StartCoroutine(AttackTarget(targetUnit, clickedCell));
                    }
                    return;
                }

                // BLOCKED: Don't drive onto a friendly unit or building
                if (targetUnit != null) return;

                // MOVE: Empty painted hex within move range
                if (!hexTilemap.HasTile(clickedCell)) return;

                if (distance <= moveRange)
                {
                    StartCoroutine(MoveToHex(clickedCell));
                }
            }
        }
    }

    void ToggleSelection(bool select)
    {
        isSelected = select;
        spriteRenderer.color = isSelected ? selectedTankColor : originalTankColor;
    }

    IEnumerator AttackTarget(UnitHealth target, Vector3Int targetCell)
    {
        isMoving = true;

        // Face the enemy left or right
        Vector3 direction = target.transform.position - transform.position;
        if (direction.x < -0.01f) spriteRenderer.flipX = true;
        else if (direction.x > 0.01f) spriteRenderer.flipX = false;

        // Flash the enemy's hex red and deal damage
        Color originalTileColor = hexTilemap.GetColor(targetCell);
        hexTilemap.SetTileFlags(targetCell, TileFlags.None);
        hexTilemap.SetColor(targetCell, attackHexColor);

        target.TakeDamage(attackDamage);

        yield return new WaitForSeconds(0.2f);

        hexTilemap.SetColor(targetCell, originalTileColor);
        ToggleSelection(false);
        isMoving = false;
    }

    IEnumerator MoveToHex(Vector3Int targetCell)
    {
        isMoving = true;

        Color originalTileColor = hexTilemap.GetColor(targetCell);
        hexTilemap.SetTileFlags(targetCell, TileFlags.None);
        hexTilemap.SetColor(targetCell, targetHexColor);

        Vector3 targetWorldPos = hexTilemap.GetCellCenterWorld(targetCell);

        // Flip left or right only
        Vector3 direction = targetWorldPos - transform.position;
        if (direction.x < -0.01f) spriteRenderer.flipX = false;
        else if (direction.x > 0.01f) spriteRenderer.flipX = true;

        while (Vector3.Distance(transform.position, targetWorldPos) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetWorldPos, moveSpeed * Time.deltaTime);
            yield return null;
        }

        transform.position = targetWorldPos;
        currentCell = targetCell;

        hexTilemap.SetColor(targetCell, originalTileColor);
        ToggleSelection(false);
        isMoving = false;
    }

    UnitHealth GetUnitAtCell(Vector3Int cell)
    {
        UnitHealth[] allUnits = FindObjectsByType<UnitHealth>(FindObjectsSortMode.None);
        foreach (UnitHealth unit in allUnits)
        {
            if (hexTilemap.WorldToCell(unit.transform.position) == cell)
            {
                return unit;
            }
        }
        return null;
    }

    int GetHexDistance(Vector3Int a, Vector3Int b)
    {
        Vector3Int cubeA = OffsetToCube(a);
        Vector3Int cubeB = OffsetToCube(b);

        return Mathf.Max(
            Mathf.Abs(cubeA.x - cubeB.x),
            Mathf.Abs(cubeA.y - cubeB.y),
            Mathf.Abs(cubeA.z - cubeB.z)
        );
    }

    Vector3Int OffsetToCube(Vector3Int offset)
    {
        int q = offset.x - (offset.y - (offset.y & 1)) / 2;
        int r = offset.y;
        int s = -q - r;
        return new Vector3Int(q, r, s);
    }
}