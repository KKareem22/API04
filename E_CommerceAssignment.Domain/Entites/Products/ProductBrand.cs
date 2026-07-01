using E_CommerceAssignment.Domain.Common;

namespace E_CommerceAssignment.Domain.Entites.Products
{
    public class ProductBrand : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
    }
}
