namespace GerenciamentoEscolar;

public partial class TelaInicialForm
{
    private readonly Label lblValorAlunos = new();
    private readonly Label lblValorProfessores = new();
    private readonly Label lblValorDisciplinas = new();

    private readonly Button btnNovoAluno = new() { Text = "Novo aluno" };
    private readonly Button btnNovoProfessor = new() { Text = "Novo professor" };
    private readonly Button btnNovaDisciplina = new() { Text = "Nova disciplina" };
    private readonly Button btnGerenciarMatriculas = new() { Text = "Gerenciar matrículas" };
    private readonly Button btnEmitirRelatorio = new() { Text = "Emitir relatório" };

    private Control MontarConteudoInicio()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(18, 6, 18, 16),
            BackColor = Color.White
        };

        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(MontarVisaoGeral(), 0, 0);
        layout.Controls.Add(MontarAcessoRapido(), 0, 1);

        return layout;
    }

    private Control MontarVisaoGeral()
    {
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 10),
            BackColor = Color.White
        };

        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var painelCards = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Margin = new Padding(0)
        };

        painelCards.Controls.Add(CriarCardResumo("ALUNOS", lblValorAlunos));
        painelCards.Controls.Add(CriarCardResumo("PROFESSORES", lblValorProfessores));
        painelCards.Controls.Add(CriarCardResumo("DISCIPLINAS", lblValorDisciplinas));

        _ = CarregarInicio();

        container.Controls.Add(TemaIf.CriarTituloSecao("Visão geral"), 0, 0);
        container.Controls.Add(painelCards, 0, 1);

        return container;
    }

    private static Panel CriarCardResumo(string titulo, Label lblValor)
    {
        var card = new Panel
        {
            Size = new Size(176, 76),
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(10, 8, 10, 8),
            BackColor = TemaIf.FundoCard,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblTitulo = new Label
        {
            Text = titulo,
            ForeColor = TemaIf.TextoSecundario,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(10, 8)
        };

        lblValor.ForeColor = TemaIf.VerdeMedio;
        lblValor.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblValor.AutoSize = true;
        lblValor.Location = new Point(9, 28);

        card.Controls.Add(lblTitulo);
        card.Controls.Add(lblValor);

        return card;
    }

    private Control MontarAcessoRapido()
    {
        var grupo = new GroupBox
        {
            Text = "Acesso rápido",
            ForeColor = TemaIf.VerdeEscuro,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(12, 12, 12, 8),
            BackColor = Color.White
        };

        var gradeBotoes = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 3,
            RowCount = 2
        };

        gradeBotoes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        gradeBotoes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        gradeBotoes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));

        gradeBotoes.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        gradeBotoes.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        ConfigurarAtalho(btnNovoAluno, () => SelecionarAba(AbaAtual.Alunos));
        ConfigurarAtalho(btnNovoProfessor, () => SelecionarAba(AbaAtual.Professores));
        ConfigurarAtalho(btnNovaDisciplina, () => SelecionarAba(AbaAtual.Disciplinas));
        ConfigurarAtalho(btnGerenciarMatriculas, () => SelecionarAba(AbaAtual.Matriculas));
        ConfigurarAtalho(btnEmitirRelatorio, () => SelecionarAba(AbaAtual.Relatorios));
        _ = CarregarCombosAsync();
        gradeBotoes.Controls.Add(btnNovoAluno, 0, 0);
        gradeBotoes.Controls.Add(btnNovoProfessor, 1, 0);
        gradeBotoes.Controls.Add(btnNovaDisciplina, 2, 0);
        gradeBotoes.Controls.Add(btnGerenciarMatriculas, 0, 1);
        gradeBotoes.Controls.Add(btnEmitirRelatorio, 1, 1);

        grupo.Controls.Add(gradeBotoes);
        return grupo;
    }

    private static void ConfigurarAtalho(Button botao, Action acao)
    {
        TemaIf.EstilizarBotao(botao, TemaIf.VerdeClaro, TemaIf.VerdeBorda, TemaIf.VerdeEscuro, alinharEsquerda: true);
        botao.Dock = DockStyle.Fill;
        botao.Click += (_, _) => acao();
    }

}
