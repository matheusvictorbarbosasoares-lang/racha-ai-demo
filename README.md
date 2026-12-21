# Racha Aí · Demo

> Um painel de divisão de despesas, feito em **C# e Blazor WebAssembly** para um projeto acadêmico.

**[Testar a demo](https://matheusvictorbarbosasoares-lang.github.io/racha-ai-demo/)** · **[Ver o código original](https://github.com/matheusvictorbarbosasoares-lang/ihcux-racha-ai-blazor)**

## Como testar

Abra a demo e digite **Viagem** na busca. A lista fica só com esse grupo. Limpe o campo para voltar aos quatro exemplos. Não precisa de login, instalação nem terminal.

## Antes e depois

| Aspecto | Versão original | Demo revisada |
| --- | --- | --- |
| Painel | Resumo financeiro e cartões de grupos | Hierarquia mais clara e layout adaptado a telas pequenas |
| Busca | Filtro pelo nome do grupo | Aceita variações de acento e maiúsculas, conta os resultados e avisa quando não encontra nada |
| Valores | Totais fixos e saldo indicado por cores | Mesmos dados fictícios, com aviso e rótulos **A pagar** e **A receber** |
| Botão de adicionar | Elemento visual sem ação | Removido para não sugerir um recurso que não existe |

## Implementação Blazor

- [`Dashboard.razor`](RachaAi/Pages/Dashboard.razor): resumo e filtro de grupos conforme a digitação.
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

Esta demo usa apenas dados fictícios. Os totais são ilustrativos e não são calculados a partir dos grupos; não há backend nem pagamentos. A revisão visual e técnica teve auxílio de IA e foi feita em uma cópia separada, sem alterar o repositório original.
