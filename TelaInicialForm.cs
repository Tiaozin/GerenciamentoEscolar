using MySql.Data.MySqlClient;
using System.Data;
namespace GerenciamentoEscolar;

public partial class TelaInicialForm : Form
{
    private int idAlunoSelecionado; // usa quando seleciona linha
    private int idProfessorSelecionado; // usa quando seleciona linha
    private int idDisciplinaSelecionada; // usa quando seleciona linha
    private const string ConnectionString =
    "Server=localhost;Port=3306;Database=gerenciamentoescolar;" +
    "User ID=app_inscricoes;Password=root;";

    public TelaInicialForm()
    {
        MontarTela();
        ConfigurarNavegacao();
        SelecionarAba(AbaAtual.Inicio);
        Shown += async (_, _) => await CarregarInicio();
        // TestarConexaoAsync();
        ConectarEventos();
    }

    private async Task TestarConexaoAsync()
    {
        try
        {
            using var conexao = new MySqlConnection(ConnectionString);
            await conexao.OpenAsync();
            MessageBox.Show("Conexão estabelecida com sucesso.");
        }
        catch (MySqlException ex)
        {
            MessageBox.Show($"Falha na conexão: {ex.Message}");
        }
    }

    private void ConectarEventos()
    {
        btnAlunoSalvar.Click += async (_, _) => await InserirAsync("Aluno");
        btnProfSalvar.Click += async (_, _) => await InserirAsync("Professor");
        btnDiscSalvar.Click += async (_, _) => await InserirAsync("Disciplina");
        cmbDisciplinaSelecionada.SelectedIndexChanged += async (_, _) => await CarregarVinculosDisciplinaAsync();
        btnIncluirAluno.Click += async (_, _) => await IncluirAlunoAsync();
        btnIncluirProfessor.Click += async (_, _) => await IncluirProfessorAsync();
        btnAlunoNovo.Click += (_, _) => PrepararNovo("Aluno");
        btnProfNovo.Click += (_, _) => PrepararNovo("Professor");
        btnDiscNovo.Click += (_, _) => PrepararNovo("Disciplina");
        gradeAlunos.CellClick += (_, e) => SelecionarRegistro("Aluno", gradeAlunos, e);
        gradeProfessores.CellClick += (_, e) => SelecionarRegistro("Professor", gradeProfessores, e);
        gradeDisciplinas.CellClick += (_, e) => SelecionarRegistro("Disciplina", gradeDisciplinas, e);
    }

    private async Task CarregarInicio()
    {
        const string countAluno = "SELECT COUNT(*) FROM Aluno;";
        const string countProfessor = "SELECT COUNT(*) FROM Professor;";
        const string countDisciplina = "SELECT COUNT(*) FROM Disciplina;";

        try
        {
            using var conexao = new MySqlConnection(ConnectionString);
            await conexao.OpenAsync();

            using var cmdAluno = new MySqlCommand(countAluno, conexao);
            object? resAluno = await cmdAluno.ExecuteScalarAsync();

            using var cmdProfessor = new MySqlCommand(countProfessor, conexao);
            object? resProfessor = await cmdProfessor.ExecuteScalarAsync();

            using var cmdDisciplina = new MySqlCommand(countDisciplina, conexao);
            object? resDisciplina = await cmdDisciplina.ExecuteScalarAsync();

            lblValorAlunos.Text = Convert.ToInt32(resAluno).ToString();
            lblValorProfessores.Text = Convert.ToInt32(resProfessor).ToString();
            lblValorDisciplinas.Text = Convert.ToInt32(resDisciplina).ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar visão geral: {ex.Message}");
        }
    }

    private async Task CarregarAsync(string carregar)
    {
        if (carregar == "Alunos")
        {
            const string sql = """
        SELECT IdAluno, Matricula, Nome, DataNascimento, Email
        FROM Aluno
        ORDER BY IdAluno;
        """;

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                using var leitor = await comando.ExecuteReaderAsync();

                var tabela = new System.Data.DataTable();
                tabela.Load(leitor);

                gradeAlunos.AutoGenerateColumns = true;
                gradeAlunos.DataSource = tabela;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar alunos: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else if (carregar == "Professores")
        {
            const string sql = """
        SELECT IdProfessor, IdentificacaoFuncional, Nome, Email, AreaAtuacao
        FROM Professor
        ORDER BY IdProfessor;
        """;

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                using var leitor = await comando.ExecuteReaderAsync();

                var tabela = new System.Data.DataTable();
                tabela.Load(leitor);

                gradeProfessores.AutoGenerateColumns = true;
                gradeProfessores.DataSource = tabela;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar professores: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else if (carregar == "Disciplinas")
        {
            const string sql = """
        SELECT IdDisciplina, Codigo, Nome, CargaHoraria
        FROM Disciplina
        ORDER BY IdDisciplina;
        """;

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                using var leitor = await comando.ExecuteReaderAsync();

                var tabela = new System.Data.DataTable();
                tabela.Load(leitor);

                gradeDisciplinas.AutoGenerateColumns = true;
                gradeDisciplinas.DataSource = tabela;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar professores: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
            MessageBox.Show("Erro ao carregar dados...");
    }
    private void PrepararNovo(string tipo)
    {
        if (tipo == "Aluno")
        {
            txtAlunoNome.Clear();
            txtAlunoMatricula.Clear();
            dtpAlunoNascimento.Value = DateTime.Today;
            txtAlunoEmail.Clear();
            gradeAlunos.ClearSelection();
            btnAlunoSalvar.Text = "Salvar";
            btnAlunoExcluir.Enabled = false;
            txtAlunoNome.Focus();
        }
        else if (tipo == "Professor")
        {
            txtProfId.Clear();
            txtProfNome.Clear();
            txtProfEmail.Clear();
            txtProfArea.Clear();
            gradeProfessores.ClearSelection();
            btnProfSalvar.Text = "Salvar";
            btnProfExcluir.Enabled = false;
            txtProfNome.Focus();
        }
        else if (tipo == "Disciplina")
        {
            txtDiscCodigo.Clear();
            txtDiscNome.Clear();
            txtDiscCargaHoraria.Clear();
            gradeDisciplinas.ClearSelection();
            btnDiscSalvar.Text = "Salvar";
            btnDiscExcluir.Enabled = false;
            txtDiscCodigo.Focus();
        }

    }

    private async Task InserirAsync(string inserir)
    {
        if (inserir == "Aluno")
        {
            string matricula = txtAlunoMatricula.Text.Trim();
            string nome = txtAlunoNome.Text.Trim();
            DateTime dataNascimento = dtpAlunoNascimento.Value.Date;
            string email = txtAlunoEmail.Text.Trim();

            const string sql = """
        INSERT INTO Aluno (Matricula, Nome, DataNascimento, Email)
        VALUES (@Matricula, @Nome, @DataNascimento, @Email);
        """;

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@Matricula", matricula);
                comando.Parameters.AddWithValue("@Nome", nome);
                comando.Parameters.Add("@DataNascimento", MySqlDbType.Date).Value = dataNascimento;
                comando.Parameters.AddWithValue("@Email", email);

                await comando.ExecuteNonQueryAsync();
                await CarregarAsync("Alunos");

                PrepararNovo("Aluno");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inserir aluno: {ex.Message}");
            }
        }
        else if (inserir == "Professor")
        {
            string idFuncional = txtProfId.Text.Trim();
            string nome = txtProfNome.Text.Trim();
            string email = txtProfEmail.Text.Trim();
            string areaAtuacao = txtProfArea.Text.Trim();

            const string sql = """
        INSERT INTO Professor (IdentificacaoFuncional, Nome, Email, AreaAtuacao)
        VALUES (@IdentificacaoFuncional, @Nome, @Email, @AreaAtuacao);
        """;

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@IdentificacaoFuncional", idFuncional);
                comando.Parameters.AddWithValue("@Nome", nome);
                comando.Parameters.AddWithValue("@Email", email);
                comando.Parameters.AddWithValue("@AreaAtuacao", areaAtuacao);

                await comando.ExecuteNonQueryAsync();
                await CarregarAsync("Professores");

                PrepararNovo("Professor");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inserir professor: {ex.Message}");
            }
        }
        else if (inserir == "Disciplina")
        {
            string codigo = txtDiscCodigo.Text.Trim();
            string nome = txtDiscNome.Text.Trim();
            string cargaTexto = txtDiscCargaHoraria.Text.Trim();

            if (!int.TryParse(cargaTexto, out int cargaHoraria) || cargaHoraria <= 0)
            {
                MessageBox.Show("Informe uma carga horária válida (número maior que zero).");
                txtDiscCargaHoraria.Focus();
                return;
            }

            const string sql = """
        INSERT INTO Disciplina (Codigo, Nome, CargaHoraria)
        VALUES (@Codigo, @Nome, @CargaHoraria);
        """;

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@Codigo", codigo);
                comando.Parameters.AddWithValue("@Nome", nome);
                comando.Parameters.AddWithValue("@CargaHoraria", cargaHoraria);

                await comando.ExecuteNonQueryAsync();
                await CarregarAsync("Disciplinas");

                PrepararNovo("Disciplina");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao inserir disciplina: {ex.Message}");
            }
        }
    }

    private async Task CarregarCombosAsync()
    {
        const string sqlDisciplinas = "SELECT IdDisciplina, Codigo, Nome FROM Disciplina ORDER BY Nome;";
        const string sqlAlunos = "SELECT IdAluno, Matricula, Nome FROM Aluno ORDER BY Nome;";
        const string sqlProfessores = "SELECT IdProfessor, IdentificacaoFuncional, Nome FROM Professor ORDER BY Nome;";

        try
        {
            using var conexao = new MySqlConnection(ConnectionString);
            await conexao.OpenAsync();

            cmbDisciplinaSelecionada.Items.Clear();
            using (var cmdDisc = new MySqlCommand(sqlDisciplinas, conexao))
            using (var leitorDisc = await cmdDisc.ExecuteReaderAsync())
            {
                while (await leitorDisc.ReadAsync())
                {
                    cmbDisciplinaSelecionada.Items.Add(new ItemDisciplina(
                        Convert.ToInt32(leitorDisc["IdDisciplina"]),
                        leitorDisc["Codigo"].ToString() ?? "",
                        leitorDisc["Nome"].ToString() ?? ""));
                }
            }
            if (cmbDisciplinaSelecionada.Items.Count > 0)
                cmbDisciplinaSelecionada.SelectedIndex = 0;

            while (cmbSelecionarAluno.Items.Count > 1)
                cmbSelecionarAluno.Items.RemoveAt(1);

            using (var cmdAluno = new MySqlCommand(sqlAlunos, conexao))
            using (var leitorAluno = await cmdAluno.ExecuteReaderAsync())
            {
                while (await leitorAluno.ReadAsync())
                {
                    cmbSelecionarAluno.Items.Add(new ItemAluno(
                        Convert.ToInt32(leitorAluno["IdAluno"]),
                        leitorAluno["Matricula"].ToString() ?? "",
                        leitorAluno["Nome"].ToString() ?? ""));
                }
            }
            cmbSelecionarAluno.SelectedIndex = 0;

            while (cmbSelecionarProfessor.Items.Count > 1)
                cmbSelecionarProfessor.Items.RemoveAt(1);

            using (var cmdProf = new MySqlCommand(sqlProfessores, conexao))
            using (var leitorProf = await cmdProf.ExecuteReaderAsync())
            {
                while (await leitorProf.ReadAsync())
                {
                    cmbSelecionarProfessor.Items.Add(new ItemProfessor(
                        Convert.ToInt32(leitorProf["IdProfessor"]),
                        leitorProf["IdentificacaoFuncional"].ToString() ?? "",
                        leitorProf["Nome"].ToString() ?? ""));
                }
            }
            cmbSelecionarProfessor.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar dados da matrícula: {ex.Message}");
        }

        await CarregarVinculosDisciplinaAsync();
    }

    private async Task CarregarVinculosDisciplinaAsync()
    {
        if (_fluxoAlunosMatriculados is null || _fluxoProfessoresVinculados is null)
            return;

        LimparLinhasVinculo(_fluxoAlunosMatriculados);
        LimparLinhasVinculo(_fluxoProfessoresVinculados);

        if (cmbDisciplinaSelecionada.SelectedItem is not ItemDisciplina disciplina)
            return;

        const string sqlAlunos = """
        SELECT a.IdAluno, a.Matricula, a.Nome
        FROM MatriculaAluno m
        INNER JOIN Aluno a ON a.IdAluno = m.IdAluno
        WHERE m.IdDisciplina = @IdDisciplina
        ORDER BY a.Nome;
        """;

        const string sqlProfessores = """
        SELECT p.IdProfessor, p.IdentificacaoFuncional, p.Nome
        FROM VinculoProfessor v
        INNER JOIN Professor p ON p.IdProfessor = v.IdProfessor
        WHERE v.IdDisciplina = @IdDisciplina
        ORDER BY p.Nome;
        """;

        try
        {
            using var conexao = new MySqlConnection(ConnectionString);
            await conexao.OpenAsync();

            using (var cmdAlunos = new MySqlCommand(sqlAlunos, conexao))
            {
                cmdAlunos.Parameters.AddWithValue("@IdDisciplina", disciplina.IdDisciplina);
                using var leitor = await cmdAlunos.ExecuteReaderAsync();
                while (await leitor.ReadAsync())
                {
                    int idAluno = Convert.ToInt32(leitor["IdAluno"]);
                    string matricula = leitor["Matricula"].ToString() ?? "";
                    string nome = leitor["Nome"].ToString() ?? "";

                    _fluxoAlunosMatriculados.Controls.Add(CriarLinhaVinculo(
                        $"{nome} · {matricula}",
                        new { IdAluno = idAluno, IdDisciplina = disciplina.IdDisciplina },
                        _fluxoAlunosMatriculados));
                }
            }

            using (var cmdProfs = new MySqlCommand(sqlProfessores, conexao))
            {
                cmdProfs.Parameters.AddWithValue("@IdDisciplina", disciplina.IdDisciplina);
                using var leitor = await cmdProfs.ExecuteReaderAsync();
                while (await leitor.ReadAsync())
                {
                    int idProfessor = Convert.ToInt32(leitor["IdProfessor"]);
                    string idFuncional = leitor["IdentificacaoFuncional"].ToString() ?? "";
                    string nome = leitor["Nome"].ToString() ?? "";

                    _fluxoProfessoresVinculados.Controls.Add(CriarLinhaVinculo(
                        $"{nome} · {idFuncional}",
                        new { IdProfessor = idProfessor, IdDisciplina = disciplina.IdDisciplina },
                        _fluxoProfessoresVinculados));
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar vínculos da disciplina: {ex.Message}");
        }
    }

    private static void LimparLinhasVinculo(FlowLayoutPanel fluxo)
    {
        for (int i = fluxo.Controls.Count - 1; i >= 0; i--)
        {
            if (fluxo.Controls[i] is Panel linha && linha.Tag is not null)
                fluxo.Controls.RemoveAt(i);
        }
    }

    private async Task IncluirAlunoAsync()
    {
        if (cmbDisciplinaSelecionada.SelectedItem is not ItemDisciplina disciplina ||
            cmbSelecionarAluno.SelectedItem is not ItemAluno aluno)
        {
            MessageBox.Show("Selecione uma disciplina e um aluno.");
            return;
        }

        const string sql = """
        INSERT INTO MatriculaAluno (IdAluno, IdDisciplina)
        VALUES (@IdAluno, @IdDisciplina);
        """;

        try
        {
            using var conexao = new MySqlConnection(ConnectionString);
            await conexao.OpenAsync();

            using var comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@IdAluno", aluno.IdAluno);
            comando.Parameters.AddWithValue("@IdDisciplina", disciplina.IdDisciplina);

            await comando.ExecuteNonQueryAsync();
            cmbSelecionarAluno.SelectedIndex = 0;
            await CarregarVinculosDisciplinaAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            MessageBox.Show("Esse aluno já está matriculado nessa disciplina.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao incluir aluno: {ex.Message}");
        }
    }

    private async Task IncluirProfessorAsync()
    {
        if (cmbDisciplinaSelecionada.SelectedItem is not ItemDisciplina disciplina ||
            cmbSelecionarProfessor.SelectedItem is not ItemProfessor professor)
        {
            MessageBox.Show("Selecione uma disciplina e um professor.");
            return;
        }

        const string sql = """
        INSERT INTO VinculoProfessor (IdProfessor, IdDisciplina)
        VALUES (@IdProfessor, @IdDisciplina);
        """;

        try
        {
            using var conexao = new MySqlConnection(ConnectionString);
            await conexao.OpenAsync();

            using var comando = new MySqlCommand(sql, conexao);
            comando.Parameters.AddWithValue("@IdProfessor", professor.IdProfessor);
            comando.Parameters.AddWithValue("@IdDisciplina", disciplina.IdDisciplina);

            await comando.ExecuteNonQueryAsync();
            cmbSelecionarProfessor.SelectedIndex = 0;
            await CarregarVinculosDisciplinaAsync();
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            MessageBox.Show("Esse professor já está vinculado a essa disciplina.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao incluir professor: {ex.Message}");
        }
    }

    private void SelecionarRegistro(string tipo, DataGridView grade, DataGridViewCellEventArgs args)
    {
        if (args.RowIndex < 0)
            return;

        if (grade.Rows[args.RowIndex].DataBoundItem is not DataRowView linha)
            return;

        if (tipo == "Aluno")
        {
            idAlunoSelecionado = Convert.ToInt32(linha["IdAluno"]);
            txtAlunoMatricula.Text = linha["Matricula"].ToString() ?? string.Empty;
            txtAlunoNome.Text = linha["Nome"].ToString() ?? string.Empty;
            dtpAlunoNascimento.Value = Convert.ToDateTime(linha["DataNascimento"]);
            txtAlunoEmail.Text = linha["Email"].ToString() ?? string.Empty;
            btnAlunoSalvar.Text = "Atualizar";
            btnAlunoExcluir.Enabled = true;
        }
        else if (tipo == "Professor")
        {
            idProfessorSelecionado = Convert.ToInt32(linha["IdProfessor"]);
            txtProfId.Text = linha["IdentificacaoFuncional"].ToString() ?? string.Empty;
            txtProfNome.Text = linha["Nome"].ToString() ?? string.Empty;
            txtProfEmail.Text = linha["Email"].ToString() ?? string.Empty;
            txtProfArea.Text = linha["AreaAtuacao"].ToString() ?? string.Empty;
            btnProfSalvar.Text = "Atualizar";
            btnProfExcluir.Enabled = true;
        }
        else if (tipo == "Disciplina")
        {
            idDisciplinaSelecionada = Convert.ToInt32(linha["IdDisciplina"]);
            txtDiscCodigo.Text = linha["Codigo"].ToString() ?? string.Empty;
            txtDiscNome.Text = linha["Nome"].ToString() ?? string.Empty;
            txtDiscCargaHoraria.Text = linha["CargaHoraria"].ToString() ?? string.Empty;
            btnDiscSalvar.Text = "Atualizar";
            btnDiscExcluir.Enabled = true;
        }
    }

}