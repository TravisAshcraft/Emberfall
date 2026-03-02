#if UNITY_EDITOR
using System.IO;
using Emberfall.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Emberfall.EditorTools
{
    public static class PlaytestSceneBuilderEditor
    {
        private const string SceneOutputPath = "Assets/Scenes/Playtest_Auto.unity";

        [MenuItem("Emberfall/Playtest/Create Minimal Playtest Scene")]
        public static void CreateMinimalPlaytestScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildSceneContent(scene);
            SaveScene(scene);
            Debug.Log($"[Emberfall] Playtest scene created at {SceneOutputPath}");
        }

        private static void BuildSceneContent(Scene scene)
        {
            GameObject player = CreatePlayer();
            SmoothFollowCamera followCam = CreateLightingAndCamera(player.transform);

            CreateGround();

            GameObject managers = new GameObject("RunManagers");
            DungeonRunManager runManager = managers.AddComponent<DungeonRunManager>();
            RoomController roomController = managers.AddComponent<RoomController>();
            GameFlowManager flowManager = managers.AddComponent<GameFlowManager>();

            SetInt(runManager, "minRooms", 2);
            SetInt(runManager, "maxRooms", 2);
            SetBool(flowManager, "autoStartRunOnPlay", true);

            GameObject spawnPoint = new GameObject("WaveSpawnPoint");
            spawnPoint.transform.SetParent(managers.transform);
            spawnPoint.transform.position = new Vector3(0f, 0f, 4f);

            CreateWaveTemplates(managers.transform);

            SetObjectReference(roomController, "waveSpawnPoint", spawnPoint.transform);
            SetObjectReference(roomController, "playerTarget", player.transform);

            CombatController combat = player.GetComponent<CombatController>();
            if (combat != null)
            {
                SetObjectReference(combat, "shakeReceiver", followCam);
            }

            CreateHudRoot();

            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = managers;
        }

        private static SmoothFollowCamera CreateLightingAndCamera(Transform player)
        {
            GameObject lightGo = new GameObject("Directional Light");
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            GameObject cameraGo = new GameObject("Main Camera");
            Camera cam = cameraGo.AddComponent<Camera>();
            cameraGo.tag = "MainCamera";
            cameraGo.transform.position = new Vector3(0f, 11f, -9f);
            cameraGo.transform.rotation = Quaternion.Euler(45f, 0f, 0f);
            cam.clearFlags = CameraClearFlags.Skybox;

            SmoothFollowCamera follow = cameraGo.AddComponent<SmoothFollowCamera>();
            follow.SetTarget(player);
            return follow;
        }

        private static void CreateGround()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(6f, 1f, 6f);
        }

        private static GameObject CreatePlayer()
        {
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, 1f, -4f);

            Rigidbody rb = player.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            CombatController combat = player.AddComponent<CombatController>();
            Health health = player.AddComponent<Health>();
            _ = combat;
            SetInt(health, "maxHealth", 60);

            player.AddComponent<PlayerController>();
            return player;
        }

        private static void CreateWaveTemplates(Transform parent)
        {
            GameObject wave1 = new GameObject("WaveTemplate_01_Grunts");
            wave1.transform.SetParent(parent);
            wave1.SetActive(false);
            wave1.AddComponent<PlaytestWaveTemplate>();

            CreateEnemyGrunt("Grunt_A", wave1.transform, new Vector3(-1.5f, 1f, 0f), 30);
            CreateEnemyGrunt("Grunt_B", wave1.transform, new Vector3(1.5f, 1f, 0f), 30);

            GameObject wave2 = new GameObject("WaveTemplate_02_Heavy");
            wave2.transform.SetParent(parent);
            wave2.SetActive(false);
            wave2.AddComponent<PlaytestWaveTemplate>();

            CreateEnemyGrunt("Grunt_C", wave2.transform, new Vector3(-2f, 1f, 1.5f), 35);
            CreateBoss("Ashfang_Prototype", wave2.transform, new Vector3(0f, 1f, 2f), 80);
            CreateEnemyGrunt("Grunt_D", wave2.transform, new Vector3(2f, 1f, 1.5f), 35);
        }

        private static void CreateEnemyGrunt(string name, Transform parent, Vector3 localPosition, int maxHealth)
        {
            GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = name;
            enemy.transform.SetParent(parent);
            enemy.transform.localPosition = localPosition;

            Rigidbody rb = enemy.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            Health health = enemy.AddComponent<Health>();
            SetInt(health, "maxHealth", maxHealth);
            SetBool(health, "destroyOnDeath", true);

            enemy.AddComponent<EnemyGrunt>();
            enemy.AddComponent<EnemyHitFeedback>();
        }

        private static void CreateBoss(string name, Transform parent, Vector3 localPosition, int maxHealth)
        {
            GameObject boss = GameObject.CreatePrimitive(PrimitiveType.Cube);
            boss.name = name;
            boss.transform.SetParent(parent);
            boss.transform.localPosition = localPosition;
            boss.transform.localScale = new Vector3(1.8f, 1.8f, 1.8f);

            Rigidbody rb = boss.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezeRotation;

            Health health = boss.AddComponent<Health>();
            SetInt(health, "maxHealth", maxHealth);
            SetBool(health, "destroyOnDeath", true);

            boss.AddComponent<BossAshfangController>();
            boss.AddComponent<EnemyHitFeedback>();
        }

        private static void CreateHudRoot()
        {
            GameObject hud = new GameObject("PlaytestHUD");
            hud.AddComponent<PlaytestHUD>();
        }

        private static void SaveScene(Scene scene)
        {
            string directory = Path.GetDirectoryName(SceneOutputPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            EditorSceneManager.SaveScene(scene, SceneOutputPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void SetInt(Object target, string fieldName, int value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.intValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetBool(Object target, string fieldName, bool value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.boolValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        private static void SetObjectReference(Object target, string fieldName, Object value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty prop = so.FindProperty(fieldName);
            if (prop != null)
            {
                prop.objectReferenceValue = value;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
#endif
