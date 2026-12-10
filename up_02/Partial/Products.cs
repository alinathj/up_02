using System;

namespace up_02
{
    /// <summary>
    /// Частичный класс для расширения свойств товара.
    /// Используется для добавления вычисляемых полей, которых нет в БД.
    /// </summary>
    public partial class Products
    {
        /// <summary>
        /// Вычисляет итоговую цену товара с учетом скидки.
        /// </summary>
        /// <returns>Возвращает цену со скидкой (округленную до 2 знаков).</returns>
        public double FinalPrice
        {
            get
            {
                if (Discount.HasValue && Discount.Value > 0)
                {
                    return Math.Round(Price.Value - (Price.Value * Discount.Value / 100), 2);
                }
                return Price.HasValue ? Price.Value : 0;
            }
        }

        /// <summary>
        /// Формирует относительный путь к изображению товара для отображения в интерфейсе.
        /// </summary>
        /// <returns>Путь к картинке из папки Image. Если картинки нет, возвращает путь к заглушке.</returns>
        public string ImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(Image))
                    return "/Image/picture.png";

                return $"/Image/{Image}";
            }
        }
    }
}