using System;
using System.Data;

namespace Cine4.Interfaces
{
    public interface IConfirmacionView
    {
        int TicketId { get; }
        void MostrarTicket(DataTable dt);
        void MostrarMensaje(string mensaje, string cssClass);
    }
}
