namespace DesafioMatematico;

public partial class ResultadoPage : ContentPage
{
    public ResultadoPage(
        int pontuacao,
        int acertos,
        int erros)
    {
        InitializeComponent();

        LblPontuacaoFinal.Text =
            $"Pontuação: {pontuacao}";

        LblAcertos.Text =
            $"Acertos: {acertos}";

        LblErros.Text =
            $"Erros: {erros}";

        LblClassificacao.Text =
            ObterClassificacao(acertos);
    }

    private string ObterClassificacao(int acertos)
    {
        if (acertos >= 9)
        {
            return "🌟 Excelente!\nVocê foi muito bem!";
        }

        if (acertos >= 7)
        {
            return "👏 Muito bom!\nContinue assim!";
        }

        if (acertos >= 5)
        {
            return "👍 Bom trabalho!\nVocê pode melhorar!";
        }

        return "💪 Continue praticando!\nVocê consegue!";
    }

    private async void BtnNovaPartida_Clicked(
        object sender,
        EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}