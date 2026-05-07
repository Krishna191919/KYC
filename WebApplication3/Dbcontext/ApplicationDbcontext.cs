using Microsoft.EntityFrameworkCore;

namespace WebApplication3.Dbcontext
{
    public class ApplicationDbcontext : DbContext
    {
        public ApplicationDbcontext(DbContextOptions<ApplicationDbcontext>options):base(options) {
    }
        public DbSet<Model.Entity.Personalinfo> Personalinfo{ get; set; }
        public DbSet<Model.Entity.Guardian> Guardian {  get; set; }
        public DbSet<Model.Entity.Document> Document {  get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Personalinfo → Guardian (One-to-One)
            modelBuilder.Entity<Model.Entity.Personalinfo>()
                .HasOne(p => p.Guardian)
                .WithOne(g => g.Personalinfo)
                .HasForeignKey<Model.Entity.Personalinfo>(p => p.GuardianId)
                .OnDelete(DeleteBehavior.SetNull);

            // Personalinfo → Document (One-to-One)
            modelBuilder.Entity<Model.Entity.Personalinfo>()
                .HasOne(p => p.Document)
                .WithOne(d => d.Personalinfo)
                .HasForeignKey<Model.Entity.Personalinfo>(p => p.DocumentId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}

