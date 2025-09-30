using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductAvailabilityChecker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Product Code to check: ");
            string productCode = Console.ReadLine();


            var sqlServerDBSettings = ConfigurationManager.ConnectionStrings["SqlServerDB"];
            var postGreDBSettings = ConfigurationManager.ConnectionStrings["PostGreDB"];

            DataTable sqlServerProducts = GetProductFromStore(sqlServerDBSettings, productCode);
            DataTable postGreProducts = GetProductFromStore(postGreDBSettings, productCode);

            if (sqlServerProducts.Rows.Count > 0 && postGreProducts.Rows.Count > 0)
                Console.WriteLine($"Product {productCode} is available in BOTH stores.");
            else
                Console.WriteLine($"Product {productCode} is NOT available in both stores.");
        }

        private static DataTable GetProductFromStore(ConnectionStringSettings settings, string productCode)
        {
            DataTable resultTable = new DataTable();

            DbProviderFactory factory = DbProviderFactories.GetFactory(settings.ProviderName);

            using (DbConnection connection = factory.CreateConnection())
            {
                connection.ConnectionString = settings.ConnectionString;
                connection.Open();

                using (DbCommand command = connection.CreateCommand())
                {
                    command.CommandText = "SELECT ProductName, ProductCode, ManufactureDate, Origin " +
                                          "FROM Products WHERE ProductCode = @code";

                    DbParameter param = command.CreateParameter();
                    param.ParameterName = "@code";
                    param.Value = productCode;
                    command.Parameters.Add(param);
                    using (DbDataAdapter adapter = factory.CreateDataAdapter())
                    {
                        adapter.SelectCommand = command;

                        DataSet ds = new DataSet();
                        adapter.Fill(ds, "Products");

                        resultTable = ds.Tables["Products"];
                    }
                }
            }

            return resultTable;
        }
    }
}
