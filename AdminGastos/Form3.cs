using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace AdminGastos
{
    public partial class Form3 : Form
    {
        
        public Form3()
        {
            InitializeComponent();
            this.FormClosed += Form3_FormClosed;
        }
        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            CargarGastos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }

        private void Form3_Leave(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Close();
        }
        public void CargarGastos()
        {
            string connStr = "server=localhost;user=root;password=0981;database=admingastos;";
            string query = @"SELECT 
                                g.id_gastos,
                                g.descripcion_del_gasto, 
                                g.cantidad_gastada, 
                                t.tipo AS tipo_gasto, 
                                g.fecha_gasto
                             FROM gastos g
                             INNER JOIN tipoGastos t ON g.tipo_gasto = t.id_tipo;";

            DataTable dt = new DataTable();

            // 1. Obtener sumatoria de ingresos y gastos
            decimal totalIngresos = 0;
            decimal totalGastos = 0;
            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                // Sumar ingresos
                using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(cantidad_ingreso),0) FROM ingresos", conn))
                {
                    object result = cmd.ExecuteScalar();
                    totalIngresos = Convert.ToDecimal(result);
                }

                // Sumar gastos
                using (MySqlCommand cmd = new MySqlCommand("SELECT IFNULL(SUM(cantidad_gastada),0) FROM gastos", conn))
                {
                    object result = cmd.ExecuteScalar();
                    totalGastos = Convert.ToDecimal(result);
                }

                // Llenar DataTable con los gastos
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            // 2. Calcular saldo y mostrarlo
            decimal saldo = totalIngresos - totalGastos;
            lblsaldo.Text = $"{saldo:C2}";

            // 3. Limpiar filas y columnas previas
            tlpgastos.Controls.Clear();
            tlpgastos.RowStyles.Clear();
            tlpgastos.RowCount = 0;

            // 4. Encabezados (agrega "ID" al inicio)
            string[] headers = { "ID", "Descripción", "Cantidad", "Tipo", "Fecha" };
            tlpgastos.ColumnCount = headers.Length;

            // Ajustar altura inicial para encabezado
            tlpgastos.Height = 55;

            for (int i = 0; i < headers.Length; i++)
            {
                var lbl = new Label
                {
                    Text = headers[i],
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Fill
                };
                tlpgastos.Controls.Add(lbl, i, 0);
            }
            tlpgastos.RowCount++;
            tlpgastos.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

            // 5. Agregar filas de datos y aumentar altura
            for (int r = 0; r < dt.Rows.Count; r++)
            {
                tlpgastos.RowCount++;
                tlpgastos.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
                for (int c = 0; c < headers.Length; c++)
                {
                    var lbl = new Label
                    {
                        Text = dt.Rows[r][c].ToString(),
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Fill,
                        AutoSize = false
                    };
                    tlpgastos.Controls.Add(lbl, c, r + 1);
                }
                tlpgastos.Height += 55; // Aumenta la altura por cada fila
            }
        }

        private void tlpgastos_Paint(object sender, PaintEventArgs e)
        {
            // No poner lógica aquí
        }
    }
}
