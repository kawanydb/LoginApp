using LoginApp.Models;
using Microsoft.Maui.Media; // precisa desse namespace

namespace LoginApp.Pages
{
    public partial class EditaInformacao : ContentPage
    {
        private Usuario _usuario;

        public EditaInformacao()
        {
            InitializeComponent();
            _usuario = App.Usuario ?? new Usuario();
            BindingContext = _usuario;
        }

        public EditaInformacao(Usuario usuario) : this()
        {
            if (usuario != null)
            {
                _usuario = usuario;
                BindingContext = _usuario;
            }
        }

        private async void BtnAlterarFoto_Clicked(object sender, EventArgs e)
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Escolha uma foto de perfil"
                });

                if (result != null)
                {
                    string caminhoFoto = result.FullPath;

                    // Atualiza no objeto
                    _usuario.FotoPerfil = caminhoFoto;

                    // Atualiza na tela
                    imgFotoPerfil.Source = ImageSource.FromFile(caminhoFoto);

                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Erro", $"Não foi possível carregar a foto: {ex.Message}", "OK");
            }
        }

        private async void btnSalvar_Clicked(object sender, EventArgs e)
        {
            await App.BancoDados.UsuarioDataTable.AtualizarUsuario(_usuario);

            App.Usuario = _usuario;

            await DisplayAlert("Sucesso", "Perfil atualizado com sucesso!", "OK");
            await Navigation.PopAsync();
        }
    }
}
