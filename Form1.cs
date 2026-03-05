using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Check_List
{
    public partial class Form1 : Form
    {
        List<string> atividades = new List<string>();
        string novaAtividade = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkedListBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            // Verifica se o textbox tem algo escrito
            if (!string.IsNullOrWhiteSpace(txtNome.Text))
            {
                checkedListBox1.Items.Add(txtNome.Text);
                txtNome.Clear();
                txtNome.Focus();
            }
            else
            {
                MessageBox.Show("Digite uma atividade.");
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            // Limpa toda a lista
            if (checkedListBox1.Items.Count > 0)
            {
                checkedListBox1.Items.Clear();
            }
            else
            {
                MessageBox.Show("A lista já está vazia.");
            }
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            // Remove o item selecionado
            if (checkedListBox1.SelectedIndex != -1)
            {
                checkedListBox1.Items.RemoveAt(checkedListBox1.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Selecione um item para remover.");
            }
        }
    }
}
