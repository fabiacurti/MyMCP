# MyMCP - Copiloto de Código

Este projeto é uma API REST que simula um copiloto de código, inspirado no Model Context Protocol (MCP). Ele recebe código atual, arquivos relacionados e intenção do usuário, e retorna sugestões de código e explicações usando um modelo de linguagem (LLM).

## Pré-requisitos

- .NET 8 SDK
- Docker (opcional)

## Como rodar localmente

1. Clone o repositório:
   ```bash
   git clone <repository-url>
   cd MyMCP
   ```

2. Configure as variáveis de ambiente ou edite `appsettings.json`:
   - `LLM:ApiUrl`: URL da API do LLM (ex: OpenAI, etc.)
   - `LLM:ApiKey`: Chave da API
   - `LLM:Model`: Modelo a usar

3. Restaure as dependências:
   ```bash
   dotnet restore
   ```

4. Execute o projeto:
   ```bash
   dotnet run
   ```

5. A API estará disponível em `https://localhost:5001` ou `http://localhost:5000`.

6. Use Swagger para testar: `https://localhost:5001/swagger`

## Usando Docker

1. Build a imagem:
   ```bash
   docker build -t mymcp .
   ```

2. Execute o container:
   ```bash
   docker run -p 8080:80 mymcp
   ```

## Endpoint

### POST /copilot/suggest

**Entrada:**
```json
{
  "currentCode": "string",
  "relatedFiles": ["string"],
  "userIntent": "string",
  "language": "string"
}
```

**Saída:**
```json
{
  "suggestion": "string",
  "explanation": "string"
}
```

## Arquitetura

- **Controllers**: Manipulam as requisições HTTP.
- **Services**: Contêm a lógica de negócio, incluindo integração com LLM.
- **Models**: Representam dados de domínio.
- **DTOs**: Objetos de transferência de dados.
- **Infrastructure**: Configurações e utilitários.

## Tecnologias

- .NET 8
- ASP.NET Core
- HttpClient para integração com LLM
- System.Text.Json para serialização
- Swagger para documentação da API