using UnityEngine;

namespace Emberfall.Core
{
    public class PlaytestHUD2D : MonoBehaviour
    {
        [SerializeField] private Health2D playerHealth;
        [SerializeField] private RoomController2D roomController;
        [SerializeField] private GameFlowManager2D flowManager;
        [SerializeField] private CombatController2D combatController;

        private GUIStyle _labelStyle;
        private GUIStyle _titleStyle;

        private void Awake()
        {
            if (flowManager == null)
            {
                flowManager = FindObjectOfType<GameFlowManager2D>();
            }

            if (roomController == null)
            {
                roomController = FindObjectOfType<RoomController2D>();
            }

            PlayerController2D player = FindObjectOfType<PlayerController2D>();
            if (player != null)
            {
                if (playerHealth == null)
                {
                    playerHealth = player.GetComponent<Health2D>();
                }

                if (combatController == null)
                {
                    combatController = player.GetComponent<CombatController2D>();
                }
            }

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                normal = { textColor = Color.white }
            };
            _titleStyle = new GUIStyle(_labelStyle)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold
            };
        }

        private void OnGUI()
        {
            if (_labelStyle == null)
            {
                return;
            }

            int hpCurrent = playerHealth != null ? playerHealth.CurrentHealth : 0;
            int hpMax = playerHealth != null ? playerHealth.MaxHealth : 0;
            int waveCurrent = roomController != null ? roomController.ActiveWaveNumber : 0;
            int waveTotal = roomController != null ? roomController.TotalWaveCount : 0;
            string state = flowManager != null ? flowManager.CurrentState.ToString() : "Unknown";
            float cd = combatController != null ? combatController.CooldownRemaining : 0f;

            const int x = 16;
            const int y = 16;
            GUI.Box(new Rect(x, y, 430, 150), GUIContent.none);
            GUI.Label(new Rect(x + 12, y + 10, 400, 24), "EMBERFALL 2D PLAYTEST", _titleStyle);
            GUI.Label(new Rect(x + 12, y + 36, 400, 22), $"HP: {hpCurrent}/{hpMax}", _labelStyle);
            GUI.Label(new Rect(x + 12, y + 58, 400, 22), waveTotal > 0 ? $"Wave: {Mathf.Max(1, waveCurrent)}/{waveTotal}" : "Wave: --", _labelStyle);
            GUI.Label(new Rect(x + 12, y + 80, 400, 22), $"State: {state}", _labelStyle);
            GUI.Label(new Rect(x + 12, y + 102, 400, 22), cd <= 0.01f ? "Attack: Ready" : $"Attack CD: {cd:0.00}s", _labelStyle);
        }
    }
}
