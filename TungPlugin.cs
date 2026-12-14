using System;
using System.IO;
using BepInEx;
using UnityEngine;
using UnityEngine.Rendering;

namespace STT
{
    [BepInPlugin(PluginInfo.GUID, PluginInfo.Name, PluginInfo.Version)]
    public class TungPlugin : BaseUnityPlugin
    {
        private const float SpawnDelay = 10f;
        private const float TungYaw = 235.5176f;
        private const float TungHeight = 1.120439f;

        private static readonly Vector3 StumpSpot = new Vector3(-63.17729f, 11.89031f, -81.79498f);

        private static readonly string[] ShaderNames =
        {
            "Universal Render Pipeline/Unlit",
            "Universal Render Pipeline/Simple Lit",
            "Universal Render Pipeline/Lit",
            "GorillaTag/UberShader",
            "Unlit/Texture",
            "Standard"
        };

        private GameObject tung;
        private bool spawnAttempted;

        private void Update()
        {
            if (spawnAttempted || Camera.main == null || Time.realtimeSinceStartup < SpawnDelay)
                return;

            spawnAttempted = true;
            try
            {
                SpawnTung();
            }
            catch (Exception ex)
            {
                Logger.LogError($"Couldn't spawn Tung: {ex}");
            }
        }

        private void SpawnTung()
        {
            Mesh tungMesh = TungMesh.Read(OpenAsset("tung.mesh"));
            Material bark = CreateBark(LoadSkin());

            tung = new GameObject("Stump Tung Tung");
            DontDestroyOnLoad(tung);
            tung.AddComponent<MeshFilter>().sharedMesh = tungMesh;

            MeshRenderer tungRenderer = tung.AddComponent<MeshRenderer>();
            tungRenderer.sharedMaterial = bark;
            tungRenderer.shadowCastingMode = ShadowCastingMode.Off;

            float scale = TungHeight / Mathf.Max(0.0001f, tungMesh.bounds.max.y);
            tung.transform.position = StumpSpot;
            tung.transform.rotation = Quaternion.Euler(0f, TungYaw, 0f);
            tung.transform.localScale = Vector3.one * scale;

            Logger.LogInfo($"Tung is on the stump ({bark.shader.name})");
        }

        private static Texture2D LoadSkin()
        {
            using (Stream png = OpenAsset("tung.png"))
            using (MemoryStream pngBytes = new MemoryStream())
            {
                png.CopyTo(pngBytes);
                Texture2D skin = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                skin.LoadImage(pngBytes.ToArray());
                skin.wrapMode = TextureWrapMode.Repeat;
                return skin;
            }
        }

        private static Material CreateBark(Texture2D skin)
        {
            Material bark = new Material(PickShader());

            if (bark.HasProperty("_BaseMap"))
                bark.SetTexture("_BaseMap", skin);
            if (bark.HasProperty("_MainTex"))
                bark.SetTexture("_MainTex", skin);
            if (bark.HasProperty("_BaseColor"))
                bark.SetColor("_BaseColor", Color.white);
            if (bark.HasProperty("_Color"))
                bark.SetColor("_Color", Color.white);

            bark.mainTexture = skin;
            return bark;
        }

        private static Shader PickShader()
        {
            foreach (string shaderName in ShaderNames)
            {
                Shader shader = Shader.Find(shaderName);
                if (shader != null)
                    return shader;
            }

            foreach (MeshRenderer sceneRenderer in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                Material sceneMaterial = sceneRenderer.sharedMaterial;
                if (sceneMaterial != null && sceneMaterial.HasProperty("_BaseMap"))
                    return sceneMaterial.shader;
            }

            return null;
        }

        private static Stream OpenAsset(string assetName)
        {
            return typeof(TungPlugin).Assembly.GetManifestResourceStream(assetName)
                ?? throw new FileNotFoundException($"{assetName} isn't embedded in the plugin");
        }
    }
}
