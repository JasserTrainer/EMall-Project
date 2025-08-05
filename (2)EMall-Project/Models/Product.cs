using System;
using System.Collections.Generic;

namespace _2_EMall_Project.Models
{
    public partial class Product
    {
        public int ProductId { get; set; }
        public string? ImagePath { get; set; }
        public string? Description { get; set; }
        public int? StoreId { get; set; }
        public string? Name { get; set; }
        public double? Price { get; set; }
        public bool? IsHaveOffer { get; set; }
        public double? DiscountPercent { get; set; }
        public DateTime? EndDate { get; set; }
        public double? OfferPrice { get; set; }
        public int? Qtn { get; set; }

        public virtual Store? Store { get; set; }
    }
}
