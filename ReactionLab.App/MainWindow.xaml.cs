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

namespace ReactionLab.App;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private int _score;
    public MainWindow()
    {
        InitializeComponent();
    }

    private void AddPoint_Click(object sender, RoutedEventArgs e)
    {
        _score++;
        ScoreText.Text = _score.ToString();
    }
}