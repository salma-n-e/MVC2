using Microsoft.EntityFrameworkCore;
using MVC2.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC2.Configurations
{
    public class MemberConfigurations :GymUserConfigurations<Member>, IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            base.Configure(builder);

            builder.Property(M => M.CreatedAt)
                   .HasDefaultValueSql("getdate()")
                   .HasColumnName("JoinDate");
        }
    }
}
