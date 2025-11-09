using NUnit.Framework;
using Tut2_s20123;

namespace Tut2_s20123_Tests
{
    public class Tests
    {
        private readonly IShape sphere = new Sphere(5);

        [Test]
        public void TestSphereCalculateArea()
        {
            Assert.That(sphere.CalculateArea(), Is.EqualTo(314.159).Within(0.001));
        }

        [Test]
        public void TestSphereCalculateVolume()
        {
            Assert.That(sphere.CalculateVolume(), Is.EqualTo(523.598).Within(0.001));
        }

        private readonly IShape cylinder = new Cylinder(3, 7);

        [Test]
        public void TestCylinderCalculateArea()
        {
            Assert.That(cylinder.CalculateArea(), Is.EqualTo(188.496).Within(0.001));
        }

        [Test]
        public void TestCylinderCalculateVolume()
        {
            Assert.That(cylinder.CalculateVolume(), Is.EqualTo(197.920).Within(0.001));
        }

        private readonly IShape rectangle = new Rectangle(4, 8);

        [Test]
        public void TestRectangleCalculateArea()
        {
            Assert.That(rectangle.CalculateArea(), Is.EqualTo(32.0).Within(0.001));
        }

        [Test]
        public void TestRectangleCalculateVolume()
        {
            Assert.That(rectangle.CalculateVolume(), Is.EqualTo(0.0).Within(0.001));
        }

        private readonly IShape cube = new Cube(4);

        [Test]
        public void TestCubeCalculateArea()
        {
            Assert.That(cube.CalculateArea(), Is.EqualTo(96.0).Within(0.001));
        }

        [Test]
        public void TestCubeCalculateVolume()
        {
            Assert.That(cube.CalculateVolume(), Is.EqualTo(64.0).Within(0.001));
        }

        
        [Test]
        public void TestSphereWithDifferentRadius()
        {
            IShape smallSphere = new Sphere(1);
            Assert.That(smallSphere.CalculateArea(), Is.EqualTo(12.566).Within(0.001));
            Assert.That(smallSphere.CalculateVolume(), Is.EqualTo(4.189).Within(0.001));
        }

        [Test]
        public void TestCylinderWithDifferentDimensions()
        {
            IShape smallCylinder = new Cylinder(2, 5);
            Assert.That(smallCylinder.CalculateArea(), Is.EqualTo(87.965).Within(0.001));
            Assert.That(smallCylinder.CalculateVolume(), Is.EqualTo(62.832).Within(0.001));
        }

        [Test]
        public void TestRectangleWithSquareDimensions()
        {
            IShape square = new Rectangle(5, 5);
            Assert.That(square.CalculateArea(), Is.EqualTo(25.0).Within(0.001));
            Assert.That(square.CalculateVolume(), Is.EqualTo(0.0).Within(0.001));
        }

        [Test]
        public void TestCubeWithDifferentSide()
        {
            IShape smallCube = new Cube(2);
            Assert.That(smallCube.CalculateArea(), Is.EqualTo(24.0).Within(0.001));
            Assert.That(smallCube.CalculateVolume(), Is.EqualTo(8.0).Within(0.001));
        }

    }
}


