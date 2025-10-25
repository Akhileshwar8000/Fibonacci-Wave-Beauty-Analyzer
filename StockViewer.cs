using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace StockAnalyzer
{
    public partial class StockViewer : Form
    {
        private StockLoader mainForm;
        private List<aSmartCandlestick> smartCandlesticks;
        private string fileName;
        private bool isSelecting = false; // Flag to indicate if selection is in progress
        private Point startPoint;        // Starting point of the selection
        private int firstCandlestickIndex;
        private int lastCandlestickIndex;
        List<aSmartCandlestick> filteredCandlesticks;
        List<aSmartCandlestick> wave = new List<aSmartCandlestick>();
        decimal topFibonacciLevel;
        decimal bottomFibonacciLevel;
        List<decimal> fibonacciLevel = new List<decimal>();
        private List<LineAnnotation> fibonacciLines = new List<LineAnnotation>();
        


        /// <summary>
        /// Initializes a new instance of the <see cref="StockViewer"/> class.
        /// </summary>
        /// <param name="form">The main form.</param>
        /// <param name="smartCandlesticks">The list of smart candlesticks to display.</param>
        /// <param name="filePath">The file path of the stock data.</param>
        public StockViewer(StockLoader form, List<aSmartCandlestick> smartCandlesticks, string filePath)
        {
            InitializeComponent(); // Initialize the form components
            mainForm = form; // Set the main form reference
            this.smartCandlesticks = smartCandlesticks; // Set the candlestick data
            this.fileName = Path.GetFileNameWithoutExtension(Path.GetFileName(filePath)); // Getting file name without file path and extension
            this.Text = fileName; // Showing file name as the Text for every new form
            dateTimePicker_updateSD.Value = mainForm.GetStartDate();
            dateTimePicker_updateED.Value = mainForm.GetEndDate();
        }

        /// <summary>
        /// Handles the Load event of the StockViewer form.
        /// Loads and displays the filtered candlesticks in the DataGridView and Chart.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        public void StockViewer_Load(object sender, EventArgs e)
        {
            this.filteredCandlesticks = FilteredCandlesticks(smartCandlesticks, dateTimePicker_updateSD, dateTimePicker_updateED); // Get the filtered candlesticks
            chart_Stock.DataSource = filteredCandlesticks; // Bind the filtered candlesticks to the Chart
            NormalizeChart(filteredCandlesticks); // Normalize the Chart
            DrawPeaksAndValleys(filteredCandlesticks);
        }


    private void DrawPeaksAndValleys(List<aSmartCandlestick> filteredCandlesticks)
        {
            // Identify peaks and valleys
            List<int> peaks = FindPeaks(filteredCandlesticks, 2);
            List<int> valleys = FindValleys(filteredCandlesticks, 2);

            // Draw lines for peaks and valleys
            foreach (int peakIndex in peaks)
            {
                DrawHorizontalLineAtPoint(chart_Stock, peakIndex + 1,filteredCandlesticks[peakIndex].High, Color.Blue);
            }
            foreach (int valleyIndex in valleys)
            {
                DrawHorizontalLineAtPoint(chart_Stock, valleyIndex + 1,filteredCandlesticks[valleyIndex].Low, Color.Red);
            }
        }

        /// <summary>
        /// Filters the candlesticks based on the date range specified in the main form.
        /// </summary>
        /// <param name="smartCandlesticks">The list of smart candlesticks to filter.</param>
        /// <param name="startDate">The start date for filtering.</param>
        /// <param name="endDate">The end date for filtering.</param>
        /// <returns>The filtered list of candlesticks.</returns>
        public List<aSmartCandlestick> FilteredCandlesticks(List<aSmartCandlestick> smartCandlesticks, DateTimePicker startDate, DateTimePicker endDate)
        {
            List<aSmartCandlestick> filteredCandlesticks = new List<aSmartCandlestick>(); // Create a list to hold the filtered candlesticks

            foreach (aSmartCandlestick c in smartCandlesticks)
            {
                if (c.Date < startDate.Value) // If the candlestick date is before the start date
                {
                    break; // Exit the loop
                }

                if (c.Date >= startDate.Value && c.Date <= endDate.Value) // If the candlestick date is within the date range
                {
                    filteredCandlesticks.Add(c); // Add the candlestick to the filtered list
                }
            }

            filteredCandlesticks.Reverse(); // Reverse the filtered list
            return filteredCandlesticks; // Return the filtered list
        }

        /// <summary>
        /// Normalizes the Y-axis of the Chart to fit the data.
        /// </summary>
        /// <param name="smartCandlestick">The list of smart candlesticks to normalize.</param>
        public void NormalizeChart(List<aSmartCandlestick> smartCandlesticks)
        {
            decimal minValue = smartCandlesticks.Min(c => new[] { c.High, c.Low, c.Open, c.Close }.Min()); // Get the minimum value among High, Low, Open, Close
            decimal maxValue = smartCandlesticks.Max(c => new[] { c.High, c.Low, c.Open, c.Close }.Max()); // Get the maximum value among High, Low, Open, Close

            int minYValue = (int)(0.98m * minValue); // Calculate the minimum Y-axis value
            int maxYValue = (int)(1.20m * maxValue); // Calculate the maximum Y-axis value

            chart_Stock.ChartAreas[0].AxisY.Interval = (int)((maxValue - minValue) / 4); // Set the Y-axis interval
            chart_Stock.ChartAreas[0].AxisX.Interval = 1;
            chart_Stock.ChartAreas[0].AxisY.Minimum = minYValue; // Set the minimum Y-axis value

            chart_Stock.ChartAreas[0].AxisX.MajorGrid.Enabled = false; // Disable the major grid on the X-axis
            chart_Stock.ChartAreas[0].AxisX.ScrollBar.Enabled = true; // Enable scrolling on the X-axis

            // Set the view size (number of points visible at a time)
            chart_Stock.ChartAreas[0].AxisX.ScaleView.Size = 10;
            chart_Stock.ChartAreas[0].AxisX.ScaleView.Scroll(ScrollType.First); // Scroll to the first point
        }


        private List<int> FindPeaks(List<aSmartCandlestick> smartCandlesticks, int surrounding)
        {
            List<int> peaks = new List<int>();
            for (int i = surrounding; i < smartCandlesticks.Count - surrounding; i++)
            {
                bool isPeak = true;
                for (int j = i - surrounding; j <= i + surrounding; j++)
                {
                    if (j != i && smartCandlesticks[i].High <= smartCandlesticks[j].High)
                    {
                        isPeak = false;
                        break;
                    }
                }
                if (isPeak) peaks.Add(i);
            }
            return peaks;
        }

        private List<int> FindValleys(List<aSmartCandlestick> smartCandlesticks, int surrounding)
        {
            List<int> valleys = new List<int>();
            for (int i = surrounding; i < smartCandlesticks.Count - surrounding; i++)
            {
                bool isValley = true;
                for (int j = i - surrounding; j <= i + surrounding; j++)
                {
                    if (j != i && smartCandlesticks[i].Low >= smartCandlesticks[j].Low)
                    {
                        isValley = false;
                        break;
                    }
                }
                if (isValley) valleys.Add(i);
            }
            return valleys;
        }


        private void DrawHorizontalLineAtPoint(Chart chart, int xIndex, decimal yValue, Color color)
        {
            LineAnnotation line = new LineAnnotation
            {
                AxisX = chart.ChartAreas[0].AxisX,
                AxisY = chart.ChartAreas[0].AxisY,
                X = xIndex - 0.5, // Starting X value
                Y = (double)yValue, // Y-axis position
                Width = 7, // Length of the line (adjust this for desired width)
                Height = 0, // No height since it's horizontal
                LineColor = color,
                LineWidth = 2,
                ClipToChartArea = chart.ChartAreas[0].Name
            };

            chart.Annotations.Add(line);
        }


        /// <summary>
        /// Handles the Click event of the Update button.
        /// Updates the chart with filtered candlesticks based on the date range.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        public void button_Update_Click(object sender, EventArgs e)
        {
            this.filteredCandlesticks = FilteredCandlesticks(smartCandlesticks, dateTimePicker_updateSD, dateTimePicker_updateED); // Get the filtered candlesticks
            chart_Stock.DataSource = filteredCandlesticks; // Bind the filtered candlesticks to the Chart
            NormalizeChart(filteredCandlesticks); // Normalize the Chart
            DrawPeaksAndValleys(filteredCandlesticks);
        }

        private void Chart_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isSelecting = true;
                startPoint = e.Location; // Store the starting point of the selection
            }
        }

        private void Chart_MouseUp(object sender, MouseEventArgs e)
        {
            if (isSelecting)
            {
                isSelecting = false;
                // Convert the selected area to chart X-axis values
                double xStartValue = chart_Stock.ChartAreas[0].AxisX.PixelPositionToValue(startPoint.X);
                double xEndValue = chart_Stock.ChartAreas[0].AxisX.PixelPositionToValue(e.X);
                

                // Ensure xStartValue is less than xEndValue
                if (xStartValue > xEndValue)
                {
                    double temp = xStartValue;
                    xStartValue = xEndValue;
                    xEndValue = temp;
                }

                // Find the nearest candlestick index range
                firstCandlestickIndex = (int)Math.Round(xStartValue - 1);
                lastCandlestickIndex = (int)Math.Round(xEndValue - 1);

                // Get the corresponding dates for the selected candlesticks
                DateTime firstDate = filteredCandlesticks[firstCandlestickIndex].Date;
                DateTime lastDate = filteredCandlesticks[lastCandlestickIndex].Date;

                // Optional: Display the selected range dates (for debugging or feedback)
                label_selectedCandlesticks.Text = $"{firstDate.ToString()} to {lastDate.ToString()}";

                wave.Clear();

                for (int i = firstCandlestickIndex; i <= lastCandlestickIndex; i++)
                {
                    wave.Add(this.filteredCandlesticks[i]);
                }

                if (isValidWave(wave))
                {
                    label_Wave.Text = "It is a valid wave";
                    List<(int, decimal)> totalBeauty = TotalBeauty(wave);
                    label_beautyValue.Text = $"{totalBeauty.Count()}";
                    totalBeauty.Clear();
                    DrawFibonacciLevels(chart_Stock, fibonacciLevel);
                    
                }
                else
                {
                    label_Wave.Text = "It is a invalid wave";
                }
            }
        }

        private List<(int, decimal)> TotalBeauty(List<aSmartCandlestick> wave)
        {
            List<(int, decimal)> totalBeauty = new List<(int, decimal)>();
            foreach (aSmartCandlestick candlestick in wave)
            {
                foreach ((int, decimal) score in Beauty(candlestick))
                {
                    totalBeauty.Add(score);
                }
            }
            return totalBeauty;
        }

        private bool isValidWave(List<aSmartCandlestick> wave)
        {
            bool isValid = true;
            decimal high = wave[0].High;
            decimal low = wave[wave.Count - 1].Low;
            decimal lastHigh = wave[wave.Count - 1].High;
            if (high > low && high > lastHigh)
            {
                
                foreach (aSmartCandlestick candlestick in wave)
                {
                    if (candlestick.High > high || candlestick.Low < low)
                    {
                        isValid = false;
                    }
                }
            }
            else
            {
                List<aSmartCandlestick> reversedWave = wave.AsEnumerable().Reverse().ToList();
                high = reversedWave[0].High;
                low = reversedWave[wave.Count - 1].Low;

                foreach (aSmartCandlestick candlestick in wave)
                {
                    if (candlestick.High > high || candlestick.Low < low)
                    {
                        isValid = false;
                    }
                }
            }
            topFibonacciLevel = high;
            bottomFibonacciLevel = low;
            return isValid;
        }

        private List<(int, decimal)> Beauty(aSmartCandlestick candlestick)
        {
            List<(int, decimal)> beauty = new List<(int, decimal)> ();
            decimal fibLevel0 = bottomFibonacciLevel;
            decimal fibLevel100 = topFibonacciLevel;
            decimal fibLevel23 = (fibLevel100 - fibLevel0) * (decimal)0.236 + fibLevel0;
            decimal fibLevel38 = (fibLevel100 - fibLevel0) * (decimal)0.382 + fibLevel0;
            decimal fibLevel50 = (fibLevel100 - fibLevel0) * (decimal)0.50 + fibLevel0;
            decimal fibLevel62 = (fibLevel100 - fibLevel0) * (decimal)0.628 + fibLevel0;
            decimal fibLevel76 = (fibLevel100 - fibLevel0) * (decimal)0.764 + fibLevel0;
            fibonacciLevel = new List<decimal> {fibLevel0, fibLevel23, fibLevel38, fibLevel50, fibLevel62,fibLevel76, fibLevel100};
            decimal decider = (fibLevel100 - fibLevel0) * (decimal)0.01;

            decimal high = candlestick.High;
            decimal low = candlestick.Low;
            decimal open = candlestick.Open;
            decimal close = candlestick.Close;

            foreach(decimal level in fibonacciLevel)
            {
                if (Math.Abs(level - high) <= decider)
                {
                    beauty.Add((1, level));
                }
                if (Math.Abs(level - low) <= decider)
                {
                    beauty.Add((1, level));
                }
                if (Math.Abs(level - close) <= decider)
                {
                    beauty.Add((1, level));
                }
                if (Math.Abs(level - open) <= decider)
                {
                    beauty.Add((1, level));
                }
            }

            return beauty;
        }

        private void DrawFibonacciLevels(Chart chart, List<decimal> levels)
        {
            // Remove previously drawn Fibonacci lines
            foreach (var line in fibonacciLines)
            {
                chart.Annotations.Remove(line);
            }

            fibonacciLines.Clear(); // Clear the list

            // Draw the new Fibonacci levels
            foreach (var price in levels)
            {
                LineAnnotation line = new LineAnnotation
                {
                    AxisX = chart.ChartAreas[0].AxisX,
                    AxisY = chart.ChartAreas[0].AxisY,
                    X = 0, // Starting X value
                    Y = (double)price, // Y-axis position
                    Width = 10000, // Length of the line (adjust this for desired width)
                    Height = 0, // No height since it's horizontal
                    LineColor = Color.Green,
                    LineDashStyle = ChartDashStyle.Dash,
                    LineWidth = 1,
                    ClipToChartArea = chart.ChartAreas[0].Name
                };

                chart.Annotations.Add(line); // Add new Fibonacci line to chart
                fibonacciLines.Add(line);   // Add the line to the list
            }
        }

       
    }
}
