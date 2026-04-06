using UnityEngine;
using System.IO;

public class PlanetBaker : MonoBehaviour
{
    public float TextureSize = 4096; // Размер текстуры для развертки (ближайшая степень двойки для 212к вершин - 4096x4096)
    public MeshRenderer planetGenRenderer; // Ваш Shader Graph материал
    public MeshRenderer planetRendRenderer;
    public MeshRenderer cloudRendRenderer;
    public RenderTexture bakedTextureHeight;
    public RenderTexture bakedTextureClippedHeight;
    public RenderTexture bakedTexturePrecipitation;
    public RenderTexture bakedTextureTemperature;
    public RenderTexture bakedTextureRiverMap;
    public RenderTexture bakedPositionMap;
    // public RenderTexture bakedTextureMetallic;
    // public RenderTexture bakedTextureSmoothness;
    public RenderTexture bakedTextureFlowMap;

    public Camera bakeCamera; // Камера для рендеринга развертки
    Material planetGenMaterial;
    Material planetRenderMaterial;
    Material cloudsRenderMaterial;
    void Start()
    {
       Mesh sharedPlanetMesh = planetGenRenderer.gameObject.GetComponent<MeshFilter>().sharedMesh;
        planetRendRenderer.gameObject.GetComponent<MeshFilter>().sharedMesh = sharedPlanetMesh;
        cloudRendRenderer.gameObject.GetComponent<MeshFilter>().sharedMesh = sharedPlanetMesh;
        planetGenMaterial = planetGenRenderer.material;
        planetRenderMaterial = planetRendRenderer.material;
        cloudsRenderMaterial = cloudRendRenderer.material;
        //MapVerticesToUV2(sharedPlanetMesh);
        BakePlanet();
    }
    void MapVerticesToUV2(Mesh mesh)
    {
        int texSize = 1024; // Ближайший квадрат для 212к вершин
        Vector2[] uv2 = new Vector2[mesh.vertexCount];

        for (int i = 0; i < mesh.vertexCount; i++)
        {
            // Вычисляем координаты x, y в сетке 512x512
            float x = ((float)i % (float)texSize) + 0.5f; // +0.5 чтобы попасть в центр пикселя
            float y = ((float)i / (float)texSize) + 0.5f;

            // Переводим в диапазон 0..1 для UV
            uv2[i] = new Vector2(x / (float)texSize, y / (float)texSize);
        }
        mesh.uv2 = uv2;
        // Теперь каждая вершина знает, в какой пиксель она "смотрит"
    }

    void BakePlanet()
    {
        planetGenRenderer.gameObject.SetActive(true);

        bakedTextureHeight = new RenderTexture(4096, 4096, 0, RenderTextureFormat.RFloat);
        bakedTextureHeight.filterMode = FilterMode.Trilinear; // Или Trilinear для плавности
        bakedTextureHeight.wrapMode = TextureWrapMode.Repeat; // Убирает шов (линию смены дат)
        bakedTextureHeight.anisoLevel = 8; // Можно чуть поднять для четкости под углом
        bakedTextureHeight.antiAliasing = 8;
        // bakedTexture.useMipMap = false;
        bakedTextureHeight.Create();

        bakedTextureClippedHeight = new RenderTexture(4096, 4096, 0, RenderTextureFormat.RFloat);
        bakedTextureClippedHeight.filterMode = FilterMode.Trilinear; // Или Trilinear для плавности
        bakedTextureClippedHeight.wrapMode = TextureWrapMode.Repeat; // Убирает шов (линию смены дат)
        bakedTextureClippedHeight.anisoLevel = 8; // Можно чуть поднять для четкости под углом
        bakedTextureClippedHeight.antiAliasing = 8;
        bakedTextureClippedHeight.Create();

        bakedTexturePrecipitation = new RenderTexture(4096, 4096, 0, RenderTextureFormat.RFloat);
        bakedTexturePrecipitation.filterMode = FilterMode.Trilinear; // Или Trilinear для плавности
        bakedTexturePrecipitation.wrapMode = TextureWrapMode.Repeat; // Убирает шов (линию смены дат)
        bakedTexturePrecipitation.anisoLevel = 8; // Можно чуть поднять для четкости под углом
        bakedTexturePrecipitation.antiAliasing = 8;
        bakedTexturePrecipitation.Create();

        bakedTextureTemperature = new RenderTexture(4096, 4096, 0, RenderTextureFormat.RFloat);
        bakedTextureTemperature.filterMode = FilterMode.Trilinear; // Или Trilinear для плавности
        bakedTextureTemperature.wrapMode = TextureWrapMode.Repeat; // Убирает шов (линию смены дат)
        bakedTextureTemperature.anisoLevel = 8; // Можно чуть поднять для четкости под углом
        bakedTextureTemperature.antiAliasing = 8;
        bakedTextureTemperature.Create();

        bakedTextureRiverMap = new RenderTexture(4096, 4096, 0, RenderTextureFormat.RGFloat);
        bakedTextureRiverMap.filterMode = FilterMode.Trilinear; // Или Trilinear для плавности
        bakedTextureRiverMap.wrapMode = TextureWrapMode.Repeat; // Убирает шов (линию смены дат)
        bakedTextureRiverMap.anisoLevel = 8; // Можно чуть поднять для четкости под углом
        bakedTextureRiverMap.antiAliasing = 8;
        bakedTextureRiverMap.Create();

        bakedPositionMap = new RenderTexture(512, 512, 0, RenderTextureFormat.ARGBFloat);
        bakedPositionMap.filterMode = FilterMode.Trilinear; // Или Trilinear для плавности
        bakedPositionMap.wrapMode = TextureWrapMode.Repeat; // Убирает шов (линию смены дат)
        bakedPositionMap.anisoLevel = 8; // Можно чуть поднять для четкости под углом
        bakedPositionMap.antiAliasing = 8;
        bakedPositionMap.Create();

       /* bakedTextureSmoothness = new RenderTexture(4096, 4096, 0, RenderTextureFormat.RFloat);
        bakedTextureSmoothness.filterMode = FilterMode.Trilinear; // Или Trilinear для плавности
        bakedTextureSmoothness.wrapMode = TextureWrapMode.Repeat; // Убирает шов (линию смены дат)
        bakedTextureSmoothness.anisoLevel = 8; // Можно чуть поднять для четкости под углом
        bakedTextureSmoothness.antiAliasing = 8;
        bakedTextureSmoothness.Create();*/

        bakedTextureFlowMap = new RenderTexture(512, 512, 0, RenderTextureFormat.RGFloat);
        bakedTextureFlowMap.filterMode = FilterMode.Trilinear; // Или Trilinear для плавности
        bakedTextureFlowMap.wrapMode = TextureWrapMode.Repeat; // Убирает шов (линию смены дат)
        bakedTextureFlowMap.anisoLevel = 8; // Можно чуть поднять для четкости под углом
        bakedTextureFlowMap.antiAliasing = 8;
        bakedTextureFlowMap.Create();


        float delta = 1.0f / 512f; // 11 пикселей от края для избежания артефактов
        Matrix4x4 m = Matrix4x4.Ortho(-1.0f, 1.0f, -1, 1, -2, 2);
        bakeCamera.projectionMatrix = m;

        planetGenMaterial.SetFloat("_RenderMode", 0);
        bakeCamera.targetTexture = bakedTextureHeight;
        bakeCamera.Render();
       // SaveRTToFile(bakedTextureHeight, "Debug_Planet_Height");

        planetGenMaterial.SetFloat("_RenderMode", 1);
        bakeCamera.targetTexture = bakedTextureClippedHeight;
        bakeCamera.Render();
       // SaveRTToFile(bakedTextureClippedHeight, "Debug_Planet_ClippedHeight");

        planetGenMaterial.SetFloat("_RenderMode", 2);
        bakeCamera.targetTexture = bakedTexturePrecipitation;
        bakeCamera.Render();
       // SaveRTToFile(bakedTexturePrecipitation, "Debug_Planet_Precipitation");

        planetGenMaterial.SetFloat("_RenderMode", 3);
        bakeCamera.targetTexture = bakedTextureTemperature;
        bakeCamera.Render();
       // SaveRTToFile(bakedTextureTemperature, "Debug_Planet_Temperature");

        planetGenMaterial.SetFloat("_RenderMode", 4);
        bakeCamera.targetTexture = bakedTextureRiverMap;
        bakeCamera.Render();
       // SaveRTToFile(bakedTextureRiverMap, "Debug_Planet_RiverMap");

        planetGenMaterial.SetFloat("_RenderMode", 5);
        bakeCamera.targetTexture = bakedPositionMap;
        bakeCamera.Render();
       // SaveRTToFile(bakedPositionMap, "Debug_Planet_Position");

       /* planetGenMaterial.SetFloat("_RenderMode", 6);
        bakeCamera.targetTexture = bakedTextureSmoothness;
        bakeCamera.Render();
        SaveRTToFile(bakedTextureSmoothness, "Debug_Planet_Smoothness");*/

        
        planetGenMaterial.SetFloat("_RenderMode", 7);
        bakeCamera.targetTexture = bakedTextureFlowMap;
        bakeCamera.Render();
        SaveRTToFile(bakedTextureFlowMap, "Debug_Planet_FlowMap");


        bakeCamera.ResetProjectionMatrix();
        bakeCamera.targetTexture = null;
        planetRenderMaterial.SetTexture("_Height", bakedTextureHeight);
        planetRenderMaterial.SetTexture("_ClippedHeight", bakedTextureClippedHeight);
        planetRenderMaterial.SetTexture("_Precipitation", bakedTexturePrecipitation);
        planetRenderMaterial.SetTexture("_Temperature", bakedTextureTemperature);
        planetRenderMaterial.SetTexture("_RiverMap", bakedTextureRiverMap);


        //planetRenderMaterial.SetTexture("_Smoothness", bakedTextureSmoothness);
        cloudsRenderMaterial.SetTexture("_PositionMap", bakedPositionMap);
        cloudsRenderMaterial.SetTexture("_FlowMap", bakedTextureFlowMap);
        //cloudsRenderMaterial.SetTexture("_Cloud", bakedTextureClouds);
        planetGenRenderer.gameObject.SetActive(false);

    }
    public void SaveRTToFile(RenderTexture rt, string fileName)
    {
        // 1. Создаем временную Texture2D с такими же размерами
        Texture2D tex = new Texture2D(rt.width, rt.height, rt.format==RenderTextureFormat.RGFloat?TextureFormat.RGFloat: (rt.format == RenderTextureFormat.ARGBFloat?TextureFormat.ARGB32: TextureFormat.RFloat), false);

        // 2. Делаем RenderTexture активной для чтения
        RenderTexture.active = rt;

        // 3. Копируем пиксели из GPU (RT) в RAM (Texture2D)
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();

        // 4. Кодируем в PNG
        byte[] bytes = tex.EncodeToPNG();

        // 5. Сохраняем в папку проекта
        string path = Application.dataPath + "/" + fileName + ".png";
        File.WriteAllBytes(path, bytes);

        // Очистка
        RenderTexture.active = null;
        DestroyImmediate(tex);

        Debug.Log("Текстура сохранена в: " + path);
    }
}
 