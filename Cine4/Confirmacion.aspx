<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Confirmacion.aspx.cs" Inherits="Cine4.Confirmacion" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Confirmación - Cine4</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <div class="container mt-5">
            <div class="row justify-content-center">
                <div class="col-12 col-md-8">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <h3 class="card-title mb-3">Confirmación de compra</h3>

                            <asp:Label ID="lblMensaje" runat="server" CssClass="alert d-none"></asp:Label>

                            <div id="divTicket" runat="server">
                                <p>Ticket Nº: <asp:Label ID="lblTicket" runat="server"></asp:Label></p>
                                <p>Película: <asp:Label ID="lblPelicula" runat="server"></asp:Label></p>
                                <p>Sala / Horario: <asp:Label ID="lblSalaHorario" runat="server"></asp:Label></p>
                                <p>Asientos: <asp:Label ID="lblAsientos" runat="server"></asp:Label></p>
                                <p>Método de pago: <asp:Label ID="lblMetodoPago" runat="server"></asp:Label></p>
                                <p>Total pagado: <asp:Label ID="lblTotalPagado" runat="server"></asp:Label></p>
                            </div>
                            <div class="mt-3">
                                <asp:Button ID="btnRegresar" runat="server" Text="Regresar" CssClass="btn btn-secondary" OnClick="btnRegresar_Click" />
                            </div>
n                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>