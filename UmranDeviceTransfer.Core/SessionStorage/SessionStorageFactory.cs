using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UmranDeviceTransfer.Core.SessionStorage
{
    public class SessionStorageFactory
    {
        private static ISessionStorageContainer _nhSessionStorageContainer;

        public static ISessionStorageContainer GetStorageContainer()
        {
            if (_nhSessionStorageContainer == null)
            {
                // Burada WinForms uygulaması için kullanılacak bir yapı seçin.
                _nhSessionStorageContainer = new ThreadSessionStorageContainer();
            }

            return _nhSessionStorageContainer;
        }
    }
}
