using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestauranteReservas
{
    public partial class FrmCalificaciones : Form
    {
        string connectionString = "Server=MAGO2007;Database=dboRestaurantes;Integrated Security=True;";

        public FrmCalificaciones()
        {
            InitializeComponent();
            LoadRestaurantes();
        }

        private void LoadRestaurantes()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT strRestaurantes FROM Reserva";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                cboRestaurantes.DisplayMember = "strRestaurantes";
                cboRestaurantes.DataSource = dataTable;
            }
        }


        private void btnEnviar_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                if (nudPuntuacion.Value>10) 
                {
                    MessageBox.Show("Digite un numero menor o igual que 10");
                }

                else
                {
                    string query = "INSERT INTO Calificaciones (strRestaurante, intPuntuacion, strComentario) VALUES (@Restaurante, @Puntuacion, @Comentario)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Restaurante", cboRestaurantes.Text);
                        command.Parameters.AddWithValue("@Puntuacion", nudPuntuacion.Value);
                        command.Parameters.AddWithValue("@Comentario", txtComentario.Text);

                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();

                        MessageBox.Show("Calificación enviada con éxito.");
                    }
                }
            }
        }
    }
}
