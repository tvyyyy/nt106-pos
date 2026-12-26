namespace BobaShop.Domain.Entities;

public class DiningTable
{
    public string Area { get; set; } = string.Empty;
    public string? Note { get; set; }
    public bool IsReserved { get; set; }
    public int TableID { get; set; }
    public string TableNumber { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
