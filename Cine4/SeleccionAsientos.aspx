<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SeleccionAsientos.aspx.cs" Inherits="Cine4.SeleccionAsientos" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Selección de Asientos - Cine4</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/SeleccionAsientos.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="seat-page-wrap">
            <div class="seat-card">
                <h2>Selecciona tus Asientos</h2>
                <p>Elige los lugares disponibles para tu función</p>

                <div class="card p-4">
                    <div class="row g-3">
                        <div class="col-12 col-lg-8">
                            <div class="pantalla">PANTALLA</div>

                            <div class="d-flex justify-content-start mb-3" style="color: rgba(255,255,255,0.7);">
                                <div class="d-flex align-items-center gap-2">
                                    <span class="badge" style="background: linear-gradient(135deg, #10b981, #059669);"></span> Disponible
                                </div>
                                <div class="d-flex align-items-center gap-2">
                                    <span class="badge" style="background: linear-gradient(135deg, #e50914, #c40812);"></span> Seleccionado
                                </div>
                                <div class="d-flex align-items-center gap-2">
                                    <span class="badge" style="background: rgba(100, 100, 100, 0.5);"></span> Ocupado
                                </div>
                            </div>

                            <div class="cuadricula-sala" aria-label="Mapa de asientos">
                                <asp:Repeater ID="rptAsientos" runat="server" OnItemCommand="rptAsientos_ItemCommand">
                                    <ItemTemplate>
                                        <asp:Button ID="btnAsiento" runat="server"
                                            Text='<%# Eval("fila").ToString() + Eval("numero").ToString() %>'
                                            CommandName="Seleccionar"
                                            CommandArgument='<%# Eval("id") %>'
                                            CssClass='<%# "asiento " + ObtenerClaseAsiento(Convert.ToBoolean(Eval("ocupado")), Convert.ToInt32(Eval("id"))) %>'
                                            Enabled='<%# !Convert.ToBoolean(Eval("ocupado")) %>' />
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>

                        <div class="col-12 col-lg-4">
                            <div class="seat-summary">
                                <h6>Resumen de Compra</h6>
                                <p>Asientos seleccionados para tu función</p>

                                <div class="mb-3">
                                    <div class="small">Asientos</div>
                                    <div class="selected-list" id="selectedPills" data-counter="<%= lblCantidad.ClientID %>">
                                        <span class="selected-pill">-</span>
                                    </div>
                                </div>

                                <asp:Label ID="lblMensaje" runat="server" CssClass="text-danger d-block mb-2"></asp:Label>

                                <div class="mb-3">
                                    <div class="small">Total de asientos</div>
                                    <asp:Label ID="lblCantidad" runat="server" CssClass="d-block">0</asp:Label>
                                </div>

                                <div class="mb-3" style="padding: 12px; background: rgba(255,255,255,0.05); border-radius: 6px; border: 1px solid rgba(255,255,255,0.08);">
                                     <div class="small" style="color: rgba(255,255,255,0.6);">Precio unitario</div>
                                     <div style="font-weight: 700; color: #10b981; margin-top: 4px;">$80.00 MXN</div>
                                     <div class="small" style="color: rgba(255,255,255,0.6); margin-top: 8px;">Total</div>
                                     <div style="font-weight: 800; color: #e50914; font-size: 1.3rem;">$0.00 MXN</div>
                                 </div>

                                 <asp:Button ID="btnContinuar" runat="server" Text="✓ Confirmar Asientos" CssClass="btn btn-cta w-100" OnClick="btnContinuar_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="~/js/SeleccionAsientos.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
