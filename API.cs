using Newtonsoft.Json;
using PracticaDataFusionn;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;


namespace PracticaDataFusionn
{
    internal class API
    {
        public async Task<List<DataItem>> LeerAPI()
        {
            var lista = new List<DataItem>();

            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(10);

                var response = await client
                    .GetStringAsync("https://jsonplaceholder.typicode.com/users")
                    .ConfigureAwait(false); // 👈 importante

                var personas = JsonConvert.DeserializeObject<List<Persona>>(response);

                foreach (var p in personas)
                {
                    lista.Add(new DataItem
                    {
                        Id = p.id + 1000,
                        Nombre = p.name,
                        Categoria = p.username,
                        Valor = 1
                    });
                }
            }

            return lista;
        }
    }
    }
