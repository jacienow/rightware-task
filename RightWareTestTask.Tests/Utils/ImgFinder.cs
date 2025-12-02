using OpenCvSharp;
using OpenCvSharp.Extensions;
using Point = OpenCvSharp.Point;

namespace RightWareTestTask.Tests.Utils
{
    public class ImgFinder
    {
        public static Point? FindTemplate(Bitmap sourceBitmap, string templatePath, double threshold = 0.99)
        {
            using var sourceMat = sourceBitmap.ToMat();
            using var templateMat = new Mat(templatePath);
            using var resultMat = new Mat();
            if (templateMat.Width > sourceMat.Width || templateMat.Height > sourceMat.Height)
            {
                throw new ArgumentException("Template img is bigger than source img.");
            }

            Cv2.MatchTemplate(sourceMat, templateMat, resultMat, TemplateMatchModes.CCoeffNormed);
            // Find place with best match
            Cv2.MinMaxLoc(resultMat, out _, out double maxVal, out _, out var maxLoc);
            if (maxVal >= threshold)
            {
                // Calculate middle of recognized object
                int centerX = maxLoc.X + (templateMat.Width / 2);
                int centerY = maxLoc.Y + (templateMat.Height / 2);

                return new Point(centerX, centerY);
            }

            return null;
        }
    }
}
