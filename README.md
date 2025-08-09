
dotnet restore
dotnet run
dotnet test

# MiniCatalogoReady
Projeto de exemplo em .NET 8 — API para Gerenciamento de Categorias e Produtos.
Inclui Swagger e FluentValidation.

## Como executar a API
A API esta trabalhando agora com toda a data armazenada na memoria, entao nao precisa ter integracao com SQLLite ou outros bancos de dados, so precisa probar desde o mesmo SWAGGER 

1. Abra um terminal e navegue até a pasta do projeto:
	```powershell
	cd src/MiniCatalogo
	dotnet restore
	dotnet run
	```

2. Acesse a documentação do Swagger em:
	http://localhost:5000/swagger/index.html


## Como executar os testes
1. Na raiz do repositório, execute:
    ```powershell
    cd .\tests\
    cd .\MiniCatalogo.Tests\
	dotnet test
	```

Isso executará todos os testes de unidade no projeto.