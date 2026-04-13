using Newtonsoft.Json;
using PracticaDataFusionn;
using System.Collections.Generic;
using System.IO;

namespace PracticaDataFusionn
{
    internal class Json
    {
        public static List<DataItem> LeerJSON(string ruta)
        {
            var lista = new List<DataItem>();

            if (!File.Exists(ruta))
                return lista;

            var json = File.ReadAllText(ruta);
            dynamic datos = JsonConvert.DeserializeObject(json);

            foreach (var item in datos)
            {
                lista.Add(new DataItem
                {
                    Id = item.id,
                    Nombre = item.name,
                    Categoria = item.company.name,
                    Valor = 1
                });
            }

            return lista;
        }
    }
}
