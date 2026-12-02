namespace GerenciamentoEscolar;

public partial class TelaInicialForm
{
    private enum AbaAtual
    {
        Inicio,
        Alunos,
        Professores,
        Disciplinas,
        Matriculas,
        Relatorios
    }

    private readonly Label lblTituloHeader = new()
    {
        Text = "Tela inicial",
        ForeColor = Color.White,
        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
        AutoSize = true,
        Location = new Point(18, 10)
    };

    private readonly Button btnNavInicio = new() { Text = "Início" };
    private readonly Button btnNavAlunos = new() { Text = "Alunos" };
    private readonly Button btnNavProfessores = new() { Text = "Professores" };
    private readonly Button btnNavDisciplinas = new() { Text = "Disciplinas" };
    private readonly Button btnNavMatriculas = new() { Text = "Matrículas" };
    private readonly Button btnNavRelatorios = new() { Text = "Relatórios" };

    private readonly Panel pnlConteudo = new()
    {
        Dock = DockStyle.Fill,
        BackColor = Color.White
    };

    private void MontarTela()
    {
        Text = "Gerenciamento Escolar";
        ClientSize = new Size(820, 520);
        MinimumSize = new Size(780, 480);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        var layoutPrincipal = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(0),
            BackColor = Color.White
        };

        layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layoutPrincipal.Controls.Add(MontarHeader(), 0, 0);
        layoutPrincipal.Controls.Add(MontarNavegacao(), 0, 1);
        layoutPrincipal.Controls.Add(pnlConteudo, 0, 2);

        Controls.Add(layoutPrincipal);
    }

    private Control MontarHeader()
    {
        var painelHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 46,
            BackColor = TemaIf.VerdeEscuro,
            Padding = new Padding(18, 0, 18, 0)
        };

        painelHeader.Controls.Add(lblTituloHeader);
        return painelHeader;
    }

    private Control MontarNavegacao()
    {
        var painelAbas = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(18, 12, 18, 6),
            BackColor = Color.White
        };

        painelAbas.Controls.AddRange(new Control[]
        {
            btnNavInicio,
            btnNavAlunos,
            btnNavProfessores,
            btnNavDisciplinas,
            btnNavMatriculas,
            btnNavRelatorios
        });

        return painelAbas;
    }

    private void ConfigurarNavegacao()
    {
        btnNavInicio.Click += (_, _) => SelecionarAba(AbaAtual.Inicio);
        btnNavAlunos.Click += (_, _) => SelecionarAba(AbaAtual.Alunos);
        btnNavProfessores.Click += (_, _) => SelecionarAba(AbaAtual.Professores);
        btnNavDisciplinas.Click += (_, _) => SelecionarAba(AbaAtual.Disciplinas);
        btnNavMatriculas.Click += (_, _) => SelecionarAba(AbaAtual.Matriculas);
        btnNavRelatorios.Click += (_, _) => SelecionarAba(AbaAtual.Relatorios);
    }

    private void SelecionarAba(AbaAtual aba)
    {
        TemaIf.EstilizarBotaoAba(btnNavInicio, aba == AbaAtual.Inicio);
        TemaIf.EstilizarBotaoAba(btnNavAlunos, aba == AbaAtual.Alunos);
        TemaIf.EstilizarBotaoAba(btnNavProfessores, aba == AbaAtual.Professores);
        TemaIf.EstilizarBotaoAba(btnNavDisciplinas, aba == AbaAtual.Disciplinas);
        TemaIf.EstilizarBotaoAba(btnNavMatriculas, aba == AbaAtual.Matriculas);
        TemaIf.EstilizarBotaoAba(btnNavRelatorios, aba == AbaAtual.Relatorios);

        lblTituloHeader.Text = aba switch
        {
            AbaAtual.Inicio => "Tela inicial",
            AbaAtual.Alunos => "Cadastro de alunos",
            AbaAtual.Professores => "Cadastro de professores",
            AbaAtual.Disciplinas => "Cadastro de disciplinas",
            AbaAtual.Matriculas => "Matrículas e vínculos",
            AbaAtual.Relatorios => "Relatórios",
            _ => "Tela inicial"
        };

        pnlConteudo.SuspendLayout();
        pnlConteudo.Controls.Clear();

        Control view = aba switch
        {
            AbaAtual.Inicio => MontarConteudoInicio(),
            AbaAtual.Alunos => MontarConteudoAlunos(),
            AbaAtual.Professores => MontarConteudoProfessores(),
            AbaAtual.Disciplinas => MontarConteudoDisciplinas(),
            AbaAtual.Matriculas => MontarConteudoMatriculas(),
            AbaAtual.Relatorios => MontarConteudoRelatorios(),
            _ => MontarConteudoInicio()
        };

        pnlConteudo.Controls.Add(view);
        pnlConteudo.ResumeLayout();

        if (aba == AbaAtual.Matriculas)
            _ = CarregarCombosAsync();
    }
}
