using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Data
{
    //legautra cu baza de date
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext>options)
        : base(options)
        {
            
        }
        //tabelele
        public DbSet<Stocks> Stocks {get; set; }
        public DbSet<Comment> Comments {get; set; }
        }
}