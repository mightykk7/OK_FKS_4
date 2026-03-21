using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryShape
{
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            try
            {
                Width = width;
                Height = height;

                if (Height <= 0 || Width <= 0)
                    throw new ArgumentException("Введена отрицательная сторона");
            }
            catch
            {
                throw new ArgumentException("Ошибка");
            }
        }

        public override double Area()
        {
            return Width * Height;
        }
        public override double Perimeter()
        {
            return Width * 2 + Height * 2;
        }
        public override string ToString()
        {
            return $"Площадь прямоугольника {Area()}" +
                $"Периметр прямоугольника {Perimeter()}";
        }
    }
}
