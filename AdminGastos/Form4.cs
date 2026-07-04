using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace AdminGastos
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.FormClosed += Form4_FormClosed;
        }
        private void Form4_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user=root;password=0981;database=admingastos;";
            string query = @"SELECT 
                                i.id_ingresos,
                                i.descripcion_del_ingreso, 
                                i.cantidad_ingreso, 
                                t.tipo AS tipo_ingreso, 
                                i.fecha_ingreso
                             FROM ingresos i
                             INNER JOIN tipo_ingresos t ON i.tipo_ingreso = t.id_tipo_ingreso;";

            DataTable dt = new DataTable();
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                // Llenar DataTable con los ingresos
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }

                // 1. Obtener sumatoria de ingresos
                decimal totalIngresos = 0;
                using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(cantidad_ingreso),0) FROM ingresos", conn))
                {
                    object result = cmd.ExecuteScalar();
                    totalIngresos = Convert.ToDecimal(result);
                }

                // 2. Obtener sumatoria de gastos
                decimal totalGastos = 0;
                using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(cantidad_gastada),0) FROM gastos", conn))
                {
                    object result = cmd.ExecuteScalar();
                    totalGastos = Convert.ToDecimal(result);
                }

                
                // 3. Calcular saldo y mostrarlo
                decimal saldo = totalIngresos - totalGastos;
                lblsaldo.Text = $"{saldo:C2}";
            }

            // Limpiar filas y columnas previas
            tlpingresos.Controls.Clear();
            tlpingresos.RowStyles.Clear();
            tlpingresos.RowCount = 0;

            // Encabezados (agrega "ID" al inicio)
            string[] headers = { "ID", "Descripción", "Cantidad", "Tipo", "Fecha" };
            tlpingresos.ColumnCount = headers.Length;
            tlpingresos.Height += 55;
            for (int i = 0; i < headers.Length; i++)
            {
                var lbl = new Label
                {
                    Text = headers[i],
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill
                };
                tlpingresos.Controls.Add(lbl, i, 0);
            }
            tlpingresos.RowCount++;
            tlpingresos.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

            // Agregar filas de datos
            for (int r = 0; r < dt.Rows.Count; r++)
            {
                tlpingresos.RowCount++;
                tlpingresos.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
                for (int c = 0; c < headers.Length; c++)
                {
                    var lbl = new Label
                    {
                        Text = dt.Rows[r][c].ToString(),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Fill,
                        AutoSize = false
                    };
                    tlpingresos.Controls.Add(lbl, c, r + 1);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form4_Leave(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Close();
        }
    }
}
