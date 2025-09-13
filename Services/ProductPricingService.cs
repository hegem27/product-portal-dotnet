namespace ProductPortal.Services
{
    public class ProductPricingService
    {
        private readonly decimal _vatRate;

        public ProductPricingService(decimal vatRate = 0.21m) // 21% VAT default
        {
            _vatRate = vatRate;
        }

        public decimal TotalWithVat(decimal price, decimal quantity)
        {
            var subtotal = price * quantity;
            return subtotal + (subtotal * _vatRate);
        }
    }
}
