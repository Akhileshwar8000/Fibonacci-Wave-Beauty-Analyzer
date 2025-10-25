using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockAnalyzer
{
    public partial class StockLoader : Form
    {
        public StockLoader()
        {
            InitializeComponent(); // Initialize the form components
        }

        /// <summary>
        /// Handles the click event for the 'Load Data' button.
        /// Opens a file dialog, loads candlestick data, and shows the StockViewer form.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void button_loadData_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog(); // Create a new file dialog
            openFileDialog.Multiselect = true; // Selecting the property of openFileDialog multiselect to true
            openFileDialog.ShowDialog(); // Show the file dialog to the user
            foreach (string filePath in openFileDialog.FileNames) // Iterating through every filepath selected by the user
            {

                var smartCandlesticks = new List<aSmartCandlestick>(); // Create a list to hold candlestick data
                smartCandlesticks = aCandlestickLoader.LoadaCandlestick(filePath); // Load candlestick data from the selected file

                StockViewer stockViewer = new StockViewer(this, smartCandlesticks, filePath); // Create a new StockViewer form and pass the current form, candlestick data and filepath
                stockViewer.Show(); // Show the StockViewer form
            }
        }

        /// <summary>
        /// Gets the start date from the DateTimePicker control.
        /// </summary>
        /// <returns>The DateTimePicker control for the start date.</returns>
        public DateTime GetStartDate()
        {
            return dateTimePicker_startDate.Value; // Return the DateTimePicker control for the start date
        }

        /// <summary>
        /// Gets the end date from the DateTimePicker control.
        /// </summary>
        /// <returns>The DateTimePicker control for the end date.</returns>
        public DateTime GetEndDate()
        {
            return dateTimePicker_endDate.Value; // Return the DateTimePicker control for the end date
        }

        /// <summary>
        /// Handles the Load event of the StockLoader form.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">An EventArgs that contains the event data.</param>
        private void StockLoader_Load(object sender, EventArgs e)
        {
            // This method is intentionally left empty.
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {

        }
    }
}
