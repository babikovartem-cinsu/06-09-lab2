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
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace _06_09_lab2
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        private string user_mode = "Brush";
        public Window1()
        {
            InitializeComponent();
        }

        private void size_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            Main_brush.Height = e.NewValue;
            Main_brush.Width = e.NewValue;
        }

        private void colours_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (user_mode == "Brush")
            {
                if ((((ComboBox)sender).SelectedValue as ComboBoxItem).Content.ToString() == "Красный")
                {
                    Main_brush.Color = Colors.Red;
                }
                if ((((ComboBox)sender).SelectedValue as ComboBoxItem).Content.ToString() == "Зелёный")
                {
                    Main_brush.Color = Colors.Green;
                }
                if ((((ComboBox)sender).SelectedValue as ComboBoxItem).Content.ToString() == "Чёрный")
                {
                    Main_brush.Color = Colors.Black;
                }
            }
        }
        private void Brush_choose(object sender, RoutedEventArgs e)
        {
            user_mode = "Brush";
            canvas.EditingMode = InkCanvasEditingMode.Ink;
        }

        private void Eraser_choose(object sender, RoutedEventArgs e)
        {
            user_mode = "Eraser";
            canvas.EditingMode = InkCanvasEditingMode.EraseByPoint;

        }

        private void Delete_choose(object sender, RoutedEventArgs e)
        {
            user_mode = "Deleting";
            canvas.EditingMode = InkCanvasEditingMode.EraseByStroke;
        }
    }
}
