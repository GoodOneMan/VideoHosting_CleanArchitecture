using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using VideoHosting.Domain.Entities;

namespace VideoHosting.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Video> Videos { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
