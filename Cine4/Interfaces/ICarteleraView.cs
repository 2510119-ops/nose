using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace Cine4.Interfaces
{
	public interface ICarteleraView
	{
        // Envía el DataTable con las funciones al Repeater o GridView de la vista
        void MostrarCartelera(DataTable dtCartelera);

        // Permite desplegar mensajes de error en la UI si la base de datos falla
        void MostrarMensajeError(string mensaje);
    }
}