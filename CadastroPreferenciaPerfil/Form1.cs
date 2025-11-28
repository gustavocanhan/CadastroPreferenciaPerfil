namespace CadastroPreferenciaPerfil
{
    public partial class Frm_TelaInicial : Form
    {
        public Frm_TelaInicial()
        {
            InitializeComponent();
            CarregarPerfil();
        }

        private void CarregarPerfil()
        {
            Cmb_Perfil.Items.Add("Administrador");
            Cmb_Perfil.Items.Add("Usuário");
            Cmb_Perfil.Items.Add("Convidado");
            Cmb_Perfil.SelectedIndex = -1;
        }

        private bool VerificarNomeVazio()
        {
            string nome = Txt_Nome.Text.Trim();
            return string.IsNullOrEmpty(nome);
        }

        private List<string> Preferencias()
        {
            List<string> preferencias = new();

            if (Chk_Email.Checked)
            {
                preferencias.Add("E-mail");
            }

            if (Chk_SMS.Checked)
            {
                preferencias.Add("SMS");
            }

            if (Chk_WhatsApp.Checked)
            {
                preferencias.Add("WhatsApp");
            }

            return preferencias;
        }

        private void Btn_Adicionar_Click(object sender, EventArgs e)
        {
            bool verificaNome = VerificarNomeVazio();

            if (verificaNome)
            {
                Lbl_Status.Text = "Digite um nome";
                Txt_Nome.Focus();
                return;
            }

            string nome = Txt_Nome.Text.Trim();

            if(Cmb_Perfil.SelectedItem == null)
            {
                Lbl_Status.Text = "Selecione um perfil";
                Cmb_Perfil.Focus();
                return;
            }

            string perfilSelecionado = Cmb_Perfil.SelectedItem.ToString();

            List<string> preferencias = Preferencias();

            if(preferencias.Count == 0)
            {
                Lbl_Status.Text = "Selecione uma preferência";
                return;
            }

            string linha = $"{nome} | Perfil: {perfilSelecionado} | Preferências: {string.Join(", ", preferencias)}";

            Lst_Usuarios.Items.Add(linha);

            LimparTudo();
        }

        private void Btn_Limpar_Click(object sender, EventArgs e)
        {
            LimparTudo();
            Lst_Usuarios.Items.Clear();
        }

        private void LimparTudo()
        {
            Txt_Nome.Text = "";
            Cmb_Perfil.SelectedIndex = -1;
            Chk_Email.Checked = false;
            Chk_SMS.Checked = false;
            Chk_WhatsApp.Checked = false;
            Lbl_Status.Text = "";
            Txt_Nome.Focus();
        }
    }
}
