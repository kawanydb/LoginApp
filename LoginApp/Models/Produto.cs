using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginApp.Models
{

    public class Produto
    {
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public string Imagem { get; set; } // caminho ou URL da imagem
        public string Avaliacao { get; set; } // exemplo: "⭐⭐⭐⭐⭐"
    }

}
