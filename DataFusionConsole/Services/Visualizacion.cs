using System;
using System.Collections.Generic;
using System.Text;

namespace DataFusionConsole
{
    public class Visualizacion
    {
        // =========================
        // 📊 TABLA
        // =========================
        public void MostrarTabla(List<DataItem> datos)
        {
            if (datos == null || datos.Count == 0)
            {
                Console.WriteLine("⚠ No hay datos");
                return;
            }

            // 🔥 columnas sin LINQ
            var columnas = new List<string>();
            foreach (var key in datos[0].Campos.Keys)
                columnas.Add(key);

            Console.WriteLine("\n════════════════════════════════════════════════════════════");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("📊 TABLA DE DATOS");
            Console.ResetColor();
            Console.WriteLine("════════════════════════════════════════════════════════════\n");

            StringBuilder salida = new StringBuilder();

            foreach (var col in columnas)
                salida.Append(col.ToUpper().PadRight(20));

            salida.AppendLine();
            salida.AppendLine(new string('-', columnas.Count * 20));

            foreach (var item in datos)
            {
                foreach (var col in columnas)
                {
                    string val = "";

                    if (item.Campos.ContainsKey(col))
                        val = item.Campos[col] ?? "";

                    if (val.Length > 18)
                        val = val.Substring(0, 15) + "...";

                    salida.Append(val.PadRight(20));
                }

                salida.AppendLine();
            }

            Console.WriteLine(salida.ToString());

            Console.WriteLine("\n════════════════════════════════════════════════════════════");
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"📌 Mostrando {datos.Count} de {datos.Count} registros");
            Console.ResetColor();
        }

        // =========================
        // 📈 GRÁFICA SIN LINQ
        // =========================
        public void GraficarBarras(List<DataItem> datos, string campo)
        {
            if (datos == null || datos.Count == 0)
            {
                Console.WriteLine("⚠ No hay datos para graficar");
                return;
            }

            // 🔥 AGRUPACIÓN MANUAL
            var conteo = new Dictionary<string, int>();

            foreach (var item in datos)
            {
                if (!item.Campos.ContainsKey(campo)) continue;

                string valor = item.Campos[campo] ?? "";

                if (!conteo.ContainsKey(valor))
                    conteo[valor] = 0;

                conteo[valor]++;
            }

            // 🔥 Convertir a lista
            var grupos = new List<(string Valor, int Cantidad)>();

            foreach (var kv in conteo)
                grupos.Add((kv.Key, kv.Value));

            if (grupos.Count == 0)
            {
                Console.WriteLine("⚠ No hay datos para ese campo");
                return;
            }

            // 🔥 Obtener max SIN LINQ
            int max = 0;
            foreach (var g in grupos)
                if (g.Cantidad > max)
                    max = g.Cantidad;

            // 🔥 ORDENAR (QUICKSORT DESC)
            QuickSort(grupos, 0, grupos.Count - 1);

            Console.WriteLine("\n📊 RESULTADOS:\n");

            int index = 1;

            foreach (var g in grupos)
            {
                int longitud = (int)Math.Round((double)g.Cantidad / max * 30);
                string barra = new string('█', longitud);

                string nombre = g.Valor.Length > 15 ? g.Valor.Substring(0, 15) : g.Valor;

                ConsoleColor color = ObtenerColor(index);
                Console.ForegroundColor = color;

                Console.Write($"{index.ToString().PadLeft(2)}. ");
                Console.Write(nombre.PadRight(16));
                Console.Write(" | ");
                Console.Write(barra);

                Console.ResetColor();

                Console.WriteLine($" ({g.Cantidad})");

                index++;
            }
        }

        // 🔥 QUICKSORT DESCENDENTE
        private void QuickSort(List<(string Valor, int Cantidad)> lista, int izquierda, int derecha)
        {
            if (izquierda >= derecha) return;

            int i = izquierda;
            int j = derecha;
            int pivote = lista[(izquierda + derecha) / 2].Cantidad;

            while (i <= j)
            {
                while (lista[i].Cantidad > pivote) i++;
                while (lista[j].Cantidad < pivote) j--;

                if (i <= j)
                {
                    var temp = lista[i];
                    lista[i] = lista[j];
                    lista[j] = temp;
                    i++;
                    j--;
                }
            }

            if (izquierda < j) QuickSort(lista, izquierda, j);
            if (i < derecha) QuickSort(lista, i, derecha);
        }

        // =========================
        // 🎨 COLORES
        // =========================
        private ConsoleColor ObtenerColor(int i)
        {
            ConsoleColor[] colores = new ConsoleColor[]
            {
                ConsoleColor.Cyan,
                ConsoleColor.Green,
                ConsoleColor.Yellow,
                ConsoleColor.Magenta,
                ConsoleColor.Blue,
                ConsoleColor.Red,
                ConsoleColor.DarkCyan,
                ConsoleColor.DarkGreen,
                ConsoleColor.DarkYellow,
                ConsoleColor.DarkMagenta
            };

            return colores[i % colores.Length];
        }
    }
}