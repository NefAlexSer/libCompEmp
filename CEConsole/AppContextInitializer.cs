using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using libCompEmp;

namespace CEConsole
{
    public static class AppContextInitializer
    {
        public static Repository CreateRepository()
        {
            var context = new ApplicationContext();
            var repository = new Repository(context);
            var factory = new CEFactory(repository);
            repository.FactoryRegistration(factory);
            return repository;
        }
    }

}