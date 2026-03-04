using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Situacion_real
{
    public partial class Form1 : Form
    {
        BindingList<Componente> inventario;

        public Form1()
        {
            InitializeComponent();
        }

        public class Componente
        {
            public string Nombre { get; set; }
            public string Categoria { get; set; }
            public int Stock { get; set; }
            public double Precio { get; set; }

            public double ValorTotal => Stock * Precio;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            inventario = new BindingList<Componente>
            {
                new Componente { Nombre = "Procesador Ryzen 5", Categoria = "CPU", Stock = 15, Precio = 3500 },
                new Componente { Nombre = "Tarjeta Madre B550", Categoria = "Motherboard", Stock = 10, Precio = 2200 },
                new Componente { Nombre = "Memoria RAM 16GB", Categoria = "RAM", Stock = 30, Precio = 900 },
                new Componente { Nombre = "Tarjeta de Video RTX 4060", Categoria = "GPU", Stock = 5, Precio = 6500 },
                new Componente { Nombre = "Fuente de Poder 650W", Categoria = "PSU", Stock = 12, Precio = 1200 }
            };
            dgvInventario.DataSource = inventario;
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            chartInventario.Series.Clear();
            chartInventario.Series.Add("Stock de Productos");
            chartInventario.Series["Stock de Productos"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

            foreach (var item in inventario)
            {
                chartInventario.Series["Stock de Productos"].Points.AddXY(item.Nombre, item.Stock);
            }
            var inventarioOrdenado = inventario.OrderByDescending(x => x.ValorTotal).ToList();

            rtbJerarquia.Clear();
            rtbJerarquia.SelectionFont = new Font("Arial", 12, FontStyle.Bold);
            rtbJerarquia.AppendText("JERARQUÍA DE IMPORTANCIA (Por valor en almacén)\n\n");

            for (int i = 0; i < inventarioOrdenado.Count; i++)
            {
                var item = inventarioOrdenado[i];

                if (i == 0)
                {
                    rtbJerarquia.SelectionColor = Color.Red;
                    rtbJerarquia.SelectionFont = new Font("Arial", 11, FontStyle.Bold);
                    rtbJerarquia.AppendText($"[CRÍTICO - MAYOR INVERSIÓN] 1. {item.Nombre} - Valor total: ${item.ValorTotal}\n");
                }
                else
                {
                    rtbJerarquia.SelectionColor = Color.Black;
                    rtbJerarquia.SelectionFont = new Font("Arial", 10, FontStyle.Regular);
                    rtbJerarquia.AppendText($"{i + 1}. {item.Nombre} - Valor total: ${item.ValorTotal}\n");
                }
            }
        }
    }
}