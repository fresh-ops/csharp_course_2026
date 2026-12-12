using App.Lab4.Geometry;

namespace AppTests.Lab4.Geometry;

public class LoggerTests
{
    [Test]
    public void LogGeometry_ReturnsValidLog()
    {
        Assert.That(
            Logger.LogGeometry(
                new Triangle(
                    new Simple2DVertex(0, 0),
                    new Simple2DVertex(0, 1),
                    new Simple2DVertex(1, 2))),
            Is.EqualTo("треугольник"));
        Assert.That(
            Logger.LogGeometry(
                new Rectangle(
                    new Simple2DVertex(0, 0),
                    0,
                    0,
                    0)),
            Is.EqualTo("прямоугольник"));
        Assert.That(
            Logger.LogGeometry(
                new Square(
                    new Simple2DVertex(0, 0),
                    0,
                    0)),
            Is.EqualTo("квадрат"));
        Assert.That(
            Logger.LogGeometry(new MockGeometry()),
            Is.EqualTo("неизвестная geometry"));
    }

    private class MockGeometry : IGeometry
    {
        public int VertexCount => 0;

        public double CalculateArea() => 0;
    }
}
