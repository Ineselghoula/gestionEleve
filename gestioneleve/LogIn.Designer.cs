namespace gestioneleve
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            connecter = new Button();
            creer_compte = new Button();
            lblMessage = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Variable Display", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(326, 35);
            label1.Name = "label1";
            label1.Size = new Size(125, 46);
            label1.TabIndex = 0;
            label1.Text = "Log In ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(48, 125);
            label2.Name = "label2";
            label2.Size = new Size(125, 20);
            label2.TabIndex = 1;
            label2.Text = "Nom et Prénom:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(48, 248);
            label3.Name = "label3";
            label3.Size = new Size(106, 20);
            label3.TabIndex = 2;
            label3.Text = "Mot de passe:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(219, 122);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(196, 27);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(219, 245);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(196, 27);
            textBox2.TabIndex = 4;
            // 
            // connecter
            // 
            connecter.BackColor = Color.DeepSkyBlue;
            connecter.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            connecter.ForeColor = SystemColors.ActiveCaptionText;
            connecter.Location = new Point(532, 155);
            connecter.Name = "connecter";
            connecter.Size = new Size(165, 81);
            connecter.TabIndex = 5;
            connecter.Text = "Connecter";
            connecter.UseVisualStyleBackColor = false;
            connecter.Click += f_Click;
            // 
            // creer_compte
            // 
            creer_compte.BackColor = Color.DeepSkyBlue;
            creer_compte.Font = new Font("Segoe UI Historic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            creer_compte.ForeColor = SystemColors.ActiveCaptionText;
            creer_compte.Location = new Point(326, 338);
            creer_compte.Name = "creer_compte";
            creer_compte.Size = new Size(165, 81);
            creer_compte.TabIndex = 6;
            creer_compte.Text = "Créer Compte";
            creer_compte.UseVisualStyleBackColor = false;
            creer_compte.Click += creer_compte_Click;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.BackColor = Color.Transparent;
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(326, 289);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(277, 20);
            lblMessage.TabIndex = 7;
            lblMessage.Text = "                                                                   ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(lblMessage);
            Controls.Add(creer_compte);
            Controls.Add(connecter);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button connecter;
        private Button creer_compte;
        private Label lblMessage;
    }
}
