using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
namespace Cine4.Interfaces
{
    public interface ISeleccionAsientosView
    {
        int CarteleraId { get; }
        List<int> AsientosSeleccionados { get; set; }
        void MostrarAsientos(DataTable dtAsientos);
        void MostrarMensaje(string mensaje);
        void Redireccionar(string url);
    }
}
