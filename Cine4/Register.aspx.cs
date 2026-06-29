using System;
using System.Web.UI;
using Cine4.Interfaces;
using Cine4.Presenters;

namespace Cine4
{
    public partial class Register : Page, IRegisterView
    {
        private RegisterPresenter _presenter;

        protected void Page_Init(object sender, EventArgs e)
        {
            _presenter = new RegisterPresenter(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        public string Nombre => txtNombre.Text.Trim();
        public string Email => txtEmail.Text.Trim();
        public string Password => txtPassword.Text.Trim();

        public void MostrarMensaje(string mensaje, string cssClass)
        {
            lblMensaje.CssClass = cssClass;
            lblMensaje.Text = mensaje;
        }

        public void Redireccionar(string url)
        {
            Response.Redirect(url);
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            _presenter.ProcesarRegistro();
        }
    }
}
