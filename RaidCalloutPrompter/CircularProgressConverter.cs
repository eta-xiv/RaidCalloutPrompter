using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace RaidCalloutPrompter.Converters
{
    public class CircularProgressConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            double progress = 0;
            if (value is double d) progress = d;

            if (progress < 0) progress = 0;
            if (progress >= 1) progress = 0.9999;

            double angle = progress * 360;
            double radius = 23;
            double center = 25;

            double angleRad = (angle - 90) * Math.PI / 180.0;

            double x = center + radius * Math.Cos(angleRad);
            double y = center + radius * Math.Sin(angleRad);

            StreamGeometry geom = new StreamGeometry();
            using (StreamGeometryContext ctx = geom.Open())
            {
                ctx.BeginFigure(new System.Windows.Point(center, center), true, true);
                ctx.LineTo(new System.Windows.Point(center, center - radius), true, true);
                ctx.ArcTo(new System.Windows.Point(x, y), new System.Windows.Size(radius, radius), 0, angle > 180, SweepDirection.Clockwise, true, true);
            }

            return geom;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}