<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Facturacion.aspx.cs" Inherits="Examen_2.Facturacion" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Facturación</title>
    <link href="css/Estilo%20menu.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">

        <h2>Facturación</h2>

        <!-- ========================= -->
        <!--   SELECCIÓN DE CLIENTE   -->
        <!-- ========================= -->
        <div>
            <label>Cliente:</label>
            <asp:DropDownList ID="ddlClientes" runat="server" Width="250px"></asp:DropDownList>
        </div>
        <br />

        <!-- ========================= -->
        <!--  INGRESO DE MONTOS       -->
        <!-- ========================= -->
        <div>
            <label>Descripción:</label>
            <asp:TextBox ID="txtDescripcion" runat="server" Width="200px"></asp:TextBox>

            &nbsp;&nbsp;Monto:
            <asp:TextBox ID="txtMonto" TextMode="Number" runat="server" Width="100px"></asp:TextBox>

            &nbsp;&nbsp;Cantidad:
            <asp:TextBox ID="txtCantidad" TextMode="Number" runat="server" Width="60px"></asp:TextBox>

            <asp:Button ID="btnAgregarProducto" runat="server"
                Text="Agregar" OnClick="btnAgregarProducto_Click" />
        </div>

        <br />

        <!-- ========================= -->
        <!--        DETALLE           -->
        <!-- ========================= -->
        <asp:GridView ID="gvDetalle" runat="server" AutoGenerateColumns="False"
            OnRowDeleting="gvDetalle_RowDeleting">

            <Columns>
                <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
                <asp:BoundField DataField="cantidad" HeaderText="Cantidad" />
                <asp:BoundField DataField="precio" HeaderText="Monto" />
                <asp:BoundField DataField="importe" HeaderText="Importe" />
                <asp:CommandField ShowDeleteButton="True" />
            </Columns>

        </asp:GridView>

        <br />

        <!-- ========================= -->
        <!--      TOTALES FACTURA      -->
        <!-- ========================= -->
        <div>
            Subtotal:
            <asp:TextBox ID="txtSubtotal" runat="server" ReadOnly="true" Width="100px"></asp:TextBox>

            &nbsp;&nbsp;IVA:
            <asp:TextBox ID="txtIVA" runat="server" ReadOnly="true" Width="100px"></asp:TextBox>

            &nbsp;&nbsp;Total:
            <asp:TextBox ID="txtTotal" runat="server" ReadOnly="true" Width="100px"></asp:TextBox>
        </div>

        <br />

        <!-- ========================= -->
        <!--      GUARDAR FACTURA     -->
        <!-- ========================= -->
        <asp:Button ID="btnGuardarFactura" runat="server" Text="Guardar Factura"
            OnClick="btnGuardarFactura_Click" />

        <br /><br />

        <asp:Label ID="lblMensaje" runat="server" ForeColor="Green"></asp:Label>

    </form>
</body>
</html>