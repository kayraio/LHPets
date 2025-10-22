# LH-Pets - Sistema de Gestão Veterinária

## 📋 Sobre o Projeto

O **LH-Pets** é um sistema de gestão para clínicas veterinárias desenvolvido pela **Celsius Consultoria** para a empresa **Balti**. O sistema permite o cadastro e gerenciamento de clientes (pessoa física e jurídica) e fornecedores, com foco em segurança de dados e conformidade com a LGPD.

## 🏗️ Arquitetura

O projeto utiliza o padrão **MVC (Model-View-Controller)**:

- **Model**: Contém as classes de dados (Cliente, Fornecedor)
- **View**: Interfaces de usuário (.cshtml)
- **Controller**: Lógica de negócio e orquestração

## 🚀 Tecnologias Utilizadas

- **.NET 8.0**
- **ASP.NET Core MVC**
- **C#**
- **Razor Pages**
- **Bootstrap 5**
- **Font Awesome**

## 📁 Estrutura do Projeto

```
LHPets/
├── Controllers/
│   └── HomeController.cs          # Controller principal com dados de clientes e fornecedores
├── Models/
│   ├── Cliente.cs                 # Modelo de Cliente
│   ├── Fornecedor.cs              # Modelo de Fornecedor
│   └── ErrorViewModel.cs          # Modelo de erro
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml          # Página principal com listagens
│   │   └── Privacy.cshtml        # Política de privacidade
│   ├── Shared/
│   │   ├── _Layout.cshtml        # Layout principal
│   │   └── Error.cshtml          # Página de erro
│   ├── _ViewStart.cshtml         # Configuração de layout
│   └── _ViewImports.cshtml       # Imports globais
├── wwwroot/
│   ├── css/
│   │   └── site.css              # Estilos personalizados
│   └── js/
│       └── site.js               # Scripts personalizados
├── Program.cs                     # Configuração da aplicação
├── LHPets.csproj                 # Arquivo de projeto
└── appsettings.json              # Configurações da aplicação
```

## 📦 Modelos de Dados

### Cliente
- **Id**: Identificador único
- **Nome**: Nome do cliente
- **CpfCnpj**: CPF ou CNPJ
- **Email**: E-mail de contato
- **Telefone**: Telefone de contato
- **Endereço**: Endereço completo
- **Cidade**: Cidade
- **Estado**: Estado (UF)
- **CEP**: Código postal
- **DataCadastro**: Data de cadastro
- **Ativo**: Status do cliente

### Fornecedor
- **Id**: Identificador único
- **RazaoSocial**: Razão social da empresa
- **Cnpj**: CNPJ do fornecedor
- **NomeFantasia**: Nome fantasia
- **Email**: E-mail de contato
- **Telefone**: Telefone de contato
- **Endereço**: Endereço completo
- **Cidade**: Cidade
- **Estado**: Estado (UF)
- **CEP**: Código postal
- **TipoServico**: Tipo de serviço fornecido
- **DataCadastro**: Data de cadastro
- **Ativo**: Status do fornecedor

## 🔧 Como Executar

### Pré-requisitos
- .NET SDK 8.0 ou superior instalado

### Passos para execução

1. **Clone ou baixe o projeto**

2. **Navegue até o diretório do projeto**
```bash
cd LHPets
```

3. **Restaure as dependências**
```bash
dotnet restore
```

4. **Execute a aplicação**
```bash
dotnet run
```

5. **Acesse no navegador**
```
https://localhost:5001
```
ou
```
http://localhost:5000
```

## 🎯 Funcionalidades Implementadas

✅ Modelo Cliente com validações
✅ Modelo Fornecedor com validações
✅ HomeController com dados de exemplo
✅ Interface responsiva com Bootstrap
✅ Listagem de clientes
✅ Listagem de fornecedores
✅ Página de política de privacidade (LGPD)
✅ Layout profissional e moderno

## 🔐 Segurança e LGPD

O sistema foi desenvolvido com foco em:
- **Validação de dados** com Data Annotations
- **Conformidade com LGPD**
- **Política de privacidade clara**
- **Proteção de dados sensíveis**

## 📝 Próximos Passos

- [ ] Integração com banco de dados (Entity Framework Core)
- [ ] Sistema de autenticação e autorização
- [ ] CRUD completo para clientes
- [ ] CRUD completo para fornecedores
- [ ] Relatórios e dashboards
- [ ] API REST
- [ ] Testes unitários e de integração

## 👥 Desenvolvedores

**Celsius Consultoria**
- Serviços de desenvolvimento de sistemas web
- Segurança de tecnologia da informação
- Aplicação de boas práticas e metodologias modernas

## 📄 Licença

Este projeto foi desenvolvido para fins educacionais e comerciais pela Celsius Consultoria para a empresa Balti.

---

**Desenvolvido com ❤️ pela Celsius Consultoria**

