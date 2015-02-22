#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Windows.Forms;

namespace AB.UserLogin
{
    public partial class FormLogin : Form
    {
        object parent = null;

        public FormLogin(object sender)
        {
            InitializeComponent();

            this.parent = sender;
        }

        private void button_login_Click(object sender, EventArgs e)
        {
            ((ABUserLogin)parent).SetId(1);
            ((ABUserLogin)parent).SetUsername(textBox_username.Text);
            ((ABUserLogin)parent).SetDisplayname(textBox_username.Text);
            ((ABUserLogin)parent).SetLogUsername(textBox_username.Text);

            this.Close();
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
