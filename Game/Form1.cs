using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Game
{
    public partial class Form1 : Form
    {
        private readonly Game game;

        public Form1()
        {
            InitializeComponent();
            game = new Game(new List<Player>());
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            Hide();
            RegistrationForm registrationForm = new RegistrationForm(game);
            registrationForm.ShowDialog();
        }
    }
}
