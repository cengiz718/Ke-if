#if UNITY_EDITOR
using EmirAli.Kesif;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.EventSystems;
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
            camera.transform.position = new Vector3(0f, 18f, -24f);
            camera.transform.rotation = Quaternion.Euler(38f, 0f, 0f);
            camera.orthographic = true;
            camera.orthographicSize = 16f;
            cameraObject.AddComponent<AudioListener>();
            // Required for IPointerClickHandler on 3D colliders (touch and mouse).
            cameraObject.AddComponent<PhysicsRaycaster>();

            var lightObject = new GameObject("Warm Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            light.transform.rotation = Quaternion.Euler(45f, -30f, 0f);

            CreateMaterial("Island Mint", new Color(0.30f, 0.72f, 0.60f));
            CreateMaterial("Island Blue", new Color(0.35f, 0.62f, 0.86f));
            CreateMaterial("Island Gold", new Color(0.96f, 0.72f, 0.30f));
            CreateMaterial("Hero Teal", new Color(0.12f, 0.42f, 0.48f));
            CreateMaterial("Hero Skin", new Color(0.93f, 0.68f, 0.49f));
            CreateMaterial("Hero Hair", new Color(0.20f, 0.13f, 0.09f));
            CreateMaterial("Hero Pants", new Color(0.12f, 0.25f, 0.48f));
            CreateMaterial("Hero Shoes", new Color(0.12f, 0.13f, 0.16f));
            CreateMaterial("Hero White", new Color(0.98f, 0.98f, 0.94f));
            CreateMaterial("Hero Pupil", new Color(0.05f, 0.06f, 0.08f));
            CreateMaterial("Hero Backpack", new Color(0.95f, 0.58f, 0.16f));

            var islandObjects = new GameObject[Names.Length];
            for (int i = 0; i < Names.Length; i++)
            {
                int col = i % 5;
                int row = i / 5;
                float x = (col - 2) * 5.0f;
                float z = (1.5f - row) * 4.5f;
                var island = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                island.name = "Island_" + (i + 1).ToString("00") + "_" + Names[i];
                islandObjects[i] = island;
                island.transform.position = new Vector3(x, 0f, z);
                island.transform.localScale = new Vector3(4.1f, 0.75f, 3.5f);
                island.GetComponent<Renderer>().sharedMaterial =
                    GetMaterial(i % 3 == 0 ? "Island Gold" : i % 3 == 1 ? "Island Mint" : "Island Blue");
                var label = new GameObject("Island Label");
                label.transform.SetParent(island.transform, false);
                label.transform.localPosition = new Vector3(0f, 0.65f, 0f);
                var mesh = label.AddComponent<TextMesh>();
                mesh.text = Names[i];
                mesh.fontSize = 42;
                mesh.characterSize = 0.075f;
                mesh.anchor = TextAnchor.MiddleCenter;
                mesh.alignment = TextAlignment.Center;
                mesh.color = new Color(0.08f, 0.16f, 0.22f);
            }

            CreateHero();

            var eventSystemObject = new GameObject("EventSystem");
            var eventSystem = eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();

            var canvasObject = new GameObject("Discovery UI");
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();

            var safeRootObject = new GameObject("Safe Area");
            var safeRoot = safeRootObject.AddComponent<RectTransform>();
            safeRoot.SetParent(canvas.transform, false);
            safeRoot.anchorMin = Vector2.zero;
            safeRoot.anchorMax = Vector2.one;
            safeRoot.offsetMin = Vector2.zero;
            safeRoot.offsetMax = Vector2.zero;
            safeRootObject.AddComponent<SafeAreaFitter>();

            var narratorObject = new GameObject("Offline Narrator");
            var narrator = narratorObject.AddComponent<OfflineNarrator>();

            var controllerObject = new GameObject("Discovery World Controller");
            var controller = controllerObject.AddComponent<DiscoveryWorldController>();
            for (int i = 0; i < islandObjects.Length; i++)
            {
                var touchHandler = islandObjects[i].AddComponent<IslandTouchHandler>();
                touchHandler.Configure(controller, "world-" + (i + 1), Names[i]);
            }

            var header = CreateText(safeRoot, "Title", "EMİR ALİ'NİN KEŞİF DÜNYASI", 38,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -35f), new Vector2(1100f, 70f));
            header.color = new Color(0.08f, 0.16f, 0.22f);
            header.fontStyle = FontStyle.Bold;
            var profileSummary = CreateText(safeRoot, "Profile Summary", "Kaşif • 4 yaş • 0 yıldız", 19,
                new Vector2(0.25f, 1f), new Vector2(0.25f, 1f), new Vector2(0f, -125f), new Vector2(700f, 40f));
            profileSummary.color = new Color(0.12f, 0.24f, 0.30f);

            var selected = CreateText(safeRoot, "Selected World", "Bir keşif adası seç!", 28,
                new Vector2(0.27f, 0f), new Vector2(0.27f, 0f), new Vector2(0f, 180f), new Vector2(650f, 58f));
            selected.color = new Color(0.08f, 0.16f, 0.22f);
            var status = CreateText(safeRoot, "Status", "Merhaba kaşif! Hangi adayı keşfetmek istersin?", 22,
                new Vector2(0.27f, 0f), new Vector2(0.27f, 0f), new Vector2(0f, 115f), new Vector2(720f, 60f));
            status.color = new Color(0.08f, 0.16f, 0.22f);

            var gridObject = new GameObject("Island Selection Grid");
            var grid = gridObject.AddComponent<RectTransform>();
            grid.SetParent(safeRoot, false);
            grid.anchorMin = new Vector2(1f, 0.5f);
            grid.anchorMax = new Vector2(1f, 0.5f);
            grid.pivot = new Vector2(1f, 0.5f);
            grid.anchoredPosition = new Vector2(-25f, 0f);
            grid.sizeDelta = new Vector2(900f, 790f);
            var gridLayout = gridObject.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(210f, 132f);
            gridLayout.spacing = new Vector2(10f, 10f);
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 4;
            gridLayout.childAlignment = TextAnchor.MiddleCenter;

            GameObject firstButton = null;
            for (int i = 0; i < Names.Length; i++)
            {
                int index = i;
                var button = CreateButton(grid, "Island Button " + (i + 1), Names[i], 20);
                button.onClick.AddListener(() => controller.SelectIsland(
                    "world-" + (index + 1), Names[index]));
                if (i == 0) firstButton = button.gameObject;
            }

            var playButton = CreateButton(safeRoot, "Start Activity", "ETKİNLİĞE BAŞLA", 26);
            SetRect(playButton.GetComponent<RectTransform>(),
                new Vector2(0.27f, 0f), new Vector2(0.27f, 0f),
                new Vector2(0f, 35f), new Vector2(460f, 76f));
            playButton.onClick.AddListener(controller.OpenActivity);

            // Offline mini-game panel.
            var activityPanel = CreatePanel(safeRoot, "Activity Panel",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(1120f, 760f), new Color(0.96f, 0.98f, 1f, 0.99f));
            var activityTitle = CreateText(activityPanel.transform, "Activity Title", "KEŞİF ETKİNLİĞİ", 34,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -75f), new Vector2(900f, 70f));
            activityTitle.color = new Color(0.08f, 0.16f, 0.22f);
            activityTitle.fontStyle = FontStyle.Bold;
            var instruction = CreateText(activityPanel.transform, "Activity Instruction", "Soruyu dikkatle dinle ve doğru cevabı seç.", 30,
                new Vector2(0.5f, 0.72f), new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(950f, 120f));
            instruction.color = new Color(0.08f, 0.16f, 0.22f);
            var feedback = CreateText(activityPanel.transform, "Activity Feedback", "Hazırsan başlayalım!", 24,
                new Vector2(0.5f, 0.18f), new Vector2(0.5f, 0.18f), Vector2.zero, new Vector2(950f, 65f));
            feedback.color = new Color(0.10f, 0.35f, 0.25f);

            var answerButtons = new Button[3];
            var answerLabels = new Text[3];
            for (int i = 0; i < 3; i++)
            {
                int option = i;
                var answer = CreateButton(activityPanel.transform, "Answer " + (i + 1), "SEÇENEK " + (i + 1), 27);
                SetRect(answer.GetComponent<RectTransform>(),
                    new Vector2(0.5f, 0.48f), new Vector2(0.5f, 0.48f),
                    new Vector2(0f, 100f - i * 112f), new Vector2(760f, 88f));
                answerButtons[i] = answer;
                answerLabels[i] = answer.GetComponentInChildren<Text>();
            }

            var hintButton = CreateButton(activityPanel.transform, "Hint Button", "İPUCU", 21);
            SetRect(hintButton.GetComponent<RectTransform>(),
                new Vector2(0.16f, 0f), new Vector2(0.16f, 0f),
                new Vector2(0f, 55f), new Vector2(190f, 68f));
            var repeatButton = CreateButton(activityPanel.transform, "Repeat Button", "YÖNERGEYİ TEKRARLA", 17);
            SetRect(repeatButton.GetComponent<RectTransform>(),
                new Vector2(0.48f, 0f), new Vector2(0.48f, 0f),
                new Vector2(0f, 55f), new Vector2(300f, 68f));
            var nextButton = CreateButton(activityPanel.transform, "Next Activity Button", "SONRAKİ ETKİNLİK", 17);
            SetRect(nextButton.GetComponent<RectTransform>(),
                new Vector2(0.82f, 0f), new Vector2(0.82f, 0f),
                new Vector2(0f, 55f), new Vector2(250f, 68f));
            nextButton.interactable = false;
            var closeActivity = CreateButton(activityPanel.transform, "Close Activity", "KAPAT", 20);
            SetRect(closeActivity.GetComponent<RectTransform>(),
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-100f, -48f), new Vector2(150f, 60f));
            closeActivity.onClick.AddListener(controller.CloseActivity);

            var game = activityPanel.AddComponent<ActivityGameController>();
            var gameSerialized = new SerializedObject(game);
            gameSerialized.FindProperty("titleLabel").objectReferenceValue = activityTitle;
            gameSerialized.FindProperty("instructionLabel").objectReferenceValue = instruction;
            gameSerialized.FindProperty("feedbackLabel").objectReferenceValue = feedback;
            gameSerialized.FindProperty("choiceButtons").arraySize = answerButtons.Length;
            gameSerialized.FindProperty("choiceLabels").arraySize = answerLabels.Length;
            for (int i = 0; i < answerButtons.Length; i++)
            {
                gameSerialized.FindProperty("choiceButtons").GetArrayElementAtIndex(i).objectReferenceValue = answerButtons[i];
                gameSerialized.FindProperty("choiceLabels").GetArrayElementAtIndex(i).objectReferenceValue = answerLabels[i];
            }
            gameSerialized.FindProperty("hintButton").objectReferenceValue = hintButton;
            gameSerialized.FindProperty("repeatButton").objectReferenceValue = repeatButton;
            gameSerialized.FindProperty("nextButton").objectReferenceValue = nextButton;
            gameSerialized.FindProperty("narrator").objectReferenceValue = narrator;
            gameSerialized.ApplyModifiedPropertiesWithoutUndo();
            activityPanel.SetActive(false);

            var controllerSerialized = new SerializedObject(controller);
            controllerSerialized.FindProperty("statusLabel").objectReferenceValue = status;
            controllerSerialized.FindProperty("selectedWorldLabel").objectReferenceValue = selected;
            controllerSerialized.FindProperty("profileSummaryLabel").objectReferenceValue = profileSummary;
            controllerSerialized.FindProperty("activityPanel").objectReferenceValue = activityPanel;
            controllerSerialized.FindProperty("activityController").objectReferenceValue = game;
            controllerSerialized.FindProperty("narrator").objectReferenceValue = narrator;
            controllerSerialized.ApplyModifiedPropertiesWithoutUndo();

            // PIN-protected parent settings.
            var parentPanel = CreatePanel(safeRoot, "Parent Panel",
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero,
                new Vector2(820f, 650f), new Color(0.98f, 0.98f, 0.96f, 0.99f));
            var parentTitle = CreateText(parentPanel.transform, "Parent Title", "EBEVEYN ALANI", 32,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -70f), new Vector2(700f, 70f));
            parentTitle.color = new Color(0.08f, 0.16f, 0.22f);
            var parentStatus = CreateText(parentPanel.transform, "Parent Status", "İlk kullanımda PIN oluştur.", 23,
                new Vector2(0.5f, 0.04f), new Vector2(0.5f, 0.04f), Vector2.zero, new Vector2(700f, 42f));
            parentStatus.color = new Color(0.08f, 0.16f, 0.22f);
            var pinInput = CreateInputField(parentPanel.transform);
            SetRect(pinInput.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.52f),
                Vector2.zero, new Vector2(450f, 78f));
            var parentContent = new GameObject("Parent Content");
            parentContent.transform.SetParent(parentPanel.transform, false);
            var parentContentRect = parentContent.AddComponent<RectTransform>();
            SetRect(parentContentRect, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, -30f), new Vector2(730f, 360f));
            var profileList = CreateText(parentContent.transform, "Profile List",
                "ÇOCUK PROFİLLERİ", 18, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -80f), new Vector2(680f, 170f));
            profileList.color = new Color(0.08f, 0.16f, 0.22f);
            var childNameInput = CreateInputField(parentContent.transform);
            childNameInput.contentType = InputField.ContentType.Standard;
            childNameInput.characterLimit = 24;
            childNameInput.keyboardType = TouchScreenKeyboardType.Default;
            ((Text)childNameInput.placeholder).text = "Çocuğun adı";
            SetRect(childNameInput.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-160f, -65f), new Vector2(360f, 65f));
            var childAgeInput = CreateInputField(parentContent.transform);
            childAgeInput.contentType = InputField.ContentType.IntegerNumber;
            childAgeInput.characterLimit = 1;
            childAgeInput.keyboardType = TouchScreenKeyboardType.NumberPad;
            ((Text)childAgeInput.placeholder).text = "Yaş 3-7";
            SetRect(childAgeInput.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(230f, -65f), new Vector2(150f, 65f));
            var createProfileButton = CreateButton(parentContent.transform, "Create Child Profile", "PROFİL OLUŞTUR", 18);
            SetRect(createProfileButton.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(-160f, -155f), new Vector2(360f, 64f));
            var switchProfileButton = CreateButton(parentContent.transform, "Switch Child Profile", "SONRAKİ PROFİLİ SEÇ", 18);
            SetRect(switchProfileButton.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(230f, -155f), new Vector2(300f, 64f));
            parentContent.SetActive(false);
            var pinSubmit = CreateButton(parentPanel.transform, "PIN Submit", "GİRİŞ / PIN OLUŞTUR", 21);
            SetRect(pinSubmit.GetComponent<RectTransform>(),
                new Vector2(0.38f, 0.15f), new Vector2(0.38f, 0.15f),
                Vector2.zero, new Vector2(340f, 70f));
            var parentClose = CreateButton(parentPanel.transform, "Parent Close", "KAPAT", 21);
            SetRect(parentClose.GetComponent<RectTransform>(),
                new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-105f, -48f), new Vector2(190f, 62f));

            var parentController = parentPanel.AddComponent<ParentAreaController>();
            var parentSerialized = new SerializedObject(parentController);
            parentSerialized.FindProperty("panel").objectReferenceValue = parentPanel;
            parentSerialized.FindProperty("pinInput").objectReferenceValue = pinInput;
            parentSerialized.FindProperty("pinSubmitButton").objectReferenceValue = pinSubmit;
            parentSerialized.FindProperty("statusLabel").objectReferenceValue = parentStatus;
            parentSerialized.FindProperty("parentContent").objectReferenceValue = parentContent;
            parentSerialized.FindProperty("childNameInput").objectReferenceValue = childNameInput;
            parentSerialized.FindProperty("childAgeInput").objectReferenceValue = childAgeInput;
            parentSerialized.FindProperty("profileListLabel").objectReferenceValue = profileList;
            parentSerialized.ApplyModifiedPropertiesWithoutUndo();
            pinSubmit.onClick.AddListener(parentController.Submit);
            createProfileButton.onClick.AddListener(parentController.CreateChildProfile);
            switchProfileButton.onClick.AddListener(parentController.SwitchProfile);
            parentClose.onClick.AddListener(parentController.Close);
            parentPanel.SetActive(false);

            var parentOpen = CreateButton(safeRoot, "Parent Area Button", "EBEVEYN", 19);
            SetRect(parentOpen.GetComponent<RectTransform>(),
                new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(120f, -60f), new Vector2(210f, 58f));
            parentOpen.onClick.AddListener(parentController.Open);

            eventSystem.firstSelectedGameObject = firstButton;
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/DiscoveryWorld.unity");
            AssetDatabase.SaveAssets();
            if (!Application.isBatchMode)
                EditorUtility.DisplayDialog("Emir Ali", "20 eğitim adası, 20 örnek mini etkinlik, çevrimdışı ilerleme, sistem seslendirme yedeği ve PIN korumalı ebeveyn girişi oluşturuldu. Karakter ve görsel varlıklar prototip yer tutucudur.", "Tamam");
        }

        private static void CreateHero()
        {
            var root = new GameObject("Emir Ali - Procedural 3D Explorer");
            root.transform.position = new Vector3(-2f, 0f, -1.5f);
            root.AddComponent<HeroIdleAnimator>();

            CreateHeroPart(root.transform, PrimitiveType.Capsule, "Body",
                new Vector3(0f, 1.18f, 0f), new Vector3(0.66f, 0.78f, 0.40f), "Hero Teal");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Head",
                new Vector3(0f, 2.18f, 0f), new Vector3(0.72f, 0.76f, 0.68f), "Hero Skin");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Hair",
                new Vector3(0f, 2.48f, -0.01f), new Vector3(0.75f, 0.38f, 0.70f), "Hero Hair");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Left Eye",
                new Vector3(-0.19f, 2.23f, -0.305f), new Vector3(0.14f, 0.16f, 0.08f), "Hero White");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Right Eye",
                new Vector3(0.19f, 2.23f, -0.305f), new Vector3(0.14f, 0.16f, 0.08f), "Hero White");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Left Pupil",
                new Vector3(-0.19f, 2.22f, -0.36f), new Vector3(0.065f, 0.085f, 0.045f), "Hero Pupil");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Right Pupil",
                new Vector3(0.19f, 2.22f, -0.36f), new Vector3(0.065f, 0.085f, 0.045f), "Hero Pupil");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Nose",
                new Vector3(0f, 2.08f, -0.36f), new Vector3(0.09f, 0.09f, 0.07f), "Hero Skin");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Smile",
                new Vector3(0f, 1.98f, -0.345f), new Vector3(0.13f, 0.035f, 0.025f), "Hero Hair");

            var leftArm = CreateHeroPart(root.transform, PrimitiveType.Capsule, "Left Arm",
                new Vector3(-0.52f, 1.20f, 0f), new Vector3(0.22f, 0.58f, 0.22f), "Hero Skin");
            leftArm.localRotation = Quaternion.Euler(0f, 0f, 18f);
            var rightArm = CreateHeroPart(root.transform, PrimitiveType.Capsule, "Right Arm",
                new Vector3(0.52f, 1.20f, 0f), new Vector3(0.22f, 0.58f, 0.22f), "Hero Skin");
            rightArm.localRotation = Quaternion.Euler(0f, 0f, -18f);
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Left Hand",
                new Vector3(-0.62f, 0.68f, 0.02f), new Vector3(0.18f, 0.18f, 0.18f), "Hero Skin");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Right Hand",
                new Vector3(0.62f, 0.68f, 0.02f), new Vector3(0.18f, 0.18f, 0.18f), "Hero Skin");

            CreateHeroPart(root.transform, PrimitiveType.Capsule, "Left Leg",
                new Vector3(-0.20f, 0.38f, 0f), new Vector3(0.25f, 0.52f, 0.25f), "Hero Pants");
            CreateHeroPart(root.transform, PrimitiveType.Capsule, "Right Leg",
                new Vector3(0.20f, 0.38f, 0f), new Vector3(0.25f, 0.52f, 0.25f), "Hero Pants");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Left Shoe",
                new Vector3(-0.20f, 0.09f, 0.10f), new Vector3(0.30f, 0.16f, 0.42f), "Hero Shoes");
            CreateHeroPart(root.transform, PrimitiveType.Sphere, "Right Shoe",
                new Vector3(0.20f, 0.09f, 0.10f), new Vector3(0.30f, 0.16f, 0.42f), "Hero Shoes");
            CreateHeroPart(root.transform, PrimitiveType.Cube, "Backpack",
                new Vector3(0f, 1.25f, 0.32f), new Vector3(0.48f, 0.58f, 0.20f), "Hero Backpack");
        }

        private static Transform CreateHeroPart(Transform parent, PrimitiveType type,
            string name, Vector3 position, Vector3 scale, string materialName)
        {
            GameObject part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
            part.transform.localScale = scale;
            Renderer renderer = part.GetComponent<Renderer>();
            Material material = GetMaterial(materialName);
            if (renderer == null || material == null)
                throw new System.InvalidOperationException("Missing character renderer or material: " + materialName);
            renderer.sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) UnityEngine.Object.DestroyImmediate(collider);
            return part.transform;
        }

        private static Button CreateButton(Transform parent, string name, string label, int fontSize)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(260f, 76f);
            var image = go.AddComponent<Image>();
            image.color = new Color(0.88f, 0.94f, 0.99f, 0.98f);
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            button.navigation = new Navigation { mode = Navigation.Mode.Automatic };
            var text = CreateText(go.transform, "Label", label, fontSize,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            text.rectTransform.offsetMin = new Vector2(10f, 6f);
            text.rectTransform.offsetMax = new Vector2(-10f, -6f);
            text.color = new Color(0.08f, 0.16f, 0.22f);
            text.fontStyle = FontStyle.Bold;
            var focusObject = new GameObject("Focus Outline");
            focusObject.transform.SetParent(go.transform, false);
            var focusRect = focusObject.AddComponent<RectTransform>();
            focusRect.anchorMin = Vector2.zero;
            focusRect.anchorMax = Vector2.one;
            focusRect.offsetMin = new Vector2(-5f, -5f);
            focusRect.offsetMax = new Vector2(5f, 5f);
            var focusImage = focusObject.AddComponent<Image>();
            focusImage.color = new Color(1f, 0.72f, 0.18f, 0.08f);
            focusImage.raycastTarget = false;
            var outline = focusObject.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.62f, 0.08f, 1f);
            outline.effectDistance = new Vector2(5f, 5f);
            focusObject.SetActive(false);
            var focusTarget = go.AddComponent<TVFocusTarget>();
            var focusSerialized = new SerializedObject(focusTarget);
            focusSerialized.FindProperty("focusVisual").objectReferenceValue = focusObject;
            focusSerialized.ApplyModifiedPropertiesWithoutUndo();
            return button;
        }

        private static GameObject CreatePanel(Transform parent, string name,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            SetRect(rect, anchorMin, anchorMax, position, size);
            var image = go.AddComponent<Image>();
            image.color = color;
            return go;
        }

        private static InputField CreateInputField(Transform parent)
        {
            var go = new GameObject("Parent PIN Input");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            var image = go.AddComponent<Image>();
            image.color = Color.white;
            var input = go.AddComponent<InputField>();
            input.targetGraphic = image;
            input.contentType = InputField.ContentType.Pin;
            input.characterLimit = 8;
            input.keyboardType = TouchScreenKeyboardType.NumberPad;
            var text = CreateText(go.transform, "PIN Text", "", 30,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            text.color = new Color(0.08f, 0.16f, 0.22f);
            text.alignment = TextAnchor.MiddleCenter;
            text.rectTransform.offsetMin = new Vector2(15f, 8f);
            text.rectTransform.offsetMax = new Vector2(-15f, -8f);
            var placeholder = CreateText(go.transform, "Placeholder", "4-8 rakamlı PIN", 24,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            placeholder.color = new Color(0.45f, 0.48f, 0.52f);
            placeholder.rectTransform.offsetMin = new Vector2(15f, 8f);
            placeholder.rectTransform.offsetMax = new Vector2(-15f, -8f);
            input.textComponent = text;
            input.placeholder = placeholder;
            return input;
        }

        private static Text CreateText(Transform parent, string name, string value, int size,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 dimensions)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            SetRect(rect, anchorMin, anchorMax, position, dimensions);
            var text = go.AddComponent<Text>();
            text.text = value;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.alignment = TextAnchor.MiddleCenter;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static void SetRect(RectTransform rect, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 dimensions)
        {
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = dimensions;
        }

        private static void CreateMaterial(string name, Color color)
        {
            Shader shader = GraphicsSettings.currentRenderPipeline != null
                ? Shader.Find("Universal Render Pipeline/Lit")
                : Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Sprites/Default");
            if (shader == null) throw new System.InvalidOperationException("No supported shader was found for the discovery scene.");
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
            return AssetDatabase.LoadAssetAtPath<Material>(
                "Assets/Materials/" + name.Replace(" ", "") + ".mat");
        }
    }
}
#endif
