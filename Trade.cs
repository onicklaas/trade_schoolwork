using System.Reflection.Metadata.Ecma335;

namespace App;

public class Trade
{

    public string Sender;
    public string Receiver;
    public TradeStatus Status;
    public string? offeredItemTrade;

    public Trade(string sender, string receiver, TradeStatus status, string offeredItemTrade)
    {
        Sender = sender;
        Receiver = receiver;
        Status = status;
        offeredItemTrade = offeredItemTrade;
    }
    public void ShowTrade()
    {
        Console.WriteLine($"Trade from {Sender} to {Receiver} - Status: {Status} - Item: {offeredItemTrade}");
    }
}