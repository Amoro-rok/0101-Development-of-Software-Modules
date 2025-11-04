using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace VeryHardCalc
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        double mem = 0;

        private bool FindCharacter(char sym, string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (sym == text[i]) return true;
            }
            return false;
        }

        public static Int32 Factorial(int number)
        {
            if (number < 0) { return 0; }
            if (number == 0 || number == 1)
            {
                return 1;
            }
            else
            {
                return number * Factorial(number - 1);
            }
        }

        public static Int32 DoubleFactorial(int number)
        {
            if (number < 0) { return 0; }
            if (number == 0 || number == 1)
            {
                return 1;
            }
            else
            {
                return number * DoubleFactorial(number - 2);
            }
        }

        private void numButton_click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            if (InputText.Text.StartsWith("E") || InputText.Text == "0")
            {
                InputText.Text = "";
            }

            InputText.Text += clickedButton.Content.ToString();
        }

        private void dltButton_click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            if (InputText.Text.StartsWith("Error")) InputText.Text = "0";


            switch (clickedButton.Content)
            {
                case "C":
                    HistoryText.Text = "";
                    InputText.Text = "0";
                    break;
                case "⌫":
                    InputText.Text = InputText.Text.Substring(0, InputText.Text.Length - 1);
                    if (InputText.Text == "-" || InputText.Text == "-0") InputText.Text = string.Empty;
                    if (InputText.Text.Equals(string.Empty)) InputText.Text = "0";
                    break;
            }
        }

        private void perButton_Click(object sender, RoutedEventArgs e)
        {
            if (InputText.Text.StartsWith("Error")) InputText.Text = "0";

            if (!FindCharacter(',', InputText.Text))
            {
                if (InputText.Text.Length > 0)
                {
                    InputText.Text += (sender as Button).Content.ToString();
                }
            }
        }

        private void operButton_click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            if (InputText.Text.StartsWith("Error")) InputText.Text = "0";
            if (InputText.Text.EndsWith(",")) InputText.Text += "0";

            foreach (char c in "+-×/^")
            {
                if (FindCharacter(c, HistoryText.Text)) eqlButton_Click(sender, e);
            }

            HistoryText.Text = InputText.Text + " " + (sender as Button).Content.ToString();
            InputText.Text = "0";
        }

        private void Invert(object sender, RoutedEventArgs e)
        {
            if (InputText.Text.StartsWith("Error")) InputText.Text = "0";
            if (InputText.Text.EndsWith(",")) InputText.Text += "0";

            InputText.Text = (Convert.ToDouble(InputText.Text) * -1).ToString();
        }

        private void EngCalc_Button(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            if (InputText.Text.StartsWith("Error")) InputText.Text = "0";
            if (InputText.Text.EndsWith(",")) InputText.Text += "0";


            switch (clickedButton.Tag)
            {
                case "SinTag":
                    InputText.Text = Math.Sin(Convert.ToDouble(InputText.Text)).ToString();
                    break;
                case "CosTag":
                    InputText.Text = Math.Cos(Convert.ToDouble(InputText.Text)).ToString();
                    break;
                case "TanTag":
                    InputText.Text = Math.Tan(Convert.ToDouble(InputText.Text)).ToString();
                    break;
                case "LogTag":
                    InputText.Text = Math.Log(Convert.ToDouble(InputText.Text)).ToString();
                    break;
                case "ExpTag":
                    InputText.Text = Math.Exp(Convert.ToDouble(InputText.Text)).ToString();
                    break;
                case "FacTag":
                    InputText.Text = Factorial(Convert.ToInt32(InputText.Text)).ToString();
                    break;
                case "DFacTag":
                    InputText.Text = DoubleFactorial(Convert.ToInt32(InputText.Text)).ToString();
                    break;
                case "SqrtTag":
                    InputText.Text = Math.Sqrt(Convert.ToInt32(InputText.Text)).ToString();
                    break;
            }
        }

        private void eqlButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            if (InputText.Text.StartsWith("Error")) InputText.Text = "0";
            if (InputText.Text.EndsWith(",")) InputText.Text += "0";

            HistoryText.Text += " " + InputText.Text;
            string[] operation = HistoryText.Text.Split();

            switch (operation[1])
            {
                case "+":
                    InputText.Text = (Convert.ToDouble(operation[0]) + Convert.ToDouble(operation[2])).ToString();
                    HistoryText.Text = "";
                    break;
                case "-":
                    InputText.Text = (Convert.ToDouble(operation[0]) - Convert.ToDouble(operation[2])).ToString();
                    HistoryText.Text = "";
                    break;
                case "×":
                    InputText.Text = (Convert.ToDouble(operation[0]) * Convert.ToDouble(operation[2])).ToString();
                    HistoryText.Text = "";
                    break;
                case "/":
                    if (operation[2] == "0")
                    {
                        InputText.Text = "Error. Division by zero";
                        return;
                    }
                    InputText.Text = (Convert.ToDouble(operation[0]) / Convert.ToDouble(operation[2])).ToString();
                    HistoryText.Text = "";
                    break;
                case "^":
                    InputText.Text = Math.Pow(Convert.ToDouble(operation[0]), Convert.ToDouble(operation[2])).ToString();
                    HistoryText.Text = "";
                    break;
                default:
                    break;
            }
        }

        private void memButton_click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            switch (clickedButton.Content)
            {
                case "MC":
                    mem = 0;
                    break;

                case "MR":
                    InputText.Text = mem.ToString();
                    break;

                case "MS":
                    mem = Convert.ToDouble(InputText.Text);
                    break;

                case "M+":
                    mem += Convert.ToDouble(InputText.Text);
                    break;

                case "M-":
                    mem -= Convert.ToDouble(InputText.Text);
                    break;
            }
        }
    }
}
