using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    internal class MovimentacaoEstoque
    {
        public int Id { get; set; }
        public int Quantidade { get; set; }
        public DateTime DataMovimentacao { get; set; }
        public int Lote { get; set; }
        public DateTime DataValidade { get; set; }
    }
}
