using BikeRentalSystem.Models;
using System.ComponentModel.DataAnnotations.Schema;
public class Rental
{
    public int RentalId { get; set; }

    public int UserId { get; set; }

    public int BikeId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public decimal TotalPrice { get; set; }

    public bool IsReturned { get; set; }

    public Bike Bike { get; set; }

    [NotMapped]
    public int Hours { get; set; }

    public User User { get; set; }
}