using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VideoHosting.Domain.Entities;

namespace VideoHosting.Infrastructure.Presistence.Configurations
{
    public class VideoConfiguration : IEntityTypeConfiguration<Video>
    {
        public void Configure(EntityTypeBuilder<Video> builder)
        {
            builder.ToTable("Videos");
            builder.HasKey(v => v.Id);

            builder.Property(v => v.Title)
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(v => v.FileName)
                .HasMaxLength(255);

            builder.Property(v => v.FilePath)
                .HasMaxLength(500);

            builder.Property(v => v.ContentType)
                .HasMaxLength(100);

            builder.HasIndex(v => v.Status);
        }
    }
}
