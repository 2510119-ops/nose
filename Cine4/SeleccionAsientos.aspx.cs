using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Cine4.Interfaces;
using Cine4.Presenters;

namespace Cine4
{
    public partial class SeleccionAsientos : System.Web.UI.Page, ISeleccionAsientosView
    {
        private SeleccionAsientosPresenter _presenter;

        // Implementación de ISeleccionAsientosView: Lee el ID enviado en la URL por la cartelera
        public int CarteleraId
        {
            get
            {
                return Request.QueryString["id"] != null ? Convert.ToInt32(Request.QueryString["id"]) : 0;
            }
        }

        // Implementación de ISeleccionAsientosView: Guarda el listado de IDs de asientos en memoria de la vista
        public List<int> AsientosSeleccionados
        {
            get
            {
                if (ViewState["AsientosSeleccionados"] == null)
                    ViewState["AsientosSeleccionados"] = new List<int>();
                return (List<int>)ViewState["AsientosSeleccionados"];
            }
            set { ViewState["AsientosSeleccionados"] = value; }
        }

        protected void Page_Init(object sender, EventArgs e)
        {
            // Instanciamos el presentador inyectándole esta vista
            _presenter = new SeleccionAsientosPresenter(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            _presenter.InicializarPagina(IsPostBack);
        }

        // Implementación de ISeleccionAsientosView: Recibe el DataTable del presentador y lo enlaza al Repeater
        public void MostrarAsientos(DataTable dtAsientos)
        {
            rptAsientos.DataSource = dtAsientos;
            rptAsientos.DataBind();
            lblCantidad.Text = AsientosSeleccionados.Count.ToString();
        }

        public void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = mensaje;
        }

        public void Redireccionar(string url)
        {
            // Antes de ir a la página de pago, preservamos la selección en Variables de Sesión globales
            Session["AsientosSeleccionados"] = AsientosSeleccionados;
            Session["CarteleraId"] = CarteleraId;
            Response.Redirect(url);
        }

        // Captura el clic de un asiento dentro del Repeater
        protected void rptAsientos_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Seleccionar")
            {
                int asientoId = Convert.ToInt32(e.CommandArgument);
                _presenter.ProcesarSeleccionAsiento(asientoId);
            }
        }

        // Captura el clic del botón finalizar
        protected void btnContinuar_Click(object sender, EventArgs e)
        {
            _presenter.ProcesarContinuar();
        }

        // Método puente que invoca el HTML para decidir qué color pintar en cada renderizado
        protected string ObtenerClaseAsiento(bool ocupado, int asientoId)
        {
            if (ocupado) return "btn asiento asiento-ocupado";
            if (AsientosSeleccionados.Contains(asientoId)) return "btn asiento asiento-seleccionado";
            return "btn asiento asiento-libre";
        }
    }
}
