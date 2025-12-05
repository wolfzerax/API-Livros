# Web App Library - Docker

## 🚀 Iniciar o Projeto

```powershell
docker-compose up -d
```

## 🌐 Acessar

- **Frontend**: http://localhost
- **API Swagger**: http://localhost:5154/
- **Banco**: localhost:5433 (user: postgres, pass: 123456)

## 📊 Dados Carregados Automaticamente
- 40 Livros
- 6 Gêneros
- 9 Autores

## 🛑 Parar

```powershell
docker-compose down
```

## 📋 Endpoints Principais

```
GET    /api/v1/books
POST   /api/v1/books
GET    /api/v1/books/{id}
PUT    /api/v1/books/{id}
DELETE /api/v1/books/{id}

GET    /api/v1/authors
GET    /api/v1/genres
```

## 🔧 Útil

```powershell
# Ver logs
docker-compose logs -f api

# Status dos containers
docker-compose ps

# Remover tudo
docker-compose down -v
```

---

Pronto para usar! 🎉
