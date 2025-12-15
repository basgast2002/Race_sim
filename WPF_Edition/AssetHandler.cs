using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace WPF_Edition
{
    public static class AssetHandler
    {
        private static Dictionary<string, Bitmap> cache { get; set; } = new Dictionary<string, Bitmap>();

        public static void Initialize()
        {
            cache = new Dictionary<string, Bitmap>();
        }

        public static void ClearCache()
        {
            cache.Clear();
        }

        public static Bitmap GetBitmapFromPNG(string assetUrl)
        {
            if (string.IsNullOrWhiteSpace(assetUrl))
                return new Bitmap(1, 1);

            // Normalize: do not produce ".png.png"
            string path = assetUrl;
            if (!Path.HasExtension(path))
                path = Path.ChangeExtension(path, ".png");
            else
                path = Path.GetFullPath(path); // keep supplied extension if present

            // Use canonical path as cache key
            path = Path.GetFullPath(path);

            if (cache.TryGetValue(path, out Bitmap cached))
                return (Bitmap)cached.Clone();

            if (!File.Exists(path))
                throw new FileNotFoundException($"Image not found: {path}", path);

            // Load without leaving a locked file handle
            using (var img = Image.FromFile(path))
            {
                cache[path] = new Bitmap(img);
            }

            return (Bitmap)cache[path].Clone();
        }

        public static Bitmap NewVoidMap(int width, int height)
        {
            string voidkey = "voidmap";

            if (cache.ContainsKey(voidkey))
            {
                return (Bitmap)cache[voidkey].Clone();
            }

            cache.Add(voidkey, new Bitmap(width, height));
            Graphics g = Graphics.FromImage(cache[voidkey]);

            //Bitmap bitmap = GetBitmapFromPNG("C:\\Users\\eltjo\\source\\repos\\Race_sim\\WPF_Edition\\Grass_Tile");

            //g.DrawImageUnscaled((Image)bitmap, 0,0,width,height);

            return (Bitmap)cache[voidkey].Clone();
        }

        public static Dictionary<string, Bitmap> getcache()
        {
            return cache;
        }

        public static BitmapSource CreateBitmapSourceFromGdiBitmap(Bitmap bitmap)
        {
            if (bitmap == null)
                throw new ArgumentNullException("bitmap is null!");

            var rect = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            var bitmapData = bitmap.LockBits(
                rect,
                ImageLockMode.ReadWrite,
                System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            try
            {
                var size = (rect.Width * rect.Height) * 4;

                return BitmapSource.Create(
                    bitmap.Width,
                    bitmap.Height,
                    bitmap.HorizontalResolution,
                    bitmap.VerticalResolution,
                    PixelFormats.Bgra32,
                    null,
                    bitmapData.Scan0,
                    size,
                    bitmapData.Stride);
            }
            finally
            {
                bitmap.UnlockBits(bitmapData);
            }
        }
    }
}