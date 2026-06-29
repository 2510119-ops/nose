<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Cine4.Register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Registro - Cine4</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="~/Content/Register.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="register-container">
            <div class="register-card">
                <div class="register-card-body">
                    <h1 class="register-title">Crear cuenta</h1>

                    <asp:Label ID="lblMensaje" runat="server" CssClass="alert-message-register d-none"></asp:Label>

                    <div class="form-group-register">
                        <label class="form-label-register">Nombre completo</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control-register" Placeholder="Juan P�rez" />
                    </div>

                    <div class="form-group-register">
                        <label class="form-label-register">Correo electronico</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control-register" Placeholder="hola@cine.com" />
                    </div>

                    <div class="form-group-register">
                        <label class="form-label-register">Contraseña</label>
                        <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control-register" Placeholder="•••••••" />
                    </div>

                    <asp:Button ID="btnRegister" runat="server" Text="Registrarse" CssClass="btn-register" OnClick="btnRegister_Click" />

                    <div class="register-footer">
                        ¿Ya tienes cuenta? <a href="Login.aspx">Inicia sesion</a>
                    </div>
                </div>
            </div>
        </div>
    </form>

    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>