<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cartelera.aspx.cs" Inherits="Cine4.Cartelera" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Cartelera de Películas - Cine4</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/Cartelera.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="container page-hero">
            <h1>CARTELERA OFICIAL</h1>
            <p>Selección destacada — Elige la función y compra tus boletos</p>
        </div>

        <div class="container cards-row">
            <asp:Label ID="lblError" runat="server" CssClass="alert d-block mb-4" Visible="false"></asp:Label>

            <div class="row g-4">
                <asp:Repeater ID="rptCartelera" runat="server">
                    <ItemTemplate>
                        <div class="col-12 col-sm-6 col-lg-3">
                            <div class="movie-card">
                                <img src='<%# Eval("poster_url") %>' alt="Póster" class="movie-poster" />
                                <div class="movie-body">
                                    <h5><%# Eval("pelicula") %></h5>
                                    <div class="movie-meta"><%# Eval("genero") %> • ⏳ <%# Eval("duracion_minutos") %> min</div>

                                    <p class="movie-sinopsis"><%# Eval("sinopsis") %></p>

                                    <div class="info-box">
                                        <small>📍 <%# Eval("sala") %></small>
                                        <small><%# Eval("formato") %> • <%# Eval("idioma") %></small>
                                        <small>📅 <%# Convert.ToDateTime(Eval("fecha_hora")).ToString("dd MMM") %></small>
                                    </div>

                                    <div style="display: flex; justify-content: space-between; align-items: center; margin: 0.75rem 0;">
                                        <span class="badge-clas"><%# Eval("clasificacion") %></span>
                                        <div class="precio"><%# Convert.ToDecimal(Eval("precio_boleto")).ToString("C") %></div>
                                    </div>

                                    <a href='SeleccionAsientos.aspx?id=<%# Eval("cartelera_id") %>' class="btn-buy">Elegir Asientos</a>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
