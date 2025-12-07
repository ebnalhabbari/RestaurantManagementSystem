namespace RestaurantManagementSystem.Models
{
    public class MenuItem
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; }  // will come from a JOIN

        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }
    }
}
