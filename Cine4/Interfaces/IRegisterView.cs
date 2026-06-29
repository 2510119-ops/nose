using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cine4.Interfaces
{
    public interface IRegisterView
    {
        string Nombre { get; }
        string Email { get; }
        string Password { get; }

        void MostrarMensaje(string mensaje, string cssClass);
        void Redireccionar(string url);
    }
}
