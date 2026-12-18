using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace практикаРауль
{
    /// <summary>Поиск ресурсов (фото, звуки) в папке Resources рядом с exe / исходниками.</summary>
    public static class Assets
    {
        private static IEnumerable<string> Dirs
        {
            get
            {
                yield return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
                yield return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "Resources");
            }
        }

        public static string? Find(params string[] names)
        {
            foreach (var dir in Dirs)
            {
                if (!Directory.Exists(dir)) continue;
                foreach (var n in names)
                {
                    var p = Path.GetFullPath(Path.Combine(dir, n));
                    if (File.Exists(p)) return p;
                }
                try
                {
                    foreach (var n in names)
                    {
                        var hit = Directory.EnumerateFiles(dir, n, SearchOption.AllDirectories).FirstOrDefault();
                        if (hit != null) return hit;
                    }
                }
                catch { }
            }
            return null;
        }

        /// <summary>Битмап из файла (грузится в память, файл не блокируется).</summary>
        public static ImageSource? Bitmap(string? path, int decodeWidth = 0)
        {
            if (path == null || !File.Exists(path)) return null;
            try
            {
                using var fs = File.OpenRead(path);
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                if (decodeWidth > 0) bmp.DecodePixelWidth = decodeWidth;
                bmp.StreamSource = fs;
                bmp.EndInit();
                bmp.Freeze();
                return bmp;
            }
            catch { return null; }
        }
    }
}
