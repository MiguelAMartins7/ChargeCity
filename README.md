# ChargeCity — Simulação de recarga elétrica

Exercício acadêmico em C# e .NET 10 para praticar programação orientada a objetos e cálculos de uma sessão de recarga de veículo elétrico.

## Funcionalidades

- Modelagem de uma sessão de recarga.
- Cálculo da energia necessária para atingir 100% da bateria.
- Estimativa idealizada do tempo de recarga em potência constante.
- Validação de capacidade, porcentagem e potência.
- Demonstração por console com valores fictícios.

## Executar

Com o SDK .NET 10 instalado, abra a solução no Visual Studio ou execute na raiz:

```sh
dotnet run --project "Projeto 2/Projeto 2.csproj"
```

O exemplo usa bateria de 60 kWh, carga inicial de 40% e potência de 7,2 kW. Resultado esperado: 36 kWh e 5 horas.

## Estado

O código original parcial foi preservado na branch `backup-original`. A sintaxe da classe foi corrigida e uma demonstração por console foi acrescentada durante a recuperação do projeto. Em 12/12/2026, o autor confirmou a compilação e execução local com o SDK .NET 11.0.100, obtendo os resultados esperados de 36 kWh e 5 horas. Os demais cenários e entradas inválidas ainda não foram testados manualmente. Não é um sistema completo de gerenciamento de recargas e não foi projetado para estimar recargas reais com precisão.
