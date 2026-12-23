using Microsoft.EntityFrameworkCore;
using MVC2.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace MVC2.Configurations
{
    public class MemberShipConfigrations : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
           builder.Property(M => M.CreatedAt)
                   .HasDefaultValueSql("getdate()");


          builder.HasOne(M => M.Plan)
                 .WithMany(P => P.MemberShips)
                 .HasForeignKey(M => M.PlanId)
                 .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
