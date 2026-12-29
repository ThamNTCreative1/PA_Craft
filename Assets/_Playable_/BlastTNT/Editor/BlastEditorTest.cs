using System.Reflection;
using BlastTNT;
using UnityEngine;

namespace BlastTNTEditor
{
    /// <summary>Play-mode test helpers (editor only): fire at a TNT cell through the game's own Fire path, read state.</summary>
    public static class BlastEditorTest
    {
        private const BindingFlags Bf = BindingFlags.Instance | BindingFlags.NonPublic;

        public static string Shoot(int x, int y)
        {
            BlastGame game = Object.FindFirstObjectByType<BlastGame>();
            if (game == null) return "no game";
            var t = typeof(BlastGame);
            var stack = (TntStack)t.GetField("_stack", Bf).GetValue(game);
            var cam = (Camera)t.GetField("_camera", Bf).GetValue(game);
            Vector3 sp = cam.WorldToScreenPoint(stack.transform.TransformPoint(stack.CellLocal(x, y)));
            t.GetMethod("Fire", Bf).Invoke(game, new object[] { sp });
            FieldInfo state = t.GetField("_state", Bf);
            if (state.GetValue(game).ToString() == "Intro")
            {
                state.SetValue(game, System.Enum.Parse(state.FieldType, "Play"));
                t.GetMethod("StartMobsWalking", Bf).Invoke(game, null);
            }

            return "shot " + x + "," + y + " " + State();
        }

        /// <summary>Fire at the block the tutorial hand would point at.</summary>
        public static string ShootHint()
        {
            BlastGame game = Object.FindFirstObjectByType<BlastGame>();
            if (game == null) return "no game";
            var t = typeof(BlastGame);
            var stack = (TntStack)t.GetField("_stack", Bf).GetValue(game);
            var cam = (Camera)t.GetField("_camera", Bf).GetValue(game);
            Vector3 w;
            if (!stack.HintCell(out w)) return "no hint " + State();
            t.GetMethod("Fire", Bf).Invoke(game, new object[] { cam.WorldToScreenPoint(w) });
            FieldInfo state = t.GetField("_state", Bf);
            if (state.GetValue(game).ToString() == "Intro")
            {
                state.SetValue(game, System.Enum.Parse(state.FieldType, "Play"));
                t.GetMethod("StartMobsWalking", Bf).Invoke(game, null);
            }

            return "hint shot " + State();
        }

        public static string State()
        {
            BlastGame game = Object.FindFirstObjectByType<BlastGame>();
            if (game == null) return "no game";
            var t = typeof(BlastGame);
            var stack = (TntStack)t.GetField("_stack", Bf).GetValue(game);
            var mobs = (Mob[])t.GetField("_mobPool", Bf).GetValue(game);
            int alive = 0, active = 0;
            string pos = "";
            foreach (Mob m in mobs)
            {
                if (m.gameObject.activeSelf) active++;
                if (m.Alive)
                {
                    alive++;
                    pos += m.Kind.ToString()[0] + "(" + m.transform.position.x.ToString("0.0") + "," + m.transform.position.z.ToString("0.0") + ") ";
                }
            }

            var flow = (BlastFlow)t.GetField("_flow", Bf).GetValue(game);
            return "t=" + Time.time.ToString("0.00") + " state=" + t.GetField("_state", Bf).GetValue(game)
                   + " result=" + t.GetField("_result", Bf).GetValue(game)
                   + " round=" + t.GetField("_round", Bf).GetValue(game)
                   + " balls=" + t.GetField("_ballsLeft", Bf).GetValue(game)
                   + " tnt=" + stack.Remaining + " falling=" + stack.FallingCount + " spawning=" + stack.Spawning
                   + " mobsAlive=" + alive + "/" + active + " " + pos
                   + " flowEnded=" + flow.IsEnded + " store=" + flow.StoreRequested + " timeLeft=" + flow.RemainingSeconds.ToString("0.0");
        }
    }
}
