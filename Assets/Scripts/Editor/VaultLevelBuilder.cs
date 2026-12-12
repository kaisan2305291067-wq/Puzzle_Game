using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VaultEscape.Core;
using VaultEscape.Hazards;
using VaultEscape.Player;
using VaultEscape.UI;

namespace VaultEscape.Editor
{
    /// <summary>
    /// One-click Editor builder that configures tags, materials, prefabs, UI,
    /// and 3 escalating Neon Vault Escape scenes from ASCII grid layouts.
    /// </summary>
    public static class VaultLevelBuilder
    {
        private const string MenuPath = "Tools/Neon Vault Escape/Build Full Game";
        private const string MatsFolder = "Assets/Mats";
        private const string PrefabsFolder = "Assets/Prefabs";
        private const string ScenesFolder = "Assets/Scenes";

        private const string HazardTag = "Hazard";
        private const string EndPointTag = "EndPoint";
        private const string PlayerTag = "Player";

        private const float CellSize = 1.8f;
        private const float WallHeight = 1.35f;
        private const float FloorThickness = 0.25f;
        private const float DefaultTimeLimit = 10f;

        private struct MaterialPalette
        {
            public Material Floor;
            public Material Wall;
            public Material Player;
            public Material EndPoint;
            public Material Crimson;
            public Material Orange;
            public Material Cyan;
            public Material Magenta;
            public Material Gold;
            public Material SwitchBase;
        }

        private struct PrefabSet
        {
            public GameObject DeathBurst;
            public GameObject Player;
            public GameObject Wall;
            public GameObject FloorTile;
            public GameObject EndPoint;
            public GameObject Sweeper;
            public GameObject Piston;
            public GameObject PhaseBarrier;
            public GameObject SentryBeam;
            public GameObject SlidingGate;
            public GameObject PressureSwitch;
        }

        private static readonly string[] Level1Layout =
        {
            "#########",
            "#P..R...#",
            "#######.#",
            "#...R...#",
            "#.#######",
            "#...R..E#",
            "#########"
        };

        private static readonly string[] Level2Layout =
        {
            "#########",
            "#P.S.N..#",
            "#####.###",
            "#..R....#",
            "#.#######",
            "#..S.N..#",
            "#######.#",
            "#E..R...#",
            "#########"
        };

        private static readonly string[] Level3Layout =
        {
            "###########",
            "#P.L.S...K#",
            "#####.###.#",
            "#..R..N...#",
            "#.#########",
            "#..L.S.G.E#",
            "###########"
        };

        [MenuItem(MenuPath)]
        public static void BuildFullGame()
        {
            EnsureFolders();
            EnsureTagExists(HazardTag);
            EnsureTagExists(EndPointTag);

            MaterialPalette palette = CreateMaterials();
            PrefabSet prefabs = CreatePrefabs(palette);

            string[] scenePaths =
            {
                BuildLevelScene("Vault_Level_1", "Level 1", Level1Layout, prefabs),
                BuildLevelScene("Vault_Level_2", "Level 2", Level2Layout, prefabs),
                BuildLevelScene("Vault_Level_3", "Level 3", Level3Layout, prefabs)
            };

            UpdateBuildSettings(scenePaths);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorSceneManager.OpenScene(scenePaths[0], OpenSceneMode.Single);
            Debug.Log("[VaultLevelBuilder] Successfully built Neon Vault Escape (3 levels, prefabs, materials, UI).");
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets", "Mats");
            EnsureFolder("Assets", "Prefabs");
            EnsureFolder("Assets", "Scenes");
        }

        private static void EnsureFolder(string parent, string folderName)
        {
            string fullPath = $"{parent}/{folderName}";
            if (!AssetDatabase.IsValidFolder(fullPath))
            {
                AssetDatabase.CreateFolder(parent, folderName);
            }
        }

        private static void EnsureTagExists(string tagName)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            if (assets == null || assets.Length == 0)
            {
                Debug.LogWarning($"[VaultLevelBuilder] Could not load TagManager.asset to add tag '{tagName}'.");
                return;
            }

            SerializedObject tagManager = new SerializedObject(assets[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tagName)
                {
                    return;
                }
            }

            int index = tagsProp.arraySize;
            tagsProp.InsertArrayElementAtIndex(index);
            tagsProp.GetArrayElementAtIndex(index).stringValue = tagName;
            tagManager.ApplyModifiedProperties();
        }

        private static MaterialPalette CreateMaterials()
        {
            bool isUrp = GraphicsSettings.currentRenderPipeline != null;
            Shader shader = isUrp
                ? Shader.Find("Universal Render Pipeline/Lit")
                : Shader.Find("Standard");

            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            return new MaterialPalette
            {
                Floor = CreateMaterial("Mat_Floor_Obsidian", shader, isUrp, new Color(0.05f, 0.06f, 0.10f), Color.black, 0f, 0.35f),
                Wall = CreateMaterial("Mat_Wall_SlateBlue", shader, isUrp, new Color(0.16f, 0.23f, 0.35f), Color.black, 0f, 0.25f),
                Player = CreateMaterial("Mat_Player_Amber", shader, isUrp, new Color(1.0f, 0.65f, 0.10f), new Color(1.0f, 0.55f, 0.05f), 2.2f, 0.6f),
                EndPoint = CreateMaterial("Mat_EndPoint_Emerald", shader, isUrp, new Color(0.06f, 0.90f, 0.54f), new Color(0.05f, 0.95f, 0.50f), 2.4f, 0.7f),
                Crimson = CreateMaterial("Mat_Hazard_Crimson", shader, isUrp, new Color(1.0f, 0.10f, 0.28f), new Color(1.0f, 0.08f, 0.25f), 2.5f, 0.6f),
                Orange = CreateMaterial("Mat_Hazard_Orange", shader, isUrp, new Color(1.0f, 0.42f, 0.0f), new Color(1.0f, 0.35f, 0.0f), 2.3f, 0.55f),
                Cyan = CreateMaterial("Mat_Hazard_Cyan", shader, isUrp, new Color(0.0f, 0.88f, 1.0f), new Color(0.0f, 0.85f, 1.0f), 2.4f, 0.7f),
                Magenta = CreateMaterial("Mat_Hazard_Magenta", shader, isUrp, new Color(0.90f, 0.05f, 1.0f), new Color(0.90f, 0.05f, 1.0f), 2.6f, 0.7f),
                Gold = CreateMaterial("Mat_Hazard_Gold", shader, isUrp, new Color(1.0f, 0.82f, 0.08f), new Color(1.0f, 0.75f, 0.05f), 2.0f, 0.65f),
                SwitchBase = CreateMaterial("Mat_Switch_Base", shader, isUrp, new Color(0.12f, 0.16f, 0.24f), Color.black, 0f, 0.3f)
            };
        }

        private static Material CreateMaterial(
            string matName,
            Shader shader,
            bool isUrp,
            Color baseColor,
            Color emissionColor,
            float emissionIntensity,
            float smoothness)
        {
            string path = $"{MatsFolder}/{matName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = shader;
            }

            if (isUrp)
            {
                mat.SetColor("_BaseColor", baseColor);
                mat.SetFloat("_Smoothness", smoothness);
            }
            else
            {
                mat.SetColor("_Color", baseColor);
                mat.SetFloat("_Glossiness", smoothness);
            }

            if (emissionIntensity > 0f)
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", emissionColor * emissionIntensity);
            }
            else
            {
                mat.DisableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", Color.black);
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static PrefabSet CreatePrefabs(MaterialPalette palette)
        {
            GameObject deathBurst = CreateDeathBurstPrefab(palette.Player);
            return new PrefabSet
            {
                DeathBurst = deathBurst,
                Player = CreatePlayerPrefab(palette.Player, deathBurst),
                Wall = CreateBoxPrefab("PF_Wall", palette.Wall, new Vector3(CellSize, WallHeight, CellSize), null, false),
                FloorTile = CreateBoxPrefab("PF_FloorTile", palette.Floor, new Vector3(CellSize, FloorThickness, CellSize), null, false),
                EndPoint = CreateEndPointPrefab(palette.EndPoint),
                Sweeper = CreateSweeperPrefab(palette.Crimson, palette.SwitchBase),
                Piston = CreatePistonPrefab(palette.Orange, palette.SwitchBase),
                PhaseBarrier = CreatePhaseBarrierPrefab(palette.Cyan),
                SentryBeam = CreateSentryBeamPrefab(palette.Magenta, palette.SwitchBase),
                SlidingGate = CreateSlidingGatePrefab(palette.Gold),
                PressureSwitch = CreatePressureSwitchPrefab(palette.Gold, palette.SwitchBase)
            };
        }

        private static GameObject CreateDeathBurstPrefab(Material mat)
        {
            GameObject go = new GameObject("PF_DeathBurst");
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule main = ps.main;
            main.duration = 0.7f;
            main.loop = false;
            main.startLifetime = 0.55f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 8.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.30f);
            main.startColor = new Color(1.0f, 0.55f, 0.1f);
            main.stopAction = ParticleSystemStopAction.Destroy;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 24) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.25f;

            ParticleSystemRenderer renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.mesh = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
            renderer.sharedMaterial = mat;

            return SaveAsPrefab(go, "PF_DeathBurst");
        }

        private static GameObject CreatePlayerPrefab(Material playerMat, GameObject deathBurstPrefab)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "PF_Player";
            go.tag = PlayerTag;
            go.transform.localScale = new Vector3(0.76f, 0.76f, 0.76f);
            go.GetComponent<Renderer>().sharedMaterial = playerMat;

            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionY
                           | RigidbodyConstraints.FreezeRotationX
                           | RigidbodyConstraints.FreezeRotationY
                           | RigidbodyConstraints.FreezeRotationZ;

            PlayerController controller = go.AddComponent<PlayerController>();
            SerializedObject so = new SerializedObject(controller);
            so.FindProperty("moveSpeed").floatValue = 8.0f;
            so.FindProperty("deathEffectPrefab").objectReferenceValue = deathBurstPrefab;
            so.FindProperty("playerRenderer").objectReferenceValue = go.GetComponent<Renderer>();
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(go, "PF_Player");
        }

        private static GameObject CreateBoxPrefab(string prefabName, Material mat, Vector3 scale, string tagName, bool isTrigger)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = prefabName;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            if (!string.IsNullOrEmpty(tagName))
            {
                go.tag = tagName;
            }

            Collider col = go.GetComponent<Collider>();
            col.isTrigger = isTrigger;
            return SaveAsPrefab(go, prefabName);
        }

        private static GameObject CreateEndPointPrefab(Material emeraldMat)
        {
            GameObject root = new GameObject("PF_EndPoint");
            root.tag = EndPointTag;

            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.2f, 1.0f, 1.2f);
            trigger.center = new Vector3(0f, 0.4f, 0f);

            GameObject pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pad.name = "PadVisual";
            pad.transform.SetParent(root.transform, false);
            pad.transform.localPosition = new Vector3(0f, 0.08f, 0f);
            pad.transform.localScale = new Vector3(1.1f, 0.14f, 1.1f);
            pad.GetComponent<Renderer>().sharedMaterial = emeraldMat;
            Object.DestroyImmediate(pad.GetComponent<Collider>());

            EndPoint endPoint = root.AddComponent<EndPoint>();
            SerializedObject so = new SerializedObject(endPoint);
            so.FindProperty("visualRoot").objectReferenceValue = pad.transform;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(root, "PF_EndPoint");
        }

        private static GameObject CreateSweeperPrefab(Material crimsonMat, Material hubMat)
        {
            GameObject root = new GameObject("PF_SweeperHazard");

            GameObject hub = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            hub.name = "Hub";
            hub.transform.SetParent(root.transform, false);
            hub.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            hub.transform.localScale = new Vector3(0.45f, 0.25f, 0.45f);
            hub.GetComponent<Renderer>().sharedMaterial = hubMat;
            Object.DestroyImmediate(hub.GetComponent<Collider>());

            GameObject blades = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blades.name = "Blades";
            blades.tag = HazardTag;
            blades.transform.SetParent(root.transform, false);
            blades.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            blades.transform.localScale = new Vector3(1.65f, 0.22f, 0.22f);
            blades.GetComponent<Renderer>().sharedMaterial = crimsonMat;
            blades.GetComponent<Collider>().isTrigger = true;

            SweeperHazard sweeper = root.AddComponent<SweeperHazard>();
            SerializedObject so = new SerializedObject(sweeper);
            so.FindProperty("rotorTransform").objectReferenceValue = blades.transform;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(root, "PF_SweeperHazard");
        }

        private static GameObject CreatePistonPrefab(Material orangeMat, Material baseMat)
        {
            GameObject root = new GameObject("PF_PlasmaPistonHazard");

            GameObject housing = GameObject.CreatePrimitive(PrimitiveType.Cube);
            housing.name = "BaseHousing";
            housing.transform.SetParent(root.transform, false);
            housing.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            housing.transform.localScale = new Vector3(1.1f, 0.1f, 1.1f);
            housing.GetComponent<Renderer>().sharedMaterial = baseMat;
            Object.DestroyImmediate(housing.GetComponent<Collider>());

            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.name = "PistonHead";
            head.tag = HazardTag;
            head.transform.SetParent(root.transform, false);
            head.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            head.transform.localScale = new Vector3(0.85f, 0.75f, 0.85f);
            head.GetComponent<Renderer>().sharedMaterial = orangeMat;
            Collider headCol = head.GetComponent<Collider>();
            headCol.isTrigger = true;

            PlasmaPistonHazard piston = root.AddComponent<PlasmaPistonHazard>();
            SerializedObject so = new SerializedObject(piston);
            so.FindProperty("pistonHead").objectReferenceValue = head.transform;
            so.FindProperty("hazardCollider").objectReferenceValue = headCol;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(root, "PF_PlasmaPistonHazard");
        }

        private static GameObject CreatePhaseBarrierPrefab(Material cyanMat)
        {
            GameObject root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "PF_PhaseBarrierHazard";
            root.tag = HazardTag;
            root.transform.localScale = new Vector3(1.65f, 1.1f, 0.28f);
            root.GetComponent<Renderer>().sharedMaterial = cyanMat;
            Collider col = root.GetComponent<Collider>();
            col.isTrigger = true;

            PhaseBarrierHazard barrier = root.AddComponent<PhaseBarrierHazard>();
            SerializedObject so = new SerializedObject(barrier);
            so.FindProperty("barrierCollider").objectReferenceValue = col;
            so.FindProperty("barrierRenderer").objectReferenceValue = root.GetComponent<Renderer>();
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(root, "PF_PhaseBarrierHazard");
        }

        private static GameObject CreateSentryBeamPrefab(Material magentaMat, Material emitterMat)
        {
            GameObject root = new GameObject("PF_SentryBeamHazard");

            GameObject leftPost = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            leftPost.name = "EmitterLeft";
            leftPost.transform.SetParent(root.transform, false);
            leftPost.transform.localPosition = new Vector3(-0.78f, 0.45f, 0f);
            leftPost.transform.localScale = new Vector3(0.22f, 0.45f, 0.22f);
            leftPost.GetComponent<Renderer>().sharedMaterial = emitterMat;
            Object.DestroyImmediate(leftPost.GetComponent<Collider>());

            GameObject rightPost = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rightPost.name = "EmitterRight";
            rightPost.transform.SetParent(root.transform, false);
            rightPost.transform.localPosition = new Vector3(0.78f, 0.45f, 0f);
            rightPost.transform.localScale = new Vector3(0.22f, 0.45f, 0.22f);
            rightPost.GetComponent<Renderer>().sharedMaterial = emitterMat;
            Object.DestroyImmediate(rightPost.GetComponent<Collider>());

            GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beam.name = "LaserBeam";
            beam.tag = HazardTag;
            beam.transform.SetParent(root.transform, false);
            beam.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            beam.transform.localScale = new Vector3(1.55f, 0.18f, 0.18f);
            beam.GetComponent<Renderer>().sharedMaterial = magentaMat;
            Collider beamCol = beam.GetComponent<Collider>();
            beamCol.isTrigger = true;

            SentryBeamHazard sentry = root.AddComponent<SentryBeamHazard>();
            SerializedObject so = new SerializedObject(sentry);
            so.FindProperty("beamCollider").objectReferenceValue = beamCol;
            so.FindProperty("beamRenderer").objectReferenceValue = beam.GetComponent<Renderer>();
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(root, "PF_SentryBeamHazard");
        }

        private static GameObject CreateSlidingGatePrefab(Material goldMat)
        {
            GameObject root = new GameObject("PF_SlidingGateHazard");

            GameObject gateMesh = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gateMesh.name = "GateDoor";
            gateMesh.tag = HazardTag;
            gateMesh.transform.SetParent(root.transform, false);
            gateMesh.transform.localPosition = new Vector3(0f, 0.55f, 0f);
            gateMesh.transform.localScale = new Vector3(0.35f, 1.1f, 1.7f);
            gateMesh.GetComponent<Renderer>().sharedMaterial = goldMat;

            SlidingGateHazard gate = root.AddComponent<SlidingGateHazard>();
            SerializedObject so = new SerializedObject(gate);
            so.FindProperty("gateTransform").objectReferenceValue = gateMesh.transform;
            so.FindProperty("openLocalOffset").vector3Value = new Vector3(0f, 0f, CellSize);
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(root, "PF_SlidingGateHazard");
        }

        private static GameObject CreatePressureSwitchPrefab(Material goldMat, Material baseMat)
        {
            GameObject root = new GameObject("PF_PressureSwitch");

            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(1.1f, 0.8f, 1.1f);
            trigger.center = new Vector3(0f, 0.3f, 0f);

            GameObject basePlate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            basePlate.name = "BasePlate";
            basePlate.transform.SetParent(root.transform, false);
            basePlate.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            basePlate.transform.localScale = new Vector3(1.1f, 0.08f, 1.1f);
            basePlate.GetComponent<Renderer>().sharedMaterial = baseMat;
            Object.DestroyImmediate(basePlate.GetComponent<Collider>());

            GameObject cap = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cap.name = "ButtonCap";
            cap.transform.SetParent(root.transform, false);
            cap.transform.localPosition = new Vector3(0f, 0.11f, 0f);
            cap.transform.localScale = new Vector3(0.75f, 0.08f, 0.75f);
            cap.GetComponent<Renderer>().sharedMaterial = goldMat;
            Object.DestroyImmediate(cap.GetComponent<Collider>());

            PressureSwitch pressureSwitch = root.AddComponent<PressureSwitch>();
            SerializedObject so = new SerializedObject(pressureSwitch);
            so.FindProperty("buttonCap").objectReferenceValue = cap.transform;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab(root, "PF_PressureSwitch");
        }

        private static GameObject SaveAsPrefab(GameObject source, string prefabName)
        {
            string path = $"{PrefabsFolder}/{prefabName}.prefab";
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(source, path);
            Object.DestroyImmediate(source);
            return prefab;
        }

        private static string BuildLevelScene(string sceneName, string levelLabel, string[] layout, PrefabSet prefabs)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.28f, 0.32f, 0.42f);

            CreateDirectionalLight();
            GameObject mazeRoot = BuildMazeFromAscii(layout, prefabs);
            Camera mainCam = CreateTabletopCamera(mazeRoot.transform);
            UIManager uiManager = CreateUI(out Button startBtn, out Button hudRestartBtn, out Button gameOverRestartBtn, out Button winNextBtn, out Button winRestartBtn);
            CreateEventSystem();

            GameObject gmGo = new GameObject("GameManager");
            GameManager gameManager = gmGo.AddComponent<GameManager>();
            AudioSource audioSource = gmGo.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;

            SerializedObject gmSo = new SerializedObject(gameManager);
            gmSo.FindProperty("timeLimit").floatValue = DefaultTimeLimit;
            gmSo.FindProperty("levelLabel").stringValue = levelLabel;
            gmSo.FindProperty("uiManager").objectReferenceValue = uiManager;
            gmSo.FindProperty("audioSource").objectReferenceValue = audioSource;
            gmSo.ApplyModifiedPropertiesWithoutUndo();

            UnityEventTools.AddPersistentListener(startBtn.onClick, gameManager.StartGame);
            UnityEventTools.AddPersistentListener(hudRestartBtn.onClick, gameManager.RestartLevel);
            UnityEventTools.AddPersistentListener(gameOverRestartBtn.onClick, gameManager.RestartLevel);
            UnityEventTools.AddPersistentListener(winNextBtn.onClick, gameManager.NextLevel);
            UnityEventTools.AddPersistentListener(winRestartBtn.onClick, gameManager.RestartLevel);

            if (mainCam != null)
            {
                mainCam.backgroundColor = new Color(0.03f, 0.04f, 0.07f);
                mainCam.clearFlags = CameraClearFlags.SolidColor;
            }

            string scenePath = $"{ScenesFolder}/{sceneName}.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            return scenePath;
        }

        private static void CreateDirectionalLight()
        {
            GameObject lightGo = new GameObject("Directional Light");
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            light.color = new Color(0.95f, 0.97f, 1.0f);
            lightGo.transform.rotation = Quaternion.Euler(55f, -35f, 0f);
        }

        private static Camera CreateTabletopCamera(Transform mazeRoot)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 45f;
            camGo.AddComponent<AudioListener>();

            TabletopCameraFramer framer = camGo.AddComponent<TabletopCameraFramer>();
            framer.SetMazeRootAndFrame(mazeRoot);
            return cam;
        }

        private static GameObject BuildMazeFromAscii(string[] layout, PrefabSet prefabs)
        {
            GameObject mazeRoot = new GameObject("MazeRoot");
            int rows = layout.Length;
            int cols = layout[0].Length;
            Vector3 originOffset = new Vector3(-(cols - 1) * CellSize * 0.5f, 0f, (rows - 1) * CellSize * 0.5f);

            List<SlidingGateHazard> gates = new List<SlidingGateHazard>();
            List<PressureSwitch> switches = new List<PressureSwitch>();

            for (int r = 0; r < rows; r++)
            {
                string row = layout[r];
                for (int c = 0; c < row.Length; c++)
                {
                    Vector3 cellPos = originOffset + new Vector3(c * CellSize, 0f, -r * CellSize);
                    InstantiateAt(prefabs.FloorTile, cellPos + new Vector3(0f, -FloorThickness * 0.5f, 0f), mazeRoot.transform);

                    char token = row[c];
                    switch (token)
                    {
                        case '#':
                            InstantiateAt(prefabs.Wall, cellPos + new Vector3(0f, WallHeight * 0.5f, 0f), mazeRoot.transform);
                            break;
                        case 'P':
                            InstantiateAt(prefabs.Player, cellPos + new Vector3(0f, 0.4f, 0f), null);
                            break;
                        case 'E':
                            InstantiateAt(prefabs.EndPoint, cellPos, mazeRoot.transform);
                            break;
                        case 'R':
                            InstantiateAt(prefabs.Sweeper, cellPos, mazeRoot.transform);
                            break;
                        case 'S':
                            GameObject pistonGo = InstantiateAt(prefabs.Piston, cellPos, mazeRoot.transform);
                            PlasmaPistonHazard piston = pistonGo.GetComponent<PlasmaPistonHazard>();
                            SerializedObject pistonSo = new SerializedObject(piston);
                            pistonSo.FindProperty("cycleOffset").floatValue = (r + c) * 0.45f;
                            pistonSo.ApplyModifiedPropertiesWithoutUndo();
                            break;
                        case 'N':
                            GameObject barrierGo = InstantiateAt(prefabs.PhaseBarrier, cellPos + new Vector3(0f, 0.55f, 0f), mazeRoot.transform);
                            PhaseBarrierHazard barrier = barrierGo.GetComponent<PhaseBarrierHazard>();
                            SerializedObject barrierSo = new SerializedObject(barrier);
                            barrierSo.FindProperty("cycleOffset").floatValue = (r + c) * 0.35f;
                            barrierSo.ApplyModifiedPropertiesWithoutUndo();
                            break;
                        case 'L':
                            InstantiateAt(prefabs.SentryBeam, cellPos, mazeRoot.transform);
                            break;
                        case 'G':
                            GameObject gateGo = InstantiateAt(prefabs.SlidingGate, cellPos, mazeRoot.transform);
                            gates.Add(gateGo.GetComponent<SlidingGateHazard>());
                            break;
                        case 'K':
                            GameObject switchGo = InstantiateAt(prefabs.PressureSwitch, cellPos, mazeRoot.transform);
                            switches.Add(switchGo.GetComponent<PressureSwitch>());
                            break;
                    }
                }
            }

            if (switches.Count > 0 && gates.Count > 0)
            {
                SlidingGateHazard[] gateArray = gates.ToArray();
                for (int i = 0; i < switches.Count; i++)
                {
                    SerializedObject switchSo = new SerializedObject(switches[i]);
                    SerializedProperty gatesProp = switchSo.FindProperty("linkedGates");
                    gatesProp.arraySize = gateArray.Length;
                    for (int g = 0; g < gateArray.Length; g++)
                    {
                        gatesProp.GetArrayElementAtIndex(g).objectReferenceValue = gateArray[g];
                    }
                    switchSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }

            return mazeRoot;
        }

        private static GameObject InstantiateAt(GameObject prefab, Vector3 position, Transform parent)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.transform.position = position;
            if (parent != null)
            {
                instance.transform.SetParent(parent, true);
            }
            return instance;
        }

        private static UIManager CreateUI(
            out Button startBtn,
            out Button hudRestartBtn,
            out Button gameOverRestartBtn,
            out Button winNextBtn,
            out Button winRestartBtn)
        {
            GameObject canvasGo = new GameObject("Canvas");
            Canvas canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();
            UIManager uiManager = canvasGo.AddComponent<UIManager>();

            // StartPanel
            GameObject startPanel = CreatePanel("StartPanel", canvasGo.transform, new Color(0.03f, 0.05f, 0.10f, 0.88f));
            CreateTMPText("TitleText", startPanel.transform, "NEON VAULT ESCAPE", 68, new Vector2(0f, 90f), new Vector2(900f, 120f), new Color(1f, 0.72f, 0.15f), TextAlignmentOptions.Center);
            startBtn = CreateUIButton("StartButton", startPanel.transform, "START", new Vector2(0f, -50f), new Vector2(280f, 76f), new Color(0.08f, 0.85f, 0.50f));

            // HUDPanel
            GameObject hudPanel = CreatePanel("HUDPanel", canvasGo.transform, new Color(0f, 0f, 0f, 0f));
            TextMeshProUGUI levelText = CreateAnchoredTMPText("LevelText", hudPanel.transform, "Level 1", 36, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(140f, -50f), new Vector2(260f, 60f), Color.white, TextAlignmentOptions.Left);
            TextMeshProUGUI timerText = CreateAnchoredTMPText("TimerText", hudPanel.transform, "Time: 10.0", 44, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -55f), new Vector2(360f, 70f), new Color(0f, 0.92f, 1f), TextAlignmentOptions.Center);
            hudRestartBtn = CreateAnchoredButton("HudRestartButton", hudPanel.transform, "Restart", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-110f, -52f), new Vector2(170f, 56f), new Color(0.24f, 0.30f, 0.42f));

            // GameOverPanel
            GameObject gameOverPanel = CreatePanel("GameOverPanel", canvasGo.transform, new Color(0.08f, 0.02f, 0.05f, 0.90f));
            CreateTMPText("GameOverHeader", gameOverPanel.transform, "Game Over", 66, new Vector2(0f, 100f), new Vector2(700f, 100f), new Color(1f, 0.18f, 0.34f), TextAlignmentOptions.Center);
            TextMeshProUGUI reasonText = CreateTMPText("ReasonText", gameOverPanel.transform, "Hit an obstacle", 34, new Vector2(0f, 15f), new Vector2(700f, 60f), Color.white, TextAlignmentOptions.Center);
            gameOverRestartBtn = CreateUIButton("GameOverRestartButton", gameOverPanel.transform, "Restart", new Vector2(0f, -85f), new Vector2(260f, 72f), new Color(1f, 0.25f, 0.38f));

            // WinPanel
            GameObject winPanel = CreatePanel("WinPanel", canvasGo.transform, new Color(0.02f, 0.09f, 0.07f, 0.90f));
            CreateTMPText("WinHeader", winPanel.transform, "You Win!", 68, new Vector2(0f, 115f), new Vector2(700f, 100f), new Color(0.10f, 0.95f, 0.56f), TextAlignmentOptions.Center);
            TextMeshProUGUI winTimeText = CreateTMPText("WinTimeText", winPanel.transform, "You won in 6.3 s!", 36, new Vector2(0f, 30f), new Vector2(700f, 60f), Color.white, TextAlignmentOptions.Center);
            winNextBtn = CreateUIButton("NextLevelButton", winPanel.transform, "Next Level", new Vector2(-150f, -80f), new Vector2(250f, 72f), new Color(0.08f, 0.85f, 0.50f));
            winRestartBtn = CreateUIButton("WinRestartButton", winPanel.transform, "Restart", new Vector2(150f, -80f), new Vector2(250f, 72f), new Color(0.24f, 0.32f, 0.45f));

            hudPanel.SetActive(false);
            gameOverPanel.SetActive(false);
            winPanel.SetActive(false);

            SerializedObject uiSo = new SerializedObject(uiManager);
            uiSo.FindProperty("startPanel").objectReferenceValue = startPanel;
            uiSo.FindProperty("hudPanel").objectReferenceValue = hudPanel;
            uiSo.FindProperty("gameOverPanel").objectReferenceValue = gameOverPanel;
            uiSo.FindProperty("winPanel").objectReferenceValue = winPanel;
            uiSo.FindProperty("timerText").objectReferenceValue = timerText;
            uiSo.FindProperty("levelText").objectReferenceValue = levelText;
            uiSo.FindProperty("gameOverReasonText").objectReferenceValue = reasonText;
            uiSo.FindProperty("winTimeText").objectReferenceValue = winTimeText;
            uiSo.ApplyModifiedPropertiesWithoutUndo();

            return uiManager;
        }

        private static GameObject CreatePanel(string name, Transform parent, Color backgroundColor)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            RectTransform rt = panel.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            if (backgroundColor.a > 0f)
            {
                Image img = panel.AddComponent<Image>();
                img.color = backgroundColor;
            }

            return panel;
        }

        private static TextMeshProUGUI CreateTMPText(
            string name,
            Transform parent,
            string text,
            float fontSize,
            Vector2 anchoredPos,
            Vector2 size,
            Color color,
            TextAlignmentOptions alignment)
        {
            return CreateAnchoredTMPText(name, parent, text, fontSize, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size, color, alignment);
        }

        private static TextMeshProUGUI CreateAnchoredTMPText(
            string name,
            Transform parent,
            string text,
            float fontSize,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPos,
            Vector2 size,
            Color color,
            TextAlignmentOptions alignment)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.color = color;
            tmp.alignment = alignment;
            tmp.fontStyle = FontStyles.Bold;
            return tmp;
        }

        private static Button CreateUIButton(
            string name,
            Transform parent,
            string label,
            Vector2 anchoredPos,
            Vector2 size,
            Color backgroundColor)
        {
            return CreateAnchoredButton(name, parent, label, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), anchoredPos, size, backgroundColor);
        }

        private static Button CreateAnchoredButton(
            string name,
            Transform parent,
            string label,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPos,
            Vector2 size,
            Color backgroundColor)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;

            Image img = go.AddComponent<Image>();
            img.color = backgroundColor;

            Button btn = go.AddComponent<Button>();
            TextMeshProUGUI tmp = CreateTMPText("Label", go.transform, label, 30, Vector2.zero, size, Color.white, TextAlignmentOptions.Center);
            RectTransform labelRt = tmp.GetComponent<RectTransform>();
            labelRt.anchorMin = Vector2.zero;
            labelRt.anchorMax = Vector2.one;
            labelRt.offsetMin = Vector2.zero;
            labelRt.offsetMax = Vector2.zero;

            return btn;
        }

        private static void CreateEventSystem()
        {
            GameObject esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGo.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            esGo.AddComponent<StandaloneInputModule>();
#endif
        }

        private static void UpdateBuildSettings(string[] scenePaths)
        {
            EditorBuildSettingsScene[] buildScenes = new EditorBuildSettingsScene[scenePaths.Length];
            for (int i = 0; i < scenePaths.Length; i++)
            {
                buildScenes[i] = new EditorBuildSettingsScene(scenePaths[i], true);
            }
            EditorBuildSettings.scenes = buildScenes;
        }
    }
}
