using SimpleVectorGraphicViewer.ViewModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
namespace SimpleVectorGraphicViewer.View
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void DrawingCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (DataContext is MainWindowViewModel vm)
                vm.CanvasSize = new Size(e.NewSize.Width, e.NewSize.Height);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // Dark mode title bar
            var hwnd = new WindowInteropHelper(this).Handle;
            int darkMode = 1; // 1 = dark
            DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));
            if (DataContext is MainWindowViewModel vm)
            {
                vm.InitializeCanvas(DrawingCanvas);
                if (Application.Current.Resources["CanvasThemeDefault"] is Color defaultColor)
                    vm.CanvasBackground = defaultColor;
            }
        }
    }
}