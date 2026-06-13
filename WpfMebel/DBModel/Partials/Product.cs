using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace WpfMebel.DBModel
{
    public partial class Product
    {
        public string ImagePath
        {
            get
            {
                string Path = string.IsNullOrEmpty(PhotoPath) ? "picture.png" : PhotoPath;
                return $"/Resources/{Path}";
            }
            
        }
        public Brush RowColor
        {
            get
            {
                if (Sale > 15)
                {
                    return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#008080"));
                }
                return Brushes.White;
            }
        }
        public string FinalPrice
        {
            get
            {
                if (Sale > 0)
                {
                    return $"{Price - (Price * Sale / 100)}.";
                }
                return $"{Price}";
            }
        }
            
    }
}
