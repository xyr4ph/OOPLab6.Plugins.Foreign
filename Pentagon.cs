using System.Runtime.Serialization;
using System.Windows;
using OOPLab6.Models;

namespace OOPLab6.Plugins.Foreign
{
    /// <summary>
    /// A pentagon figure provided by the foreign plugin. Inherits from the host's Figura base.
    /// Vertices are rebuilt automatically after deserialization.
    /// </summary>
    [DataContract]
    public class Pentagon : FiguraZamknutaya
    {
        private double _centerX, _centerY, _radius;

        public Pentagon() { }

        public Pentagon(double cx, double cy, double radius)
        {
            _centerX = cx;
            _centerY = cy;
            _radius = radius;
            ObnovitVershiny();
        }

        [DataMember]
        public double CenterX
        {
            get => _centerX;
            set { _centerX = value; ObnovitVershiny(); }
        }

        [DataMember]
        public double CenterY
        {
            get => _centerY;
            set { _centerY = value; ObnovitVershiny(); }
        }

        [DataMember]
        public double Radius
        {
            get => _radius;
            set { _radius = value; ObnovitVershiny(); }
        }

        /// <summary>
        /// Transient vertex collection rebuilt from center and radius.
        /// </summary>
        [IgnoreDataMember]
        public List<Point> Vertices { get; private set; } = [];

        [OnDeserialized]
        private void AfterDeserialization(StreamingContext context)
        {
            ObnovitVershiny();
        }

        private void ObnovitVershiny()
        {
            Vertices.Clear();
            for (int i = 0; i < 5; i++)
            {
                double angle = (Math.PI / 2) + (2 * Math.PI * i / 5);
                Vertices.Add(new Point(
                    _centerX + _radius * Math.Cos(angle),
                    _centerY - _radius * Math.Sin(angle)));
            }
        }

        public override string Opisanie() => $"Pentagon(c=({_centerX:F0},{_centerY:F0}), R={_radius:F1})";
    }
}