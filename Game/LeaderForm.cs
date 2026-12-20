using System;
using System.Windows.Forms;

namespace Game
{
    public partial class LeaderForm : Form
    {
        private readonly Game game;

        public LeaderForm(Game game)
        {
            InitializeComponent();
            this.game = game;
        }

        private void LeaderForm_Load(object sender, EventArgs e)
        {
            foreach (Player player in game.Players)
            {
                playersListBox.Items.Add(player.Name);
            }

            Leader.DefineLeader(game);
            leaderListBox.Items.Add(game.Leader.Name);
        }

        private void continueButton_Click(object sender, EventArgs e)
        {
            Hide();
            BetForm betForm = new BetForm(game);
            betForm.ShowDialog();
        }
    }
}
