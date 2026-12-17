using System;
using System.IO;
using System.IO.Compression;
using System.Xml;
using EquipCheckoutMaintenance_System.Interfaces;
using EquipCheckoutMaintenance_System.Models;

namespace EquipCheckoutMaintenance_System.Exporters
{
    // BISAYA: Ni-implement sa IReportExporter. SOLID - S: ang pag-save isip Excel (.xlsx) ra iyang trabaho.
    /// <summary>
    /// Saves a report as an Excel workbook. An .xlsx file is a zip file with small XML files in it,
    /// so no extra library is needed.
    /// </summary>
    public class ExcelReportExporter : IReportExporter
    {
        private const string MainNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
        private const string RelationNamespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
        private const string PackageNamespace = "http://schemas.openxmlformats.org/package/2006/";

        // Positions in the list of cell styles (see the cellXfs part below).
        private const int NormalStyle = 0;
        private const int BoldStyle = 1;
        private const int MoneyStyle = 2;
        private const int DateStyle = 3;

        public string FileFilter
        {
            get { return "Excel workbook (*.xlsx)|*.xlsx"; }
        }

        public void Export(ReportResult report, string path)
        {
            using (FileStream file = new FileStream(path, FileMode.Create))
            using (ZipArchive zip = new ZipArchive(file, ZipArchiveMode.Create))
            {
                // The first four files are the same for every workbook with one sheet.
                AddText(zip, "[Content_Types].xml",
                    "<Types xmlns=\"" + PackageNamespace + "content-types\">" +
                    "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/>" +
                    "<Default Extension=\"xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/>" +
                    "<Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/>" +
                    "<Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/>" +
                    "</Types>");
                AddText(zip, "_rels/.rels",
                    "<Relationships xmlns=\"" + PackageNamespace + "relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"" + RelationNamespace + "/officeDocument\" Target=\"xl/workbook.xml\"/>" +
                    "</Relationships>");
                AddText(zip, "xl/workbook.xml",
                    "<workbook xmlns=\"" + MainNamespace + "\" xmlns:r=\"" + RelationNamespace + "\">" +
                    "<sheets><sheet name=\"Report\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                AddText(zip, "xl/_rels/workbook.xml.rels",
                    "<Relationships xmlns=\"" + PackageNamespace + "relationships\">" +
                    "<Relationship Id=\"rId1\" Type=\"" + RelationNamespace + "/worksheet\" Target=\"worksheets/sheet1.xml\"/>" +
                    "<Relationship Id=\"rId2\" Type=\"" + RelationNamespace + "/styles\" Target=\"styles.xml\"/>" +
                    "</Relationships>");
                AddText(zip, "xl/styles.xml",
                    "<styleSheet xmlns=\"" + MainNamespace + "\">" +
                    "<fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font>" +
                    "<font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font></fonts>" +
                    "<fills count=\"2\"><fill><patternFill patternType=\"none\"/></fill>" +
                    "<fill><patternFill patternType=\"gray125\"/></fill></fills>" +
                    "<borders count=\"1\"><border/></borders>" +
                    "<cellStyleXfs count=\"1\"><xf/></cellStyleXfs>" +
                    "<cellXfs count=\"4\"><xf/><xf fontId=\"1\" applyFont=\"1\"/>" +
                    "<xf numFmtId=\"4\" applyNumberFormat=\"1\"/><xf numFmtId=\"14\" applyNumberFormat=\"1\"/></cellXfs>" +
                    "</styleSheet>");

                using (Stream stream = zip.CreateEntry("xl/worksheets/sheet1.xml").Open())
                using (XmlWriter writer = XmlWriter.Create(stream))
                {
                    WriteSheet(writer, report);
                }
            }
        }

        private static void WriteSheet(XmlWriter writer, ReportResult report)
        {
            writer.WriteStartElement("worksheet", MainNamespace);

            writer.WriteStartElement("cols", MainNamespace);
            for (int i = 0; i < report.Columns.Count; i++)
            {
                writer.WriteStartElement("col", MainNamespace);
                writer.WriteAttributeString("min", XmlConvert.ToString(i + 1));
                writer.WriteAttributeString("max", XmlConvert.ToString(i + 1));
                writer.WriteAttributeString("width", XmlConvert.ToString(Math.Max(12, report.Columns[i].Weight / 5)));
                writer.WriteAttributeString("customWidth", "1");
                writer.WriteEndElement();
            }

            writer.WriteEndElement();

            writer.WriteStartElement("sheetData", MainNamespace);
            WriteRow(writer, BoldStyle, report.Title);
            WriteRow(writer, NormalStyle, report.Subtitle);
            WriteRow(writer, BoldStyle, report.Columns.ConvertAll(column => (object)column.Header).ToArray());
            foreach (object[] row in report.Rows)
            {
                WriteRow(writer, NormalStyle, row);
            }

            WriteRow(writer, BoldStyle, report.Summary);
            writer.WriteEndElement();

            writer.WriteEndElement();
        }

        private static void WriteRow(XmlWriter writer, int textStyle, params object[] values)
        {
            writer.WriteStartElement("row", MainNamespace);
            foreach (object value in values)
            {
                WriteCell(writer, value, textStyle);
            }

            writer.WriteEndElement();
        }

        /// <summary>Numbers and dates are saved as numbers, so Excel can add and sort them.</summary>
        private static void WriteCell(XmlWriter writer, object value, int textStyle)
        {
            writer.WriteStartElement("c", MainNamespace);
            if (value is int)
            {
                WriteNumber(writer, XmlConvert.ToString((int)value), NormalStyle);
            }
            else if (value is decimal)
            {
                WriteNumber(writer, XmlConvert.ToString((decimal)value), MoneyStyle);
            }
            else if (value is DateTime)
            {
                // Excel stores a date as the number of days since 1900.
                WriteNumber(writer, XmlConvert.ToString(((DateTime)value).Date.ToOADate()), DateStyle);
            }
            else if (value != null)
            {
                writer.WriteAttributeString("s", XmlConvert.ToString(textStyle));
                writer.WriteAttributeString("t", "inlineStr");
                writer.WriteStartElement("is", MainNamespace);
                writer.WriteElementString("t", MainNamespace, value.ToString());
                writer.WriteEndElement();
            }

            writer.WriteEndElement();
        }

        private static void WriteNumber(XmlWriter writer, string number, int style)
        {
            writer.WriteAttributeString("s", XmlConvert.ToString(style));
            writer.WriteElementString("v", MainNamespace, number);
        }

        private static void AddText(ZipArchive zip, string name, string xml)
        {
            using (StreamWriter writer = new StreamWriter(zip.CreateEntry(name).Open()))
            {
                writer.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>" + xml);
            }
        }
    }
}
