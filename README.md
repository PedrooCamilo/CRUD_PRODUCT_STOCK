# Desafio .NET API REST - Gestão de Estoque

API REST desenvolvida em .NET 9 como solução para um desafio de back-end. A aplicação gerencia Categorias e Produtos em um relacionamento 1:N, utilizando Entity Framework Core para persistência de dados em um banco PostgreSQL.


## Tecnologias Utilizadas

* **[ASP.NET Core 9](https://dotnet.microsoft.com/pt-br/apps/aspnet)**
* **[Entity Framework Core 9](https://learn.microsoft.com/pt-br/ef/core/)**
* **[PostgreSQL](https://www.postgresql.org/)** (Banco de Dados)
* **[xUnit](https://xunit.net/)** (Framework de Testes)
* **[Swagger/OpenAPI](https://swagger.io/)** (Documentação da API)

## Como Executar o Projeto

### Pré-requisitos

* [.NET 9 SDK](https://dotnet.microsoft.com/pt-br/download/dotnet/9.0)
* [Git](https://git-scm.com/)
* Um servidor PostgreSQL em execução.
* Um editor de código.

### Passos

1.  **Clone o repositório:**
    git clone [URL-DO-SEU-REPOSITORIO-AQUI]
    cd [NOME-DA-PASTA-DO-REPOSITORIO]

2.  **Configure a Conexão com o Banco de Dados:**
    * Certifique-se de que você tem um banco de dados criado no PostgreSQL.
    * Abra o arquivo `Desafio/appsettings.Development.json`.
    * Altere a `ConnectionString` "DefaultConnection" com suas credenciais do PostgreSQL:
        ```json
        "ConnectionStrings": {
          "DefaultConnection": "Host=localhost;Port=5432;Database=MinhaApiDb;Username=seu_usuario;Password=sua_senha"
        },
        ```

3.  **Aplique as Migrations:**
    Este comando criará as tabelas `Categorias` e `Produtos` no seu banco de dados.
    ```bash
    # Navegue até a pasta do projeto da API
    cd Desafio
    
    # Execute o comando
    dotnet ef database update
    ```

4.  **Execute a Aplicação:**
    ```bash
    # Ainda na pasta 'Desafio'
    dotnet run
    ```
    A API estará em execução e acessível em `http://localhost:5113` (ou outra porta definida no `launchSettings.json`).

5.  **Acesse a Documentação Swagger:**
    Com a aplicação rodando, abra o seu navegador e acesse:
    [http://localhost:5113/swagger](http://localhost:5113/swagger)

## Executando os Testes

Para rodar todos os testes automatizados do projeto, execute o seguinte comando na **pasta raiz da solução**:

```bash
dotnet test
```

## Autor

**Pedro Camilo**
