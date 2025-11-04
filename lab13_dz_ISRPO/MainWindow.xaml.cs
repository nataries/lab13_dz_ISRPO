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

namespace lab13_dz_ISRPO
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private List<string> phrases;
        Random random = new Random();
        public MainWindow()
        {
            InitializeComponent();

            phrases = new List<string> { "Когда Стетхем говорит \"Hello World\",мир отвечает \"Простите, сэр\".", "Чак Норрис не спит. Он ждёт.", "Стетхем ошибки не исправляет, ошибка перед ним сама исправляется", "Одна ошибка - и ты ошибся", "Если закрыть глаза, то становится темно" };
           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int index = random.Next(phrases.Count);
            Text2.Text = phrases[index];
        }
    }
}