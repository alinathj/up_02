using System;
using System.Linq;

namespace up_02
{
    public static class Core
    {
        /// <summary>
        /// Контекст базы данных для доступа к таблицам (сущностям) Entity Framework.
        /// </summary>
        public static Entities1 Context = new Entities1();

        /// <summary>
        /// Текущий авторизованный пользователь. 
        /// Если равен null, значит в систему вошел гость.
        /// </summary>
        public static Users CurrentUser = null;
    }
}