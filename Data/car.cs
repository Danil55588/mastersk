using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace masterskayaAppWinForms.Data
{
    internal class car
    {
        [Key]
        public int id_car {  get; set; }
        public string brand {  get; set; }
        [ForeignKey(nameof(id_client))]
        public int id_client { get; set; }
        public string number { get; set; }
        public int year { get; set; }
        public int model { get; set; }

    }
}
