using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace CodeFirstApproach.Models
{
    public class Companycontext:DbContext
    {
        public Companycontext() : base("MVC")
        {

        }
        public DbSet<Product> Products { get; set; }
    }
}