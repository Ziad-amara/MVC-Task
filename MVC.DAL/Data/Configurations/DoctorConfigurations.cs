using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.DAL.Entities;

namespace MVC.DAL.Data.Configurations
{
    public class DoctorConfigurations : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);
           
            builder.Property(d => d.Specialization)
            .IsRequired()
            .HasMaxLength(100);

            builder.Property(d => d.Phone)
            .IsRequired()
            .HasMaxLength(20);

            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}