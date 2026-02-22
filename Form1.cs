using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using tic_tac.Properties;

namespace tic_tac
{
    public partial class Form1 : Form
    {
        stGameStutus GameStutus;
      enum enPlayer { player1 , player2}
        enum enWinner { layer1, player2 , drow , gameInProgress}
        struct stGameStutus
        {
            public enWinner winner;
            public bool GameOver;
            public short PlayCount;
        }
        enPlayer playerTurn = enPlayer.player1;
        void EndGame()
        {
            winner.Text = "Game over";
            switch (GameStutus.winner)
            {
                case enWinner.layer1:
                    winner.Text = "player1";
                    break;
                case enWinner.player2:
                    winner.Text = "player2";
                    break;
                default:
                    winner.Text = "drow";
                    break;
            }
            MessageBox.Show("game over ", "game over", MessageBoxButtons.OK);
        }
        public bool CheckValue(Button b1 , Button b2, Button b3) {
            if (b1.Tag.ToString() != "?" &&
        b1.Tag.ToString() == b2.Tag.ToString() &&
        b2.Tag.ToString() == b3.Tag.ToString())

            {
                b1.BackColor = Color.GreenYellow;
                b2.BackColor = Color.GreenYellow;
                b3.BackColor = Color.GreenYellow;
                if (b1.Tag.ToString() == "x")
                {
                    GameStutus.winner = enWinner.layer1;
                    GameStutus.GameOver = true;
                    EndGame();
                    return true;
                }
                else
                {
                    GameStutus.winner = enWinner.player2;
                    GameStutus.GameOver = true;
                    EndGame();
                    return true;
                }
            }
            GameStutus.GameOver = false;
            return false;

        }
        public void CheckWinner()
        {
            if (CheckValue(button1, button2, button3)) return;
            if (CheckValue(button4, button5, button6)) return;
            if (CheckValue(button7, button8, button9)) return;
            if (CheckValue(button1, button5, button9)) return;
            if (CheckValue(button3, button5, button7)) return;

        }

        public void ChangeImage(Button btn)
        {
            if (btn.Tag.ToString()=="?")
            {
                switch (playerTurn)
                {
                    case enPlayer.player1:
                        btn.Image = Resources.X;
                        playerTurn = enPlayer.player2;
                        turn.Text = "player2";
                        GameStutus.PlayCount++;
                        btn.Tag = "x";
                        CheckWinner();
                        break;
                    case enPlayer.player2:
                        btn.Image = Resources.O;
                        playerTurn = enPlayer.player1;
                        turn.Text = "player1";
                        GameStutus.PlayCount++;
                        btn.Tag = "o";
                        CheckWinner();
                        break;


                }
               
            }
            else
            {
                MessageBox.Show("wrong choice", "wrong choice", MessageBoxButtons.OK);
            }
            if (GameStutus.PlayCount == 9)
            {
                GameStutus.GameOver = true;
                GameStutus.winner = enWinner.drow;
                EndGame();
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ChangeImage(button1);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChangeImage(button2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ChangeImage(button3);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ChangeImage(button4);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ChangeImage(button5);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            ChangeImage(button7);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ChangeImage(button6);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            ChangeImage(button8);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ChangeImage(button9);
        }
    }
}
