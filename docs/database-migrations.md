# Migrações do banco de dados

O Entity Framework Core usa dois projetos neste repositório:

- `Skill-Schedule-API.Infra` contém o `DatabaseContext`, o mapeamento e as migrations.
- `Skill-Schedule-API/Skill-Schedule-API` é o projeto de inicialização. Ele fornece a configuração e contém a dependência de tooling `Microsoft.EntityFrameworkCore.Design`.

Mantenha `Microsoft.EntityFrameworkCore.Design` somente no projeto de inicialização. Não adicione outra versão desse pacote à Infra: isso pode fazer a Infra ser compilada contra uma versão do EF Core diferente daquela carregada pela API. Ao atualizar o EF Core, alinhe as versões compatíveis do pacote Design e do provider Npgsql e execute `dotnet clean` seguido de `dotnet restore`.

Em `Development`, a API executa automaticamente todas as migrations pendentes antes de disponibilizar os endpoints. Se a conexão ou a migration falhar, a API não inicia e registra o erro. Em outros ambientes, aplique as migrations explicitamente como parte do deployment.

Execute os comandos abaixo na raiz do repositório.

## Executar com o perfil HTTP

O perfil `http` executa a API na máquina e usa o PostgreSQL definido pelo Docker Compose.

Crie o arquivo local de variáveis e inicie somente o banco:

```powershell
Copy-Item .\Skill-Schedule-API\.env.example .\Skill-Schedule-API\.env
docker compose --env-file .\Skill-Schedule-API\.env -f .\Skill-Schedule-API\docker-compose.yml up -d postgres
```

Configure a API com os mesmos valores do `.env` e inicie o perfil:

```powershell
dotnet user-secrets set "ConnectionStrings:skillschedule" "Host=localhost;Port=5432;Database=skillschedule;Username=skillschedule;Password=skillschedule-local-only" --project .\Skill-Schedule-API\Skill-Schedule-API\SkillScheduleAPI.csproj
dotnet run --project .\Skill-Schedule-API\Skill-Schedule-API\SkillScheduleAPI.csproj --launch-profile http
```

Valide `http://localhost:5228/health` e execute as requisições em `Skill-Schedule-API/Skill-Schedule-API/SkillScheduleAPI.http`.

## Executar com Docker Compose

Depois de criar o `.env`, suba a API e o banco. O Compose aguarda o healthcheck do PostgreSQL; em seguida, a API aplica as migrations e escuta na porta definida por `API_HTTP_PORT`:

```powershell
docker compose --env-file .\Skill-Schedule-API\.env -f .\Skill-Schedule-API\docker-compose.yml up --build
```

Com os valores do exemplo, a API responde em `http://localhost:8080`.

## Executar com Aspire

O AppHost injeta automaticamente a conexão do recurso `skillschedule` e aguarda o banco ficar disponível. A API então aplica as migrations antes de iniciar:

```powershell
dotnet user-secrets set "Parameters:username" "skillschedule" --project .\Skill-Schedule-API\Skill-Schedule-API.AppHost\SkillScheduleAPI.AppHost.csproj
dotnet user-secrets set "Parameters:password" "skillschedule-local-only" --project .\Skill-Schedule-API\Skill-Schedule-API.AppHost\SkillScheduleAPI.AppHost.csproj
dotnet run --project .\Skill-Schedule-API\Skill-Schedule-API.AppHost\SkillScheduleAPI.AppHost.csproj --launch-profile http
```

Use o dashboard do Aspire para abrir a API e o PgWeb. O volume `postgres-data` preserva o banco entre reinicializações.

## Configurar a conexão para o CLI do EF Core

Ao executar a aplicação pelo Aspire, o AppHost injeta automaticamente a conexão do recurso `skillschedule` em `ConnectionStrings__skillschedule`.

O comando `dotnet ef`, porém, é executado fora do AppHost. Defina a conexão no processo atual do PowerShell antes de usá-lo:

```powershell
$env:ConnectionStrings__skillschedule = "Host=localhost;Port=5432;Database=skillschedule;Username=<usuario>;Password=<senha>"
```

`POSTGRES_URI` continua disponível como alternativa por compatibilidade:

```powershell
$env:POSTGRES_URI = "Host=localhost;Port=5432;Database=skillschedule;Username=<usuario>;Password=<senha>"
```

Não salve usuário ou senha em `appsettings.json` nem faça commit dessas credenciais. Se o PostgreSQL exposto pelo Aspire usar uma porta dinâmica, use a porta exibida para o recurso `postgres` no dashboard do Aspire.

## Criar uma migration

A migration inicial já está em `Skill-Schedule-API.Infra/Migrations`. Para alterações futuras, escolha um nome que descreva o que mudou, por exemplo `AddProjectDeadline`:

```powershell
dotnet ef migrations add AddProjectDeadline `
  --project .\Skill-Schedule-API.Infra\SkillScheduleAPI.Infra.csproj `
  --startup-project .\Skill-Schedule-API\Skill-Schedule-API\SkillScheduleAPI.csproj `
  --context DatabaseContext `
  --output-dir Migrations
```

Esse comando apenas gera os arquivos. Ele não precisa que o banco esteja disponível, mas a connection string precisa estar configurada para a API construir o `DatabaseContext`.

Revise sempre o código gerado antes de aplicá-lo, principalmente tipos de coluna, nulabilidade, chaves e operações que removem dados.

## Aplicar as migrations manualmente

Com o PostgreSQL em execução e a connection string apontando para o banco correto:

```powershell
dotnet ef database update --project .\Skill-Schedule-API.Infra\SkillScheduleAPI.Infra.csproj --startup-project .\Skill-Schedule-API\Skill-Schedule-API\SkillScheduleAPI.csproj --context DatabaseContext
```

Para atualizar até uma migration específica, acrescente seu nome depois de `database update`.

## Comandos auxiliares

Listar migrations:

```powershell
dotnet ef migrations list `
  --project .\Skill-Schedule-API.Infra\SkillScheduleAPI.Infra.csproj `
  --startup-project .\Skill-Schedule-API\Skill-Schedule-API\SkillScheduleAPI.csproj `
  --context DatabaseContext
```

Remover somente a última migration ainda não aplicada:

```powershell
dotnet ef migrations remove `
  --project .\Skill-Schedule-API.Infra\SkillScheduleAPI.Infra.csproj `
  --startup-project .\Skill-Schedule-API\Skill-Schedule-API\SkillScheduleAPI.csproj `
  --context DatabaseContext
```

Ao terminar, remova da sessão a variável que foi definida:

```powershell
Remove-Item Env:\ConnectionStrings__skillschedule -ErrorAction SilentlyContinue
Remove-Item Env:\POSTGRES_URI -ErrorAction SilentlyContinue
```

## Diagnóstico rápido

- `doesn't reference Microsoft.EntityFrameworkCore.Design`: confirme que o `--startup-project` aponta para a API e restaure os pacotes com `dotnet restore`.
- `Could not load Microsoft.EntityFrameworkCore, Version=...`: procure referências divergentes com `dotnet list package --include-transitive`, remova duplicatas de `Microsoft.EntityFrameworkCore.Design` e faça um clean/restore completo.
- `Database connection string was not configured`: defina `ConnectionStrings__skillschedule` ou `POSTGRES_URI` na mesma sessão em que o comando será executado.
- Falha de conexão no `database update`: confirme host, porta, credenciais, nome do banco e se o PostgreSQL está em execução.
- Alteração de entidade não aparece na migration: confirme que o tipo está registrado no `DatabaseContext` e mapeado em `OnModelCreating`.
