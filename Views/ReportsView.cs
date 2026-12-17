using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using EquipCheckoutMaintenance_System.Exporters;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;
using EquipCheckoutMaintenance_System.Services;
using EquipCheckoutMaintenance_System.Utilities;

namespace EquipCheckoutMaintenance_System
{
    /// <summary>
    /// Admin and Staff: choose a report and filters, see it, then print it or save it as a file.
    /// The screen works with any ReportBase, so a new report needs no change here.
    /// </summary>
    public partial class ReportsView : UserControl, IRefreshable
    {
        private const string MessageTitle = "Reports";
        private const string AllStatuses = "All";
        private const int DefaultDays = 30;

        private readonly ReportManager reportManager;
        private readonly EquipmentManager equipmentManager;
        private readonly List<ReportBase> reports;

        /// <summary>The report on the screen. Printing and exporting use exactly this one.</summary>
        private ReportResult shownReport;

        public ReportsView(ReportManager reportManager, EquipmentManager equipmentManager)
        {
            InitializeComponent();
            this.reportManager = reportManager;
            this.equipmentManager = equipmentManager;

            UiTheme.StyleGrid(PreviewGrid);
            FromDatePicker.Value = AppClock.Today.AddDays(-DefaultDays);
            ToDatePicker.Value = AppClock.Today.AddDays(DefaultDays);

            reports = reportManager.GetReports(Session.CurrentUser);
            foreach (ReportBase report in reports)
            {
                ReportTypeComboBox.Items.Add(report.Title);
            }

            ReportTypeComboBox.SelectedIndex = 0;
        }

        private ReportBase SelectedReport
        {
            get { return reports[ReportTypeComboBox.SelectedIndex]; }
        }

        /// <summary>Loads the filter lists and makes the report again with fresh data.</summary>
        public void RefreshData()
        {
            NamedItemComboBox.Fill(CategoryComboBox, "All Categories",
                equipmentManager.GetCategories(Session.CurrentUser),
                NamedItemComboBox.GetSelectedId(CategoryComboBox));
            NamedItemComboBox.Fill(LocationComboBox, "All Locations",
                equipmentManager.GetLocations(Session.CurrentUser),
                NamedItemComboBox.GetSelectedId(LocationComboBox));
            GenerateReport();
        }

        /// <summary>Each report has its own statuses, and not every report uses dates.</summary>
        private void ReportTypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            FromDatePicker.Enabled = SelectedReport.UsesDates;
            ToDatePicker.Enabled = SelectedReport.UsesDates;

            StatusComboBox.Items.Clear();
            StatusComboBox.Items.Add(AllStatuses);
            StatusComboBox.Items.AddRange(SelectedReport.StatusOptions.ToArray());
            StatusComboBox.SelectedIndex = 0;
            StatusComboBox.Enabled = StatusComboBox.Items.Count > 1;
        }

        private void GeneratePreviewButton_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void GenerateReport()
        {
            ReportFilter filter = new ReportFilter
            {
                FromDate = FromDatePicker.Value.Date,
                ToDate = ToDatePicker.Value.Date,
                CategoryId = NamedItemComboBox.GetSelectedId(CategoryComboBox),
                LocationId = NamedItemComboBox.GetSelectedId(LocationComboBox),
                Status = StatusComboBox.SelectedIndex <= 0 ? null : StatusComboBox.Text
            };
            filter.Description = CategoryComboBox.Text + "  |  " + LocationComboBox.Text +
                (filter.Status == null ? string.Empty : "  |  " + filter.Status);

            try
            {
                shownReport = reportManager.Generate(Session.CurrentUser, SelectedReport, filter);
            }
            catch (BusinessRuleException ex)
            {
                ShowWarning(ex.Message);
                return;
            }

            ShowReport();
        }

        private void ShowReport()
        {
            // Labels treat "&" as a mnemonic prefix, so escape it for display.
            ReportTitleLabel.Text = shownReport.Title.Replace("&", "&&");
            ReportSubtitleLabel.Text = shownReport.Subtitle.Replace("&", "&&");
            PreviewFooterLabel.Text = (shownReport.Rows.Count == 0
                ? "Nothing matches these filters."
                : shownReport.Summary).Replace("&", "&&");

            PreviewGrid.Rows.Clear();
            PreviewGrid.Columns.Clear();
            foreach (ReportColumn column in shownReport.Columns)
            {
                DataGridViewTextBoxColumn gridColumn = new DataGridViewTextBoxColumn
                {
                    HeaderText = column.Header,
                    FillWeight = column.Weight,

                    // A wide report gets a scroll bar instead of cut-off dates.
                    MinimumWidth = column.Weight,
                    SortMode = DataGridViewColumnSortMode.NotSortable
                };
                if (column.IsNumber)
                {
                    gridColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    gridColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                PreviewGrid.Columns.Add(gridColumn);
            }

            foreach (object[] row in shownReport.Rows)
            {
                PreviewGrid.Rows.Add(Array.ConvertAll(row, value => (object)ReportResult.Format(value)));
            }

            PreviewGrid.ClearSelection();
        }

        private void ExportPdfButton_Click(object sender, EventArgs e)
        {
            ExportReport(new PdfReportExporter());
        }

        private void ExportExcelButton_Click(object sender, EventArgs e)
        {
            ExportReport(new ExcelReportExporter());
        }

        private void ExportCsvButton_Click(object sender, EventArgs e)
        {
            ExportReport(new CsvReportExporter());
        }

        // BISAYA: SOLID - D: IReportExporter ang gidawat, busa usa ra ka method para sa PDF, Excel ug CSV.
        //   Ang tulo ka button sa ibabaw magkalahi ra sa kung unsa nga exporter ang ihatag (polymorphism).
        private void ExportReport(IReportExporter exporter)
        {
            if (shownReport == null) return;

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Save the report";
                dialog.Filter = exporter.FileFilter;
                dialog.FileName = shownReport.Title.Replace(" & ", " and ") + " " +
                    AppClock.Today.ToString("yyyy-MM-dd");
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    SaveReport(exporter, dialog.FileName);
                }
            }
        }

        private void SaveReport(IReportExporter exporter, string path)
        {
            try
            {
                exporter.Export(shownReport, path);
                MessageBox.Show("The report was saved:\n" + path, MessageTitle,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BusinessRuleException ex)
            {
                ShowWarning(ex.Message);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                || ex is System.ComponentModel.Win32Exception)
            {
                ShowWarning("The file could not be saved. Close it if it is open in another program, " +
                    "or choose another folder.");
            }
        }

        private void PrintButton_Click(object sender, EventArgs e)
        {
            if (shownReport == null) return;

            try
            {
                using (ReportPrinter printer = new ReportPrinter(shownReport))
                {
                    printer.ShowPreview(this);
                }
            }
            catch (System.Drawing.Printing.InvalidPrinterException)
            {
                ShowWarning("No printer was found on this computer.");
            }
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(message, MessageTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
