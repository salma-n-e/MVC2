using Microsoft.EntityFrameworkCore;
using MVC2.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC2.Configurations
{
    public class GymUserConfigurations<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(U => U.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(U => U.Phone)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            builder.HasIndex(U => U.Email)
                   .IsUnique();
            builder.HasIndex(U => U.Phone)
                   .IsUnique();

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_Email", "Email LIKE '%@%.%'");
                TB.HasCheckConstraint("CK_Phone", "len(Phone) = 11 and (phone like '010%' or phone like '011%' or phone like '012%' or phone like '015%')");
            });

            builder.ComplexProperty(U => U.Address);
        }
    }
}
    