namespace RestaurantManagementSystem.Models
{
    public class MenuCategory
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // For combo boxes etc.
        public override string ToString()
        {
            return Name;
        }
    }
}
