namespace TelasSuporte.ControleSuporte
{
    partial class TodosChamados
    {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            btnIconVoltar = new FontAwesome.Sharp.IconButton();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel2 = new Panel();
            lblTodosOsChamados = new Label();
            this.txtPesquisarChamado2 = new TextBox();
            btnVisualizarChamado2 = new Button();
            dgvTodosOsChamados = new DataGridView();
            cmbPrioridade = new ComboBox();
            cmbStatus = new ComboBox();
            btnAtualizar = new Button();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTodosOsChamados).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 9.459459F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 90.54054F));
            tableLayoutPanel1.Size = new Size(593, 444);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(13, 148, 136);
            panel1.Controls.Add(btnIconVoltar);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(587, 36);
            panel1.TabIndex = 1;
            // 
            // btnIconVoltar
            // 
            btnIconVoltar.Dock = DockStyle.Left;
            btnIconVoltar.FlatStyle = FlatStyle.Flat;
            btnIconVoltar.ForeColor = Color.FromArgb(13, 148, 136);
            btnIconVoltar.IconChar = FontAwesome.Sharp.IconChar.Reply;
            btnIconVoltar.IconColor = Color.White;
            btnIconVoltar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            btnIconVoltar.IconSize = 35;
            btnIconVoltar.Location = new Point(0, 0);
            btnIconVoltar.Name = "btnIconVoltar";
            btnIconVoltar.Size = new Size(48, 36);
            btnIconVoltar.TabIndex = 0;
            btnIconVoltar.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.FromArgb(30, 41, 59);
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Controls.Add(panel2, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 45);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(587, 396);
            tableLayoutPanel2.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(51, 65, 85);
            panel2.Controls.Add(btnAtualizar);
            panel2.Controls.Add(cmbStatus);
            panel2.Controls.Add(cmbPrioridade);
            panel2.Controls.Add(dgvTodosOsChamados);
            panel2.Controls.Add(btnVisualizarChamado2);
            panel2.Controls.Add(this.txtPesquisarChamado2);
            panel2.Controls.Add(lblTodosOsChamados);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(23, 23);
            panel2.Name = "panel2";
            panel2.Size = new Size(541, 350);
            panel2.TabIndex = 0;
            // 
            // lblTodosOsChamados
            // 
            lblTodosOsChamados.AutoSize = true;
            lblTodosOsChamados.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTodosOsChamados.ForeColor = Color.White;
            lblTodosOsChamados.Location = new Point(7, 9);
            lblTodosOsChamados.Name = "lblTodosOsChamados";
            lblTodosOsChamados.Size = new Size(151, 18);
            lblTodosOsChamados.TabIndex = 0;
            lblTodosOsChamados.Text = "Todos os Chamados";
            // 
            // txtPesquisarChamado2
            // 
            this.txtPesquisarChamado2.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            this.txtPesquisarChamado2.ForeColor = SystemColors.ControlDarkDark;
            this.txtPesquisarChamado2.Location = new Point(7, 30);
            this.txtPesquisarChamado2.Name = "txtPesquisarChamado2";
            this.txtPesquisarChamado2.Size = new Size(316, 21);
            this.txtPesquisarChamado2.TabIndex = 2;
            this.txtPesquisarChamado2.Text = "Pesquisar Chamado...";
            // 
            // btnVisualizarChamado2
            // 
            btnVisualizarChamado2.BackColor = Color.FromArgb(13, 148, 136);
            btnVisualizarChamado2.FlatStyle = FlatStyle.Flat;
            btnVisualizarChamado2.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVisualizarChamado2.ForeColor = Color.White;
            btnVisualizarChamado2.Location = new Point(381, 310);
            btnVisualizarChamado2.Name = "btnVisualizarChamado2";
            btnVisualizarChamado2.Size = new Size(148, 29);
            btnVisualizarChamado2.TabIndex = 3;
            btnVisualizarChamado2.Text = "Visualizar Chamado";
            btnVisualizarChamado2.UseVisualStyleBackColor = false;
            // 
            // dgvTodosOsChamados
            // 
            dgvTodosOsChamados.BackgroundColor = Color.White;
            dgvTodosOsChamados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTodosOsChamados.Location = new Point(14, 71);
            dgvTodosOsChamados.Name = "dgvTodosOsChamados";
            dgvTodosOsChamados.Size = new Size(515, 233);
            dgvTodosOsChamados.TabIndex = 4;
            // 
            // cmbPrioridade
            // 
            cmbPrioridade.FormattingEnabled = true;
            cmbPrioridade.Items.AddRange(new object[] { "Baixa", "Média", "Alta" });
            cmbPrioridade.Location = new Point(329, 30);
            cmbPrioridade.Name = "cmbPrioridade";
            cmbPrioridade.Size = new Size(102, 23);
            cmbPrioridade.TabIndex = 5;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Pendente", "Em Andamento", "Concluido" });
            cmbStatus.Location = new Point(437, 30);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(81, 23);
            cmbStatus.TabIndex = 6;
            // 
            // btnAtualizar
            // 
            btnAtualizar.BackColor = Color.FromArgb(30, 41, 59);
            btnAtualizar.FlatStyle = FlatStyle.Flat;
            btnAtualizar.ForeColor = Color.White;
            btnAtualizar.Location = new Point(271, 310);
            btnAtualizar.Name = "btnAtualizar";
            btnAtualizar.Size = new Size(104, 29);
            btnAtualizar.TabIndex = 7;
            btnAtualizar.Text = "Atualizar";
            btnAtualizar.UseVisualStyleBackColor = false;
            // 
            // TodosChamados
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "TodosChamados";
            Size = new Size(593, 444);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTodosOsChamados).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private FontAwesome.Sharp.IconButton btnIconVoltar;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel2;
        private Label lblTodosOsChamados;
        private TextBox txtPesquisarChamado2;
        private Button btnVisualizarChamado2;
        private DataGridView dgvTodosOsChamados;
        private Button btnAtualizar;
        private ComboBox cmbStatus;
        private ComboBox cmbPrioridade;
    }
}
