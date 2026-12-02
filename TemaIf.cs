namespace GerenciamentoEscolar;

internal static class TemaIf 
{
    public static readonly Color VerdeEscuro = Color.FromArgb(20, 92, 48);
    public static readonly Color VerdeMedio = Color.FromArgb(46, 125, 50);
    public static readonly Color VerdeClaro = Color.FromArgb(214, 238, 220);
    public static readonly Color VerdeBorda = Color.FromArgb(148, 198, 160);
    public static readonly Color FundoCard = Color.FromArgb(242, 248, 244);
    public static readonly Color BordaCard = Color.FromArgb(198, 224, 205);
    public static readonly Color TextoSecundario = Color.FromArgb(80, 98, 86);
    public static readonly Color VermelhoClaro = Color.FromArgb(250, 224, 224);
    public static readonly Color VermelhoBorda = Color.FromArgb(220, 165, 165);
    public static readonly Color VermelhoTexto = Color.FromArgb(145, 35, 35);

    public static void EstilizarBotaoAba(Button botao, bool ativo)
    {
        botao.AutoSize = true;
        botao.Height = 30;
        botao.Padding = new Padding(10, 4, 10, 4);
        botao.Margin = new Padding(0, 0, 6, 0);
        botao.FlatStyle = FlatStyle.Flat;
        botao.UseVisualStyleBackColor = false;
        botao.Font = new Font("Segoe UI", 9F, ativo ? FontStyle.Bold : FontStyle.Regular);
        botao.BackColor = ativo ? VerdeClaro : FundoCard;
        botao.ForeColor = ativo ? VerdeEscuro : TextoSecundario;
        botao.FlatAppearance.BorderColor = ativo ? VerdeBorda : BordaCard;
    }

    public static void EstilizarBotao(Button botao, Color fundo, Color borda, Color texto, bool alinharEsquerda = false)
    {
        botao.AutoSize = !alinharEsquerda;
        botao.Height = alinharEsquerda ? 34 : 30;
        botao.Padding = new Padding(10, 4, 10, 4);
        botao.Margin = new Padding(0, 0, 8, 8);
        botao.FlatStyle = FlatStyle.Flat;
        botao.UseVisualStyleBackColor = false;
        botao.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        botao.BackColor = fundo;
        botao.ForeColor = texto;
        botao.FlatAppearance.BorderColor = borda;
        if (alinharEsquerda)
            botao.TextAlign = ContentAlignment.MiddleLeft;
    }

    public static Label CriarTituloSecao(string texto, int margemInferior = 8)
    {
        return new Label
        {
            Text = texto,
            ForeColor = VerdeEscuro,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, margemInferior)
        };
    }

    public static Label CriarLabelCampo(string texto, int margemDireita = 0)
    {
        return new Label
        {
            Text = texto,
            ForeColor = TextoSecundario,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
            AutoSize = true,
            Margin = new Padding(0, 0, margemDireita, 3)
        };
    }

    public static TextBox CriarCampoTexto(string placeholder, int margemDireita = 0, int margemInferior = 8)
    {
        return new TextBox
        {
            PlaceholderText = placeholder,
            Font = new Font("Segoe UI", 9.5F),
            ForeColor = TextoSecundario,
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, margemDireita, margemInferior)
        };
    }

    public static ComboBox CriarComboSimples(string textoInicial, int margemDireita = 8)
    {
        var combo = new ComboBox
        {
            Font = new Font("Segoe UI", 9F),
            ForeColor = TextoSecundario,
            BackColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Width = 175,
            Margin = new Padding(0, 0, margemDireita, 0)
        };
        combo.Items.Add(textoInicial);
        combo.SelectedIndex = 0;
        return combo;
    }

    public static DataGridView CriarGradeBase()
    {
        var grade = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoGenerateColumns = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
            GridColor = BordaCard,
            EnableHeadersVisualStyles = false,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
            ColumnHeadersHeight = 30
        };

        grade.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = VerdeClaro,
            ForeColor = VerdeEscuro,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            SelectionBackColor = VerdeClaro,
            SelectionForeColor = VerdeEscuro
        };

        grade.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = TextoSecundario,
            Font = new Font("Segoe UI", 9F),
            SelectionBackColor = FundoCard,
            SelectionForeColor = VerdeEscuro
        };

        return grade;
    }
}
