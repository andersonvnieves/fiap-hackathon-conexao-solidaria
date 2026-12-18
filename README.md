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




docker network create conexao-solidaria-net

# Se o container kafka atual não estiver nessa rede:
docker rm -f kafka
docker run -d \
  --name kafka \
  --network conexao-solidaria-net \
  -p 9092:9092 \
  -p 29092:29092 \
  -p 9093:9093 \
  -e KAFKA_NODE_ID=1 \
  -e KAFKA_PROCESS_ROLES=broker,controller \
  -e KAFKA_LISTENERS=PLAINTEXT://0.0.0.0:9092,EXTERNAL://0.0.0.0:29092,CONTROLLER://0.0.0.0:9093 \
  -e KAFKA_ADVERTISED_LISTENERS=PLAINTEXT://kafka:9092,EXTERNAL://localhost:29092 \
  -e KAFKA_CONTROLLER_LISTENER_NAMES=CONTROLLER \
  -e KAFKA_LISTENER_SECURITY_PROTOCOL_MAP=CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT,EXTERNAL:PLAINTEXT \
  -e KAFKA_INTER_BROKER_LISTENER_NAME=PLAINTEXT \
  -e KAFKA_CONTROLLER_QUORUM_VOTERS=1@kafka:9093 \
  -e KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR=1 \
  -e KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR=1 \
  -e KAFKA_TRANSACTION_STATE_LOG_MIN_ISR=1 \
  -e CLUSTER_ID=MkU3OEVBNTcwNTJENDM2Qk \
  apache/kafka:latest



docker rm -f debezium-connect
docker run -d \
  --name debezium-connect \
  --network conexao-solidaria-net \
  -p 8083:8083 \
  -e BOOTSTRAP_SERVERS=kafka:9092 \
  -e GROUP_ID=conexao-solidaria-connect \
  -e CONFIG_STORAGE_TOPIC=connect_configs \
  -e OFFSET_STORAGE_TOPIC=connect_offsets \
  -e STATUS_STORAGE_TOPIC=connect_statuses \
  -e CONFIG_STORAGE_REPLICATION_FACTOR=1 \
  -e OFFSET_STORAGE_REPLICATION_FACTOR=1 \
  -e STATUS_STORAGE_REPLICATION_FACTOR=1 \
  -e KEY_CONVERTER=org.apache.kafka.connect.json.JsonConverter \
  -e VALUE_CONVERTER=org.apache.kafka.connect.json.JsonConverter \
  -e KEY_CONVERTER_SCHEMAS_ENABLE=false \
  -e VALUE_CONVERTER_SCHEMAS_ENABLE=false \
  -e KAFKA_HEAP_OPTS="-Xms512m -Xmx2g" \
  quay.io/debezium/connect:3.0




#Temporario, tentar habilitar isso via migration

USE DB_CAMPANHAS;
GO
EXEC sys.sp_cdc_enable_db;
GO



USE DB_CAMPANHAS;
GO
EXEC sys.sp_cdc_enable_table
    @source_schema = N'dbo',
    @source_name   = N'IntencoesDoacao',
    @role_name     = NULL,
    @supports_net_changes = 1;
GO


docker exec -it sql2025 /opt/mssql/bin/mssql-conf set sqlagent.enabled true
docker restart sql2025


curl -X POST http://localhost:8083/connectors \
  -H "Content-Type: application/json" \
  -d '{
    "name": "sqlserver-doacoes-cdc",
    "config": {
      "connector.class": "io.debezium.connector.sqlserver.SqlServerConnector",
      "tasks.max": "1",
      "database.hostname": "host.docker.internal",
      "database.port": "1433",
      "database.user": "sa",
      "database.password": "zoknaw-tesgoc-2gAkpi",
      "database.names": "DB_CAMPANHAS",
      "database.encrypt": "false",
      "topic.prefix": "conexao-solidaria.cdc",
      "table.include.list": "dbo.IntencoesDoacao",
      "schema.history.internal.kafka.bootstrap.servers": "kafka:9092",
      "schema.history.internal.kafka.topic": "schema-changes.doacoes",
      "decimal.handling.mode": "string"
    }
  }'

curl -s http://localhost:8083/connectors/sqlserver-doacoes-cdc/status | jq .

# mudar o topico

docker stop debezium-connect
docker exec -it kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --delete --topic connect_configs || true
docker exec -it kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --delete --topic connect_offsets || true
docker exec -it kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server localhost:9092 --delete --topic connect_statuses || true

for topic in connect_configs connect_offsets connect_statuses; do
  docker exec -it kafka /opt/kafka/bin/kafka-topics.sh \
    --bootstrap-server localhost:9092 \
    --create \
    --topic "$topic" \
    --partitions 1 \
    --replication-factor 1 \
    --config cleanup.policy=compact
done

docker start debezium-connect
sleep 15
curl -s http://localhost:8083/connectors | jq .

#Reenviar conector CDC
curl -X POST http://localhost:8083/connectors \
  -H "Content-Type: application/json" \
  -d '{
    "name": "sqlserver-doacoes-cdc",
    "config": {
      "connector.class": "io.debezium.connector.sqlserver.SqlServerConnector",
      "tasks.max": "1",
      "database.hostname": "host.docker.internal",
      "database.port": "1433",
      "database.user": "sa",
      "database.password": "zoknaw-tesgoc-2gAkpi",
      "database.names": "DB_CAMPANHAS",
      "database.encrypt": "false",
      "topic.prefix": "conexao-solidaria.cdc",
      "table.include.list": "dbo.IntencoesDoacao",
      "schema.history.internal.kafka.bootstrap.servers": "kafka:9092",
      "schema.history.internal.kafka.topic": "schema-changes.doacoes",
      "decimal.handling.mode": "string"
    }
  }'






# Somente o Kafka
docker run -d \
  --name kafka \
  -p 9092:9092 \
  -p 9093:9093 \
  -e KAFKA_NODE_ID=1 \
  -e KAFKA_PROCESS_ROLES=broker,controller \
  -e KAFKA_LISTENERS=PLAINTEXT://0.0.0.0:9092,CONTROLLER://0.0.0.0:9093 \
  -e KAFKA_ADVERTISED_LISTENERS=PLAINTEXT://localhost:9092 \
  -e KAFKA_CONTROLLER_LISTENER_NAMES=CONTROLLER \
  -e KAFKA_LISTENER_SECURITY_PROTOCOL_MAP=CONTROLLER:PLAINTEXT,PLAINTEXT:PLAINTEXT \
  -e KAFKA_CONTROLLER_QUORUM_VOTERS=1@localhost:9093 \
  -e KAFKA_OFFSETS_TOPIC_REPLICATION_FACTOR=1 \
  -e KAFKA_TRANSACTION_STATE_LOG_REPLICATION_FACTOR=1 \
  -e KAFKA_TRANSACTION_STATE_LOG_MIN_ISR=1 \
  -e CLUSTER_ID=MkU3OEVBNTcwNTJENDM2Qk \
  apache/kafka:latest
