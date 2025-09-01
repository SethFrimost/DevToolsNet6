using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniStore.Shared.DataInterfaces
{
    public interface IDBImportExport
    {
        void ExportData(string destinationDir);
        void ImportData(string origin);
    }
}
