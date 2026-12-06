using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libCompEmp
{
    public class ApplicationContext : IDisposable
    {
        public ObservableCollection<Company> Companies { get; }
        private bool _disposed;
        public ApplicationContext()
        {
            Companies = new ObservableCollection<Company>();
        }
        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            GC.SuppressFinalize(this);
        }
    }

}
