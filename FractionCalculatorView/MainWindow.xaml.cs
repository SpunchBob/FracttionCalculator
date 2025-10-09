using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using FractionCalculatorModel;
using WpfMath.Controls;

namespace FractionCalculatorView
{
    public partial class MainWindow : Window
    {
        private List<Fraction> fractions = new List<Fraction>();
        public MainWindow()
        {
            InitializeComponent();
            DataGrid dataGrid = new DataGrid();
        }
        private void ListBoxUpdater(ListBox box) 
        {
            fractions.Sort();
            box.Items.Clear();
            foreach (Fraction fraction in fractions) 
            {
                box.Items.Add(fraction.ShowFraction());
            }
        }
        private void CalculateButton_Click(object sender, RoutedEventArgs eventArgs) 
        {
            Fraction fraction_a;
            Fraction fraction_b;
            Fraction result = new Fraction(0, 0);

            try
            {
                fraction_a = new Fraction(Convert.ToInt32(textBoxNumeratorA.Text), Convert.ToInt32(textBoxDenominatorA.Text));
                fraction_b = new Fraction(Convert.ToInt32(textBoxNumeratorB.Text), Convert.ToInt32(textBoxDenominatorB.Text));

                switch (Opeartion.SelectedIndex)
                {
                    case 0:
                        result = fraction_a + fraction_b;
                        break;
                    case 1:
                        result = fraction_a - fraction_b;
                        break;
                    case 2:
                        result = fraction_a * fraction_b;
                        break;
                    case 3:
                        result = fraction_a / fraction_b;
                        break;
                }

                textBoxNumeratorResult.Text = result.GetNumerator().ToString();
                textBoxDenominatorResult.Text = result.GetDenominator().ToString();
                fractions.Add(result);
                ListBoxUpdater(fractionsList);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
