<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Clientes.aspx.cs" Inherits="Examen_2.Clientes" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Clientes</title>
    <link href="css/Estilo%20menu.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">

        <h2>Gestión de Clientes</h2>

        <!-- ============= CAMPOS ============== -->
        <div>
            <label>ID:</label>
            <asp:TextBox ID="txtId" runat="server" Width="60px" ReadOnly="true"></asp:TextBox>
        </div>

        <div>
            <label>Nombre:</label>
            <asp:TextBox ID="txtNombre" runat="server" Width="250px"></asp:TextBox>
        </div>

        <div>
            <label>Teléfono:</label>
            <asp:TextBox ID="txtTelefono" runat="server" Width="200px"></asp:TextBox>
        </div>

        <div>
            <label>Dirección:</label>
            <asp:TextBox ID="txtDireccion" runat="server" Width="300px"></asp:TextBox>
        </div>

        <br />

        <!-- ============= BOTONES ============== -->
        <asp:Button ID="btnAgregar" runat="server" Text="Agregar"
            OnClick="btnAgregar_Click" />

        <asp:Button ID="btnModificar" runat="server" Text="Modificar"
            OnClick="btnModificar_Click" />

        <asp:Button ID="btnEliminar" runat="server" Text="Eliminar"
            OnClick="btnEliminar_Click" />

        <br /><br />

        <!-- ============= GRIDVIEW ============== -->
        <asp:GridView ID="gvClientes" runat="server" AutoGenerateColumns="False"
            OnSelectedIndexChanged="gvClientes_SelectedIndexChanged">

            <Columns>
                <asp:BoundField DataField="id" HeaderText="ID" />
                <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                <asp:BoundField DataField="telefono" HeaderText="Teléfono" />
                <asp:BoundField DataField="direccion" HeaderText="Dirección" />
                <asp:CommandField ShowSelectButton="True" />
            </Columns>

        </asp:GridView>

    </form>
</body>
</html>