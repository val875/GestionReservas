using PROYECTO_FINAL_TOTAL;
using RestauranteReservas;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PROYECTO_FINAL_TOTAL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string connectionString = "Server=MAGO2007;Database=dboRestaurantes;Integrated Security=True;";

        private void ReservaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmReserva frmReserva = new FrmReserva();
            frmReserva.MdiParent = this;
            frmReserva.Show();
            
        }

        private void GestionReservaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmGestionReservas frmGestionReservas = new FrmGestionReservas();
            frmGestionReservas.MdiParent = this;
            frmGestionReservas.Show();
            //this.Hide();
        }

        private void CalificacionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCalificaciones frmCalificaciones = new FrmCalificaciones();
            frmCalificaciones.MdiParent = this;
            frmCalificaciones.Show();
            //this.Hide();
        }

        private void mISRESERVASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmReserva reserva = new FrmReserva();
            reserva.Show();
            //this.Hide();
        }

        private void cAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmGestionReservas gestion = new FrmGestionReservas();
            gestion.Show();
            //this.Hide();
        }

        private void cALIFICACIONESToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            FrmCalificaciones calificacion = new FrmCalificaciones();
            calificacion.Show();
            //this.Hide();
        }

        private void sALIRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            DialogResult result = MessageBox.Show("¿Estás seguro de que deseas cerrar la aplicación?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                
                BorrarHistorialReservas();
                BorrarHistorialCalificaciones();

               
                Application.Exit();
            }
        }

        private void BorrarHistorialReservas()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Reserva";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                        Console.WriteLine("Historial de reservas borrado exitosamente.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al borrar el historial de reservas: {ex.Message}");
            }
        }

        private void BorrarHistorialCalificaciones()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM Calificaciones";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        connection.Close();
                        Console.WriteLine("Historial de calificaciones borrado exitosamente.");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al borrar el historial de calificaciones: {ex.Message}");
            }
        }
    }
}


