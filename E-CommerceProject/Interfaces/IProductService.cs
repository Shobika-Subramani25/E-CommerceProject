using E_CommerceProject.DTOs;

namespace E_CommerceProject.Interfaces
{
    public interface IProductService
    {
       

        Task<IEnumerable<ProductResponseDto>> FilterProductsAsync(ProductFilterRequestDto filter);
    }
}
