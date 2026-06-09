using System;
using System.Threading;

namespace DataFusionConsole
{
    /// <summary>
    /// Centraliza toda la presentación visual en consola.
    /// Program.cs no necesita tocar Console.ForegroundColor directamente.
    /// </summary>
    static class ConsoleUI
    {
        // =========================
        // MENSAJES
        // =========================

        public static void Error(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n  ✖  {mensaje}");
            Console.ResetColor();
        }

        public static void Exito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n  ✔  {mensaje}");
            Console.ResetColor();
        }

        public static void Info(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine($"  ℹ  {mensaje}");
            Console.ResetColor();
        }

        public static void Advertencia(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n  ⚠  {mensaje}");
            Console.ResetColor();
        }

        // =========================
        // INPUTS
        // =========================

        /// <summary>
        /// Imprime el prompt en DarkCyan y devuelve lo que escribió el usuario.
        /// </summary>
        public static string Leer(string prompt)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write($"\n  {prompt}: ");
            Console.ResetColor();
            return Console.ReadLine();
        }

        public static void EsperarTecla()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.Write("\n  Presiona cualquier tecla para continuar...");
            Console.ResetColor();
            Console.ReadKey(true);
            Console.WriteLine();
        }

        // =========================
        // ENCABEZADOS
        // =========================

        public static void EncabezadoNivel(int numero, string titulo, ConsoleColor color)
        {
            Console.WriteLine();
            Console.ForegroundColor = color;
            Console.WriteLine($"  ┌─── NIVEL {numero}: {titulo.ToUpper()} ───");
            Console.WriteLine($"  └{'─',-44}");
            Console.ResetColor();
        }

        // =========================
        // ANIMACIONES
        // =========================

        public static void Animacion(string texto)
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.Write($"\n  {texto}");
            for (int i = 0; i < 3; i++)
            {
                Thread.Sleep(300);
                Console.Write(".");
            }
            Console.ResetColor();
            Console.WriteLine();
        }

        public static void Barra(string texto)
        {
            const int total = 25;
            Console.WriteLine();
            Console.Write($"  {texto}: [");
            int izq = Console.CursorLeft;

            for (int i = 0; i <= total; i++)
            {
                Console.SetCursorPosition(izq, Console.CursorTop);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write(new string('█', i));
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write(new string('░', total - i));
                Console.ResetColor();
                Console.Write($"] {(i * 100 / total),3}%");
                Thread.Sleep(18);
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("  ✔");
            Console.ResetColor();
        }
    }
}