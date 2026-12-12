
using SignalProcessing.Core;
using System;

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

            return new SingleChannelSignal(signal, (float)frequency);
        }

        public static SingleChannelSignal GenerateLine(
            double k, double b, double frequency, double len)
        {
            int count = (int)(len * frequency + 0.5);
            float[] signal = new float[count];

            for (int i = 0; i < signal.Length; i++)
                signal[i] = (float)(k * i + b);

            return new SingleChannelSignal(signal, (float)frequency);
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

            return new SingleChannelSignal(signal, (float)frequency);
        }
    }
}
