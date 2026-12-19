using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SignalProcessing.Core
{
    /// Маркер пересечения порога в конкретном отсчёте сигнала.
    public sealed class SignalMarker
    {

        /// Индекс отсчёта, начиная с нуля.

        public int SampleIndex { get; }

        /// Направление пересечения.

        public CrossingDirection Direction { get; }


        /// Создаёт маркер пересечения.

        public SignalMarker(
            int sampleIndex,
            CrossingDirection direction)
        {
            if (sampleIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(sampleIndex));

            if (!Enum.IsDefined(typeof(CrossingDirection), direction))
                throw new ArgumentOutOfRangeException(nameof(direction));

            SampleIndex = sampleIndex;
            Direction = direction;
        }
    }
}
