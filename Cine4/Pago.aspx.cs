using System;
using System;
using System.Collections.Generic;
using System.Web.UI;
using Cine4.Interfaces;
using Cine4.Presenters;

namespace Cine4
{
    public partial class Pago : System.Web.UI.Page, IPagoView
    {
        private PagoPresenter _presenter;

        protected void Page_Init(object sender, EventArgs e)
        {
            // Aseguramos que la respuesta se entregue en UTF-8 para evitar errores de codificación
            Response.ContentEncoding = System.Text.Encoding.UTF8;
            Response.Charset = "utf-8";

            _presenter = new PagoPresenter(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            _presenter.InicializarPagina(IsPostBack);
        }

        #region IPagoView implementation
        public int CarteleraId
        {
            get
            {
                return Session["CarteleraId"] != null ? Convert.ToInt32(Session["CarteleraId"]) : 0;
            }
        }

        public List<int> AsientosSeleccionados
        {
            get
            {
                return Session["AsientosSeleccionados"] as List<int>;
            }
        }

        public int UsuarioId
        {
            get
            {
                return Session["UsuarioId"] != null ? Convert.ToInt32(Session["UsuarioId"]) : 0;
            }
        }

        public int FormaPagoId
        {
            get
            {
                int id = 0;
                if (ddlFormasPago.SelectedValue != null)
                    int.TryParse(ddlFormasPago.SelectedValue, out id);
                return id;
            }
        }

        public string Titular => txtTitular.Text;
        public string Tarjeta => txtTarjeta.Text;
        public string Exp => txtExp.Text;
        public string CVV => txtCVV.Text;

        public void MostrarResumen(int cantidad, decimal precioUnitario, decimal total)
        {
            lblCantidad.Text = cantidad.ToString();
            lblPrecioUnitario.Text = precioUnitario.ToString("C");
            lblTotal.Text = total.ToString("C");
        }

        public void MostrarFormasPago(System.Data.DataTable dtFormas)
        {
            ddlFormasPago.DataSource = dtFormas;
            ddlFormasPago.DataTextField = "nombre";
            ddlFormasPago.DataValueField = "id";
            ddlFormasPago.DataBind();
        }

        public void MostrarMensaje(string mensaje, string cssClass)
        {
            lblMensaje.CssClass = cssClass;
            lblMensaje.Text = mensaje;
        }

        public void DeshabilitarPago()
        {
            btnPagar.Enabled = false;
            // Opcional: limpiar sesión
            Session.Remove("AsientosSeleccionados");
            Session.Remove("CarteleraId");
        }

        public void Redireccionar(string url)
        {
            Response.Redirect(url);
        }

        #endregion

        protected void btnPagar_Click(object sender, EventArgs e)
        {
            _presenter.ProcesarPago();
        }
    }
}
