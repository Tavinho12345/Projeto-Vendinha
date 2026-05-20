using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Vendinha.Models
{
    public class Divida
    {

        public decimal Valor { get; set; }

        public bool Paga { get; set; }

        public DateTime DataCriacao { get; set; }

        public DateTime? DataPagamento { get; set; }



    }
}
