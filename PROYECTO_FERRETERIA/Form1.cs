using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROYECTO_FERRETERIA
{
    public partial class Form1 : MaterialForm // Heredar de MaterialForm
    {
        public Form1()
        {
            InitializeComponent();

            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT; // O DARK
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.BlueGrey800, Primary.BlueGrey900,
                Primary.BlueGrey500, Accent.LightBlue200,
                TextShade.WHITE
            );
            // Personaliza los colores para que coincidan con tus variables CSS:
            // --primary-bg: #F8F8F8; (Gris claro)
            // --secondary-accent: #B0E0E6; (Azul pastel)
            // --text-dark: #333333;
            // --text-light: #666666;
            // Tendrás que encontrar colores en MaterialSkin que se aproximen a estos.
            // Por ejemplo, Primary.BlueGrey50 podría ser similar a #F8F8F8.
            // Para --secondary-accent, puede que necesites usar un color personalizado si no hay una coincidencia directa.
            // MaterialSkin no admite directamente variables CSS personalizadas, pero puedes elegir los colores predefinidos más cercanos.
        }

        private void materialButton1_Click(object sender, EventArgs e)
        {
            System.OutOfMemoryException ex = null;
        }
    }
}
