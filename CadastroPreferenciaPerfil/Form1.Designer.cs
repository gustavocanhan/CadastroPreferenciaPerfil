namespace CadastroPreferenciaPerfil
{
    partial class Frm_TelaInicial
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Lbl_Cadastrar = new Label();
            Lbl_Nome = new Label();
            Txt_Nome = new TextBox();
            Lbl_Perfil = new Label();
            Cmb_Perfil = new ComboBox();
            Lbl_Preferencias = new Label();
            Chk_Email = new CheckBox();
            Chk_SMS = new CheckBox();
            Chk_WhatsApp = new CheckBox();
            Btn_Adicionar = new Button();
            Btn_Limpar = new Button();
            Lbl_Status = new Label();
            Lst_Usuarios = new ListBox();
            SuspendLayout();
            // 
            // Lbl_Cadastrar
            // 
            Lbl_Cadastrar.AutoSize = true;
            Lbl_Cadastrar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Cadastrar.ForeColor = SystemColors.MenuHighlight;
            Lbl_Cadastrar.Location = new Point(53, 19);
            Lbl_Cadastrar.Name = "Lbl_Cadastrar";
            Lbl_Cadastrar.Size = new Size(105, 30);
            Lbl_Cadastrar.TabIndex = 0;
            Lbl_Cadastrar.Text = "Cadastrar";
            // 
            // Lbl_Nome
            // 
            Lbl_Nome.AutoSize = true;
            Lbl_Nome.Location = new Point(12, 58);
            Lbl_Nome.Name = "Lbl_Nome";
            Lbl_Nome.Size = new Size(43, 15);
            Lbl_Nome.TabIndex = 1;
            Lbl_Nome.Text = "Nome:";
            // 
            // Txt_Nome
            // 
            Txt_Nome.Location = new Point(9, 76);
            Txt_Nome.Name = "Txt_Nome";
            Txt_Nome.Size = new Size(193, 23);
            Txt_Nome.TabIndex = 2;
            // 
            // Lbl_Perfil
            // 
            Lbl_Perfil.AutoSize = true;
            Lbl_Perfil.Location = new Point(12, 113);
            Lbl_Perfil.Name = "Lbl_Perfil";
            Lbl_Perfil.Size = new Size(37, 15);
            Lbl_Perfil.TabIndex = 3;
            Lbl_Perfil.Text = "Perfil:";
            // 
            // Cmb_Perfil
            // 
            Cmb_Perfil.FormattingEnabled = true;
            Cmb_Perfil.Location = new Point(12, 131);
            Cmb_Perfil.Name = "Cmb_Perfil";
            Cmb_Perfil.Size = new Size(193, 23);
            Cmb_Perfil.TabIndex = 4;
            // 
            // Lbl_Preferencias
            // 
            Lbl_Preferencias.AutoSize = true;
            Lbl_Preferencias.Location = new Point(11, 169);
            Lbl_Preferencias.Name = "Lbl_Preferencias";
            Lbl_Preferencias.Size = new Size(74, 15);
            Lbl_Preferencias.TabIndex = 5;
            Lbl_Preferencias.Text = "Preferências:";
            // 
            // Chk_Email
            // 
            Chk_Email.AutoSize = true;
            Chk_Email.Location = new Point(12, 192);
            Chk_Email.Name = "Chk_Email";
            Chk_Email.Size = new Size(60, 19);
            Chk_Email.TabIndex = 6;
            Chk_Email.Text = "E-mail";
            Chk_Email.UseVisualStyleBackColor = true;
            // 
            // Chk_SMS
            // 
            Chk_SMS.AutoSize = true;
            Chk_SMS.Location = new Point(12, 217);
            Chk_SMS.Name = "Chk_SMS";
            Chk_SMS.Size = new Size(49, 19);
            Chk_SMS.TabIndex = 7;
            Chk_SMS.Text = "SMS";
            Chk_SMS.UseVisualStyleBackColor = true;
            // 
            // Chk_WhatsApp
            // 
            Chk_WhatsApp.AutoSize = true;
            Chk_WhatsApp.Location = new Point(12, 242);
            Chk_WhatsApp.Name = "Chk_WhatsApp";
            Chk_WhatsApp.Size = new Size(81, 19);
            Chk_WhatsApp.TabIndex = 8;
            Chk_WhatsApp.Text = "WhatsApp";
            Chk_WhatsApp.UseVisualStyleBackColor = true;
            // 
            // Btn_Adicionar
            // 
            Btn_Adicionar.Location = new Point(12, 283);
            Btn_Adicionar.Name = "Btn_Adicionar";
            Btn_Adicionar.Size = new Size(75, 23);
            Btn_Adicionar.TabIndex = 9;
            Btn_Adicionar.Text = "Adicionar";
            Btn_Adicionar.UseVisualStyleBackColor = true;
            Btn_Adicionar.Click += Btn_Adicionar_Click;
            // 
            // Btn_Limpar
            // 
            Btn_Limpar.Location = new Point(110, 283);
            Btn_Limpar.Name = "Btn_Limpar";
            Btn_Limpar.Size = new Size(95, 23);
            Btn_Limpar.TabIndex = 10;
            Btn_Limpar.Text = "Limpar Tudo";
            Btn_Limpar.UseVisualStyleBackColor = true;
            Btn_Limpar.Click += Btn_Limpar_Click;
            // 
            // Lbl_Status
            // 
            Lbl_Status.AutoSize = true;
            Lbl_Status.Location = new Point(33, 332);
            Lbl_Status.Name = "Lbl_Status";
            Lbl_Status.Size = new Size(0, 15);
            Lbl_Status.TabIndex = 11;
            // 
            // Lst_Usuarios
            // 
            Lst_Usuarios.FormattingEnabled = true;
            Lst_Usuarios.Location = new Point(250, 19);
            Lst_Usuarios.Name = "Lst_Usuarios";
            Lst_Usuarios.Size = new Size(410, 334);
            Lst_Usuarios.TabIndex = 12;
            // 
            // Frm_TelaInicial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(672, 381);
            Controls.Add(Lst_Usuarios);
            Controls.Add(Lbl_Status);
            Controls.Add(Btn_Limpar);
            Controls.Add(Btn_Adicionar);
            Controls.Add(Chk_WhatsApp);
            Controls.Add(Chk_SMS);
            Controls.Add(Chk_Email);
            Controls.Add(Lbl_Preferencias);
            Controls.Add(Cmb_Perfil);
            Controls.Add(Lbl_Perfil);
            Controls.Add(Txt_Nome);
            Controls.Add(Lbl_Nome);
            Controls.Add(Lbl_Cadastrar);
            MinimizeBox = false;
            Name = "Frm_TelaInicial";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cadastro de Usuários com Preferência e Perfil";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lbl_Cadastrar;
        private Label Lbl_Nome;
        private TextBox Txt_Nome;
        private Label Lbl_Perfil;
        private ComboBox Cmb_Perfil;
        private Label Lbl_Preferencias;
        private CheckBox Chk_Email;
        private CheckBox Chk_SMS;
        private CheckBox Chk_WhatsApp;
        private Button Btn_Adicionar;
        private Button Btn_Limpar;
        private Label Lbl_Status;
        private ListBox Lst_Usuarios;
    }
}
