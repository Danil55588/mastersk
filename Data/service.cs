using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace masterskayaAppWinForms.Data
{
    internal class service
    {
        [Key]
        public int id_service {  get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public int price { get; set; }

    }
}
