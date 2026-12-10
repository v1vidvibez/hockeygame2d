using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HexGridManager : MonoBehaviour
{
    public GameObject gridUi;
    private HexTile selectedTile = null;
    private Dictionary<Vector2Int, List<HexTile>> tileBuckets = new Dictionary<Vector2Int, List<HexTile>>();
    private float maxClickRadiusSqr = 0.2f;

    void Awake()
    {
        HexGridManager[] managers = FindObjectsByType<HexGridManager>();
        if (managers.Length > 1)
        {
            HexGridManager winner = managers[0];
            for (int i = 1; i < managers.Length; i++)
            {
                if (managers[i].transform.childCount > winner.transform.childCount)
                {
                    winner = managers[i];
                }
                else if (managers[i].transform.childCount == winner.transform.childCount)
                {
                    if (string.CompareOrdinal(managers[i].gameObject.name, winner.gameObject.name) < 0)
                    {
                        winner = managers[i];
                    }
                }
            }

            if (this != winner)
            {
                Destroy(gameObject);
                return;
            }
        }
    }

    void Start()
    {
        if (gridUi == null)
        {
            GameObject canvasObj = GameObject.Find("HexUICanvas");
            if (canvasObj != null)
            {
                Transform panelTransform = canvasObj.transform.Find("GridUi");
                if (panelTransform != null)
                {
                    gridUi = panelTransform.gameObject;
                }
            }
        }

        BuildTileLookup();
    }

    void BuildTileLookup()
    {
        tileBuckets.Clear();
        HexTile[] tiles = GetComponentsInChildren<HexTile>(false);
        if (tiles.Length == 0)
        {
            tiles = FindObjectsByType<HexTile>();
        }

        for (int i = 0; i < tiles.Length; i++)
        {
            Vector2 pos = tiles[i].transform.position;
            int gx = Mathf.FloorToInt(pos.x);
            int gy = Mathf.FloorToInt(pos.y);
            Vector2Int key = new Vector2Int(gx, gy);
            if (tileBuckets.ContainsKey(key) == false)
            {
                List<HexTile> newBucket = new List<HexTile>();
                tileBuckets[key] = newBucket;
            }
            tileBuckets[key].Add(tiles[i]);
        }

        if (tiles.Length >= 2)
        {
            Vector2 firstPos = tiles[0].transform.position;
            float minDistSqr = float.MaxValue;
            Vector2Int firstKey = new Vector2Int(Mathf.FloorToInt(firstPos.x), Mathf.FloorToInt(firstPos.y));
            for (int dx = -2; dx <= 2; dx++)
            {
                for (int dy = -2; dy <= 2; dy++)
                {
                    Vector2Int checkKey = new Vector2Int(firstKey.x + dx, firstKey.y + dy);
                    if (tileBuckets.ContainsKey(checkKey) == false)
                    {
                        continue;
                    }
                    List<HexTile> bucket = tileBuckets[checkKey];
                    for (int j = 0; j < bucket.Count; j++)
                    {
                        if (bucket[j] == tiles[0])
                        {
                            continue;
                        }
                        Vector2 otherPos = bucket[j].transform.position;
                        float dSqr = (otherPos - firstPos).sqrMagnitude;
                        if (dSqr > 0.0001f)
                        {
                            if (dSqr < minDistSqr)
                            {
                                minDistSqr = dSqr;
                            }
                        }
                    }
                }
            }

            if (minDistSqr < float.MaxValue)
            {
                float apothem = Mathf.Sqrt(minDistSqr) * 0.5f;
                float radius = apothem / 0.8660254f;
                float padded = radius * 1.05f;
                maxClickRadiusSqr = padded * padded;
            }
        }
    }

    void Update()
    {
        if (Mouse.current == null)
        {
            return;
        }

        if (Keyboard.current != null)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame == true)
            {
                ClosePanel();
                return;
            }
        }

        bool leftClicked = Mouse.current.leftButton.wasPressedThisFrame;
        if (leftClicked == true)
        {
            Vector2 mouseScreenPos = Mouse.current.position.ReadValue();

            bool overUi = IsPointerOverUiPanel(mouseScreenPos);
            if (overUi == true)
            {
                return;
            }

            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                return;
            }

            float camZ = -mainCamera.transform.position.z;
            Vector3 screenPoint = new Vector3(mouseScreenPos.x, mouseScreenPos.y, camZ);
            Vector3 worldPos3D = mainCamera.ScreenToWorldPoint(screenPoint);
            Vector2 worldPos2D = new Vector2(worldPos3D.x, worldPos3D.y);

            if (tileBuckets.Count == 0)
            {
                BuildTileLookup();
            }

            HexTile clickedTile = FindHexAtPoint(worldPos2D);
            if (clickedTile != null)
            {
                SelectTile(clickedTile);
            }
            else if (clickedTile == null)
            {
                ClosePanel();
            }
        }
    }

    bool IsPointerOverUiPanel(Vector2 screenPos)
    {
        if (gridUi == null)
        {
            return false;
        }

        if (gridUi.activeInHierarchy == false)
        {
            return false;
        }

        RectTransform panelRect = gridUi.GetComponent<RectTransform>();
        if (panelRect == null)
        {
            return false;
        }

        Canvas parentCanvas = gridUi.GetComponentInParent<Canvas>();
        Camera uiCamera = null;
        if (parentCanvas != null)
        {
            if (parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                if (parentCanvas.worldCamera != null)
                {
                    uiCamera = parentCanvas.worldCamera;
                }
                else
                {
                    uiCamera = Camera.main;
                }
            }
        }

        bool inside = RectTransformUtility.RectangleContainsScreenPoint(panelRect, screenPos, uiCamera);
        return inside;
    }

    HexTile FindHexAtPoint(Vector2 worldPos2D)
    {
        int cx = Mathf.FloorToInt(worldPos2D.x);
        int cy = Mathf.FloorToInt(worldPos2D.y);

        HexTile bestTile = null;
        float bestDistSqr = maxClickRadiusSqr;

        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                Vector2Int checkKey = new Vector2Int(cx + dx, cy + dy);
                if (tileBuckets.ContainsKey(checkKey) == false)
                {
                    continue;
                }

                List<HexTile> bucket = tileBuckets[checkKey];
                for (int i = 0; i < bucket.Count; i++)
                {
                    HexTile tile = bucket[i];
                    if (tile == null)
                    {
                        continue;
                    }

                    Vector2 tilePos = tile.transform.position;
                    float distSqr = (tilePos - worldPos2D).sqrMagnitude;
                    if (distSqr < bestDistSqr)
                    {
                        bestDistSqr = distSqr;
                        bestTile = tile;
                    }
                }
            }
        }

        return bestTile;
    }

    void SelectTile(HexTile tile)
    {
        if (selectedTile == tile)
        {
            if (gridUi != null)
            {
                if (gridUi.activeSelf == true)
                {
                    ClosePanel();
                    return;
                }
            }
        }

        if (selectedTile != null)
        {
            selectedTile.SetSelected(false);
        }

        tile.SetSelected(true);
        selectedTile = tile;

        if (gridUi != null)
        {
            gridUi.SetActive(true);
        }
    }

    void ClosePanel()
    {
        if (gridUi != null)
        {
            gridUi.SetActive(false);
        }

        if (selectedTile != null)
        {
            selectedTile.SetSelected(false);
            selectedTile = null;
        }
    }
}
