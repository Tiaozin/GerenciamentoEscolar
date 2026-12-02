namespace GerenciamentoEscolar;

public partial class TelaInicialForm
{
    private readonly Button btnRelAlunos = new() { Text = "Alunos por disciplina" };
    private readonly Button btnRelProfessores = new() { Text = "Professores por disciplina" };
    private readonly Button btnRelDisciplinas = new() { Text = "Disciplinas: código e carga horária" };

    private readonly ComboBox cmbFiltroDisciplina = TemaIf.CriarComboSimples("Todas as disciplinas", 8);
    private readonly Button btnRelGerar = new() { Text = "Gerar" };
    private readonly Button btnRelImprimir = new() { Text = "Imprimir" };
    private readonly Button btnRelExportar = new() { Text = "Exportar" };

    private readonly Label lblPreviaTitulo = new()
    {
        Text = "Pré-visualização · Alunos matriculados",
        ForeColor = TemaIf.VerdeEscuro,
        Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
        AutoSize = true,
        Margin = new Padding(0, 4, 0, 8)
    };

    private readonly DataGridView gradeRelatorio = TemaIf.CriarGradeBase();

    private Control MontarConteudoRelatorios()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(18, 6, 18, 16),
            BackColor = Color.White
        };

        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(MontarSelecaoRelatorio(), 0, 0);
        layout.Controls.Add(MontarFiltrosRelatorio(), 0, 1);
        layout.Controls.Add(MontarPreviaRelatorio(), 0, 2);

        return layout;
    }

    private Control MontarSelecaoRelatorio()
    {
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 6),
            BackColor = Color.White
        };

        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var botoes = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Margin = new Padding(0)
        };

        TemaIf.EstilizarBotao(btnRelAlunos, TemaIf.VerdeClaro, TemaIf.VerdeBorda, TemaIf.VerdeEscuro);
        TemaIf.EstilizarBotao(btnRelProfessores, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);
        TemaIf.EstilizarBotao(btnRelDisciplinas, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);

        btnRelAlunos.Click += (_, _) => SelecionarRelatorioAlunos();
        btnRelProfessores.Click += (_, _) => SelecionarRelatorioProfessores();
        btnRelDisciplinas.Click += (_, _) => SelecionarRelatorioDisciplinas();

        botoes.Controls.AddRange(new Control[] { btnRelAlunos, btnRelProfessores, btnRelDisciplinas });

        container.Controls.Add(TemaIf.CriarTituloSecao("Selecione o relatório", 6), 0, 0);
        container.Controls.Add(botoes, 0, 1);

        return container;
    }

    private Control MontarFiltrosRelatorio()
    {
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 6),
            BackColor = Color.White
        };

        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var linhaControles = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0)
        };

        TemaIf.EstilizarBotao(btnRelGerar, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.VerdeMedio);
        TemaIf.EstilizarBotao(btnRelImprimir, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);
        TemaIf.EstilizarBotao(btnRelExportar, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);

        btnRelGerar.Click += async (_, _) => await GerarRelatorioAsync();
        btnRelImprimir.Click += (_, _) => ImprimirRelatorio();
        btnRelExportar.Click += (_, _) => ExportarRelatorioCsv();

        linhaControles.Controls.AddRange(new Control[]
        {
            cmbFiltroDisciplina,
            btnRelGerar,
            btnRelImprimir,
            btnRelExportar
        });

        container.Controls.Add(TemaIf.CriarLabelCampo("Filtro de disciplina", 0), 0, 0);
        container.Controls.Add(linhaControles, 0, 1);

        return container;
    }

    private Control MontarPreviaRelatorio()
    {
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            BackColor = Color.White
        };

        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        container.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        SelecionarRelatorioAlunos();

        container.Controls.Add(lblPreviaTitulo, 0, 0);
        container.Controls.Add(gradeRelatorio, 0, 1);

        return container;
    }

    private void SelecionarRelatorioAlunos()
    {
        _relatorioAtual = "Alunos";
        cmbFiltroDisciplina.Enabled = true;
        lblPreviaTitulo.Text = "Pré-visualização · Alunos matriculados";
        TemaIf.EstilizarBotao(btnRelAlunos, TemaIf.VerdeClaro, TemaIf.VerdeBorda, TemaIf.VerdeEscuro);
        TemaIf.EstilizarBotao(btnRelProfessores, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);
        TemaIf.EstilizarBotao(btnRelDisciplinas, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);

        gradeRelatorio.Columns.Clear();
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Matrícula", FillWeight = 20 });
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Aluno", FillWeight = 40 });
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Disciplina", FillWeight = 40 });
        gradeRelatorio.Rows.Clear();
    }

    private void SelecionarRelatorioProfessores()
    {
        _relatorioAtual = "Professores";
        cmbFiltroDisciplina.Enabled = true;
        lblPreviaTitulo.Text = "Pré-visualização · Professores por disciplina";
        TemaIf.EstilizarBotao(btnRelAlunos, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);
        TemaIf.EstilizarBotao(btnRelProfessores, TemaIf.VerdeClaro, TemaIf.VerdeBorda, TemaIf.VerdeEscuro);
        TemaIf.EstilizarBotao(btnRelDisciplinas, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);

        gradeRelatorio.Columns.Clear();
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "ID funcional", FillWeight = 20 });
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Professor", FillWeight = 40 });
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Disciplina", FillWeight = 40 });
        gradeRelatorio.Rows.Clear();
    }

    private void SelecionarRelatorioDisciplinas()
    {
        _relatorioAtual = "Disciplinas";
        cmbFiltroDisciplina.Enabled = false;
        lblPreviaTitulo.Text = "Pré-visualização · Disciplinas: código e carga horária";
        TemaIf.EstilizarBotao(btnRelAlunos, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);
        TemaIf.EstilizarBotao(btnRelProfessores, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.TextoSecundario);
        TemaIf.EstilizarBotao(btnRelDisciplinas, TemaIf.VerdeClaro, TemaIf.VerdeBorda, TemaIf.VerdeEscuro);

        gradeRelatorio.Columns.Clear();
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Código", FillWeight = 20 });
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Disciplina", FillWeight = 50 });
        gradeRelatorio.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Carga horária", FillWeight = 30 });
        gradeRelatorio.Rows.Clear();
    }
}