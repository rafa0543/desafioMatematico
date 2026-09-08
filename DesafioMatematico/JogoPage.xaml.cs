namespace DesafioMatematico;

public partial class JogoPage : ContentPage
{
    int numeroQuestao = 1;
    int pontuacao = 0;

    int acertos = 0;
    int erros = 0;

    int pontuacaoBase;
    int bonusVelocidade;

    int numero1;
    int numero2;
    int respostaCorreta;

    int dificuldade;

    string operacao;

    Random random = new Random();

    // Timer
    IDispatcherTimer timer;
    int tempoRestante = 30;

    bool processandoQuestao = false;

    public JogoPage(string operacaoSelecionada, int dificuldadeSelecionada)
    {
        InitializeComponent();

        operacao = operacaoSelecionada;
        dificuldade = dificuldadeSelecionada;

        // Cria o timer
        timer = Dispatcher.CreateTimer();

        timer.Interval = TimeSpan.FromSeconds(1);

        timer.Tick += Timer_Tick;

        GerarQuestao();

        IniciarTimer();
    }

    private void GerarQuestao()
    {
        if (operacao == "+")
        {
            GerarAdicao();
        }
        else if (operacao == "-")
        {
            GerarSubtracao();
        }
        else if (operacao == "x" || operacao == "×")
        {
            GerarMultiplicacao();
        }
        else if (operacao == "/" || operacao == "÷")
        {
            GerarDivisao();
        }

        LblPergunta.Text =
            $"{numero1} {operacao} {numero2} = ?";
    
    }

    private void GerarAdicao()
    {
        numero1 = random.Next(1, dificuldade + 1);
        numero2 = random.Next(1, dificuldade + 1);

        respostaCorreta = numero1 + numero2;
    }

    private void GerarSubtracao()
    {
        numero1 = random.Next(1, dificuldade + 1);
        numero2 = random.Next(1, dificuldade + 1);

        if (numero2 > numero1)
        {
            int temp = numero1;
            numero1 = numero2;
            numero2 = temp;
        }

        respostaCorreta = numero1 - numero2;
    }

    private void GerarMultiplicacao()
    {
        numero1 = random.Next(1, dificuldade + 1);
        numero2 = random.Next(1, dificuldade + 1);

        respostaCorreta = numero1 * numero2;
    }

    private void GerarDivisao()
    {
        numero2 = random.Next(1, dificuldade + 1);

        respostaCorreta = random.Next(1, dificuldade + 1);

        numero1 = numero2 * respostaCorreta;
    }

    // ==========================
    // TIMER
    // ==========================

    private void IniciarTimer()
    {
        tempoRestante = 30;

        BarraTempo.Progress = 1;

        LblTimer.Text = "Tempo: 30s";

        LblTimer.TextColor = Colors.Black;

        BarraTempo.ProgressColor = Colors.Green;

        timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        tempoRestante--;

        LblTimer.Text =
            $"Tempo: {tempoRestante}s";

        BarraTempo.Progress =
            tempoRestante / 30.0;

        // Quando faltarem 10 segundos
        if (tempoRestante <= 10)
        {
            LblTimer.TextColor = Colors.OrangeRed;

            BarraTempo.ProgressColor = Colors.OrangeRed;
        }

        // Quando faltarem 5 segundos
        if (tempoRestante <= 5)
        {
            LblTimer.TextColor = Colors.Red;

            BarraTempo.ProgressColor = Colors.Red;
        }

        // Acabou o tempo
        if (tempoRestante <= 0)
        {
            timer.Stop();

            _ = TempoEsgotado();
        }
    }

    private async Task TempoEsgotado()
    {
        if (processandoQuestao)
            return;

        processandoQuestao = true;

        LblFeedback.Text =
            $"⏰ Tempo esgotado! Resposta: {respostaCorreta}";

        TxtResposta.IsEnabled = false;

        BtnResponder.IsEnabled = false;

        await Task.Delay(1200);

        ProximaQuestao();
    }

    // ==========================
    // RESPONDER
    // ==========================

    private int CalcularPontos()
    {
        if (dificuldade <= 10)
        {
            pontuacaoBase = 10;
        }
        else if (dificuldade <= 50)
        {
            pontuacaoBase = 20;
        }
        else
        {
            pontuacaoBase = 30;
        }

        bonusVelocidade = tempoRestante;

        return pontuacaoBase + bonusVelocidade;
    }
    private async void BtnResponder_Clicked(object sender, EventArgs e)
    {
        if (processandoQuestao)
            return;

        if (string.IsNullOrWhiteSpace(TxtResposta.Text))
        {
            await DisplayAlert(
                "Atenção",
                "Digite uma resposta.",
                "OK");

            return;
        }

        if (!int.TryParse(
                TxtResposta.Text,
                out int respostaUsuario))
        {
            await DisplayAlert(
                "Atenção",
                "Digite apenas números.",
                "OK");

            return;
        }

        processandoQuestao = true;

        timer.Stop();

        TxtResposta.IsEnabled = false;

        BtnResponder.IsEnabled = false;

        if (respostaUsuario == respostaCorreta)
        {
            acertos++;

            int pontos = CalcularPontos();

            pontuacao += pontos;

            LblFeedback.Text =
                $"✓ Resposta correta!\n" +
                $"+{pontuacaoBase} pontos\n" +
                $"+{bonusVelocidade} bônus";

            LblPontuacao.Text =
                $"Pontuação: {pontuacao}";
        }
        else
        {
            erros++;

            LblFeedback.Text =
                $"✗ Resposta incorreta!\n" +
                $"Resposta correta: {respostaCorreta}";

            LblPontuacao.Text =
                $"Pontuação: {pontuacao}";
        }

        LblPontuacao.Text =
            $"Pontuação: {pontuacao}";

        await Task.Delay(1000);

        ProximaQuestao();
    }

    // ==========================
    // PRÓXIMA QUESTÃO
    // ==========================

    private void ProximaQuestao()
    {
        numeroQuestao++;

        if (numeroQuestao <= 10)
        {
            TxtResposta.Text = "";

            TxtResposta.IsEnabled = true;

            BtnResponder.IsEnabled = true;

            LblFeedback.Text = "";

            LblQuestao.Text =
                $"Questão {numeroQuestao} de 10";

            BarraProgresso.Progress =
                numeroQuestao / 10.0;

            processandoQuestao = false;

            GerarQuestao();

            IniciarTimer();
        }
        else
        {
            FinalizarJogo();
        }
    }

    // ==========================
    // FINALIZAR JOGO
    // ==========================

    private async void FinalizarJogo()
    {
        timer.Stop();

        await Navigation.PushAsync(
            new ResultadoPage(
                pontuacao,
                acertos,
                erros));
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        timer?.Stop();
    }
}