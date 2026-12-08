using System.Windows;
using System.Windows.Controls;
namespace labaa1
{
    public partial class MainWindow : Window
    {
        const int Rows = 3; 
        const int Cols = 4;   
        const int Gap = 10;  
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {           
            for (int i = 0; i < Rows * Cols; i++)
            {
                Button b = new Button();
                b.Content = (i + 1).ToString();
                canvas1.Children.Add(b); 
            }
            LayoutButtons(); 
        }
        private void LayoutButtons()
        {
            double bw = (canvas1.ActualWidth - (Cols + 1) * Gap) / Cols;
            double bh = (canvas1.ActualHeight - (Rows + 1) * Gap) / Rows;

            for (int i = 0; i < canvas1.Children.Count; i++)
            {
                Button b = canvas1.Children[i] as Button;
                if (b == null) continue; 

                int row = i / Cols;
                int col = i % Cols; 

                b.Width = bw;
                b.Height = bh;
                Canvas.SetLeft(b, Gap + col * (bw + Gap));
                Canvas.SetTop(b, Gap + row * (bh + Gap));
            }
        }
        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            LayoutButtons(); 
        }
    }
}
