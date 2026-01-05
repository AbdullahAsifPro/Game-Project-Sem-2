using System;
using System.Media; // Simple WAV playback
// For MP3 and concurrent sounds, WMPLib or NAudio is better, but Media.SoundPlayer is standard System lib.
// Assignment asks for "multiple sounds to play simultaneously". SoundPlayer cannot do that.
// We will use a conceptual implementation that could be swapped for WMPLib,
// BUT for a simple WinForms app without external libs like NAudio, we might be limited.
// Trick: Use `mciSendString` for concurrent audio.

using System.Runtime.InteropServices;
using System.Text;

namespace GameFrameWork.Systems
{
    public class SoundManager
    {
        private static SoundManager? instance;
        public static SoundManager Instance => instance ??= new SoundManager();

        [DllImport("winmm.dll")]
        private static extern long mciSendString(string strCommand, StringBuilder strReturn, int iReturnLength, IntPtr hwndCallback);

        private SoundManager() { }

        public void PlaySound(string name)
        {
            try
            {
                string[] exts = { ".wav", ".mp3" };
                string path = string.Empty;
                string type = "waveaudio";

                foreach (var ext in exts)
                {
                    string p = Path.Combine(Assets.Root, name + ext);
                    if (File.Exists(p))
                    {
                        path = p;
                        type = ext == ".mp3" ? "mpegvideo" : "waveaudio";
                        break;
                    }
                }

                if (string.IsNullOrEmpty(path)) return;

                string alias = $"SND_{name}_{Guid.NewGuid().ToString("N").Substring(0, 8)}";
                mciSendString($"open \"{path}\" type {type} alias {alias}", null!, 0, IntPtr.Zero);
                mciSendString($"play {alias}", null!, 0, IntPtr.Zero);
            }
            catch { /* Fail silently */ }
        }

        // Generic wrapper as requested by user
        public void PlayAudio(string name) => PlaySound(name);

        public void PlayMusic(string name)
        {
            try
            {
                // ALWAYS Stop previous music first to prevent "menu sound persisting" bug
                mciSendString("close bgsound", null!, 0, IntPtr.Zero);

                string[] exts = { ".mp3", ".wav" };
                string path = string.Empty;
                string type = "mpegvideo";

                foreach (var ext in exts)
                {
                    string p = Path.Combine(Assets.Root, name + ext);
                    if (File.Exists(p))
                    {
                        path = p;
                        type = ext == ".mp3" ? "mpegvideo" : "waveaudio";
                        break;
                    }
                }

                if (string.IsNullOrEmpty(path)) return;

                mciSendString($"open \"{path}\" type {type} alias bgsound", null!, 0, IntPtr.Zero);
                mciSendString("play bgsound repeat", null!, 0, IntPtr.Zero);
            }
            catch { /* Fail silently */ }
        }

        public void StopMusic()
        {
            mciSendString("close bgsound", null!, 0, IntPtr.Zero);
        }
    }
}
