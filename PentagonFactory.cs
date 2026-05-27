using System.Windows;
using OOPLab6.Models;

namespace OOPLab6.Plugins.Foreign
{
    /// <summary>
    /// Foreign shape factory for creating pentagons. Does NOT implement the host's IFiguraFactory.
    /// </summary>
    public class PentagonFactory
    {
        public string Name => "Pentagon";
        public string Icon => "⬠";

        /// <summary>
        /// Creates a new Pentagon instance based on two corner points.
        /// </summary>
        public Figura Create(Point p1, Point p2)
        {
            double cx = (p1.X + p2.X) / 2;
            double cy = (p1.Y + p2.Y) / 2;
            double radius = Math.Max(
                Math.Sqrt((p2.X - p1.X) * (p2.X - p1.X) + (p2.Y - p1.Y) * (p2.Y - p1.Y)) / 2, 4);

            return new Pentagon(cx, cy, radius);
        }
    }
}