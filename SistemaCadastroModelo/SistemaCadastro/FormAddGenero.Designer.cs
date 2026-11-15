namespace SistemaCadastro
{
    partial class FormAddGenero
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnFechar = new System.Windows.Forms.Button();
            this.tabGeneros = new System.Windows.Forms.TabControl();
            this.tabCadastrar = new System.Windows.Forms.TabPage();
            this.labelNome = new System.Windows.Forms.Label();
            this.txtNomeGenero = new System.Windows.Forms.TextBox();
            this.BtnCadastrarGenero = new System.Windows.Forms.Button();
            this.tabBuscar = new System.Windows.Forms.TabPage();
            this.labelBusca = new System.Windows.Forms.Label();
            this.txtBusca = new System.Windows.Forms.TextBox();
            this.dgGeneros = new System.Windows.Forms.DataGridView();
            this.btnAlterarGenero = new System.Windows.Forms.Button();
            this.btnRemoveGenero = new System.Windows.Forms.Button();
            this.tabAlterar = new System.Windows.Forms.TabPage();
            this.labelAlterar = new System.Windows.Forms.Label();
            this.txtAlteraGenero = new System.Windows.Forms.TextBox();
            this.btnConfirmaAlteracao = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tabGeneros.SuspendLayout();
            this.tabCadastrar.SuspendLayout();
            this.tabBuscar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneros)).BeginInit();
            this.tabAlterar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Controls.Add(this.btnFechar);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(560, 64);
            this.panel2.TabIndex = 1;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::SistemaCadastro.Properties.Resources.rock_and_roll;
            this.pictureBox1.Location = new System.Drawing.Point(4, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(87, 56);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // btnFechar
            // 
            this.btnFechar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnFechar.FlatAppearance.BorderSize = 0;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Location = new System.Drawing.Point(520, 14);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(32, 35);
            this.btnFechar.TabIndex = 1;
            this.btnFechar.Text = "X";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // tabGeneros
            // 
            this.tabGeneros.Controls.Add(this.tabCadastrar);
            this.tabGeneros.Controls.Add(this.tabBuscar);
            this.tabGeneros.Controls.Add(this.tabAlterar);
            this.tabGeneros.Font = new System.Drawing.Font("Century Gothic", 12F);
            this.tabGeneros.Location = new System.Drawing.Point(12, 76);
            this.tabGeneros.Name = "tabGeneros";
            this.tabGeneros.SelectedIndex = 0;
            this.tabGeneros.Size = new System.Drawing.Size(536, 324);
            this.tabGeneros.TabIndex = 0;
            // 
            // tabCadastrar
            // 
            this.tabCadastrar.BackColor = System.Drawing.Color.White;
            this.tabCadastrar.Controls.Add(this.labelNome);
            this.tabCadastrar.Controls.Add(this.txtNomeGenero);
            this.tabCadastrar.Controls.Add(this.BtnCadastrarGenero);
            this.tabCadastrar.Location = new System.Drawing.Point(4, 32);
            this.tabCadastrar.Name = "tabCadastrar";
            this.tabCadastrar.Size = new System.Drawing.Size(528, 288);
            this.tabCadastrar.TabIndex = 0;
            this.tabCadastrar.Text = "Cadastrar";
            // 
            // labelNome
            // 
            this.labelNome.AutoSize = true;
            this.labelNome.ForeColor = System.Drawing.Color.DimGray;
            this.labelNome.Location = new System.Drawing.Point(22, 67);
            this.labelNome.Name = "labelNome";
            this.labelNome.Size = new System.Drawing.Size(75, 23);
            this.labelNome.TabIndex = 0;
            this.labelNome.Text = "Nome:";
            // 
            // txtNomeGenero
            // 
            this.txtNomeGenero.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtNomeGenero.Location = new System.Drawing.Point(100, 62);
            this.txtNomeGenero.MaxLength = 45;
            this.txtNomeGenero.Name = "txtNomeGenero";
            this.txtNomeGenero.Size = new System.Drawing.Size(400, 34);
            this.txtNomeGenero.TabIndex = 1;
            // 
            // BtnCadastrarGenero
            // 
            this.BtnCadastrarGenero.FlatAppearance.BorderSize = 0;
            this.BtnCadastrarGenero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnCadastrarGenero.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.BtnCadastrarGenero.ForeColor = System.Drawing.Color.DimGray;
            this.BtnCadastrarGenero.Image = global::SistemaCadastro.Properties.Resources.adicionar;
            this.BtnCadastrarGenero.Location = new System.Drawing.Point(173, 128);
            this.BtnCadastrarGenero.Name = "BtnCadastrarGenero";
            this.BtnCadastrarGenero.Size = new System.Drawing.Size(182, 44);
            this.BtnCadastrarGenero.TabIndex = 2;
            this.BtnCadastrarGenero.Text = "&Cadastrar";
            this.BtnCadastrarGenero.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.BtnCadastrarGenero.Click += new System.EventHandler(this.BtnCadastrarGenero_Click);
            // 
            // tabBuscar
            // 
            this.tabBuscar.BackColor = System.Drawing.Color.White;
            this.tabBuscar.Controls.Add(this.labelBusca);
            this.tabBuscar.Controls.Add(this.txtBusca);
            this.tabBuscar.Controls.Add(this.dgGeneros);
            this.tabBuscar.Controls.Add(this.btnAlterarGenero);
            this.tabBuscar.Controls.Add(this.btnRemoveGenero);
            this.tabBuscar.Location = new System.Drawing.Point(4, 32);
            this.tabBuscar.Name = "tabBuscar";
            this.tabBuscar.Size = new System.Drawing.Size(528, 288);
            this.tabBuscar.TabIndex = 1;
            this.tabBuscar.Text = "Buscar";
            // 
            // labelBusca
            // 
            this.labelBusca.AutoSize = true;
            this.labelBusca.ForeColor = System.Drawing.Color.DimGray;
            this.labelBusca.Location = new System.Drawing.Point(22, 24);
            this.labelBusca.Name = "labelBusca";
            this.labelBusca.Size = new System.Drawing.Size(75, 23);
            this.labelBusca.TabIndex = 0;
            this.labelBusca.Text = "Nome:";
            // 
            // txtBusca
            // 
            this.txtBusca.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtBusca.Location = new System.Drawing.Point(100, 19);
            this.txtBusca.Name = "txtBusca";
            this.txtBusca.Size = new System.Drawing.Size(400, 34);
            this.txtBusca.TabIndex = 1;
            this.txtBusca.TextChanged += new System.EventHandler(this.txtBusca_TextChanged);
            // 
            // dgGeneros
            // 
            this.dgGeneros.AllowUserToAddRows = false;
            this.dgGeneros.AllowUserToDeleteRows = false;
            this.dgGeneros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgGeneros.BackgroundColor = System.Drawing.Color.White;
            this.dgGeneros.ColumnHeadersHeight = 29;
            this.dgGeneros.Location = new System.Drawing.Point(22, 63);
            this.dgGeneros.MultiSelect = false;
            this.dgGeneros.Name = "dgGeneros";
            this.dgGeneros.ReadOnly = true;
            this.dgGeneros.RowHeadersVisible = false;
            this.dgGeneros.RowHeadersWidth = 51;
            this.dgGeneros.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgGeneros.Size = new System.Drawing.Size(478, 167);
            this.dgGeneros.TabIndex = 2;
            // 
            // btnAlterarGenero
            // 
            this.btnAlterarGenero.FlatAppearance.BorderSize = 0;
            this.btnAlterarGenero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlterarGenero.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnAlterarGenero.ForeColor = System.Drawing.Color.DimGray;
            this.btnAlterarGenero.Location = new System.Drawing.Point(242, 235);
            this.btnAlterarGenero.Name = "btnAlterarGenero";
            this.btnAlterarGenero.Size = new System.Drawing.Size(125, 44);
            this.btnAlterarGenero.TabIndex = 3;
            this.btnAlterarGenero.Text = "&Alterar";
            this.btnAlterarGenero.Click += new System.EventHandler(this.btnAlterarGenero_Click);
            // 
            // btnRemoveGenero
            // 
            this.btnRemoveGenero.FlatAppearance.BorderSize = 0;
            this.btnRemoveGenero.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveGenero.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnRemoveGenero.ForeColor = System.Drawing.Color.DimGray;
            this.btnRemoveGenero.Location = new System.Drawing.Point(375, 235);
            this.btnRemoveGenero.Name = "btnRemoveGenero";
            this.btnRemoveGenero.Size = new System.Drawing.Size(125, 44);
            this.btnRemoveGenero.TabIndex = 4;
            this.btnRemoveGenero.Text = "&Excluir";
            this.btnRemoveGenero.Click += new System.EventHandler(this.btnRemoveGenero_Click);
            // 
            // tabAlterar
            // 
            this.tabAlterar.BackColor = System.Drawing.Color.White;
            this.tabAlterar.Controls.Add(this.labelAlterar);
            this.tabAlterar.Controls.Add(this.txtAlteraGenero);
            this.tabAlterar.Controls.Add(this.btnConfirmaAlteracao);
            this.tabAlterar.Location = new System.Drawing.Point(4, 32);
            this.tabAlterar.Name = "tabAlterar";
            this.tabAlterar.Size = new System.Drawing.Size(528, 288);
            this.tabAlterar.TabIndex = 2;
            this.tabAlterar.Text = "Alterar";
            // 
            // labelAlterar
            // 
            this.labelAlterar.AutoSize = true;
            this.labelAlterar.ForeColor = System.Drawing.Color.DimGray;
            this.labelAlterar.Location = new System.Drawing.Point(22, 67);
            this.labelAlterar.Name = "labelAlterar";
            this.labelAlterar.Size = new System.Drawing.Size(75, 23);
            this.labelAlterar.TabIndex = 0;
            this.labelAlterar.Text = "Nome:";
            // 
            // txtAlteraGenero
            // 
            this.txtAlteraGenero.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtAlteraGenero.Location = new System.Drawing.Point(100, 62);
            this.txtAlteraGenero.MaxLength = 45;
            this.txtAlteraGenero.Name = "txtAlteraGenero";
            this.txtAlteraGenero.Size = new System.Drawing.Size(400, 34);
            this.txtAlteraGenero.TabIndex = 1;
            // 
            // btnConfirmaAlteracao
            // 
            this.btnConfirmaAlteracao.FlatAppearance.BorderSize = 0;
            this.btnConfirmaAlteracao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmaAlteracao.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.btnConfirmaAlteracao.ForeColor = System.Drawing.Color.DimGray;
            this.btnConfirmaAlteracao.Location = new System.Drawing.Point(145, 128);
            this.btnConfirmaAlteracao.Name = "btnConfirmaAlteracao";
            this.btnConfirmaAlteracao.Size = new System.Drawing.Size(238, 44);
            this.btnConfirmaAlteracao.TabIndex = 2;
            this.btnConfirmaAlteracao.Text = "&Confirmar alteração";
            this.btnConfirmaAlteracao.Click += new System.EventHandler(this.btnConfirmaAlteracao_Click);
            // 
            // FormAddGenero
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnFechar;
            this.ClientSize = new System.Drawing.Size(560, 412);
            this.Controls.Add(this.tabGeneros);
            this.Controls.Add(this.panel2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormAddGenero";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Cadastro de Gêneros";
            this.Load += new System.EventHandler(this.FormAddGenero_Load);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tabGeneros.ResumeLayout(false);
            this.tabCadastrar.ResumeLayout(false);
            this.tabCadastrar.PerformLayout();
            this.tabBuscar.ResumeLayout(false);
            this.tabBuscar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgGeneros)).EndInit();
            this.tabAlterar.ResumeLayout(false);
            this.tabAlterar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.TabControl tabGeneros;
        private System.Windows.Forms.TabPage tabCadastrar;
        private System.Windows.Forms.TabPage tabBuscar;
        private System.Windows.Forms.TabPage tabAlterar;
        private System.Windows.Forms.Label labelNome;
        private System.Windows.Forms.TextBox txtNomeGenero;
        private System.Windows.Forms.Button BtnCadastrarGenero;
        private System.Windows.Forms.Label labelBusca;
        private System.Windows.Forms.TextBox txtBusca;
        private System.Windows.Forms.DataGridView dgGeneros;
        private System.Windows.Forms.Button btnAlterarGenero;
        private System.Windows.Forms.Button btnRemoveGenero;
        private System.Windows.Forms.Label labelAlterar;
        private System.Windows.Forms.TextBox txtAlteraGenero;
        private System.Windows.Forms.Button btnConfirmaAlteracao;
    }
}
