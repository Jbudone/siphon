using System;
using System.Collections;
using UnityEngine;

namespace Siphon
{
    // Presentation only: no war, movement, save or combat components in this scene.
    public sealed class SubscriptionShowcase : MonoBehaviour
    {
        public Camera view;
        public Transform[] exhibits;
        public string[] titles;
        public TextMesh[] labels;
        public AudioClip[] clips;
        public AudioSource audition;
        public int selected = -1;
        private float yaw = 190;
        private bool smoke;
        private string capture;
        private int soundIndex = -1;
        private string[] args;
        private void Start()
        {
            args = Environment.GetCommandLineArgs();
            smoke = Array.IndexOf(args, "--showcase-smoke") >= 0;
            int index = Array.IndexOf(args, "--showcase-capture");
            if (index >= 0 && index + 1 < args.Length) capture = args[index + 1];
            Select(-1);
            if (smoke) StartCoroutine(Smoke());
        }
        public void Play(int index)
        {
            if (index < 0 || index >= clips.Length || clips[index] == null) return;
            audition.Stop(); audition.clip = clips[index]; audition.loop = false;
            audition.Play(); soundIndex = index;
            Debug.Log("SHOWCASE audition " + clips[index].name + " samples=" + clips[index].samples);
        }
        public void Select(int index)
        {
            selected = index; yaw = 190;
            foreach (var label in labels) if (label != null) label.gameObject.SetActive(index < 0);
            PositionCamera();
        }
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
            if (Input.GetKeyDown(KeyCode.O)) Select(-1);
            for (int i = 0; i < exhibits.Length && i < 7; i++)
                if (Input.GetKeyDown(KeyCode.Alpha1 + i)) Select(i);
            if (selected >= 0)
            {
                yaw += Input.GetAxisRaw("Horizontal") * Time.deltaTime * 65;
                PositionCamera();
            }
        }
        private void PositionCamera()
        {
            if (selected < 0)
            {
                view.transform.position = new Vector3(12, 10, -17);
                view.transform.LookAt(new Vector3(0, -0.5f, 1)); view.fieldOfView = 46;
                return;
            }
            Vector3 target = exhibits[selected].position + Vector3.up * (selected < 2 ? 1.2f : selected < 4 ? 1f : 0.75f);
            float distance = selected < 2 ? 5 : selected < 4 ? 4.2f : 4.8f;
            view.transform.position = target + Quaternion.Euler(0, yaw, 0) * new Vector3(0, 1.2f, distance);
            view.transform.LookAt(target); view.fieldOfView = 43;
        }
        private void OnGUI()
        {
            float scale = Mathf.Max(0.65f, Screen.width / 1440f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
            GUI.Box(new Rect(20, 18, 1050, 104), "");
            GUI.Label(new Rect(36, 28, 1020, 28), "SIPHON  /  SUBSCRIPTION ASSET STUDY");
            GUI.Label(new Rect(36, 55, 1020, 26), "Four static Meshy candidates • three Unity AI surfaces • generated sound auditions");
            GUI.Label(new Rect(36, 82, 1020, 26), "1–7 focus exhibit  |  A / D orbit focused view  |  O overview  |  Escape quit");
            for (int i = 0; i < exhibits.Length; i++)
                if (GUI.Button(new Rect(20, 138 + i * 34, 210, 29), (i + 1) + "  " + titles[i])) Select(i);
            float bottom = Screen.height / scale - 138;
            GUI.Box(new Rect(20, bottom, 1120, 118), "");
            GUI.Label(new Rect(36, bottom + 8, 1080, 24), "Sound desk — one clip at a time, 20% source volume. Jet sample is a one-shot; seamless looping is unverified.");
            for (int i = 0; i < clips.Length; i++)
                if (GUI.Button(new Rect(36 + i * 164, bottom + 39, 156, 30), clips[i] == null ? "Missing sample" : clips[i].name)) Play(i);
            if (GUI.Button(new Rect(1028, bottom + 39, 90, 30), "Stop")) { audition.Stop(); soundIndex = -1; }
            GUI.Label(new Rect(36, bottom + 78, 1080, 25), "Visual candidates only: no rig, LOD, team masks or gameplay replacement. " +
                (selected < 0 ? "Overview" : titles[selected]) + (audition.isPlaying && soundIndex >= 0 ? "  /  Playing " + clips[soundIndex].name : ""));
        }
        private IEnumerator Smoke()
        {
            yield return new WaitForSeconds(2);
            for (int i = 0; i < clips.Length; i++)
            {
                Play(i); yield return new WaitForSeconds(0.2f);
                if (!audition.isPlaying) { Debug.LogError("SHOWCASE audition failed " + i); Application.Quit(1); yield break; }
                audition.Stop();
            }
            Debug.Log("SHOWCASE smoke: " + exhibits.Length + " exhibits, " + clips.Length + " playable clips; audition volume " + audition.volume);
            if (!string.IsNullOrEmpty(capture))
            {
                Select(-1); yield return new WaitForSeconds(1); yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(capture + "-overview.png"); yield return new WaitForSeconds(1);
                for (int i = 0; i < exhibits.Length; i++)
                {
                    Select(i); yield return new WaitForSeconds(0.3f); yield return new WaitForEndOfFrame();
                    ScreenCapture.CaptureScreenshot(capture + "-" + (i + 1) + ".png"); yield return new WaitForSeconds(0.4f);
                }
            }
            yield return new WaitForSeconds(1); Debug.Log("SHOWCASE SMOKE PASS"); Application.Quit(0);
        }
    }
}
