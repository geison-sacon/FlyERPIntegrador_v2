namespace FlyERPIntegrador.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ── Declarações ──────────────────────────────────────────────────
            pnlHeader        = new Panel();
            lblAppTitle      = new Label();
            lblAppSubtitle   = new Label();

            pnlConfig        = new Panel();
            lblEmpresa       = new Label();
            txtEmpresa       = new TextBox();
            lblDomain        = new Label();
            lblApiKey        = new Label();
            txtApiKey        = new TextBox();
            lblStatus        = new Label();

            tabTipo          = new TabControl();
            tabPessoas       = new TabPage();
            tabContratos     = new TabPage();
            tabContasPagar   = new TabPage();
            tabContasReceber = new TabPage();

            pnlPessoasOpcoes   = new Panel();
            lblReferenciaBusca = new Label();
            cmbReferenciaBusca = new ComboBox();

            pnlContratosOpcoes          = new Panel();
            lblReferenciaBuscaContrato  = new Label();
            cmbReferenciaBuscaContrato  = new ComboBox();

            pnlArquivo       = new Panel();
            lblArquivoTitulo = new Label();
            txtArquivo       = new TextBox();
            btnBrowse        = new Button();
            btnTemplate      = new Button();

            pnlContadores    = new Panel();
            lblCountOk       = new Label();
            lblCountErro     = new Label();

            progressBar      = new ProgressBar();
            lblProgresso     = new Label();

            pnlBotoes        = new Panel();
            btnEnviar        = new Button();
            btnCancelar      = new Button();
            btnExportLog     = new Button();
            btnExportErros   = new Button();
            btnLimparLog     = new Button();

            tabResultados    = new TabControl();
            tabPagePreview   = new TabPage();
            dgvPreview       = new DataGridView();
            tabPageResultados= new TabPage();
            dgvResultados    = new DataGridView();
            tabPageErros     = new TabPage();
            dgvErros         = new DataGridView();
            tabPageLog       = new TabPage();
            rtbLog           = new RichTextBox();

            pnlContratosOpcoes.SuspendLayout();
            pnlPessoasOpcoes.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlConfig.SuspendLayout();
            tabTipo.SuspendLayout();
            pnlArquivo.SuspendLayout();
            pnlContadores.SuspendLayout();
            pnlBotoes.SuspendLayout();
            tabResultados.SuspendLayout();
            tabPagePreview.SuspendLayout();
            tabPageResultados.SuspendLayout();
            tabPageErros.SuspendLayout();
            tabPageLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvErros).BeginInit();
            SuspendLayout();

            // ── pnlHeader ────────────────────────────────────────────────────
            pnlHeader.BackColor = Color.FromArgb(13, 71, 161);
            pnlHeader.Controls.Add(lblAppSubtitle);
            pnlHeader.Controls.Add(lblAppTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Height = 64;

            lblAppTitle.AutoSize = true;
            lblAppTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAppTitle.ForeColor = Color.White;
            lblAppTitle.Location = new Point(16, 10);
            lblAppTitle.Text = "✈  FlyERP Integrador CSV";

            lblAppSubtitle.AutoSize = true;
            lblAppSubtitle.Font = new Font("Segoe UI", 8F);
            lblAppSubtitle.ForeColor = Color.FromArgb(180, 210, 255);
            lblAppSubtitle.Location = new Point(18, 40);
            lblAppSubtitle.Text = "Importe dados para o FlyERP via planilhas CSV";

            // ── pnlConfig ────────────────────────────────────────────────────
            pnlConfig.BackColor = Color.White;
            pnlConfig.Controls.Add(lblEmpresa);
            pnlConfig.Controls.Add(txtEmpresa);
            pnlConfig.Controls.Add(lblDomain);
            pnlConfig.Controls.Add(lblApiKey);
            pnlConfig.Controls.Add(txtApiKey);
            pnlConfig.Controls.Add(lblStatus);
            pnlConfig.Dock = DockStyle.Top;
            pnlConfig.Height = 76;
            pnlConfig.Padding = new Padding(12, 8, 12, 4);

            lblEmpresa.AutoSize = true;
            lblEmpresa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEmpresa.ForeColor = Color.FromArgb(60, 60, 60);
            lblEmpresa.Location = new Point(12, 12);
            lblEmpresa.Text = "Empresa:";

            txtEmpresa.Font = new Font("Segoe UI", 9F);
            txtEmpresa.Location = new Point(76, 9);
            txtEmpresa.Size = new Size(170, 23);
            txtEmpresa.PlaceholderText = "Nome domínio";

            lblDomain.AutoSize = true;
            lblDomain.Font = new Font("Segoe UI", 9F);
            lblDomain.ForeColor = Color.FromArgb(120, 120, 120);
            lblDomain.Location = new Point(250, 12);
            lblDomain.Text = ".flyerp.com.br";

            lblApiKey.AutoSize = true;
            lblApiKey.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblApiKey.ForeColor = Color.FromArgb(60, 60, 60);
            lblApiKey.Location = new Point(370, 12);
            lblApiKey.Text = "API Key:";

            txtApiKey.Font = new Font("Segoe UI", 9F);
            txtApiKey.Location = new Point(430, 9);
            txtApiKey.Size = new Size(340, 23);
            txtApiKey.PlaceholderText = "Cole sua chave de API aqui";

            lblStatus.AutoSize = false;
            lblStatus.Font = new Font("Segoe UI", 8.5F);
            lblStatus.ForeColor = Color.FromArgb(100, 100, 100);
            lblStatus.Location = new Point(12, 44);
            lblStatus.Size = new Size(940, 20);
            lblStatus.Text = "Configure a empresa e a chave de API para começar.";

            // ── tabTipo ───────────────────────────────────────────────────────
            tabTipo.Controls.Add(tabPessoas);
            tabTipo.Controls.Add(tabContratos);
            tabTipo.Controls.Add(tabContasPagar);
            tabTipo.Controls.Add(tabContasReceber);
            tabTipo.Dock = DockStyle.Top;
            tabTipo.Height = 34;
            tabTipo.Appearance = TabAppearance.FlatButtons;
            tabTipo.Font = new Font("Segoe UI", 9F);

            tabPessoas.Tag = "pessoas";
            tabPessoas.Text = "👤  Pessoas";
            tabContratos.Tag = "contratos";
            tabContratos.Text = "📄  Contratos";
            tabContasPagar.Tag = "contas_pagar";
            tabContasPagar.Text = "💸  Contas a Pagar";
            tabContasReceber.Tag = "contas_receber";
            tabContasReceber.Text = "💰  Contas a Receber";

            // ── pnlArquivo ────────────────────────────────────────────────────
            pnlArquivo.BackColor = Color.FromArgb(248, 249, 250);
            pnlArquivo.Controls.Add(lblArquivoTitulo);
            pnlArquivo.Controls.Add(txtArquivo);
            pnlArquivo.Controls.Add(btnBrowse);
            pnlArquivo.Controls.Add(btnTemplate);
            pnlArquivo.Dock = DockStyle.Top;
            pnlArquivo.Height = 46;
            pnlArquivo.Padding = new Padding(8, 6, 8, 6);

            lblArquivoTitulo.AutoSize = true;
            lblArquivoTitulo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblArquivoTitulo.ForeColor = Color.FromArgb(60, 60, 60);
            lblArquivoTitulo.Location = new Point(8, 14);
            lblArquivoTitulo.Text = "CSV:";

            txtArquivo.BackColor = Color.White;
            txtArquivo.Font = new Font("Segoe UI", 9F);
            txtArquivo.Location = new Point(44, 11);
            txtArquivo.ReadOnly = true;
            txtArquivo.Size = new Size(560, 23);
            txtArquivo.PlaceholderText = "Selecione um arquivo CSV...";

            btnBrowse.BackColor = Color.FromArgb(13, 71, 161);
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.Font = new Font("Segoe UI", 9F);
            btnBrowse.ForeColor = Color.White;
            btnBrowse.Location = new Point(612, 9);
            btnBrowse.Size = new Size(120, 26);
            btnBrowse.Text = "📂  Abrir CSV";
            btnBrowse.Cursor = Cursors.Hand;

            btnTemplate.BackColor = Color.FromArgb(96, 125, 139);
            btnTemplate.FlatStyle = FlatStyle.Flat;
            btnTemplate.FlatAppearance.BorderSize = 0;
            btnTemplate.Font = new Font("Segoe UI", 9F);
            btnTemplate.ForeColor = Color.White;
            btnTemplate.Location = new Point(740, 9);
            btnTemplate.Size = new Size(150, 26);
            btnTemplate.Text = "⬇  Baixar Template";
            btnTemplate.Cursor = Cursors.Hand;

            // ── pnlContratosOpcoes ────────────────────────────────────────────
            pnlContratosOpcoes.BackColor = Color.FromArgb(232, 248, 240);
            pnlContratosOpcoes.Controls.Add(lblReferenciaBuscaContrato);
            pnlContratosOpcoes.Controls.Add(cmbReferenciaBuscaContrato);
            pnlContratosOpcoes.Dock = DockStyle.Top;
            pnlContratosOpcoes.Height = 38;
            pnlContratosOpcoes.Padding = new Padding(8, 6, 8, 6);
            pnlContratosOpcoes.Visible = false;

            lblReferenciaBuscaContrato.AutoSize = true;
            lblReferenciaBuscaContrato.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReferenciaBuscaContrato.ForeColor = Color.FromArgb(60, 60, 60);
            lblReferenciaBuscaContrato.Location = new Point(8, 11);
            lblReferenciaBuscaContrato.Text = "Referência de busca:";

            cmbReferenciaBuscaContrato.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReferenciaBuscaContrato.Font = new Font("Segoe UI", 9F);
            cmbReferenciaBuscaContrato.Location = new Point(152, 7);
            cmbReferenciaBuscaContrato.Size = new Size(290, 23);
            cmbReferenciaBuscaContrato.Cursor = Cursors.Hand;
            cmbReferenciaBuscaContrato.Items.AddRange(new object[]
            {
                "0 - CPF/CNPJ",
                "1 - ID de Importação Pessoa"
            });
            cmbReferenciaBuscaContrato.SelectedIndex = 0;

            // ── pnlPessoasOpcoes ──────────────────────────────────────────────
            pnlPessoasOpcoes.BackColor = Color.FromArgb(232, 240, 254);
            pnlPessoasOpcoes.Controls.Add(lblReferenciaBusca);
            pnlPessoasOpcoes.Controls.Add(cmbReferenciaBusca);
            pnlPessoasOpcoes.Dock = DockStyle.Top;
            pnlPessoasOpcoes.Height = 38;
            pnlPessoasOpcoes.Padding = new Padding(8, 6, 8, 6);

            lblReferenciaBusca.AutoSize = true;
            lblReferenciaBusca.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReferenciaBusca.ForeColor = Color.FromArgb(60, 60, 60);
            lblReferenciaBusca.Location = new Point(8, 11);
            lblReferenciaBusca.Text = "Referência de busca:";

            cmbReferenciaBusca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReferenciaBusca.Font = new Font("Segoe UI", 9F);
            cmbReferenciaBusca.Location = new Point(152, 7);
            cmbReferenciaBusca.Size = new Size(290, 23);
            cmbReferenciaBusca.Cursor = Cursors.Hand;
            cmbReferenciaBusca.Items.AddRange(new object[]
            {
                "0 - CPF ou CNPJ",
                "1 - Razão Social",
                "2 - Email",
                "3 - ID de Importação"
            });
            cmbReferenciaBusca.SelectedIndex = 0;

            // ── pnlContadores ─────────────────────────────────────────────────
            pnlContadores.BackColor = Color.White;
            pnlContadores.Controls.Add(lblCountOk);
            pnlContadores.Controls.Add(lblCountErro);
            pnlContadores.Dock = DockStyle.Top;
            pnlContadores.Height = 32;

            lblCountOk.AutoSize = false;
            lblCountOk.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCountOk.ForeColor = Color.FromArgb(100, 100, 100);
            lblCountOk.Location = new Point(12, 7);
            lblCountOk.Size = new Size(160, 20);
            lblCountOk.Text = "✔  OK: 0";

            lblCountErro.AutoSize = false;
            lblCountErro.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCountErro.ForeColor = Color.FromArgb(100, 100, 100);
            lblCountErro.Location = new Point(185, 7);
            lblCountErro.Size = new Size(160, 20);
            lblCountErro.Text = "✘  Erros: 0";

            // ── progressBar + lblProgresso ────────────────────────────────────
            progressBar.Dock = DockStyle.Top;
            progressBar.Height = 18;
            progressBar.Minimum = 0;

            lblProgresso.Dock = DockStyle.Top;
            lblProgresso.Font = new Font("Segoe UI", 8F);
            lblProgresso.ForeColor = Color.FromArgb(80, 80, 80);
            lblProgresso.Height = 20;
            lblProgresso.Padding = new Padding(4, 0, 0, 0);
            lblProgresso.TextAlign = ContentAlignment.MiddleLeft;

            // ── pnlBotoes ─────────────────────────────────────────────────────
            pnlBotoes.BackColor = Color.FromArgb(248, 249, 250);
            pnlBotoes.Controls.Add(btnEnviar);
            pnlBotoes.Controls.Add(btnCancelar);
            pnlBotoes.Controls.Add(btnExportLog);
            pnlBotoes.Controls.Add(btnExportErros);
            pnlBotoes.Controls.Add(btnLimparLog);
            pnlBotoes.Dock = DockStyle.Top;
            pnlBotoes.Height = 42;
            pnlBotoes.Padding = new Padding(8, 6, 8, 6);

            btnEnviar.BackColor = Color.FromArgb(13, 71, 161);
            btnEnviar.FlatStyle = FlatStyle.Flat;
            btnEnviar.FlatAppearance.BorderSize = 0;
            btnEnviar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEnviar.ForeColor = Color.White;
            btnEnviar.Location = new Point(8, 7);
            btnEnviar.Size = new Size(210, 28);
            btnEnviar.Text = "▶  Enviar para FlyERP";
            btnEnviar.Cursor = Cursors.Hand;

            btnCancelar.BackColor = Color.FromArgb(183, 28, 28);
            btnCancelar.Enabled = false;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Font = new Font("Segoe UI", 9F);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(226, 7);
            btnCancelar.Size = new Size(120, 28);
            btnCancelar.Text = "⏹  Cancelar";
            btnCancelar.Cursor = Cursors.Hand;

            btnExportLog.BackColor = Color.FromArgb(96, 125, 139);
            btnExportLog.Enabled = false;
            btnExportLog.FlatStyle = FlatStyle.Flat;
            btnExportLog.FlatAppearance.BorderSize = 0;
            btnExportLog.Font = new Font("Segoe UI", 9F);
            btnExportLog.ForeColor = Color.White;
            btnExportLog.Location = new Point(354, 7);
            btnExportLog.Size = new Size(150, 28);
            btnExportLog.Text = "📋  Exportar Log";
            btnExportLog.Cursor = Cursors.Hand;

            btnExportErros.BackColor = Color.FromArgb(183, 28, 28);
            btnExportErros.Enabled = false;
            btnExportErros.FlatStyle = FlatStyle.Flat;
            btnExportErros.FlatAppearance.BorderSize = 0;
            btnExportErros.Font = new Font("Segoe UI", 9F);
            btnExportErros.ForeColor = Color.White;
            btnExportErros.Location = new Point(512, 7);
            btnExportErros.Size = new Size(160, 28);
            btnExportErros.Text = "⚠  Exportar Erros CSV";
            btnExportErros.Cursor = Cursors.Hand;

            btnLimparLog.BackColor = Color.FromArgb(69, 90, 100);
            btnLimparLog.FlatStyle = FlatStyle.Flat;
            btnLimparLog.FlatAppearance.BorderSize = 0;
            btnLimparLog.Font = new Font("Segoe UI", 9F);
            btnLimparLog.ForeColor = Color.White;
            btnLimparLog.Location = new Point(680, 7);
            btnLimparLog.Size = new Size(130, 28);
            btnLimparLog.Text = "🗑  Limpar Log";
            btnLimparLog.Cursor = Cursors.Hand;

            // ── tabResultados (Fill) ──────────────────────────────────────────
            tabResultados.Controls.Add(tabPagePreview);
            tabResultados.Controls.Add(tabPageResultados);
            tabResultados.Controls.Add(tabPageErros);
            tabResultados.Controls.Add(tabPageLog);
            tabResultados.Dock = DockStyle.Fill;
            tabResultados.Font = new Font("Segoe UI", 9F);

            // TabPage: Preview
            tabPagePreview.Controls.Add(dgvPreview);
            tabPagePreview.Text = "Preview CSV";
            tabPagePreview.Padding = new Padding(3);

            // TabPage: Todos os resultados
            tabPageResultados.Controls.Add(dgvResultados);
            tabPageResultados.Text = "Resultados";
            tabPageResultados.Padding = new Padding(3);

            // TabPage: Apenas erros
            tabPageErros.Controls.Add(dgvErros);
            tabPageErros.Text = "Erros (0)";
            tabPageErros.Padding = new Padding(3);

            // TabPage: Log
            tabPageLog.Controls.Add(rtbLog);
            tabPageLog.Text = "Log";
            tabPageLog.Padding = new Padding(3);

            // ── dgvPreview ────────────────────────────────────────────────────
            ConfigurarGrid(dgvPreview);

            // ── dgvResultados ─────────────────────────────────────────────────
            ConfigurarGrid(dgvResultados);

            // ── dgvErros ──────────────────────────────────────────────────────
            ConfigurarGrid(dgvErros);

            // ── rtbLog ────────────────────────────────────────────────────────
            rtbLog.BackColor = Color.FromArgb(25, 25, 25);
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.Font = new Font("Consolas", 9F);
            rtbLog.ForeColor = Color.FromArgb(200, 200, 200);
            rtbLog.ReadOnly = true;
            rtbLog.BorderStyle = BorderStyle.None;
            rtbLog.ScrollBars = RichTextBoxScrollBars.Vertical;

            // ── MainForm ──────────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1060, 780);
            MinimumSize = new Size(960, 700);
            Font = new Font("Segoe UI", 9F);
            Text = "FlyERP Integrador CSV";
            StartPosition = FormStartPosition.CenterScreen;

            // Ordem de adição (Bottom → Top para Dock funcionar)
            Controls.Add(tabResultados);   // Fill
            Controls.Add(pnlBotoes);
            Controls.Add(lblProgresso);
            Controls.Add(progressBar);
            Controls.Add(pnlContadores);
            Controls.Add(pnlContratosOpcoes);
            Controls.Add(pnlPessoasOpcoes);
            Controls.Add(pnlArquivo);
            Controls.Add(tabTipo);
            Controls.Add(pnlConfig);
            Controls.Add(pnlHeader);

            pnlContratosOpcoes.ResumeLayout(false);
            pnlContratosOpcoes.PerformLayout();
            pnlPessoasOpcoes.ResumeLayout(false);
            pnlPessoasOpcoes.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlConfig.ResumeLayout(false);
            pnlConfig.PerformLayout();
            tabTipo.ResumeLayout(false);
            pnlArquivo.ResumeLayout(false);
            pnlArquivo.PerformLayout();
            pnlContadores.ResumeLayout(false);
            pnlContadores.PerformLayout();
            pnlBotoes.ResumeLayout(false);
            tabResultados.ResumeLayout(false);
            tabPagePreview.ResumeLayout(false);
            tabPageResultados.ResumeLayout(false);
            tabPageErros.ResumeLayout(false);
            tabPageLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvErros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigurarGrid(DataGridView dgv)
        {
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.Dock = DockStyle.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.Font = new Font("Segoe UI", 8.5F);
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 255);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(13, 71, 161);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 28;
        }

        #endregion

        // ── Campos ────────────────────────────────────────────────────────────
        private Panel pnlHeader = null!;
        private Label lblAppTitle = null!;
        private Label lblAppSubtitle = null!;

        private Panel pnlConfig = null!;
        private Label lblEmpresa = null!;
        private TextBox txtEmpresa = null!;
        private Label lblDomain = null!;
        private Label lblApiKey = null!;
        private TextBox txtApiKey = null!;
        private Label lblStatus = null!;

        private TabControl tabTipo = null!;
        private TabPage tabPessoas = null!;
        private TabPage tabContratos = null!;
        private TabPage tabContasPagar = null!;
        private TabPage tabContasReceber = null!;

        private Panel pnlPessoasOpcoes = null!;
        private Label lblReferenciaBusca = null!;
        private ComboBox cmbReferenciaBusca = null!;

        private Panel pnlContratosOpcoes = null!;
        private Label lblReferenciaBuscaContrato = null!;
        private ComboBox cmbReferenciaBuscaContrato = null!;

        private Panel pnlArquivo = null!;
        private Label lblArquivoTitulo = null!;
        private TextBox txtArquivo = null!;
        private Button btnBrowse = null!;
        private Button btnTemplate = null!;

        private Panel pnlContadores = null!;
        private Label lblCountOk = null!;
        private Label lblCountErro = null!;

        private ProgressBar progressBar = null!;
        private Label lblProgresso = null!;

        private Panel pnlBotoes = null!;
        private Button btnEnviar = null!;
        private Button btnCancelar = null!;
        private Button btnExportLog = null!;
        private Button btnExportErros = null!;
        private Button btnLimparLog = null!;

        private TabControl tabResultados = null!;
        private TabPage tabPagePreview = null!;
        private DataGridView dgvPreview = null!;
        private TabPage tabPageResultados = null!;
        private DataGridView dgvResultados = null!;
        private TabPage tabPageErros = null!;
        private DataGridView dgvErros = null!;
        private TabPage tabPageLog = null!;
        private RichTextBox rtbLog = null!;
    }
}
