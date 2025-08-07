using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OilShop
{
    class DBconnection
    {
        public string MyConnection()
        {
            //DESKTOP-JQUF920\SQLEXPRESS
            //DESKTOP-NFB7HPQ\SQLEXPRESS
            string con = @"Data Source=.\SQLEXPRESS;Initial Catalog=GulshanEAzaam;Integrated Security=True";
            return con;
        }
    }
}
