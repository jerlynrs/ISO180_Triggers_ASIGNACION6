using Microsoft.Data.SqlClient;

namespace IntegracionFacturacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

           private void btnGuardar_Click(object sender, EventArgs e)
        {
            string connectionString =
                "Server=DOL8YNH9Y3;Database=FacturacionDB;Trusted_Connection=True;TrustServerCertificate=True;";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Facturas 
                         (IdFactura, IdCliente, Total, TipoVenta, Fecha)
                         VALUES 
                         (@IdFactura, @IdCliente, @Total, @TipoVenta, @Fecha)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@IdFactura", txtIdFactura.Text);
                cmd.Parameters.AddWithValue("@IdCliente", txtIdCliente.Text);
                cmd.Parameters.AddWithValue("@Total", Convert.ToDecimal(txtTotal.Text));
                cmd.Parameters.AddWithValue("@TipoVenta", cmbTipoVenta.Text);
                cmd.Parameters.AddWithValue("@Fecha", DateTime.Now);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Factura guardada correctamente");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }

}

