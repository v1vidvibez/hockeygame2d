using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[InitializeOnLoad]
public static class HexGridSceneSetup
{
    static HexGridSceneSetup()
    {
        EditorApplication.delayCall += SetupScene;
    }

    [MenuItem("Tools/Rebuild Hex Grid In Scene")]
    public static void RebuildFromMenu()
    {
        GameObject oldGrid = GameObject.Find("HexGrid");
        if (oldGrid != null)
        {
            Object.DestroyImmediate(oldGrid);
        }

        GameObject oldCanvas = GameObject.Find("HexUICanvas");
        if (oldCanvas != null)
        {
            Object.DestroyImmediate(oldCanvas);
        }

        SetupScene();
    }

    public static void SetupScene()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            return;
        }

        var activeScene = EditorSceneManager.GetActiveScene();
        if (!activeScene.IsValid() || !activeScene.isLoaded)
        {
            return;
        }

        float hexRadius = 0.35f;
        float targetPpu = 128f / (2f * hexRadius);

        GameObject uiPanel = GetOrCreateEmptyUiPanel();

        GameObject leftoverThing = GameObject.Find("HexGridThing");
        if (leftoverThing != null)
        {
            Object.DestroyImmediate(leftoverThing);
            EditorSceneManager.MarkSceneDirty(activeScene);
        }

        HexGridManager[] allManagers = Object.FindObjectsByType<HexGridManager>();
        HexGridManager existingManager = null;
        for (int i = 0; i < allManagers.Length; i++)
        {
            if (allManagers[i].transform.childCount > 0 && existingManager == null)
            {
                existingManager = allManagers[i];
            }
            else if (allManagers[i].gameObject.name == "HexGridThing" || allManagers[i].transform.childCount == 0)
            {
                Object.DestroyImmediate(allManagers[i].gameObject);
                EditorSceneManager.MarkSceneDirty(activeScene);
            }
        }

        if (existingManager != null && existingManager.transform.childCount > 0)
        {
            SpriteRenderer firstRenderer = existingManager.transform.GetChild(0).GetComponent<SpriteRenderer>();
            if (firstRenderer != null && firstRenderer.sprite != null && Mathf.Approximately(firstRenderer.sprite.pixelsPerUnit, targetPpu))
            {
                if (existingManager.gridUi != uiPanel)
                {
                    existingManager.gridUi = uiPanel;
                    EditorSceneManager.MarkSceneDirty(activeScene);
                }
                return;
            }
            Object.DestroyImmediate(existingManager.gameObject);
            existingManager = null;
        }

        Sprite hexSprite = CreateOrLoadHexSprite(hexRadius);

        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<EventSystem>();
            eventSystemObj.AddComponent<InputSystemUIInputModule>();
        }

        GameObject gridObj = existingManager != null ? existingManager.gameObject : new GameObject("HexGrid");
        HexGridManager manager = gridObj.GetComponent<HexGridManager>();
        if (manager == null)
        {
            manager = gridObj.AddComponent<HexGridManager>();
        }
        manager.gridUi = uiPanel;

        Bounds mapBounds = new Bounds(Vector3.zero, new Vector3(81.92f, 40.96f, 0f));
        SpriteRenderer[] allRenderers = Object.FindObjectsByType<SpriteRenderer>();
        for (int i = 0; i < allRenderers.Length; i++)
        {
            if (allRenderers[i].gameObject.name.Contains("earth") || allRenderers[i].gameObject.name == "map")
            {
                mapBounds = allRenderers[i].bounds;
                break;
            }
        }

        float horizontalSpacing = Mathf.Sqrt(3f) * hexRadius;
        float verticalSpacing = 1.5f * hexRadius;

        int columnCount = Mathf.CeilToInt(mapBounds.size.x / horizontalSpacing) + 1;
        int rowCount = Mathf.CeilToInt(mapBounds.size.y / verticalSpacing) + 1;

        float startX = mapBounds.min.x;
        float startY = mapBounds.min.y;

        Vector2[] hexVertices = new Vector2[6];
        for (int i = 0; i < 6; i++)
        {
            float angleRad = (60f * i + 30f) * Mathf.Deg2Rad;
            hexVertices[i] = new Vector2(hexRadius * Mathf.Cos(angleRad), hexRadius * Mathf.Sin(angleRad));
        }

        for (int r = 0; r < rowCount; r++)
        {
            for (int c = 0; c < columnCount; c++)
            {
                float xPos = startX + (c * horizontalSpacing);
                if (r % 2 == 1)
                {
                    xPos += horizontalSpacing * 0.5f;
                }
                float yPos = startY + (r * verticalSpacing);

                GameObject hexObj = new GameObject("Hex_" + c + "_" + r);
                hexObj.transform.SetParent(gridObj.transform);
                hexObj.transform.position = new Vector3(xPos, yPos, 0f);

                SpriteRenderer sr = hexObj.AddComponent<SpriteRenderer>();
                sr.sprite = hexSprite;
                sr.sortingOrder = 5;

                HexTile tile = hexObj.AddComponent<HexTile>();
                tile.column = c;
                tile.row = r;
                sr.color = tile.normalColor;

                PolygonCollider2D collider = hexObj.AddComponent<PolygonCollider2D>();
                collider.SetPath(0, hexVertices);
            }
        }

        Camera mainCamera = Camera.main;
        if (mainCamera != null && mainCamera.GetComponent<CameraDragZoom>() == null)
        {
            mainCamera.gameObject.AddComponent<CameraDragZoom>();
        }

        EditorSceneManager.MarkSceneDirty(activeScene);
    }

    static GameObject GetOrCreateEmptyUiPanel()
    {
        GameObject canvasObj = GameObject.Find("HexUICanvas");
        if (canvasObj == null)
        {
            canvasObj = new GameObject("HexUICanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            canvasObj.AddComponent<GraphicRaycaster>();
        }

        Transform existingPanel = canvasObj.transform.Find("GridUi");
        if (existingPanel == null)
        {
            existingPanel = canvasObj.transform.Find("EmptyUIPanel");
            if (existingPanel != null)
            {
                existingPanel.gameObject.name = "GridUi";
                EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            }
        }
        if (existingPanel != null)
        {
            RectTransform existingRt = existingPanel.GetComponent<RectTransform>();
            if (existingRt != null)
            {
                bool isStretched = existingRt.anchorMin == Vector2.zero && existingRt.anchorMax == Vector2.one;
                bool isCentered = existingRt.anchoredPosition == Vector2.zero && existingRt.anchorMin == new Vector2(0.5f, 0.5f);
                if (isStretched || isCentered)
                {
                    existingRt.anchorMin = new Vector2(1f, 0.5f);
                    existingRt.anchorMax = new Vector2(1f, 0.5f);
                    existingRt.pivot = new Vector2(1f, 0.5f);
                    existingRt.sizeDelta = new Vector2(280f, 360f);
                    existingRt.anchoredPosition = new Vector2(-20f, 0f);
                }
            }
            return existingPanel.gameObject;
        }

        GameObject uiPanel = new GameObject("GridUi");
        uiPanel.transform.SetParent(canvasObj.transform, false);

        RectTransform rectTransform = uiPanel.AddComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(1f, 0.5f);
        rectTransform.anchorMax = new Vector2(1f, 0.5f);
        rectTransform.pivot = new Vector2(1f, 0.5f);
        rectTransform.sizeDelta = new Vector2(280f, 360f);
        rectTransform.anchoredPosition = new Vector2(-20f, 0f);

        Image image = uiPanel.AddComponent<Image>();
        image.color = new Color(0.1f, 0.1f, 0.12f, 0.85f);

        uiPanel.SetActive(false);
        return uiPanel;
    }

    static Sprite CreateOrLoadHexSprite(float hexRadius)
    {
        string assetPath = "Assets/Sprites/HexTile.png";
        float targetPpu = 128f / (2f * hexRadius);
        Sprite existing = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        if (existing != null)
        {
            if (!Mathf.Approximately(existing.pixelsPerUnit, targetPpu))
            {
                TextureImporter existingImporter = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (existingImporter != null)
                {
                    existingImporter.spritePixelsPerUnit = targetPpu;
                    existingImporter.SaveAndReimport();
                    existing = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
                }
            }
            return existing;
        }

        if (!Directory.Exists("Assets/Sprites"))
        {
            Directory.CreateDirectory("Assets/Sprites");
        }

        int textureSize = 128;
        Texture2D texture = new Texture2D(textureSize, textureSize, TextureFormat.RGBA32, false);
        float half = textureSize * 0.5f;
        float apothem = half * 0.8660254f;

        Color[] pixels = new Color[textureSize * textureSize];
        for (int y = 0; y < textureSize; y++)
        {
            for (int x = 0; x < textureSize; x++)
            {
                float lx = Mathf.Abs((x + 0.5f) - half);
                float ly = Mathf.Abs((y + 0.5f) - half);

                float distX = lx / apothem;
                float distDiag = (lx * 0.5f + ly * 0.8660254f) / apothem;
                float d = Mathf.Max(distX, distDiag);

                if (d <= 0.98f)
                {
                    if (d >= 0.89f)
                    {
                        pixels[y * textureSize + x] = new Color(1f, 1f, 1f, 0.9f);
                    }
                    else
                    {
                        pixels[y * textureSize + x] = new Color(1f, 1f, 1f, 0.35f);
                    }
                }
                else
                {
                    pixels[y * textureSize + x] = new Color(0f, 0f, 0f, 0f);
                }
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        byte[] pngBytes = texture.EncodeToPNG();
        Object.DestroyImmediate(texture);
        File.WriteAllBytes(assetPath, pngBytes);

        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        TextureImporter importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = targetPpu;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }
}
