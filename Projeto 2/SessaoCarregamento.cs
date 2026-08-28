namespace Projeto2
{
    public class SessaoCarregamento
    {
        public string Motorista { get; set; } = string.Empty
        public double CapacidadeBateria { get; set; }
        public double PorcentagemAtual {  get; set; }
        public double PotenciaCarregador {  get; set; }

    public double CalcularKwhFaltantes()
            double porcentagemFaltante = (100.0 - PorcentagemAtual) / 100.0;
            return CapacidadeBateria * porcentagemFaltante;










    }
}