using System.Data.Entity;

namespace FrozenInventorySystem.Models
{
    public class FrozenInventoryContext : DbContext
    {
        public FrozenInventoryContext() : base("name=FrozenInventoryDB")
        {
        }

        public DbSet<Utilisateur> Utilisateurs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
