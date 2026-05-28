using System.Windows;
using PDFLearningTool.ViewModels;

namespace PDFLearningTool
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new PDFViewModel();
        }
    }
}