using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class MovimentacaoEstoque
    {
        public int Codigo { get; set; }
        public string Tipo { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataMovimentacao { get; set; }
        public int Lote { get; set; }
        public DateTime DataValidade { get; set; }
    }
}
