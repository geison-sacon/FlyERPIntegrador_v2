using FlyERPIntegrador.Models;
using FlyERPIntegrador.Services;

namespace FlyERPIntegrador.Forms
{
    public partial class MainForm : Form
    {
        private readonly FlyERPService _api = new();
        private string _csvPath = "";
        private string _tipoAtual = "pessoas";
        private List<SendResult> _resultados = new();
        private CancellationTokenSource? _cts;
        private int _countOk = 0;
        private int _countErro = 0;

        public MainForm()
        {
            InitializeComponent();
            WireEvents();
        }

        // ── Eventos ──────────────────────────────────────────────────────────
        private void WireEvents()
        {
            btnTestar.Click += BtnTestar_Click;
            btnBrowse.Click += BtnBrowse_Click;
            btnTemplate.Click += BtnTemplate_Click;
            btnEnviar.Click += BtnEnviar_Click;
            btnCancelar.Click += (s, e) => _cts?.Cancel();
            btnExportLog.Click += BtnExportLog_Click;
            btnLimparLog.Click += (s, e) => { rtbLog.Clear(); _resultados.Clear(); ResetContadores(); };

            tabTipo.SelectedIndexChanged += (s, e) =>
            {
                _tipoAtual = tabTipo.SelectedTab?.Tag?.ToString() ?? "pessoas";
                _csvPath = "";
                txtArquivo.Text = "";
                dgvPreview.DataSource = null;
                lblProgresso.Text = "";
                progressBar.Value = 0;
                ResetContadores();
            };
        }

        // ── Testar conexão ────────────────────────────────────────────────────
        private async void BtnTestar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmpresa.Text) || string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                SetStatus("Preencha a empresa e a API Key antes de testar.", false);
                return;
            }

            btnTestar.Enabled = false;
            btnTestar.Text = "Testando...";
            _api.Configure(txtEmpresa.Text, txtApiKey.Text);

            bool ok = await _api.TestarConexaoAsync();

            SetStatus(ok
                ? $"✔  Conexão com {txtEmpresa.Text}.flyerp.com.br estabelecida com sucesso."
                : "✘  Não foi possível conectar. Verifique o nome da empresa e a API Key.", ok);

            Log(ok ? "Conexão testada com sucesso." : "Falha na conexão com a API.", ok);

            btnTestar.Enabled = true;
            btnTestar.Text = "Testar Conexão";
        }

        // ── Abrir CSV ─────────────────────────────────────────────────────────
        private void BtnBrowse_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog { Filter = "CSV|*.csv", Title = "Selecionar arquivo CSV" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            _csvPath = dlg.FileName;
            txtArquivo.Text = _csvPath;
            CarregarPreview();
        }

        private void CarregarPreview()
        {
            try
            {
                object list = _tipoAtual switch
                {
                    "pessoas"        => CsvService.LerPessoas(_csvPath),
                    "contratos"      => CsvService.LerContratos(_csvPath),
                    "contas_pagar"   => CsvService.LerContasPagar(_csvPath),
                    "contas_receber" => CsvService.LerContasReceber(_csvPath),
                    _                => new List<object>()
                };

                dgvPreview.DataSource = list;
                int count = (list as System.Collections.IList)?.Count ?? 0;
                lblProgresso.Text = $"{count} registro(s) carregado(s) e prontos para envio.";
                Log($"CSV carregado: {count} registro(s) de {_tipoAtual}.", true);
                ResetContadores();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao ler o CSV:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log($"Erro ao ler CSV: {ex.Message}", false);
            }
        }

        // ── Template ──────────────────────────────────────────────────────────
        private void BtnTemplate_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "CSV|*.csv",
                FileName = $"template_{_tipoAtual}.csv",
                Title = "Salvar template CSV"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            CsvService.GerarTemplate(_tipoAtual, dlg.FileName);
            Log($"Template salvo em: {dlg.FileName}", true);
            if (MessageBox.Show("Template salvo! Deseja abri-lo agora?", "Template", MessageBoxButtons.YesNo) == DialogResult.Yes)
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }

        // ── Enviar ────────────────────────────────────────────────────────────
        private async void BtnEnviar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmpresa.Text) || string.IsNullOrWhiteSpace(txtApiKey.Text))
            {
                MessageBox.Show("Configure a empresa e a API Key antes de enviar.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(_csvPath))
            {
                MessageBox.Show("Selecione um arquivo CSV primeiro.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _api.Configure(txtEmpresa.Text, txtApiKey.Text);
            _cts = new CancellationTokenSource();
            _resultados = new List<SendResult>();
            ResetContadores();

            SetBotoes(enviando: true);
            progressBar.Value = 0;

            Log($"━━━ Iniciando envio: {_tipoAtual} ━━━", true);

            await Task.Run(async () => await EnviarTodosAsync(_cts.Token));

            SetBotoes(enviando: false);

            // Resumo final
            Log($"━━━ Concluído: {_countOk} OK  |  {_countErro} erro(s) ━━━", _countErro == 0);

            if (_countErro > 0)
            {
                tabResultados.SelectTab(tabPageErros);
                AtualizarGridErros();
            }

            AtualizarGridResultados();
            btnExportLog.Enabled = _resultados.Count > 0;
        }

        private async Task EnviarTodosAsync(CancellationToken ct)
        {
            try
            {
                switch (_tipoAtual)
                {
                    case "pessoas":
                        var pessoas = CsvService.LerPessoas(_csvPath);
                        await EnviarListaAsync(pessoas, async (p, i) =>
                        {
                            var (ok, msg) = await _api.EnviarPessoaAsync(p);
                            return new SendResult { Linha = i + 2, Sucesso = ok, Identificador = p.Nome, Mensagem = msg };
                        }, ct);
                        break;

                    case "contratos":
                        var contratos = CsvService.LerContratos(_csvPath);
                        await EnviarListaAsync(contratos, async (c, i) =>
                        {
                            var (ok, msg) = await _api.EnviarContratoAsync(c);
                            return new SendResult { Linha = i + 2, Sucesso = ok, Identificador = c.Numero, Mensagem = msg };
                        }, ct);
                        break;

                    case "contas_pagar":
                        var pagar = CsvService.LerContasPagar(_csvPath);
                        await EnviarListaAsync(pagar, async (c, i) =>
                        {
                            var (ok, msg) = await _api.EnviarContaPagarAsync(c);
                            return new SendResult { Linha = i + 2, Sucesso = ok, Identificador = c.Descricao, Mensagem = msg };
                        }, ct);
                        break;

                    case "contas_receber":
                        var receber = CsvService.LerContasReceber(_csvPath);
                        await EnviarListaAsync(receber, async (c, i) =>
                        {
                            var (ok, msg) = await _api.EnviarContaReceberAsync(c);
                            return new SendResult { Linha = i + 2, Sucesso = ok, Identificador = c.Descricao, Mensagem = msg };
                        }, ct);
                        break;
                }
            }
            catch (OperationCanceledException)
            {
                Log("⚠  Envio cancelado pelo usuário.", false);
            }
        }

        private async Task EnviarListaAsync<T>(List<T> items, Func<T, int, Task<SendResult>> fn, CancellationToken ct)
        {
            Invoke(() => { progressBar.Maximum = items.Count; progressBar.Value = 0; });

            for (int i = 0; i < items.Count; i++)
            {
                ct.ThrowIfCancellationRequested();
                var result = await fn(items[i], i);
                _resultados.Add(result);

                if (result.Sucesso) _countOk++; else _countErro++;

                Log($"{(result.Sucesso ? "✔" : "✘")}  Linha {result.Linha}: {result.Identificador} — {result.Mensagem}", result.Sucesso);

                Invoke(() =>
                {
                    progressBar.Value = i + 1;
                    lblProgresso.Text = $"Enviando {i + 1}/{items.Count}...";
                    AtualizarContadores();
                });

                await Task.Delay(120, ct);
            }

            Invoke(() => lblProgresso.Text = $"Concluído: {items.Count} registro(s) processados.");
        }

        // ── Grid resultados ───────────────────────────────────────────────────
        private void AtualizarGridResultados()
        {
            if (InvokeRequired) { Invoke(AtualizarGridResultados); return; }
            dgvResultados.DataSource = null;
            dgvResultados.DataSource = _resultados;
            ColorirGrid(dgvResultados);
        }

        private void AtualizarGridErros()
        {
            if (InvokeRequired) { Invoke(AtualizarGridErros); return; }
            var erros = _resultados.Where(r => !r.Sucesso).ToList();
            dgvErros.DataSource = null;
            dgvErros.DataSource = erros;
            ColorirGrid(dgvErros, apenasErros: true);
            tabPageErros.Text = $"Erros ({erros.Count})";
        }

        private static void ColorirGrid(DataGridView dgv, bool apenasErros = false)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                bool ok = row.Cells["Sucesso"].Value is bool b && b;
                row.DefaultCellStyle.BackColor = apenasErros || !ok
                    ? Color.FromArgb(255, 235, 235)
                    : Color.FromArgb(236, 253, 245);
                row.DefaultCellStyle.ForeColor = apenasErros || !ok
                    ? Color.FromArgb(160, 0, 0)
                    : Color.FromArgb(20, 100, 40);
            }
        }

        // ── Contadores ────────────────────────────────────────────────────────
        private void ResetContadores()
        {
            _countOk = 0; _countErro = 0;
            AtualizarContadores();
        }

        private void AtualizarContadores()
        {
            if (InvokeRequired) { Invoke(AtualizarContadores); return; }
            lblCountOk.Text = $"✔  OK: {_countOk}";
            lblCountErro.Text = $"✘  Erros: {_countErro}";
            lblCountOk.ForeColor = _countOk > 0 ? Color.FromArgb(30, 130, 60) : Color.FromArgb(100, 100, 100);
            lblCountErro.ForeColor = _countErro > 0 ? Color.FromArgb(180, 0, 0) : Color.FromArgb(100, 100, 100);
        }

        // ── Log ───────────────────────────────────────────────────────────────
        private void Log(string msg, bool ok)
        {
            if (InvokeRequired) { Invoke(() => Log(msg, ok)); return; }
            rtbLog.SelectionColor = ok ? Color.FromArgb(80, 200, 120) : Color.FromArgb(255, 100, 100);
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}]  {msg}\n");
            rtbLog.ScrollToCaret();
        }

        private void SetStatus(string msg, bool ok)
        {
            if (InvokeRequired) { Invoke(() => SetStatus(msg, ok)); return; }
            lblStatus.Text = msg;
            lblStatus.ForeColor = ok ? Color.FromArgb(30, 130, 60) : Color.FromArgb(180, 0, 0);
        }

        private void SetBotoes(bool enviando)
        {
            btnEnviar.Enabled = !enviando;
            btnCancelar.Enabled = enviando;
            btnBrowse.Enabled = !enviando;
            btnTestar.Enabled = !enviando;
            tabTipo.Enabled = !enviando;
        }

        // ── Exportar log ──────────────────────────────────────────────────────
        private void BtnExportLog_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "CSV|*.csv",
                FileName = $"log_flyerp_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                Title = "Exportar log"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            CsvService.ExportarLog(dlg.FileName, _resultados);
            Log($"Log exportado: {dlg.FileName}", true);
        }
    }
}
