using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskManagmentSystem.Domain.Constants;
using TaskManagmentSystem.Domain.Entities;

namespace TaskManagementSystem.Infrastructure.Persistence.EntitiesConfigs
{
    public class TaskItemConfigration : IEntityTypeConfiguration<TaskItem>
    {
        public void Configure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id)
                .ValueGeneratedOnAdd();

            builder.Property(x => x.Title)
                   .IsRequired()
                   .HasMaxLength(TaskItemConstraints.TitleMaxLength);

            builder.Property(x => x.Description)
                   .HasMaxLength(TaskItemConstraints.DescriptionMaxLength)
                   .IsRequired(false);

            builder.Property(x => x.Status)
                   .IsRequired();

            builder.Property(x => x.ReferenceCode)
                   .IsRequired()
                   .HasMaxLength(TaskItemConstraints.ReferenceCodeMaxLength);

            builder.HasOne(x => x.OwnerUser)
                              .WithMany()
                              .HasForeignKey(x => x.OwnerUserId)
                              .IsRequired(false)
                              .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.OwnerUserId);
        }
    }
}
