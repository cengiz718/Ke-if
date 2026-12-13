#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.UI;
using System.IO;

namespace EmirAli.Kesif.Editor
{
    public static class BootstrapSceneBuilder
    {
        private static readonly string[] Names = {
            "Dil ve Konuşma", "Özbakım", "Hayvanlar", "Meslekler", "Renkler",
            "Matematik", "Zekâ ve Mantık", "Sanat", "Müzik", "İngilizce",
            "Bilim ve Uzay", "Sağlıklı Yaşam", "Duygular", "Okula Hazırlık",
            "Masallar", "Trafik Güvenliği", "Çevre ve Doğa", "Motor Beceriler",
            "Aile ve Günlük Yaşam", "Kitap Dünyası"
        };

        [MenuItem("Emir Ali/Build First Discovery World Scene")]
        public static void Build()
        {
            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory("Assets/Materials");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0f, 18f, -23f);
            camera.transform.rotation = Quaternion.Euler(38f, 0f, 0f);
            camera.orthographic = true;
            camera.orthographicSize = 15f;
            cameraObject.AddComponent<AudioListener>();

            var lightObject = new GameObject("Warm Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            CreateMaterial("Island Mint", new Color(0.30f, 0.72f, 0.60f));
            CreateMaterial("Island Blue", new Color(0.35f, 0.62f, 0.86f));
            CreateMaterial("Island Gold", new Color(0.96f, 0.72f, 0.30f));
            CreateMaterial("Cloud White", new Color(0.92f, 0.96f, 1f));
            CreateMaterial("Hero Teal", new Color(0.12f, 0.42f, 0.48f));

            for (int i = 0; i < Names.Length; i++)
            {
                int col = i % 5;
                int row = i / 5;
                float x = (col - 2) * 5.4f;
                float z = (1.5f - row) * 5.0f;
                var island = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                island.name = "Island_" + (i + 1).ToString("00") + "_" + Names[i];
                island.transform.position = new Vector3(x, 0f, z);
                island.transform.localScale = new Vector3(4.4f, 0.8f, 3.7f);
                island.GetComponent<Renderer>().sharedMaterial =
                    GetMaterial(i % 3 == 0 ? "Island Gold" : i % 3 == 1 ? "Island Mint" : "Island Blue");

                var label = new GameObject("Label");
                label.transform.SetParent(island.transform, false);
                label.transform.localPosition = new Vector3(0f, 0.65f, 0f);
                var text = label.AddComponent<TextMesh>();
                text.text = Names[i];
                text.fontSize = 48;
                text.characterSize = 0.08f;
                text.anchor = TextAnchor.MiddleCenter;
                text.alignment = TextAlignment.Center;
                text.color = new Color(0.10f, 0.18f, 0.25f);
            }

            var hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            hero.name = "Emir Ali - Temporary Character Placeholder";
            hero.transform.position = new Vector3(0f, 1.25f, -1.5f);
            hero.transform.localScale = new Vector3(0.7f, 1.1f, 0.7f);
            hero.GetComponent<Renderer>().sharedMaterial = GetMaterial("Hero Teal");

            var canvasObject = new GameObject("Discovery UI");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.AddComponent<GraphicRaycaster>();
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            var controllerObject = new GameObject("Discovery World Controller");
            var controller = controllerObject.AddComponent<DiscoveryWorldController>();
            var header = CreateText(canvas.transform, "Title", "EMİR ALİ'NİN KEŞİF DÜNYASI", 30,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -38f), new Vector2(900f, 60f));
            header.color = new Color(0.10f, 0.18f, 0.25f);
            var selected = CreateText(canvas.transform, "Selected World", "Bir keşif adası seç!", 22,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 28f), new Vector2(800f, 50f));
            var status = CreateText(canvas.transform, "Status", "Merhaba kaşif! Hangi adayı keşfetmek istersin?", 18,
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, 72f), new Vector2(1000f, 45f));
            controllerObject.GetComponent<DiscoveryWorldController>();
            var serialized = new SerializedObject(controller);
            serialized.FindProperty("statusLabel").objectReferenceValue = status;
            serialized.FindProperty("selectedWorldLabel").objectReferenceValue = selected;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            var grid = new GameObject("Island Selection Grid").AddComponent<RectTransform>();
            grid.SetParent(canvas.transform, false);
            grid.anchorMin = new Vector2(1f, 0.5f);
            grid.anchorMax = new Vector2(1f, 0.5f);
            grid.pivot = new Vector2(1f, 0.5f);
            grid.anchoredPosition = new Vector2(-22f, 0f);
            grid.sizeDelta = new Vector2(230f, 620f);
            var layout = grid.gameObject.AddComponent<VerticalLayoutGroup>();
            layout.spacing = 5f;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = true;
            layout.childControlWidth = true;
            for (int i = 0; i < Names.Length; i++)
            {
                int index = i;
                var buttonObject = new GameObject("Island Button " + (i + 1));
                buttonObject.transform.SetParent(grid, false);
                var image = buttonObject.AddComponent<Image>();
                image.color = new Color(1f, 1f, 1f, 0.92f);
                var button = buttonObject.AddComponent<Button>();
                button.navigation = new Navigation { mode = Navigation.Mode.Automatic };
                var label = CreateText(buttonObject.transform, "Label", Names[i], 14,
                    Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                label.rectTransform.offsetMin = new Vector2(5f, 2f);
                label.rectTransform.offsetMax = new Vector2(-5f, -2f);
                label.color = new Color(0.10f, 0.18f, 0.25f);
                button.targetGraphic = image;
                button.onClick.AddListener(() => controller.SelectIsland(
                    "world-" + (index + 1), Names[index]));
                if (i == 0)
                    UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(buttonObject);
            }

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/DiscoveryWorld.unity");
            AssetDatabase.SaveAssets();
            if (!Application.isBatchMode)
                EditorUtility.DisplayDialog("Emir Ali", "İlk keşif dünyası sahnesi oluşturuldu. Bu sahne prototip yer tutucular içerir; karakter ve sanat varlıkları daha sonra değiştirilecektir.", "Tamam");
        }

        private static Text CreateText(Transform parent, string name, string value, int size,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 dimensions)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.anchoredPosition = position;
            rect.sizeDelta = dimensions;
            var text = go.AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static void CreateMaterial(string name, Color color)
        {
            Shader shader = GraphicsSettings.currentRenderPipeline != null
                ? Shader.Find("Universal Render Pipeline/Lit")
                : Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader);
            material.name = name;
            material.color = color;
            string path = "Assets/Materials/" + name.Replace(" ", "") + ".mat";
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
                AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(material, path);
        }

        private static Material GetMaterial(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/" + name.Replace(" ", "") + ".mat");
        }
    }
}
#endif
