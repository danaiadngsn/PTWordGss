using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace PTWordGss
{
    public partial class Form1 : Form
    {
        private readonly string wordToGuess = "windows";
        private StringBuilder displayWord;
        private readonly HashSet<string> tried = new HashSet<string>();

        public Form1()
        {
            InitializeComponent();

            this.AcceptButton = button1;

            button1.Click += button1_Click;

            InitializeGame();
        }

        private void InitializeGame()
        {
            tried.Clear();

            displayWord = new StringBuilder(wordToGuess.Length);
            displayWord.Append(wordToGuess[0]);
            for (int i = 1; i < wordToGuess.Length - 1; i++)
                displayWord.Append('?');
            displayWord.Append(wordToGuess[wordToGuess.Length - 1]);

            label1.Text = displayWord.ToString(); 
            label2.Text = "Start guessing!";
            listBox1.Items.Clear();
            button1.Enabled = true;

            textBox1.Clear();
            textBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string guessText = textBox1.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(guessText))
            {
                label2.Text = "Please enter a guess.";
                return;
            }


            if (guessText.Length > 1)
            {
                if (guessText == wordToGuess)
                {
                    displayWord = new StringBuilder(wordToGuess);
                    label1.Text = displayWord.ToString();
                    label2.Text = $"Congratulations! You guessed the word correctly";
                    button1.Enabled = false;
                }
                else
                {
                    if (!tried.Contains(guessText))
                    {
                        tried.Add(guessText);
                        listBox1.Items.Add($"{guessText} ❌ ");
                        label2.Text = "Wrong Guess!";
                    }
                    else
                    {
                        label2.Text = $"Already tried the word '{guessText}'.";
                    }
                }

                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            char guessed = guessText[0];

            if (tried.Contains(guessed.ToString()))
            {
                label2.Text = $"Already tried '{guessed}'.";
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            tried.Add(guessed.ToString());
            bool found = false;

            for (int i = 1; i < wordToGuess.Length - 1; i++)
            {
                if (wordToGuess[i] == guessed)
                {
                    displayWord[i] = guessed;
                    found = true;
                }
            }

            if (found)
            {
                label1.Text = displayWord.ToString();
                label2.Text = "Good guess!";
                listBox1.Items.Add($"{guessed} ✅");

                if (displayWord.ToString() == wordToGuess)
                {
                    label2.Text = $"Congratulations! You guessed the word correctly";
                    button1.Enabled = false;
                }
            }
            else
            {
                listBox1.Items.Add($"{guessed} ❌");
                label2.Text = "Wrong guess!";
            }

            textBox1.Clear();
            textBox1.Focus();
        }
    }
}
