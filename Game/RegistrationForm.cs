using System;
using System.Windows.Forms;

namespace Game
{
    public partial class RegistrationForm : Form
    {
        private readonly Game game;

        public RegistrationForm(Game game)
        {
            InitializeComponent();
            this.game = game;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            string playerName = nicknameTextBox.Text.Trim();
            if (playerName.Length == 0)
            {
                ShowError("Введите имя игрока.");
                return;
            }

            if (!Player.TryJoin(playerName, game.Players))
            {
                ShowError("Такой ник уже существует! Пожалуйста, выберите другой ник.");
                return;
            }

            nicknameTextBox.Clear();
            nicknameTextBox.Focus();
        }

        private void finishButton_Click(object sender, EventArgs e)
        {
            string playerName = nicknameTextBox.Text.Trim();
            if (playerName.Length > 0)
            {
                if (!Player.TryJoin(playerName, game.Players))
                {
                    ShowError("Такой ник уже существует! Пожалуйста, выберите другой ник.");
                    return;
                }

                nicknameTextBox.Clear();
            }

            if (game.Players.Count < 2)
            {
                ShowError("Для начала игры требуется как минимум два игрока.");
                return;
            }

            Hide();
            LeaderForm leaderForm = new LeaderForm(game);
            leaderForm.ShowDialog();
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
