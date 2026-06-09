using System.Collections.Generic;
using System.Linq;


namespace DataFusionConsole
{
    public class Conversion
    {
        public List<DataItem> Convertir(List<Dictionary<string, string>> datosCrudos)
        {
            int contador = 1;
            var lista = new List<DataItem>();

            foreach (var d in datosCrudos)
            {
                DataItem item = new DataItem();

                item.Indice = contador++;

                foreach (var kv in d)
                {
                    if (kv.Key != "Indice")
                        item.Campos[kv.Key] = kv.Value;
                }

                lista.Add(item);
            }

            return lista;
        }
    }
}