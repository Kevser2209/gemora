using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class ResponsiveLayoutTests
{
    private readonly List<Object> ownedObjects = new List<Object>();
    private BoardVisualLibrary library;
    private Sprite backplateSprite;
    private Sprite frameSprite;
    private Sprite tileSprite;
    private Sprite tileAltSprite;

    [SetUp]
    public void SetUp()
    {
        backplateSprite = CreateSprite("backplate", 1312, 1199);
        frameSprite = CreateSprite("frame", 1261, 1247);
        tileSprite = CreateSprite("tile", 1261, 1247);
        tileAltSprite = CreateSprite("tileAlt", 1265, 1243);

        library = ScriptableObject.CreateInstance<BoardVisualLibrary>();
        ownedObjects.Add(library);
        library.SetSprites(backplateSprite, frameSprite, tileSprite, tileAltSprite);
        library.SetContentFractions(
            1049f / 1312f,
            1004f / 1199f,
            1085f / 1261f,
            1070f / 1247f,
            1017f / 1261f,
            999f / 1247f,
            830f / 1261f,
            840f / 1247f,
            918f / 1265f,
            871f / 1243f);
        library.SetLayout(
            BoardVisualLibrary.DefaultTileFill,
            BoardVisualLibrary.DefaultBackplatePadding,
            BoardVisualLibrary.DefaultFrameClearance);
    }

    [TearDown]
    public void TearDown()
    {
        for (int i = ownedObjects.Count - 1; i >= 0; i--)
        {
            if (ownedObjects[i] != null)
            {
                Object.DestroyImmediate(ownedObjects[i]);
            }
        }

        ownedObjects.Clear();
        DestroyNamed(HudLayout.CanvasName);
        DestroyNamed(HudLayout.EventSystemName);
        DestroyNamed(HudLayout.HudRootName);
    }

    [Test]
    public void DecorativeBoard_IncludesPlayableCellsAndFullFrameBounds()
    {
        Vector2 playable = BoardVisualLayout.GetPlayableSize(8, 8, 0.6f);
        Vector2 decorative = BoardViewportLayout.GetDecorativeBoardSize(library, 8, 8, 0.6f);
        float frameScale = BoardVisualLayout.GetFrameScale(library, 8, 8, 0.6f);
        Vector2 frameFull = frameSprite.bounds.size * frameScale;
        float backplateScale = BoardVisualLayout.GetBackplateScale(library, 8, 8, 0.6f);
        Vector2 backplateFull = backplateSprite.bounds.size * backplateScale;

        Assert.AreEqual(4.8f, playable.x, 0.0001f);
        Assert.GreaterOrEqual(decorative.x, playable.x);
        Assert.GreaterOrEqual(decorative.y, playable.y);
        Assert.GreaterOrEqual(decorative.x, frameFull.x);
        Assert.GreaterOrEqual(decorative.y, frameFull.y);
        Assert.GreaterOrEqual(decorative.x, backplateFull.x);
        Assert.GreaterOrEqual(decorative.y, backplateFull.y);
        Assert.AreEqual(0.6f, BoardViewportLayout.DefaultCellSize, 0.0001f);
    }

    [Test]
    public void FixedOrthographicSize_ClipsNarrowPortraitBoards()
    {
        Vector2 decorative = BoardViewportLayout.GetDecorativeBoardSize(library, 8, 8, 0.6f);
        Vector2 iPhone = new Vector2(1170f, 2532f);
        float aspect = iPhone.x / iPhone.y;
        Vector2 viewport = BackgroundLayout.GetViewportWorldSize(BoardViewportLayout.DefaultOrthographicSize, aspect);

        Assert.Greater(decorative.x, viewport.x);
        Assert.Greater(BoardVisualLayout.GetPlayableSize(8, 8, 0.6f).x, viewport.x);
    }

    [Test]
    public void Fitting_KeepsBoardVisibleOnIPhoneAndAndroidPortraitAspects()
    {
        AssertFits(new Vector2(1080f, 1920f), new Rect(0f, 0f, 1080f, 1920f));
        AssertFits(new Vector2(1170f, 2532f), new Rect(0f, 102f, 1170f, 2289f));
        AssertFits(new Vector2(1179f, 2556f), new Rect(0f, 102f, 1179f, 2301f));
        AssertFits(new Vector2(1290f, 2796f), new Rect(0f, 102f, 1290f, 2550f));
        AssertFits(new Vector2(1080f, 2340f), new Rect(0f, 0f, 1080f, 2340f));
        AssertFits(new Vector2(1080f, 2400f), new Rect(0f, 0f, 1080f, 2400f));
        AssertFits(new Vector2(1440f, 3200f), new Rect(0f, 80f, 1440f, 3040f));
    }

    [Test]
    public void Fitting_UsesAspectAwareOrthographicSizeWithoutChangingCellWorldPositions()
    {
        Vector2 boardSize = BoardViewportLayout.GetDecorativeBoardSize(library, 8, 8, 0.6f);
        Vector2 screen = new Vector2(1170f, 2532f);
        Rect safeArea = new Rect(0f, 102f, 1170f, 2289f);
        Rect available = BoardViewportLayout.GetAvailableScreenRect(safeArea, screen);
        float fitted = BoardViewportLayout.GetOrthographicSize(boardSize, available, screen);

        Assert.Greater(fitted, BoardViewportLayout.DefaultOrthographicSize);
        Assert.AreNotEqual(BoardViewportLayout.DefaultOrthographicSize, fitted);

        Vector3 first = BoardVisualLayout.GetCellLocalPosition(0, 0, 8, 8, 0.6f);
        Vector3 last = BoardVisualLayout.GetCellLocalPosition(7, 7, 8, 8, 0.6f);
        Assert.AreEqual(-2.1f, first.x, 0.0001f);
        Assert.AreEqual(2.1f, last.x, 0.0001f);
        Assert.AreEqual(Vector3.zero, BoardVisualLayout.GetBoardCenter(8, 8, 0.6f));
    }

    [Test]
    public void CameraFitter_AppliesComputedSizeAndKeepsWorldInputMapping()
    {
        GameObject cameraObject = new GameObject("ResponsiveLayoutCamera");
        ownedObjects.Add(cameraObject);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.transform.position = new Vector3(0f, 0f, -10f);

        GameObject host = new GameObject("ResponsiveLayoutFitter");
        ownedObjects.Add(host);
        BoardVisualRenderer renderer = host.AddComponent<BoardVisualRenderer>();
        renderer.BindLibrary(library);
        BoardCameraFitter fitter = host.AddComponent<BoardCameraFitter>();
        fitter.Bind(null, camera);

        Vector2 screen = new Vector2(1170f, 2532f);
        Rect safeArea = new Rect(0f, 102f, 1170f, 2289f);
        fitter.Apply(safeArea, screen);

        Assert.Greater(camera.orthographicSize, 5f);
        Assert.AreEqual(fitter.AppliedOrthographicSize, camera.orthographicSize, 0.0001f);
        Assert.AreEqual(-10f, camera.transform.position.z, 0.0001f);

        Vector2 boardSize = fitter.AppliedBoardSize;
        Rect available = BoardViewportLayout.GetAvailableScreenRect(safeArea, screen);
        Assert.IsTrue(BoardViewportLayout.ContainsBoard(
            boardSize,
            camera.transform.position,
            camera.orthographicSize,
            available,
            screen));

        Vector3 cell = BoardVisualLayout.GetCellLocalPosition(0, 0, 8, 8, 0.6f);
        Vector2 screenPoint = BoardViewportLayout.WorldToScreenPoint(
            cell,
            camera.transform.position,
            camera.orthographicSize,
            screen.x / screen.y,
            screen);
        Assert.Greater(screenPoint.x, available.xMin);
        Assert.Less(screenPoint.x, available.xMax);
        Assert.Greater(screenPoint.y, available.yMin);
        Assert.Less(screenPoint.y, available.yMax);
        Assert.AreEqual(-2.1f, cell.x, 0.0001f);
        Assert.AreEqual(-2.1f, cell.y, 0.0001f);
    }

    [Test]
    public void HudBars_KeepHorizontalMarginsOnTopAndObjectives()
    {
        GameplayHud hud = HudFactory.Ensure();
        ownedObjects.Add(hud.gameObject);

        RectTransform topBar = hud.transform.Find("TopBar") as RectTransform;
        RectTransform objectiveBar = hud.transform.Find("ObjectiveBar") as RectTransform;
        Assert.IsNotNull(topBar);
        Assert.IsNotNull(objectiveBar);
        Assert.AreEqual(-HudLayout.BarHorizontalMargin * 2f, topBar.sizeDelta.x, 0.01f);
        Assert.AreEqual(-HudLayout.BarHorizontalMargin * 2f, objectiveBar.sizeDelta.x, 0.01f);
        Assert.AreEqual(HudLayout.TopBarHeight, topBar.sizeDelta.y, 0.01f);
        Assert.AreEqual(HudLayout.BottomBarHeight, objectiveBar.sizeDelta.y, 0.01f);

        float marginFraction = HudLayout.BarHorizontalMargin / HudLayout.ReferenceResolution.x;
        Assert.GreaterOrEqual(marginFraction, BoardViewportLayout.MinHorizontalPaddingFraction);
        Assert.LessOrEqual(marginFraction, BoardViewportLayout.MaxHorizontalPaddingFraction);
    }

    [Test]
    public void VisibleFrame_OccupiesTargetWidthOnIPhone12ProWhenHeightPermits()
    {
        BoardVisualLibrary production = AssetDatabase.LoadAssetAtPath<BoardVisualLibrary>(
            "Assets/ScriptableObjects/Visuals/BoardVisualLibrary.asset");
        Assert.IsNotNull(production);

        Vector2 screen = new Vector2(1170f, 2532f);
        Rect safeArea = new Rect(0f, 0f, 1170f, 2532f);
        Vector2 visible = BoardViewportLayout.GetVisibleBoardSize(production, 8, 8, 0.6f);
        Vector2 decorative = BoardViewportLayout.GetDecorativeBoardSize(production, 8, 8, 0.6f);
        float frameScale = BoardVisualLayout.GetFrameScale(production, 8, 8, 0.6f);
        Vector2 visibleFrame = BoardVisualLayout.GetVisibleWorldSize(
            production.Frame,
            production.FrameWidthFraction,
            production.FrameHeightFraction,
            frameScale);

        Assert.Less(visible.x, decorative.x);
        Assert.AreEqual(visibleFrame.x, visible.x, 0.001f);

        Rect available = BoardViewportLayout.GetAvailableScreenRect(safeArea, screen);
        float orthographicSize = BoardViewportLayout.GetOrthographicSize(visible, available, screen);
        Vector3 cameraPosition = BoardViewportLayout.GetCameraPosition(
            available,
            screen,
            orthographicSize,
            BoardViewportLayout.DefaultCameraZ);
        float occupancy = BoardViewportLayout.GetScreenWidthOccupancy(visibleFrame.x, orthographicSize, screen);

        Assert.GreaterOrEqual(occupancy, 0.90f);
        Assert.LessOrEqual(occupancy, 0.9105f);
        Assert.IsTrue(BoardViewportLayout.ContainsBoard(visible, cameraPosition, orthographicSize, available, screen));
        Assert.IsTrue(BoardViewportLayout.ContainsBoard(
            BoardVisualLayout.GetPlayableSize(8, 8, 0.6f),
            cameraPosition,
            orthographicSize,
            available,
            screen));

        float playCenterY = (available.yMin + available.yMax) * 0.5f;
        Vector2 boardCenter = BoardViewportLayout.WorldToScreenPoint(
            Vector3.zero,
            cameraPosition,
            orthographicSize,
            screen.x / screen.y,
            screen);
        Assert.AreEqual(playCenterY, boardCenter.y, 0.51f);
    }

    [Test]
    public void CameraFitter_UsesVisibleFrameSizeForIPhone12Pro()
    {
        BoardVisualLibrary production = AssetDatabase.LoadAssetAtPath<BoardVisualLibrary>(
            "Assets/ScriptableObjects/Visuals/BoardVisualLibrary.asset");
        Assert.IsNotNull(production);

        GameObject cameraObject = new GameObject("VisibleFrameCamera");
        ownedObjects.Add(cameraObject);
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.orthographic = true;
        camera.orthographicSize = 5f;
        camera.transform.position = new Vector3(0f, 0f, -10f);

        GameObject host = new GameObject("VisibleFrameFitter");
        ownedObjects.Add(host);
        BoardVisualRenderer renderer = host.AddComponent<BoardVisualRenderer>();
        renderer.BindLibrary(production);
        BoardCameraFitter fitter = host.AddComponent<BoardCameraFitter>();
        fitter.Bind(null, camera);

        Vector2 screen = new Vector2(1170f, 2532f);
        Rect safeArea = new Rect(0f, 0f, 1170f, 2532f);
        fitter.Apply(safeArea, screen);

        Vector2 visible = BoardViewportLayout.GetVisibleBoardSize(production, 8, 8, 0.6f);
        Assert.AreEqual(visible.x, fitter.AppliedBoardSize.x, 0.001f);
        Assert.AreEqual(visible.y, fitter.AppliedBoardSize.y, 0.001f);

        float occupancy = BoardViewportLayout.GetScreenWidthOccupancy(
            visible.x,
            camera.orthographicSize,
            screen);
        Assert.GreaterOrEqual(occupancy, 0.90f);
        Assert.LessOrEqual(occupancy, 0.9105f);
        Assert.AreEqual(-2.1f, BoardVisualLayout.GetCellLocalPosition(0, 0, 8, 8, 0.6f).x, 0.0001f);

        AssertVisibleOccupancy(production, new Vector2(1080f, 1920f), new Rect(0f, 0f, 1080f, 1920f));
        AssertVisibleOccupancy(production, new Vector2(1170f, 2532f), new Rect(0f, 102f, 1170f, 2289f));
        AssertVisibleOccupancy(production, new Vector2(1080f, 2400f), new Rect(0f, 0f, 1080f, 2400f));
        AssertVisibleOccupancy(production, new Vector2(1080f, 2340f), new Rect(0f, 0f, 1080f, 2340f));
    }

    [Test]
    public void ProductionLibrary_FitsCompleteFrameOnSupportedPortraitAspects()
    {
        BoardVisualLibrary production = AssetDatabase.LoadAssetAtPath<BoardVisualLibrary>(
            "Assets/ScriptableObjects/Visuals/BoardVisualLibrary.asset");
        Assert.IsNotNull(production);
        Assert.IsNotNull(production.Frame);

        Vector2 decorative = BoardViewportLayout.GetDecorativeBoardSize(production, 8, 8, 0.6f);
        float frameScale = BoardVisualLayout.GetFrameScale(production, 8, 8, 0.6f);
        Vector2 frameFull = production.Frame.bounds.size * frameScale;
        Assert.GreaterOrEqual(decorative.x + 0.0001f, frameFull.x);
        Assert.GreaterOrEqual(decorative.y + 0.0001f, frameFull.y);

        AssertProductionFits(production, new Vector2(1080f, 1920f), new Rect(0f, 0f, 1080f, 1920f));
        AssertProductionFits(production, new Vector2(1170f, 2532f), new Rect(0f, 102f, 1170f, 2289f));
        AssertProductionFits(production, new Vector2(1080f, 2400f), new Rect(0f, 0f, 1080f, 2400f));
    }

    private static void AssertVisibleOccupancy(BoardVisualLibrary production, Vector2 screen, Rect safeArea)
    {
        Vector2 visible = BoardViewportLayout.GetVisibleBoardSize(production, 8, 8, 0.6f);
        Rect available = BoardViewportLayout.GetAvailableScreenRect(safeArea, screen);
        float orthographicSize = BoardViewportLayout.GetOrthographicSize(visible, available, screen);
        Vector3 cameraPosition = BoardViewportLayout.GetCameraPosition(
            available,
            screen,
            orthographicSize,
            BoardViewportLayout.DefaultCameraZ);
        float occupancy = BoardViewportLayout.GetScreenWidthOccupancy(visible.x, orthographicSize, screen);

        Assert.IsTrue(BoardViewportLayout.ContainsBoard(visible, cameraPosition, orthographicSize, available, screen));
        if (Mathf.Approximately(safeArea.xMin, 0f) && Mathf.Approximately(safeArea.xMax, screen.x))
        {
            Assert.GreaterOrEqual(occupancy, 0.90f);
            Assert.LessOrEqual(occupancy, 0.9105f);
        }
        else
        {
            Assert.GreaterOrEqual(occupancy, 0.90f);
        }
    }

    private void AssertFits(Vector2 screen, Rect safeArea)
    {
        Vector2 boardSize = BoardViewportLayout.GetDecorativeBoardSize(library, 8, 8, 0.6f);
        AssertFitted(boardSize, screen, safeArea);
    }

    private void AssertProductionFits(BoardVisualLibrary production, Vector2 screen, Rect safeArea)
    {
        Vector2 boardSize = BoardViewportLayout.GetDecorativeBoardSize(production, 8, 8, 0.6f);
        AssertFitted(boardSize, screen, safeArea);
    }

    private static void AssertFitted(Vector2 boardSize, Vector2 screen, Rect safeArea)
    {
        Assert.IsTrue(HudLayout.SupportsPortraitAspect(screen.x / screen.y));
        Rect available = BoardViewportLayout.GetAvailableScreenRect(safeArea, screen);
        float orthographicSize = BoardViewportLayout.GetOrthographicSize(boardSize, available, screen);
        Vector3 cameraPosition = BoardViewportLayout.GetCameraPosition(
            available,
            screen,
            orthographicSize,
            BoardViewportLayout.DefaultCameraZ);

        Assert.IsTrue(BoardViewportLayout.ContainsBoard(boardSize, cameraPosition, orthographicSize, available, screen));

        float leftPadding = BoardViewportLayout.GetHorizontalPaddingFraction(
            boardSize, cameraPosition, orthographicSize, screen, true);
        float rightPadding = BoardViewportLayout.GetHorizontalPaddingFraction(
            boardSize, cameraPosition, orthographicSize, screen, false);
        Assert.IsTrue(BoardViewportLayout.PaddingIsWithinTarget(leftPadding), "left " + leftPadding);
        Assert.IsTrue(BoardViewportLayout.PaddingIsWithinTarget(rightPadding), "right " + rightPadding);
        if (Mathf.Approximately(safeArea.xMin, 0f) && Mathf.Approximately(safeArea.xMax, screen.x))
        {
            Assert.LessOrEqual(leftPadding, BoardViewportLayout.MaxHorizontalPaddingFraction + 0.01f);
            Assert.LessOrEqual(rightPadding, BoardViewportLayout.MaxHorizontalPaddingFraction + 0.01f);
        }
        Assert.Greater(available.width, 0f);
        Assert.Greater(available.height, 0f);
        Assert.GreaterOrEqual(available.xMin, screen.x * BoardViewportLayout.MinHorizontalPaddingFraction - 0.51f);
        Assert.LessOrEqual(available.xMax, screen.x * (1f - BoardViewportLayout.MinHorizontalPaddingFraction) + 0.51f);
    }

    private Sprite CreateSprite(string name, int width, int height)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.name = name + "_tex";
        Color32[] pixels = new Color32[width * height];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color32(255, 255, 255, 255);
        }

        texture.SetPixels32(pixels);
        texture.Apply(false, false);
        ownedObjects.Add(texture);

        Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        sprite.name = name;
        ownedObjects.Add(sprite);
        return sprite;
    }

    private static void DestroyNamed(string objectName)
    {
        GameObject[] objects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include);
        for (int i = 0; i < objects.Length; i++)
        {
            if (objects[i] != null && objects[i].name == objectName)
            {
                Object.DestroyImmediate(objects[i]);
            }
        }
    }
}
