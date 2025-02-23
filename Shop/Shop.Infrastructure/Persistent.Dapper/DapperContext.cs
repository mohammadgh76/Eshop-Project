using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Infrastructure.Persistent.Dapper
{
    public class DapperContext
    {
        private string _ConnectionString;

        public DapperContext(string connectionString)
        {
            _ConnectionString = connectionString;
        }

        public IDbConnection CreateConnetction()
        {
            return new SqlConnection(_ConnectionString);
        }

        public string Inventories => "[seller].inventories";
    }
}
