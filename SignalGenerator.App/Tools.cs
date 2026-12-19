using SignalProcessing.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalGenerator.App
{
    internal static class Tools
    {
        public static SingleChannelSignal GenerateSinus(
            double phase, double period, double frequency, double len)
        {
            int count = (int)(len * frequency + 0.5);
            float[] signal = new float[count];

            for (int i = 0; i < signal.Length; i++)
            {
                signal[i] = (float)Math.Sin(
                    2 * Math.PI * (i / frequency + phase) / period);
            }

            return new SingleChannelSignal(
                signal, (float)frequency);
        }

        public static SingleChannelSignal GenerateLine(
            double k, double b, double frequency, double len)
        {
            int count = (int)(len * frequency + 0.5);
            float[] signal = new float[count];

            for (int i = 0; i < signal.Length; i++)
                signal[i] = (float)(k * i + b);

            return new SingleChannelSignal(
                signal, (float)frequency);
        }

        public static SingleChannelSignal GenerateNoise(
            double amplitude, double frequency, double len)
        {
            int count = (int)(len * frequency + 0.5);
            float[] signal = new float[count];
            Random rnd = new Random();

            for (int i = 0; i < signal.Length; i++)
                signal[i] = (float)(
                    rnd.NextDouble() * amplitude - amplitude / 2);

            return new SingleChannelSignal(
                signal, (float)frequency);
        }

        public static SingleChannelSignal GenerateSum(
            List<SingleChannelSignal> dataList)
        {
            if (dataList.Count == 0)
                return null;

            float frequency = dataList.First().Frequency;

            foreach (SingleChannelSignal data in dataList)
            {
                if (Math.Abs(frequency - data.Frequency) > 1E-6)
                    return null;
            }

            int maxLength = dataList.Max(l => l.Data.Length);
            float[] newSignal = new float[maxLength];

            foreach (SingleChannelSignal data in dataList)
            {
                for (int i = 0; i < data.Data.Length; i++)
                    newSignal[i] += data.Data[i];
            }

            return new SingleChannelSignal(
                newSignal, frequency);
        }

        public static SingleChannelSignal GenerateConcat(
            List<SingleChannelSignal> dataList)
        {
            if (dataList.Count == 0)
                return null;

            float frequency = dataList.First().Frequency;

            foreach (SingleChannelSignal data in dataList)
            {
                if (frequency != data.Frequency)
                    return null;
            }

            float[] newSignal = dataList.First().Data.ToArray();

            foreach (SingleChannelSignal data in dataList.Skip(1))
                newSignal = newSignal.Concat(data.Data).ToArray();

            return new SingleChannelSignal(
                newSignal, frequency);
        }
    }
}