using System;
using System.Collections.Generic;
using System.Text;

namespace CV.Repositorios.ConexionDB
{
    public class ConexionBD
    {
        string conexion = "Imaginatelo";

        public string ObtenerConexion()
        {
           string cosobasedatos = conexion;
            return cosobasedatos;
        }
    }
}
