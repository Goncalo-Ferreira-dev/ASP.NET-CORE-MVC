using System.ComponentModel.DataAnnotations;
namespace EmployeesManagement.Models {
    public class Department {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Localizacao { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public bool Ativo { get; set; } = false;
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}