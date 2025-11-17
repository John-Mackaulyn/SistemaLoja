# 🛒 SistemaLoja - API REST 

Uma API simples desenvolvida em **.NET 8**, tendo como objetivo de demonstrar conhecimento em criação de APIs REST usando ASP.NET Core, o sistema tem múltiplas APIs independentes sendo elas:

- **ApiAutenticacao** – Registro e login de usuários, geração de token JWT;
- **ApiClientes** – CRUD de clientes;
- **ApiProdutos** – CRUD de produtos;
- **ApiPedidos** – CRUD de pedidos.

## Tecnologias utilizadas

- ASP.NET Core 8;
- Entity Framework Core;
- SQL Server / SQLite;
- JWT (JSON Web Token);
- Swagger (OpenAPI).


## Estrutura da solução
```text
SistemaLoja/
 ├── ApiAutenticacao/   # API para autenticação (login/registro com JWT)
 ├── ApiClientes/       # API de CRUD de clientes
 ├── ApiProdutos/       # API de CRUD de produtos
 ├── ApiPedidos/        # API de CRUD de pedidos
 └── README.md
```

## 📄 Licença
Projeto aberto para fins de estudo.