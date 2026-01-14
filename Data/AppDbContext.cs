using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Turansche_Lorena_Lab4_1_.Models;
using System.Collections.Generic;

namespace Turansche_Lorena_Lab4_1_.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<PredictionHistory> PredictionHistories { get; set; }
    }
}