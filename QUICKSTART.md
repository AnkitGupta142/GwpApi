# Quick Start Guide

### Step 1: Build the Solution
```bash
cd GwpApi
dotnet build
```

### Step 2: Run the Application
```bash
cd src/GwpApi
dotnet run
```

### Step 3: Test the API

Open your browser to **http://localhost:9091** to access Swagger UI, or use curl:

```bash
curl -X POST http://localhost:9091/server/api/gwp/avg \
  -H "Content-Type: application/json" \
  -d '{"country": "ae", "lob": ["property", "transport"]}'
```

**Expected Response:**
```json
{
  "property": 570000000.0,
  "transport": 470000000.0
}
```

## Run Tests

```bash
dotnet test
```