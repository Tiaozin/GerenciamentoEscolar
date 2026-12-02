namespace GerenciamentoEscolar;

public partial class TelaInicialForm
{
    private readonly TextBox txtProfNome = TemaIf.CriarCampoTexto("Nome completo...", 10);
    private readonly TextBox txtProfId = TemaIf.CriarCampoTexto("Ex.: P-104...", 0);
    private readonly TextBox txtProfEmail = TemaIf.CriarCampoTexto("Ex.: professor@ifmg.edu.br...", 10);
    private readonly TextBox txtProfArea = TemaIf.CriarCampoTexto("Ex.: Computação...", 0);

    private readonly Button btnProfNovo = new() { Text = "Novo" };
    private readonly Button btnProfSalvar = new() { Text = "Salvar" };
    private readonly Button btnProfExcluir = new() { Text = "Excluir" };

    private readonly DataGridView gradeProfessores = TemaIf.CriarGradeBase();

    private Control MontarConteudoProfessores()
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

        layout.Controls.Add(MontarFormularioProfessores(), 0, 0);
        layout.Controls.Add(MontarBotoesProfessores(), 0, 1);
        layout.Controls.Add(MontarGradeProfessores(), 0, 2);

        return layout;
    }

    private Control MontarFormularioProfessores()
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
        campos.Controls.Add(TemaIf.CriarLabelCampo("Identificação funcional", 0), 1, 0);
        campos.Controls.Add(txtProfNome, 0, 1);
        campos.Controls.Add(txtProfId, 1, 1);

        campos.Controls.Add(TemaIf.CriarLabelCampo("E-mail", 10), 0, 2);
        campos.Controls.Add(TemaIf.CriarLabelCampo("Área de atuação", 0), 1, 2);
        campos.Controls.Add(txtProfEmail, 0, 3);
        campos.Controls.Add(txtProfArea, 1, 3);

        container.Controls.Add(TemaIf.CriarTituloSecao("Dados do registro"), 0, 0);
        container.Controls.Add(campos, 0, 1);

        return container;
    }

    private Control MontarBotoesProfessores()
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

        TemaIf.EstilizarBotao(btnProfNovo, TemaIf.VerdeClaro, TemaIf.VerdeBorda, TemaIf.VerdeEscuro);
        TemaIf.EstilizarBotao(btnProfSalvar, TemaIf.FundoCard, TemaIf.BordaCard, TemaIf.VerdeMedio);
        TemaIf.EstilizarBotao(btnProfExcluir, TemaIf.VermelhoClaro, TemaIf.VermelhoBorda, TemaIf.VermelhoTexto);

        painel.Controls.AddRange(new Control[] { btnProfNovo, btnProfSalvar, btnProfExcluir });
        return painel;
    }

    private Control MontarGradeProfessores()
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
        container.Controls.Add(gradeProfessores, 0, 1);

        _ = CarregarAsync("Professores");

        return container;
    }
}