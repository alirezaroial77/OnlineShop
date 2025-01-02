using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineShop.DataLayer.Model;

namespace OnlineShop.DataLayer.ViewModels
{
    public class CategoryNamesDTO
    {
        public Category ParentCategory { get; set; }
        public string CategoryName { get; set; }
    }
}
