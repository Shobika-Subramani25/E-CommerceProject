using E_CommerceProject.Data;
using E_CommerceProject.DTOs;
using E_CommerceProject.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace E_CommerceProject.Services
{
    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

       

        public async Task<IEnumerable<ProductResponseDto>> FilterProductsAsync(ProductFilterRequestDto filter)
        {
            var query = _context.Products.AsQueryable();

            // Category Filter
            if (filter.Categories != null && filter.Categories.Any())
            {
                query = query.Where(product =>
                    filter.Categories.Contains(product.Category));
            }

            // Minimum Price
            if (filter.MinPrice.HasValue)
            {
                query = query.Where(product =>
                    product.Price >= filter.MinPrice.Value);
            }

            // Maximum Price
            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(product =>
                    product.Price <= filter.MaxPrice.Value);
            }

            // Minimum Rating
            if (filter.MinimumRating.HasValue)
            {
                query = query.Where(product =>
                    product.Rating >= filter.MinimumRating.Value);
            }

            // Sorting
            query = filter.SortBy switch
            {
                "PriceLowToHigh" => query.OrderBy(product => product.Price),

                "TopRatedFirst" => query.OrderByDescending(product => product.Rating),

                _ => query
            };

            return await query
                .Select(product => new ProductResponseDto
                {
                    Id = product.Id,
                    Name = product.Name,
                    Category = product.Category,
                    Price = product.Price,
                    Rating = product.Rating,
                    ImageUrl = product.ImageUrl
                })
                .ToListAsync();
        }
    }
}
