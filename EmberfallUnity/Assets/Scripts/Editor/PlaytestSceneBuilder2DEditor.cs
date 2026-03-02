#if UNITY_EDITOR
using System.IO;
using Emberfall.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;

namespace Emberfall.EditorTools
{
    public static class PlaytestSceneBuilder2DEditor
    {
        private const string SceneOutputPath = "Assets/Scenes/Playtest_2D_Auto.unity";

        [MenuItem("Emberfall/Playtest/Create 2D Playtest Scene")]
        public static void Create2DPlaytestScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            {
                return;
            }

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildScene(scene);
            SaveScene(scene);
            Debug.Log($"[Emberfall] 2D Playtest scene created at {SceneOutputPath}");
        }

        private static void BuildScene(Scene scene)
        {
            GameObject player = CreatePlayer();
            CreateCamera(player.transform);
            CreateArena();

            GameObject managers = new GameObject("RunManagers2D");
            RoomController2D roomController = managers.AddComponent<RoomController2D>();
            GameFlowManager2D flowManager = managers.AddComponent<GameFlowManager2D>();

            GameObject spawnPoint = new GameObject("WaveSpawnPoint2D");
            spawnPoint.transform.SetParent(managers.transform);
            spawnPoint.transform.position = new Vector3(0f, 0f, 0f);

            CreateWaveTemplates(managers.transform);

            SetObjectReference(roomController, "waveSpawnPoint", spawnPoint.transform);
            SetObjectReference(roomController, "playerTarget", player.transform);
            SetBool(flowManager, "autoStartRunOnPlay", true);

            GameObject hud = new GameObject("PlaytestHUD2D");
            hud.AddComponent<PlaytestHUD2D>();

            EditorSceneManager.MarkSceneDirty(scene);
            Selection.activeGameObject = managers;
        }

        private static GameObject CreatePlayer()
        {
            GameObject player = new GameObject("Player2D");
            player.tag = "Player";
            player.transform.position = new Vector3(0f, -2f, 0f);

            Rigidbody2D rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            CircleCollider2D col = player.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;

            Health baseHealth = player.AddComponent<Health>();
            SetInt(baseHealth, "maxHealth", 80);

            player.AddComponent<Health2D>();
            player.AddComponent<PlayerController2D>();
            player.AddComponent<CombatController2D>();

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(player.transform);
            visual.transform.localPosition = Vector3.zero;
            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSquareSprite();
            sr.color = new Color(0.3f, 0.9f, 1f, 1f);
            sr.sortingOrder = 10;
            visual.transform.localScale = new Vector3(0.8f, 0.8f, 1f);

            return player;
        }

        private static void CreateCamera(Transform player)
        {
            GameObject camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.08f, 0.08f, 0.1f, 1f);
            cam.transparencySortMode = TransparencySortMode.Orthographic;

            TopDownCamera2D follow = camGo.AddComponent<TopDownCamera2D>();
            follow.SetTarget(player);
            camGo.transform.position = new Vector3(0f, 0f, -10f);
        }

        private static void CreateArena()
        {
            GameObject floor = new GameObject("ArenaFloor");
            floor.transform.position = Vector3.zero;
            SpriteRenderer sr = floor.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSquareSprite();
            sr.color = new Color(0.16f, 0.16f, 0.19f, 1f);
            sr.sortingOrder = -100;
            floor.transform.localScale = new Vector3(18f, 18f, 1f);
        }

        private static void CreateWaveTemplates(Transform parent)
        {
            GameObject wave1 = new GameObject("WaveTemplate2D_01");
            wave1.transform.SetParent(parent);
            wave1.SetActive(false);
            wave1.AddComponent<PlaytestWaveTemplate>();

            CreateEnemyGrunt2D("Grunt2D_A", wave1.transform, new Vector3(-2f, 2f, 0f), 30);
            CreateEnemyGrunt2D("Grunt2D_B", wave1.transform, new Vector3(2f, 2f, 0f), 30);

            GameObject wave2 = new GameObject("WaveTemplate2D_02");
            wave2.transform.SetParent(parent);
            wave2.SetActive(false);
            wave2.AddComponent<PlaytestWaveTemplate>();

            CreateEnemyGrunt2D("Grunt2D_C", wave2.transform, new Vector3(-2f, 3.5f, 0f), 35);
            CreateEnemyGrunt2D("Grunt2D_D", wave2.transform, new Vector3(0f, 4f, 0f), 45);
            CreateEnemyGrunt2D("Grunt2D_E", wave2.transform, new Vector3(2f, 3.5f, 0f), 35);
        }

        private static void CreateEnemyGrunt2D(string name, Transform parent, Vector3 localPos, int maxHealth)
        {
            GameObject enemy = new GameObject(name);
            enemy.transform.SetParent(parent);
            enemy.transform.localPosition = localPos;

            Rigidbody2D rb = enemy.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            CircleCollider2D col = enemy.AddComponent<CircleCollider2D>();
            col.radius = 0.35f;

            Health baseHealth = enemy.AddComponent<Health>();
            SetInt(baseHealth, "maxHealth", maxHealth);
            SetBool(baseHealth, "destroyOnDeath", true);

            enemy.AddComponent<Health2D>();
            enemy.AddComponent<EnemyGrunt2D>();

            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(enemy.transform);
            visual.transform.localPosition = Vector3.zero;
            SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
            sr.sprite = CreateSquareSprite();
            sr.color = new Color(1f, 0.35f, 0.35f, 1f);
            sr.sortingOrder = 11;
            visual.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
        }

        private static Sprite CreateSquareSprite()
        {
            Texture2D tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, Color.white);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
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
