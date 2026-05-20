using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Vendinha.Models
{
    public class Cliente
    {
        [Required(ErrorMessage = "O nome do cliente é obrigatorio")]
        [StringLength(100, MinimumLength = 10)]
        [RegularExpression("^[A-Z][A-zA-z]+ [A-Z][A-zA-z ]+[^ ]$")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "O cpf do cliente é obrigatorio")]
        public string CPF { get; set; }

        [Range(16, 99)]
        public DateTime DataNascimento { get; set; }


        [Required(ErrorMessage = "O email do cliente é obrigatorio")]
        public string Email { get; set; }

        public List<Divida> Dividas { get; set; } = new List<Divida>();

        public int Idade => DateTime.Now.Year - DataNascimento.Year;


    }
}
