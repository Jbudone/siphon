using System;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Siphon.Editor
{
    public static class SubscriptionShowcaseValidation
    {
        public static void Run()
        {
            try
            {
                SubscriptionShowcaseBuilder.Identity();
                SubscriptionShowcaseBuilder.Build();
                EditorSceneManager.OpenScene(SubscriptionShowcaseBuilder.ScenePath);
                var control = UnityEngine.Object.FindAnyObjectByType<SubscriptionShowcase>();
                Require(control != null && control.view != null && control.exhibits.Length == 7 && control.labels.Length == 7, "Seven exhibits and camera serialized");
                Require(control.audition != null && !control.audition.playOnAwake && control.audition.volume <= 0.2f && control.audition.spatialBlend == 0, "Safe audition source");
                Require(control.clips.Length == 6 && control.view.GetComponent<AudioListener>() != null, "Audio listener and six clips");
                foreach (var clip in control.clips)
                {
                    Require(clip != null && clip.samples > 0 && clip.length > 0 && clip.channels > 0, "Imported playable clip");
                    var samples = new float[clip.samples * clip.channels]; Require(clip.LoadAudioData() && clip.GetData(samples, 0), "Readable audio data");
                    bool signal = false; foreach (float sample in samples) { Require(!float.IsNaN(sample) && Mathf.Abs(sample) <= 1, "Finite unclipped sample"); signal |= Mathf.Abs(sample) > 0.0001f; }
                    Require(signal, "Audio contains signal: " + clip.name);
                }
                for (int i = 0; i < 4; i++)
                {
                    var root = control.exhibits[i]; Require(PrefabUtility.IsPartOfPrefabInstance(root.gameObject), "Persistent prefab " + root.name);
                    var bounds = SubscriptionShowcaseBuilder.BoundsOf(root.GetComponentsInChildren<Renderer>());
                    float expected = new[] { 3f, 2f, 1.9f, 1.8f }[i];
                    Require(Mathf.Abs((i == 0 ? bounds.size.x : bounds.size.y) - expected) < 0.002f, "Intentional scale " + root.name);
                    Require(root.GetComponentsInChildren<Collider>().Length == 0, "No gameplay colliders");
                    Debug.Log("SHOWCASE fitted " + root.name + " bounds=" + bounds.size);
                }
                foreach (var renderer in UnityEngine.Object.FindObjectsByType<Renderer>())
                    foreach (var material in renderer.sharedMaterials)
                        Require(material != null && material.shader != null && !ShaderUtil.ShaderHasError(material.shader)
                            && material.shader.name != "Hidden/InternalErrorShader", "No missing/pink scene materials: " + renderer.name);
                foreach (string path in Directory.GetFiles(SubscriptionShowcaseBuilder.Folder, "*.png", SearchOption.AllDirectories))
                {
                    var importer = (TextureImporter)AssetImporter.GetAtPath(path); string name = Path.GetFileName(path);
                    Require(importer != null && importer.sRGBTexture == (name == "base_color.png" || name == "basecolor.png"), "Texture color space: " + path);
                    Require((importer.textureType == TextureImporterType.NormalMap) == (name == "normal.png"), "Normal import: " + path);
                    if (name == "metallic_smoothness.png") Require(importer.DoesSourceTextureHaveAlpha(), "Smoothness alpha retained");
                }
                foreach (string name in SubscriptionShowcaseBuilder.Models) CheckMaterial(name);
                foreach (string name in SubscriptionShowcaseBuilder.Surfaces) CheckMaterial(name);
                foreach (string line in File.ReadAllLines("artifacts/showcase/baseline.sha256"))
                {
                    string[] fields = line.Split('|'); Require(File.Exists(fields[1]) && Hash(fields[1]) == fields[0], "Baseline bytes unchanged: " + fields[1]);
                }
                Require(UnityEngine.Object.FindAnyObjectByType<WarDirector>() == null && UnityEngine.Object.FindAnyObjectByType<PlaygroundPlayer>() == null, "Presentation scene isolated from gameplay");
                Debug.Log("SHOWCASE VALIDATION PASS: seven exhibits, six PCM clips, prefab scales, URP maps, linear data/normal imports, 194 baseline source/assets/settings unchanged.");
                EditorApplication.Exit(0);
            }
            catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }
        private static void CheckMaterial(string name)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(SubscriptionShowcaseBuilder.Folder + "/" + name + "/Surface.mat");
            Require(mat != null && mat.shader.name == RenderSetup.LitShader && mat.GetTexture("_BaseMap") != null
                && mat.GetTexture("_BumpMap") != null && mat.GetTexture("_MetallicGlossMap") != null
                && mat.IsKeywordEnabled("_NORMALMAP") && mat.IsKeywordEnabled("_METALLICSPECGLOSSMAP")
                && mat.GetFloat("_SmoothnessTextureChannel") == 0 && mat.GetFloat("_Smoothness") == 1, "URP PBR material " + name);
        }
        private static string Hash(string path)
        { using (var sha = SHA256.Create()) using (var file = File.OpenRead(path)) return BitConverter.ToString(sha.ComputeHash(file)).Replace("-", "").ToLowerInvariant(); }
        private static void Require(bool condition, string message) { if (!condition) throw new Exception(message); }
    }
}
