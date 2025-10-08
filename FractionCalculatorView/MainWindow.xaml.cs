using System.Windows;
using FractionCalculatorModel;

namespace FractionCalculatorView
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Fraction fraction_a = new Fraction(2, 4);
            Fraction fraction_b = new Fraction(2, 4);
           
            fractionFormula.Formula = Fraction.Sum(fraction_a, fraction_b).ShowFraction().Formula;
            fractionFormula.Formula = Fraction.Sub(fraction_a, fraction_b).ShowFraction().Formula;
            fractionFormula.Formula = Fraction.Multiplication(fraction_a, fraction_b).ShowFraction().Formula;
            fractionFormula.Formula = Fraction.Division(fraction_a, fraction_b).ShowFraction().Formula;
        }
    }
}
