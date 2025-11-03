using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Web;
using u23658772_HW3.Models;

namespace u23658772_HW3.Models
{
    public class MaintainViewModel
    {
        public IEnumerable<staffs> Staffs { get; set; }
        public IEnumerable<customers> Customers { get; set; }
        public IEnumerable<products> Products { get; set; }

        public IEnumerable<brands> Brands { get; set; }
        public IEnumerable<categories> Categories { get; set; }
        public List<stores> Stores { get; set; }
    }
}