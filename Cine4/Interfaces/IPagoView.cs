using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cine4.Interfaces
{
    public interface IPagoView
    {
        int CarteleraId { get; }
        List<int> AsientosSeleccionados { get; }
        int UsuarioId { get; }
        int FormaPagoId { get; }
        // Campos de formulario
        string Titular { get; }
        string Tarjeta { get; }
        string Exp { get; }
        string CVV { get; }

        // Métodos para actualizar la vista
        void MostrarFormasPago(System.Data.DataTable dtFormas);
        void MostrarResumen(int cantidad, decimal precioUnitario, decimal total);
        void MostrarMensaje(string mensaje, string cssClass);
        void DeshabilitarPago();
        void Redireccionar(string url);
    }
}
