using System;
using System.Collections.Generic;

namespace DataFusionConsole
{
    /// <summary>
    /// Muestra una lista de opciones coloreadas y devuelve el índice elegido.
    /// Reemplaza el patrón repetido de foreach + ForegroundColor + ReadLine en
    /// el menú principal, Nivel 3 y Nivel 6.
    /// </summary>
    static class MenuOpciones
    {
        /// <summary>
        /// Muestra las opciones numeradas con su color y espera una selección válida.
        /// Devuelve el string de la opción elegida (ej. "1", "2"...).
        /// </summary>
        /// <param name="titulo">Texto que se imprime antes de la lista (puede ser null).</param>
        /// <param name="opciones">Tuplas de (color, texto visible).</param>
        public static string Seleccionar(
            string titulo,
            params (ConsoleColor color, string texto)[] opciones)
        {
            if (!string.IsNullOrEmpty(titulo))
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"\n  {titulo}\n");
                Console.ResetColor();
            }

            foreach (var (color, texto) in opciones)
            {
                Console.ForegroundColor = color;
                Console.WriteLine(texto);
                Console.ResetColor();
            }

            return ConsoleUI.Leer("Opción");
        }

        /// <summary>
        /// Versión con validación de rango numérico.
        /// Devuelve el número elegido (base 1) o -1 si fue inválido.
        /// </summary>
        public static int SeleccionarNumero(
            string titulo,
            params (ConsoleColor color, string texto)[] opciones)
        {
            string entrada = Seleccionar(titulo, opciones);

            if (int.TryParse(entrada, out int num) && num >= 1 && num <= opciones.Length)
                return num;

            ConsoleUI.Error($"Opción inválida. Elige entre 1 y {opciones.Length}.");
            return -1;
        }

        /// <summary>
        /// Muestra una lista de columnas/campos numerados y devuelve el índice elegido (base 0).
        /// Devuelve -1 si la selección es inválida.
        /// </summary>
        public static int SeleccionarCampo(string titulo, List<string> campos)
        {
            if (!string.IsNullOrEmpty(titulo))
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine($"\n  {titulo}\n");
                Console.ResetColor();
            }

            for (int i = 0; i < campos.Count; i++)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.Write($"  {i + 1,2}. ");
                Console.ResetColor();
                Console.WriteLine(campos[i]);
            }

            string entrada = ConsoleUI.Leer("Selecciona el número");

            if (int.TryParse(entrada, out int opcion) && opcion >= 1 && opcion <= campos.Count)
                return opcion - 1;

            ConsoleUI.Error("Número fuera de rango.");
            return -1;
        }
    }
}