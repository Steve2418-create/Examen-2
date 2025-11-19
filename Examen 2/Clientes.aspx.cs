using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Examen_2
{
    public partial class Clientes : System.Web.UI.Page
    {
        string con = ConfigurationManager.ConnectionStrings["Conexion"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
            }
        }

        // ================================
        //  CARGAR GRID
        // ================================
        void CargarClientes()
        {
            using (SqlConnection cn = new SqlConnection(con))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM cliente", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvClientes.DataSource = dt;
                gvClientes.DataBind();
            }
        }

        // ================================
        //  AGREGAR CLIENTE
        // ================================
        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO cliente (nombre, telefono, direccion) VALUES (@n, @t, @d)", cn);
                cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                cmd.Parameters.AddWithValue("@t", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@d", txtDireccion.Text);
                cmd.ExecuteNonQuery();
            }

            CargarClientes();
        }


        // ================================
        //  MODIFICAR CLIENTE
        // ================================
        protected void btnModificar_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE cliente SET nombre=@n, telefono=@t, direccion=@d WHERE id=@id", cn);
                cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                cmd.Parameters.AddWithValue("@t", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@d", txtDireccion.Text);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                cmd.ExecuteNonQuery();
            }

            CargarClientes();
        }


        // ================================
        //  BORRAR CLIENTE
        // ================================
        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM cliente WHERE id=@id", cn);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtId.Text));
                cmd.ExecuteNonQuery();
            }

            CargarClientes();
        }


        // ================================
        //  SELECCIONAR FILA DEL GRID
        // (pasa datos a los TextBox)
        // ================================
        protected void gvClientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtId.Text = gvClientes.SelectedRow.Cells[1].Text;
            txtNombre.Text = gvClientes.SelectedRow.Cells[2].Text;
            txtTelefono.Text = gvClientes.SelectedRow.Cells[3].Text;
            txtDireccion.Text = gvClientes.SelectedRow.Cells[4].Text;
        }
    }
}