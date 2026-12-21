# Racha Aí · Demo

> Um painel de divisão de despesas, feito em **C# e Blazor WebAssembly** para um projeto acadêmico.

**[Testar a demo](https://matheusvictorbarbosasoares-lang.github.io/racha-ai-demo/)** · **[Ver o código original](https://github.com/matheusvictorbarbosasoares-lang/ihcux-racha-ai-blazor)**

## Como testar

1. Abra a demo e digite **Viagem** na busca para encontrar o grupo de exemplo.
2. Use **+ Novo grupo** para criar o seu grupo.
3. Abra **Viagem** e simule **R$ 325,00**. A meta é de R$ 300,00: o cartão passa de vermelho para verde e indica que o valor foi arrecadado. Abaixo da meta, o cartão mostra quanto ainda falta.

Não precisa de login, instalação nem terminal. Nenhum dinheiro é enviado.

## Antes e depois

| Aspecto | Versão original | Demo revisada |
| --- | --- | --- |
| Painel | Resumo financeiro e cartões de grupos | Hierarquia mais clara e layout adaptado a telas pequenas |
| Busca | Filtro pelo nome do grupo | Aceita variações de acento e maiúsculas, conta os resultados e avisa quando não encontra nada |
| Valores | Totais fixos e saldo indicado por cores | Mesmos dados fictícios, com aviso e rótulos **A pagar** e **A receber** |
| Botão de adicionar | Elemento visual sem ação | Cria grupos com nome diretamente no painel |
| Lançamentos simulados | Não disponíveis | Cada grupo registra valores em reais e exibe o total simulado |
| Meta de arrecadação | Saldo a pagar estático | O cartão mostra quanto falta e fica verde ao atingir a meta |

## Implementação Blazor

- [`Dashboard.razor`](RachaAi/Pages/Dashboard.razor): resumo, busca, criação de grupos e registro de valores simulados.
- [`GrupoCard.razor`](RachaAi/Shared/GrupoCard.razor): o mesmo componente é reaproveitado para exibir cada grupo.
- [`app.css`](RachaAi/wwwroot/css/app.css): estilos do painel e adaptação ao celular.

Os pacotes do Blazor foram atualizados para a versão **10.0.16** nesta cópia, que é publicada como site estático no GitHub Pages.

## Rodar localmente

Com o SDK do **.NET 10** instalado, execute na raiz do repositório:

```bash
dotnet run --project RachaAi/RachaAi.csproj
```

Abra no navegador o endereço que aparecer em `Now listening on`.

---

A demo começa com dados fictícios. Os totais do painel são ilustrativos e não são recalculados com os valores lançados. Grupos criados e lançamentos ficam no navegador; não há backend, login nem pagamentos reais. A revisão visual e técnica teve auxílio de IA e foi feita em uma cópia separada, sem alterar o repositório original.
