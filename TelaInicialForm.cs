using MySql.Data.MySqlClient;
using System.Data;
using System.Drawing.Printing;
using System.Net.Mail;
using System.Text;

namespace GerenciamentoEscolar;

public partial class TelaInicialForm : Form
{
    private int idAlunoSelecionado;
    private int idProfessorSelecionado;
    private int idDisciplinaSelecionada;
    private string _relatorioAtual = "Alunos";

    private const string ConnectionString =
        "Server=localhost;Port=3306;Database=gerenciamentoescolar;" +
        "User ID=app_gerenciamento;Password=1234;";

    public TelaInicialForm()
    {
        MontarTela();
        ConfigurarNavegacao();
        SelecionarAba(AbaAtual.Inicio);
        Shown += async (_, _) => await CarregarInicio();
        ConectarEventos();
    }

    private static bool EmailValido(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            var endereco = new MailAddress(email);
            return endereco.Address == email && email.Contains('.');
        }
        catch
        {
            return false;
        }
    }

    private void ConectarEventos()
    {
        cmbDisciplinaSelecionada.SelectedIndexChanged += async (_, _) => await CarregarVinculosDisciplinaAsync();
        btnIncluirAluno.Click += async (_, _) => await IncluirAlunoAsync();
        btnIncluirProfessor.Click += async (_, _) => await IncluirProfessorAsync();
        btnAlunoNovo.Click += (_, _) => PrepararNovo("Aluno");
        btnProfNovo.Click += (_, _) => PrepararNovo("Professor");
        btnDiscNovo.Click += (_, _) => PrepararNovo("Disciplina");
        gradeAlunos.CellClick += (_, e) => SelecionarRegistro("Aluno", gradeAlunos, e);
        gradeProfessores.CellClick += (_, e) => SelecionarRegistro("Professor", gradeProfessores, e);
        gradeDisciplinas.CellClick += (_, e) => SelecionarRegistro("Disciplina", gradeDisciplinas, e);
        btnAlunoExcluir.Click += async (_, _) => await ExcluirAsync("Aluno");
        btnProfExcluir.Click += async (_, _) => await ExcluirAsync("Professor");
        btnDiscExcluir.Click += async (_, _) => await ExcluirAsync("Disciplina");

        btnAlunoSalvar.Click += async (_, _) =>
        {
            if (idAlunoSelecionado > 0)
                await AtualizarAsync("Aluno");
            else
                await InserirAsync("Aluno");
        };

        btnProfSalvar.Click += async (_, _) =>
        {
            if (idProfessorSelecionado > 0)
                await AtualizarAsync("Professor");
            else
                await InserirAsync("Professor");
        };

        btnDiscSalvar.Click += async (_, _) =>
        {
            if (idDisciplinaSelecionada > 0)
                await AtualizarAsync("Disciplina");
            else
                await InserirAsync("Disciplina");
        };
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
        catch (MySqlException ex)
        {
            MessageBox.Show($"Erro de banco ao carregar visão geral: {ex.Message}");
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

                var tabela = new DataTable();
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

                var tabela = new DataTable();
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

                var tabela = new DataTable();
                tabela.Load(leitor);

                gradeDisciplinas.AutoGenerateColumns = true;
                gradeDisciplinas.DataSource = tabela;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar disciplinas: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
        {
            MessageBox.Show("Tipo de consulta inválido.");
        }
    }

    private void PrepararNovo(string tipo)
    {
        idAlunoSelecionado = 0;
        idDisciplinaSelecionada = 0;
        idProfessorSelecionado = 0;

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

            if (string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Preencha matrícula e nome do aluno.");
                return;
            }

            if (!EmailValido(email))
            {
                MessageBox.Show("Informe um e-mail válido para o aluno.");
                txtAlunoEmail.Focus();
                return;
            }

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
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Já existe um aluno cadastrado com essa matrícula.");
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

            if (string.IsNullOrWhiteSpace(idFuncional) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Preencha a identificação funcional e o nome do professor.");
                return;
            }

            if (!EmailValido(email))
            {
                MessageBox.Show("Informe um e-mail válido para o professor.");
                txtProfEmail.Focus();
                return;
            }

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
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Já existe um professor cadastrado com essa identificação funcional.");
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

            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Preencha código e nome da disciplina.");
                return;
            }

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
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Já existe uma disciplina cadastrada com esse código.");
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

            await CarregarFiltroDisciplinasRelatorioAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar dados da matrícula: {ex.Message}");
        }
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
                    var chaveAluno = new { IdAluno = idAluno, IdDisciplina = disciplina.IdDisciplina };

                    _fluxoAlunosMatriculados.Controls.Add(CriarLinhaVinculo(
                        $"{nome} · {matricula}",
                        chaveAluno,
                        _fluxoAlunosMatriculados,
                        () => RemoverVinculoAsync("MatriculaAluno", chaveAluno)));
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
                    var chaveProf = new { IdProfessor = idProfessor, IdDisciplina = disciplina.IdDisciplina };

                    _fluxoProfessoresVinculados.Controls.Add(CriarLinhaVinculo(
                        $"{nome} · {idFuncional}",
                        chaveProf,
                        _fluxoProfessoresVinculados,
                        () => RemoverVinculoAsync("VinculoProfessor", chaveProf)));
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

    private async Task ExcluirAsync(string excluir)
    {
        if (excluir == "Aluno")
        {
            if (idAlunoSelecionado <= 0)
            {
                MessageBox.Show("Selecione um aluno na grade para excluir.");
                return;
            }

            var confirmar = MessageBox.Show(
                "Deseja realmente excluir este aluno?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM Aluno WHERE IdAluno = @IdAluno;";

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@IdAluno", idAlunoSelecionado);

                await comando.ExecuteNonQueryAsync();

                await CarregarAsync("Alunos");
                PrepararNovo("Aluno");
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Não é possível excluir: o aluno está matriculado em uma disciplina.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir aluno: {ex.Message}");
            }
        }
        else if (excluir == "Professor")
        {
            if (idProfessorSelecionado <= 0)
            {
                MessageBox.Show("Selecione um professor na grade para excluir.");
                return;
            }

            var confirmar = MessageBox.Show(
                "Deseja realmente excluir este professor?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM Professor WHERE IdProfessor = @IdProfessor;";

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@IdProfessor", idProfessorSelecionado);

                await comando.ExecuteNonQueryAsync();

                await CarregarAsync("Professores");
                PrepararNovo("Professor");
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Não é possível excluir: o professor está vinculado a uma disciplina.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir professor: {ex.Message}");
            }
        }
        else if (excluir == "Disciplina")
        {
            if (idDisciplinaSelecionada <= 0)
            {
                MessageBox.Show("Selecione uma disciplina na grade para excluir.");
                return;
            }

            var confirmar = MessageBox.Show(
                "Deseja realmente excluir esta disciplina?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM Disciplina WHERE IdDisciplina = @IdDisciplina;";

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@IdDisciplina", idDisciplinaSelecionada);

                await comando.ExecuteNonQueryAsync();

                await CarregarAsync("Disciplinas");
                PrepararNovo("Disciplina");
            }
            catch (MySqlException ex) when (ex.Number == 1451)
            {
                MessageBox.Show("Não é possível excluir: a disciplina possui alunos matriculados ou professores vinculados.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao excluir disciplina: {ex.Message}");
            }
        }
    }

    private async Task RemoverVinculoAsync(string tipo, object? dados)
    {
        if (dados is null)
            return;

        var propIdDisciplina = dados.GetType().GetProperty("IdDisciplina");
        if (propIdDisciplina is null)
            return;

        int idDisciplina = Convert.ToInt32(propIdDisciplina.GetValue(dados));

        if (tipo == "MatriculaAluno")
        {
            var propIdAluno = dados.GetType().GetProperty("IdAluno");
            if (propIdAluno is null)
                return;

            int idAluno = Convert.ToInt32(propIdAluno.GetValue(dados));

            var confirmar = MessageBox.Show(
                "Deseja remover este aluno da disciplina?",
                "Confirmar remoção",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM MatriculaAluno WHERE IdAluno = @IdAluno AND IdDisciplina = @IdDisciplina;";

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@IdAluno", idAluno);
                comando.Parameters.AddWithValue("@IdDisciplina", idDisciplina);

                await comando.ExecuteNonQueryAsync();
                await CarregarVinculosDisciplinaAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao remover aluno da disciplina: {ex.Message}");
            }
        }
        else if (tipo == "VinculoProfessor")
        {
            var propIdProfessor = dados.GetType().GetProperty("IdProfessor");
            if (propIdProfessor is null)
                return;

            int idProfessor = Convert.ToInt32(propIdProfessor.GetValue(dados));

            var confirmar = MessageBox.Show(
                "Deseja remover este professor da disciplina?",
                "Confirmar remoção",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmar != DialogResult.Yes)
                return;

            const string sql = "DELETE FROM VinculoProfessor WHERE IdProfessor = @IdProfessor AND IdDisciplina = @IdDisciplina;";

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@IdProfessor", idProfessor);
                comando.Parameters.AddWithValue("@IdDisciplina", idDisciplina);

                await comando.ExecuteNonQueryAsync();
                await CarregarVinculosDisciplinaAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao remover professor da disciplina: {ex.Message}");
            }
        }
    }

    private async Task AtualizarAsync(string tipo)
    {
        if (tipo == "Aluno")
        {
            if (idAlunoSelecionado <= 0)
                return;

            string matricula = txtAlunoMatricula.Text.Trim();
            string nome = txtAlunoNome.Text.Trim();
            DateTime dataNascimento = dtpAlunoNascimento.Value.Date;
            string email = txtAlunoEmail.Text.Trim();

            if (string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Preencha matrícula e nome do aluno.");
                return;
            }

            if (!EmailValido(email))
            {
                MessageBox.Show("Informe um e-mail válido para o aluno.");
                txtAlunoEmail.Focus();
                return;
            }

            const string sql = """
            UPDATE Aluno
            SET Matricula = @Matricula,
                Nome = @Nome,
                DataNascimento = @DataNascimento,
                Email = @Email
            WHERE IdAluno = @IdAluno;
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
                comando.Parameters.AddWithValue("@IdAluno", idAlunoSelecionado);

                await comando.ExecuteNonQueryAsync();
                await CarregarAsync("Alunos");
                PrepararNovo("Aluno");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Já existe um aluno cadastrado com essa matrícula.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar aluno: {ex.Message}");
            }
        }
        else if (tipo == "Professor")
        {
            if (idProfessorSelecionado <= 0)
                return;

            string idFuncional = txtProfId.Text.Trim();
            string nome = txtProfNome.Text.Trim();
            string email = txtProfEmail.Text.Trim();
            string areaAtuacao = txtProfArea.Text.Trim();

            if (string.IsNullOrWhiteSpace(idFuncional) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Preencha a identificação funcional e o nome do professor.");
                return;
            }

            if (!EmailValido(email))
            {
                MessageBox.Show("Informe um e-mail válido para o professor.");
                txtProfEmail.Focus();
                return;
            }

            const string sql = """
            UPDATE Professor
            SET IdentificacaoFuncional = @IdentificacaoFuncional,
                Nome = @Nome,
                Email = @Email,
                AreaAtuacao = @AreaAtuacao
            WHERE IdProfessor = @IdProfessor;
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
                comando.Parameters.AddWithValue("@IdProfessor", idProfessorSelecionado);

                await comando.ExecuteNonQueryAsync();
                await CarregarAsync("Professores");
                PrepararNovo("Professor");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Já existe um professor cadastrado com essa identificação funcional.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar professor: {ex.Message}");
            }
        }
        else if (tipo == "Disciplina")
        {
            if (idDisciplinaSelecionada <= 0)
                return;

            string codigo = txtDiscCodigo.Text.Trim();
            string nome = txtDiscNome.Text.Trim();
            string cargaTexto = txtDiscCargaHoraria.Text.Trim();

            if (string.IsNullOrWhiteSpace(codigo) || string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show("Preencha código e nome da disciplina.");
                return;
            }

            if (!int.TryParse(cargaTexto, out int cargaHoraria) || cargaHoraria <= 0)
            {
                MessageBox.Show("Informe uma carga horária válida (número maior que zero).");
                txtDiscCargaHoraria.Focus();
                return;
            }

            const string sql = """
            UPDATE Disciplina
            SET Codigo = @Codigo,
                Nome = @Nome,
                CargaHoraria = @CargaHoraria
            WHERE IdDisciplina = @IdDisciplina;
            """;

            try
            {
                using var conexao = new MySqlConnection(ConnectionString);
                await conexao.OpenAsync();

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@Codigo", codigo);
                comando.Parameters.AddWithValue("@Nome", nome);
                comando.Parameters.AddWithValue("@CargaHoraria", cargaHoraria);
                comando.Parameters.AddWithValue("@IdDisciplina", idDisciplinaSelecionada);

                await comando.ExecuteNonQueryAsync();
                await CarregarAsync("Disciplinas");
                PrepararNovo("Disciplina");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                MessageBox.Show("Já existe uma disciplina cadastrada com esse código.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar disciplina: {ex.Message}");
            }
        }
    }

    private async Task CarregarFiltroDisciplinasRelatorioAsync()
    {
        const string sql = "SELECT IdDisciplina, Codigo, Nome FROM Disciplina ORDER BY Nome;";

        try
        {
            using var conexao = new MySqlConnection(ConnectionString);
            await conexao.OpenAsync();

            cmbFiltroDisciplina.Items.Clear();
            cmbFiltroDisciplina.Items.Add(new ItemDisciplina(0, "TODAS", "Todas as disciplinas"));

            using var comando = new MySqlCommand(sql, conexao);
            using var leitor = await comando.ExecuteReaderAsync();

            while (await leitor.ReadAsync())
            {
                cmbFiltroDisciplina.Items.Add(new ItemDisciplina(
                    Convert.ToInt32(leitor["IdDisciplina"]),
                    leitor["Codigo"].ToString() ?? "",
                    leitor["Nome"].ToString() ?? ""));
            }

            cmbFiltroDisciplina.SelectedIndex = 0;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao carregar disciplinas do filtro: {ex.Message}");
        }
    }

    private async Task GerarRelatorioAsync()
    {
        int idDisciplina = cmbFiltroDisciplina.SelectedItem is ItemDisciplina disc
            ? disc.IdDisciplina
            : 0;

        try
        {
            using var conexao = new MySqlConnection(ConnectionString);
            await conexao.OpenAsync();

            if (_relatorioAtual == "Alunos")
            {
                const string sql = """
                SELECT a.Matricula, a.Nome AS Aluno, d.Codigo, d.Nome AS Disciplina
                FROM MatriculaAluno m
                INNER JOIN Aluno a ON a.IdAluno = m.IdAluno
                INNER JOIN Disciplina d ON d.IdDisciplina = m.IdDisciplina
                WHERE (@IdDisciplina = 0 OR d.IdDisciplina = @IdDisciplina)
                ORDER BY d.Nome, a.Nome;
                """;

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@IdDisciplina", idDisciplina);

                using var leitor = await comando.ExecuteReaderAsync();
                gradeRelatorio.Rows.Clear();
                while (await leitor.ReadAsync())
                {
                    gradeRelatorio.Rows.Add(
                        leitor["Matricula"].ToString() ?? "",
                        leitor["Aluno"].ToString() ?? "",
                        $"{leitor["Disciplina"]} ({leitor["Codigo"]})");
                }
            }
            else if (_relatorioAtual == "Professores")
            {
                const string sql = """
                SELECT p.IdentificacaoFuncional, p.Nome AS Professor, d.Codigo, d.Nome AS Disciplina
                FROM VinculoProfessor v
                INNER JOIN Professor p ON p.IdProfessor = v.IdProfessor
                INNER JOIN Disciplina d ON d.IdDisciplina = v.IdDisciplina
                WHERE (@IdDisciplina = 0 OR d.IdDisciplina = @IdDisciplina)
                ORDER BY d.Nome, p.Nome;
                """;

                using var comando = new MySqlCommand(sql, conexao);
                comando.Parameters.AddWithValue("@IdDisciplina", idDisciplina);

                using var leitor = await comando.ExecuteReaderAsync();
                gradeRelatorio.Rows.Clear();
                while (await leitor.ReadAsync())
                {
                    gradeRelatorio.Rows.Add(
                        leitor["IdentificacaoFuncional"].ToString() ?? "",
                        leitor["Professor"].ToString() ?? "",
                        $"{leitor["Disciplina"]} ({leitor["Codigo"]})");
                }
            }
            else if (_relatorioAtual == "Disciplinas")
            {
                const string sql = """
                SELECT Codigo, Nome, CargaHoraria
                FROM Disciplina
                ORDER BY Nome;
                """;

                using var comando = new MySqlCommand(sql, conexao);
                using var leitor = await comando.ExecuteReaderAsync();
                gradeRelatorio.Rows.Clear();
                while (await leitor.ReadAsync())
                {
                    gradeRelatorio.Rows.Add(
                        leitor["Codigo"].ToString() ?? "",
                        leitor["Nome"].ToString() ?? "",
                        $"{leitor["CargaHoraria"]} h");
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao gerar relatório: {ex.Message}");
        }
    }

    private void ExportarRelatorioCsv()
    {
        if (gradeRelatorio.Rows.Count == 0)
        {
            MessageBox.Show("Gere um relatório antes de exportar.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Arquivo CSV (*.csv)|*.csv",
            FileName = $"relatorio_{_relatorioAtual.ToLower()}.csv"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            var linhas = new List<string>();

            var cabecalho = gradeRelatorio.Columns
                .Cast<DataGridViewColumn>()
                .Where(c => c.Visible)
                .Select(c => $"\"{c.HeaderText.Replace("\"", "\"\"")}\"");
            linhas.Add(string.Join(";", cabecalho));

            foreach (DataGridViewRow row in gradeRelatorio.Rows)
            {
                if (row.IsNewRow) continue;

                var valores = gradeRelatorio.Columns
                    .Cast<DataGridViewColumn>()
                    .Where(c => c.Visible)
                    .Select(c =>
                    {
                        string texto = row.Cells[c.Index].Value?.ToString() ?? "";
                        return $"\"{texto.Replace("\"", "\"\"")}\"";
                    });

                linhas.Add(string.Join(";", valores));
            }

            File.WriteAllLines(dialog.FileName, linhas, new UTF8Encoding(true));
            MessageBox.Show("Relatório exportado com sucesso.");
        }
        catch (UnauthorizedAccessException)
        {
            MessageBox.Show("Sem permissão para salvar o arquivo nesse local.");
        }
        catch (IOException)
        {
            MessageBox.Show("Não foi possível salvar o CSV. Verifique se o arquivo não está aberto em outro programa.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao exportar relatório: {ex.Message}");
        }
    }

    private void ImprimirRelatorio()
    {
        if (gradeRelatorio.Rows.Count == 0)
        {
            MessageBox.Show("Gere um relatório antes de imprimir.");
            return;
        }

        try
        {
            int linhaAtual = 0;
            var doc = new PrintDocument();

            doc.BeginPrint += (_, _) => linhaAtual = 0;

            doc.PrintPage += (_, e) =>
            {
                using var fonteTitulo = new Font("Segoe UI", 13F, FontStyle.Bold);
                using var fonteTexto = new Font("Segoe UI", 9F);

                float y = e.MarginBounds.Top;
                e.Graphics?.DrawString(lblPreviaTitulo.Text, fonteTitulo, Brushes.Black, e.MarginBounds.Left, y);
                y += 32;

                while (linhaAtual < gradeRelatorio.Rows.Count)
                {
                    var row = gradeRelatorio.Rows[linhaAtual];
                    if (row.IsNewRow)
                    {
                        linhaAtual++;
                        continue;
                    }

                    var partes = new List<string>();
                    foreach (DataGridViewColumn col in gradeRelatorio.Columns)
                    {
                        if (!col.Visible) continue;
                        partes.Add($"{col.HeaderText}: {row.Cells[col.Index].Value}");
                    }

                    e.Graphics?.DrawString(string.Join(" | ", partes), fonteTexto, Brushes.Black, e.MarginBounds.Left, y);
                    y += 22;
                    linhaAtual++;

                    if (y + 22 > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                }

                e.HasMorePages = false;
            };

            using var preview = new PrintPreviewDialog { Document = doc };
            preview.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao preparar impressão: {ex.Message}");
        }
    }
}