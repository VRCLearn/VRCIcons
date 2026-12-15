// Copyright (c) 2026 VRCLearn. SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.VRCIcons
{
    internal static class ConstraintArtwork
    {
        private static readonly Dictionary<Texture2D, Texture2D> ConstraintIcons = new Dictionary<Texture2D, Texture2D>();
        private static readonly Color32 ConstraintPinColor = new Color32(43, 170, 193, 255);

        static ConstraintArtwork()
        {
            AssemblyReloadEvents.beforeAssemblyReload += ClearConstraintIcons;
            EditorApplication.quitting += ClearConstraintIcons;
        }

        internal static Texture2D Get(string name)
        {
            // Icon recoloring requires a graphics context; headless runs keep the existing icon path.
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return null;
            var source = EditorGUIUtility.IconContent(name).image as Texture2D;
            if (source == null) return null;
            Texture2D icon;
            if (ConstraintIcons.TryGetValue(source, out icon) && icon != null) return icon;

            // Unity's built-in icons are not readable. Copy once, retaining the original pixels.
            var target = RenderTexture.GetTemporary(source.width, source.height, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
            var previous = RenderTexture.active;
            icon = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, true);
            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                icon.ReadPixels(new Rect(0, 0, source.width, source.height), 0, 0);
                Color32[] pixels = icon.GetPixels32();
                // Brand hex values are sRGB; this copy stores the project's render-space values.
                Color32 pinColor = QualitySettings.activeColorSpace == ColorSpace.Linear
                    ? (Color32)((Color)ConstraintPinColor).linear : ConstraintPinColor;
                for (int i = 0; i < pixels.Length; i++)
                {
                    Color32 pixel = pixels[i];
                    if (pixel.a > 0 && pixel.r > pixel.g && pixel.b > pixel.g)
                        pixels[i] = new Color32(pinColor.r, pinColor.g, pinColor.b, pixel.a);
                }
                icon.SetPixels32(pixels);
                icon.Apply(false, true);
                icon.name = "VRC" + name.Replace(" Icon", "");
                icon.hideFlags = HideFlags.HideAndDontSave;
                icon.filterMode = source.filterMode;
                icon.wrapMode = TextureWrapMode.Clamp;
                ConstraintIcons[source] = icon;
                return icon;
            }
            catch
            {
                UnityEngine.Object.DestroyImmediate(icon);
                throw;
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
            }
        }

        private static void ClearConstraintIcons()
        {
            foreach (Texture2D icon in ConstraintIcons.Values)
                if (icon != null) UnityEngine.Object.DestroyImmediate(icon);
            ConstraintIcons.Clear();
        }
    }
}
