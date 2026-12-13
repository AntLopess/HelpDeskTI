namespace TelasSuporte.ControleSuporte
{
    partial class MenuSuporte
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
            lblSuporteEAtendimento = new Label();
            lblHelpDeskTI = new Label();
            btnVisaoGeral = new Button();
            btnTodosOsChamados = new Button();
            btnChamadosPendentes = new Button();
            btnEmAndamento = new Button();
            btnChamadosConcluidos = new Button();
            btnMeusAtendimentos = new Button();
            panel2 = new Panel();
            lblNomeTecnico = new Label();
            btnSair = new Button();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(30, 41, 59);
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(btnVisaoGeral, 0, 1);
            tableLayoutPanel1.Controls.Add(btnTodosOsChamados, 0, 2);
            tableLayoutPanel1.Controls.Add(btnChamadosPendentes, 0, 3);
            tableLayoutPanel1.Controls.Add(btnEmAndamento, 0, 4);
            tableLayoutPanel1.Controls.Add(btnChamadosConcluidos, 0, 5);
            tableLayoutPanel1.Controls.Add(btnMeusAtendimentos, 0, 6);
            tableLayoutPanel1.Controls.Add(panel2, 0, 7);
            tableLayoutPanel1.Controls.Add(btnSair, 0, 8);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 10;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 87F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 37F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(201, 444);
            tableLayoutPanel1.TabIndex = 0;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(30, 41, 59);
            panel1.Controls.Add(lblSuporteEAtendimento);
            panel1.Controls.Add(lblHelpDeskTI);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(195, 44);
            panel1.TabIndex = 0;
            // 
            // lblSuporteEAtendimento
            // 
            lblSuporteEAtendimento.AutoSize = true;
            lblSuporteEAtendimento.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSuporteEAtendimento.ForeColor = SystemColors.ControlDark;
            lblSuporteEAtendimento.Location = new Point(40, 28);
            lblSuporteEAtendimento.Name = "lblSuporteEAtendimento";
            lblSuporteEAtendimento.Size = new Size(116, 14);
            lblSuporteEAtendimento.TabIndex = 1;
            lblSuporteEAtendimento.Text = "Suporte e Atendimento";
            // 
            // lblHelpDeskTI
            // 
            lblHelpDeskTI.AutoSize = true;
            lblHelpDeskTI.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHelpDeskTI.ForeColor = Color.FromArgb(248, 250, 252);
            lblHelpDeskTI.Location = new Point(49, 10);
            lblHelpDeskTI.Name = "lblHelpDeskTI";
            lblHelpDeskTI.Size = new Size(97, 19);
            lblHelpDeskTI.TabIndex = 0;
            lblHelpDeskTI.Text = "HelpDeskTI";
            lblHelpDeskTI.Click += label1_Click;
            // 
            // btnVisaoGeral
            // 
            btnVisaoGeral.BackColor = Color.FromArgb(13, 148, 136);
            btnVisaoGeral.Dock = DockStyle.Fill;
            btnVisaoGeral.FlatStyle = FlatStyle.Flat;
            btnVisaoGeral.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVisaoGeral.ForeColor = Color.FromArgb(248, 250, 252);
            btnVisaoGeral.Location = new Point(3, 53);
            btnVisaoGeral.Name = "btnVisaoGeral";
            btnVisaoGeral.Size = new Size(195, 39);
            btnVisaoGeral.TabIndex = 1;
            btnVisaoGeral.Text = "Visão Geral";
            btnVisaoGeral.UseVisualStyleBackColor = false;
            // 
            // btnTodosOsChamados
            // 
            btnTodosOsChamados.BackColor = Color.FromArgb(51, 65, 85);
            btnTodosOsChamados.Dock = DockStyle.Fill;
            btnTodosOsChamados.FlatStyle = FlatStyle.Flat;
            btnTodosOsChamados.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTodosOsChamados.ForeColor = Color.FromArgb(248, 250, 252);
            btnTodosOsChamados.Location = new Point(3, 98);
            btnTodosOsChamados.Name = "btnTodosOsChamados";
            btnTodosOsChamados.Size = new Size(195, 39);
            btnTodosOsChamados.TabIndex = 2;
            btnTodosOsChamados.Text = "Todos os Chamados";
            btnTodosOsChamados.UseVisualStyleBackColor = false;
            // 
            // btnChamadosPendentes
            // 
            btnChamadosPendentes.BackColor = Color.FromArgb(51, 65, 85);
            btnChamadosPendentes.Dock = DockStyle.Fill;
            btnChamadosPendentes.FlatStyle = FlatStyle.Flat;
            btnChamadosPendentes.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChamadosPendentes.ForeColor = Color.FromArgb(248, 250, 252);
            btnChamadosPendentes.Location = new Point(3, 143);
            btnChamadosPendentes.Name = "btnChamadosPendentes";
            btnChamadosPendentes.Size = new Size(195, 39);
            btnChamadosPendentes.TabIndex = 3;
            btnChamadosPendentes.Text = "Chamados Pendentes";
            btnChamadosPendentes.UseVisualStyleBackColor = false;
            // 
            // btnEmAndamento
            // 
            btnEmAndamento.BackColor = Color.FromArgb(51, 65, 85);
            btnEmAndamento.Dock = DockStyle.Fill;
            btnEmAndamento.FlatStyle = FlatStyle.Flat;
            btnEmAndamento.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEmAndamento.ForeColor = Color.FromArgb(248, 250, 252);
            btnEmAndamento.Location = new Point(3, 188);
            btnEmAndamento.Name = "btnEmAndamento";
            btnEmAndamento.Size = new Size(195, 39);
            btnEmAndamento.TabIndex = 4;
            btnEmAndamento.Text = "Em Andamento";
            btnEmAndamento.UseVisualStyleBackColor = false;
            // 
            // btnChamadosConcluidos
            // 
            btnChamadosConcluidos.BackColor = Color.FromArgb(51, 65, 85);
            btnChamadosConcluidos.Dock = DockStyle.Fill;
            btnChamadosConcluidos.FlatStyle = FlatStyle.Flat;
            btnChamadosConcluidos.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnChamadosConcluidos.ForeColor = Color.FromArgb(248, 250, 252);
            btnChamadosConcluidos.Location = new Point(3, 233);
            btnChamadosConcluidos.Name = "btnChamadosConcluidos";
            btnChamadosConcluidos.Size = new Size(195, 39);
            btnChamadosConcluidos.TabIndex = 5;
            btnChamadosConcluidos.Text = "Chamados Concluidos";
            btnChamadosConcluidos.UseVisualStyleBackColor = false;
            // 
            // btnMeusAtendimentos
            // 
            btnMeusAtendimentos.BackColor = Color.FromArgb(51, 65, 85);
            btnMeusAtendimentos.Dock = DockStyle.Fill;
            btnMeusAtendimentos.FlatStyle = FlatStyle.Flat;
            btnMeusAtendimentos.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMeusAtendimentos.ForeColor = Color.FromArgb(248, 250, 252);
            btnMeusAtendimentos.Location = new Point(3, 278);
            btnMeusAtendimentos.Name = "btnMeusAtendimentos";
            btnMeusAtendimentos.Size = new Size(195, 39);
            btnMeusAtendimentos.TabIndex = 6;
            btnMeusAtendimentos.Text = "Meus Atendimentos";
            btnMeusAtendimentos.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(lblNomeTecnico);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(3, 323);
            panel2.Name = "panel2";
            panel2.Size = new Size(195, 81);
            panel2.TabIndex = 7;
            // 
            // lblNomeTecnico
            // 
            lblNomeTecnico.AutoSize = true;
            lblNomeTecnico.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNomeTecnico.ForeColor = Color.FromArgb(248, 250, 252);
            lblNomeTecnico.Location = new Point(13, 48);
            lblNomeTecnico.Name = "lblNomeTecnico";
            lblNomeTecnico.Size = new Size(139, 15);
            lblNomeTecnico.TabIndex = 0;
            lblNomeTecnico.Text = "Olá, (Nome do Tecnico)!";
            lblNomeTecnico.Click += label1_Click_1;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(51, 65, 85);
            btnSair.Dock = DockStyle.Fill;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.ForeColor = Color.FromArgb(248, 250, 252);
            btnSair.Location = new Point(3, 410);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(195, 31);
            btnSair.TabIndex = 8;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            // 
            // MenuSuporte
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "MenuSuporte";
            Size = new Size(201, 444);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Label lblHelpDeskTI;
        private Label lblSuporteEAtendimento;
        private Button btnVisaoGeral;
        private Button btnTodosOsChamados;
        private Button btnChamadosPendentes;
        private Button btnEmAndamento;
        private Button btnChamadosConcluidos;
        private Button btnMeusAtendimentos;
        private Panel panel2;
        private Button btnSair;
        private Label lblNomeTecnico;
    }
}
