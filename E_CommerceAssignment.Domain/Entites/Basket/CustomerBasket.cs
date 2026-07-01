namespace E_CommerceAssignment.Domain.Entites.Basket
{
    public class CustomerBasket
    {
        public string Id { get; set; } = default!;
        public ICollection<BasketItem> BasketItems { get; set; } = [];

    }
}
