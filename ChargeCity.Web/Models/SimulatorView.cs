namespace ChargeCity.Web.Models;
public sealed record SimulatorView(string Capacity, string Current, string Target, string Power, string Tariff, ChargingSession? Result, string? Error);
