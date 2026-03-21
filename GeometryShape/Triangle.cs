using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShape
{
    public class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }
        public Triangle(double sideA, double sideB, double sideC)
        {
            try
            {
                SideA = sideA;
                SideB = sideB;
                SideC = sideC;

                if (SideA <= 0 || SideB <= 0 || SideC <= 0)
                {
                    throw new ArgumentException("Введена отрицательная сторона");
                }

                if (SideA + SideB <= SideC || SideA + SideC <= SideB || SideB + SideC <= SideA)
                {
                    throw new ArgumentException("Треугольника не существует");
                }
            }
            catch
            {
                throw new ArgumentException("Ошибка");
            }
        }
        public override double Area()
        {
            double p = (SideA + SideB + SideC) / 2;
            return Math.Sqrt(p *(p-SideA) * (p - SideB) *(p-SideC));
        }
        public override double Perimeter()
        {
            return SideA + SideB + SideC;
        }
        public override string ToString()
        {
            return $"Площадь треугольника {Area()}" +
                $"Периметр треугольника {Perimeter()}";
        }
    }
}
