using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace gestioneleve
{
    public partial class register : Form
    {
        SqlConnection conn = new SqlConnection(
           @"Data Source=DESKTOP-1\SQLEXPRESS;Initial Catalog=gestioneleve;Integrated Security=True");
        public register()
        {
            InitializeComponent();
            comboBox1.Items.Add("Directeur");
            comboBox1.Items.Add("Admin");
            comboBox1.SelectedIndex = 0; // valeur par défaut
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void register_Load(object sender, EventArgs e)
        {

        }

        private void creer_compte_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string? role = comboBox1.SelectedItem as string;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                lblMessage.Text = "Veuillez remplir tous les champs.";
                return;
            }

            try
            {
                conn.Open();

                    // Insérer le nouvel utilisateur
                    string insertQuery = "INSERT INTO utilisateurs (username, password, role) VALUES (@username, @password, @role)";
                    SqlCommand cmd = new SqlCommand(insertQuery, conn);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@role", role);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Compte créé avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    textBox1.Text = "";
                    textBox2.Text = "";
                    comboBox1.SelectedIndex = 0;
                    lblMessage.Text = "";
                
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
    }
}

