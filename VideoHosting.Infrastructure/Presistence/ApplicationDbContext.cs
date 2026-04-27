using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using VideoHosting.Application.Common.Interfaces;
using VideoHosting.Domain.Entities;

namespace VideoHosting.Infrastructure.Presistence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public DbSet<Video> Videos => Set<Video>();

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
