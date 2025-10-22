# Guia de Instalação e Configuração - LH-Pets

## 📋 Pré-requisitos

### Software Necessário

1. **.NET SDK**
   - Versão: .NET 6.0 ou superior
   - Download: https://dotnet.microsoft.com/download

2. **Editor de Código (opcional)**
   - Visual Studio 2022 (Community, Professional ou Enterprise)
   - Visual Studio Code com extensão C#
   - JetBrains Rider

3. **Git (para controle de versão)**
   - Download: https://git-scm.com/downloads

### Verificar Instalação

Abra o terminal e execute:

```bash
dotnet --version
```

Deve exibir a versão do .NET instalada (6.0.x ou superior).

## 🚀 Instalação

### Opção 1: Clone do Repositório

```bash
git clone https://github.com/seu-usuario/LHPets.git
cd LHPets
```

### Opção 2: Download Manual

1. Baixe o arquivo ZIP do projeto
2. Extraia para um diretório de sua escolha
3. Abra o terminal no diretório extraído

## 🔧 Configuração

### Passo 1: Restaurar Dependências

```bash
dotnet restore
```

Este comando:
- Baixa todos os pacotes NuGet necessários
- Restaura as dependências do projeto
- Prepara o ambiente para compilação

### Passo 2: Compilar o Projeto

```bash
dotnet build
```

Este comando:
- Compila o código C#
- Valida a sintaxe
- Gera os assemblies

### Passo 3: Executar a Aplicação

```bash
dotnet run
```

A aplicação será iniciada e você verá algo como:

```
Building...
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Passo 4: Acessar no Navegador

Abra seu navegador e acesse:
- **HTTPS:** https://localhost:5001
- **HTTP:** http://localhost:5000

## 🎯 Executando com Visual Studio

### Visual Studio 2022

1. Abra o arquivo `LHPets.csproj` ou `LHPets.sln`
2. Aguarde o Visual Studio restaurar as dependências
3. Pressione `F5` ou clique em "Executar"
4. O navegador será aberto automaticamente

### Visual Studio Code

1. Abra a pasta do projeto no VS Code
2. Instale a extensão "C# for Visual Studio Code"
3. Pressione `F5` para iniciar o debug
4. Selecione ".NET Core" quando solicitado
5. O navegador será aberto automaticamente

## ⚙️ Configurações Avançadas

### Alterar Porta da Aplicação

Edite o arquivo `Properties/launchSettings.json`:

```json
{
  "profiles": {
    "LHPets": {
      "applicationUrl": "https://localhost:7001;http://localhost:5001"
    }
  }
}
```

### Configurar HTTPS em Desenvolvimento

```bash
dotnet dev-certs https --trust
```

### Configurar Ambiente de Desenvolvimento

No arquivo `appsettings.Development.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

## 🗂️ Estrutura de Arquivos Após Instalação

```
LHPets/
├── bin/                          # Arquivos compilados
├── obj/                          # Arquivos temporários
├── Controllers/
│   └── HomeController.cs
├── Models/
│   ├── Cliente.cs
│   ├── Fornecedor.cs
│   └── ErrorViewModel.cs
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   └── Error.cshtml
│   ├── _ViewStart.cshtml
│   └── _ViewImports.cshtml
├── wwwroot/
│   ├── css/
│   │   └── site.css
│   └── js/
│       └── site.js
├── Program.cs
├── LHPets.csproj
├── appsettings.json
├── appsettings.Development.json
├── .gitignore
├── README.md
├── DOCUMENTACAO_TECNICA.md
└── GUIA_INSTALACAO.md
```

## 🐛 Solução de Problemas

### Erro: "SDK não encontrado"

**Problema:** .NET SDK não instalado ou versão incorreta

**Solução:**
```bash
dotnet --version
```
Se o comando falhar, reinstale o .NET SDK.

### Erro: "Porta em uso"

**Problema:** Porta 5000 ou 5001 já está sendo utilizada

**Solução:**
1. Altere a porta em `launchSettings.json`
2. Ou finalize o processo que está usando a porta

### Erro: "Certificado HTTPS não confiável"

**Problema:** Certificado de desenvolvimento não foi instalado

**Solução:**
```bash
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

### Erro: "Pacotes não restaurados"

**Problema:** Dependências NuGet não foram baixadas

**Solução:**
```bash
dotnet restore --force
dotnet build
```

### Erro de Compilação

**Problema:** Erros de sintaxe ou referências

**Solução:**
```bash
dotnet clean
dotnet restore
dotnet build
```

## 📦 Dependências do Projeto

### Pacotes NuGet

| Pacote | Versão | Descrição |
|--------|--------|-----------|
| Microsoft.AspNetCore.Mvc.Razor.RuntimeCompilation | 6.0.0 | Compilação de views em runtime |

### Frameworks

- .NET 6.0
- ASP.NET Core MVC
- Bootstrap 5.1.3
- Font Awesome 6.0.0

## 🔄 Atualização do Projeto

### Atualizar Dependências

```bash
dotnet restore
```

### Atualizar .NET SDK

1. Baixe a versão mais recente do .NET SDK
2. Instale normalmente
3. Atualize o `TargetFramework` no arquivo `.csproj`

```xml
<TargetFramework>net7.0</TargetFramework>
```

## 🌐 Implantação

### Publicação para Produção

```bash
dotnet publish -c Release -o ./publish
```

Este comando:
- Compila o projeto em modo Release
- Otimiza o código
- Gera arquivos prontos para deploy na pasta `publish`

### Deploy no IIS (Windows)

1. Instale o .NET Hosting Bundle
2. Crie um novo site no IIS
3. Aponte para a pasta `publish`
4. Configure o pool de aplicações para "No Managed Code"

### Deploy no Azure

```bash
az webapp up --name lhpets --resource-group meugrupo
```

### Deploy com Docker

Crie um `Dockerfile`:

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY ./publish .
ENTRYPOINT ["dotnet", "LHPets.dll"]
```

Build e execute:

```bash
docker build -t lhpets .
docker run -p 5000:80 lhpets
```

## 📞 Suporte

Para questões técnicas ou problemas:

- **Email:** suporte@celsius.com.br
- **Documentação:** Veja `DOCUMENTACAO_TECNICA.md`
- **Issues:** Abra uma issue no repositório do GitHub

## ✅ Checklist de Instalação

- [ ] .NET SDK 6.0 instalado
- [ ] Projeto clonado/baixado
- [ ] Dependências restauradas (`dotnet restore`)
- [ ] Projeto compilado (`dotnet build`)
- [ ] Aplicação executada (`dotnet run`)
- [ ] Navegador acessou https://localhost:5001
- [ ] Página inicial carregada corretamente
- [ ] Tabelas de clientes e fornecedores exibidas

## 🎓 Recursos Adicionais

### Documentação Oficial

- [ASP.NET Core MVC](https://docs.microsoft.com/aspnet/core/mvc/)
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [Bootstrap](https://getbootstrap.com/docs/)

### Tutoriais Recomendados

- [ASP.NET Core MVC Tutorial](https://docs.microsoft.com/aspnet/core/tutorials/first-mvc-app/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [ASP.NET Core Security](https://docs.microsoft.com/aspnet/core/security/)

---

**Celsius Consultoria** - Desenvolvendo soluções com qualidade e segurança

