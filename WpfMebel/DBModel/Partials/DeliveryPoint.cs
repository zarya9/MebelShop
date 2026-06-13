using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfMebel.DBModel
{
    public partial class DeliveryPoint
    {
        public string GetAddress
        {
            get
            {
                return $"{City} {Street} {House}";
            }
        }
    }
}
