namespace E_CommerceProject.DTOs
{
    public class ProductFilterRequestDto
    {
        public List<string>? Categories { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public int? MinimumRating { get; set; }

        public string? SortBy { get; set; }
    }
}
