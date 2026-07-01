namespace E_CommerceAssignment.Domain.Entites.Basket
{
    public class BasketItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public string PictureUrl { get; set; } = default!;
        public int Quantity { get; set; }

    }
}
