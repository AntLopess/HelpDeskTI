namespace TelasSuporte.ControleSuporte
{
    partial class VisãoGeral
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
            label1 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            panel2 = new Panel();
            lblQntdPendentes = new Label();
            lblPendentes = new Label();
            panel6 = new Panel();
            panel3 = new Panel();
            lblQntdEmAndamento = new Label();
            lblEmAndamento = new Label();
            panel7 = new Panel();
            panel4 = new Panel();
            lblQntdConcluidos = new Label();
            lblConcluidos = new Label();
            panel8 = new Panel();
            panel5 = new Panel();
            lblQntdAltaPrioridade = new Label();
            lblAltaPrioridade = new Label();
            panel9 = new Panel();
            tableLayoutPanel4 = new TableLayoutPanel();
            panel10 = new Panel();
            dgvChamadosRecentes = new DataGridView();
            panel11 = new Panel();
            btnVisualizarChamado = new Button();
            txtPesquisarChamado = new TextBox();
            label4 = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            panel10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChamadosRecentes).BeginInit();
            panel11.SuspendLayout();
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
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(593, 444);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(13, 148, 136);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(587, 36);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(9, 6);
            label1.Name = "label1";
            label1.Size = new Size(180, 22);
            label1.TabIndex = 0;
            label1.Text = "Painel de Controle";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.BackColor = Color.FromArgb(30, 41, 59);
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 45);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 33.0808067F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 66.91919F));
            tableLayoutPanel2.Size = new Size(587, 396);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.BackColor = Color.FromArgb(30, 41, 59);
            tableLayoutPanel3.ColumnCount = 9;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.79137F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 89.20863F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 9F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 9F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 9F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16F));
            tableLayoutPanel3.Controls.Add(panel2, 1, 1);
            tableLayoutPanel3.Controls.Add(panel3, 3, 1);
            tableLayoutPanel3.Controls.Add(panel4, 5, 1);
            tableLayoutPanel3.Controls.Add(panel5, 7, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 8.695652F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 91.3043442F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 8F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(581, 124);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(51, 65, 85);
            panel2.Controls.Add(lblQntdPendentes);
            panel2.Controls.Add(lblPendentes);
            panel2.Controls.Add(panel6);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(18, 13);
            panel2.Name = "panel2";
            panel2.Size = new Size(126, 99);
            panel2.TabIndex = 0;
            // 
            // lblQntdPendentes
            // 
            lblQntdPendentes.AutoSize = true;
            lblQntdPendentes.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQntdPendentes.ForeColor = Color.Peru;
            lblQntdPendentes.Location = new Point(3, 39);
            lblQntdPendentes.Name = "lblQntdPendentes";
            lblQntdPendentes.Size = new Size(44, 32);
            lblQntdPendentes.TabIndex = 2;
            lblQntdPendentes.Text = "00";
            // 
            // lblPendentes
            // 
            lblPendentes.AutoSize = true;
            lblPendentes.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendentes.ForeColor = Color.FromArgb(248, 250, 252);
            lblPendentes.Location = new Point(3, 13);
            lblPendentes.Name = "lblPendentes";
            lblPendentes.Size = new Size(67, 15);
            lblPendentes.TabIndex = 1;
            lblPendentes.Text = "Pendentes";
            // 
            // panel6
            // 
            panel6.BackColor = Color.Peru;
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 0);
            panel6.Name = "panel6";
            panel6.Size = new Size(126, 10);
            panel6.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(51, 65, 85);
            panel3.Controls.Add(lblQntdEmAndamento);
            panel3.Controls.Add(lblEmAndamento);
            panel3.Controls.Add(panel7);
            panel3.Location = new Point(159, 13);
            panel3.Name = "panel3";
            panel3.Size = new Size(124, 99);
            panel3.TabIndex = 1;
            // 
            // lblQntdEmAndamento
            // 
            lblQntdEmAndamento.AutoSize = true;
            lblQntdEmAndamento.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQntdEmAndamento.ForeColor = Color.SteelBlue;
            lblQntdEmAndamento.Location = new Point(3, 39);
            lblQntdEmAndamento.Name = "lblQntdEmAndamento";
            lblQntdEmAndamento.Size = new Size(44, 32);
            lblQntdEmAndamento.TabIndex = 3;
            lblQntdEmAndamento.Text = "00";
            // 
            // lblEmAndamento
            // 
            lblEmAndamento.AutoSize = true;
            lblEmAndamento.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmAndamento.ForeColor = Color.FromArgb(248, 250, 252);
            lblEmAndamento.Location = new Point(3, 13);
            lblEmAndamento.Name = "lblEmAndamento";
            lblEmAndamento.Size = new Size(91, 15);
            lblEmAndamento.TabIndex = 2;
            lblEmAndamento.Text = "Em Andamento";
            // 
            // panel7
            // 
            panel7.BackColor = Color.SteelBlue;
            panel7.Dock = DockStyle.Top;
            panel7.Location = new Point(0, 0);
            panel7.Name = "panel7";
            panel7.Size = new Size(124, 10);
            panel7.TabIndex = 1;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(51, 65, 85);
            panel4.Controls.Add(lblQntdConcluidos);
            panel4.Controls.Add(lblConcluidos);
            panel4.Controls.Add(panel8);
            panel4.Location = new Point(298, 13);
            panel4.Name = "panel4";
            panel4.Size = new Size(124, 99);
            panel4.TabIndex = 2;
            // 
            // lblQntdConcluidos
            // 
            lblQntdConcluidos.AutoSize = true;
            lblQntdConcluidos.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQntdConcluidos.ForeColor = Color.SeaGreen;
            lblQntdConcluidos.Location = new Point(3, 39);
            lblQntdConcluidos.Name = "lblQntdConcluidos";
            lblQntdConcluidos.Size = new Size(44, 32);
            lblQntdConcluidos.TabIndex = 3;
            lblQntdConcluidos.Text = "00";
            // 
            // lblConcluidos
            // 
            lblConcluidos.AutoSize = true;
            lblConcluidos.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblConcluidos.ForeColor = Color.FromArgb(248, 250, 252);
            lblConcluidos.Location = new Point(3, 13);
            lblConcluidos.Name = "lblConcluidos";
            lblConcluidos.Size = new Size(70, 15);
            lblConcluidos.TabIndex = 2;
            lblConcluidos.Text = "Concluidos";
            // 
            // panel8
            // 
            panel8.BackColor = Color.SeaGreen;
            panel8.Dock = DockStyle.Top;
            panel8.Location = new Point(0, 0);
            panel8.Name = "panel8";
            panel8.Size = new Size(124, 10);
            panel8.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(51, 65, 85);
            panel5.Controls.Add(lblQntdAltaPrioridade);
            panel5.Controls.Add(lblAltaPrioridade);
            panel5.Controls.Add(panel9);
            panel5.Location = new Point(437, 13);
            panel5.Name = "panel5";
            panel5.Size = new Size(124, 99);
            panel5.TabIndex = 3;
            // 
            // lblQntdAltaPrioridade
            // 
            lblQntdAltaPrioridade.AutoSize = true;
            lblQntdAltaPrioridade.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQntdAltaPrioridade.ForeColor = Color.Maroon;
            lblQntdAltaPrioridade.Location = new Point(3, 39);
            lblQntdAltaPrioridade.Name = "lblQntdAltaPrioridade";
            lblQntdAltaPrioridade.Size = new Size(44, 32);
            lblQntdAltaPrioridade.TabIndex = 3;
            lblQntdAltaPrioridade.Text = "00";
            // 
            // lblAltaPrioridade
            // 
            lblAltaPrioridade.AutoSize = true;
            lblAltaPrioridade.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAltaPrioridade.ForeColor = Color.FromArgb(248, 250, 252);
            lblAltaPrioridade.Location = new Point(3, 13);
            lblAltaPrioridade.Name = "lblAltaPrioridade";
            lblAltaPrioridade.Size = new Size(87, 15);
            lblAltaPrioridade.TabIndex = 2;
            lblAltaPrioridade.Text = "Alta Prioridade";
            // 
            // panel9
            // 
            panel9.BackColor = Color.Maroon;
            panel9.Dock = DockStyle.Top;
            panel9.Location = new Point(0, 0);
            panel9.Name = "panel9";
            panel9.Size = new Size(124, 10);
            panel9.TabIndex = 1;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.BackColor = Color.FromArgb(30, 41, 59);
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 2.66903925F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 97.33096F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 16F));
            tableLayoutPanel4.Controls.Add(panel10, 1, 1);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(3, 133);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 3;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 3.26530623F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 96.7346954F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Absolute, 15F));
            tableLayoutPanel4.Size = new Size(581, 260);
            tableLayoutPanel4.TabIndex = 1;
            // 
            // panel10
            // 
            panel10.BackColor = Color.FromArgb(51, 65, 85);
            panel10.Controls.Add(dgvChamadosRecentes);
            panel10.Controls.Add(panel11);
            panel10.Dock = DockStyle.Fill;
            panel10.Location = new Point(18, 11);
            panel10.Name = "panel10";
            panel10.Size = new Size(543, 231);
            panel10.TabIndex = 0;
            // 
            // dgvChamadosRecentes
            // 
            dgvChamadosRecentes.BackgroundColor = Color.White;
            dgvChamadosRecentes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChamadosRecentes.Location = new Point(16, 63);
            dgvChamadosRecentes.Name = "dgvChamadosRecentes";
            dgvChamadosRecentes.Size = new Size(513, 156);
            dgvChamadosRecentes.TabIndex = 1;
            // 
            // panel11
            // 
            panel11.BackColor = Color.FromArgb(51, 65, 85);
            panel11.Controls.Add(btnVisualizarChamado);
            panel11.Controls.Add(txtPesquisarChamado);
            panel11.Controls.Add(label4);
            panel11.Dock = DockStyle.Top;
            panel11.Location = new Point(0, 0);
            panel11.Name = "panel11";
            panel11.Size = new Size(543, 57);
            panel11.TabIndex = 0;
            // 
            // btnVisualizarChamado
            // 
            btnVisualizarChamado.BackColor = Color.FromArgb(13, 148, 136);
            btnVisualizarChamado.FlatStyle = FlatStyle.Flat;
            btnVisualizarChamado.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnVisualizarChamado.ForeColor = Color.White;
            btnVisualizarChamado.Location = new Point(381, 23);
            btnVisualizarChamado.Name = "btnVisualizarChamado";
            btnVisualizarChamado.Size = new Size(148, 29);
            btnVisualizarChamado.TabIndex = 2;
            btnVisualizarChamado.Text = "Visualizar Chamado";
            btnVisualizarChamado.UseVisualStyleBackColor = false;
            // 
            // txtPesquisarChamado
            // 
            txtPesquisarChamado.Font = new Font("Arial", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPesquisarChamado.ForeColor = SystemColors.ControlDarkDark;
            txtPesquisarChamado.Location = new Point(6, 31);
            txtPesquisarChamado.Name = "txtPesquisarChamado";
            txtPesquisarChamado.Size = new Size(304, 21);
            txtPesquisarChamado.TabIndex = 1;
            txtPesquisarChamado.Text = "Pesquisar Chamado...";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(3, 5);
            label4.Name = "label4";
            label4.Size = new Size(154, 18);
            label4.TabIndex = 0;
            label4.Text = "Chamados Recentes";
            // 
            // VisãoGeral
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "VisãoGeral";
            Size = new Size(593, 444);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            panel10.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChamadosRecentes).EndInit();
            panel11.ResumeLayout(false);
            panel11.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel3;
        private Panel panel2;
        private Panel panel6;
        private Panel panel3;
        private Panel panel7;
        private Panel panel4;
        private Panel panel8;
        private Panel panel5;
        private Label lblAltaPrioridade;
        private Panel panel9;
        private Label lblPendentes;
        private Label lblEmAndamento;
        private Label lblConcluidos;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label lblQntdAltaPrioridade;
        private Label lblQntdConcluidos;
        private Label lblQntdEmAndamento;
        private Label lblQntdPendentes;
        private TableLayoutPanel tableLayoutPanel4;
        private Panel panel10;
        private Panel panel11;
        private DataGridView dgvChamadosRecentes;
        private Label label4;
        private Button btnVisualizarChamado;
        private TextBox txtPesquisarChamado;
    }
}
