using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.DTOs;

namespace ProductManagementSystem.Data
{
    public partial class ProductManagementDbContext
    {
        // We need a DbSet-like wrapper for the SP result
        public virtual DbSet<InvoiceSearchResult> InvoiceSearchResults { get; set; }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InvoiceSearchResult>(entity =>
            {
                entity.HasNoKey(); // Results from SP usually don't have a tracked PK
            });
        }
    }
}