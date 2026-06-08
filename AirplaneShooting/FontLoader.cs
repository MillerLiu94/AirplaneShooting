using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;

namespace AirplaneShooting
{
    public static class FontLoader
    {
        private static PrivateFontCollection _pfc = new PrivateFontCollection();
        private static bool _loaded = false;

        public static FontFamily PixelFontFamily
        {
            get
            {
                if (!_loaded)
                    LoadFont();
                return _pfc.Families[0];
            }
        }

        private static void LoadFont()
        {
            string dir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates = {
                Path.Combine(dir, "Resources", "zpix.ttf"),
                Path.Combine(dir, "zpix.ttf"),
                Path.Combine(dir, "Resources", "PressStart2P-Regular.ttf"),
            };
            foreach (var path in candidates)
            {
                if (File.Exists(path))
                {
                    _pfc.AddFontFile(path);
                    break;
                }
            }
            _loaded = true;
        }

        public static Font CreatePixelFont(float emSize, FontStyle style = FontStyle.Regular)
        {
            if (!_loaded)
                LoadFont();
            if (_pfc.Families.Length > 0)
                return new Font(_pfc.Families[0], emSize, style, GraphicsUnit.Pixel);
            return new Font("Arial", emSize, style);
        }
    }
}
