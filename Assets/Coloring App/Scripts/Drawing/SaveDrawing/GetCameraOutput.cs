using System;
using System.IO;
using UnityEngine;

namespace Drawing.SaveDrawing
{
    public static class GetCameraOutput
    {
        private static int resWidth = 512;
        private static int resHeight = 512;
        
        public static byte[] GetCameraOutputByte(Camera camera)
        {
            var screenShot = GetTextureFromCamera(camera);
            byte[] bytes = screenShot.EncodeToPNG();
            return bytes;
        }
        
        public static Texture2D GetCameraOutputTexture2D(Camera camera)
        {
            var screenShot = GetTextureFromCamera(camera);
            return screenShot;
        }

        private static Texture2D GetTextureFromCamera(Camera camera)
        {
            RenderTexture rt = new RenderTexture(resWidth, resHeight, 32);
            camera.targetTexture = rt;
            Texture2D screenShot = new Texture2D(resWidth, resHeight, TextureFormat.RGB24, false);
            camera.Render();
            RenderTexture.active = rt;
            screenShot.ReadPixels(new Rect(0, 0, resWidth, resHeight), 0, 0);
            camera.targetTexture = null;
            RenderTexture.active = null; // JC: added to avoid errors
            GameObject.Destroy(rt);
            return screenShot;
        }

        public static void SaveFile(string filename , byte[] bytes)
        {
            File.WriteAllBytes(filename, bytes);
            LogSystem.LogEvent($"Took screenshot to: {filename}");
        }
        
        public static void SaveFile(string filename , string text)
        {
            File.WriteAllText(filename, text);
            LogSystem.LogEvent($"Took screenshot to: {filename}");
        }
    }
}