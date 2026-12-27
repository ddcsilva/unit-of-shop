# UnitOfShop · Unit of Work com ASP.NET Core

[![Build e testes](https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET/actions/workflows/ci.yml/badge.svg)](https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET/actions/workflows/ci.yml)

O que acontece com o cadastro do cliente se o banco recusar o pedido? Nesta API, os dois registros fazem parte da mesma transação. Se o número do pedido já existir, o SQLite rejeita a operação e o novo cliente também fica fora do banco.

Este projeto de estudo em **C# e .NET 10** demonstra os padrões **Repository** e **Unit of Work** com Entity Framework Core. O exemplo original é de [janeiro de 2023](https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET/commit/44f186b).

## Executar localmente

Com o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) instalado, execute no terminal os comandos abaixo.

```bash
git clone https://github.com/ddcsilva/Exemplo-Unit-of-Work-ASPNET.git
cd Exemplo-Unit-of-Work-ASPNET
dotnet run --project UnitOfShop
```

Abra o [Swagger UI](http://localhost:5000/swagger) para testar as rotas. A aplicação cria o arquivo `UnitOfShop/unitofshop.db` na primeira execução e preserva os dados entre reinicializações. O SQLite dispensa a instalação de um servidor de banco de dados.

## Ver o rollback na prática

**1. Crie um pedido.** No Swagger, abra `POST /v1/pedidos` e execute o exemplo preenchido. Se preferir, use outro terminal.

```bash
curl -i http://localhost:5000/v1/pedidos \
  -H 'Content-Type: application/json' \
  -d '{"numero":"PED-001","nomeCliente":"Ana Lima"}'
```

A API retorna `201 Created`. O cabeçalho `Location` indica onde consultar o pedido. Em um banco vazio, a resposta é a seguinte.

```json
{
  "id": 1,
  "numero": "PED-001",
  "cliente": { "id": 1, "nome": "Ana Lima" }
}
```

**2. Repita o número com outro cliente.** O índice único em `Pedidos.Numero` força uma falha durante a gravação.

```bash
curl -i http://localhost:5000/v1/pedidos \
  -H 'Content-Type: application/json' \
  -d '{"numero":"PED-001","nomeCliente":"Bruno Reis"}'
```

A API retorna `409 Conflict` com a mensagem “Já existe um pedido com esse número.”

**3. Confira os dados gravados.** O pedido continua associado a Ana. Bruno não aparece na lista de clientes.

```bash
curl http://localhost:5000/v1/pedidos/1
curl http://localhost:5000/v1/clientes
```

Para repetir a demonstração, use outro número nas duas requisições e consulte o ID retornado na primeira. Cada pedido aceito cria um novo cliente, mesmo que o nome já exista.

## Como a transação funciona

O [PedidoService](UnitOfShop/Services/PedidoService.cs) coordena os dois [repositórios](UnitOfShop/Repositories). Ambos recebem a mesma instância de [DataContext](UnitOfShop/Data/DataContext.cs) durante a requisição.

```csharp
clientes.Adicionar(cliente);
pedidos.Adicionar(pedido);
await unitOfWork.CommitAsync(cancellationToken);
```

Os repositórios registram as alterações no contexto. A [UnitOfWork](UnitOfShop/Data/UnitOfWork.cs) chama `SaveChangesAsync` uma única vez. O EF Core executa os dois comandos de inserção em uma transação e a reverte se um deles falhar.

O próprio `DbContext` já implementa o padrão Unit of Work. Aqui, a interface `IUnitOfWork` deixa explícito o ponto de confirmação e mantém os detalhes do SQLite fora do serviço.

## Rotas

| Método e rota | Operação | Respostas |
| --- | --- | --- |
| `POST /v1/pedidos` | Cadastra cliente e pedido | `201` criado, `400` dados inválidos, `409` número repetido |
| `GET /v1/pedidos/{id}` | Consulta o pedido com seu cliente | `200` encontrado, `404` inexistente |
| `GET /v1/clientes` | Lista os clientes em ordem de cadastro | `200` com a lista |

Os campos `numero` e `nomeCliente` são obrigatórios e aceitam até 40 e 120 caracteres, respectivamente. A API remove espaços nas extremidades e diferencia maiúsculas de minúsculas no número do pedido.

## Testes de integração

```bash
dotnet test
```

Os [testes com xUnit](UnitOfShop.Tests/PedidosTests.cs) exercitam a API via HTTP com um arquivo SQLite temporário por caso. O teste de duplicidade consulta os dados após o conflito para confirmar que a segunda tentativa não deixou um cliente sem pedido.

## Referências para estudo

- [ASP.NET Core APIs – Repository Pattern e Unit of Work](https://www.youtube.com/watch?v=HdsRpSK4PUg), de André Baltieri
- [Transações no Entity Framework Core](https://learn.microsoft.com/pt-br/ef/core/saving/transactions), da Microsoft
