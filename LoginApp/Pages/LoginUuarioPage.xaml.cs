namespace LoginApp.Pages;

public partial class LoginUuarioPage : ContentPage
{
    public LoginUuarioPage()
    {
        InitializeComponent();
    }

    private async void btnEntrar_Clicked(object sender, EventArgs e)
    {
        string email = txtEmail.Text;
        string senha = txtSenha.Text;

        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert("Erro", "Preencha o campo de e-mail", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(senha))
        {
            await DisplayAlert("Erro", "Preencha o campo de senha", "OK");
            return;
        }

        var usuario = await App.BancoDados.UsuarioDataTable.ObtemUsuario(email, senha);

        if (usuario != null)
        {
            App.Usuario = usuario; // salva o usuário logado
            await DisplayAlert("Sucesso", "Login efetuado com sucesso", "OK");

            // Redireciona para a MainPage do AppShell
            Application.Current.MainPage = new HomePage();
        }
        else
        {
            await DisplayAlert("Erro", "Usuário ou senha inválidos", "OK");
        }
    }

    private async void btnRegistrar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditaUsuarioPage());
    }

    private async void BtnEsqueci_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EsqueciSenha());
    }

    private Task<bool> EnviarEmailRecuperacao(string email)
    {
        // Substitua pela sua lógica real de envio
        return Task.FromResult(true);
    }

    private void btnToggleSenha_Clicked(object sender, EventArgs e)
    {
        txtSenha.IsPassword = !txtSenha.IsPassword;
        btnToggleSenha.Source = txtSenha.IsPassword ? "hidden.png" : "eye.png";
    }
}
