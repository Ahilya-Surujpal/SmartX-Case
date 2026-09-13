namespace SmartX.Api.Models;
// Represents a power reading used for aggregate power calculations.
public class PowerReading
{
    public double Watts { get; set; }

    public PowerReading(double watts)
    {
        Watts = watts;
    }

    public static PowerReading operator +(PowerReading first, PowerReading second)
    {
        return new PowerReading(first.Watts + second.Watts);
    }
}