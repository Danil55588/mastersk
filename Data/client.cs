using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace masterskayaAppWinForms.Data
{
    internal class client
    {
        [Key]
        public int id_client { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MidName { get; set; }
        public string telephone { get; set; }

            
            
            }
}
