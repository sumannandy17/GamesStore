using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GamesStore.Core;
using GamesStore.Infrastructure.Config;
using Microsoft.EntityFrameworkCore;

namespace GamesStore.Infrastructure.Data
{
    //New Way
    public class StoreContext(DbContextOptions options) : DbContext(options)
    {
        //Old Way using the Constructor Dependency Injection
        //public StoreContext(DbContextOptions options) : base(options)
        //{

        //}

        public DbSet<Product> products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Adding the configuration here.
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductConfiguration).Assembly);
        }
    }
}
