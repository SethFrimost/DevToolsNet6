using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DevToolsNet.DBConectors
{
    [DefaultProperty("Data")]
    public class DBData<T> : List<T>, IList<T>
    {       
        public T Update(T oldItem, T newItem)
        {
            if (oldItem == null) this.Add(newItem);
            else if (oldItem.Equals(newItem)) return newItem;
            else {  
                typeof(T).GetProperties().ToList().ForEach(p =>
                {
                    if (p.CanWrite)
                    {
                        var v = p.GetValue(newItem);
                        if (v != null) p.SetValue(oldItem, v);
                    }
                });
            }
            return newItem;
        }
    }

}
