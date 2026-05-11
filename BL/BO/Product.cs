namespace BO;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DalFacade.DO.Category Category { get; set; }
    public double Price { get; set; }
    public int Stock { get; set; }
}
