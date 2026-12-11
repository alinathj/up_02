using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace up_02
{
    /// <summary>
    /// Расширение свойств товара для работы с изображениями.
    /// </summary>
    public partial class Products
    {
        /// <summary>
        /// Загружает изображение с диска или из ресурсов проекта.
        /// </summary>
        public BitmapImage CoverPath
        {
            get
            {
                string fileName = string.IsNullOrWhiteSpace(Image) ? "picture.png" : Image;

                // 1. Пытаемся найти файл физически на диске
                string physicalPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", fileName);
                if (File.Exists(physicalPath))
                {
                    try
                    {
                        BitmapImage bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(physicalPath);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        return bitmap;
                    }
                    catch { }
                }

                // 2. Пытаемся найти как ресурс (если в свойствах стоит "Ресурс")
                try
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri($"pack://application:,,,/Image/{fileName}", UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    return bitmap;
                }
                catch
                {
                    // 3. Если ничего не нашли, грузим заглушку picture.png
                    try
                    {
                        BitmapImage fallback = new BitmapImage();
                        fallback.BeginInit();
                        fallback.UriSource = new Uri("pack://application:,,,/Image/picture.png", UriKind.Absolute);
                        fallback.CacheOption = BitmapCacheOption.OnLoad;
                        fallback.EndInit();
                        fallback.Freeze();
                        return fallback;
                    }
                    catch { return null; }
                }
            }
        }

        /// <summary>
        /// Вычисляет итоговую цену товара с учетом скидки.
        /// </summary>
        public double FinalPrice
        {
            get
            {
                if (Discount > 0)
                {
                    return Math.Round(Price - (Price * Discount / 100.0), 2);
                }
                return Price;
            }
        }
    }
}