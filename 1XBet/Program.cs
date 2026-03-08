namespace OneXBet;

public class Program
{
    public static void Main()
    {
        AuctionLot lot = new AuctionLot(200, "Старинная ваза");
        Biddler anton = new Biddler("Антон");
        Biddler dmitry = new Biddler("Дмитрий");
        Biddler alex = new Biddler("Алексей");
        lot.PriceChange += anton.OnPriceChanged;
        lot.PriceChange += dmitry.OnPriceChanged;
        lot.PriceChange += alex.OnPriceChanged;
        
        Console.WriteLine($"--- Аукцион начинается! Лот: '{lot.Name}'. Начальная цена: {lot.Price} --- ");
        lot.PlaceBid(anton, 1500);
        lot.PlaceBid(dmitry, 1700);
        lot.PlaceBid(alex, 1200);
    }
}