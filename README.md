# Conexão Solidária

Plataforma desenvolvida para o Hackathon FIAP (**ONG Esperança Solidária**) em arquitetura de monorepo .NET 10 orientada a microsserviços, workers assíncronos e SPA em Blazor WebAssembly. O sistema organiza o gerenciamento de usuários e autenticação, campanhas solidárias, registro e processamento assíncrono de doações e materialização de arrecadações.

## Arquitetura e Componentes

A arquitetura prevista no desenho em [`docs/Arquitetura/ONG Esperança Solidária - Desenho da Arquitetura.drawio.png`](docs/Arquitetura/ONG%20Esperan%C3%A7a%20Solid%C3%A1ria%20-%20Desenho%20da%20Arquitetura.drawio.png) contempla API Gateway (Kong), microsserviços REST, workers integrados via Kafka, bancos SQL Server isolados por domínio e observabilidade com Prometheus, Loki e Grafana.

### Aplicações no Monorepo (`src/`)

| Aplicação | Caminho | Tipo | Responsabilidade |
| --- | --- | --- | --- |
| **UsuarioService** | `src/UsuarioService/` | WebAPI (.NET 10) | Cadastro, autenticação via ASP.NET Identity, emissão de JWT e consulta de usuários. |
| **CompanhaService** | `src/CompanhaService/` | WebAPI (.NET 10) | Serviço de gerenciamento de campanhas (em estrutura inicial). |
| **DoacaoService** | `src/DoacaoService/` | WebAPI (.NET 10) | Serviço de registro de doações (em estrutura inicial). |
| **MaterializadorArrecadacaoService** | `src/MaterializadorArrecadacaoService/` | Worker (.NET 10) | Worker para materialização de arrecadações (em estrutura inicial). |
| **ProcessadorDoacaoService** | `src/ProcessadorDoacaoService/` | Worker (.NET 10) | Worker para processamento de doações (em estrutura inicial). |
| **ConexaoSolidariaSPA** | `src/ConexaoSolidariaSPA/` | Blazor WASM + MudBlazor (.NET 10) | Aplicação web frontend (SPA). |

### Projetos do `UsuarioService`

## Pré-requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/);
- SQL Server acessível na porta `1433` (local ou via contêiner/Kubernetes);
- Docker e Kubernetes (`kubectl`) para execução em contêineres e aplicação dos manifestos em `infra/k8s/`.

## Configuração local

O perfil `Development` do `UsuarioService` utiliza `src/UsuarioService/br.com.conexao-solidaria.UsuarioService.WebAPI/appsettings.Development.json`. Para sobrescrever configurações sensíveis via variáveis de ambiente no PowerShell:

```powershell
$env:ConnectionStrings__Default = "Server=localhost,1433;Database=DB_USUARIOS;User Id=sa;Password=<SENHA>;TrustServerCertificate=True;"
$env:Jwt__Issuer = "conexao-solidaria"
$env:Jwt__Audience = "conexao-solidaria-webapp"
$env:Jwt__Key = "<CHAVE_JWT_COM_32_OU_MAIS_BYTES>"
$env:Jwt__TokenTtlInMinutes = "30"
```

## Executar localmente

### UsuarioService

Na raiz do repositório:

```powershell
dotnet restore .\src\UsuarioService\br.com.conexao-solidaria.UsuarioService.WebAPI.slnx
dotnet run --project .\src\UsuarioService\br.com.conexao-solidaria.UsuarioService.WebAPI\br.com.conexao-solidaria.UsuarioService.WebAPI.csproj --launch-profile http
```

A API atende em `http://localhost:5159` (ou `https://localhost:7171;http://localhost:5159` com `--launch-profile https`) e expõe o documento OpenAPI em `http://localhost:5159/openapi/v1.json` no ambiente `Development`. As migrations do `UsuarioDbContext` e o seed das roles (`Gestor` e `Doador`) são executados automaticamente na inicialização.

### ConexaoSolidariaSPA

```powershell
dotnet restore .\src\ConexaoSolidariaSPA\br.com.conexao-solidaria.SPA.slnx
dotnet run --project .\src\ConexaoSolidariaSPA\br.com.conexao-solidaria.SPA\br.com.conexao-solidaria.SPA.csproj --launch-profile http
```

A SPA atende em `http://localhost:5291` (`https://localhost:7046;http://localhost:5291` no perfil `https`).

## Endpoints principais (`UsuarioService`)

| Método | Rota | Descrição | Acesso |
| --- | --- | --- | --- |
| `POST` | `/auth/signup` | Registra um novo usuário com perfil `Doador`. | Público |
| `POST` | `/auth/signin` | Autentica o usuário e retorna o token JWT. | Público |
| `GET` | `/usuario/{id}` | Consulta os dados de um usuário pelo `Id` (`Guid`). | Público |

## Testes

Para executar os testes unitários do `UsuarioService` (`Domain.UnitTests` e `Application.UnitTests`):

```powershell
dotnet test .\src\UsuarioService\br.com.conexao-solidaria.UsuarioService.WebAPI.slnx
```

## Contêiner

Na pasta `src/UsuarioService/br.com.conexao-solidaria.UsuarioService.WebAPI`:

```powershell
docker build -t fiap-conexao-solidaria-usuario-service:latest -f Dockerfile .
docker run --rm -p 8080:8080 `
  -e ConnectionStrings__Default="Server=<HOST>,1433;Database=DB_USUARIOS;User Id=sa;Password=<SENHA>;TrustServerCertificate=True;" `
  -e Jwt__Issuer="conexao-solidaria" `
  -e Jwt__Audience="conexao-solidaria-webapp" `
  -e Jwt__Key="<CHAVE_JWT>" `
  -e Jwt__TokenTtlInMinutes="30" `
  fiap-conexao-solidaria-usuario-service:latest
```

## Kubernetes

Os manifestos disponíveis em `infra/k8s/` criam os namespaces (`applications`, `databases`, `brokers`, `observability`), o banco SQL Server do serviço de usuários (`db-usuarios-service` na porta `1433`) e a API `usuarios-api` (exposta via `NodePort` na porta `30080`, com anotações para coleta Prometheus em `/metrics` na porta `8080`):

```powershell
kubectl apply -f infra\k8s\01-namespaces\namespaces.yml
kubectl apply -f infra\k8s\03-databases-and-brokers\db-usuarios-stack.yml
kubectl apply -f infra\k8s\04-apps\usuarios-service-stack.yml
```

## Documentação e Wireframes

- Desenho da arquitetura: [`docs/Arquitetura/ONG Esperança Solidária - Desenho da Arquitetura.drawio.png`](docs/Arquitetura/ONG%20Esperan%C3%A7a%20Solid%C3%A1ria%20-%20Desenho%20da%20Arquitetura.drawio.png)
- Wireframes: [`docs/Wireframes/`](docs/Wireframes/)



aws cloudformation create-stack \
  --stack-name conexao-solidaria-ecr-stack \
  --template-body file://infra/cloudformation/ecr-stack.yml \
  --region sa-east-1
