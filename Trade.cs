using System.Reflection.Metadata.Ecma335;

namespace App;

public class Trade
{

    public string Sender;
    public string Receiver;
    public TradeStatus Status;
    public List<Items> Item = new List<Items>();

    public Trade(string sender, string receiver, TradeStatus status)
    {
        Sender = sender;
        Receiver = receiver;
        Status = status;
    }
    public void ShowTrade()
    {
        Console.WriteLine($"Trade from {Sender} to {Receiver} - Status: {Status}");
        Console.WriteLine("Items in trade: ");
        foreach (Items i in Item)
        {
            i.ShowInfo();
        }
    }
}