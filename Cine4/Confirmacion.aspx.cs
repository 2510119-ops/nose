using System;
using System.Data;
using Cine4.Interfaces;
using Cine4.Presenters;

namespace Cine4
{
    public partial class Confirmacion : System.Web.UI.Page, IConfirmacionView
    {
        private ConfirmacionPresenter _presenter;

        protected void Page_Init(object sender, EventArgs e)
        {
            _presenter = new ConfirmacionPresenter(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                _presenter.Inicializar();
        }

        public int TicketId
        {
            get
            {
                int id = 0;
                if (Request.QueryString["id"] != null)
                    int.TryParse(Request.QueryString["id"], out id);
                return id;
            }
        }

        public void MostrarTicket(DataTable dt)
        {
            var row = dt.Rows[0];
            lblTicket.Text = row["numero_ticket"].ToString();
            lblPelicula.Text = row["pelicula"].ToString();
            lblSalaHorario.Text = string.Format("{0} / {1}", row["sala"].ToString(), Convert.ToDateTime(row["horario"]).ToString("dd MMM yyyy - hh:mm tt"));
            lblAsientos.Text = row["asientos_reservados"].ToString();
            lblMetodoPago.Text = row["metodo_pago"].ToString();
            lblTotalPagado.Text = Convert.ToDecimal(row["total_pagado"]).ToString("C");
        }

        public void MostrarMensaje(string mensaje, string cssClass)
        {
            lblMensaje.CssClass = cssClass;
            lblMensaje.Text = mensaje;
        }

        protected void btnRegresar_Click(object sender, EventArgs e)
        {
            // Regresa a la página principal (home)
            Response.Redirect("Cartelera.aspx");
        }
    }
}
