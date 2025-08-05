using System;
using System.Collections.Generic;

namespace _2_EMall_Project.Models
{
    public partial class Category
    {
        public Category()
        {
            Stores = new HashSet<Store>();
        }

        public int CategoryId { get; set; }
        public string? Name { get; set; }
        public string? ImagePath { get; set; }
        public string? Description { get; set; }

        public virtual ICollection<Store> Stores { get; set; }
    }
}
