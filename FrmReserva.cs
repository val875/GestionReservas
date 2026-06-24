using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestauranteReservas
{
    public partial class FrmReserva : Form
    {
        string connectionString = "Server=MAGO2007;Database=dboRestaurantes;Integrated Security=True;";

        public FrmReserva()
        {
            InitializeComponent();
        }


        private void btnReservar_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Reserva (strRestaurantes, strNombre, dtFecha, intPersonas, strPreferencias) VALUES (@Restaurantes, @Nombre, @Fecha, @Personas, @Preferencias)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Restaurantes", txtRestaurante.Text);
                    command.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                    command.Parameters.AddWithValue("@Fecha", dtpFechaYHora.Value);
                    command.Parameters.AddWithValue("@Personas", nudPersonas.Value);
                    command.Parameters.AddWithValue("@Preferencias", txtPreferencias.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Reserva realizada con éxito.");
                }
            }
        }
    }
}
