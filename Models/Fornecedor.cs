using System.ComponentModel.DataAnnotations;

namespace LHPets.Models
{
    public class Fornecedor
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "A razão social é obrigatória")]
        [StringLength(150, ErrorMessage = "Razão social deve ter no máximo 150 caracteres")]
        public string RazaoSocial { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "O CNPJ é obrigatório")]
        [StringLength(18, ErrorMessage = "CNPJ deve ter no máximo 18 caracteres")]
        public string Cnpj { get; set; } = string.Empty;
        
        [StringLength(100, ErrorMessage = "Nome fantasia deve ter no máximo 100 caracteres")]
        public string? NomeFantasia { get; set; }
        
        [Required(ErrorMessage = "O email é obrigatório")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "O telefone é obrigatório")]
        [StringLength(15, ErrorMessage = "Telefone deve ter no máximo 15 caracteres")]
        public string Telefone { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "O endereço é obrigatório")]
        [StringLength(200, ErrorMessage = "Endereço deve ter no máximo 200 caracteres")]
        public string Endereco { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "A cidade é obrigatória")]
        [StringLength(50, ErrorMessage = "Cidade deve ter no máximo 50 caracteres")]
        public string Cidade { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "O estado é obrigatório")]
        [StringLength(2, ErrorMessage = "Estado deve ter 2 caracteres")]
        public string Estado { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "O CEP é obrigatório")]
        [StringLength(9, ErrorMessage = "CEP deve ter no máximo 9 caracteres")]
        public string Cep { get; set; } = string.Empty;
        
        [StringLength(100, ErrorMessage = "Tipo de serviço deve ter no máximo 100 caracteres")]
        public string? TipoServico { get; set; }
        
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public bool Ativo { get; set; } = true;
    }
}

