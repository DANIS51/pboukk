using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project_danis
{
    internal class Connection
    {
        internal class Conn
        {
            private const string ConnectionString = @"Data Source=mypcpro\sqlexpress;Initial Catalog=db_danis;Integrated Security=True;TrustServerCertificate=True";

            public SqlConnection GetConn()
            {
                return new SqlConnection(ConnectionString);
            }
        }
    }
}
