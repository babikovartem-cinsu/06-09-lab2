using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _06_09_lab2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int click_cake_count = 0;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void RedBack_Click(object sender, RoutedEventArgs e)
        {
            Brush bred = Brushes.Red;
            Background = bred;
            click_cake_count = 1;
        }
        private void GreenBack_Click(object sender, RoutedEventArgs e)
        {
            Brush bgreen = Brushes.Green;
            Background = bgreen;
            click_cake_count = 2;
        }
        private void WhiteBack_Click(object sender, RoutedEventArgs e)
        {
            Brush bwhite= Brushes.White;
            Background = bwhite;
            click_cake_count = 0;
        }

        private void AuthorDox_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Автор задокшен!\nЕго имя: БАБИКОВ АРТЁМ");
        }
        private void CloseAll_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Party_Click(object sender, RoutedEventArgs e)
        {
            Brush bred = Brushes.Red;
            Brush bgreen = Brushes.Green;
            Brush bwhite = Brushes.White;
            click_cake_count++;
            if (click_cake_count == 1) Background = bred;
            if (click_cake_count == 2) Background = bgreen;
            if (click_cake_count == 3) { click_cake_count = 0; Background = bwhite; }
        }
        private void M_colors(object sender, RoutedEventArgs e)
        {
            TextBlock m_col = new TextBlock();
            m_col.Text = "Изменить цвет заднего фона";
            status.Content = m_col;
        }
        private void M_dox(object sender, RoutedEventArgs e)
        {
            TextBlock m_dox = new TextBlock();
            m_dox.Text = "Задоксить автора";
            status.Content = m_dox;
        }
        private void M_close(object sender, RoutedEventArgs e)
        {
            TextBlock m_close = new TextBlock();
            m_close.Text = "Alt+F4";
            status.Content = m_close;
        }
    }
}
