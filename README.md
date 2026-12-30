# Controle de Gastos Residenciais

API para organizar as finanças de uma casa: quem mora nela, o que entrou, o que saiu e o que ainda falta pagar.

> 🚧 Projeto em desenvolvimento.

## Como funciona

```mermaid
flowchart TD
    A[Cadastrar pessoas e categorias] --> B[Registrar despesas]
    A --> C[Registrar receitas]
    B --> D{Já foi paga?}
    D -- Não --> E[Fica pendente]
    D -- Sim --> F[Sai do caixa]
    C --> G[Entra no caixa]
    E --> H[Fluxo de caixa]
    F --> H
    G --> H
    H --> I[Relatório por período]
```

## Tecnologias

- C# e .NET 10
- ASP.NET Core Web API
- OpenAPI e Scalar para documentação e testes

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/pessoas` | Lista as pessoas cadastradas |
| POST | `/api/pessoas` | Cadastra uma pessoa |

Exemplo de cadastro:

```json
{
  "nome": "Maria",
  "dataNascimento": "1990-05-10"
}
```

Nesta etapa, os dados ficam em memória e são apagados quando a aplicação é encerrada.

## Como executar

Pré-requisito: [SDK do .NET 10](https://dotnet.microsoft.com/download)

```bash
git clone https://github.com/andrieleoliveira/controle-gastos-residenciais.git
cd controle-gastos-residenciais
dotnet run --project ControleGastos.Api --launch-profile https
```

Abra no navegador o endereço `https://localhost` exibido no terminal, com `/scalar` no final.

## Próximos passos

- [x] Entidades do domínio
- [x] Cadastro e listagem de pessoas
- [ ] Banco de dados
- [ ] Categorias, despesas e receitas
- [ ] Fluxo de caixa e relatório por período
- [ ] Testes automatizados
- [ ] Publicação na nuvem

## Autora

Desenvolvido por [Andriele Oliveira](https://github.com/andrieleoliveira).
