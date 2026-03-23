using System;
using System.Globalization;
using System.Windows.Forms;

namespace lab20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        struct Complex
        {
            public double Real;
            public double Imag;

            public Complex(double r, double i)
            {
                Real = r;
                Imag = i;
            }

            public static Complex Divide(Complex a, Complex b)
            {
                double denominator = b.Real * b.Real + b.Imag * b.Imag;

                if (Math.Abs(denominator) < 1e-10)
                    throw new DivideByZeroException("Ділення на нульове комплексне число!");

                double real = (a.Real * b.Real + a.Imag * b.Imag) / denominator;
                double imag = (a.Imag * b.Real - a.Real * b.Imag) / denominator;

                return new Complex(real, imag);
            }

            public override string ToString()
            {
                if (Imag >= 0)
                    return $"{Real} + {Imag}i";
                else
                    return $"{Real} - {Math.Abs(Imag)}i";
            }
        }

        class InputException : Exception
        {
            public InputException(string message) : base(message) { }
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtAReal.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double aReal) ||
                    !double.TryParse(txtAImag.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double aImag) ||
                    !double.TryParse(txtBReal.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double bReal) ||
                    !double.TryParse(txtBImag.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out double bImag))
                {
                    throw new InputException("Некоректний ввід чисел!");
                }

                Complex A = new Complex(aReal, aImag);
                Complex B = new Complex(bReal, bImag);

                Complex result = Complex.Divide(A, B);

                lblResult.Text = "Результат: " + result.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Невідома помилка: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Спроба виконана");
            }
        }
    }
}