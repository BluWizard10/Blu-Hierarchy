using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace BluWizard.Hierarchy
{
    [InitializeOnLoad]
    internal static class RowHover
    {
        private const double SlideDuration = 0.15;

        private struct Slide
        {
            public bool expanding;
            public float startProgress;
            public double startTime;

            public float ProgressAt(double now)
            {
                float delta = (float)((now - startTime) / SlideDuration);
                return expanding ? Mathf.Min(1f, startProgress + delta) : Mathf.Max(0f, startProgress - delta);
            }
        }

        private static readonly Dictionary<GameObject, Slide> s_Slides = new Dictionary<GameObject, Slide>();
        private static readonly List<GameObject> s_DeadRows = new List<GameObject>();
        private static readonly List<EditorWindow> s_OptedInWindows = new List<EditorWindow>();
        private static EditorWindow s_LastMouseOverWindow;

        static RowHover()
        {
            EditorApplication.update += OnEditorUpdate;
        }

        public static float Expansion(GameObject row, Rect rowRect, bool keepExpanded)
        {
            bool expand = keepExpanded || IsHovered(rowRect);
            double now = EditorApplication.timeSinceStartup;

            bool hasSlide = s_Slides.TryGetValue(row, out Slide slide);
            float progress = hasSlide ? slide.ProgressAt(now) : 0f;

            if (hasSlide ? slide.expanding != expand : expand)
            {
                // Hover changed: slide the other way, starting from wherever the row is now.
                if (!hasSlide) PruneDestroyedRows();
                s_Slides[row] = new Slide { expanding = expand, startProgress = progress, startTime = now };
                EditorApplication.RepaintHierarchyWindow();
            }
            else if (hasSlide && Event.current != null && Event.current.type == EventType.Repaint)
            {
                if (progress <= 0f) s_Slides.Remove(row); // Fully collapsed: nothing left to track.
                else if (progress < 1f) EditorApplication.RepaintHierarchyWindow(); // Keep the slide moving.
            }

            // Smoothstep: eases in and out, and stays continuous when a slide reverses midway.
            return progress * progress * (3f - 2f * progress);
        }

        public static void Release()
        {
            foreach (EditorWindow w in s_OptedInWindows)
            {
                if (w != null) w.wantsMouseMove = false;
            }
            s_OptedInWindows.Clear();
            s_Slides.Clear();
            EditorApplication.RepaintHierarchyWindow();
        }

        private static bool IsHovered(Rect rowRect)
        {
            Event e = Event.current;
            if (e == null || e.type == EventType.MouseLeaveWindow) return false;
            if (!IsHierarchyWindow(EditorWindow.mouseOverWindow)) return false;

            Vector2 mp = e.mousePosition;
            return mp.y >= rowRect.yMin && mp.y < rowRect.yMax && mp.x >= 0f && mp.x <= rowRect.xMax;
        }

        private static void PruneDestroyedRows()
        {
            if (s_Slides.Count < 16) return;

            foreach (GameObject row in s_Slides.Keys)
            {
                if (row == null) s_DeadRows.Add(row);
            }
            foreach (GameObject row in s_DeadRows) s_Slides.Remove(row);
            s_DeadRows.Clear();
        }

        private static void OnEditorUpdate()
        {
            EditorWindow over = EditorWindow.mouseOverWindow;
            if (over == s_LastMouseOverWindow) return;

            EditorWindow previous = s_LastMouseOverWindow;
            s_LastMouseOverWindow = over;

            if (!Settings.GroupDuplicateComponents) return;

            // Opt the Hierarchy into MouseMove events the first time the cursor enters it.
            if (IsHierarchyWindow(over) && !over.wantsMouseMove)
            {
                over.wantsMouseMove = true;
                s_OptedInWindows.Add(over);
            }

            // The cursor left a Hierarchy window: repaint it so the row it was over slides closed.
            if (IsHierarchyWindow(previous) && s_Slides.Count > 0) previous.Repaint();
        }

        // SceneHierarchyWindow is internal, so match it by name.
        private static bool IsHierarchyWindow(EditorWindow window)
        {
            return window != null && window.GetType().Name.EndsWith("HierarchyWindow", StringComparison.Ordinal);
        }
    }
}
