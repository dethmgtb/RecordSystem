using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace RecordSystem
{
    public partial class record : Form
    {
        MySqlConnection conn = new MySqlConnection("Server=localhost;Database=guidance;Username=root;Password=1304");
        public record()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            addOffRecord aor = new addOffRecord();
            aor.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            addDocuRequest adr = new addDocuRequest();
            adr.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            groupBox1.Show();
            groupBox2.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            groupBox1.Show();
            groupBox2.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            groupBox1.Show();
            groupBox2.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            groupBox2.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            groupBox2.Show();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            groupBox2.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DialogResult res;
            res = MessageBox.Show("Are you sure you want to Logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Form1 frm = new Form1();
                this.Close();
                frm.Show();
                //Application.Exit();
                //Form1 f1 = new Form1();
                //f1.ShowDialog();
            }
            else
            {
                this.Show();

            }
        }

        private void label8_Click(object sender, EventArgs e)
        {
            DialogResult res;
            res = MessageBox.Show("Are you sure you want to Logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Form1 frm = new Form1();
                this.Close();
                frm.Show();
                //Application.Exit();
                //Form1 f1 = new Form1();
                //f1.ShowDialog();
            }
            else
            {
                this.Show();

            }
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            DialogResult res;
            res = MessageBox.Show("Are you sure you want to Logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Form1 frm = new Form1();
                this.Close();
                frm.Show();
                //Application.Exit();
                //Form1 f1 = new Form1();
                //f1.ShowDialog();
            }
            else
            {
                this.Show();

            }
        }

        private void record_Load(object sender, EventArgs e)
        {
            groupBox2.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            try
            {
                if (radioButton1.Checked == true)
                {
                    if (string.IsNullOrEmpty(textBox2.Text))
                    {
                        MessageBox.Show("Please input a Type of Offense");
                    }
                    else
                    {
                        string insert = "INSERT INTO offcat (offensetype) VALUES(@offtype)";
                        MySqlConnection connection = new MySqlConnection();
                        conn.Open();
                        using (MySqlCommand OpenQuery = new MySqlCommand(insert, conn))
                        {
                            OpenQuery.Parameters.AddWithValue("@offtype", textBox2.Text);
                            //MessageBox.Show("Offense Type Added to the Categoty.");
                        }
                    }
                    conn.Close();
                }
                else if (radioButton2.Checked == true)
                {
                    if (string.IsNullOrEmpty(textBox2.Text))
                    {
                        MessageBox.Show("Please input a Type of Document");
                    }
                    else
                    {
                        string insert = "INSERT INTO docucat (docutype) VALUES (@doctype)";
                        conn.Open();
                        using (MySqlCommand insertdata = new MySqlCommand(insert, conn))
                        {
                            insertdata.Parameters.AddWithValue("@doctype", textBox2.Text);
                            //MessageBox.Show("Document Type Added to the Categoty.");
                        }
                    }
                    conn.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                conn.Close();
            }
        }
    }
}
