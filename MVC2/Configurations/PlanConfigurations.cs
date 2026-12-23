using Microsoft.EntityFrameworkCore;
using MVC2.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace MVC2.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {

            builder.Property(P => P.CreatedAt)
                   .HasDefaultValueSql("getdate()");

            builder.ToTable(TB =>
            {
                TB.HasCheckConstraint("CK_DurationDays", "DurationDays between 1 and 365");
            });
        }
    }
}
