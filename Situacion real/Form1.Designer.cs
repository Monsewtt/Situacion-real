namespace Situacion_real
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
            this.dgvInventario = new System.Windows.Forms.DataGridView();
            this.chartInventario = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.rtbJerarquia = new System.Windows.Forms.RichTextBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartInventario)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvInventario
            // 
            this.dgvInventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventario.Location = new System.Drawing.Point(20, 28);
            this.dgvInventario.Name = "dgvInventario";
            this.dgvInventario.RowHeadersWidth = 51;
            this.dgvInventario.RowTemplate.Height = 24;
            this.dgvInventario.Size = new System.Drawing.Size(349, 176);
            this.dgvInventario.TabIndex = 0;
            // 
            // chartInventario
            // 
            chartArea2.Name = "ChartArea1";
            this.chartInventario.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartInventario.Legends.Add(legend2);
            this.chartInventario.Location = new System.Drawing.Point(418, 28);
            this.chartInventario.Name = "chartInventario";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartInventario.Series.Add(series2);
            this.chartInventario.Size = new System.Drawing.Size(332, 306);
            this.chartInventario.TabIndex = 1;
            this.chartInventario.Text = "chart1";
            // 
            // rtbJerarquia
            // 
            this.rtbJerarquia.Location = new System.Drawing.Point(20, 218);
            this.rtbJerarquia.Name = "rtbJerarquia";
            this.rtbJerarquia.Size = new System.Drawing.Size(349, 189);
            this.rtbJerarquia.TabIndex = 2;
            this.rtbJerarquia.Text = "";
            // 
            // btnGenerar
            // 
            this.btnGenerar.Location = new System.Drawing.Point(523, 393);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(123, 45);
            this.btnGenerar.TabIndex = 3;
            this.btnGenerar.Text = "Generar Reportes";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.rtbJerarquia);
            this.Controls.Add(this.chartInventario);
            this.Controls.Add(this.dgvInventario);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventario)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartInventario)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvInventario;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartInventario;
        private System.Windows.Forms.RichTextBox rtbJerarquia;
        private System.Windows.Forms.Button btnGenerar;
    }
}

