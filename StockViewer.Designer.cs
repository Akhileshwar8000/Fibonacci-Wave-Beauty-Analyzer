namespace StockAnalyzer
{
    partial class StockViewer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chart_Stock = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.aCandlestickBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.button_Update = new System.Windows.Forms.Button();
            this.dateTimePicker_updateED = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_updateSD = new System.Windows.Forms.DateTimePicker();
            this.label_updateStartDate = new System.Windows.Forms.Label();
            this.label_updateEndDate = new System.Windows.Forms.Label();
            this.label_CandlestickSelected = new System.Windows.Forms.Label();
            this.label_selectedCandlesticks = new System.Windows.Forms.Label();
            this.label_Wave = new System.Windows.Forms.Label();
            this.label_Warning = new System.Windows.Forms.Label();
            this.label_Beauty = new System.Windows.Forms.Label();
            this.label_beautyValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.chart_Stock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCandlestickBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // chart_Stock
            // 
            this.chart_Stock.BackColor = System.Drawing.Color.Transparent;
            chartArea1.BackSecondaryColor = System.Drawing.Color.White;
            chartArea1.BorderColor = System.Drawing.Color.Transparent;
            chartArea1.Name = "ChartArea_OHLC";
            this.chart_Stock.ChartAreas.Add(chartArea1);
            this.chart_Stock.DataSource = this.aCandlestickBindingSource;
            this.chart_Stock.Dock = System.Windows.Forms.DockStyle.Top;
            legend1.Enabled = false;
            legend1.Name = "Legend1";
            this.chart_Stock.Legends.Add(legend1);
            this.chart_Stock.Location = new System.Drawing.Point(0, 0);
            this.chart_Stock.Name = "chart_Stock";
            series1.ChartArea = "ChartArea_OHLC";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.CustomProperties = "PriceDownColor=Red, PriceUpColor=Green";
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend1";
            series1.Name = "OHLC";
            series1.XValueMember = "Date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;
            series1.YValueMembers = "High, Low, Open, Close";
            series1.YValuesPerPoint = 4;
            this.chart_Stock.Series.Add(series1);
            this.chart_Stock.Size = new System.Drawing.Size(1126, 596);
            this.chart_Stock.TabIndex = 1;
            this.chart_Stock.Text = "chart_Stock";
            
            this.chart_Stock.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Chart_MouseDown);
            this.chart_Stock.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Chart_MouseUp);
            // 
            // aCandlestickBindingSource
            // 
            this.aCandlestickBindingSource.DataSource = typeof(StockAnalyzer.aCandlestick);
            // 
            // button_Update
            // 
            this.button_Update.Location = new System.Drawing.Point(12, 764);
            this.button_Update.Name = "button_Update";
            this.button_Update.Size = new System.Drawing.Size(473, 23);
            this.button_Update.TabIndex = 2;
            this.button_Update.Text = "Update";
            this.button_Update.UseVisualStyleBackColor = true;
            this.button_Update.Click += new System.EventHandler(this.button_Update_Click);
            // 
            // dateTimePicker_updateED
            // 
            this.dateTimePicker_updateED.Location = new System.Drawing.Point(824, 790);
            this.dateTimePicker_updateED.Name = "dateTimePicker_updateED";
            this.dateTimePicker_updateED.Size = new System.Drawing.Size(290, 22);
            this.dateTimePicker_updateED.TabIndex = 3;
            // 
            // dateTimePicker_updateSD
            // 
            this.dateTimePicker_updateSD.Location = new System.Drawing.Point(824, 765);
            this.dateTimePicker_updateSD.Name = "dateTimePicker_updateSD";
            this.dateTimePicker_updateSD.Size = new System.Drawing.Size(290, 22);
            this.dateTimePicker_updateSD.TabIndex = 4;
            // 
            // label_updateStartDate
            // 
            this.label_updateStartDate.AutoSize = true;
            this.label_updateStartDate.Location = new System.Drawing.Point(617, 771);
            this.label_updateStartDate.Name = "label_updateStartDate";
            this.label_updateStartDate.Size = new System.Drawing.Size(192, 16);
            this.label_updateStartDate.TabIndex = 5;
            this.label_updateStartDate.Text = "Select new start date to update:";
            // 
            // label_updateEndDate
            // 
            this.label_updateEndDate.AutoSize = true;
            this.label_updateEndDate.Location = new System.Drawing.Point(617, 796);
            this.label_updateEndDate.Name = "label_updateEndDate";
            this.label_updateEndDate.Size = new System.Drawing.Size(190, 16);
            this.label_updateEndDate.TabIndex = 7;
            this.label_updateEndDate.Text = "Select new end date to update:";
            // 
            // label_CandlestickSelected
            // 
            this.label_CandlestickSelected.AutoSize = true;
            this.label_CandlestickSelected.Location = new System.Drawing.Point(12, 615);
            this.label_CandlestickSelected.Name = "label_CandlestickSelected";
            this.label_CandlestickSelected.Size = new System.Drawing.Size(633, 16);
            this.label_CandlestickSelected.TabIndex = 8;
            this.label_CandlestickSelected.Text = "Left-click to select starting candlestick and move and leave at the candlestick y" +
    "ou want to select at the end:";
            // 
            // label_selectedCandlesticks
            // 
            this.label_selectedCandlesticks.AutoSize = true;
            this.label_selectedCandlesticks.Location = new System.Drawing.Point(652, 614);
            this.label_selectedCandlesticks.Name = "label_selectedCandlesticks";
            this.label_selectedCandlesticks.Size = new System.Drawing.Size(0, 16);
            this.label_selectedCandlesticks.TabIndex = 9;
            // 
            // label_Wave
            // 
            this.label_Wave.AutoSize = true;
            this.label_Wave.Location = new System.Drawing.Point(15, 635);
            this.label_Wave.Name = "label_Wave";
            this.label_Wave.Size = new System.Drawing.Size(0, 16);
            this.label_Wave.TabIndex = 10;
            // 
            // label_Warning
            // 
            this.label_Warning.AutoSize = true;
            this.label_Warning.Location = new System.Drawing.Point(15, 599);
            this.label_Warning.Name = "label_Warning";
            this.label_Warning.Size = new System.Drawing.Size(591, 16);
            this.label_Warning.TabIndex = 11;
            this.label_Warning.Text = "WARNING: DO NOT DRAG OUTSIDE FORM AS IT CREATES OUT OF POSITION AREA ERROR";
            // 
            // label_Beauty
            // 
            this.label_Beauty.AutoSize = true;
            this.label_Beauty.Location = new System.Drawing.Point(12, 711);
            this.label_Beauty.Name = "label_Beauty";
            this.label_Beauty.Size = new System.Drawing.Size(68, 16);
            this.label_Beauty.TabIndex = 12;
            this.label_Beauty.Text = "BEAUTY: ";
            // 
            // label_beautyValue
            // 
            this.label_beautyValue.AutoSize = true;
            this.label_beautyValue.Location = new System.Drawing.Point(87, 710);
            this.label_beautyValue.Name = "label_beautyValue";
            this.label_beautyValue.Size = new System.Drawing.Size(0, 16);
            this.label_beautyValue.TabIndex = 13;
            // 
            // StockViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1126, 824);
            this.Controls.Add(this.label_beautyValue);
            this.Controls.Add(this.label_Beauty);
            this.Controls.Add(this.label_Warning);
            this.Controls.Add(this.label_Wave);
            this.Controls.Add(this.label_selectedCandlesticks);
            this.Controls.Add(this.label_CandlestickSelected);
            this.Controls.Add(this.label_updateEndDate);
            this.Controls.Add(this.label_updateStartDate);
            this.Controls.Add(this.dateTimePicker_updateSD);
            this.Controls.Add(this.dateTimePicker_updateED);
            this.Controls.Add(this.button_Update);
            this.Controls.Add(this.chart_Stock);
            this.Name = "StockViewer";
            this.Load += new System.EventHandler(this.StockViewer_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart_Stock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCandlestickBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.BindingSource aCandlestickBindingSource;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_Stock;
        private System.Windows.Forms.Button button_Update;
        private System.Windows.Forms.DateTimePicker dateTimePicker_updateED;
        private System.Windows.Forms.DateTimePicker dateTimePicker_updateSD;
        private System.Windows.Forms.Label label_updateStartDate;
        private System.Windows.Forms.Label label_updateEndDate;
        private System.Windows.Forms.Label label_CandlestickSelected;
        private System.Windows.Forms.Label label_selectedCandlesticks;
        private System.Windows.Forms.Label label_Wave;
        private System.Windows.Forms.Label label_Warning;
        private System.Windows.Forms.Label label_Beauty;
        private System.Windows.Forms.Label label_beautyValue;
    }
}