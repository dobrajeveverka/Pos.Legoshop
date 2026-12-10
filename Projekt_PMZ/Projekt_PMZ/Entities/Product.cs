namespace Projekt_PMZ.Entities
{
    public class Product
    {
       public int Id { get; set; }
       public string Name { get; set; } = string.Empty;
       public double Price { get; set; }
       public int StockQuantity { get; set; }
       public bool IsHidden { get; set; }
       public int PiecesCount { get; set; }
       public int Age { get; set; }
       public int CategoryId { get; set; }
    }
}
