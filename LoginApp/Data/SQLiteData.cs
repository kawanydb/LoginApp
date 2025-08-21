using LoginApp.Models;
using SQLite;
using System.Threading.Tasks;

namespace LoginApp.Data
{
    public class SQLiteData
    {
        private readonly SQLiteAsyncConnection _conexaoDB;

        public UsuarioData UsuarioDataTable { get; private set; }

        public SQLiteData(string path)
        {
            _conexaoDB = new SQLiteAsyncConnection(path);
            // Não inicializamos a tabela aqui, chamaremos um método async separado
            UsuarioDataTable = new UsuarioData(_conexaoDB);
        }

        // Método async para criar a tabela
        public async Task InicializarBancoAsync()
        {
            await _conexaoDB.CreateTableAsync<Usuario>();
        }
    }
}
