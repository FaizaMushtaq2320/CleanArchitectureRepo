using Domain.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class EnrollDbContext : DbContext
    {
        public EnrollDbContext(DbContextOptions<EnrollDbContext> dbContext) :base(dbContext) {
           
        }
        public DbSet<CourseDtos> CourseDtos { get; set; }
        public DbSet<BookDtos> BookDtos { get; set; }
        public DbSet<EnrollDtos> EnrollDtos { get; set; }
    }
}
