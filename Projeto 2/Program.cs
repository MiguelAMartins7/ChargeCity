using Projeto2;

// Exemplo fictício para demonstrar o modelo de sessão de recarga.
var sessao = new SessaoCarregamento
{
    Motorista = "Motorista de demonstração",
    CapacidadeBateria = 60,
    PorcentagemAtual = 40,
    PotenciaCarregador = 7.2
};

Console.WriteLine("ChargeCity — Simulador de recarga");
Console.WriteLine($"Energia faltante: {sessao.CalcularKwhFaltantes():F2} kWh");
Console.WriteLine($"Tempo estimado: {sessao.CalcularTempoEstimadoHoras():F2} horas");
Console.WriteLine("Estimativa idealizada: não considera perdas nem variações de potência.");
