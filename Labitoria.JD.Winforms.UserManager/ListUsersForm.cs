using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labitoria.JD.Winforms.UserManager
{
    public partial class ListUsersForm : Form


    {
        public ListUsersForm()
        {

            InitializeComponent();
            UserRepository repository = new UserRepository();
            List<User> users = repository.GetAll();
            dataGridView1.DataSource = users;
        }


        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void ListUsersForm_Load(object sender, EventArgs e)
        {
            MessageBox.Show(

                "Welcome to my to User Manager",
                "Greetings",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddUserForm addUserForm = new AddUserForm();
            addUserForm.ShowDialog();
        }

    
        private void btnRefresh(object sender, EventArgs e)
        {

        }
    }
}
