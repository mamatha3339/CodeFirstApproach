using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace CodeFirstApproach.Models
{
    public class Product
    {
        [Key]
        public  int PId { get; set; }
        [Required]
        public string PName { get; set; }
        [Required]
        public string PDiscription { get; set; }
    }
}