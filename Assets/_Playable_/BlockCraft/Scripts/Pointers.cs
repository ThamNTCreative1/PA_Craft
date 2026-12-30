using System.Collections.Generic;
using UnityEngine;

namespace BlockCraft
{
    /// <summary>
    /// Fingers (or the mouse) of this frame, so one thumb can hold the stick while the other presses a button.
    /// Call <see cref="Poll"/> once per frame before reading.
    /// </summary>
    public static class Pointers
    {
        public class Pointer
        {
            public int Id;
            public Vector2 Position;
            public bool Pressed; // first frame of this press
        }

        private const int MouseId = -1;
        private static readonly List<Pointer> Current = new List<Pointer>();
        private static readonly List<Pointer> Previous = new List<Pointer>();
        private static bool _touchSeen; // touch screens also fake a mouse: ignore it once a finger was seen

        public static int Count { get { return Current.Count; } }

        public static Pointer At(int index) { return Current[index]; }

        public static void Poll()
        {
            Previous.Clear();
            for (int i = 0; i < Current.Count; i++) Previous.Add(Current[i]);
            Current.Clear();
            int touches = Input.touchCount;
            if (touches > 0)
            {
                _touchSeen = true;
                for (int i = 0; i < touches; i++)
                {
                    Touch t = Input.GetTouch(i);
                    bool ended = t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled;
                    if (ended && Find(Previous, t.fingerId) != null) continue;
                    Add(t.fingerId, t.position);
                }
            }
            else if (!_touchSeen && (Input.GetMouseButton(0) || Input.GetMouseButtonDown(0)))
            {
                Vector3 m = Input.mousePosition;
                Add(MouseId, new Vector2(m.x, m.y));
            }
        }

        /// <summary>The pointer with this id, or null when it was lifted.</summary>
        public static Pointer Get(int id)
        {
            return Find(Current, id);
        }

        private static void Add(int id, Vector2 position)
        {
            var p = new Pointer();
            p.Id = id;
            p.Position = position;
            p.Pressed = Find(Previous, id) == null;
            Current.Add(p);
        }

        private static Pointer Find(List<Pointer> list, int id)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id == id) return list[i];
            }

            return null;
        }
    }
}
