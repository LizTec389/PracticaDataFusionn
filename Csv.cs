using PracticaDataFusionn;
using System;
using System.Collections.Generic;
using System.IO;

public class Csv
{
    public static List<DataItem> LeerCSV(string ruta)
    {
        var lista = new List<DataItem>();

        if (!File.Exists(ruta))
            return lista;

        var lineas = File.ReadAllLines(ruta);

        for (int i = 1; i < lineas.Length; i++)
        {
            var col = lineas[i].Split(',');

            if (col.Length < 6)
                continue;

            double edad = 0;
            double.TryParse(col[5], out edad);

            lista.Add(new DataItem
            {
                Id = i + 100,
                Nombre = col[3],
                Categoria = "Clase " + col[2],
                Valor = edad
            });
        }

        return lista;
    }
}