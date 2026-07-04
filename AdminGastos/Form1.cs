using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient; // Asegúrate de tener instalada la librería MySql.Data
namespace AdminGastos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            mesG.SelectedIndexChanged += mesG_SelectedIndexChanged;
            añoG.SelectedIndexChanged += añoG_SelectedIndexChanged;

            // Eventos para ingresos
            mesI.SelectedIndexChanged += mesI_SelectedIndexChanged;
            añoI.SelectedIndexChanged += añoI_SelectedIndexChanged;
            this.FormClosed += Form1_FormClosed;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tipo_gastos.Items.AddRange(new string[]
            {
                "Comida",
                "Transporte",
                "Higiene",
                "Recreativo",
                "Vivienda",
                "Salud",
                "Educación",
                "Servicios",
                "Ropa",
                "Tecnología",
                "Mascotas",
                "Viajes",
                "Impuestos",
                "Seguros",
                "Ahorro",
                "Donaciones",
                "Deudas",
                "Entretenimiento",
                "Mantenimiento",
                "Otros"
            });
            for (int year = DateTime.Now.Year; year >= 1500; year--)
            {
                añoG.Items.Add(year.ToString());
            }
            mesG.Items.AddRange(new string[]
            {
                "Enero",
                "Febrero",
                "Marzo",
                "Abril",
                "Mayo",
                "Junio",
                "Julio",
                "Agosto",
                "Septiembre",
                "Octubre",
                "Noviembre",
                "Diciembre"
            });
            tipo_ingreso.Items.AddRange(new string[]
            {
                "Sueldo",
                "Honorarios",
                "Negocio propio",
                "Inversiones",
                "Alquileres",
                "Pensiones",
                "Becas",
                "Premios",
                "Venta de bienes",
                "Regalos",
                "Intereses bancarios",
                "Dividendos",
                "Subsidios",
                "Bonos",
                "Comisiones",
                "Reembolsos",
                "Herencias",
                "Lotería",
                "Otros"
            });
            for (int year = DateTime.Now.Year; year >= 1500; year--)
            {
                añoI.Items.Add(year.ToString());
            }

            // Meses para mesI
            mesI.Items.AddRange(new string[]
            {
                "Enero",
                "Febrero",
                "Marzo",
                "Abril",
                "Mayo",
                "Junio",
                "Julio",
                "Agosto",
                "Septiembre",
                "Octubre",
                "Noviembre",
                "Diciembre"
            });

        }
        private void mesG_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarDias();
        }

        private void añoG_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarDias();
        }

        private void ActualizarDias()
        {
            if (mesG.SelectedIndex == -1 || añoG.SelectedIndex == -1)
                return;

            int mes = mesG.SelectedIndex + 1;
            int año = int.Parse(añoG.SelectedItem.ToString());
            int dias = DateTime.DaysInMonth(año, mes);

            diaG.Items.Clear();
            for (int d = 1; d <= dias; d++)
            {
                diaG.Items.Add(d.ToString());
            }
        }
        private void mesI_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarDiasIngreso();
        }

        private void añoI_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarDiasIngreso();
        }

        private void ActualizarDiasIngreso()
        {
            if (mesI.SelectedIndex == -1 || añoI.SelectedIndex == -1)
                return;

            int mes = mesI.SelectedIndex + 1;
            int año = int.Parse(añoI.SelectedItem.ToString());
            int dias = DateTime.DaysInMonth(año, mes);

            diaI.Items.Clear();
            for (int d = 1; d <= dias; d++)
            {
                diaI.Items.Add(d.ToString());
            }
        }

        private void btnguardarG_Click(object sender, EventArgs e)
        {
            
        }

        private void btnguardarG_Click_1(object sender, EventArgs e)
        {
            // 1. Obtener los valores de los controles
            string descripcion = txtdescripcionG.Text.Trim();
            int tipoGasto = tipo_gastos.SelectedIndex + 1; // 1 a 20
            decimal cantidad;
            if (!decimal.TryParse(txtcantidad.Text, out cantidad))
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }
            if (añoG.SelectedItem == null || mesG.SelectedItem == null || diaG.SelectedItem == null)
            {
                MessageBox.Show("Selecciona año, mes y día.");
                return;
            }
            string fecha = $"{añoG.SelectedItem}-{(mesG.SelectedIndex + 1).ToString("D2")}-{diaG.SelectedItem.ToString().PadLeft(2, '0')}";

            // 2. Conexión y comando SQL
            string connStr = "server=localhost;user=root;password=0981;database=admingastos;";
            string query = @"INSERT INTO gastos (descripcion_del_gasto, cantidad_gastada, tipo_gasto, fecha_gasto)
                             VALUES (@desc, @cant, @tipo, @fecha)";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@desc", descripcion);
                cmd.Parameters.AddWithValue("@cant", cantidad);
                cmd.Parameters.AddWithValue("@tipo", tipoGasto);
                cmd.Parameters.AddWithValue("@fecha", fecha);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Gasto guardado correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message);
                }
            }
        }

        private void btnguardarI_Click(object sender, EventArgs e)
        {
            // 1. Obtener los valores de los controles
            string descripcion = txtdescripcionI.Text.Trim();
            int tipoIngreso = tipo_ingreso.SelectedIndex + 1; // 1 a 19 (según tus opciones)
            decimal cantidad;
            if (!decimal.TryParse(txtcantidadI.Text, out cantidad))
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }
            if (añoI.SelectedItem == null || mesI.SelectedItem == null || diaI.SelectedItem == null)
            {
                MessageBox.Show("Selecciona año, mes y día.");
                return;
            }
            string fecha = $"{añoI.SelectedItem}-{(mesI.SelectedIndex + 1).ToString("D2")}-{diaI.SelectedItem.ToString().PadLeft(2, '0')}";

            // 2. Conexión y comando SQL
            string connStr = "server=localhost;user=root;password=0981;database=admingastos;";
            string query = @"INSERT INTO ingresos (descripcion_del_ingreso, cantidad_ingreso, tipo_ingreso, fecha_ingreso)
                             VALUES (@desc, @cant, @tipo, @fecha)";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@desc", descripcion);
                cmd.Parameters.AddWithValue("@cant", cantidad);
                cmd.Parameters.AddWithValue("@tipo", tipoIngreso);
                cmd.Parameters.AddWithValue("@fecha", fecha);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Ingreso guardado correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar: " + ex.Message);
                }
            }
        }

        private void Form1_Leave(object sender, EventArgs e)
        {
            
            
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            this.Hide();
            form2.Show();
        }

        private void diaG_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
