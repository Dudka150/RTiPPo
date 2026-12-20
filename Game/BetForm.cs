using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Game
{
    public partial class BetForm : Form
    {
        private readonly Game game;
        private int currentPlayerIndex;

        public BetForm(Game game)
        {
            InitializeComponent();
            this.game = game;
            UpdatePlayerLabel();
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            List<string> symbols = GetSelectedSymbols();
            if (symbols.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одну масть.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Bet bet = new Bet(game.Players[currentPlayerIndex], symbols);
            bet.Place(game);
            ResetCheckBoxes();

            currentPlayerIndex++;
            if (currentPlayerIndex >= game.Players.Count)
            {
                ShowPlacedBets();
                Hide();
                MainGame mainGameForm = new MainGame(game, game.Leader.Name);
                mainGameForm.Show();
                return;
            }

            UpdatePlayerLabel();
        }

        private List<string> GetSelectedSymbols()
        {
            List<string> symbols = new List<string>();
            if (crownCheckBox.Checked)
            {
                symbols.Add(Symbols.Crown);
            }
            if (anchorCheckBox.Checked)
            {
                symbols.Add(Symbols.Anchor);
            }
            if (diamondsCheckBox.Checked)
            {
                symbols.Add(Symbols.Diamonds);
            }
            if (heartsCheckBox.Checked)
            {
                symbols.Add(Symbols.Hearts);
            }
            if (spadesCheckBox.Checked)
            {
                symbols.Add(Symbols.Spades);
            }
            if (clubsCheckBox.Checked)
            {
                symbols.Add(Symbols.Clubs);
            }
            return symbols;
        }

        private void ShowPlacedBets()
        {
            StringBuilder message = new StringBuilder("Ставки игроков:\n");
            foreach (Bet currentBet in game.Bets)
            {
                message.AppendFormat("{0}: {1}\n", currentBet.Bettor.Name, string.Join(", ", currentBet.Symbols));
            }

            MessageBox.Show(message.ToString(), "Информация о ставках", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdatePlayerLabel()
        {
            while (currentPlayerIndex < game.Players.Count && IsLeader(game.Players[currentPlayerIndex].Name))
            {
                currentPlayerIndex++;
            }

            if (currentPlayerIndex < game.Players.Count)
            {
                playerNameLabel.Text = "Ход игрока: " + game.Players[currentPlayerIndex].Name;
            }
        }

        private bool IsLeader(string playerName)
        {
            return game.Leader != null && playerName == game.Leader.Name;
        }

        private void ResetCheckBoxes()
        {
            crownCheckBox.Checked = false;
            anchorCheckBox.Checked = false;
            diamondsCheckBox.Checked = false;
            heartsCheckBox.Checked = false;
            spadesCheckBox.Checked = false;
            clubsCheckBox.Checked = false;
        }
    }
}
