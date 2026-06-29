<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Pago.aspx.cs" Inherits="Cine4.Pago" ResponseEncoding="utf-8" Culture="es-ES" UICulture="es-ES" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Pago - Cine4</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/Pago.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="pago-container">
            <div class="pago-card">
                <div class="pago-card-body">
                    <asp:Label ID="lblMensaje" runat="server" CssClass="alert-message-pago d-none"></asp:Label>

                    <!-- RESUMEN DE COMPRA -->
                    <div class="section-title">Resumen de Compra</div>
                    
                    <div class="resumen-section">
                        <div class="resumen-item">
                            <span class="resumen-label">Cantidad</span>
                            <span class="resumen-value"><asp:Label ID="lblCantidad" runat="server">0</asp:Label></span>
                        </div>

                        <div class="resumen-item">
                            <span class="resumen-label">Precio por Boleto</span>
                            <span class="resumen-value"><asp:Label ID="lblPrecioUnitario" runat="server">$0.00</asp:Label></span>
                        </div>

                        <div class="resumen-item">
                            <span class="resumen-label">Horario</span>
                            <span class="resumen-value"><asp:Label ID="lblHorario" runat="server">--:--</asp:Label></span>
                        </div>

                        <div class="total-section">
                            <span class="total-label">TOTAL:</span>
                            <span class="total-amount"><asp:Label ID="lblTotal" runat="server">$0.00</asp:Label></span>
                        </div>
                    </div>

                    <!-- DATOS DE PAGO -->
                    <div class="section-title" style="margin-top: 2rem;">Datos de Pago</div>

                    <div class="datos-section">
                        <div class="form-group-pago">
                            <label class="form-label-pago">Titular de la Tarjeta</label>
                            <asp:TextBox ID="txtTitular" runat="server" CssClass="form-control-pago" Placeholder="Nombre Completo" />
                        </div>

                        <div class="form-group-pago">
                            <label class="form-label-pago">Número de Tarjeta</label>
                            <asp:TextBox ID="txtTarjeta" runat="server" CssClass="form-control-pago" Placeholder="0000 0000 0000 0000" MaxLength="19" />
                        </div>

                        <div class="form-row-pago">
                            <div class="form-group-pago">
                                <label class="form-label-pago">Fecha de Expiración</label>
                                <asp:TextBox ID="txtExp" runat="server" CssClass="form-control-pago" Placeholder="MM/AA" MaxLength="5" />
                            </div>
                            <div class="form-group-pago">
                                <label class="form-label-pago">CVV</label>
                                <asp:TextBox ID="txtCVV" runat="server" CssClass="form-control-pago" TextMode="Password" Placeholder="***" MaxLength="4" />
                            </div>
                        </div>

                        <div class="form-group-pago">
                            <label class="form-label-pago">Forma de Pago</label>
                            <asp:DropDownList ID="ddlFormasPago" runat="server" CssClass="form-control-pago"></asp:DropDownList>
                        </div>

                        <div class="terms-checkbox">
                            <asp:CheckBox ID="chkTerminos" runat="server" />
                            <label>Acepto los <a href="#">términos y condiciones</a></label>
                        </div>
                    </div>

                    <asp:Button ID="btnPagar" runat="server" Text="✓ Confirmar Asientos" CssClass="btn-pagar" OnClick="btnPagar_Click" />
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
