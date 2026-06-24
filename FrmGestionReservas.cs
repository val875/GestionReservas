using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestauranteReservas
{
    public partial class FrmGestionReservas : Form
    {
        string connectionString = "Server=MAGO2007;Database=dboRestaurantes;Integrated Security=True;";

        public FrmGestionReservas()
    {
        InitializeComponent();
    }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                foreach (DataGridViewRow row in dtgReservas.Rows)
                {
                    if (row.IsNewRow) continue;

                    int id = Convert.ToInt32(row.Cells["id"].Value);
                    string restaurante = row.Cells["strRestaurantes"].Value.ToString();
                    string nombre = row.Cells["strNombre"].Value.ToString();
                    DateTime fecha = Convert.ToDateTime(row.Cells["dtFecha"].Value);
                    int personas = Convert.ToInt32(row.Cells["intPersonas"].Value);
                    string preferencias = row.Cells["strPreferencias"].Value.ToString();

                    string query = "UPDATE Reserva SET strRestaurantes = @Restaurantes, strNombre = @Nombre, dtFecha = @Fecha, intPersonas = @Personas, strPreferencias = @Preferencias WHERE id = @id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.Parameters.AddWithValue("@Restaurantes", restaurante);
                        command.Parameters.AddWithValue("@Nombre", nombre);
                        command.Parameters.AddWithValue("@Fecha", fecha);
                        command.Parameters.AddWithValue("@Personas", personas);
                        command.Parameters.AddWithValue("@Preferencias", preferencias);

                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                    }
                }
            }
        }

        private void btnCargar_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Reserva";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);
                dtgReservas.DataSource = dataTable;
            }
        }

        private void btnBorrar_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dtgReservas.SelectedRows)
            {
                int id = Convert.ToInt32(row.Cells["id"].Value);
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Reserva WHERE id = @id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                dtgReservas.Rows.RemoveAt(row.Index);
            }
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            dtgReservas.BeginEdit(true);
        }
    }
}
