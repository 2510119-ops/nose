using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Cine4.Interfaces;
using Cine4.Presenters;

namespace Cine4
{
    public partial class Cartelera : System.Web.UI.Page, ICarteleraView
    {
        private CarteleraPresenter _presenter;

        protected void Page_Init(object sender, EventArgs e)
        {
            // Instanciamos el presentador inyectándole esta vista
            _presenter = new CarteleraPresenter(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // En la cartelera solo necesitamos cargar la lista al entrar por primera vez
            if (!IsPostBack)
            {
                _presenter.InicializarPagina();
            }
        }

        // Implementación de ICarteleraView: Amarra los registros traídos del SP al Repeater
        public void MostrarCartelera(DataTable dtCartelera)
        {
            rptCartelera.DataSource = dtCartelera;
            rptCartelera.DataBind();
        }

        // Implementación de ICarteleraView: Despliega errores estéticamente
        public void MostrarMensajeError(string mensaje)
        {
            lblError.Visible = true;
            lblError.Text = mensaje;
        }
    }
}