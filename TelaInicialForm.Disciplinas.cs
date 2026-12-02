namespace GerenciamentoEscolar;

public partial class TelaInicialForm
{
    private readonly TextBox txtDiscCodigo = TemaIf.CriarCampoTexto("Ex.: LP2...", 10);
    private readonly TextBox txtDiscNome = TemaIf.CriarCampoTexto("Nome da disciplina...", 0);
    private readonly TextBox txtDiscCargaHoraria = TemaIf.CriarCampoTexto("Ex.: 80 (em horas)...", 10);

    private readonly Button btnDiscNovo = new() { Text = "Novo" };
    private readonly Button btnDiscSalvar = new() { Text = "Salvar" };
    private readonly Button btnDiscExcluir = new() { Text = "Excluir" };

    private readonly DataGridView gradeDisciplinas = TemaIf.CriarGradeBase();

    private Control MontarConteudoDisciplinas()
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

        layout.Controls.Add(MontarFormularioDisciplinas(), 0, 0);
        layout.Controls.Add(MontarBotoesDisciplinas(), 0, 1);
        layout.Controls.Add(MontarGradeDisciplinas(), 0, 2);

        return layout;
    }

    private Control MontarFormularioDisciplinas()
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

        campos.Controls.Add(TemaIf.CriarLabelCampo("Código", 10), 0, 0);
        campos.Controls.Add(TemaIf.CriarLabelCampo("Nome", 0), 1, 0);
        campos.Controls.Add(txtDiscCodigo, 0, 1);
        campos.Controls.Add(txtDiscNome, 1, 1);

        campos.Controls.Add(TemaIf.CriarLabelCampo("Carga horária", 10), 0, 2);
        campos.Controls.Add(new Panel { Height = 1, Dock = DockStyle.Fill }, 1, 2);
        campos.Controls.Add(txtDiscCargaHoraria, 0, 3);

        container.Controls.Add(TemaIf.CriarTituloSecao("Dados do registro"), 0, 0);
        container.Controls.Add(campos, 0, 1);

        return container;
    }

    private Control MontarBotoesDisciplinas()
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

        TemaIf.EstilizarBotao(btnDiscNovo, TemaIf.VerdeClaro, TemaIf.VerdeBorda, TemaIf.VerdeEscuro);
        TemaIf.EstilizarBotao(btnDiscSalvar, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.VerdeMedio);
        TemaIf.EstilizarBotao(btnDiscExcluir, TemaIf.VermelhoClaro, TemaIf.VermelhoBorda, TemaIf.VermelhoTexto);

        painel.Controls.AddRange(new Control[] { btnDiscNovo, btnDiscSalvar, btnDiscExcluir });
        return painel;
    }

    private Control MontarGradeDisciplinas()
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
        container.Controls.Add(gradeDisciplinas, 0, 1);

        _ = CarregarAsync("Disciplinas");

        return container;
    }
}