# Cadastro de usuários

Aplicação CRUD (criar, listar, editar e excluir) feita com ASP.NET Core 8, Entity Framework Core e MySQL, com uma tela em HTML e JavaScript.

## Funcionalidades

- Cadastro, edição e exclusão de usuários
- Busca por nome ou email
- Senhas armazenadas com hash
- Bloqueio de email repetido

## Requisitos

- .NET 8 SDK
- MySQL em execução

## Como rodar

Na pasta `CrudProjeto`, configure a conexão com o banco (só na primeira vez):

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=CrudUsuarios;Uid=root;Pwd=SUA_SENHA;"
```

Depois execute:

```bash
dotnet run
```

Abra http://localhost:8080. O banco e a tabela são criados automaticamente, caso não existam.

## Rotas da API

| Método | Rota | O que faz |
|---|---|---|
| GET | `/api/usuarios` | Lista os usuários |
| GET | `/api/usuarios/{id}` | Busca por id |
| POST | `/api/usuarios` | Cadastra |
| PUT | `/api/usuarios/{id}` | Atualiza |
| DELETE | `/api/usuarios/{id}` | Exclui |

A documentação interativa fica em http://localhost:8080/swagger.

## Estrutura

- `Controllers/`: rotas da API
- `Models/`: dados do usuário
- `Data/`: conexão com o banco
- `wwwroot/`: tela da aplicação
