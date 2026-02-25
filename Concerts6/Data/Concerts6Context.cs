using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Concerts6.Models;

namespace Concerts6.Data
{
    public class Concerts6Context : DbContext
    {
        public Concerts6Context (DbContextOptions<Concerts6Context> options)
            : base(options)
        {
        }

        public DbSet<Concerts6.Models.Events> Events { get; set; } = default!;

        public DbSet<Concerts6.Models.Registration> Registration { get; set; } = default!;
    }
}
