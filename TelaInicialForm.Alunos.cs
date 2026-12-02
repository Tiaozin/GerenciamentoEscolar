namespace GerenciamentoEscolar;

public partial class TelaInicialForm
{
    private readonly TextBox txtAlunoNome = TemaIf.CriarCampoTexto("Nome completo...", 10);
    private readonly TextBox txtAlunoMatricula = TemaIf.CriarCampoTexto("Ex.: 202601...", 0);
    private readonly DateTimePicker dtpAlunoNascimento = new()
    {
        Format = DateTimePickerFormat.Custom,
        CustomFormat = "dd/MM/yyyy",
        Font = new Font("Segoe UI", 9.5F),
        ForeColor = TemaIf.TextoSecundario,
        BackColor = Color.White,
        Dock = DockStyle.Fill,
        Margin = new Padding(0, 0, 10, 8),
        MaxDate = DateTime.Now
    };
    private readonly TextBox txtAlunoEmail = TemaIf.CriarCampoTexto("Ex.: aluno@ifmg.edu.br...", 0);

    private readonly Button btnAlunoNovo = new() { Text = "Novo" };
    private readonly Button btnAlunoSalvar = new() { Text = "Salvar" };
    private readonly Button btnAlunoExcluir = new() { Text = "Excluir" };

    private readonly DataGridView gradeAlunos = TemaIf.CriarGradeBase();

    private Control MontarConteudoAlunos()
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

        layout.Controls.Add(MontarFormularioAlunos(), 0, 0);
        layout.Controls.Add(MontarBotoesAlunos(), 0, 1);
        layout.Controls.Add(MontarGradeAlunos(), 0, 2);

        return layout;
    }

    private Control MontarFormularioAlunos()
    {
        var container = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            BackColor = Color.White
        };

        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        container.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var campos = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 4,
            Margin = new Padding(0)
        };

        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        campos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        for (int i = 0; i < 4; i++)
            campos.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        campos.Controls.Add(TemaIf.CriarLabelCampo("Nome", 10), 0, 0);
        campos.Controls.Add(TemaIf.CriarLabelCampo("Matrícula", 0), 1, 0);
        campos.Controls.Add(txtAlunoNome, 0, 1);
        campos.Controls.Add(txtAlunoMatricula, 1, 1);

        campos.Controls.Add(TemaIf.CriarLabelCampo("Data de nascimento", 10), 0, 2);
        campos.Controls.Add(TemaIf.CriarLabelCampo("E-mail", 0), 1, 2);
        campos.Controls.Add(dtpAlunoNascimento, 0, 3);
        campos.Controls.Add(txtAlunoEmail, 1, 3);

        container.Controls.Add(TemaIf.CriarTituloSecao("Dados do registro"), 0, 0);
        container.Controls.Add(campos, 0, 1);

        return container;
    }

    private Control MontarBotoesAlunos()
    {
        var painel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 2, 0, 6),
            BackColor = Color.White
        };

        TemaIf.EstilizarBotao(btnAlunoNovo, TemaIf.VerdeClaro, TemaIf.VerdeBorda, TemaIf.VerdeEscuro);
        TemaIf.EstilizarBotao(btnAlunoSalvar, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.VerdeMedio);
        TemaIf.EstilizarBotao(btnAlunoExcluir, TemaIf.VermelhoClaro, TemaIf.VermelhoBorda, TemaIf.VermelhoTexto);

        painel.Controls.AddRange(new Control[] { btnAlunoNovo, btnAlunoSalvar, btnAlunoExcluir });
        return painel;
    }

    private Control MontarGradeAlunos()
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

        container.Controls.Add(TemaIf.CriarTituloSecao("Registros cadastrados"), 0, 0);
        container.Controls.Add(gradeAlunos, 0, 1);

        _ = CarregarAsync("Alunos");

        return container;
    }
}