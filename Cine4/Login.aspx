<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Cine4.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Login - Cine4</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/Login.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="login-container">
            <div class="login-card">
                <div class="login-card-body">
                    <h1 class="login-title">Iniciar sesion</h1>
                    <p class="login-subtitle">Correo electronico</p>

                    <asp:Label ID="lblMensaje" runat="server" CssClass="alert-message d-none"></asp:Label>

                    <div class="form-group-custom">
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control-custom" Placeholder="hola@cine.com" />
                    </div>

                    <p class="login-subtitle login-subtitle-password">Contraseña</p>
                    <div class="form-group-custom">
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control-custom" Placeholder="•••••••" />
                    </div>

                    <asp:Button ID="btnLogin" runat="server" Text="Entrar" CssClass="btn-login" OnClick="btnLogin_Click" />

                    <div class="login-footer">
                        ¿No tienes cuenta? <a href="Register.aspx">Registrate</a>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
