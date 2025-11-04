using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using Windows.System.UserProfile;

namespace PasteleriaPIA.Views
{
    public sealed partial class MenuProductos : Page
    {
        public ObservableCollection<Producto> Productos { get; set; }

        public MenuProductos()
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
    }

    public class Producto
    {
        public string Nombre { get; set; }
        public double Precio { get; set; }
        public string Tipo { get; set; }
        public int Stock { get; set; }
        public string Imagen { get; set; }
    }
}

