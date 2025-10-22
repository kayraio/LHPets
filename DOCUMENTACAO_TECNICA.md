# Documentação Técnica - LH-Pets

## 📐 Arquitetura do Sistema

### Padrão MVC (Model-View-Controller)

O sistema LH-Pets foi desenvolvido utilizando a arquitetura **MVC**, que separa a aplicação em três camadas principais:

#### 1. **Model (Modelo)**
Responsável pela representação dos dados e regras de negócio.

**Arquivos:**
- `Models/Cliente.cs` - Entidade Cliente
- `Models/Fornecedor.cs` - Entidade Fornecedor
- `Models/ErrorViewModel.cs` - Modelo de erro

**Características:**
- Validação de dados com Data Annotations
- Propriedades com tipos adequados
- Suporte a nullable reference types
- Campos obrigatórios e validações de formato

#### 2. **View (Visão)**
Responsável pela apresentação dos dados ao usuário.

**Arquivos:**
- `Views/Home/Index.cshtml` - Página principal com listagens
- `Views/Home/Privacy.cshtml` - Política de privacidade
- `Views/Shared/_Layout.cshtml` - Layout compartilhado
- `Views/Shared/Error.cshtml` - Página de erro

**Características:**
- Interface responsiva com Bootstrap 5
- Tabelas organizadas e estilizadas
- Ícones com Font Awesome
- Design moderno e profissional

#### 3. **Controller (Controlador)**
Responsável pela lógica de negócio e orquestração.

**Arquivos:**
- `Controllers/HomeController.cs` - Controller principal

**Características:**
- Métodos de ação para cada rota
- Criação de dados de exemplo
- Passagem de dados para as views
- Tratamento de erros

## 🔐 Segurança e Conformidade LGPD

### Validações Implementadas

#### Modelo Cliente
```csharp
[Required(ErrorMessage = "O nome é obrigatório")]
[StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
public string Nome { get; set; } = string.Empty;

[Required(ErrorMessage = "O email é obrigatório")]
[EmailAddress(ErrorMessage = "Email inválido")]
public string Email { get; set; } = string.Empty;
```

#### Modelo Fornecedor
```csharp
[Required(ErrorMessage = "A razão social é obrigatória")]
[StringLength(150, ErrorMessage = "Razão social deve ter no máximo 150 caracteres")]
public string RazaoSocial { get; set; } = string.Empty;

[Required(ErrorMessage = "O CNPJ é obrigatório")]
[StringLength(18, ErrorMessage = "CNPJ deve ter no máximo 18 caracteres")]
public string Cnpj { get; set; } = string.Empty;
```

### Medidas de Segurança

1. **Validação de Entrada**
   - Todos os campos possuem validação de tipo e tamanho
   - Email validado com expressão regular
   - Campos obrigatórios identificados

2. **Proteção de Dados**
   - Nullable reference types habilitado
   - Campos sensíveis identificados
   - Status de ativo/inativo para soft delete

3. **LGPD - Conformidade**
   - Política de privacidade implementada
   - Rastreabilidade com campo DataCadastro
   - Minimização de dados (apenas dados necessários)
   - Base legal documentada

## 🗂️ Estrutura de Dados

### Classe Cliente

| Propriedade | Tipo | Obrigatório | Descrição |
|------------|------|-------------|-----------|
| Id | int | Sim | Identificador único |
| Nome | string | Sim | Nome do cliente (máx 100 caracteres) |
| CpfCnpj | string | Sim | CPF ou CNPJ (máx 18 caracteres) |
| Email | string | Sim | Email válido |
| Telefone | string | Sim | Telefone (máx 15 caracteres) |
| Endereco | string | Sim | Endereço completo (máx 200 caracteres) |
| Cidade | string | Sim | Cidade (máx 50 caracteres) |
| Estado | string | Sim | UF (2 caracteres) |
| Cep | string | Sim | CEP (máx 9 caracteres) |
| DataCadastro | DateTime | Sim | Data de cadastro (automático) |
| Ativo | bool | Sim | Status (padrão: true) |

### Classe Fornecedor

| Propriedade | Tipo | Obrigatório | Descrição |
|------------|------|-------------|-----------|
| Id | int | Sim | Identificador único |
| RazaoSocial | string | Sim | Razão social (máx 150 caracteres) |
| Cnpj | string | Sim | CNPJ (máx 18 caracteres) |
| NomeFantasia | string? | Não | Nome fantasia (máx 100 caracteres) |
| Email | string | Sim | Email válido |
| Telefone | string | Sim | Telefone (máx 15 caracteres) |
| Endereco | string | Sim | Endereço completo (máx 200 caracteres) |
| Cidade | string | Sim | Cidade (máx 50 caracteres) |
| Estado | string | Sim | UF (2 caracteres) |
| Cep | string | Sim | CEP (máx 9 caracteres) |
| TipoServico | string? | Não | Tipo de serviço (máx 100 caracteres) |
| DataCadastro | DateTime | Sim | Data de cadastro (automático) |
| Ativo | bool | Sim | Status (padrão: true) |

## 🛣️ Rotas e Endpoints

### Rotas Configuradas

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

### Endpoints Disponíveis

| Rota | Método HTTP | Controller | Action | Descrição |
|------|------------|------------|--------|-----------|
| `/` | GET | Home | Index | Página principal |
| `/Home/Index` | GET | Home | Index | Listagem de clientes e fornecedores |
| `/Home/Privacy` | GET | Home | Privacy | Política de privacidade |
| `/Home/Error` | GET | Home | Error | Página de erro |

## 📊 Fluxo de Dados

```
Usuario → Requisição HTTP
    ↓
Roteamento ASP.NET Core
    ↓
HomeController
    ↓
Criação de Objetos (Cliente/Fornecedor)
    ↓
Passagem para View (via ViewModel)
    ↓
Renderização Razor
    ↓
HTML Enviado ao Cliente
```

## 🔄 Ciclo de Vida da Requisição

1. **Usuário acessa a URL**
2. **ASP.NET Core** recebe a requisição
3. **Middleware** processa (HTTPS, arquivos estáticos, etc.)
4. **Roteamento** identifica o controller e action
5. **HomeController.Index()** é executado
6. **Dados** são criados e populados
7. **View** recebe os dados via ViewModel
8. **Razor** renderiza o HTML
9. **Resposta HTTP** é enviada ao cliente

## 🎨 Componentes de Interface

### Layout Principal
- Navbar responsiva com Bootstrap 5
- Footer com informações da aplicação
- Suporte a Font Awesome para ícones

### Página Index
- Duas tabelas responsivas
- Seção de Clientes
- Seção de Fornecedores
- Badges para status (Ativo/Inativo)
- Formatação de datas em pt-BR

## 📝 Rastreabilidade

### Logs e Auditoria

Para conformidade com LGPD, o sistema implementa:

1. **Campo DataCadastro**
   - Registra quando o dado foi criado
   - Permite rastreabilidade temporal

2. **Campo Ativo**
   - Permite soft delete
   - Mantém histórico de dados

3. **Identificadores Únicos**
   - Cada entidade possui Id
   - Facilita auditoria e consultas

## 🚀 Próximas Implementações

### Fase 2 - Persistência
- Integração com Entity Framework Core
- Banco de dados SQL Server
- Migrations para versionamento
- Repository Pattern

### Fase 3 - Segurança
- Autenticação com ASP.NET Identity
- Autorização baseada em roles
- JWT para APIs
- Criptografia de dados sensíveis

### Fase 4 - Funcionalidades
- CRUD completo
- Busca e filtros
- Paginação
- Exportação de relatórios
- Dashboard com gráficos

## 📋 Checklist de Conformidade LGPD

- [x] Política de privacidade documentada
- [x] Validação de dados implementada
- [x] Minimização de coleta de dados
- [x] Rastreabilidade com timestamps
- [x] Possibilidade de exclusão (soft delete)
- [ ] Criptografia de dados em repouso
- [ ] Logs de acesso e auditoria
- [ ] Consentimento do titular
- [ ] Portal do titular (DSAR)

## 👨‍💻 Padrões de Código

### Convenções C#
- PascalCase para classes e propriedades
- camelCase para variáveis locais
- Interfaces com prefixo `I`
- Async methods com sufixo `Async`

### Convenções Razor
- ViewModels tipados com `@model`
- Tag Helpers do ASP.NET Core
- Partial Views com prefixo `_`

## 🧪 Testes (Planejado)

### Testes Unitários
- Modelos e validações
- Lógica de controller
- ViewModels

### Testes de Integração
- Rotas e endpoints
- Renderização de views
- Fluxo completo

---

**Desenvolvido por:** Celsius Consultoria  
**Cliente:** Balti - LH-Pets  
**Data:** 2024  
**Versão:** 1.0.0

