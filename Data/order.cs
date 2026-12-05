using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace masterskayaAppWinForms.Data
{
    internal class order
    {
        [Key]
        public int id_order { get; set; }
        public int final_price { get; set; }
        [ForeignKey(nameof(id_car))]
        public int id_car { get; set; }
        [ForeignKey(nameof(id_empl))]
        public int id_empl { get; set; }
        [ForeignKey(nameof(id_service))]
        public int id_service { get; set; }
    }
}
