using System;
using System.Data;
using System.Windows.Forms;

namespace SistemaCadastro
{
    public partial class FormAddGenero : Form
    {
        int idAlterar;

        public FormAddGenero()
        {
            InitializeComponent();
        }

        private void FormAddGenero_Load(object sender, EventArgs e)
        {
            listarGridGeneros();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void listarGridGeneros()
        {
            Connection conexao = new Connection();
            DataTable tabela = conexao.listaGeneros();
            if (tabela == null)
            {
                MessageBox.Show(conexao.mensagem);
                return;
            }

            dgGeneros.DataSource = tabela;
            dgGeneros.Columns["idgenero"].Visible = false;
            txtBusca_TextChanged(this, EventArgs.Empty);
        }

        private void txtBusca_TextChanged(object sender, EventArgs e)
        {
            DataTable tabela = dgGeneros.DataSource as DataTable;
            if (tabela == null)
                return;

            string nome = txtBusca.Text.Replace("'", "''");
            tabela.DefaultView.RowFilter = string.Format("genero like '{0}%'", nome);
        }

        private void BtnCadastrarGenero_Click(object sender, EventArgs e)
        {
            string nome = txtNomeGenero.Text.Trim();
            if (nome.Length == 0)
            {
                MessageBox.Show("Informe o nome do gênero.");
                return;
            }

            Connection conexao = new Connection();
            if (!conexao.insereGenero(nome))
            {
                MessageBox.Show(conexao.mensagem);
                return;
            }

            MessageBox.Show("Gênero cadastrado com sucesso!");
            txtNomeGenero.Clear();
            txtNomeGenero.Focus();
            listarGridGeneros();
        }

        private void btnAlterarGenero_Click(object sender, EventArgs e)
        {
            if (dgGeneros.CurrentRow == null)
            {
                MessageBox.Show("Selecione um gênero para alterar.");
                return;
            }

            idAlterar = Convert.ToInt32(dgGeneros.CurrentRow.Cells["idgenero"].Value);
            txtAlteraGenero.Text = Convert.ToString(dgGeneros.CurrentRow.Cells["genero"].Value);
            tabGeneros.SelectedTab = tabAlterar;
            txtAlteraGenero.Focus();
        }

        private void btnConfirmaAlteracao_Click(object sender, EventArgs e)
        {
            string nome = txtAlteraGenero.Text.Trim();
            if (idAlterar == 0 || nome.Length == 0)
            {
                MessageBox.Show("Selecione um gênero na aba Buscar e informe o novo nome.");
                return;
            }

            Connection conexao = new Connection();
            if (!conexao.alteraGenero(idAlterar, nome))
            {
                MessageBox.Show(conexao.mensagem);
                return;
            }

            MessageBox.Show("Gênero alterado com sucesso!");
            txtAlteraGenero.Clear();
            idAlterar = 0;
            txtBusca.Clear();
            listarGridGeneros();
            tabGeneros.SelectedTab = tabBuscar;
        }

        private void btnRemoveGenero_Click(object sender, EventArgs e)
        {
            if (dgGeneros.CurrentRow == null)
            {
                MessageBox.Show("Selecione um gênero para excluir.");
                return;
            }

            int id = Convert.ToInt32(dgGeneros.CurrentRow.Cells["idgenero"].Value);
            DialogResult resp = MessageBox.Show("Tem certeza que deseja excluir este registro?",
                "Sim, excluir gênero", MessageBoxButtons.OKCancel);
            if (resp != DialogResult.OK)
            {
                MessageBox.Show("Exclusão cancelada.");
                return;
            }

            Connection conexao = new Connection();
            if (!conexao.deletaGenero(id))
            {
                MessageBox.Show(conexao.mensagem);
                return;
            }

            if (idAlterar == id)
            {
                idAlterar = 0;
                txtAlteraGenero.Clear();
            }
            MessageBox.Show("Gênero excluído com sucesso!");
            listarGridGeneros();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
