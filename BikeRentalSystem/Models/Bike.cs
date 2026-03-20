using System.ComponentModel.DataAnnotations;

namespace BikeRentalSystem.Models
{
    public class Bike
    {
        [Key]
        public int BikeId { get; set; }

        public string BikeName { get; set; }

        public string Brand { get; set; }

        public decimal PricePerHour { get; set; }

        public bool IsAvailable { get; set; }
    }
}