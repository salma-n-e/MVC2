using Microsoft.EntityFrameworkCore;
using MVC2.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace MVC2.Configurations
{
    public class SessionConfigurations : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("CK_Capacity", "[capacity] BETWEEN 1 AND 25");
                tb.HasCheckConstraint("CK_EndTime", "[endDate] > [startDate]");
            });

        }
    }
}
