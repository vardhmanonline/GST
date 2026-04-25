using GSTRecon.Domain.Entities;
using GSTRecon.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GSTRecon.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<GstInvoice> GstInvoices => Set<GstInvoice>();
    public DbSet<GstUploadBatch> GstUploadBatches => Set<GstUploadBatch>();
    public DbSet<ReconciliationSession> ReconciliationSessions => Set<ReconciliationSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<GstInvoice>(entity =>
        {
            entity.ToTable("GstInvoices");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Gstin).HasMaxLength(15).IsRequired();
            entity.Property(x => x.InvoiceNumber).HasMaxLength(50).IsRequired();
            entity.Property(x => x.VendorName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(x => x.UpdatedBy).HasMaxLength(100).IsRequired();
            entity.Property(x => x.TaxableValue).HasPrecision(18, 2);
            entity.Property(x => x.TotalAmount).HasPrecision(18, 2);
            entity.Property(x => x.TaxAmount).HasPrecision(18, 2);
            entity.Property(x => x.SourceType).HasConversion<int>().IsRequired();
            entity.Property(x => x.ReconciliationStatus).HasConversion<int>().IsRequired();

            entity.HasIndex(x => x.Gstin).HasDatabaseName("IX_GstInvoices_Gstin");
            entity.HasIndex(x => x.InvoiceNumber).HasDatabaseName("IX_GstInvoices_InvoiceNumber");
            entity.HasIndex(x => new { x.Gstin, x.InvoiceNumber, x.InvoiceDate, x.SourceType })
                .HasDatabaseName("IX_GstInvoices_MatchComposite");
            entity.HasIndex(x => new { x.ReconciliationStatus, x.InvoiceDate })
                .HasDatabaseName("IX_GstInvoices_Status_Date");

            entity.HasOne(x => x.UploadBatch)
                .WithMany(x => x.Invoices)
                .HasForeignKey(x => x.UploadBatchId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GstUploadBatch>(entity =>
        {
            entity.ToTable("GstUploadBatches");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FileName).HasMaxLength(260).IsRequired();
            entity.Property(x => x.SourceType).HasConversion<int>().IsRequired();
            entity.Property(x => x.Status).HasConversion<int>().IsRequired();
            entity.Property(x => x.ErrorMessage).HasMaxLength(2000);
            entity.Property(x => x.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(x => x.UpdatedBy).HasMaxLength(100).IsRequired();

            entity.HasIndex(x => x.Status).HasDatabaseName("IX_GstUploadBatches_Status");
            entity.HasIndex(x => x.UploadedAtUtc).HasDatabaseName("IX_GstUploadBatches_UploadedAtUtc");
        });

        modelBuilder.Entity<ReconciliationSession>(entity =>
        {
            entity.ToTable("ReconciliationSessions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.ClientName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Gstin).HasMaxLength(15).IsRequired();
            entity.Property(x => x.Pan).HasMaxLength(10).IsRequired(false);
            entity.Property(x => x.FinancialYear).HasMaxLength(9).IsRequired();
            entity.Property(x => x.ReturnType).HasMaxLength(50).IsRequired();
            entity.Property(x => x.Status).HasConversion<int>().IsRequired();
            entity.Property(x => x.CreatedDate).IsRequired();
            entity.Property(x => x.UpdatedDate).IsRequired();

            entity.HasIndex(x => new { x.Gstin, x.FinancialYear }).HasDatabaseName("IX_ReconciliationSessions_Gstin_FinancialYear");
        });
    }
}
