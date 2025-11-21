namespace Fintranet.Domain;

public class TollRate
{
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
    public int Amount { get; set; }
}