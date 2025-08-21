namespace LoginApp.Pages;

public partial class EsqueciSenha : ContentPage
{

    public EsqueciSenha()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        string email = txtEmail.Text?.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert("Erro", "Por favor, digite seu e-mail.", "OK");
            return;
        }

        // Aqui você colocaria sua lógica para enviar o e-mail
        // Exemplo:
        await DisplayAlert("Sucesso", $"Instruções enviadas para {email}.", "OK");

        // Opcional: voltar para a tela de login
        await Navigation.PushAsync(new LoginUuarioPage());
    }

    private async void ButtonPoliticaPrivacidade_Click(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PoliticaEPrivacidade());
    }


}