namespace OneXBet;

public class Biddler
{
    public string Name { get; }

    public Biddler(string name)
    {
        Name = name;
    }
    
    public void OnPriceChanged(Biddler sender, string auctionName, decimal bet)
    {
        if (sender.Name != Name)
        {
            Console.WriteLine($"[{Name}] Новая ставка на '{auctionName}' - {bet} (от {sender.Name})");
        }
    }
}