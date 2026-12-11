using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models {
    public class Service {
        public int Id { get; set; }
        [Required(ErrorMessage = "O serviço é obrigatório.")]
        [StringLength(100)]
        public string Servico { get; set; } = string.Empty;
        //[Required(ErrorMessage = "O cargo é obrigatório.")]
        //[StringLength(100)]
        //public string Cargo { get; set; } = string.Empty;
        [Range(0, 100000, ErrorMessage = "O valor da hora deve ser um valor positivo.")]
        public decimal ValorHora { get; set; }

        public bool Ativo { get; set; } = false;
        
        //[DataType(DataType.Date)]
        //[Display(Name = "Data de Admissão")]
        //public DateTime DataAdmissao { get; set; }
        //[EmailAddress(ErrorMessage = "Introduz um endereço de email válido.")]
        //public string? Email { get; set; }
    }
}