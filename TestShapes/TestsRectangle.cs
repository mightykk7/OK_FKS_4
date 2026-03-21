using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GeometryShape;

namespace TestShapes
{
    public class TestsRectangle
    {
        [Fact]
        public void Rectangle_Create()
        {
            Rectangle rectangle = new Rectangle(6, 7);

            Assert.Equal(6.0, rectangle.Width);
            Assert.Equal(7.0, rectangle.Height);
        }

        [Fact]
        public void Rectangle_Area()
        {
            Rectangle rectangle = new Rectangle(6, 7);
            double area = rectangle.Width * rectangle.Height;
            Assert.Equal(area, rectangle.Area());
        }

        [Fact]
        public void Rectangle_Perimeter()
        {
            Rectangle rectangle = new Rectangle(6, 7);
            double perimeter = rectangle.Width * 2 + rectangle.Height * 2;
            Assert.Equal(perimeter, rectangle.Perimeter());
        }

        [Theory]
        [InlineData(-11, 10)]
        [InlineData(0, 2)]
        [InlineData(-11, -10)]
        [InlineData(18, -22)]
        [InlineData(-18, 22)]
        public void CorrectArgumentTestsRectangle(double width, double height)
        {
            Assert.Throws<ArgumentException>(() => new Rectangle(width, height));
        }
    }
}
