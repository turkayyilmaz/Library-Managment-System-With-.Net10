
using Library.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Repositories;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.FirstName)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(a => a.LastName)
               .IsRequired()
               .HasMaxLength(50);

        builder.Property(a => a.Biography)
               .HasMaxLength(1000); // Biyografi için makul bir sınır

        // İlişki zaten BookConfiguration'da tanımlanmış olabilir 
        // ama burada da belirtmek okunabilirliği artırır:
        builder.HasMany(a => a.Books)
               .WithOne(b => b.Author)
               .HasForeignKey(b => b.AuthorId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}