using System;
using System.Reflection;
using UnityEditor;

namespace BlastTNTEditor
{
    /// <summary>Editor helper (screenshots / layout checks): select a fixed Game view resolution.</summary>
    public static class BlastGameViewSize
    {
        public static string Set(int width, int height)
        {
            Assembly asm = typeof(Editor).Assembly;
            Type sizesType = asm.GetType("UnityEditor.GameViewSizes");
            Type singleton = typeof(ScriptableSingleton<>).MakeGenericType(sizesType);
            object instance = singleton.GetProperty("instance").GetValue(null, null);
            object groupType = sizesType.GetProperty("currentGroupType").GetValue(instance, null);
            object group = sizesType.GetMethod("GetGroup").Invoke(instance, new[] { groupType });
            Type groupT = group.GetType();
            int total = (int)groupT.GetMethod("GetTotalCount").Invoke(group, null);
            string label = "Blast " + width + "x" + height;
            int index = -1;
            for (int i = 0; i < total; i++)
            {
                object size = groupT.GetMethod("GetGameViewSize").Invoke(group, new object[] { i });
                Type st = size.GetType();
                int w = (int)st.GetProperty("width").GetValue(size, null);
                int h = (int)st.GetProperty("height").GetValue(size, null);
                string text = (string)st.GetProperty("baseText").GetValue(size, null);
                if (w == width && h == height && text == label)
                {
                    index = i;
                    break;
                }
            }

            if (index < 0)
            {
                Type sizeType = asm.GetType("UnityEditor.GameViewSize");
                Type sizeEnum = asm.GetType("UnityEditor.GameViewSizeType");
                object fixedRes = Enum.Parse(sizeEnum, "FixedResolution");
                object newSize = Activator.CreateInstance(sizeType, fixedRes, width, height, label);
                groupT.GetMethod("AddCustomSize").Invoke(group, new[] { newSize });
                index = (int)groupT.GetMethod("GetTotalCount").Invoke(group, null) - 1;
            }

            Type gameView = asm.GetType("UnityEditor.GameView");
            EditorWindow win = EditorWindow.GetWindow(gameView);
            gameView.GetMethod("SizeSelectionCallback", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Invoke(win, new object[] { index, null });
            return label + " @" + index;
        }
    }
}
