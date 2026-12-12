
using Microsoft.Win32;
using SignalProcessing.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace SignalGenerator.App
{
    public partial class MainWindow : Window
    {
        private List<SingleChannelSignal> dataList =
            new List<SingleChannelSignal>();

        private List<ScottPlot.Plottable.ScatterPlot> plottedSignals =
            new List<ScottPlot.Plottable.ScatterPlot>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void addSignal(SingleChannelSignal data)
        {
            dataList.Add(data);

            var plot = WpfPlot1.Plot.AddScatter(
                Array.ConvertAll(data.TimeTicks, x => (double)x),
                Array.ConvertAll(data.Data, x => (double)x));

            plottedSignals.Add(plot);

            WpfPlot1.Plot.AxisAuto();
            WpfPlot1.Refresh();
        }

        private void Button_Sin(object sender, RoutedEventArgs e)
        {
            double len = double.Parse(
                lengthField.Text, CultureInfo.InvariantCulture);

            double frequency = double.Parse(
                frequencyField.Text, CultureInfo.InvariantCulture);

            double period = double.Parse(
                periodField.Text, CultureInfo.InvariantCulture);

            double phase = double.Parse(
                phaseField.Text, CultureInfo.InvariantCulture);

            addSignal(Tools.GenerateSinus(
                phase, period, frequency, len));
        }

        private void Button_Line(object sender, RoutedEventArgs e)
        {
            double len = double.Parse(
                lengthField.Text, CultureInfo.InvariantCulture);

            double frequency = double.Parse(
                frequencyField.Text, CultureInfo.InvariantCulture);

            double k = double.Parse(
                kField.Text, CultureInfo.InvariantCulture);

            double b = double.Parse(
                bField.Text, CultureInfo.InvariantCulture);

            addSignal(Tools.GenerateLine(k, b, frequency, len));
        }

        private void Button_Noise(object sender, RoutedEventArgs e)
        {
            double len = double.Parse(
                lengthField.Text, CultureInfo.InvariantCulture);

            double frequency = double.Parse(
                frequencyField.Text, CultureInfo.InvariantCulture);

            float amplitude = float.Parse(
                amplitudeField.Text, CultureInfo.InvariantCulture);

            addSignal(Tools.GenerateNoise(amplitude, frequency, len));
        }

        private void Button_Sum(object sender, RoutedEventArgs e)
        {
            try
            {
                SingleChannelSignal result = SignalOperations.Sum(dataList);
                addSignal(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сложения");
            }
        }

        private void Button_Concat(object sender, RoutedEventArgs e)
        {
            try
            {
                SingleChannelSignal result = SignalOperations.Concat(dataList);
                addSignal(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка объединения");
            }
        }

        private void Button_Clear(object sender, RoutedEventArgs e)
        {
            dataList.Clear();
            plottedSignals.Clear();

            WpfPlot1.Plot.Clear();
            WpfPlot1.Refresh();
        }

        private void Button_Delete(object sender, RoutedEventArgs e)
        {
            if (dataList.Count > 0 && plottedSignals.Count > 0)
            {
                int lastIndex = plottedSignals.Count - 1;

                WpfPlot1.Plot.Remove(plottedSignals[lastIndex]);

                plottedSignals.RemoveAt(lastIndex);
                dataList.RemoveAt(dataList.Count - 1);

                WpfPlot1.Plot.AxisAuto();
                WpfPlot1.Refresh();
            }
        }

        private void Button_Writer(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();

            saveFileDialog.Filter = "csv-файл (*.csv)|*.csv";
            saveFileDialog.FileName = "MySignal";
            saveFileDialog.DefaultExt = "csv";

            if (saveFileDialog.ShowDialog() == true)
            {
                string filePath = saveFileDialog.FileName;

                if (dataList.Count != 0)
                {
                    SingleChannelSignalWriter.Write(
                        dataList.Last(), filePath);
                }
            }
        }

        private void Button_Reader(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myDialog = new OpenFileDialog();

            myDialog.Filter = "csv-файл (*.csv)|*.csv";
            myDialog.CheckFileExists = true;
            myDialog.Multiselect = false;

            if (myDialog.ShowDialog() == true)
            {
                string filePath = myDialog.FileName;

                addSignal(
                    SingleChannelSignalReader.Read(filePath));
            }
        }

        private void Button_OfflineFilter_Click(
            object sender, RoutedEventArgs e)
        {
            if (dataList.Count == 0)
            {
                MessageBox.Show("Нет сигналов для фильтрации", "Ошибка");
                return;
            }

            if (!double.TryParse(
                filterWindowField.Text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double rawWindow))
            {
                MessageBox.Show(
                    "Введите корректное число в поле «Окно»", "Ошибка");
                return;
            }

            int windowSize = (int)Math.Round(rawWindow);

            if (windowSize < 1)
                windowSize = 1;

            if (windowSize % 2 == 0)
                windowSize++;

            SingleChannelSignal last = dataList.Last();

            float[] floatData = last.Data;

            float[] filtered = OfflineFilter.Filter(
                floatData, windowSize);

            double[] filteredDouble = filtered
                .Select(x => (double)x)
                .ToArray();

            float[] filteredFloat = Array.ConvertAll(
                filteredDouble, x => (float)x);

            addSignal(new SingleChannelSignal(
                filteredFloat, last.Frequency));
        }

        private void Button_OnlineFilter_Click(
            object sender, RoutedEventArgs e)
        {
            if (dataList.Count == 0)
            {
                MessageBox.Show("Нет сигналов для фильтрации", "Ошибка");
                return;
            }

            if (!double.TryParse(
                filterWindowField.Text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out double rawWindow))
            {
                MessageBox.Show(
                    "Введите корректное число в поле «Окно»", "Ошибка");
                return;
            }

            int windowSize = (int)Math.Round(rawWindow);

            if (windowSize < 1)
                windowSize = 1;

            const int chunkSize = 7;

            SingleChannelSignal last = dataList.Last();

            float[] floatData = last.Data;

            OnlineFilter filter = new OnlineFilter(windowSize);

            List<float> result = new List<float>(floatData.Length);

            for (int start = 0;
                 start < floatData.Length;
                 start += chunkSize)
            {
                float[] chunk = floatData
                    .Skip(start)
                    .Take(chunkSize)
                    .ToArray();

                result.AddRange(filter.Filter(chunk));
            }

            float[] filteredFloat = result
                .Select(x => (float)x)
                .ToArray();

            addSignal(new SingleChannelSignal(
                filteredFloat, last.Frequency));
        }
    }
}
