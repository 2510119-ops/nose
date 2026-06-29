using Cine4.Interfaces;
using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Cine4.Presenters
{
    public class RegisterPresenter
    {
        private readonly IRegisterView _view;
        private readonly string _connectionString;

        public RegisterPresenter(IRegisterView view)
        {
            _view = view;
            _connectionString = ConfigurationManager.ConnectionStrings["CineDB"].ConnectionString;
        }

        public void ProcesarRegistro()
        {
            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_RegistrarUsuario", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", _view.Nombre);
                    cmd.Parameters.AddWithValue("@Email", _view.Email);
                    cmd.Parameters.AddWithValue("@Password", _view.Password);

                    con.Open();
                    cmd.ExecuteNonQuery();

                    _view.MostrarMensaje("Registro correcto. Ahora puede iniciar sesión.", "alert alert-success d-block");
                    _view.Redireccionar("Login.aspx");
                }
            }
            catch (SqlException sqlex)
            {
                // Si el SP lanza error por email duplicado, lo mostramos
                _view.MostrarMensaje("Error al registrar usuario: " + sqlex.Message, "alert alert-danger d-block");
            }
            catch (Exception ex)
            {
                _view.MostrarMensaje("Error al registrar usuario: " + ex.Message, "alert alert-danger d-block");
            }
        }
    }
}
