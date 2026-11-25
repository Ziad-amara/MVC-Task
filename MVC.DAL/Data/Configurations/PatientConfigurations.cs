using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC.DAL.Entities;

namespace MVC.DAL.Data.Configurations
{
    public class PatientConfigurations : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(100);
           
            builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(100);

            builder.HasQueryFilter(p => !p.IsDeleted);
        }
    }
}