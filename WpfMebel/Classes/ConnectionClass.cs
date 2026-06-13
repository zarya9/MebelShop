using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfMebel.DBModel;

namespace WpfMebel.Classes
{
    public class ConnectionClass
    {
        public static DBMebelShopEntities connect = new DBMebelShopEntities();
    }
}
