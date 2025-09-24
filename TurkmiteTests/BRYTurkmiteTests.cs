using TurkMite;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenCvSharp;

namespace TurkmiteTests;
[TestClass]
public class BRYTurkmiteTests
{
    TestBRYTurkmite turkmite = new TestBRYTurkmite(new Mat(10, 10, MatType.CV_8UC3, new Scalar(0, 0, 0)));

    [TestMethod]
    public void YellowField_Correct()
    {
        var result = turkmite.GetNextColorAndUpdateDirection(turkmite.Yellow);
        Assert.AreEqual(turkmite.Black, result.newColor);
        Assert.AreEqual(1, result.deltaDirection);
    }

    [TestMethod]
    public void RedField_Correct()
    {
        var result = turkmite.GetNextColorAndUpdateDirection(turkmite.Red);
        Assert.AreEqual(turkmite.Yellow, result.newColor);
        Assert.AreEqual(-1, result.deltaDirection);
    }

    [TestMethod]
    public void BlackField_Correct()
    {
        var result = turkmite.GetNextColorAndUpdateDirection(turkmite.Black);
        if (turkmite.Szamlalo % 2 == 0)
        {
            Assert.AreEqual(turkmite.Red, result.newColor);
            Assert.AreEqual(-1, result.deltaDirection);
        }
        else
        {
            Assert.AreEqual(turkmite.Yellow, result.newColor);
            Assert.AreEqual(-1, result.deltaDirection);
        }
    }

    private class TestBRYTurkmite : BRYTurkmite
    {
        public new (Vec3b newColor, int deltaDirection) GetNextColorAndUpdateDirection(Vec3b currentColor)
        {
            return base.GetNextColorAndUpdateDirection(currentColor);
        }

        public Vec3b Yellow { get { return yellow; } }
        public Vec3b Black { get { return black; } }
        public Vec3b Red { get { return red; } }
        public int Szamlalo { get { return szamlalo; } }

        public TestBRYTurkmite(Mat image) : base(image)
        {
        }
    }
}