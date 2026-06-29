using Cine4.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Cine4.Presenters
{
    public class PagoPresenter
    {
        private readonly IPagoView _view;
        private readonly string _connectionString;

        public PagoPresenter(IPagoView view)
        {
            _view = view;
            _connectionString = ConfigurationManager.ConnectionStrings["CineDB"].ConnectionString;
        }

        public void InicializarPagina(bool isPostBack)
        {
            if (!isPostBack)
            {
                // Validar que haya asientos seleccionados y cartelera ID
                if (_view.AsientosSeleccionados == null || _view.AsientosSeleccionados.Count == 0 || _view.CarteleraId == 0)
                {
                    _view.Redireccionar("Cartelera.aspx");
                    return;
                }

                // Cargar formas de pago desde SP
                try
                {
                    using (var con = new SqlConnection(_connectionString))
                    using (var cmd = new SqlCommand("sp_ObtenerFormasPago", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        var dt = new DataTable();
                        con.Open();
                        using (var da = new SqlDataAdapter(cmd)) { da.Fill(dt); }
                        _view.MostrarFormasPago(dt);
                    }
                }
                catch (Exception ex)
                {
                    _view.MostrarMensaje("No se pudieron cargar las formas de pago: " + ex.Message, "alert-danger-pago");
                }

                decimal precio = ObtenerPrecioBoleto(_view.CarteleraId);
                int cantidad = _view.AsientosSeleccionados.Count;
                decimal total = precio * cantidad;

                _view.MostrarResumen(cantidad, precio, total);
            }
        }

        private decimal ObtenerPrecioBoleto(int carteleraId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_ObtenerCartelera", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        DataTable dt = new DataTable();
                        con.Open();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) { da.Fill(dt); }

                        foreach (DataRow row in dt.Rows)
                        {
                            if (row.Table.Columns.Contains("cartelera_id") && Convert.ToInt32(row["cartelera_id"]) == carteleraId)
                            {
                                if (row.Table.Columns.Contains("precio_boleto") && row["precio_boleto"] != DBNull.Value)
                                    return Convert.ToDecimal(row["precio_boleto"]);
                                break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _view.MostrarMensaje("No se pudo obtener el precio desde la base de datos: " + ex.Message, "alert alert-danger d-block");
            }

            return 0m;
        }

        public void ProcesarPago()
        {
            // Validaciones mínimas en el presenter (puede expandirse)
            if (string.IsNullOrWhiteSpace(_view.Titular))
            {
                _view.MostrarMensaje("Ingrese el nombre del titular.", "alert alert-warning d-block");
                return;
            }

            var tarjeta = (_view.Tarjeta ?? string.Empty).Replace(" ", "");
            if (tarjeta.Length < 12)
            {
                _view.MostrarMensaje("Número de tarjeta inválido.", "alert alert-warning d-block");
                return;
            }

            if (string.IsNullOrWhiteSpace(_view.Exp) || string.IsNullOrWhiteSpace(_view.CVV))
            {
                _view.MostrarMensaje("Complete la fecha de expiración y el CVV.", "alert alert-warning d-block");
                return;
            }
            // Aquí insertamos el ticket en la base de datos y amarramos los asientos
            try
            {
                using (var con = new System.Data.SqlClient.SqlConnection(_connectionString))
                {
                    con.Open();
                    using (var tran = con.BeginTransaction())
                    {
                        try
                        {
                            // 1) Insertar ticket y obtener ID
                            using (var cmd = new System.Data.SqlClient.SqlCommand("sp_InsertarTicket", con, tran))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@UsuarioId", _view.UsuarioId);
                                cmd.Parameters.AddWithValue("@CarteleraId", _view.CarteleraId);
                                cmd.Parameters.AddWithValue("@FormaPagoId", _view.FormaPagoId);
                                // calcular total
                                decimal precio = ObtenerPrecioBoleto(_view.CarteleraId);
                                decimal total = precio * _view.AsientosSeleccionados.Count;
                                cmd.Parameters.AddWithValue("@Total", total);
                                var outParam = new System.Data.SqlClient.SqlParameter("@NuevoTicketId", System.Data.SqlDbType.Int) { Direction = System.Data.ParameterDirection.Output };
                                cmd.Parameters.Add(outParam);
                                cmd.ExecuteNonQuery();
                                // Verificar que el usuario exista en la base de datos antes de intentar insertar
                                int nuevoTicketId = Convert.ToInt32(outParam.Value);

                                // 2) Insertar cada asiento
                                foreach (var asientoId in _view.AsientosSeleccionados)
                                {
                                    using (var cmd2 = new System.Data.SqlClient.SqlCommand("sp_InsertarTicketAsiento", con, tran))
                                    {
                                        cmd2.CommandType = System.Data.CommandType.StoredProcedure;
                                        cmd2.Parameters.AddWithValue("@TicketId", nuevoTicketId);
                                        cmd2.Parameters.AddWithValue("@AsientoId", asientoId);
                                        cmd2.ExecuteNonQuery();
                                    }
                                }

                                tran.Commit();
                                _view.MostrarMensaje("Pago realizado con éxito. ¡Gracias por su compra!", "alert alert-success d-block");
                                _view.DeshabilitarPago();
                                _view.Redireccionar($"Confirmacion.aspx?id={nuevoTicketId}");
                            }
                        }
                        catch (Exception exTx)
                        {
                            tran.Rollback();
                            _view.MostrarMensaje("Error al guardar la compra: " + exTx.Message, "alert alert-danger d-block");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _view.MostrarMensaje("Error al procesar el pago: " + ex.Message, "alert alert-danger d-block");
            }
        }
    }
}
