# Racha Aí · Demo

> Um painel de divisão de despesas, feito em **C# e Blazor WebAssembly** para um projeto acadêmico.

**[Testar a demo](https://matheusvictorbarbosasoares-lang.github.io/racha-ai-demo/)** · **[Ver o código original](https://github.com/matheusvictorbarbosasoares-lang/ihcux-racha-ai-blazor)**

## Como testar

1. Abra a demo e digite **Viagem** na busca para encontrar o grupo de exemplo.
2. Em **+ Novo grupo**, escolha **A pagar**, **A receber** ou **Sem valor**. Nos dois primeiros, informe o valor inicial. Um grupo casual como Futebol não entra nos totais.
3. Abra **Viagem** e simule **R$ 325,00**. A meta é de R$ 300,00: o cartão passa de vermelho para verde e indica que o valor foi arrecadado. Abaixo da meta, o cartão mostra quanto ainda falta. Repare que o **Total a pagar** cai R$ 300,00; o excedente não abate outras contas.

4. Para limpar a lista, abra um grupo e escolha **Remover grupo**. A confirmação informa que o histórico desse grupo será apagado deste navegador. Atingir a meta não remove o grupo automaticamente.

Não precisa de login, instalação nem terminal. Nenhum dinheiro é enviado.

## Antes e depois

| Aspecto | Versão original | Demo revisada |
| --- | --- | --- |
| Painel | Resumo financeiro e cartões de grupos | Hierarquia mais clara e layout adaptado a telas pequenas |
| Busca | Filtro pelo nome do grupo | Aceita variações de acento e maiúsculas, conta os resultados e avisa quando não encontra nada |
| Valores | Totais fixos e saldo indicado por cores | Os totais a pagar e a receber somam apenas o que está pendente em todos os grupos. O saldo é a diferença entre eles |
| Botão de adicionar | Elemento visual sem ação | Cria grupos a pagar, a receber ou sem valor |
| Lançamentos simulados | Não disponíveis | Cada grupo registra valores em reais e exibe o total simulado |
| Liquidação | Saldo do grupo estático | O cartão mostra quanto falta pagar ou receber. Ao atingir o valor, fica verde |
| Remoção de grupos | Não disponível | Remoção manual com confirmação, inclusive para grupos que bateram a meta |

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

A demo começa com dados fictícios. Os totais do painel se atualizam conforme os lançamentos simulados; a busca não altera esses totais. Grupos criados e lançamentos ficam no navegador; não há backend, login nem pagamentos reais. A revisão visual e técnica teve auxílio de IA e foi feita em uma cópia separada, sem alterar o repositório original.
