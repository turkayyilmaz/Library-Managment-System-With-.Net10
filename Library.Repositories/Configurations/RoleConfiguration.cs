using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Repositories.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        // IdentityRole için HasData yazdığınızda, arka planda çalışan yapıcı metot (constructor) gizlice ConcurrencyStamp = Guid.NewGuid().ToString() atamasını yapıyor
        // .net 9 da bu uyarı olarak veriliyordu artık hata olarak veriliyor o yüzden kendin guid ver ki her mig-update'de farklı guid atamasın
        builder.HasData(
            new IdentityRole
            {
                Id = "3f2c4b8d-9a1e-4c7f-b6d3-8e5f2a9c1d7b",
                Name = "User",
                NormalizedName = "USER",
                ConcurrencyStamp = "8c6c8e34-5853-4638-ba33-df56920f666b"
            },
            new IdentityRole
            {
                Id = "a1b2c3d4-e5f6-4789-ab12-cd34ef567890",
                Name = "Editor",
                NormalizedName = "EDITOR",
                ConcurrencyStamp = "d6b53a02-23c7-43f1-b0e6-993d39db77b8"
            },
            new IdentityRole
            {
                Id = "f47ac10b-58cc-4372-a567-0e02b2c3d479",
                Name = "Administrator",
                NormalizedName = "ADMINISTRATOR",
                ConcurrencyStamp = "f4bbcc38-6f94-47c0-a7d5-ec588c279a09"
            }
        );
    }
}