using OpenCvSharp;

namespace TurkMite;

public class BRYTurkmite : TurkmiteBase
{
    protected Vec3b black = new Vec3b(0, 0, 0);
    protected Vec3b yellow = new Vec3b(0, 255, 255);
    protected Vec3b red = new Vec3b(0, 0, 255);
    
    protected int szamlalo = 0;


    public BRYTurkmite(Mat image) : base(image)
    {
    }
    public override int PreferredIterationCount => 500000;


    protected override (Vec3b newColor, int deltaDirection) GetNextColorAndUpdateDirection(Vec3b currentColor)
    {
        if (currentColor == black)
        {
            szamlalo++;
            if (szamlalo % 2 == 0)
            {
                return (red, -1);
            }
            else
            {
                return (yellow, -1);
            }
        }
        else if (currentColor == red)
            return (yellow, -1);
        else
            return (black, 1);
    }
}