using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
namespace MyTest
{
    public partial class MainForm : Form
    {
        int questionIndex = 0;
        int score = 0;

        string[] questions = {
            "Столиця України?",
            "Головна річка України?",
            "Перший президент незалежної України?"
        };

        string[,] answers = {
            { "Львів", "Київ", "Одеса" },
            { "Дніпро", "Дунай", "Дністер" },
            { "Леонід Кравчук", "Віктор Ющенко", "Петро Порошенко" }
        };

        int[] correctAnswers = { 1, 1, 1 };
        public MainForm()
        {
            InitializeComponent();
            LoadQuestion();
        }
        void LoadQuestion()
        {
            lblQuestion.Text = questions[questionIndex];

            radioButton1.Text = answers[questionIndex, 0];
            radioButton2.Text = answers[questionIndex, 1];
            radioButton3.Text = answers[questionIndex, 2];

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
        }

        private void BtnNext_Click(object sender, EventArgs e)
        {
            int selected = -1;

            if (radioButton1.Checked) selected = 0;
            if (radioButton2.Checked) selected = 1;
            if (radioButton3.Checked) selected = 2;

            if (selected == correctAnswers[questionIndex])
            {
                score++;
            }

            questionIndex++;

            if (questionIndex < questions.Length)
            {
                LoadQuestion();
            }
            else
            {
                MessageBox.Show($"Тест завершено! Ваш результат: {score} з {questions.Length}");
            }
        }
    }
}
