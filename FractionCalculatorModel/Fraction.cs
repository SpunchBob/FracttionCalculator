using System;
using System.CodeDom;
using WpfMath.Controls;

namespace FractionCalculatorModel
{
    public class Fraction : IComparable<Fraction>
    {
        private int Numerator { get; set; }
        private int Denominator { get; set; }
        public Fraction(int numerator, int denominator) 
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        public int GetNumerator() { return Numerator; }
        public int GetDenominator() { return Denominator; }

        public int CompareTo(Fraction fraction)
        {
            if (fraction is null) throw new ArgumentNullException(nameof(fraction));
            else
            {
                if (Denominator == fraction.Denominator) return Numerator.CompareTo(fraction.Numerator);
                else return (Numerator * fraction.Denominator).CompareTo(fraction.Numerator * Denominator);
            }
        }
        private int GetGreatesCommmonDivisor(int numerator, int denominator) 
        {
            if (numerator != 0 && denominator != 0)
            {
                if (numerator > denominator)
                    numerator = numerator % denominator;
                else
                    denominator = denominator % numerator;

                return GetGreatesCommmonDivisor(Math.Abs(numerator), Math.Abs(denominator));
            }
            else
                return numerator + denominator;
        }
        public void Reduction() 
        {
            int greatesCommmonDivisor = GetGreatesCommmonDivisor(Numerator, Denominator);
            Numerator /= greatesCommmonDivisor;
            Denominator /= greatesCommmonDivisor;
        }
        public FormulaControl ShowFraction()
        {
            FormulaControl formulaControl = new FormulaControl();
            formulaControl.Formula = @"\frac{" + Numerator + "}{" + Denominator + "}";
            return formulaControl;
        }
        static public Fraction operator + (Fraction fraction_a, Fraction fraction_b) 
        {
            int numerator;
            int denominator;

            if (fraction_a.Denominator == fraction_b.Denominator)
            {
                numerator = fraction_a.Numerator + fraction_b.Numerator;
                denominator = fraction_a.Denominator;
            }
            else 
            {
                numerator = fraction_a.Numerator * fraction_b.Denominator + fraction_b.Numerator * fraction_a.Denominator;
                denominator = fraction_a.Denominator * fraction_b.Denominator;
            }

            Fraction fraction = new Fraction(numerator, denominator);
            fraction.Reduction();
            
            return fraction;
        }
        static public Fraction operator - (Fraction fraction_a, Fraction fraction_b) 
        {
            int numerator;
            int denominator;

            if (fraction_a.Denominator == fraction_b.Denominator)
            {
                numerator = fraction_a.Numerator - fraction_b.Numerator;
                denominator = fraction_a.Denominator;
            }
            else
            {
                numerator = fraction_a.Numerator * fraction_b.Denominator - fraction_b.Numerator * fraction_a.Denominator;
                denominator = fraction_a.Denominator * fraction_b.Denominator;
            }

            Fraction fraction = new Fraction(numerator, denominator);
            fraction.Reduction();

            return fraction;
        }
        static public Fraction operator * (Fraction fraction_a, Fraction fraction_b) 
        {
            int numerator, denominator;

            numerator = fraction_a.Numerator * fraction_b.Numerator;
            denominator = fraction_a.Denominator * fraction_b.Denominator;

            Fraction fraction = new Fraction(numerator, denominator);
            fraction.Reduction();

            return fraction;
        }
        static public Fraction operator / (Fraction fraction_a, Fraction fraction_b)
        {
            int numerator, denominator;

            numerator = fraction_a.Numerator * fraction_b.Denominator;
            denominator = fraction_a.Denominator * fraction_b.Numerator;

            Fraction fraction = new Fraction(numerator, denominator);
            fraction.Reduction();

            return fraction;
        }
    }
}
