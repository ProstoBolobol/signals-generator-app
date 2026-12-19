using SignalProcessing.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SignalGenerator.App
{
    internal static class Tools
    {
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