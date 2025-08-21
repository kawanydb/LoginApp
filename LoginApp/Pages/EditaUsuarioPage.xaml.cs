using LoginApp.Models;

namespace LoginApp.Pages;

public partial class EditaUsuarioPage : ContentPage
{
    Usuario _usuario;
    public EditaUsuarioPage()
    {
        _usuario = new Usuario();

        this.BindingContext = _usuario;

        InitializeComponent();
    }

    private async void btnCadastrar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(_usuario.Email) && string.IsNullOrEmpty(_usuario.Senha) && string.IsNullOrEmpty(_usuario.Nome))
        {
            await DisplayAlert("Erro", "Preencha todas as informações", "Fechar");
            return;
        }
        var cadastro = await App.BancoDados.UsuarioDataTable.SalvarUsuario(_usuario);

        if (cadastro > 0)
        {
            await DisplayAlert("Sucesso", "Usuário cadastrado com sucesso", "Fechar");
            await Navigation.PopAsync();
        }
    }

    private async void btnVoltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private void btnToggleSenha_Clicked(object sender, EventArgs e)
    {
        txtSenha.IsPassword = !txtSenha.IsPassword;

        // Caso tenha ícones diferentes
        if (txtSenha.IsPassword)
            btnToggleSenha.Source = "eye.png";
        else
            btnToggleSenha.Source = "eye_off.png";
    }

    private async void btnSelecionarFoto_Clicked(object sender, EventArgs e)
    {
        try
        {
            var result = await MediaPicker.Default.PickPhotoAsync(new MediaPickerOptions
            {
                Title = "Selecione uma foto de perfil"
            });

            if (result != null)
            {
                var stream = await result.OpenReadAsync();
                imgPerfil.Source = ImageSource.FromStream(() => stream);

                // Aqui você pode salvar o caminho da imagem em App.Usuario ou banco de dados
                // App.Usuario.FotoPerfil = result.FullPath;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Erro", $"Não foi possível selecionar a imagem: {ex.Message}", "OK");
        }
    }
}