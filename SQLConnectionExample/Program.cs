using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;        

namespace SQLConnectionExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SqlConnection connection = new SqlConnection("Data Source=DESKTOP-GFR20G2;Initial Catalog=Employee;Integrated Security=True");
            connection.Open();
            Console.WriteLine(connection.State);
            Console.WriteLine(connection.Database.ToString());
            connection.Close();
            Console.WriteLine(connection.State);
        }
    }
}
