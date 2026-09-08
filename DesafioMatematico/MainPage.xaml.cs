namespace DesafioMatematico;

public partial class MainPage : ContentPage
{
    string operacaoSelecionada = "";

    public MainPage()
    {
        InitializeComponent();

        RbFacil.IsChecked = true;
    }

    private void BtnAdicao_Clicked(object sender, EventArgs e)
    {
        operacaoSelecionada = "+";
        SelecionarOperacao(BtnAdicao);
    }

    private void BtnSubtracao_Clicked(object sender, EventArgs e)
    {
        operacaoSelecionada = "-";
        SelecionarOperacao(BtnSubtracao);
    }

    private void BtnMultiplicacao_Clicked(object sender, EventArgs e)
    {
        operacaoSelecionada = "×";
        SelecionarOperacao(BtnMultiplicacao);
    }

    private void BtnDivisao_Clicked(object sender, EventArgs e)
    {
        operacaoSelecionada = "÷";
        SelecionarOperacao(BtnDivisao);
    }

    private void SelecionarOperacao(Button botaoSelecionado)
    {
        BtnAdicao.Opacity = 0.5;
        BtnSubtracao.Opacity = 0.5;
        BtnMultiplicacao.Opacity = 0.5;
        BtnDivisao.Opacity = 0.5;

        botaoSelecionado.Opacity = 1;
    }

    private async void BtnComecar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(operacaoSelecionada))
        {
            await DisplayAlert(
                "Atenção",
                "Escolha uma operação.",
                "OK");

            return;
        }

        int dificuldade;

        if (RbFacil.IsChecked)
        {
            dificuldade = 10;
        }
        else if (RbMedio.IsChecked)
        {
            dificuldade = 50;
        }
        else
        {
            dificuldade = 100;
        }

        await Navigation.PushAsync(
            new JogoPage(operacaoSelecionada, dificuldade));
    
}
}