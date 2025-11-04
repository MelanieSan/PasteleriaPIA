using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using PasteleriaPIA.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace PasteleriaPIA
{
    public sealed partial class MainWindow : Window
    {
        public ObservableCollection<Producto> Productos { get; set; }

        public MainWindow()
        {
            this.InitializeComponent();

            Productos = new ObservableCollection<Producto>
            {
                new Producto { Nombre="Butterfly cake", Precio=400, Tipo="Cake 3 milks", Stock=5, Imagen="Assets/IMG_O227.jpg" },
                new Producto { Nombre="Cake HBD", Precio=350, Tipo="Cake", Stock=20, Imagen="Assets/IMG_0231.jpg" },
                new Producto { Nombre="Carrot cake", Precio=450, Tipo="Carrot cake", Stock=10, Imagen="Assets/IMG_0233.jpg" }
            };
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // Aquí puedes validar usuario y contraseña
            // Si es correcto:
            LoginPanel.Visibility = Visibility.Collapsed;
            MenuProductos.Visibility = Visibility.Visible;
        }

        private void AccederEmpleado_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
        {
            LoginPanel.Visibility = Visibility.Collapsed;
            MenuProductos.Visibility = Visibility.Visible;
        }
    }

    public class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public string Tipo { get; set; }
        public int Stock { get; set; }
        public string Imagen { get; set; }

        // Propiedades calculadas
        public string PrecioTexto => $"${Precio}";
        public string StockTexto => $"Stock: {Stock}";
    }
}