using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication22
{
    public partial class CalcuGrade : Form
    {
        public CalcuGrade()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string Quiz1 = textBox1.Text;
            string Quiz2 = textBox2.Text;
            string Quiz3 = textBox3.Text;



            {
                int result1 = Convert.ToInt32(Quiz1);
                int result2 = Convert.ToInt32(Quiz2);
                int result3 = Convert.ToInt32(Quiz3);

                {
                    MessageBox.Show("These are your scores in Quizzes: \nQuiz1: " + result1 + "\nQuiz2: " + result2 + "\nQuiz3: " + result3, "Valid Input",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            int score1 = Convert.ToInt32(Quiz1);
            int score2 = Convert.ToInt32(Quiz2);
            int score3 = Convert.ToInt32(Quiz3);

            double average = (score1 + score2 + score3) / 3.0;

            if (average >= 90 && average <= 100)

            {
                MessageBox.Show("Average: " + average.ToString("F2") + "\nGrade: A " , "Avearge Score",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            else if (average >= 80 && average <= 89)
            {
                MessageBox.Show("Average: " + average.ToString("F2") + "\nGrade: B ", "Avearge Score",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (average >= 70 && average <= 79)
            {
                MessageBox.Show("Average: " + average.ToString("F2") + "\nGrade: C ", "Avearge Score",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (average >= 60 && average <= 69)
            {
                MessageBox.Show("Average: " + average.ToString("F2") + "\nGrade: D ", "Avearge Score",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Average: " + average.ToString("F2") + "\nGrade: F ", "Avearge Score",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        } 

        private void textBox1_TextChanged(object sender, EventArgs e) 
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Quiz1_Click(object sender, EventArgs e)
        {

        }

        private void Quiz2_Click(object sender, EventArgs e)
        {

        }

        private void Quiz3_Click(object sender, EventArgs e)
        {

        }

    }
}
