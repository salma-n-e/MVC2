using Microsoft.EntityFrameworkCore;
using MVC2.Entites;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace MVC2.Configurations
{
    public class TrainerConfigurations : GymUserConfigurations<Trainer>, IEntityTypeConfiguration<Trainer>
    {
        public void Configure(EntityTypeBuilder<Trainer> builder)
        {
            base.Configure(builder);

            builder.Property(T => T.CreatedAt)
                   .HasDefaultValueSql("getdate()");
        }
    
    }
}
