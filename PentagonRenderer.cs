using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using OOPLab6.Models;

namespace OOPLab6.Plugins.Foreign
{
    /// <summary>
    /// Foreign renderer for the Pentagon figure. Does NOT implement the host's IFiguraRenderer.
    /// </summary>
    public class PentagonRenderer
    {
        /// <summary>
        /// Renders a Pentagon as a WPF Polygon.
        /// </summary>
        public UIElement Render(Figura figura, bool isPreview = false)
        {
            var p = (Pentagon)figura;

            var polygon = new Polygon
            {
                Points = new PointCollection(p.Vertices),
                Stroke = p.Tsvet,
                StrokeThickness = p.TolshchinaLinii,
                Fill = p.TsvetZalivki,
                Opacity = isPreview ? 0.5 : 1.0
            };

            if (isPreview)
                polygon.StrokeDashArray = [5, 3];

            return polygon;
        }
    }
}