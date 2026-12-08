using System;
using System.Windows.Forms;

namespace EquipCheckoutMaintenance_System
{
    public partial class ReportsView : UserControl
    {
        public ReportsView()
        {
            InitializeComponent();
            UiTheme.StyleGrid(PreviewGrid);
            UiTheme.SelectFirstItem(ReportTypeComboBox, CategoryComboBox, LocationComboBox, StatusComboBox);
            LoadSampleRows();
        }

        /// <summary>Placeholder rows so the layout can be previewed at runtime.</summary>
        private void LoadSampleRows()
        {
            PreviewGrid.Rows.Add("Cameras & Photography", "38", "27", "8", "2", "1", "1,284,500.00");
            PreviewGrid.Rows.Add("Laptops & Computers", "64", "41", "18", "3", "2", "2,176,000.00");
            PreviewGrid.Rows.Add("Audio Equipment", "42", "35", "4", "1", "2", "318,750.00");
            PreviewGrid.Rows.Add("Projectors & Displays", "22", "17", "4", "1", "0", "462,000.00");
            PreviewGrid.Rows.Add("Lab Instruments", "45", "39", "4", "1", "1", "297,600.00");
            PreviewGrid.Rows.Add("Power Tools", "19", "14", "2", "1", "2", "143,500.00");
            PreviewGrid.Rows.Add("Networking", "18", "13", "2", "0", "3", "130,000.00");
        }

        private void GeneratePreviewButton_Click(object sender, EventArgs e)
        {
            // UI stub: report generation to be connected to the backend later.
        }

        private void ExportPdfButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void ExportExcelButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void ExportCsvButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }

        private void PrintButton_Click(object sender, EventArgs e)
        {
            // UI stub.
        }
    }
}
