using System;
using System.Collections.Generic;
using System.Text;

namespace GUIA5_4845321
{
    class Conexion
    {
        //Parámetros para la cadena de conexion
        public string servidor, usuario, clave, db;
        public string cadena;
        //función que tendrá la cadena de conexión

        public void conec()
        {
            servidor = "(localdb)\\MSSQLLocalDB";
            db = "DB_Avanzada";
            usuario = "sa";
            clave = "1234567";
            cadena = "server=" + servidor + ";database=" + db + ";uid=" + usuario + ";pwd=" + clave + ";TrustServerCertificate=True;";
        }
    }
}
