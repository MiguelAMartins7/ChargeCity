namespace Projeto2
{
    public class SessaoCarregamento
    {
        public string Motorista { get; set; } = string.Empty;
        public double CapacidadeBateria { get; set; }
        public double PorcentagemAtual { get; set; }
        public double PotenciaCarregador { get; set; }

        public double CalcularKwhFaltantes()
        {
            if (!double.IsFinite(CapacidadeBateria) || CapacidadeBateria <= 0)
                throw new ArgumentOutOfRangeException(nameof(CapacidadeBateria));
            if (!double.IsFinite(PorcentagemAtual) || PorcentagemAtual < 0 || PorcentagemAtual > 100)
                throw new ArgumentOutOfRangeException(nameof(PorcentagemAtual));

            double porcentagemFaltante = (100.0 - PorcentagemAtual) / 100.0;
            return CapacidadeBateria * porcentagemFaltante;
        }

        public double CalcularTempoEstimadoHoras()
        {
            if (!double.IsFinite(PotenciaCarregador) || PotenciaCarregador <= 0)
                throw new ArgumentOutOfRangeException(nameof(PotenciaCarregador));

            return CalcularKwhFaltantes() / PotenciaCarregador;
        }
    }
}
