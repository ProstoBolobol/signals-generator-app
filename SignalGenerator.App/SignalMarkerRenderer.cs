using System;
using System.Collections.Generic;
using System.Drawing;
using SignalProcessing.Core;

namespace SignalGenerator.App
{
    public sealed class SignalMarkerRenderer
    {
        private readonly ScottPlot.WpfPlot plot;

        private List<ScottPlot.Plottable.VLine> markerLines =
            new List<ScottPlot.Plottable.VLine>();

        public SignalMarkerRenderer(ScottPlot.WpfPlot plot)
        {
            if (plot == null)
                throw new ArgumentNullException(nameof(plot));

            this.plot = plot;
        }

        // Добавление маркера на график
        public void AddMarker(SignalMarker marker, float frequency)
        {
            if (marker == null)
                throw new ArgumentNullException(nameof(marker));

            double time = marker.SampleIndex / (double)frequency;

            var line = plot.Plot.AddVerticalLine(time);

            line.LineWidth = 2;

            line.Color = marker.Direction == CrossingDirection.Up
                ? Color.Green
                : Color.Red;

            markerLines.Add(line);
        }

        // Удаление всех маркеров
        public void Clear()
        {
            foreach (var line in markerLines)
                plot.Plot.Remove(line);

            markerLines.Clear();

            plot.Refresh();
        }
    }
}