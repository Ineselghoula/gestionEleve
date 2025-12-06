using Microsoft.Data.SqlClient;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace gestioneleve
{
    public partial class Form1 : Form
    {
        // Chaîne de connexion CORRECTE
        SqlConnection conn = new SqlConnection(
            @"Data Source=DESKTOP-1\SQLEXPRESS;Initial Catalog=gestioneleve;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();
        }

        private void f_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Veuillez remplir tous les champs.";
                return;
            }

            try
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Utilisateurs WHERE username=@nom AND password=@pass";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nom", username);
                cmd.Parameters.AddWithValue("@pass", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 1)
                {
                    MessageBox.Show("Connexion réussie ! La base fonctionne.",
                        "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblMessage.Text = "Nom ou mot de passe incorrect.";
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Erreur SQL : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void creer_compte_Click(object sender, EventArgs e)
        {
            // Crée une instance du formulaire RegisterForm
            register registerForm = new register();

            // Affiche le formulaire RegisterForm
            registerForm.ShowDialog();
        }
    }
}
