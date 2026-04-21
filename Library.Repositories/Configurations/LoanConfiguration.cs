
using Library.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Repositories;

public class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.HasKey(l => l.Id);

        // MSSQL için parasal değerlerde hassasiyet (Precision) belirtmek zorunludur, aksi takdirde veri kaybı uyarısı verir.
        builder.Property(l => l.PenaltyFee).HasColumnType("decimal(18,2)");

        // Üye ile ilişki - MSSQL Cascade Hatasını Önlemek İçin Restrict
        builder.HasOne(l => l.User)
               .WithMany(u => u.Loans)
               .HasForeignKey(l => l.MemberId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Restrict);

        // Kitap ile ilişki - MSSQL Cascade Hatasını Önlemek İçin Restrict
        builder.HasOne(l => l.Book)
               .WithMany(b => b.Loans)
               .HasForeignKey(l => l.BookId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}