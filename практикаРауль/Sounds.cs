using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Media;
using практикаРауль.Data;

namespace практикаРауль
{
    /// <summary>Звуки, загружаемые один раз и проигрываемые из памяти.</summary>
    public static class Sounds
    {
        private static SoundPlayer? Load(string name)
        {
            var path = Assets.Find(name);
            return path == null ? null : new SoundPlayer(path);
        }

        private static readonly SoundPlayer?[] Ticks =
            Enumerable.Range(0, 12).Select(i => Load($"tick_{i}.wav")).ToArray();

        private static readonly SoundPlayer?[] Fanfares =
            Enumerable.Range(1, 5).Select(i => Load($"fanfare_{i}.wav")).ToArray();

        private static readonly SoundPlayer? Error = Load("error.wav");

        public static void Tick(int i) => Ticks[Math.Clamp(i, 0, 11)]?.Play();

        /// <summary>Чем ближе к первому месту — тем сильнее фанфары.</summary>
        public static void Fanfare(int place)
        {
            int idx = Math.Clamp(place, 1, 5) - 1;
            Fanfares[idx]?.Play();
        }

        public static void PlayError() => Error?.Play();
    }
}
