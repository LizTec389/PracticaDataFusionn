using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ClosedXML.Excel;


namespace PracticaDataFusionn
{
    public partial class Form1 : Form
    { //  Lista global
        List<DataItem> datos = new List<DataItem>();
        Dictionary<string, List<DataItem>> datosPorFuente = new Dictionary<string, List<DataItem>>();
        List<DataItem> datosFiltrados = new List<DataItem>();
        public Form1()
        {
            InitializeComponent();

            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.ReadOnly = true;
            dgvDatos.AllowUserToAddRows = false;
        }

        // ================= MODELO =================
        public class DataItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Categoria { get; set; }
            public double Valor { get; set; }
        }

        // ================= MOSTRAR GRID =================
        void MostrarGrid()
        {
            dgvDatos.DataSource = null;
            dgvDatos.DataSource = datos;
        }

        // ================= CSV =================
        List<DataItem> LeerCSV(string ruta)
        {
            var lista = new List<DataItem>();
            var lineas = File.ReadAllLines(ruta);

            for (int i = 1; i < lineas.Length; i++)
            {
                var linea = lineas[i];

                // Evitar problemas con nombres
                var col = linea.Split(',');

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

        // ================= JSON =================
        List<DataItem> LeerJSON(string ruta)
        {
            var lista = new List<DataItem>();

            if (!File.Exists(ruta))
                return lista;

            var json = File.ReadAllText(ruta);
            dynamic datosJson = JsonConvert.DeserializeObject(json);

            foreach (var item in datosJson)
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

        // ================= API =================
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

        // ================= SQL =================
        List<DataItem> LeerSQL()
        {
            var lista = new List<DataItem>();

            string conexion = "Server=LIZETH;Database=DataFusionDB;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string query = "SELECT * FROM Productos";
                SqlCommand cmd = new SqlCommand(query, conn);

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new DataItem
                    {
                        Id = (int)reader["Id"] + 2000,
                        Nombre = reader["Nombre"].ToString(),
                        Categoria = reader["Categoria"].ToString(),
                        Valor = Convert.ToDouble(reader["Precio"])
                    });
                }
            }

            return lista;
        }

        // ================= AGRUPAR =================
        Dictionary<string, List<DataItem>> Agrupar()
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

        private void Form1_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen; // centrado
            this.Size = new Size(1100, 650); // tamaño más grande (ajústalo si quieres)
            this.FormBorderStyle = FormBorderStyle.FixedSingle; // opcional (evita redimensionar)
            this.MaximizeBox = false; // opcional (quita botón maximizar)            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "DATA FUSION ARENA";

            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDatos.RowHeadersVisible = false;
            dgvDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDatos.MultiSelect = false;

            dgvDatos.EnableHeadersVisualStyles = false;
            dgvDatos.ColumnHeadersDefaultCellStyle.BackColor = Color.MediumPurple;
            dgvDatos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvDatos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            dgvDatos.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvDatos.AlternatingRowsDefaultCellStyle.BackColor = Color.Lavender;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1200, 700);

            AjustarLayout();
        }

        private void btnCSV_Click(object sender, EventArgs e)
        {
          
            string ruta = Application.StartupPath + @"\archivo.csv";

            if (!File.Exists(ruta))
            {
                MessageBox.Show("No se encontró el archivo CSV");
                return;
            }

            var csv = LeerCSV(ruta);
            datos.AddRange(csv);
            MostrarGrid();
            Log("Datos CSV cargados");
            MostrarTotal();
        }

        private void btnJSON_Click(object sender, EventArgs e)
        {
          
            var json = LeerJSON("usuarios.json");
            datos.AddRange(json);
            MostrarGrid();
            Log("Datos JSON cargados");
            MostrarTotal();
        }

        private async void btnAPI_Click(object sender, EventArgs e)
        {
          
            try
            {
                btnAPI.Enabled = false; 

                var api = await LeerAPI();
                datos.AddRange(api);
                MostrarGrid();
                Log("Datos API cargados");
                MostrarTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                btnAPI.Enabled = true;
            }
        }

        private void btnSQL_Click(object sender, EventArgs e)
        {
          
            var sql = LeerSQL();
            datos.AddRange(sql);
            MostrarGrid();
            Log("Datos SQL cargados");
            MostrarTotal();
        }

        private void chartDatos_Click(object sender, EventArgs e)
        {
            var serie = new Series();
            serie.ChartType = SeriesChartType.Column;

            var agrupados = Agrupar();

            foreach (var grupo in agrupados)
            {
                serie.Points.AddXY(grupo.Key, grupo.Value.Count);
            }

            chartDatos.Series.Add(serie);
        }

        private void btnGrafica_Click(object sender, EventArgs e)
        {
            chartDatos.Series.Clear();
            chartDatos.Titles.Clear();

            if (datos.Count == 0)
            {
                MessageBox.Show("No hay datos para graficar");
                return;
            }

            datosFiltrados = datos.ToList();

            var serie = new Series
            {
                Name = "Cantidad",
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Color.MediumPurple
            };

            var agrupados = new Dictionary<string, int>();

            foreach (var item in datos)
            {
                if (!agrupados.ContainsKey(item.Categoria))
                    agrupados[item.Categoria] = 0;

                agrupados[item.Categoria]++;
            }

            foreach (var grupo in agrupados)
            {
                serie.Points.AddXY(grupo.Key, grupo.Value);
            }

            chartDatos.Series.Add(serie);

            chartDatos.ChartAreas[0].AxisX.Title = "Categoría";
            chartDatos.ChartAreas[0].AxisY.Title = "Cantidad";

            chartDatos.Titles.Add("Distribución de Datos por Categoría");

            Log("Gráfica generada");
        }

        private void txtLog_TextChanged(object sender, EventArgs e)
        {
        }

        void Log(string mensaje)
        {
            txtLog.AppendText("• " + mensaje + Environment.NewLine);
        }

        private void dgvDatos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        void AjustarLayout()
        {
            int margen = 10;

            // DATA GRID (izquierda)
            dgvDatos.Location = new Point(margen, margen);
            dgvDatos.Size = new Size(400, this.ClientSize.Height - 2 * margen);

            // BOTONES (alineados horizontal)
            int btnWidth = 90;
            int btnHeight = 40;
            int startX = dgvDatos.Right + 20;
            int startY = margen;

            btnJSON.Location = new Point(startX + 100, startY);
            btnCSV.Location = new Point(startX, startY);
            btnAPI.Location = new Point(startX + 200, startY);
            btnSQL.Location = new Point(startX + 300, startY);

            // LOG
            txtLog.Location = new Point(startX, startY + 60);
            txtLog.Size = new Size(this.ClientSize.Width - startX - margen, 120);

            // BOTÓN GRAFICA
            btnGrafica.Location = new Point(startX, txtLog.Bottom + 10);

            // Botón exportar (a la derecha de gráfica)
            btnExportar.Location = new Point(btnGrafica.Right + 10, txtLog.Bottom + 10);

            // GRÁFICA
            chartDatos.Location = new Point(startX, btnGrafica.Bottom + 10);
            chartDatos.Size = new Size(
                this.ClientSize.Width - startX - margen,
                this.ClientSize.Height - chartDatos.Top - margen
            );
        }
        void MostrarTotal()
        {
            int total = datos.Count;

            Log("Total general de registros: " + total);
        }


private void btnExportar_Click(object sender, EventArgs e)
    {
        try
        {
            if (datosFiltrados == null || datosFiltrados.Count == 0)
            {
                MessageBox.Show("Primero genera la gráfica o aplica filtro");
                return;
            }

            SaveFileDialog saveFile = new SaveFileDialog();
            saveFile.Filter = "Excel (*.xlsx)|*.xlsx";
            saveFile.Title = "Guardar archivo Excel";
            saveFile.FileName = "datos.xlsx";

            if (saveFile.ShowDialog() == DialogResult.OK)
            {
                var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Datos");

                // Encabezados
                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "Nombre";
                ws.Cell(1, 3).Value = "Categoria";
                ws.Cell(1, 4).Value = "Valor";

                // SOLO datos filtrados (los de la gráfica)
                for (int i = 0; i < datosFiltrados.Count; i++)
                {
                    ws.Cell(i + 2, 1).Value = datosFiltrados[i].Id;
                    ws.Cell(i + 2, 2).Value = datosFiltrados[i].Nombre;
                    ws.Cell(i + 2, 3).Value = datosFiltrados[i].Categoria;
                    ws.Cell(i + 2, 4).Value = datosFiltrados[i].Valor;
                }

                wb.SaveAs(saveFile.FileName);

                Log("Datos exportados a Excel");
                Log("Ruta: " + saveFile.FileName);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }
}
}
