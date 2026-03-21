using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GeometryShape;

namespace TestShapes
{
    public class TestsTriangle
    {
        [Fact]
        public void Triangle_Create_Success()
        {
            Triangle triangle = new Triangle(3.0, 4.0, 5.0);

            Assert.Equal(3.0, triangle.SideA);
            Assert.Equal(4.0, triangle.SideB);
            Assert.Equal(5.0, triangle.SideC);
        }

        [Theory]
        [InlineData(-5, 5, 5)]
        [InlineData(0, 5, 5)]
        [InlineData('-', 5, 5)]
        [InlineData(15, 5, 5)]
        [InlineData(1, 2, 3)]
        public void CorrectArgumentTestsTriangle(double a, double b, double c)
        {
            Assert.Throws<ArgumentException>(() => new Triangle(a, b, c));
        }

        [Fact]
        public void Triangle_Area()
        {
            Triangle triangle = new Triangle(3, 4,5);
            Assert.Equal(6, triangle.Area(), 0.01);
        }

        [Fact]
        public void Triangle_Perimeter()
        {
            Triangle triangle = new Triangle(3,4,5);
            Assert.Equal(12, triangle.Perimeter());
        }
    }
}
