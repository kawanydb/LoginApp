using SQLite;
using System.Collections.ObjectModel;

namespace LoginApp.Models
{
    public class Usuario
    {
        [PrimaryKey]
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Senha { get; set; }
        public string FotoPerfil { get; set; }
        public string Descricao { get; set; }


        public Usuario()
        {
            Id = Guid.NewGuid();
        }


    }
}
