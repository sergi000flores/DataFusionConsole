using System;
using System.Collections.Generic;
using System.Text;

namespace DataFusionConsole
{
    static class TablaConsola
    {
        private const int ANCHO_MAX = 30;

        // =========================
        // 🔵 MOSTRAR CRUDO
        // =========================
        public static void MostrarCruda(List<Dictionary<string, string>> datos)
        {
            if (datos == null || datos.Count == 0) return;

            var cols = new List<string>();

            foreach (var key in datos[0].Keys)
                cols.Add(key);

            ConsoleUI.Info("Columnas detectadas: " + string.Join(" | ", cols));

            var muestra = new List<IEnumerable<KeyValuePair<string, string>>>();

            int contador = 0;
            foreach (var d in datos)
            {
                if (contador >= 50) break;
                muestra.Add(d);
                contador++;
            }

            var filas = new List<IEnumerable<KeyValuePair<string, string>>>();

            foreach (var d in datos)
                filas.Add(d);

            var anchos = CalcAnchos(cols, muestra);
            Imprimir(cols, anchos, filas, datos.Count);
        }

        // =========================
        // 🔵 MOSTRAR NORMAL
        // =========================
        public static void Mostrar(List<DataItem> lista)
        {
            if (lista == null || lista.Count == 0)
            {
                ConsoleUI.Advertencia("Sin datos para mostrar.");
                return;
            }

            var cols = new List<string>();

            foreach (var key in lista[0].Campos.Keys)
                cols.Add(key);

            var muestra = new List<IEnumerable<KeyValuePair<string, string>>>();

            int contador = 0;
            foreach (var d in lista)
            {
                if (contador >= 50) break;
                muestra.Add(d.Campos);
                contador++;
            }

            var filas = new List<IEnumerable<KeyValuePair<string, string>>>();

            foreach (var d in lista)
                filas.Add(d.Campos);

            var anchos = CalcAnchos(cols, muestra);
            Imprimir(cols, anchos, filas, lista.Count);
        }

        // =========================
        // 🔧 CÁLCULO DE ANCHOS
        // =========================
        private static Dictionary<string, int> CalcAnchos(
            List<string> cols,
            IEnumerable<IEnumerable<KeyValuePair<string, string>>> muestra)
        {
            var anchos = new Dictionary<string, int>();

            foreach (var c in cols)
                anchos[c] = c.Length;

            foreach (var fila in muestra)
            {
                foreach (var par in fila)
                {
                    if (anchos.ContainsKey(par.Key) && par.Value != null)
                    {
                        int largo = par.Value.Length;
                        if (largo > ANCHO_MAX) largo = ANCHO_MAX;

                        if (largo > anchos[par.Key])
                            anchos[par.Key] = largo;
                    }
                }
            }

            var resultado = new Dictionary<string, int>();

            foreach (var kv in anchos)
                resultado[kv.Key] = kv.Value + 2;

            return resultado;
        }

        // =========================
        // 🧾 IMPRESIÓN
        // =========================
        private static void Imprimir(
            List<string> cols,
            Dictionary<string, int> anchos,
            IEnumerable<IEnumerable<KeyValuePair<string, string>>> filas,
            int total)
        {
            var sb = new StringBuilder();

            sb.Append("  ┌");
            sb.Append(new string('─', 5)).Append('┬');

            foreach (var c in cols)
                sb.Append(new string('─', anchos[c])).Append('┬');

            sb[sb.Length - 1] = '┐';
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(sb);

            sb.Clear().Append("  │");
            sb.Append("N°".PadRight(5)).Append('│');

            foreach (var c in cols)
                sb.Append(c.PadRight(anchos[c])).Append('│');

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine(sb);

            sb.Clear().Append("  ├");
            sb.Append(new string('─', 5)).Append('┼');

            foreach (var c in cols)
                sb.Append(new string('─', anchos[c])).Append('┼');

            sb[sb.Length - 1] = '┤';
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(sb);
            Console.ResetColor();

            int i = 1;
            foreach (var fila in filas)
            {
                sb.Clear().Append("  │");
                sb.Append(i.ToString().PadRight(5)).Append('│');

                foreach (var c in cols)
                {
                    string v = "";

                    foreach (var par in fila)
                        if (par.Key == c) { v = par.Value ?? ""; break; }

                    sb.Append(Truncar(v, anchos[c]).PadRight(anchos[c])).Append('│');
                }

                Console.ForegroundColor = i % 2 == 0 ? ConsoleColor.Gray : ConsoleColor.White;
                Console.WriteLine(sb);
                i++;
            }

            sb.Clear().Append("  └");
            sb.Append(new string('─', 5)).Append('┴');

            foreach (var c in cols)
                sb.Append(new string('─', anchos[c])).Append('┴');

            sb[sb.Length - 1] = '┘';
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine(sb);

            Console.WriteLine($"  {total} registros");
            Console.ResetColor();
        }

        private static string Truncar(string v, int ancho)
        {
            int max = ancho - 2;
            return v.Length <= max ? v : v.Substring(0, max - 3) + "...";
        }

        internal static void MostrarCruda(List<DataItem> datosActuales)
        {
            throw new NotImplementedException();
        }
    }
}