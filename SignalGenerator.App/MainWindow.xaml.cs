using Microsoft.Win32;
using SignalProcessing.Core;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SignalGenerator.App
{
    public enum SignalType
    {
        Sine,
        Line,
        Noise
    }

    public partial class MainWindow : Window
    {
        private List<SingleChannelSignal> dataList =
            new List<SingleChannelSignal>();

        private List<ScottPlot.Plottable.ScatterPlot> plottedSignals =
            new List<ScottPlot.Plottable.ScatterPlot>();

        private SignalMarkerRenderer markerRenderer;
        private ThresholdAnalyzer thresholdAnalyzer;

        public MainWindow()
        {
            InitializeComponent();

            markerRenderer = new SignalMarkerRenderer(WpfPlot1);

            thresholdAnalyzer = new ThresholdAnalyzer();

            thresholdAnalyzer.MarkerDetected +=
                ThresholdAnalyzer_MarkerDetected;

            SignalTypeComboBox.ItemsSource =
                Enum.GetValues(typeof(SignalType));

            SignalTypeComboBox.SelectedIndex = 0;
        }

        // Добавление сигнала на график
        private void addSignal(SingleChannelSignal data)
        {
            markerRenderer.Clear();

            dataList.Add(data);

            double[] time = Array.ConvertAll(
                data.TimeTicks, x => (double)x);

            double[] values = Array.ConvertAll(
                data.Data, x => (double)x);

            var plot = WpfPlot1.Plot.AddScatter(time, values);

            plottedSignals.Add(plot);

            WpfPlot1.Plot.AxisAuto();
            WpfPlot1.Refresh();
        }

        // Проверка и чтение числовых значений
        private bool TryReadFloat(
            string text,
            string fieldName,
            out float value)
        {
            if (!float.TryParse(
                text,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value)
                || float.IsNaN(value)
                || float.IsInfinity(value))
            {
                MessageBox.Show(
                    "Введите корректное число в поле «" +
                    fieldName + "».",
                    "Ошибка");

                return false;
            }

            return true;
        }

        // Переключение панелей параметров
        private void SignalTypeComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (SignalTypeComboBox.SelectedItem == null)
                return;

            SignalType type =
                (SignalType)SignalTypeComboBox.SelectedItem;

            SinePanel.Visibility =
                type == SignalType.Sine
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            LinePanel.Visibility =
                type == SignalType.Line
                    ? Visibility.Visible
                    : Visibility.Collapsed;

            NoisePanel.Visibility =
                type == SignalType.Noise
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        // Чтение параметров выбранного генератора
        private GeneratorParameters ReadParameters(SignalType type)
        {
            switch (type)
            {
                case SignalType.Sine:

                    if (!TryReadFloat(
                        periodField.Text, "Период", out float period))
                        return null;

                    if (!TryReadFloat(
                        phaseField.Text, "Фаза", out float phase))
                        return null;

                    if (!TryReadFloat(
                        amplitudeField.Text, "Амплитуда", out float amplitude))
                        return null;

                    return new SineParameters
                    {
                        Period = period,
                        Phase = phase,
                        Amplitude = amplitude
                    };

                case SignalType.Line:

                    if (!TryReadFloat(
                        kField.Text, "K", out float k))
                        return null;

                    if (!TryReadFloat(
                        bField.Text, "B", out float b))
                        return null;

                    return new LineParameters
                    {
                        K = k,
                        B = b
                    };

                case SignalType.Noise:

                    if (!TryReadFloat(
                        rangeField.Text, "Размах шума", out float range))
                        return null;

                    return new NoiseParameters
                    {
                        Range = range
                    };

                default:

                    MessageBox.Show("Неизвестный тип сигнала");

                    return null;
            }
        }

        // Генерация сигнала через фабрику
        private void Button_Generate_Click(
            object sender, RoutedEventArgs e)
        {
            if (SignalTypeComboBox.SelectedItem == null)
                return;

            if (!TryReadFloat(
                frequencyField.Text,
                "Частота квантования",
                out float samplingRate))
                return;

            if (!TryReadFloat(
                lengthField.Text,
                "Длительность",
                out float duration))
                return;

            SignalType selectedType =
                (SignalType)SignalTypeComboBox.SelectedItem;

            GeneratorParameters parameters =
                ReadParameters(selectedType);

            if (parameters == null)
                return;

            try
            {
                ISignalGenerator generator =
                    SignalGeneratorFactory.Create(parameters);

                SingleChannelSignal signal = generator.Generate(
                    new SamplingParameters(samplingRate, duration));

                addSignal(signal);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(
                    "Некорректное значение параметра: " +
                    ex.ParamName,
                    "Ошибка генерации");
            }
            catch (NotSupportedException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка генерации");
            }
        }

        // Сложение сигналов
        private void Button_Sum(object sender, RoutedEventArgs e)
        {
            SingleChannelSignal result =
                Tools.GenerateSum(dataList);

            if (result == null)
            {
                MessageBox.Show("Сигналы недопустимые");
            }
            else
            {
                addSignal(result);
            }
        }

        // Склеивание сигналов
        private void Button_Concat(object sender, RoutedEventArgs e)
        {
            SingleChannelSignal result =
                Tools.GenerateConcat(dataList);

            if (result == null)
            {
                MessageBox.Show("Сигналы недопустимые");
            }
            else
            {
                addSignal(result);
            }
        }

        // Очистка графика
        private void Button_Clear(object sender, RoutedEventArgs e)
        {
            markerRenderer.Clear();

            dataList.Clear();
            plottedSignals.Clear();

            WpfPlot1.Plot.Clear();
            WpfPlot1.Refresh();
        }

        // Удаление последнего сигнала
        private void Button_Delete(object sender, RoutedEventArgs e)
        {
            if (dataList.Count > 0 && plottedSignals.Count > 0)
            {
                markerRenderer.Clear();

                int lastIndex = plottedSignals.Count - 1;

                WpfPlot1.Plot.Remove(plottedSignals[lastIndex]);

                plottedSignals.RemoveAt(lastIndex);
                dataList.RemoveAt(dataList.Count - 1);

                WpfPlot1.Plot.AxisAuto();
                WpfPlot1.Refresh();
            }
        }

        // Сохранение сигнала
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

        // Загрузка сигнала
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

        // Офлайн-фильтрация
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
                out double rawWindow)
                || double.IsNaN(rawWindow)
                || double.IsInfinity(rawWindow))
            {
                MessageBox.Show(
                    "Введите корректное число в поле «Окно»",
                    "Ошибка");
                return;
            }

            int windowSize = (int)Math.Round(rawWindow);

            if (windowSize < 1)
                windowSize = 1;

            if (windowSize % 2 == 0)
                windowSize++;

            SingleChannelSignal last = dataList.Last();

            float[] filtered = OfflineFilter.Filter(
                last.Data, windowSize);

            addSignal(new SingleChannelSignal(
                filtered, last.Frequency));
        }

        // Онлайн-фильтрация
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
                out double rawWindow)
                || double.IsNaN(rawWindow)
                || double.IsInfinity(rawWindow))
            {
                MessageBox.Show(
                    "Введите корректное число в поле «Окно»",
                    "Ошибка");
                return;
            }

            int windowSize = (int)Math.Round(rawWindow);

            if (windowSize < 1)
                windowSize = 1;

            const int chunkSize = 7;

            SingleChannelSignal last = dataList.Last();

            float[] floatData = last.Data;

            OnlineFilter filter = new OnlineFilter(windowSize);

            List<float> result =
                new List<float>(floatData.Length);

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

            addSignal(new SingleChannelSignal(
                result.ToArray(), last.Frequency));
        }

        // Обработка обнаруженного маркера
        private void ThresholdAnalyzer_MarkerDetected(
            object sender,
            MarkerDetectedEventArgs e)
        {
            markerRenderer.AddMarker(
                e.Marker,
                e.Signal.Frequency);
        }

        // Анализ последнего сигнала
        private void Button_Analyze_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (dataList.Count == 0)
            {
                MessageBox.Show("Нет сигналов для анализа");
                return;
            }

            if (!TryReadFloat(
                thresholdField.Text,
                "Порог",
                out float threshold))
                return;

            SingleChannelSignal signal = dataList.Last();

            markerRenderer.Clear();

            SignalAnalysisResult result =
                thresholdAnalyzer.Analyze(signal, threshold);

            WpfPlot1.Refresh();

            MessageBox.Show(
                "Найдено пересечений: " + result.Markers.Count);
        }
    }
}