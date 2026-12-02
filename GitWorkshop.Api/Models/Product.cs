namespace GitWorkshop.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateOnly CreatedOnUtc { get; set; }//CreatedOn descriptive name
}