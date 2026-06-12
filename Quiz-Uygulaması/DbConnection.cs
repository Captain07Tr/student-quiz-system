using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalProjesi
{
    
        public static class DbConnection
        {
            public static SqlConnection baglanti = new SqlConnection(@"Data Source=.\MSSQLSERVER02;Initial Catalog=KPSSVT2;Integrated Security=True;TrustServerCertificate=True;");

        }
    
}
