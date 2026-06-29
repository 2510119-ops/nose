using System;
using System.Web.UI;
using Cine4.Interfaces;
using Cine4.Presenters;

namespace Cine4
{
    public partial class Login : Page, ILoginView
    {
        private LoginPresenter _presenter;

        protected void Page_Init(object sender, EventArgs e)
        {
            _presenter = new LoginPresenter(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        public string Email => txtEmail.Text.Trim();
        public string Password => txtPassword.Text.Trim();

        public void LoginSucceeded(int usuarioId, string nombre)
        {
            // Guardamos en sesión y redirigimos a la cartelera
            Session["UsuarioId"] = usuarioId;
            Session["UsuarioNombre"] = nombre;
            Response.Redirect("Cartelera.aspx");
        }

        public void MostrarMensaje(string mensaje, string cssClass)
        {
            lblMensaje.CssClass = cssClass;
            lblMensaje.Text = mensaje;
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            _presenter.ProcesarLogin();
        }
    }
}
