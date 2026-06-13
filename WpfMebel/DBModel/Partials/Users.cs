using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfMebel.DBModel
{
    public  partial class Users
    {
        public string Fullname
        {
            get
            {
                if (App.CurrentUser == null) return "Гость";
                else
                {
                    return $"{FName} {Name} {Patronymic}";
                }
            }
        }
    }
}
