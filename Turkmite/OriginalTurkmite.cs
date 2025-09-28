namespace TurkMite;

using OpenCvSharp;

public class OriginalTurkmite : TurkmiteBase
{
        protected readonly Vec3b black = new Vec3b(0, 0, 0);
        protected readonly Vec3b white = new Vec3b(255, 255, 255);

        public OriginalTurkmite(Mat image) : base(image)
        {
        }

        protected override (Vec3b newColor, int deltaDirection) GetNextColorAndUpdateDirection(Vec3b currentColor)
        {
           return (currentColor == black) ? (white, 1) : (black, -1);
        }

        public override int PreferredIterationCount { get; } = 13000;
    
}
