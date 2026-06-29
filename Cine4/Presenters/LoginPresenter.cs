using Cine4.Interfaces;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Cine4.Presenters
{
    public class LoginPresenter
    {
        private readonly ILoginView _view;
        private readonly string _connectionString;

        public LoginPresenter(ILoginView view)
        {
            _view = view;
            _connectionString = ConfigurationManager.ConnectionStrings["CineDB"].ConnectionString;
        }

        public void ProcesarLogin()
        {
            try
            {
                using (var con = new SqlConnection(_connectionString))
                using (var cmd = new SqlCommand("sp_ValidarLogin", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", _view.Email);
                    cmd.Parameters.AddWithValue("@Password", _view.Password);

                    var dt = new DataTable();
                    con.Open();
                    using (var da = new SqlDataAdapter(cmd)) { da.Fill(dt); }

                    if (dt.Rows.Count == 1)
                    {
                        var row = dt.Rows[0];
                        int id = Convert.ToInt32(row["id"]);
                        string nombre = row["nombre"].ToString();
                        _view.LoginSucceeded(id, nombre);
                    }
                    else
                    {
                        _view.MostrarMensaje("Usuario o contraseña incorrectos.", "alert alert-danger d-block");
                    }
                }
            }
            catch (Exception ex)
            {
                _view.MostrarMensaje("Error al validar credenciales: " + ex.Message, "alert alert-danger d-block");
            }
        }
    }
}
