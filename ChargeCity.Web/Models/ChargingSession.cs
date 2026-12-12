namespace ChargeCity.Web.Models;

public sealed record ChargingSession(double Capacity, double Current, double Target, double Power, double Tariff)
{
    public bool IsValid => double.IsFinite(Capacity) && Capacity > 0 && Capacity <= 1000
        && double.IsFinite(Current) && Current >= 0 && Current <= 100
        && double.IsFinite(Target) && Target >= Current && Target <= 100
        && double.IsFinite(Power) && Power >= 0.1 && Power <= 1000
        && double.IsFinite(Tariff) && Tariff >= 0 && Tariff <= 100;
    public double Energy => Capacity * (Target - Current) / 100;
    public double Hours => Energy / Power;
    public double Cost => Energy * Tariff;
}
