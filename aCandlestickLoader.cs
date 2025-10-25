using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockAnalyzer
{
    /// <summary>
    /// Provides functionality to load candlestick data from a file.
    /// </summary>
    public static class aCandlestickLoader
    {
        /// <summary>
        /// Loads a list of candlestick data from the specified file path.
        /// </summary>
        /// <param name="filePath">The path of the file containing candlestick data.</param>
        /// <returns>A list of aCandlestick objects.</returns>
        public static List<aSmartCandlestick> LoadaCandlestick(string filePath)
        {
            // Create a list to hold candlestick data
            var smartCandlesticks = new List<aSmartCandlestick>();

            // Create a StreamReader to read from the specified file
            var reader = new StreamReader(filePath);

            // Read the header line from the file
            var headerLine = reader.ReadLine();

            // Read the file line by line until the end of the file is reached
            while (!reader.EndOfStream)
            {
                // Read the next line from the file
                var line = reader.ReadLine();

                // Split the line into values, removing any empty entries
                var values = line.Split(new char[] { ',', '"' }, StringSplitOptions.RemoveEmptyEntries);

                // Parse the date from the values
                var date = DateTime.ParseExact(values[0], "yyyy-MM-dd", CultureInfo.InvariantCulture);

                // Parse and round the open price
                var open = Math.Round(decimal.Parse(values[1]), 2);

                // Parse and round the high price
                var high = Math.Round(decimal.Parse(values[2]), 2);

                // Parse and round the low price
                var low = Math.Round(decimal.Parse(values[3]), 2);

                // Parse and round the close price
                var close = Math.Round(decimal.Parse(values[4]), 2);

                // Parse the volume
                var volume = ulong.Parse(values[5]);

                // Create a new aCandlestick object with the parsed values
                var smartCandlestick = new aSmartCandlestick(date, open, high, low, close, volume);

                // Add the candlestick object to the list
                smartCandlesticks.Add(smartCandlestick);
            }

            // Return the list of candlestick objects
            return smartCandlesticks;
        }
    }
}
