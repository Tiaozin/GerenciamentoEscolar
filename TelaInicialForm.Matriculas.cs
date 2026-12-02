namespace GerenciamentoEscolar;

public partial class TelaInicialForm
{
    private sealed record ItemDisciplina(int IdDisciplina, string Codigo, string Nome)
    {
        public override string ToString() => $"{Nome} ({Codigo})";
    }

    private sealed record ItemAluno(int IdAluno, string Matricula, string Nome)
    {
        public override string ToString() => $"{Nome} · {Matricula}";
    }

    private sealed record ItemProfessor(int IdProfessor, string IdentificacaoFuncional, string Nome)
    {
        public override string ToString() => $"{Nome} · {IdentificacaoFuncional}";
    }

    private readonly ComboBox cmbDisciplinaSelecionada = new()
    {
        Font = new Font("Segoe UI", 9.5F),
        ForeColor = TemaIf.TextoSecundario,
        BackColor = Color.White,
        FlatStyle = FlatStyle.Flat,
        DropDownStyle = ComboBoxStyle.DropDownList,
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 0, 0, 8)
    };

    private readonly ComboBox cmbSelecionarAluno = TemaIf.CriarComboSimples("Selecionar aluno...", 6);
    private readonly Button btnIncluirAluno = new() { Text = "Incluir" };

    private readonly ComboBox cmbSelecionarProfessor = TemaIf.CriarComboSimples("Selecionar professor...", 6);
    private readonly Button btnIncluirProfessor = new() { Text = "Incluir" };

    private FlowLayoutPanel? _fluxoAlunosMatriculados;
    private FlowLayoutPanel? _fluxoProfessoresVinculados;

    private Control MontarConteudoMatriculas()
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
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        layout.Controls.Add(MontarSelecaoDisciplina(), 0, 0);
        layout.Controls.Add(MontarColunasVinculos(), 0, 1);

        return layout;
    }

    private Control MontarSelecaoDisciplina()
    {
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 8),
            BackColor = Color.White
        };

        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        container.Controls.Add(TemaIf.CriarTituloSecao("Disciplina selecionada", 6), 0, 0);
        container.Controls.Add(cmbDisciplinaSelecionada, 0, 1);

        return container;
    }

    private Control MontarColunasVinculos()
    {
        var gradeColunas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0),
            BackColor = Color.White
        };

        gradeColunas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        gradeColunas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        gradeColunas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        TemaIf.EstilizarBotao(btnIncluirAluno, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.VerdeMedio);
        btnIncluirAluno.Margin = new Padding(0);

        TemaIf.EstilizarBotao(btnIncluirProfessor, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.VerdeMedio);
        btnIncluirProfessor.Margin = new Padding(0);

        var painelAlunos = CriarCaixaVinculo(
            "Alunos matriculados",
            cmbSelecionarAluno,
            btnIncluirAluno,
            out _fluxoAlunosMatriculados,
            margemDireita: 10);

        var painelProfessores = CriarCaixaVinculo(
            "Professores vinculados",
            cmbSelecionarProfessor,
            btnIncluirProfessor,
            out _fluxoProfessoresVinculados,
            margemDireita: 0);

        gradeColunas.Controls.Add(painelAlunos, 0, 0);
        gradeColunas.Controls.Add(painelProfessores, 1, 0);

        return gradeColunas;
    }

    private static Panel CriarCaixaVinculo(
        string titulo,
        ComboBox combo,
        Button btnIncluir,
        out FlowLayoutPanel fluxoSaida,
        int margemDireita)
    {
        var box = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(10),
            Margin = new Padding(0, 0, margemDireita, 0),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var fluxo = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.White
        };

        var lblTitulo = new Label
        {
            Text = titulo,
            ForeColor = TemaIf.VerdeEscuro,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 6)
        };

        var lblAdicionar = TemaIf.CriarLabelCampo("Adicionar:", 0);
        lblAdicionar.Margin = new Padding(0, 0, 0, 3);

        var linhaAdicionar = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 0, 0, 10)
        };
        linhaAdicionar.Controls.Add(combo);
        linhaAdicionar.Controls.Add(btnIncluir);

        fluxo.Controls.Add(lblTitulo);
        fluxo.Controls.Add(lblAdicionar);
        fluxo.Controls.Add(linhaAdicionar);

        box.Controls.Add(fluxo);
        fluxoSaida = fluxo;
        return box;
    }

    private static Panel CriarLinhaVinculo(
        string descricao,
        object chaveVinculo,
        FlowLayoutPanel containerPai,
        Func<Task>? aoRemover = null)
    {
        var linha = new Panel
        {
            Size = new Size(320, 32),
            Margin = new Padding(0, 0, 0, 6),
            Padding = new Padding(8, 4, 8, 4),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Tag = chaveVinculo
        };

        var lblTexto = new Label
        {
            Text = descricao,
            ForeColor = TemaIf.TextoSecundario,
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            Location = new Point(8, 7)
        };

        var lblRemover = new Label
        {
            Text = "Remover",
            ForeColor = TemaIf.VermelhoTexto,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            AutoSize = true,
            Cursor = Cursors.Hand,
            Location = new Point(256, 8)
        };

        if (aoRemover is not null)
            lblRemover.Click += async (_, _) => await aoRemover();

        linha.Controls.Add(lblTexto);
        linha.Controls.Add(lblRemover);

        return linha;
    }
}