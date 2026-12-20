using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Game
{
    public partial class MainGame : Form
    {
        private readonly Game game;

        public MainGame(Game game, string leaderName)
        {
            InitializeComponent();
            this.game = game;
            promptLabel.Text = leaderName + ", сделайте бросок";
        }

        private void rollButton_Click(object sender, EventArgs e)
        {
            List<string> diceRoll = CastDice.Roll(game);
            ShowDiceRoll(diceRoll);
            ShowBetsResults();
            ShowPlayersForSymbols();
        }

        private void ShowDiceRoll(List<string> diceRoll)
        {
            StringBuilder result = new StringBuilder("Выпавшие масти:\n");
            foreach (string diceFace in diceRoll)
            {
                result.AppendLine(diceFace);
            }

            MessageBox.Show(result.ToString(), "Результат броска", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DisplayCards(diceRoll, dicePanel);
        }

        private static Image GetImageForSymbol(string symbol)
        {
            switch (symbol)
            {
                case Symbols.Crown:
                    return Properties.Resources.crown;
                case Symbols.Anchor:
                    return Properties.Resources.anchor;
                case Symbols.Diamonds:
                    return Properties.Resources.diamonds;
                case Symbols.Hearts:
                    return Properties.Resources.hearts;
                case Symbols.Spades:
                    return Properties.Resources.spades;
                case Symbols.Clubs:
                    return Properties.Resources.clubs;
                default:
                    return null;
            }
        }

        private void DisplayCards(List<string> castResult, Panel panel)
        {
            Control[] existingControls = new Control[panel.Controls.Count];
            panel.Controls.CopyTo(existingControls, 0);
            panel.Controls.Clear();
            foreach (Control control in existingControls)
            {
                control.Dispose();
            }

            for (int i = 0; i < castResult.Count; i++)
            {
                PictureBox pictureBox = new PictureBox
                {
                    Width = 71,
                    Height = 96,
                    Image = GetImageForSymbol(castResult[i]),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Location = new Point(i * 90, 0)
                };
                panel.Controls.Add(pictureBox);
            }
        }

        private void ShowBetsResults()
        {
            resultsListBox.Items.Clear();
            foreach (Player player in game.Players)
            {
                int matchesCount = CastDice.CountMatches(player, game);
                resultsListBox.Items.Add(string.Format("{0}, ваш результат: {1}", player.Name, matchesCount));
            }
        }

        private void ShowPlayersForSymbols()
        {
            Dictionary<string, Label> symbolToLabel = new Dictionary<string, Label>
            {
                { Symbols.Diamonds, diamondsPlayersLabel },
                { Symbols.Crown, crownPlayersLabel },
                { Symbols.Spades, spadesPlayersLabel },
                { Symbols.Hearts, heartsPlayersLabel },
                { Symbols.Clubs, clubsPlayersLabel },
                { Symbols.Anchor, anchorPlayersLabel }
            };

            foreach (Label label in symbolToLabel.Values)
            {
                label.Text = string.Empty;
            }

            foreach (Bet bet in game.Bets)
            {
                foreach (string symbol in bet.Symbols)
                {
                    Label label;
                    if (symbolToLabel.TryGetValue(symbol, out label))
                    {
                        label.Text += bet.Bettor.Name + "\n";
                    }
                }
            }
        }

        private void MainGame_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
