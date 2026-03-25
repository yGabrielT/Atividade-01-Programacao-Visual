using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Atividade01
{
    public partial class Atividade01 : Form
    {
        public Atividade01()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSaudacao_Click(object sender, EventArgs e)
        {
            // Pegar o nome do usuário
            string nomeTxt = txtNome.Text;

			// Exibir messagebox com a variável com nome
			MessageBox.Show("Bem vindo " + nomeTxt + "!");
        }
    }
}
