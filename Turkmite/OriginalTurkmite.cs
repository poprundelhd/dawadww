class OriginalTurkmite : TurkmiteBase
{
        readonly Vec3b black = new Vec3b(0, 0, 0);
        readonly Vec3b white = new Vec3b(255, 255, 255);

        public OriginalTurkmite(Mat image) : base(image)
        {
        }

        protected override (Vec3b newColor, int deltaDirection) GetNextColorAndUpdateDirection(Vec3b currentColor)
        {
           return (currentColor == black) ? (white, 1) : (black, -1);
        }
        protected override int PreferredIterationCount()
        {
            return 13000;
        }
}
