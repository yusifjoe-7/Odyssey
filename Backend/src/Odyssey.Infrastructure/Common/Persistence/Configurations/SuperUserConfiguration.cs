using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Odyssey.Domain.Users.SuperUsers;

namespace Odyssey.Infrastructure.Common.Persistence.Configurations;

public class SuperUserConfiguration: IEntityTypeConfiguration<SuperUser>
{
    public void Configure(EntityTypeBuilder<SuperUser> builder)
    {
        builder.ToTable("SuperUser");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedOnAdd();

        builder.Property(c => c.UserName).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Email).IsRequired().HasMaxLength(300);
        builder.Property(c => c.HashedPassword).IsRequired().HasMaxLength(1000);
        builder.Property(c => c.role).IsRequired();
        builder.Property(c => c.CreatedAt).IsRequired();

        builder.HasIndex(c => c.UserName).IsUnique();
    }
}
