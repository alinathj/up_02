using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace up_02
{
    /// <summary>
    /// Частичный класс для расширения свойств товара (работа с картинками и ценами).
    /// </summary>
    public partial class Products
    {
        /// <summary>
        /// Загружает изображение с диска или из ресурсов проекта в формате BitmapImage.
        /// </summary>
        public BitmapImage CoverPath
        {
            get
            {
                var fileName = string.IsNullOrWhiteSpace(Image) ? "picture.png" : Image;
                string physicalPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Image", fileName);

                try
                {
                    BitmapImage bitmapImage = new BitmapImage();
                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;

                    if (File.Exists(physicalPath))
                    {
                        bitmapImage.UriSource = new Uri(physicalPath);
                    }
                    else
                    {
                        bitmapImage.UriSource = new Uri($"pack://application:,,,/Image/{fileName}");
                    }

                    bitmapImage.EndInit();
                    bitmapImage.Freeze();
                    return bitmapImage;
                }
                catch
                {
                    return null;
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
                    return Math.Round(Price.Value - (Price.Value * Discount.Value / 100), 2);
                }
                return Price.Value;
            }
        }
    }
}