namespace OneXBet;

public class AuctionLot
{
    public decimal Price{ get; private set; }
    public string Name{ get; }
    
    public delegate void Auction(Biddler sender, string auctionName, decimal bet);
    public event Auction PriceChange;

    public AuctionLot(decimal price, string name)
    {
        Price = price;
        Name = name;
    }
    
    public void PlaceBid(Biddler biddler, decimal newPrice)
    {
        if (newPrice < Price)
        {
            Console.WriteLine($"\nСтавка {biddler.Name} меньше текущей. Ставка не принята.");
        }
        else
        {
            Console.WriteLine($"\n{biddler.Name} делает ставку: {newPrice}");
            Price = newPrice;
            PriceChange(biddler, Name, newPrice);
        }
    }
}