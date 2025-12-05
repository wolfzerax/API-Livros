# Docker Compose - Web Application Library

## 🚀 Como Executar

### 1. Build das Imagens
```powershell
docker-compose build
```

### 2. Iniciar os Containers
```powershell
docker-compose up
```

### 3. Acessar a Aplicação
- **Frontend**: http://localhost
- **API**: http://localhost:5154/swagger
- **Postgres**: localhost:5432 (postgres/123456)

## 🛑 Parar os Containers
```powershell
docker-compose down
```

## 📊 Ver Logs
```powershell
docker-compose logs -f api
docker-compose logs -f frontend
docker-compose logs -f postgres
```

## 🔧 Configuração

### O que foi configurado:

1. **Network (app_network)**: Todos os containers comunicam entre si usando seus nomes como hostname
   - Backend acessa Postgres via `Host=postgres`
   - Frontend acessa Backend via `http://api:5154/api/v1`

2. **PostgreSQL**:
   - Porta: 5432 (exposta para desenvolvimento)
   - Healthcheck: Aguarda até que o Postgres esteja pronto
   - Volume: Dados persistem mesmo após `docker-compose down`

3. **API (.NET)**:
   - Aguarda o Postgres estar saudável antes de iniciar
   - Variável `ASPNETCORE_ENVIRONMENT=Docker`
   - Conexão correta com Postgres via container name

4. **Frontend**:
   - Recebe `REACT_APP_API_URL=http://api:5154/api/v1` no build
   - Porta 80 exposta

## ✅ Checklist

- [ ] Dockerfile do backend simplificado ✓
- [ ] docker-compose.yml com rede configurada ✓
- [ ] appsettings.Docker.json com Host=postgres ✓
- [ ] Program.cs carrega config Docker ✓
- [ ] Frontend com variável de ambiente da API ✓
