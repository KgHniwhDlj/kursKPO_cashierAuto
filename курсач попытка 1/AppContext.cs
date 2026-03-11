using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace курсач_попытка_1
{
    public class AppContext : DbContext
    {


        public DbSet<User> Users { get; set; }

        public DbSet<Client> Clients { get; set; }

        public DbSet<Sale> Sales { get; set; }

        public DbSet<Skladik> Skladiks { get; set; }

        public AppContext() : base("DefaultConnection")
        {


        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

        }
    }
}
