namespace RestaurantManagementSystem.Models
{
    public class RestaurantTable
    {
        public int Id { get; set; }
        public string TableNumber { get; set; }   // e.g. T1, T2, VIP-1
        public int Capacity { get; set; }         // number of seats
        public string Status { get; set; }        // Free, Occupied, Reserved
    }
}
