using Microsoft.Win32;
using System.Diagnostics;
using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace DevToolsNet.DBConectors
{
    public class DBManagerJsonConfig
    {
        public string DataPath { get; set; }
    }

    // All the code in this file is included in all platforms.
    public abstract class DBManagerJson
    {
        DBManagerJsonConfig conf;

        public DBManagerJson(DBManagerJsonConfig conf) { 
            this.conf = conf;
            if(this.conf == null) this.conf = new DBManagerJsonConfig();
            if(string.IsNullOrEmpty(this.conf.DataPath))
            {
                this.conf.DataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                this.conf.DataPath = Path.Combine(this.conf.DataPath, Process.GetCurrentProcess().ProcessName);
            }
            // init folder
            if (!Directory.Exists(this.conf.DataPath)) Directory.CreateDirectory(this.conf.DataPath);   
        }


        public void SaveData()
        {
            this.GetType().GetProperties().ToList().ForEach(p =>
            {
                if (p.PropertyType.IsGenericType && p.PropertyType.GetGenericTypeDefinition() == typeof(DBData<>))
                {
                    var data = p.GetValue(this);
                    var t = typeof(DBData<>).MakeGenericType(p.PropertyType.GetGenericArguments());
                    var m = this.GetType().GetMethod("SaveToFile").MakeGenericMethod(t);
                    m.Invoke(this, new object[] { data });
                }
            });
        }

        public DBData<T> LoadFromFile<T>(ref DBData<T>? dest) where T : class
        {
            var f = Path.Combine(conf.DataPath, typeof(T).Name + ".json");

            if (File.Exists(f))
            {
                dest = JsonSerializer.Deserialize<DBData<T>>(File.ReadAllText(f)) ?? new DBData<T>();
            }
            else
            {
                dest = new DBData<T>();
            }

            return dest;
        }

        public void SaveToFile<T>(DBData<T> data) where T : class
        {
            var f = Path.Combine(conf.DataPath, typeof(T).Name + ".json");
            var opt = new JsonSerializerOptions();
            opt.WriteIndented = false;
            var s = JsonSerializer.Serialize<IList<T>>(data, opt);

            File.WriteAllText(f, s);
        }

        public void ExportData(string destinationDir)
        {
            var f = Path.Combine(destinationDir, "MiniStoreData.zip");
            ZipFile.CreateFromDirectory(conf.DataPath, f);
        }

        public void ImportData(string origin)
        {
            ZipFile.ExtractToDirectory(origin, conf.DataPath);
        }
    }
}
