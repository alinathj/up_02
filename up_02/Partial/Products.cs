using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using up_02.Pages;
using up_02;
namespace up_02
{
    /// <summary>
    /// Частичный класс для расширения свойств товара.
    /// </summary>
    public partial class Products
    {
        /// <summary>
        /// Вычисляет итоговую цену товара с учетом скидки.
        /// </summary>
        public double FinalPrice
        {
            get
            {
                if (Discount > 0 && Price > 0)
                {
                    return Math.Round(Price - (Price * Discount / 100.0), 2);
                }
                return Price;
            }
        }

        /// <summary>
        /// Формирует путь к изображению товара для отображения в интерфейсе.
        /// </summary>
        public string ImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(Image))
                    return "/Images/picture.png"; 
                
                return $"/Images/{Image}"; 
            }
        }
    }
}