using Cine4.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;

namespace Cine4.Presenters
{
	public class CarteleraPresenter
	{
        private readonly ICarteleraView _view;
        private readonly string _connectionString;

        public CarteleraPresenter(ICarteleraView view)
        {
            _view = view;
            _connectionString = ConfigurationManager.ConnectionStrings["CineDB"].ConnectionString;
        }

        public void InicializarPagina()
        {
            CargarFunciones();
        }

        private void CargarFunciones()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                // Invocamos el Procedimiento Almacenado limpio
                using (SqlCommand cmd = new SqlCommand("sp_ObtenerCartelera", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    DataTable dt = new DataTable();

                    try
                    {
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        // Le pasamos los datos procesados a la vista
                        _view.MostrarCartelera(dt);
                    }
                    catch (Exception ex)
                    {
                        _view.MostrarMensajeError("Error al cargar la cartelera de películas: " + ex.Message);
                    }
                }
            }
        }
    }
}