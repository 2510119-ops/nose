using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cine4.Interfaces
{
    public interface ILoginView
    {
        string Email { get; }
        string Password { get; }

        void LoginSucceeded(int usuarioId, string nombre);
        void MostrarMensaje(string mensaje, string cssClass);
    }
}
