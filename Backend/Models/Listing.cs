namespace Backend.Models
{
    public class Listing
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Currency { get; set; } = "TL"; 
        public string Type { get; set; } = "Satılık"; // Satılık, Kiralık
        public string Category { get; set; } = "House"; // House, Apartment, Land
        public string Location { get; set; } = string.Empty;
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        public double AreaSqM { get; set; }
        public List<string> ImageUrls { get; set; } = new();
        public bool IsFeatured { get; set; }
        
        // New Fields
        public int BuildingAge { get; set; }
        public int FloorNumber { get; set; }
        public string HeatingType { get; set; } = "Belirtilmemiş";
        public bool IsFurnished { get; set; }
        public DateTime ListingDate { get; set; } = DateTime.Now;
    }
}
