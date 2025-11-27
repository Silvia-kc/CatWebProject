using CatProjectData.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CatProjectData
{
    public class CatContext:DbContext
    {
        public CatContext(DbContextOptions<CatContext> options) 
            :base(options) 
        { 
        }
        public DbSet<Breed> Breeds { get; set; }
        public DbSet<Cat> Cats { get; set; }
    }
}
