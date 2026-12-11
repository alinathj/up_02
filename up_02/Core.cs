using System;
using System.Linq;

namespace up_02
{
    /// <summary>
    /// Статический класс для хранения глобальных переменных приложения.
    /// </summary>
    public static class Core
    {
        /// <summary>
        /// Контекст базы данных.
        /// </summary>
        public static BicycleEntities Context = new BicycleEntities();

        /// <summary>
        /// Текущий авторизованный пользователь.
        /// </summary>
        public static Users CurrentUser = null;
    }
}