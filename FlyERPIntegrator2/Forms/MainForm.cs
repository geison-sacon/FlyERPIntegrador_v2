using System.Data;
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
        private int _referenciaBusca = 0;
        private int _referenciaBuscaContrato = 0;

        public MainForm()
        {
            InitializeComponent();
            WireEvents();
        }

        // ── Eventos ──────────────────────────────────────────────────────────
        private void WireEvents()
        {
            btnBrowse.Click += BtnBrowse_Click;
            btnTemplate.Click += BtnTemplate_Click;
            btnEnviar.Click += BtnEnviar_Click;
            btnCancelar.Click += (s, e) => _cts?.Cancel();
            btnExportLog.Click += BtnExportLog_Click;
            btnExportErros.Click += BtnExportErros_Click;
            btnLimparLog.Click += (s, e) =>
            {
                rtbLog.Clear(); _resultados.Clear(); ResetContadores();
                btnExportLog.Enabled = false;
                btnExportErros.Enabled = false;
            };

            tabTipo.SelectedIndexChanged += (s, e) =>
            {
                _tipoAtual = tabTipo.SelectedTab?.Tag?.ToString() ?? "pessoas";
                pnlPessoasOpcoes.Visible = _tipoAtual == "pessoas";
                pnlContratosOpcoes.Visible = _tipoAtual == "contratos";
                _csvPath = "";
                txtArquivo.Text = "";
                dgvPreview.DataSource = null;
                lblProgresso.Text = "";
                progressBar.Value = 0;
                ResetContadores();
            };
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
                var rows = CsvService.LerCsv(_csvPath);
                dgvPreview.DataSource = ParaDataTable(rows);
                lblProgresso.Text = $"{rows.Count} registro(s) carregado(s) e prontos para envio.";
                Log($"CSV carregado: {rows.Count} registro(s) de {_tipoAtual}.", true);
                ResetContadores();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao ler o CSV:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Log($"Erro ao ler CSV: {ex.Message}", false);
            }
        }

        private static DataTable ParaDataTable(List<Dictionary<string, string>> rows)
        {
            var dt = new DataTable();
            if (rows.Count == 0) return dt;
            foreach (var k in rows[0].Keys) dt.Columns.Add(k);
            foreach (var r in rows)
            {
                var row = dt.NewRow();
                foreach (var kv in r) row[kv.Key] = kv.Value;
                dt.Rows.Add(row);
            }
            return dt;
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
            _referenciaBusca = cmbReferenciaBusca.SelectedIndex;
            _referenciaBuscaContrato = cmbReferenciaBuscaContrato.SelectedIndex;
            ResetContadores();

            SetBotoes(enviando: true);
            progressBar.Value = 0;

            Log($"━━━ Iniciando envio: {_tipoAtual} ━━━", true);

            await Task.Run(async () => await EnviarTodosAsync(_cts.Token));

            SetBotoes(enviando: false);

            Log($"━━━ Concluído: {_countOk} OK  |  {_countErro} erro(s) ━━━", _countErro == 0);

            if (_countErro > 0)
            {
                tabResultados.SelectTab(tabPageErros);
                AtualizarGridErros();
            }

            AtualizarGridResultados();
            btnExportLog.Enabled = _resultados.Count > 0;
            btnExportErros.Enabled = _countErro > 0;
        }

        private async Task EnviarTodosAsync(CancellationToken ct)
        {
            try
            {
                var rows = CsvService.LerCsv(_csvPath);

                var endpoint = _tipoAtual switch
                {
                    "pessoas"        => "/apis/CadastrarCliente",
                    "contratos"      => "/apis/CadastrarContrato",
                    "contas_pagar"   => "/apis/CadastrarContasAPagar",
                    "contas_receber" => "/apis/CadastrarContasAReceber",
                    _                => $"/{_tipoAtual}"
                };

                Dictionary<string, object?>? extras = _tipoAtual switch
                {
                    "pessoas"   => new() { ["referencia_busca"] = _referenciaBusca },
                    "contratos" => new() { ["referencia_busca_cliente"] = _referenciaBuscaContrato },
                    _           => null
                };

                await EnviarListaAsync(rows, async (row, i) =>
                {
                    var (ok, msg) = await _api.EnviarAsync(endpoint, row, extras);
                    var id = row.Values.FirstOrDefault(v => !string.IsNullOrEmpty(v)) ?? $"linha {i + 2}";
                    return new SendResult { Linha = i + 2, Sucesso = ok, Identificador = id, Mensagem = msg, DadosOriginais = row };
                }, ct);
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

                if (!result.Sucesso)
                    Log($"✘  Linha {result.Linha}: {result.Identificador} — {result.Mensagem}", false);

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

        private void BtnExportErros_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "CSV|*.csv",
                FileName = $"erros_flyerp_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                Title = "Exportar erros"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            CsvService.ExportarErros(dlg.FileName, _resultados);
            Log($"CSV de erros exportado: {dlg.FileName}", true);
        }
    }
}
