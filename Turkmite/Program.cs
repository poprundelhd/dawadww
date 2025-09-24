using OpenCvSharp;

namespace TurkMite
{
    class Program
    {
        static void Main()
        {
            Mat img = new Mat(200, 200, MatType.CV_8UC3, new Scalar(0, 0, 0));
            var turkmite = new ThreeColorTurkmite(img);
            for(int i=0; i<500000; i++)
            {
                turkmite.Step();
            }
            Cv2.ImShow("TurkMite", turkmite.Image);
            Cv2.WaitKey();
        }
    }

    class ThreeColorTurkmite : TurkmiteBase
    {
        readonly private Vec3b black = new Vec3b(0, 0, 0);
        readonly private Vec3b white = new Vec3b(255, 255, 255);
        readonly private Vec3b red = new Vec3b(0, 0, 255);
    
        public ThreeColorTurkmite(Mat image) : base(image)
        {
        }
    
        protected override (Vec3b newColor, int deltaDirection) GetNextColorAndUpdateDirection(Vec3b currentColor)
        {
            if (currentColor == black)
                return (white, 1);
            else if (currentColor == white)
                return (red, -1);
            else
                return (black, -1);
        }

        protected override int PreferredIterationCount()
        {
            return 500000;
        }
    }

    class OriginalTurkmite : TurkmiteBase
    {
        readonly Vec3b black = new Vec3b(0, 0, 0);
        readonly Vec3b white = new Vec3b(255, 255, 255);

        public OriginalTurkmite(Mat image) : base(image)
        {
        }

        protected override Vec3b GetNextColorAndUpdateDirection(Vec3b currentColor)
        {
           return (currentColor == black) ? (white, 1) : (black, -1);
        }
        protected override int PreferredIterationCount()
        {
            return 13000;
        }
    }
}
