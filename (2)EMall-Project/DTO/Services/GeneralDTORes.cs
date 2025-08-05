namespace _2_EMall_Project.DTO.Services
{
    public class GeneralDTORes
    {
        public int ProductId { get; set; } 
        public string Name          { get; set; }
        public string Description   { get; set; }
        public string ImagePath     { get; set; }
        public string Price         { get; set; }
        public string Category   { get; set; }

        public int    CategoryId { get; set; }

        public string Store { get; set; }

        public int StoreId { get; set; }


    }
}
