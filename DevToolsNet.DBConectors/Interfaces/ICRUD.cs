using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStore.Shared.DataInterfaces
{
    public interface ICRUD<T>
    {
        T? GetItem(Guid id);
        List<T> GetAll();
        void Delete(Guid id);
        T AddItem(T item);
        T UpdateItem(T item);
    }
}
