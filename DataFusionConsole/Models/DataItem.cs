using System.Collections.Generic;

namespace DataFusionConsole
{
    public class DataItem
    {
        public int Indice { get; set; }

        public Dictionary<string, string> Campos { get; set; }                   

        public DataItem()
        {
            Campos = new Dictionary<string, string>();
        }

        public string this[string key]
        {
            get
            {
                return Campos.ContainsKey(key) ? Campos[key] : "";
            }
            set
            {
                Campos[key] = value;
            }
        }
    }
}