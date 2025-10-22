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
using WpfDemo.Models;

namespace WpfDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 1. Tạo dữ liệu mẫu
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop X", Price = 1500.00m, Stock = 10 },
                new Product { Id = 2, Name = "Mouse Y", Price = 25.50m, Stock = 150 },
                new Product { Id = 3, Name = "Keyboard Z", Price = 75.00m, Stock = 45 }
            };
            
            // 2. Gán dữ liệu mẫu cho DataGrid (đặt tên là 'productDataGrid' trong XAML)
            productDataGrid.ItemsSource = products;

            // 3. Khởi tạo trạng thái nút (Ban đầu chưa chọn hàng nào -> Xóa/Cập nhật bị Disable)
            UpdateControlButtons(false);
        }

        private void UpdateControlButtons(bool isItemSelected)
        {
            // Giả định các nút có tên là 'deleteButton' và 'updateButton'
            deleteButton.IsEnabled = isItemSelected;
            updateButton.IsEnabled = isItemSelected;
        }

        // Xử lý sự kiện khi chọn hàng trên DataGrid
        private void productDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            // Nếu có hàng được chọn (SelectedItem khác null) thì Enable các nút
            UpdateControlButtons(productDataGrid.SelectedItem != null);
        }

        // Xử lý các sự kiện click cơ bản (ví dụ)
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Chức năng Thêm sản phẩm");
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (productDataGrid.SelectedItem != null)
            {
                Product selectedProduct = (Product)productDataGrid.SelectedItem;
                MessageBox.Show($"Xóa sản phẩm: {selectedProduct.Name}");
            }
        }
    }
}