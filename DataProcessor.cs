using PracticaDataFusionn;
using System.Collections.Generic;

public class DataProcessor
{
    public static Dictionary<string, List<DataItem>> Agrupar(List<DataItem> datos)
    {
        var dict = new Dictionary<string, List<DataItem>>();

        foreach (var item in datos)
        {
            if (!dict.ContainsKey(item.Categoria))
            {
                dict[item.Categoria] = new List<DataItem>();
            }

            dict[item.Categoria].Add(item);
        }

        return dict;
    }
}