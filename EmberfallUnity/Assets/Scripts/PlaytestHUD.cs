using UnityEngine;

namespace Emberfall.Core
{
    public class PlaytestHUD : MonoBehaviour
    {
        [Header("3D Runtime Sources")]
        [SerializeField] private Health playerHealth;
        [SerializeField] private RoomController roomController;
        [SerializeField] private CombatController combatController;

        [Header("2D Runtime Sources")]
        [SerializeField] private Health2D playerHealth2D;
        [SerializeField] private RoomController2D roomController2D;
        [SerializeField] private CombatController2D combatController2D;

        [Header("Shared")]
        [SerializeField] private GameFlowManager flowManager;

        private GUIStyle _labelStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _smallStyle;

        private void Awake()
        {
            AutoWire();
            BuildStyles();
            Subscribe();
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged -= HandleHealthChanged;
            }

            if (playerHealth2D != null)
            {
                playerHealth2D.OnHealthChanged -= HandleHealthChanged;
            }

            if (roomController != null)
            {
                roomController.OnWaveChanged -= HandleWaveChanged;
            }

            if (roomController2D != null)
            {
                roomController2D.OnWaveChanged -= HandleWaveChanged;
            }

            if (flowManager != null)
            {
                flowManager.OnStateChanged -= HandleStateChanged;
            }
        }

        private void AutoWire()
        {
            if (flowManager == null)
            {
                flowManager = FindObjectOfType<GameFlowManager>();
            }

            if (roomController == null)
            {
                roomController = FindObjectOfType<RoomController>();
            }

            if (roomController2D == null)
            {
                roomController2D = FindObjectOfType<RoomController2D>();
            }

            PlayerController player3D = FindObjectOfType<PlayerController>();
            if (player3D != null)
            {
                if (playerHealth == null)
                {
                    playerHealth = player3D.GetComponent<Health>();
                }

                if (combatController == null)
                {
                    combatController = player3D.GetComponent<CombatController>();
                }
            }

            PlayerController2D player2D = FindObjectOfType<PlayerController2D>();
            if (player2D != null)
            {
                if (playerHealth2D == null)
                {
                    playerHealth2D = player2D.GetComponent<Health2D>();
                }

                if (combatController2D == null)
                {
                    combatController2D = player2D.GetComponent<CombatController2D>();
                }
            }
        }

        private void BuildStyles()
        {
            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };

            _titleStyle = new GUIStyle(_labelStyle)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };

            _smallStyle = new GUIStyle(_labelStyle)
            {
                fontSize = 14,
                fontStyle = FontStyle.Normal,
                normal = { textColor = new Color(0.85f, 0.9f, 0.95f, 1f) }
            };
        }

        private void Subscribe()
        {
            if (playerHealth != null)
            {
                playerHealth.OnHealthChanged += HandleHealthChanged;
            }

            if (playerHealth2D != null)
            {
                playerHealth2D.OnHealthChanged += HandleHealthChanged;
            }

            if (roomController != null)
            {
                roomController.OnWaveChanged += HandleWaveChanged;
            }

            if (roomController2D != null)
            {
                roomController2D.OnWaveChanged += HandleWaveChanged;
            }

            if (flowManager != null)
            {
                flowManager.OnStateChanged += HandleStateChanged;
            }
        }

        // Event hooks retained for future expansion; HUD is rendered in OnGUI.
        private void HandleHealthChanged(int current, int max) { }
        private void HandleWaveChanged(int currentWave, int totalWave) { }
        private void HandleStateChanged(GameFlowManager.GameFlowState state) { }

        private void OnGUI()
        {
            if (_labelStyle == null)
            {
                BuildStyles();
            }

            const int panelX = 16;
            const int panelY = 16;
            const int panelW = 470;
            const int panelH = 190;

            int hpCurrent = playerHealth != null ? playerHealth.CurrentHealth : (playerHealth2D != null ? playerHealth2D.CurrentHealth : 0);
            int hpMax = playerHealth != null ? playerHealth.MaxHealth : (playerHealth2D != null ? playerHealth2D.MaxHealth : 0);

            int waveCurrent = roomController != null ? roomController.ActiveWaveNumber : (roomController2D != null ? roomController2D.ActiveWaveNumber : 0);
            int waveTotal = roomController != null ? roomController.TotalWaveCount : (roomController2D != null ? roomController2D.TotalWaveCount : 0);

            string state = flowManager != null ? flowManager.CurrentState.ToString() : "Unknown";
            float cd = combatController != null ? combatController.CooldownRemaining : (combatController2D != null ? combatController2D.CooldownRemaining : 0f);
            bool has2DData = playerHealth2D != null || roomController2D != null || combatController2D != null;

            Color old = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, 0.62f);
            GUI.Box(new Rect(panelX, panelY, panelW, panelH), GUIContent.none);
            GUI.color = old;

            GUI.Label(new Rect(panelX + 14, panelY + 10, 360, 30), has2DData ? "EMBERFALL 2D PLAYTEST HUD" : "EMBERFALL PLAYTEST HUD", _titleStyle);
            GUI.Label(new Rect(panelX + 14, panelY + 42, 360, 26), $"HP: {hpCurrent}/{hpMax}", _labelStyle);
            GUI.Label(new Rect(panelX + 14, panelY + 70, 360, 26), waveTotal > 0 ? $"Wave: {Mathf.Max(1, waveCurrent)}/{waveTotal}" : "Wave: --", _labelStyle);
            GUI.Label(new Rect(panelX + 14, panelY + 98, 360, 26), $"State: {state}", _labelStyle);
            GUI.Label(new Rect(panelX + 14, panelY + 126, 360, 26), cd <= 0.01f ? "Attack: READY" : $"Attack CD: {cd:0.00}s", _labelStyle);

            // HP bar for fast combat readability.
            Rect barBg = new Rect(panelX + 240, panelY + 48, 214, 18);
            GUI.color = new Color(0.18f, 0.18f, 0.2f, 0.95f);
            GUI.Box(barBg, GUIContent.none);
            float pct = hpMax > 0 ? Mathf.Clamp01((float)hpCurrent / hpMax) : 0f;
            GUI.color = Color.Lerp(new Color(0.9f, 0.18f, 0.18f, 0.96f), new Color(0.22f, 0.82f, 0.26f, 0.96f), pct);
            GUI.Box(new Rect(barBg.x, barBg.y, barBg.width * pct, barBg.height), GUIContent.none);
            GUI.color = old;

            GUI.Label(new Rect(panelX + 240, panelY + 72, 214, 20), "Top-left anchor to avoid center-screen combat occlusion", _smallStyle);
        }
    }
}
