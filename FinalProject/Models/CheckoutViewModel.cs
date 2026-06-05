namespace FinalProject.Models
{
    public class CheckoutViewModel
    {
        public string FullName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }

        public List<OrderProduct> CartItems { get; set; }
        public double TotalPrice { get; set; }
    }
}
