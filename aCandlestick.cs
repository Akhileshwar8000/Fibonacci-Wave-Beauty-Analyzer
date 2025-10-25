using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockAnalyzer
{
    /// <summary>
    /// Represents a single candlestick in stock market data.
    /// </summary>
    public class aCandlestick
    {
        /// <summary>
        /// Gets or sets the date of the candlestick.
        /// </summary>
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the opening price of the candlestick.
        /// </summary>
        public decimal Open { get; set; }

        /// <summary>
        /// Gets or sets the highest price of the candlestick.
        /// </summary>
        public decimal High { get; set; }

        /// <summary>
        /// Gets or sets the lowest price of the candlestick.
        /// </summary>
        public decimal Low { get; set; }

        /// <summary>
        /// Gets or sets the closing price of the candlestick.
        /// </summary>
        public decimal Close { get; set; }

        /// <summary>
        /// Gets or sets the volume of the candlestick.
        /// </summary>
        public ulong Volume { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="aCandlestick"/> class.
        /// </summary>
        /// <param name="date">The date of the candlestick.</param>
        /// <param name="open">The opening price of the candlestick.</param>
        /// <param name="high">The highest price of the candlestick.</param>
        /// <param name="low">The lowest price of the candlestick.</param>
        /// <param name="close">The closing price of the candlestick.</param>
        /// <param name="volume">The volume of the candlestick.</param>
        public aCandlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
        {
            Date = date; // Set the date of the candlestick
            Open = open; // Set the opening price of the candlestick
            High = high; // Set the highest price of the candlestick
            Low = low; // Set the lowest price of the candlestick
            Close = close; // Set the closing price of the candlestick
            Volume = volume; // Set the volume of the candlestick
        }

        /// <summary>
        /// Returns a string that represents the current candlestick.
        /// </summary>
        /// <returns>A string that represents the current candlestick.</returns>
        public override string ToString()
        {
            // Return a string representation of the candlestick
            return $"Date: {Date.ToShortDateString()}, Open: {Open}, High: {High}, Low: {Low}, Close: {Close}, Volume: {Volume}";
        }
    }
}
