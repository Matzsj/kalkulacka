using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Data;

namespace kalkulacka
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            
            if (button.Content.ToString() == "1")
            {
                Display.Text += "1";
            }
            else if (button.Content.ToString() == "2")
            {
                Display.Text += "2";
            }
            else if (button.Content.ToString() == "3")
            {
                Display.Text += "3";
            }
            else if (button.Content.ToString() == "+")
            {
                Display.Text += "+";
            }
            else if (button.Content.ToString() == "4")
            {
                Display.Text += "4";
            }
            else if (button.Content.ToString() == "5")
            {
                Display.Text += "5";
            }
            else if (button.Content.ToString() == "6")
            {
                Display.Text += "6";
            }
            else if (button.Content.ToString() == "-")
            {
                Display.Text += "-";
            }
            else if (button.Content.ToString() == "7")
            {
                Display.Text += "7";
            }
            else if (button.Content.ToString() == "8")
            {
                Display.Text += "8";
            }
            else if (button.Content.ToString() == "9")
            {
                Display.Text += "9";
            }
            else if (button.Content.ToString() == "0")
            {
                Display.Text += "0";
            }
            else if (button.Content.ToString() == "=")
            {
                Calculate(sender, e);
            }
            else if (button.Content.ToString() == "/")
            {
                Display.Text += "/";
            }
            else if (button.Content.ToString() == "*")
            {
                Display.Text += "*";
            }
            else if (button.Content.ToString() == "%")
            {
                Display.Text += "%";
            }
            else if (button.Content.ToString() == "C")
            {
                Display.Text = "";
            }
            else if (button.Content.ToString() == "CE")
            {
                Display.Text = "";
            }
            else if (button.Content.ToString() == ".")
            {
                Display.Text += ".";
            }
            else if (button.Content.ToString() == "DEL")
            {
                if (Display.Text.Length > 0)
                {
                    Display.Text = Display.Text.Substring(0, Display.Text.Length - 1);
                }
            }
            else if (button.Content.ToString() == "1/x")
            {
                try
                {
                    if (!string.IsNullOrEmpty(Display.Text))
                    {
                        double value = double.Parse(Display.Text);
                        if (value != 0)
                        {
                            Display.Text = (1 / value).ToString();
                        }
                        else
                        {
                            Display.Text = "Error";
                        }
                    }
                }
                catch
                {
                    Display.Text = "Error";
                }
            }
            else if (button.Content.ToString() == "x2")
            {
                try
                {
                    if (!string.IsNullOrEmpty(Display.Text))
                    {
                        double value = double.Parse(Display.Text);
                        Display.Text = (value * value).ToString();
                    }
                }
                catch
                {
                    Display.Text = "Error";
                }
            }
            else if (button.Content.ToString() == "√x")
            {
                try
                {
                    if (!string.IsNullOrEmpty(Display.Text))
                    {
                        double value = double.Parse(Display.Text);
                        if (value >= 0)
                        {
                            Display.Text = Math.Sqrt(value).ToString();
                        }
                        else
                        {
                            Display.Text = "Error";
                        }
                    }
                }
                catch
                {
                    Display.Text = "Error";
                }
            }
            else if (button.Content.ToString() == "+/-")
            {
                try
                {
                    if (!string.IsNullOrEmpty(Display.Text))
                    {
                        double value = double.Parse(Display.Text);
                        Display.Text = (-value).ToString();
                    }
                }
                catch
                {
                    Display.Text = "Error";
                }
            }
        }
        
        private void Calculate(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = new DataTable().Compute(Display.Text, null);
                Display.Text = result.ToString();
            }
            catch
            {
                Display.Text = "Error";
            }
        }
    }
}