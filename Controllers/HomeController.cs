using Microsoft.AspNetCore.Mvc;
using LHPets.Models;

namespace LHPets.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Criando lista de clientes
            var clientes = new List<Cliente>
            {
                new Cliente
                {
                    Id = 1,
                    Nome = "João Silva",
                    CpfCnpj = "123.456.789-00",
                    Email = "joao.silva@email.com",
                    Telefone = "(11) 99999-9999",
                    Endereco = "Rua das Flores, 123",
                    Cidade = "São Paulo",
                    Estado = "SP",
                    Cep = "01234-567",
                    DataCadastro = DateTime.Now.AddDays(-30),
                    Ativo = true
                },
                new Cliente
                {
                    Id = 2,
                    Nome = "Maria Santos",
                    CpfCnpj = "987.654.321-00",
                    Email = "maria.santos@email.com",
                    Telefone = "(11) 88888-8888",
                    Endereco = "Av. Paulista, 456",
                    Cidade = "São Paulo",
                    Estado = "SP",
                    Cep = "01310-100",
                    DataCadastro = DateTime.Now.AddDays(-15),
                    Ativo = true
                },
                new Cliente
                {
                    Id = 3,
                    Nome = "Pedro Oliveira",
                    CpfCnpj = "456.789.123-00",
                    Email = "pedro.oliveira@email.com",
                    Telefone = "(11) 77777-7777",
                    Endereco = "Rua Augusta, 789",
                    Cidade = "São Paulo",
                    Estado = "SP",
                    Cep = "01305-100",
                    DataCadastro = DateTime.Now.AddDays(-7),
                    Ativo = true
                }
            };

            // Criando lista de fornecedores
            var fornecedores = new List<Fornecedor>
            {
                new Fornecedor
                {
                    Id = 1,
                    RazaoSocial = "Pet Shop Central Ltda",
                    Cnpj = "12.345.678/0001-90",
                    NomeFantasia = "Pet Central",
                    Email = "contato@petcentral.com.br",
                    Telefone = "(11) 3333-3333",
                    Endereco = "Rua dos Animais, 100",
                    Cidade = "São Paulo",
                    Estado = "SP",
                    Cep = "04567-890",
                    TipoServico = "Produtos para pets",
                    DataCadastro = DateTime.Now.AddDays(-60),
                    Ativo = true
                },
                new Fornecedor
                {
                    Id = 2,
                    RazaoSocial = "Veterinária Especializada S.A.",
                    Cnpj = "98.765.432/0001-10",
                    NomeFantasia = "Vet Especializada",
                    Email = "vendas@vetespecializada.com.br",
                    Telefone = "(11) 4444-4444",
                    Endereco = "Av. Veterinária, 200",
                    Cidade = "São Paulo",
                    Estado = "SP",
                    Cep = "05678-901",
                    TipoServico = "Serviços veterinários",
                    DataCadastro = DateTime.Now.AddDays(-45),
                    Ativo = true
                },
                new Fornecedor
                {
                    Id = 3,
                    RazaoSocial = "Ração Premium Distribuidora Ltda",
                    Cnpj = "11.222.333/0001-44",
                    NomeFantasia = "Ração Premium",
                    Email = "vendas@racaopremium.com.br",
                    Telefone = "(11) 5555-5555",
                    Endereco = "Rua da Ração, 300",
                    Cidade = "São Paulo",
                    Estado = "SP",
                    Cep = "06789-012",
                    TipoServico = "Alimentação animal",
                    DataCadastro = DateTime.Now.AddDays(-20),
                    Ativo = true
                }
            };

            // Criando ViewModel para passar os dados para a view
            var viewModel = new
            {
                Clientes = clientes,
                Fornecedores = fornecedores
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}

