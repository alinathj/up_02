using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace up_02
{
    internal class Core
    {
        /// <summary>
        /// Контекст базы данных для доступа к таблицам.
        /// </summary>
        public static BuildingSupplyStoreEntities Context = new BuildingSupplyStoreEntities();

        /// <summary>
        /// Текущий авторизованный пользователь. Равен null, если в системе гость.
        /// </summary>
        public static Users CurrentUser = null;
    }
}
