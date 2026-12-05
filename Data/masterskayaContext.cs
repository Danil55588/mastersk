using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace masterskayaAppWinForms.Data
{
    internal class masterskayaContext : DbContext
    {
        public DbSet<car> cars {  get; set; }
        public DbSet<client> clients { get; set; }
        public DbSet<employee> employees { get; set; }
        public DbSet<order> orders { get; set; }
        public DbSet<service> services  { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=maasterskaya.db");
    }
}
