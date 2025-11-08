using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HelpFastDesktop
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            try
            {
                string caminhoLogo = Path.Combine(Application.StartupPath, "Images", "logo.png");

                if (File.Exists(caminhoLogo))
                {
                    logoPictureBox.Image = Image.FromFile(caminhoLogo);
                }
                else
                {
                    MessageBox.Show($"Imagem não encontrada!\n{caminhoLogo}",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar logo: " + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (usuario == "admin" && senha == "1234")
            {
                FormChamados chamados = new FormChamados();
                chamados.Show(); // Abre a tela de chamados

                this.Hide(); // Oculta o FormLogin
            }
            else
            {
                lblErro.Text = "Usuário ou senha incorretos!";
            }
        }
    }
}
