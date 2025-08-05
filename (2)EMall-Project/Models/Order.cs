using System;
using System.Collections.Generic;

namespace _2_EMall_Project.Models
{
    public partial class Order
    {
        public int OrderId { get; set; }
        public int? CartId { get; set; }
        public double? TotalPrice { get; set; }
        public int? ProviderUserId { get; set; }
        public bool? IsCompleted { get; set; }
        public DateTime? PaymentDate { get; set; }
        public string? PymentMethod { get; set; }
        public DateTime? SubmitedDate { get; set; }
        public string? Title { get; set; }
        public string? Notes { get; set; }

        public virtual Cart? Cart { get; set; }
    }
}
