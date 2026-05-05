using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CalculadoraMateriaisGacha
{
    /// <summary>
    /// Interação lógica para MainWindow.xam
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            string[] partes = tbResultado.Text.Split('\n');
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (grauAlto.Text == "" || grauMedio.Text == "" || grauBaixo.Text == "" || grauMuitoBaixo.Text == "")
            {
                MessageBox.Show("Preencha com todos os dados!");
                return; 
            }

            int alto = Convert.ToInt32(grauAlto.Text);
            int medio = Convert.ToInt32(grauMedio.Text);
            int baixo = Convert.ToInt32(grauBaixo.Text);
            int muitoBaixo = Convert.ToInt32(grauMuitoBaixo.Text);
            int restoAlto, restoMedio, restoBaixo, restoMuitoBaixo = 0;
            int somaAlto, somaMedio, somaBaixo, somaMuitoBaixo = 0;

            switch (cbCalcular.SelectedIndex)
            {
                case 0:
                    somaBaixo = baixo + muitoBaixo / 3;
                    restoMuitoBaixo = muitoBaixo % 3;
                    somaMedio = medio + somaBaixo / 3;
                    restoBaixo = somaBaixo % 3;
                    somaAlto = alto + somaMedio / 3;
                    restoMedio = somaMedio % 3;
                    
                    tbResultado.Text = "Quantidade de Materiais de Grau Alto: " +
                        somaAlto + "\r\n\r\nQuantidade de Materiais de Grau Médio: " +
                        restoMedio + "\r\n\r\nQuantidade de Materiais de Grau Baixo: " +
                        restoBaixo;

                    if (cbJogo.SelectedIndex == 0)
                    {
                        tbResultado.Text += "\r\n\r\nQuantidade de Materiais de Grau Muito Baixo: " + restoMuitoBaixo;
                    }

                    break;
                case 1:
                    somaBaixo = baixo + muitoBaixo / 3;
                    restoMuitoBaixo = muitoBaixo % 3;
                    somaMedio = medio + somaBaixo / 3;
                    restoBaixo = somaBaixo % 3;
                    restoAlto = alto;

                    tbResultado.Text = "Quantidade de Materiais de Grau Alto: " +
                        restoAlto + "\r\n\r\nQuantidade de Materiais de Grau Médio: " +
                        somaMedio + "\r\n\r\nQuantidade de Materiais de Grau Baixo: " +
                        restoBaixo; 

                    if(cbJogo.SelectedIndex == 0)
                    {
                        tbResultado.Text += "\r\n\r\nQuantidade de Materiais de Grau Muito Baixo: " + restoMuitoBaixo;
                    }

                    break;
                case 2:
                    somaBaixo = baixo + muitoBaixo / 3;
                    restoMuitoBaixo = muitoBaixo % 3;
                    restoMedio = medio;
                    restoAlto = alto;

                    tbResultado.Text = "Quantidade de Materiais de Grau Alto: " +
                        restoAlto + "\r\n\r\nQuantidade de Materiais de Grau Médio: " +
                        restoMedio + "\r\n\r\nQuantidade de Materiais de Grau Baixo: " +
                        somaBaixo;

                    if (cbJogo.SelectedIndex == 0)
                    {
                        tbResultado.Text += "\r\n\r\nQuantidade de Materiais de Grau Muito Baixo: " + restoMuitoBaixo;
                    }

                    break;
                case 3:
                    somaMuitoBaixo = muitoBaixo;
                    restoAlto = alto;
                    restoMedio = medio;
                    restoBaixo = baixo;

                    tbResultado.Text = "Quantidade de Materiais de Grau Alto: " +
                        restoAlto + "\r\n\r\nQuantidade de Materiais de Grau Médio: " +
                        restoMedio + "\r\n\r\nQuantidade de Materiais de Grau Baixo: " +
                        restoBaixo;

                    if (cbJogo.SelectedIndex == 0)
                    {
                        tbResultado.Text += "\r\n\r\nQuantidade de Materiais de Grau Muito Baixo: " + somaMuitoBaixo;
                    }

                    break;
            }

            }

        private void cbJogo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            grauAlto.Text = "0";
            grauMedio.Text = "0";
            grauBaixo.Text = "0";
            grauMuitoBaixo.Text = "0";

            cbCalcular.SelectedIndex = 0;

            if (cbJogo.SelectedIndex == 1 || cbJogo.SelectedIndex == 2)
            {
                grauMuitoBaixo.Visibility = Visibility.Collapsed;
                tbGrauMuitoBaixo.Visibility = Visibility.Collapsed;
                tbResultado.Text = "Quantidade de Materiais de Grau Alto: 0\r\n\r\nQuantidade de Materiais de Grau Médio: 0\r\n\r\nQuantidade de Materiais de Grau Baixo: 0";
                cbCalcular.Items.Clear();
                cbCalcular.Items.Add("Grau Alto");
                cbCalcular.Items.Add("Grau Médio");
                cbCalcular.Items.Add("Grau Baixo");
                cbCalcular.SelectedIndex = 0;
            }
            else
            {
                grauMuitoBaixo.Visibility = Visibility.Visible;
                tbGrauMuitoBaixo.Visibility = Visibility.Visible;
                tbResultado.Text = "Quantidade de Materiais de Grau Alto: 0\r\n\r\nQuantidade de Materiais de Grau Médio: 0\r\n\r\nQuantidade de Materiais de Grau Baixo: 0\r\n\r\nQuantidade de Materiais de Grau Muito Baixo: 0";
                cbCalcular.Items.Clear();
                cbCalcular.Items.Add("Grau Alto");
                cbCalcular.Items.Add("Grau Médio");
                cbCalcular.Items.Add("Grau Baixo");
                cbCalcular.Items.Add("Grau Muito Baixo");
                cbCalcular.SelectedIndex = 0;
            }
        }
    }
}
