using DataFusionConsole;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace DataFusionConsole
{
    class Program
    {
        static Archivo archivo = new Archivo();
        static Conversion conversion = new Conversion();
        static Procesamiento procesamiento = new Procesamiento();
        static Database db = new Database();
        static Visualizacion visual = new Visualizacion();

        static List<Dictionary<string, string>> datosCrudos = new();
        static List<DataItem> datosConvertidos = new();

        [STAThread]
        static void Main()
        {
            MostrarMenu();

            while (true)
            {
                string entrada = ConsoleUI.Leer("Selecciona el nivel (0 para salir)");

                if (!int.TryParse(entrada, out int opcion))
                {
                    ConsoleUI.Error("Entrada inválida. Ingresa un número del 0 al 6.");
                    continue;
                }

                if (opcion == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("\n  ¡Hasta luego!\n");
                    Console.ResetColor();
                    break;
                }

                EjecutarNivel(opcion);
            }
        }

        // =========================
        // MENÚ
        // =========================

        static void MostrarMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n  ╔══════════════════════════════════════════╗");
            Console.WriteLine("  ║          DATAFUSION — SISTEMA            ║");
            Console.WriteLine("  ╠══════════════════════════════════════════╣");
            Console.WriteLine("  ║    Selecciona un nivel para comenzar     ║");
            Console.WriteLine("  ╚══════════════════════════════════════════╝\n");
            Console.ResetColor();

            MenuOpciones.Seleccionar(null,
                (ConsoleColor.Blue, "  1.  Carga de Archivos"),
                (ConsoleColor.Magenta, "  2.  Conversión"),
                (ConsoleColor.Green, "  3.  Base de Datos"),
                (ConsoleColor.Yellow, "  4.  Agrupación"),
                (ConsoleColor.Red, "  5.  Procesamiento"),
                (ConsoleColor.DarkCyan, "  6.  Visualización")
            );

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  ──────────────────────────────────────────");
            Console.ResetColor();
        }

        static void EjecutarNivel(int nivel)
        {
            switch (nivel)
            {
                case 1: Nivel1(); break;
                case 2: Nivel2(); break;
                case 3: Nivel3(); break;
                case 4: Nivel4(); break;
                case 5: Nivel5(); break;
                case 6: Nivel6(); break;
                default: ConsoleUI.Error("Nivel no válido. Elige entre 1 y 6."); break;
            }
        }

        // =========================
        // NIVEL 1 — Carga de archivos
        // =========================

        static void Nivel1()
        {
            ConsoleUI.EncabezadoNivel(1, "Carga de Archivos", ConsoleColor.Blue);
            ConsoleUI.Animacion("Abriendo selector de archivo");

            string ruta = SeleccionarArchivo("Todos|*.json;*.csv;*.xml;*.txt");
            if (ruta == null) { ConsoleUI.Advertencia("No se seleccionó ningún archivo."); return; }

            string tipo = "";
            if (ruta.EndsWith(".json")) { datosCrudos = archivo.LeerJson(ruta); tipo = "JSON"; }
            else if (ruta.EndsWith(".csv")) { datosCrudos = archivo.LeerCsv(ruta); tipo = "CSV"; }
            else if (ruta.EndsWith(".xml")) { datosCrudos = archivo.LeerXml(ruta); tipo = "XML"; }
            else if (ruta.EndsWith(".txt")) { datosCrudos = archivo.LeerTxt(ruta); tipo = "TXT"; }

            ConsoleUI.Barra("Cargando datos");
            ConsoleUI.Exito($"Archivo {tipo} cargado correctamente");
            ConsoleUI.Info($"Registros encontrados: {datosCrudos.Count}");

            TablaConsola.MostrarCruda(datosCrudos);
            ConsoleUI.EsperarTecla();
        }

        static string SeleccionarArchivo(string filtro)
        {
            var ofd = new OpenFileDialog { Filter = filtro };
            return ofd.ShowDialog() == DialogResult.OK ? ofd.FileName : null;
        }

        // =========================
        // NIVEL 2 — Conversión
        // =========================

        static void Nivel2()
        {
            Console.Clear();
            ConsoleUI.EncabezadoNivel(2, "Conversión", ConsoleColor.Magenta);

            if (datosCrudos == null || datosCrudos.Count == 0)
            {
                ConsoleUI.Error("Primero debes cargar un archivo (Nivel 1).");
                ConsoleUI.EsperarTecla();
                return;
            }

            try
            {
                ConsoleUI.Barra("Convirtiendo datos");
                datosConvertidos = conversion.Convertir(datosCrudos);

                if (datosConvertidos == null || datosConvertidos.Count == 0)
                {
                    ConsoleUI.Advertencia("Conversión realizada, pero no se obtuvieron datos.");
                    ConsoleUI.EsperarTecla();
                    return;
                }

                ConsoleUI.Exito("Conversión completada correctamente");
                ConsoleUI.Info($"Registros convertidos: {datosConvertidos.Count}");
                TablaConsola.Mostrar(datosConvertidos);
            }
            catch (Exception ex) { ConsoleUI.Error("Error en conversión: " + ex.Message); }

            ConsoleUI.EsperarTecla();
        }

        // =========================
        // NIVEL 3 — Base de datos
        // =========================

        static void Nivel3()
        {
            ConsoleUI.EncabezadoNivel(3, "Base de Datos", ConsoleColor.Green);

            if (datosConvertidos == null || datosConvertidos.Count == 0)
            {
                ConsoleUI.Error("Primero convierte los datos (Nivel 2).");
                ConsoleUI.EsperarTecla();
                return;
            }

            int bdOpcion = MenuOpciones.SeleccionarNumero(
                "Selecciona el motor de base de datos:",
                (ConsoleColor.Blue, "  1.  SQL Server"),
                (ConsoleColor.Yellow, "  2.  MariaDB"),
                (ConsoleColor.Cyan, "  3.  PostgreSQL")
            );

            if (bdOpcion == -1) { ConsoleUI.EsperarTecla(); return; }

            switch (bdOpcion)
            {
                case 1: db.TipoBD = "sqlserver"; db.ConnectionString = "Server=10.12.13.205,1433;Database=datafusion;User Id=sa;Password=1234;TrustServerCertificate=True;"; break;
                case 2: db.TipoBD = "mariadb"; db.ConnectionString = "Server=10.12.13.205;Port=3306;Database=datafusion;Uid=usuario;Pwd=1234;"; break;
                case 3: db.TipoBD = "postgresql"; db.ConnectionString = "Server=10.12.13.205;Port=5432;Database=datafusion;Username=usuario;Password=1234;"; break;
            }

            string resp = ConsoleUI.Leer("¿Deseas migrar los datos a la BD? (S/N)");
            if (resp?.ToUpper() == "S")
            {
                try
                {
                    // 🔥 ELIMINAR DUPLICADOS
                    var vistos = new HashSet<string>();
                    var datosSinDuplicados = new List<DataItem>();

                    foreach (var item in datosConvertidos)
                    {
                        string clave = "";

                        foreach (var kv in item.Campos)
                            clave += kv.Key + "=" + (kv.Value ?? "") + "|";

                        if (!vistos.Contains(clave))
                        {
                            vistos.Add(clave);
                            datosSinDuplicados.Add(item);
                        }
                    }

                    int eliminados = datosConvertidos.Count - datosSinDuplicados.Count;

                    datosConvertidos = datosSinDuplicados;

                    ConsoleUI.Info($"Duplicados eliminados: {eliminados}");
                    ConsoleUI.Info($"Registros finales: {datosConvertidos.Count}");

                    ConsoleUI.Info($"Registros a migrar: {datosConvertidos.Count}");
                    ConsoleUI.Barra("Migrando datos");

                    db.InsertarDatos(datosConvertidos);

                    ConsoleUI.Exito("Todos los datos fueron migrados correctamente.");
                }
                catch (Exception ex)
                {
                    ConsoleUI.Error("Error en base de datos: " + ex.Message);
                    ConsoleUI.EsperarTecla();
                    return;
                }
            }

            // =========================
            // 🔴 VALIDACIÓN AQUÍ
            // =========================
            try
            {
                ConsoleUI.Barra("Verificando datos en BD");

                var total = db.ObtenerDatos("SELECT COUNT(*) as total FROM registros");

                if (total != null && total.Count > 0 && total[0].Campos.ContainsKey("total"))
                {
                    int cantidad;
                    if (int.TryParse(total[0]["total"], out cantidad))
                    {
                        ConsoleUI.Exito($"Total de registros en BD: {cantidad}");
                    }
                    else
                    {
                        ConsoleUI.Error("No se pudo convertir el total a número.");
                    }
                }
                else
                {
                    ConsoleUI.Error("No se pudo obtener el total de registros.");
                }
            }
            catch (Exception ex)
            {
                ConsoleUI.Error("Error al verificar: " + ex.Message);
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\n  Presiona R para ver nuevos registros...");
            Console.ResetColor();

            if (Console.ReadKey(true).Key == ConsoleKey.R)
            {
                try
                {
                    var datosActuales = db.ObtenerDatos("SELECT * FROM registros");

                    if (datosActuales != null)
                    {
                        ConsoleUI.Info($"Total actual en BD: {datosActuales.Count}");
                        TablaConsola.Mostrar(datosActuales);
                    }
                    else
                    {
                        ConsoleUI.Error("No se pudieron obtener los datos.");
                    }
                }
                catch (Exception ex)
                {
                    ConsoleUI.Error("Error al refrescar: " + ex.Message);
                }
            }

            ConsoleUI.EsperarTecla();
        }

        // =========================
        // NIVEL 4 — Agrupación
        // =========================

        static void Nivel4()
        {
            ConsoleUI.EncabezadoNivel(4, "Agrupación", ConsoleColor.Yellow);

            if (datosConvertidos == null || datosConvertidos.Count == 0)
            {
                ConsoleUI.Error("No hay datos convertidos. Ejecuta el Nivel 2 primero.");
                ConsoleUI.EsperarTecla();
                return;
            }

            // 🔥 Obtener columnas SIN LINQ
            var columnas = new List<string>();
            foreach (var key in datosConvertidos[0].Campos.Keys)
                columnas.Add(key);

            int idx = MenuOpciones.SeleccionarCampo("Campos disponibles para agrupar:", columnas);
            if (idx == -1) { ConsoleUI.EsperarTecla(); return; }

            string campo = columnas[idx];
            ConsoleUI.Barra($"Agrupando por '{campo}'");

            // 🔥 AGRUPACIÓN MANUAL
            var conteo = new Dictionary<string, int>();

            foreach (var item in datosConvertidos)
            {
                string valor = "Sin valor";

                if (item.Campos.ContainsKey(campo))
                    valor = item.Campos[campo] ?? "Sin valor";

                if (!conteo.ContainsKey(valor))
                    conteo[valor] = 0;

                conteo[valor]++;
            }

            // 🔥 Convertir a lista manual
            var grupos = new List<(string Key, int Count)>();

            foreach (var kv in conteo)
                grupos.Add((kv.Key, kv.Value));

            // 🔥 QUICKSORT (DESCENDENTE POR COUNT)
            QuickSortGrupos(grupos, 0, grupos.Count - 1);

            ConsoleUI.Exito($"Agrupación por '{campo}' completada.");
            ConsoleUI.Info($"Grupos distintos: {grupos.Count}   |   Total registros: {datosConvertidos.Count}");

            // 🔥 Calcular ancho SIN LINQ
            int maxLen = campo.Length;

            foreach (var g in grupos)
                if (g.Key.Length > maxLen)
                    maxLen = g.Key.Length;

            int aw = Math.Max(maxLen + 2, 22);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"\n  ┌{new string('─', aw)}┬──────────┐");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  │ {campo.PadRight(aw - 2)} │ Cantidad │");

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  ├{new string('─', aw)}┼──────────┤");

            for (int i = 0; i < grupos.Count; i++)
            {
                Console.ForegroundColor = i % 2 == 0 ? ConsoleColor.White : ConsoleColor.Gray;

                string val = grupos[i].Key;
                if (val.Length > aw - 2)
                    val = val.Substring(0, aw - 5) + "...";

                Console.WriteLine($"  │ {val.PadRight(aw - 2)} │ {grupos[i].Count.ToString().PadRight(8)} │");
            }

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  └{new string('─', aw)}┴──────────┘");

            Console.ResetColor();
            ConsoleUI.EsperarTecla();
        
        }
        static void QuickSortGrupos(List<(string Key, int Count)> lista, int izquierda, int derecha)
        {
            if (izquierda >= derecha) return;

            int i = izquierda;
            int j = derecha;
            int pivote = lista[(izquierda + derecha) / 2].Count;

            while (i <= j)
            {
                while (lista[i].Count > pivote) i++; // 🔥 descendente
                while (lista[j].Count < pivote) j--;

                if (i <= j)
                {
                    var temp = lista[i];
                    lista[i] = lista[j];
                    lista[j] = temp;
                    i++;
                    j--;
                }
            }

            if (izquierda < j) QuickSortGrupos(lista, izquierda, j);
            if (i < derecha) QuickSortGrupos(lista, i, derecha);
        }
        // =========================
        // NIVEL 5 — Procesamiento
        // =========================

        static void Nivel5()
        {
            ConsoleUI.EncabezadoNivel(5, "Procesamiento", ConsoleColor.Red);

            if (datosConvertidos == null || datosConvertidos.Count == 0)
            {
                ConsoleUI.Error("Primero convierte datos (Nivel 2).");
                ConsoleUI.EsperarTecla();
                return;
            }

            var datos = datosConvertidos;
            var columnas = datos[0].Campos.Keys.ToList();

            // =========================
            // 🔵 ORDENAR (SIN LINQ)
            // =========================
            int idxOrden = MenuOpciones.SeleccionarCampo("Columnas disponibles — elige por cuál ordenar:", columnas);
            if (idxOrden == -1) { ConsoleUI.EsperarTecla(); return; }

            string colOrden = columnas[idxOrden];

            // 🔥 ORDENAMIENTO MANUAL (QUICKSORT)
            var ordenados = new List<DataItem>(datos);
            QuickSort(ordenados, 0, ordenados.Count - 1, colOrden);

            Console.WriteLine("\n  Tabla ordenada:\n");
            TablaConsola.Mostrar(ordenados);

            // =========================
            // 🔍 FILTRO MANUAL (SIN LINQ)
            // =========================
            string texto = ConsoleUI.Leer("Filtrar exacto (ENTER para omitir)")?.ToLower().Trim() ?? "";

            var filtrados = new List<DataItem>();

            if (string.IsNullOrEmpty(texto))
            {
                filtrados = ordenados;
            }
            else
            {
                foreach (var item in ordenados)
                {
                    bool encontrado = false;

                    // 🔍 Buscar exacto en todos los campos
                    foreach (var valor in item.Campos.Values)
                    {
                        if ((valor ?? "").ToLower() == texto)
                        {
                            encontrado = true;
                            break;
                        }
                    }

                    // 🔢 Índice
                    if (!encontrado && item.Indice.ToString() == texto)
                        encontrado = true;

                    // 👤 Nombre
                    if (!encontrado && item.Campos.ContainsKey("Nombre"))
                    {
                        if ((item["Nombre"] ?? "").ToLower() == texto)
                            encontrado = true;
                    }

                    if (encontrado)
                        filtrados.Add(item);
                }
            }

            ConsoleUI.Info($"Registros encontrados: {filtrados.Count}");

            // =========================
            // 📊 MOSTRAR RESULTADO FINAL
            // =========================
            Console.WriteLine("\n  Tabla final:\n");
            TablaConsola.Mostrar(filtrados);

            ConsoleUI.EsperarTecla();
        }
        static void QuickSort(List<DataItem> lista, int izquierda, int derecha, string campo)
        {
            if (izquierda >= derecha) return;

            int i = izquierda;
            int j = derecha;

            string pivote = ObtenerValor(lista[(izquierda + derecha) / 2], campo);

            while (i <= j)
            {
                while (string.Compare(ObtenerValor(lista[i], campo), pivote) < 0) i++;
                while (string.Compare(ObtenerValor(lista[j], campo), pivote) > 0) j--;

                if (i <= j)
                {
                    var temp = lista[i];
                    lista[i] = lista[j];
                    lista[j] = temp;
                    i++;
                    j--;
                }
            }

            if (izquierda < j) QuickSort(lista, izquierda, j, campo);
            if (i < derecha) QuickSort(lista, i, derecha, campo);
        }

        static string ObtenerValor(DataItem item, string campo)
        {
            return item.Campos.ContainsKey(campo) ? item[campo] ?? "" : "";
        }

        // =========================
        // NIVEL 6 — Visualización
        // =========================

        static void Nivel6()
        {
            ConsoleUI.EncabezadoNivel(6, "Visualización", ConsoleColor.DarkCyan);

            if (datosConvertidos == null || datosConvertidos.Count == 0)
            {
                ConsoleUI.Error("No hay datos. Ejecuta los niveles 1 y 2 primero.");
                ConsoleUI.EsperarTecla();
                return;
            }

            // 🔥 Obtener columnas SIN LINQ
            var columnas = new List<string>();

            if (datosConvertidos[0].Campos != null)
            {
                foreach (var key in datosConvertidos[0].Campos.Keys)
                    columnas.Add(key);
            }

            if (columnas.Count == 0)
            {
                ConsoleUI.Error("No hay columnas disponibles.");
                ConsoleUI.EsperarTecla();
                return;
            }

            int idxCampo = MenuOpciones.SeleccionarCampo("Campos disponibles:", columnas);
            if (idxCampo == -1) { ConsoleUI.EsperarTecla(); return; }

            string campo = columnas[idxCampo];

            int modo = MenuOpciones.SeleccionarNumero(
                "¿Cómo deseas visualizar?",
                (ConsoleColor.Cyan, "  1.  Tabla"),
                (ConsoleColor.Green, "  2.  Gráfica"),
                (ConsoleColor.Blue, "  3.  Ambas")
            );

            if (modo == -1) { ConsoleUI.EsperarTecla(); return; }

            // 🔥 Mostrar tabla
            if (modo == 1 || modo == 3)
            {
                Console.WriteLine("\n  Tabla de datos:\n");
                TablaConsola.Mostrar(datosConvertidos);
            }

            // 🔥 Mostrar gráfica
            if (modo == 2 || modo == 3)
            {
                Console.WriteLine("\n  Gráfica:\n");
                visual.GraficarBarras(datosConvertidos, campo);
            }

            ConsoleUI.Exito("Visualización completada.");
            ConsoleUI.EsperarTecla();
        }
    }
   }
