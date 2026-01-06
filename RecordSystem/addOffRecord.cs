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
    public partial class addOffRecord : Form
    {
        public addOffRecord()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tb_lname.Clear();
            tb_fname.Clear();
            tb_mname.Clear();
            tb_id.Clear();
            tb_year.Clear();
            tb_section.Clear();
            tb_details.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
