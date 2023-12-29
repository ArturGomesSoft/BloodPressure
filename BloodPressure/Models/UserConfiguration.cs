using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BloodPressure.Models
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(x => x.UserId);
            builder.Property(x => x.UserId).HasColumnName("UserId");
            builder.Property(x => x.Name).HasColumnName("Name").HasMaxLength(100);
            builder.Property(x => x.DateOfBirth).HasColumnName("DateOfBirth");
            builder.Property(x => x.Gender).HasColumnName("Gender");
            builder.Property(x => x.CreatedOn).HasColumnName("CreatedOn");

        }
    }
}
