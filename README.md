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

## Versão web — extensão de portfólio

Aplicação ASP.NET Core MVC desenvolvida com auxílio de IA, mantendo o exercício original em console intacto. O simulador aceita capacidade, carga atual e desejada, potência e tarifa de energia, calculando energia, tempo e custo no servidor. A interface responsiva apresenta uma barra visual de carga e validação de dados. Não utiliza banco de dados ou credenciais.

Execute na raiz do repositório:

```bash
dotnet run --project ChargeCity.Web --urls http://localhost:5080
```

Abra http://localhost:5080. Caso de referência: 60 kWh, 40% a 100%, 7,2 kW, R$ 0,90/kWh → 36 kWh, 5 horas e R$ 32,40. Em 12/12/2026, o autor confirmou que a versão web compilou e funcionou localmente. A execução do console também foi confirmada. Não foram documentados testes automatizados ou testes exaustivos de entradas inválidas.
