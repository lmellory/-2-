using System;

namespace ComplexCalculator
{
    class ComplexNumber
    {
        public double Real;
        public double Imaginary;

        public ComplexNumber(double real, double imaginary)
        {
            Real = real;
            Imaginary = imaginary;
        }

        public ComplexNumber Add(ComplexNumber other)
        {
            double real = Real + other.Real;
            double imaginary = Imaginary + other.Imaginary;
            return new ComplexNumber(real, imaginary);
        }

        public ComplexNumber Subtract(ComplexNumber other)
        {
            double real = Real - other.Real;
            double imaginary = Imaginary - other.Imaginary;
            return new ComplexNumber(real, imaginary);
        }

        public ComplexNumber Multiply(ComplexNumber other)
        {
            double real = Real * other.Real - Imaginary * other.Imaginary;
            double imaginary = Real * other.Imaginary + Imaginary * other.Real;
            return new ComplexNumber(real, imaginary);
        }

        public ComplexNumber Divide(ComplexNumber other)
        {
            double denominator = other.Real * other.Real + other.Imaginary * other.Imaginary;

            if (denominator == 0)
            {
                throw new DivideByZeroException("Деление на комплексный ноль недопустимо.");
            }

            double real = (Real * other.Real + Imaginary * other.Imaginary) / denominator;
            double imaginary = (Imaginary * other.Real - Real * other.Imaginary) / denominator;

            return new ComplexNumber(real, imaginary);
        }

        public double Modulus()
        {
            return Math.Sqrt(Real * Real + Imaginary * Imaginary);
        }

        public string ToText()
        {
            if (Imaginary == 0)
            {
                return Real.ToString();
            }

            if (Imaginary >= 0)
            {
                return Real + " + " + Imaginary + "i";
            }
            else
            {
                return Real + " - " + (-Imaginary) + "i";
            }
        }
    }
}