using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3OLIDTS_RodrigoNandayapa_0303C
{
    public partial class ventana1 : Form
    {
        public ventana1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
           
            
                // Verifica que al menos un campo tenga datos
                if (string.IsNullOrWhiteSpace(tbCelcius.Text) &&
                    string.IsNullOrWhiteSpace(tbFahrenheit.Text) &&
                    string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    MessageBox.Show("Por favor, ingresa un valor en Celsius, Fahrenheit o Kelvin.");
                    return;
                }

                try
                {
                    if (!string.IsNullOrWhiteSpace(tbCelcius.Text))
                    {
                        // Conversión desde Celsius
                        if (float.TryParse(tbCelcius.Text, out float ce))
                        {
                            float fa = (ce * 9f / 5f) + 32f;
                            float ke = ce + 273.15f;

                            tbFahrenheit.Text = fa.ToString("0.00");
                            tbKelvin.Text = ke.ToString("0.00");
                        }
                        else
                            MessageBox.Show("Valor no válido en Celsius.");
                    }
                    else if (!string.IsNullOrWhiteSpace(tbFahrenheit.Text))
                    {
                        // Conversión desde Fahrenheit
                        if (float.TryParse(tbFahrenheit.Text, out float fa))
                        {
                            float ce = (fa - 32f) * 5f / 9f;
                            float ke = ce + 273.15f;

                            tbCelcius.Text = ce.ToString("0.00");
                            tbKelvin.Text = ke.ToString("0.00");
                        }
                        else
                            MessageBox.Show("Valor no válido en Fahrenheit.");
                    }
                    else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                    {
                        // Conversión desde Kelvin
                        if (float.TryParse(tbKelvin.Text, out float ke))
                        {
                            float ce = ke - 273.15f;
                            float fa = (ce * 9f / 5f) + 32f;

                            tbCelcius.Text = ce.ToString("0.00");
                            tbFahrenheit.Text = fa.ToString("0.00");
                        }
                        else
                            MessageBox.Show("Valor no válido en Kelvin.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error inesperado: " + ex.Message);
                }
            }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            tbCelcius.Clear();
            tbFahrenheit.Clear();
            tbKelvin.Clear();   
           
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    }

