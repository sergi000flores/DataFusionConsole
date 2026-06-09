using System.Collections.Generic;

namespace DataFusionConsole
{
    public class Procesamiento
    {
        // =========================
        // 🔵 CREAR ÍNDICE
        // =========================
        public Dictionary<string, List<DataItem>> CrearIndice(List<DataItem> datos)
        {
            var indice = new Dictionary<string, List<DataItem>>();

            foreach (var item in datos)
            {
                foreach (var valor in item.Campos.Values)
                {
                    string limpio = (valor ?? "").ToLower().Trim();

                    if (!indice.ContainsKey(limpio))
                        indice[limpio] = new List<DataItem>();

                    indice[limpio].Add(item);
                }

                // 🔢 índice automático
                string indiceStr = item.Indice.ToString();

                if (!indice.ContainsKey(indiceStr))
                    indice[indiceStr] = new List<DataItem>();

                indice[indiceStr].Add(item);
            }

            return indice;
        }

        // =========================
        // 🔴 BUSCAR EXACTO
        // =========================
        public List<DataItem> Buscar(string texto, Dictionary<string, List<DataItem>> indice)
        {
            texto = texto.ToLower().Trim();

            if (indice.ContainsKey(texto))
                return indice[texto];

            return new List<DataItem>();
        }

        // =========================
        // 🟢 ORDENAR (QUICKSORT)
        // =========================
        public List<DataItem> Ordenar(List<DataItem> lista, string campo)
        {
            var copia = new List<DataItem>(lista);

            QuickSort(copia, 0, copia.Count - 1, campo);

            return copia;
        }

        // =========================
        // 🔥 QUICKSORT
        // =========================
        private void QuickSort(List<DataItem> lista, int izquierda, int derecha, string campo)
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

        // =========================
        // 🔍 OBTENER VALOR
        // =========================
        private string ObtenerValor(DataItem item, string campo)
        {
            return item.Campos.ContainsKey(campo) ? item[campo] ?? "" : "";
        }
    }
}