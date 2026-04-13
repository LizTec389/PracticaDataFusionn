namespace PracticaDataFusionn
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.dgvDatos = new System.Windows.Forms.DataGridView();
            this.btnCSV = new System.Windows.Forms.Button();
            this.btnSQL = new System.Windows.Forms.Button();
            this.btnJSON = new System.Windows.Forms.Button();
            this.chartDatos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnAPI = new System.Windows.Forms.Button();
            this.btnGrafica = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.btnExportar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDatos
            // 
            this.dgvDatos.BackgroundColor = System.Drawing.Color.Thistle;
            this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDatos.Location = new System.Drawing.Point(2, 2);
            this.dgvDatos.Name = "dgvDatos";
            this.dgvDatos.Size = new System.Drawing.Size(349, 450);
            this.dgvDatos.TabIndex = 0;
            this.dgvDatos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDatos_CellContentClick);
            // 
            // btnCSV
            // 
            this.btnCSV.BackColor = System.Drawing.Color.BlueViolet;
            this.btnCSV.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCSV.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnCSV.Location = new System.Drawing.Point(485, 12);
            this.btnCSV.Name = "btnCSV";
            this.btnCSV.Size = new System.Drawing.Size(83, 43);
            this.btnCSV.TabIndex = 2;
            this.btnCSV.Text = "CSV";
            this.btnCSV.UseVisualStyleBackColor = false;
            this.btnCSV.Click += new System.EventHandler(this.btnCSV_Click);
            // 
            // btnSQL
            // 
            this.btnSQL.BackColor = System.Drawing.Color.BlueViolet;
            this.btnSQL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSQL.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSQL.Location = new System.Drawing.Point(703, 12);
            this.btnSQL.Name = "btnSQL";
            this.btnSQL.Size = new System.Drawing.Size(85, 43);
            this.btnSQL.TabIndex = 4;
            this.btnSQL.Text = "SQL";
            this.btnSQL.UseVisualStyleBackColor = false;
            this.btnSQL.Click += new System.EventHandler(this.btnSQL_Click);
            // 
            // btnJSON
            // 
            this.btnJSON.BackColor = System.Drawing.Color.BlueViolet;
            this.btnJSON.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJSON.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnJSON.Location = new System.Drawing.Point(373, 12);
            this.btnJSON.Name = "btnJSON";
            this.btnJSON.Size = new System.Drawing.Size(85, 43);
            this.btnJSON.TabIndex = 3;
            this.btnJSON.Text = "JSON";
            this.btnJSON.UseVisualStyleBackColor = false;
            this.btnJSON.Click += new System.EventHandler(this.btnJSON_Click);
            // 
            // chartDatos
            // 
            this.chartDatos.BackColor = System.Drawing.Color.Plum;
            this.chartDatos.BorderlineColor = System.Drawing.Color.Plum;
            chartArea2.Name = "ChartArea1";
            this.chartDatos.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartDatos.Legends.Add(legend2);
            this.chartDatos.Location = new System.Drawing.Point(320, 231);
            this.chartDatos.Name = "chartDatos";
            this.chartDatos.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Berry;
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartDatos.Series.Add(series2);
            this.chartDatos.Size = new System.Drawing.Size(523, 246);
            this.chartDatos.TabIndex = 1;
            this.chartDatos.Text = "chart1";
            this.chartDatos.Click += new System.EventHandler(this.chartDatos_Click);
            // 
            // btnAPI
            // 
            this.btnAPI.BackColor = System.Drawing.Color.BlueViolet;
            this.btnAPI.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAPI.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnAPI.Location = new System.Drawing.Point(595, 12);
            this.btnAPI.Name = "btnAPI";
            this.btnAPI.Size = new System.Drawing.Size(83, 43);
            this.btnAPI.TabIndex = 5;
            this.btnAPI.Text = "API";
            this.btnAPI.UseVisualStyleBackColor = false;
            this.btnAPI.Click += new System.EventHandler(this.btnAPI_Click);
            // 
            // btnGrafica
            // 
            this.btnGrafica.BackColor = System.Drawing.Color.BlueViolet;
            this.btnGrafica.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnGrafica.Location = new System.Drawing.Point(608, 215);
            this.btnGrafica.Name = "btnGrafica";
            this.btnGrafica.Size = new System.Drawing.Size(99, 23);
            this.btnGrafica.TabIndex = 6;
            this.btnGrafica.Text = "Grafica";
            this.btnGrafica.UseVisualStyleBackColor = false;
            this.btnGrafica.Click += new System.EventHandler(this.btnGrafica_Click);
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(357, 61);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(456, 148);
            this.txtLog.TabIndex = 7;
            this.txtLog.TextChanged += new System.EventHandler(this.txtLog_TextChanged);
            // 
            // btnExportar
            // 
            this.btnExportar.BackColor = System.Drawing.Color.BlueViolet;
            this.btnExportar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportar.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnExportar.Location = new System.Drawing.Point(357, 202);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(75, 23);
            this.btnExportar.TabIndex = 8;
            this.btnExportar.Text = "Exportar";
            this.btnExportar.UseVisualStyleBackColor = false;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Thistle;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnGrafica);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnJSON);
            this.Controls.Add(this.dgvDatos);
            this.Controls.Add(this.chartDatos);
            this.Controls.Add(this.btnAPI);
            this.Controls.Add(this.btnCSV);
            this.Controls.Add(this.btnSQL);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDatos;
        private System.Windows.Forms.Button btnCSV;
        private System.Windows.Forms.Button btnSQL;
        private System.Windows.Forms.Button btnJSON;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDatos;
        private System.Windows.Forms.Button btnAPI;
        private System.Windows.Forms.Button btnGrafica;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Button btnExportar;
    }
}

