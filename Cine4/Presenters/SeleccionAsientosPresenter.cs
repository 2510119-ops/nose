using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using Cine4.Interfaces;

namespace Cine4.Presenters
{
    public class SeleccionAsientosPresenter
    {
        private readonly ISeleccionAsientosView _view;
        private readonly string _connectionString;

        public SeleccionAsientosPresenter(ISeleccionAsientosView view)
        {
            _view = view;
            _connectionString = ConfigurationManager.ConnectionStrings["CineDB"].ConnectionString;
        }

        public void InicializarPagina(bool isPostBack)
        {
            if (!isPostBack)
            {
                _view.AsientosSeleccionados = new List<int>();

                if (_view.CarteleraId == 0)
                {
                    _view.Redireccionar("Cartelera.aspx");
                    return;
                }
                CargarAsientos();
            }
        }

        public void CargarAsientos()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // CAMBIO AQUÍ: Llamamos directamente al Procedimiento Almacenado
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerMapaAsientos", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure; // Forzamos el uso de SP
                    cmd.Parameters.AddWithValue("@CarteleraId", _view.CarteleraId);

                    DataTable dt = new DataTable();
                    try
                    {
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dt); }

                        // Enviamos el resultado limpio a la interfaz
                        _view.MostrarAsientos(dt);
                    }
                    catch (Exception ex)
                    {
                        _view.MostrarMensaje("Error al recuperar el mapa de asientos desde el SP: " + ex.Message);
                    }
                }
            }
        }

        public void ProcesarSeleccionAsiento(int asientoId)
        {
            List<int> seleccion = _view.AsientosSeleccionados;

            if (seleccion.Contains(asientoId))
                seleccion.Remove(asientoId);
            else
                seleccion.Add(asientoId);

            _view.AsientosSeleccionados = seleccion;
            CargarAsientos(); // Refresca el SP para redibujar la pantalla con los colores actualizados
        }

        public void ProcesarContinuar()
        {
            if (_view.AsientosSeleccionados.Count == 0)
            {
                _view.MostrarMensaje("Por favor, selecciona al menos un asiento antes de continuar.");
                return;
            }
            _view.Redireccionar("Pago.aspx");
        }
    }
}