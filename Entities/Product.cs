namespace TaskApi.Entities;

public class Product
{
    public int Id { get; set; }                
    public string Name { get; set; } = null!; 
    public decimal Price { get; set; }          
    public DateTime CreatedAtUtc { get; set; }  
}
