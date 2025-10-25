using System;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
using System.Drawing;

namespace StockAnalyzer
{
    /// <summary>
    /// Represents an enhanced candlestick with additional properties and pattern recognition.
    /// </summary>
    public class aSmartCandlestick : aCandlestick
    {
        public decimal Range { get; }
        public decimal BodyRange { get; }
        public decimal TopPrice { get; }
        public decimal BottomPrice { get; }
        public decimal UpperTail { get; }
        public decimal LowerTail { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="aSmartCandlestick"/> class.
        /// </summary>
        /// <param name="date">The date of the candlestick.</param>
        /// <param name="open">The opening price of the candlestick.</param>
        /// <param name="high">The highest price of the candlestick.</param>
        /// <param name="low">The lowest price of the candlestick.</param>
        /// <param name="close">The closing price of the candlestick.</param>
        /// <param name="volume">The volume of the candlestick.</param>
        public aSmartCandlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
            : base(date, open, high, low, close, volume)
        {
            Range = high - low;
            BodyRange = Math.Abs(open - close);
            TopPrice = Math.Max(open, close);
            BottomPrice = Math.Min(open, close);
            UpperTail = high - TopPrice;
            LowerTail = BottomPrice - low;
        }

        /// <summary>
        /// Determines whether the candlestick is bullish.
        /// </summary>
        /// <returns>True if the candlestick is bullish; otherwise, false.</returns>
        public bool IsBullish()
        {
            return Close > Open;
        }

        /// <summary>
        /// Determines whether the candlestick is bearish.
        /// </summary>
        /// <returns>True if the candlestick is bearish; otherwise, false.</returns>
        public bool IsBearish()
        {
            return Close < Open;
        }

        /// <summary>
        /// Determines whether the candlestick is neutral.
        /// </summary>
        /// <returns>True if the candlestick is neutral; otherwise, false.</returns>
        public bool IsNeutral()
        {
            return Math.Abs(Open - Close) <= (Range * 0.10m);
        }

        /// <summary>
        /// Determines whether the candlestick is a Marubozu.
        /// </summary>
        /// <returns>True if the candlestick is a Marubozu; otherwise, false.</returns>
        public bool IsMarubozu()
        {
            return (Open == Low * 1.10m || Open == High * 0.90m) && (Close == High * 1.10m || Close == Low * 0.90m);
        }

        /// <summary>
        /// Determines whether the candlestick is a Hammer.
        /// </summary>
        /// <returns>True if the candlestick is a Hammer; otherwise, false.</returns>
        public bool IsHammer()
        {
            return BodyRange < (Range * 0.33m) && LowerTail > (Range * 0.55m) && UpperTail < (Range * 0.10m);
        }

        /// <summary>
        /// Determines whether the candlestick is a Doji.
        /// </summary>
        /// <returns>True if the candlestick is a Doji; otherwise, false.</returns>
        public bool IsDoji()
        {
            return Math.Abs(Open - Close) < (Range * 0.11m);
        }

        /// <summary>
        /// Determines whether the candlestick is a Dragonfly Doji.
        /// </summary>
        /// <returns>True if the candlestick is a Dragonfly Doji; otherwise, false.</returns>
        public bool IsDragonflyDoji()
        {
            return IsDoji() && UpperTail < (Range * 0.11m) && LowerTail > (Range * 0.55m);
        }

        /// <summary>
        /// Determines whether the candlestick is a Gravestone Doji.
        /// </summary>
        /// <returns>True if the candlestick is a Gravestone Doji; otherwise, false.</returns>
        public bool IsGravestoneDoji()
        {
            return IsDoji() && LowerTail < (Range * 0.11m) && UpperTail > (Range * 0.55m);
        }

        /// <summary>
        /// Returns a string that represents the current candlestick.
        /// </summary>
        /// <returns>A string that represents the current candlestick.</returns>
        public override string ToString()
        {
            return base.ToString() +
                   $", Range: {Range}, BodyRange: {BodyRange}, TopPrice: {TopPrice}, BottomPrice: {BottomPrice}, UpperTail: {UpperTail}, LowerTail: {LowerTail}";
        }
    }
}
