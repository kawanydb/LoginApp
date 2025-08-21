using LoginApp.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class PerfilViewModel : INotifyPropertyChanged
{
    private Usuario _usuario;
    public Usuario Usuario
    {
        get => _usuario;
        set
        {
            _usuario = value;
            OnPropertyChanged();
        }
    }

    public PerfilViewModel()
    {
        // Pega o usuário que está logado
        Usuario = SessaoUsuario.UsuarioLogado ?? new Usuario
        {
            Nome = "Visitante",
            FotoPerfil = "usuario.png",
            Descricao = "Não há descrição.",
            Produtos = new ObservableCollection<Produto>()
        };
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
