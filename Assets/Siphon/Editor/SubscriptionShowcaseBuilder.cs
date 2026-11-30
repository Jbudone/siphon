using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Siphon.Editor
{
    public static class SubscriptionShowcaseBuilder
    {
        public const string Folder = "Assets/Siphon/Art/SubscriptionShowcase";
        public const string ScenePath = "Assets/Siphon/Scenes/SubscriptionShowcase.unity";
        public static readonly string[] Models = { "Generator", "Supply", "Heavy", "Scout" };
        public static readonly string[] Surfaces = { "basalt", "snow", "industrial-deck" };
        public static readonly string[] Sounds = { "pulse-shot", "pulse-impact", "disc-launch", "disc-impact", "jet-loop", "grapple-launch" };
        public static void Identity()
        {
            string projectPath = Directory.GetParent(Path.GetFullPath(Application.dataPath)).FullName;
            Debug.Log("SHOWCASE actual projectPath: " + projectPath);
            VerifyIdentity(PlayerSettings.productGUID.ToString(),
                AssetDatabase.AssetPathToGUID("Assets/Siphon/Scenes/MovementPlayground.unity"),
                AssetDatabase.AssetPathToGUID("Assets/Siphon/Art/PulseRifle/PulseRifle.prefab"));
            Debug.Log("SHOWCASE projectPath verified: " + projectPath);
        }
        internal static void VerifyIdentity(string productGuid, string playgroundGuid, string rifleGuid)
        {
            if (productGuid != "af630b67-3870-f4ad-9ac7-c4a52eefa7cc"
                || playgroundGuid != "f69a1a4c5ccee1cc29a40e6061efc1b5"
                || rifleGuid != "02a14fecd593cafd9bf84b0a5633099c")
                throw new Exception("Wrong Unity project: Siphon product GUID and baseline asset GUIDs are required; actual product=" + productGuid + ", playground=" + playgroundGuid + ", rifle=" + rifleGuid + "; see logged actual projectPath.");
        }
        [MenuItem("Siphon/Build subscription showcase scene")]
        public static void Build()
        {
            Identity(); AssetDatabase.Refresh();
            foreach (string name in Models)
            {
                var importer = (ModelImporter)AssetImporter.GetAtPath(Folder + "/" + name + "/model.fbx");
                if (importer == null) throw new Exception("Missing model " + name);
                importer.addCollider = false; importer.materialImportMode = ModelImporterMaterialImportMode.None;
                importer.importAnimation = false; importer.SaveAndReimport();
                MaterialFor(name, true);
            }
            foreach (string name in Surfaces) MaterialFor(name, false);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.3f, 0.33f, 0.38f);
            RenderSettings.fog = false;
            var light = new GameObject("Gallery key light").AddComponent<Light>(); light.type = LightType.Directional;
            light.intensity = 1.2f; light.transform.rotation = Quaternion.Euler(45, -35, 0); light.shadows = LightShadows.Soft;
            var fill = new GameObject("Gallery fill light").AddComponent<Light>(); fill.type = LightType.Directional;
            fill.intensity = 0.45f; fill.transform.rotation = Quaternion.Euler(35, 150, 0);
            var camera = new GameObject("Gallery camera").AddComponent<Camera>(); camera.tag = "MainCamera";
            camera.backgroundColor = new Color(0.045f, 0.065f, 0.09f); camera.clearFlags = CameraClearFlags.SolidColor;
            camera.nearClipPlane = 0.1f; camera.farClipPlane = 100; camera.gameObject.AddComponent<AudioListener>();
            var control = new GameObject("Showcase controls").AddComponent<SubscriptionShowcase>(); control.view = camera;
            control.audition = control.gameObject.AddComponent<AudioSource>(); control.audition.playOnAwake = false;
            control.audition.volume = 0.2f; control.audition.spatialBlend = 0;
            control.clips = new AudioClip[Sounds.Length];
            for (int i = 0; i < Sounds.Length; i++)
            {
                string path = Folder + "/Audio/" + Sounds[i] + ".wav";
                var importer = (AudioImporter)AssetImporter.GetAtPath(path);
                if (importer == null) throw new Exception("Missing audio " + path);
                var settings = importer.defaultSampleSettings; settings.loadType = AudioClipLoadType.DecompressOnLoad;
                settings.compressionFormat = AudioCompressionFormat.PCM; settings.preloadAudioData = true;
                importer.defaultSampleSettings = settings; importer.SaveAndReimport();
                control.clips[i] = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            }
            var neutral = Solid("Plinth", new Color(0.1f, 0.14f, 0.19f));
            Cube("Gallery floor", new Vector3(0, -0.14f, 1), new Vector3(19, 0.2f, 15), Solid("Floor", new Color(0.055f, 0.075f, 0.1f)));
            control.exhibits = new Transform[7]; control.labels = new TextMesh[7];
            control.titles = new[] { "Power generator · 3m", "Supply locker · 2m", "Heavy infantry · 1.9m", "Scout infantry · 1.8m", "Basalt · PBR study", "Snow · PBR study", "Industrial deck · PBR study" };
            float[] dimensions = { 3, 2, 1.9f, 1.8f };
            for (int i = 0; i < Models.Length; i++)
            {
                var root = new GameObject(Models[i]); var mesh = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/" + Models[i] + "/model.fbx"), root.transform);
                if (i >= 1) mesh.transform.localRotation = Quaternion.Euler(0, 180, 0);
                var renderers = mesh.GetComponentsInChildren<Renderer>(); var bounds = BoundsOf(renderers);
                float scale = dimensions[i] / (i == 0 ? bounds.size.x : bounds.size.y); mesh.transform.localScale *= scale;
                mesh.transform.localPosition = new Vector3(-bounds.center.x * scale, -bounds.min.y * scale, -bounds.center.z * scale);
                foreach (var renderer in renderers)
                {
                    var mats = renderer.sharedMaterials; for (int m = 0; m < mats.Length; m++) mats[m] = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/" + Models[i] + "/Surface.mat"); renderer.sharedMaterials = mats;
                }
                string prefab = Folder + "/" + Models[i] + "/" + Models[i] + ".prefab";
                PrefabUtility.SaveAsPrefabAsset(root, prefab); UnityEngine.Object.DestroyImmediate(root);
                root = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefab));
                root.transform.position = new Vector3(-6 + i * 4, 0.4f, 4);
                control.exhibits[i] = root.transform;
                Cube(Models[i] + " plinth", new Vector3(-6 + i * 4, 0.18f, 4), new Vector3(3.5f, 0.4f, 3), neutral);
                control.labels[i] = Label((i + 1) + " / " + Models[i], new Vector3(-6 + i * 4, 0.65f, 2.25f));
            }
            for (int i = 0; i < Surfaces.Length; i++)
            {
                float x = -5 + i * 5; var root = new GameObject(Surfaces[i]); root.transform.position = new Vector3(x, 0, -2);
                control.exhibits[i + 4] = root.transform;
                var material = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/" + Surfaces[i] + "/Surface.mat");
                var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere); sphere.name = "Surface sphere";
                sphere.transform.SetParent(root.transform, false); sphere.transform.localPosition = new Vector3(0, 1.1f, 0); sphere.transform.localScale = Vector3.one * 1.5f;
                sphere.GetComponent<Renderer>().sharedMaterial = material; UnityEngine.Object.DestroyImmediate(sphere.GetComponent<Collider>());
                var floor = Cube("Surface tile", new Vector3(x, 0.03f, -2), new Vector3(3.6f, 0.1f, 3.6f), material);
                floor.transform.SetParent(root.transform, true);
                control.labels[i + 4] = Label((i + 5) + " / " + Surfaces[i], new Vector3(x, 0.4f, -4));
            }
            camera.transform.position = new Vector3(12, 10, -17); camera.transform.LookAt(new Vector3(0, -0.5f, 1)); camera.fieldOfView = 46;
            AssetDatabase.SaveAssets(); EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("SHOWCASE scene saved; existing scenes/build settings untouched.");
        }
        public static Bounds BoundsOf(Renderer[] renderers)
        { if (renderers.Length == 0) throw new Exception("No renderer"); var bounds = renderers[0].bounds; foreach (var r in renderers) bounds.Encapsulate(r.bounds); return bounds; }
        private static void MaterialFor(string name, bool meshy)
        {
            string folder = Folder + "/" + name;
            foreach (string path in Directory.GetFiles(folder, "*.png"))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = Path.GetFileName(path) == "normal.png" ? TextureImporterType.NormalMap : TextureImporterType.Default;
                importer.sRGBTexture = Path.GetFileName(path) == (meshy ? "base_color.png" : "basecolor.png");
                importer.alphaSource = TextureImporterAlphaSource.FromInput; importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 2048; importer.SaveAndReimport();
            }
            var mat = Solid(name + "/Surface", Color.white);
            mat.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/" + (meshy ? "base_color.png" : "basecolor.png")));
            mat.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/normal.png")); mat.EnableKeyword("_NORMALMAP");
            mat.SetTexture("_MetallicGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "/metallic_smoothness.png"));
            mat.SetFloat("_Metallic", 1); mat.SetFloat("_Smoothness", 1); mat.SetFloat("_SmoothnessTextureChannel", 0); mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            // Unity AI supplies smoothness directly; Meshy roughness was inverted during staging.
            mat.SetTextureScale("_BaseMap", Vector2.one); EditorUtility.SetDirty(mat);
        }
        private static Material Solid(string name, Color color)
        {
            string path = Folder + "/" + name + ".mat"; var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) { mat = new Material(Shader.Find(RenderSetup.LitShader)); AssetDatabase.CreateAsset(mat, path); }
            mat.color = color; EditorUtility.SetDirty(mat); return mat;
        }
        private static GameObject Cube(string name, Vector3 position, Vector3 size, Material material)
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube); cube.name = name; cube.transform.position = position;
            cube.transform.localScale = size; cube.GetComponent<Renderer>().sharedMaterial = material; UnityEngine.Object.DestroyImmediate(cube.GetComponent<Collider>()); return cube;
        }
        private static TextMesh Label(string title, Vector3 position)
        {
            var text = new GameObject(title).AddComponent<TextMesh>(); text.text = title; text.anchor = TextAnchor.MiddleCenter;
            text.characterSize = 0.03f; text.fontSize = 64; text.color = new Color(0.7f, 0.85f, 0.95f);
            text.transform.position = position; text.transform.rotation = Quaternion.identity; return text;
        }
        [MenuItem("Siphon/Build subscription showcase Linux")]
        public static void BuildLinux()
        {
            Identity(); Directory.CreateDirectory("Builds/SubscriptionShowcase");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { ScenePath }, locationPathName = "Builds/SubscriptionShowcase/Siphon.x86_64", target = BuildTarget.StandaloneLinux64, options = BuildOptions.Development });
            if (report.summary.result != BuildResult.Succeeded) throw new Exception("Showcase build failed: " + report.summary.result);
            Debug.Log("SHOWCASE Linux build succeeded: bytes=" + report.summary.totalSize);
        }
    }
}
