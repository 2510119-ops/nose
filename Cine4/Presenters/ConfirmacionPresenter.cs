using Cine4.Interfaces;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Cine4.Presenters
{
    public class ConfirmacionPresenter
    {
        private readonly IConfirmacionView _view;
        private readonly string _connectionString;

        public ConfirmacionPresenter(IConfirmacionView view)
        {
            _view = view;
            _connectionString = ConfigurationManager.ConnectionStrings["CineDB"].ConnectionString;
        }

        public void Inicializar()
        {
            if (_view.TicketId == 0)
            {
                _view.MostrarMensaje("ID de ticket no proporcionado.", "alert alert-warning d-block");
                return;
            }

            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand(@"
SELECT 
    t.id AS numero_ticket,
    p.titulo AS pelicula,
    c.sala AS sala,
    c.fecha_hora AS horario,
    fp.nombre AS metodo_pago,
    t.total AS total_pagado,
    STRING_AGG(CONCAT(a.fila, a.numero), ', ') AS asientos_reservados
FROM tickets t
JOIN cartelera c ON t.cartelera_id = c.id
JOIN peliculas p ON c.pelicula_id = p.id
JOIN formas_pago fp ON t.forma_pago_id = fp.id
JOIN ticket_asientos ta ON t.id = ta.ticket_id
JOIN asientos a ON ta.asiento_id = a.id
WHERE t.id = @TicketId
GROUP BY t.id, p.titulo, c.sala, c.fecha_hora, fp.nombre, t.total" , con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@TicketId", _view.TicketId);
                    var dt = new DataTable();
                    con.Open();
                    using (var da = new SqlDataAdapter(cmd)) { da.Fill(dt); }

                    if (dt.Rows.Count == 0)
                    {
                        _view.MostrarMensaje("No se encontró información del ticket.", "alert alert-warning d-block");
                        return;
                    }

                    _view.MostrarTicket(dt);
                }
            }
            catch (Exception ex)
            {
                _view.MostrarMensaje("Error al cargar la confirmación: " + ex.Message, "alert alert-danger d-block");
            }
        }
    }
}
