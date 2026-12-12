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
                data.TimeTicks,
                data.Signal);

            plottedSignals.Add(plot);

            WpfPlot1.Plot.AxisAuto();
            WpfPlot1.Refresh();
        }

        private void Button_Sin(object sender, RoutedEventArgs e)
        {
            double len = double.Parse(
                lengthField.Text, CultureInfo.InvariantCulture);

            float frequency = float.Parse(
                frequencyField.Text, CultureInfo.InvariantCulture);

            float period = float.Parse(
                periodField.Text, CultureInfo.InvariantCulture);

            float phase = float.Parse(
                phaseField.Text, CultureInfo.InvariantCulture);

            SineParameters parameters = new SineParameters
            {
                Period = period,
                Phase = phase,
                Amplitude = 1
            };

            ISignalGenerator generator =
                SignalGeneratorFactory.Create(parameters);

            SamplingParameters sampling =
                new SamplingParameters(frequency, (float)len);

            addSignal(generator.Generate(sampling));
        }

        private void Button_Line(object sender, RoutedEventArgs e)
        {
            double len = double.Parse(
                lengthField.Text, CultureInfo.InvariantCulture);

            float frequency = float.Parse(
                frequencyField.Text, CultureInfo.InvariantCulture);

            float k = float.Parse(
                kField.Text, CultureInfo.InvariantCulture);

            float b = float.Parse(
                bField.Text, CultureInfo.InvariantCulture);

            LineParameters parameters = new LineParameters
            {
                K = k,
                B = b
            };

            ISignalGenerator generator =
                SignalGeneratorFactory.Create(parameters);

            SamplingParameters sampling =
                new SamplingParameters(frequency, (float)len);

            addSignal(generator.Generate(sampling));
        }

        private void Button_Noise(object sender, RoutedEventArgs e)
        {
            double len = double.Parse(
                lengthField.Text, CultureInfo.InvariantCulture);

            float frequency = float.Parse(
                frequencyField.Text, CultureInfo.InvariantCulture);

            float amplitude = float.Parse(
                amplitudeField.Text, CultureInfo.InvariantCulture);

            NoiseParameters parameters = new NoiseParameters
            {
                Range = amplitude
            };

            ISignalGenerator generator =
                SignalGeneratorFactory.Create(parameters);

            SamplingParameters sampling =
                new SamplingParameters(frequency, (float)len);

            addSignal(generator.Generate(sampling));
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
                    SingleChannelSignalWriter.SignalWriter(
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
                    SingleChannelSignalReader.SignalReader(filePath));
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

            float[] floatData = Array.ConvertAll(
                last.Signal, x => (float)x);

            float[] filtered = OfflineFilter.Filter(
                floatData, windowSize);

            double[] filteredDouble = Array.ConvertAll(
                filtered, x => (double)x);

            addSignal(new SingleChannelSignal(
                last.Frequency, filteredDouble));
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

            float[] floatData = Array.ConvertAll(
                last.Signal, x => (float)x);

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

            double[] filteredDouble = Array.ConvertAll(
                result.ToArray(), x => (double)x);

            addSignal(new SingleChannelSignal(
                last.Frequency, filteredDouble));
        }
    }
}