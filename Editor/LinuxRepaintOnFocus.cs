#if UNITY_EDITOR_LINUX
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

namespace LinuxRepaint
{
    /// <summary>
    /// The Linux editor doesn't repaint its panels when its window is shown again (switching back to its
    /// workspace in i3 and other tiling window managers, un-minimising, uncovering it…): they stay stale
    /// until hovered. Whenever the editor regains focus, every view is repainted, and again a few times
    /// over the next moment in case the window was still being mapped.
    /// </summary>
    [InitializeOnLoad]
    static class LinuxRepaintOnFocus
    {
        const string PrefKey = "LinuxRepaint.Enabled";
        const string MenuPath = "Tools/Linux Repaint Fix/Enabled";
        static readonly double[] Delays = { 0.0, 0.08, 0.25, 0.6 };

        static double focusedAt = -1;
        static int next;
        static bool wasActive;

        static bool Enabled
        {
            get => EditorPrefs.GetBool(PrefKey, true);
            set => EditorPrefs.SetBool(PrefKey, value);
        }

        static LinuxRepaintOnFocus()
        {
            EditorApplication.focusChanged += OnFocusChanged;
            EditorApplication.update += Update;
            wasActive = InternalEditorUtility.isApplicationActive;
        }

        [MenuItem(MenuPath)]
        static void Toggle() => Enabled = !Enabled;

        [MenuItem(MenuPath, true)]
        static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, Enabled);
            return true;
        }

        [MenuItem("Tools/Linux Repaint Fix/Repaint Now")]
        static void RepaintNow() => RepaintEverything();

        static void OnFocusChanged(bool focused)
        {
            if (focused) Schedule();
        }

        static void Schedule()
        {
            if (!Enabled) return;
            focusedAt = EditorApplication.timeSinceStartup;
            next = 0;
        }

        static void Update()
        {
            // Backup trigger in case focusChanged isn't raised for a window manager's focus change.
            bool active = InternalEditorUtility.isApplicationActive;
            if (active && !wasActive) Schedule();
            wasActive = active;

            if (focusedAt < 0) return;
            double elapsed = EditorApplication.timeSinceStartup - focusedAt;
            while (next < Delays.Length && elapsed >= Delays[next])
            {
                RepaintEverything();
                next++;
            }
            if (next >= Delays.Length) focusedAt = -1;
        }

        static void RepaintEverything()
        {
            InternalEditorUtility.RepaintAllViews();
            foreach (var w in Resources.FindObjectsOfTypeAll<EditorWindow>())
                if (w != null) w.Repaint();
            SceneView.RepaintAll();
        }
    }
}
#endif
