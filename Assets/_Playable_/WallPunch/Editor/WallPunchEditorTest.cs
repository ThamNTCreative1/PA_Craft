using System.Reflection;
using UnityEngine;

namespace WallPunch.EditorTools
{
    /// <summary>Play-mode test helpers driven from the editor (MCP): simulate holding and the stage buttons.</summary>
    public static class WallPunchEditorTest
    {
        private const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;

        private static WallPunchGame Game { get { return Object.FindFirstObjectByType<WallPunchGame>(); } }

        private static object Get(string field) { return typeof(WallPunchGame).GetField(field, F).GetValue(Game); }

        /// <summary>Act (as if the finger is held) for the given game seconds.</summary>
        public static string Hold(float seconds)
        {
            typeof(WallPunchGame).GetField("_actUntil", F).SetValue(Game, Time.time + seconds);
            return State();
        }

        public static string Release()
        {
            typeof(WallPunchGame).GetField("_actUntil", F).SetValue(Game, 0f);
            return State();
        }

        public static string Call(string method)
        {
            typeof(WallPunchGame).GetMethod(method, F).Invoke(Game, null);
            return State();
        }

        private static string _lastStage;
        private static float _startTime;

        /// <summary>Hold the whole time and press each stage button like a player would; logs stage timings.</summary>
        public static string AutoPlay()
        {
            UnityEditor.EditorApplication.update -= AutoTick;
            UnityEditor.EditorApplication.update += AutoTick;
            _lastStage = null;
            _startTime = Time.time;
            return "autoplay on";
        }

        public static string StopAuto()
        {
            UnityEditor.EditorApplication.update -= AutoTick;
            return "autoplay off";
        }

        private static void AutoTick()
        {
            if (!Application.isPlaying) { UnityEditor.EditorApplication.update -= AutoTick; return; }
            var g = Game;
            if (g == null) return;
            string stage = Get("_stage").ToString();
            float st = (float)Get("_stageTime");
            if (stage != _lastStage)
            {
                Debug.Log("[WallPunchAuto] " + (Time.time - _startTime).ToString("0.00") + "s → " + stage + " | " + State());
                _lastStage = stage;
            }

            typeof(WallPunchGame).GetField("_actUntil", F).SetValue(g, Time.time + 0.5f);
            bool newToolOpen = ((GameObject)Get("_newTool")).activeSelf;
            if (stage == "VacuumIntro" && !newToolOpen && st > 0.7f) Call("EquipVacuum");
            else if (stage == "ShopIntro" && st > 0.7f) Call("OpenShop");
            else if (stage == "Shop" && st > 0.7f && (float)Get("_buyTime") < 0f) Call("Buy");
            else if (stage == "Ended") UnityEditor.EditorApplication.update -= AutoTick;
        }

        public static string State()
        {
            var d = Object.FindFirstObjectByType<DebrisField>();
            var flow = Object.FindFirstObjectByType<WallPunchFlow>();
            return "t=" + Time.time.ToString("0.0") + " stage=" + Get("_stage") + " stageTime=" + ((float)Get("_stageTime")).ToString("0.0") +
                   " broken1=" + Get("_broken1") + " broken2=" + Get("_broken2") + " vacuumed=" + Get("_vacuumed") +
                   " dumped=" + Get("_dumped") + " cash=" + Get("_cash") + " loose=" + d.Loose() + " stored=" + d.Stored +
                   " pos=" + Get("_pos") + " yaw=" + ((float)Get("_yaw")).ToString("0") + " pitch=" + ((float)Get("_pitch")).ToString("0") +
                   " ended=" + flow.IsEnded + " remaining=" + flow.RemainingSeconds.ToString("0.0");
        }
    }
}
