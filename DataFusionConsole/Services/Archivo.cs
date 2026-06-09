using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Xml.Linq;

namespace DataFusionConsole
{
    public class Archivo
    {
        // =========================
        // 🔹 NORMALIZAR TEXTO
        // =========================
        private string Limpiar(string texto)
        {
            return texto?.Trim().ToLower() ?? "";
        }

        // =========================
        // 🔹 VALIDAR FILA
        // =========================
        private void LimpiarFila(Dictionary<string, string> fila)
        {
            foreach (var key in fila.Keys.ToList())
            {
                fila[key] = fila[key]?.Trim() ?? "";
            }

            // 🔥 Validar edad (si existe)
            if (fila.ContainsKey("age"))
            {
                if (!int.TryParse(fila["age"], out _))
                    fila["age"] = "0";
            }

            if (fila.ContainsKey("edad"))
            {
                if (!int.TryParse(fila["edad"], out _))
                    fila["edad"] = "0";
            }
        }

        // =========================
        // 🔵 JSON
        // =========================
        public List<Dictionary<string, string>> LeerJson(string ruta)
        {
            var lista = new List<Dictionary<string, string>>();

            try
            {
                string json = File.ReadAllText(ruta);
                var doc = JsonDocument.Parse(json);

                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    var fila = new Dictionary<string, string>();

                    foreach (var prop in item.EnumerateObject())
                    {
                        string key = Limpiar(prop.Name);
                        string value = prop.Value.ToString().Trim();

                        fila[key] = value;
                    }

                    LimpiarFila(fila);
                    lista.Add(fila);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠ Error leyendo JSON: " + ex.Message);
            }

            return lista;
        }

        // =========================
        // 🟡 CSV
        // =========================
        public List<Dictionary<string, string>> LeerCsv(string ruta)
        {
            var lista = new List<Dictionary<string, string>>();

            try
            {
                var lineas = File.ReadAllLines(ruta);

                if (lineas.Length == 0)
                    return lista;

                var encabezados = lineas[0]
                    .Split(',')
                    .Select(h => Limpiar(h))
                    .ToArray();

                foreach (var linea in lineas.Skip(1))
                {
                    var valores = linea.Split(',');
                    var fila = new Dictionary<string, string>();

                    for (int i = 0; i < encabezados.Length; i++)
                    {
                        string valor = i < valores.Length ? valores[i].Trim() : "";
                        fila[encabezados[i]] = valor;
                    }

                    LimpiarFila(fila);
                    lista.Add(fila);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠ Error leyendo CSV: " + ex.Message);
            }

            return lista;
        }

        // =========================
        // 🟢 XML
        // =========================
        public List<Dictionary<string, string>> LeerXml(string ruta)
        {
            var lista = new List<Dictionary<string, string>>();

            try
            {
                var doc = XDocument.Load(ruta);

                foreach (var item in doc.Root.Elements())
                {
                    var fila = new Dictionary<string, string>();

                    foreach (var el in item.Elements())
                    {
                        string key = Limpiar(el.Name.ToString());
                        string value = el.Value.Trim();

                        fila[key] = value;
                    }

                    LimpiarFila(fila);
                    lista.Add(fila);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠ Error leyendo XML: " + ex.Message);
            }

            return lista;
        }

        // =========================
        // 🔴 TXT (PIPE |)
        // =========================
        public List<Dictionary<string, string>> LeerTxt(string ruta)
        {
            var lista = new List<Dictionary<string, string>>();

            try
            {
                var lineas = File.ReadAllLines(ruta);

                if (lineas.Length == 0)
                    return lista;

                var encabezados = lineas[0]
                    .Split('|')
                    .Select(h => Limpiar(h))
                    .ToArray();

                for (int i = 1; i < lineas.Length; i++)
                {
                    var valores = lineas[i].Split('|');
                    var fila = new Dictionary<string, string>();

                    for (int j = 0; j < encabezados.Length; j++)
                    {
                        string valor = j < valores.Length ? valores[j].Trim() : "";
                        fila[encabezados[j]] = valor;
                    }

                    LimpiarFila(fila);
                    lista.Add(fila);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("⚠ Error leyendo TXT: " + ex.Message);
            }

            return lista;
        }
    }
}