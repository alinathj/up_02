using System;
using System.Linq;

namespace up_02
{
    public static class Core
    {
        /// <summary>
        /// Контекст базы данных для доступа к таблицам (сущностям) Entity Framework.
        /// </summary>
        public static ToysEntities Context = new ToysEntities();

        /// <summary>
        /// Текущий авторизованный пользователь. 
        /// Если равен null, значит в систему вошел гость.
        /// </summary>
        public static Users CurrentUser = null;
    }
}