using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Examen_2
{
    public partial class Facturacion : System.Web.UI.Page
    {
        string con = System.Configuration.ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        DataTable Detalle
        {
            get
            {
                if (Session["detalle"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("descripcion", typeof(string));
                    dt.Columns.Add("cantidad", typeof(int));
                    dt.Columns.Add("precio", typeof(decimal));
                    dt.Columns.Add("importe", typeof(decimal));

                    Session["detalle"] = dt;
                }
                return (DataTable)Session["detalle"];
            }
            set { Session["detalle"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
                gvDetalle.DataSource = Detalle;
                gvDetalle.DataBind();
            }
        }

        // ===============================
        // CARGAR CLIENTES
        // ===============================
        void CargarClientes()
        {
            using (SqlConnection cn = new SqlConnection(con))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT id, nombre FROM cliente", cn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                ddlClientes.DataSource = dt;
                ddlClientes.DataTextField = "nombre";
                ddlClientes.DataValueField = "id";
                ddlClientes.DataBind();
            }
        }

        // ===============================
        // AGREGAR AL DETALLE
        // ===============================
        protected void btnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (txtDescripcion.Text == "" || txtMonto.Text == "" || txtCantidad.Text == "")
                return;

            DataRow row = Detalle.NewRow();
            row["descripcion"] = txtDescripcion.Text;
            row["cantidad"] = Convert.ToInt32(txtCantidad.Text);
            row["precio"] = Convert.ToDecimal(txtMonto.Text);
            row["importe"] = Convert.ToInt32(txtCantidad.Text) * Convert.ToDecimal(txtMonto.Text);

            Detalle.Rows.Add(row);

            gvDetalle.DataSource = Detalle;
            gvDetalle.DataBind();

            CalcularTotales();

            txtDescripcion.Text = "";
            txtMonto.Text = "";
            txtCantidad.Text = "";
        }

        // ===============================
        // ELIMINAR DEL DETALLE
        // ===============================
        protected void gvDetalle_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Detalle.Rows.RemoveAt(e.RowIndex);

            gvDetalle.DataSource = Detalle;
            gvDetalle.DataBind();

            CalcularTotales();
        }

        // ===============================
        // CALCULAR TOTALES
        // ===============================
        void CalcularTotales()
        {
            decimal subtotal = 0;

            foreach (DataRow row in Detalle.Rows)
            {
                subtotal += Convert.ToDecimal(row["importe"]);
            }

            decimal iva = subtotal * 0.13m;
            decimal total = subtotal + iva;

            txtSubtotal.Text = subtotal.ToString("0.00");
            txtIVA.Text = iva.ToString("0.00");
            txtTotal.Text = total.ToString("0.00");
        }


        // ===============================
        // GUARDAR FACTURA COMPLETA
        // ===============================
        protected void btnGuardarFactura_Click(object sender, EventArgs e)
        {
            int idFactura = 0;

            using (SqlConnection cn = new SqlConnection(con))
            {
                cn.Open();
                SqlTransaction tx = cn.BeginTransaction();

                try
                {
                    // GUARDAR FACTURA
                    SqlCommand cmdFactura = new SqlCommand(@"
                        INSERT INTO Factura (fecha, idcliente, subtotal, iva, total)
                        OUTPUT INSERTED.id
                        VALUES (@f, @c, @s, @i, @t)
                    ", cn, tx);

                    cmdFactura.Parameters.AddWithValue("@f", DateTime.Now);
                    cmdFactura.Parameters.AddWithValue("@c", ddlClientes.SelectedValue);
                    cmdFactura.Parameters.AddWithValue("@s", Convert.ToDecimal(txtSubtotal.Text));
                    cmdFactura.Parameters.AddWithValue("@i", Convert.ToDecimal(txtIVA.Text));
                    cmdFactura.Parameters.AddWithValue("@t", Convert.ToDecimal(txtTotal.Text));

                    idFactura = (int)cmdFactura.ExecuteScalar();


                    // GUARDAR DETALLE
                    foreach (DataRow row in Detalle.Rows)
                    {
                        SqlCommand cmdDetalle = new SqlCommand(@"
                            INSERT INTO DetalleFactura (idFactura, articulo, precio, cantidad, subtotal)
                            VALUES (@f, @a, @p, @c, @s)
                        ", cn, tx);

                        cmdDetalle.Parameters.AddWithValue("@f", idFactura);
                        cmdDetalle.Parameters.AddWithValue("@a", row["descripcion"]);
                        cmdDetalle.Parameters.AddWithValue("@p", row["precio"]);
                        cmdDetalle.Parameters.AddWithValue("@c", row["cantidad"]);
                        cmdDetalle.Parameters.AddWithValue("@s", row["importe"]);

                        cmdDetalle.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                }
            }

            // LIMPIAR
            Detalle = null;
            gvDetalle.DataSource = Detalle;
            gvDetalle.DataBind();

            txtSubtotal.Text = "";
            txtIVA.Text = "";
            txtTotal.Text = "";

            lblMensaje.Text = "Factura guardada correctamente. Código: " + idFactura;
        }
    }
}