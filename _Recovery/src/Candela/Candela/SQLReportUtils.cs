using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.CandelaKELDataSetTableAdapters;
using Candela.My;
using DAL;
using Microsoft.Reporting.WinForms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

public class SQLReportUtils : IDisposable
{
	public enum rptFormat
	{
		Excel,
		PDF,
		Image
	}

	public enum Orientation
	{
		Landscape,
		Portrait
	}

	private string InvoiceConSTr;

	private int currentPageIndex;

	private string tmpFileName;

	private List<Stream> streamList;

	/// <summary>
	///  Exports an LocalReport 
	///  </summary>
	/// <param name="report">LocalReport</param>
	/// <param name="output">Format</param>
	/// <remarks></remarks>
	public void Export(LocalReport report, rptFormat output)
	{
		try
		{
			Warning[] warnings = null;
			string[] streams = null;
			string mimeType = null;
			string encoding = null;
			string fileNameExtension = null;
			byte[] array = report.Render(output.ToString(), null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
			string text = MyProject.Computer.FileSystem.GetTempFileName();
			switch ((int)output)
			{
			case 0:
				text = Path.ChangeExtension(text, "xls");
				break;
			case 2:
				text = Path.ChangeExtension(text, "jpg");
				break;
			case 1:
				text = Path.ChangeExtension(text, "pdf");
				break;
			}
			using (FileStream fileStream = new FileStream(text, FileMode.Create))
			{
				fileStream.Write(array, 0, array.Length);
				fileStream.Close();
			}
			array = null;
			Process.Start(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void Export(LocalReport report, rptFormat output, string filePath)
	{
		try
		{
			Warning[] warnings = null;
			string[] streams = null;
			string mimeType = null;
			string encoding = null;
			string fileNameExtension = null;
			byte[] array = report.Render(output.ToString(), null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
			using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
			{
				fileStream.Write(array, 0, array.Length);
				fileStream.Close();
			}
			array = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  Add the Stream to the list 
	///  </summary>
	private Stream CreateStream(string name, string fileNameExtension, Encoding encoding, string mimeType, bool willSeek)
	{
		tmpFileName = MyProject.Computer.FileSystem.GetTempFileName();
		FileStream fileStream = new FileStream(tmpFileName, FileMode.Create);
		streamList.Add(fileStream);
		return fileStream;
	}

	private void ExportToStream(LocalReport report, Orientation Orientation)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append("<DeviceInfo>");
			stringBuilder2.Append(" <OutputFormat>EMF</OutputFormat>");
			if (Orientation == Orientation.Portrait)
			{
				stringBuilder2.Append(" <PageWidth>" + Conversions.ToString(ModUtlVariables.PageWidth) + "in</PageWidth>");
				stringBuilder2.Append(" <PageHeight>" + Conversions.ToString(ModUtlVariables.PageHieght) + "in</PageHeight>");
			}
			else
			{
				stringBuilder2.Append(" <PageWidth>" + Conversions.ToString(ModUtlVariables.PageHieght) + "in</PageWidth>");
				stringBuilder2.Append(" <PageHeight>" + Conversions.ToString(ModUtlVariables.PageWidth) + "in</PageHeight>");
			}
			stringBuilder2.Append(" <MarginTop>" + Conversions.ToString(ModUtlVariables.TopMargin) + "in</MarginTop>");
			stringBuilder2.Append(" <MarginLeft>" + Conversions.ToString(ModUtlVariables.LeftMargin) + "in</MarginLeft>");
			stringBuilder2.Append(" <MarginRight>" + Conversions.ToString(ModUtlVariables.RightMargin) + "in</MarginRight>");
			stringBuilder2.Append(" <MarginBottom>" + Conversions.ToString(ModUtlVariables.BottomMargin) + "in</MarginBottom>");
			stringBuilder2.Append("</DeviceInfo>");
			stringBuilder2 = null;
			Warning[] warnings = null;
			report.Render("Image", stringBuilder.ToString(), CreateStream, out warnings);
			foreach (Stream stream in streamList)
			{
				stream.Position = 0L;
			}
			stringBuilder = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ExportToStream(LocalReport report, Orientation Orientation, string InvoiceType)
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = stringBuilder;
			stringBuilder2.Append("<DeviceInfo>");
			stringBuilder2.Append(" <OutputFormat>EMF</OutputFormat>");
			if (Orientation == Orientation.Portrait)
			{
				stringBuilder2.Append(" <PageWidth>4in</PageWidth>");
				stringBuilder2.Append(" <PageHeight>10in</PageHeight>");
			}
			stringBuilder2.Append(" <MarginTop>0in</MarginTop>");
			stringBuilder2.Append(" <MarginLeft>0in</MarginLeft>");
			stringBuilder2.Append(" <MarginRight>0in</MarginRight>");
			stringBuilder2.Append(" <MarginBottom>0in</MarginBottom>");
			stringBuilder2.Append("</DeviceInfo>");
			stringBuilder2 = null;
			Warning[] warnings = null;
			report.Render("Image", stringBuilder.ToString(), CreateStream, out warnings);
			foreach (Stream stream in streamList)
			{
				stream.Position = 0L;
			}
			stringBuilder = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	/// <summary>
	///  When the PrintDocument is printing, draw the right page from the list 
	///  </summary>
	private void PrintPage(object sender, PrintPageEventArgs ev)
	{
		checked
		{
			using Metafile image = new Metafile(streamList[currentPageIndex]);
			currentPageIndex++;
			ev.Graphics.DrawImage(image, ev.PageBounds);
			ev.HasMorePages = currentPageIndex < streamList.Count;
		}
	}

	public void Print(LocalReport report, Orientation Orientation, int Copies = 1, string PrinterName = "")
	{
		streamList = new List<Stream>();
		if (report.ReportPath.Contains("rptKitchenBill.rdlc"))
		{
			ExportToStream(report, Orientation);
		}
		else
		{
			ExportToStream(report, Orientation);
		}
		if (streamList == null || streamList.Count <= 0 || 1 == 0)
		{
			return;
		}
		using PrintDocument printDocument = new PrintDocument();
		printDocument.PrintPage += PrintPage;
		if (Orientation == Orientation.Portrait)
		{
			printDocument.DefaultPageSettings.Landscape = false;
		}
		else
		{
			printDocument.DefaultPageSettings.Landscape = true;
		}
		if (Operators.CompareString(ModUtlVariables.InvoicePrinter.ToString(), string.Empty, TextCompare: false) != 0)
		{
			printDocument.PrinterSettings.PrinterName = Conversions.ToString(Interaction.IIf(Operators.CompareString(PrinterName, string.Empty, TextCompare: false) != 0, PrinterName, ModUtlVariables.InvoicePrinter));
		}
		printDocument.PrinterSettings.Copies = checked((short)Copies);
		printDocument.Print();
	}

	/// <summary>
	///  Prints the report without preview
	///  </summary>
	/// <param name="report">Report Name</param>
	public void Print(LocalReport report)
	{
		Print(report, Orientation.Portrait);
	}

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	public void PrintInvoice(int ShopId, int InvoiceNo)
	{
		try
		{
			spSalesInvoiceNewTableAdapter spSalesInvoiceNewTableAdapter2 = new spSalesInvoiceNewTableAdapter();
			CandelaKELDataSet candelaKELDataSet = new CandelaKELDataSet();
			LocalReport localReport = new LocalReport();
			localReport.ReportPath = ModUtlVariables.gstrReportPath + "\\Sales Reports\\rptSaleInvoice.rdlc";
			DataTable dataTable = new DataTable();
			spSalesInvoiceNewTableAdapter2.Connection.ConnectionString = InvoiceConSTr;
			spSalesInvoiceNewTableAdapter2.Fill(candelaKELDataSet.spSalesInvoiceNew, 1, Conversions.ToString(1), Conversions.ToString(1), 0);
			localReport.Refresh();
			Print(localReport);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, MyProject.Application.Info.Title, MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void Dispose()
	{
		try
		{
			if (streamList != null)
			{
				foreach (Stream stream in streamList)
				{
					stream.Close();
				}
				streamList.Clear();
				streamList = null;
			}
			if ((Operators.CompareString(tmpFileName, string.Empty, TextCompare: false) != 0 && File.Exists(tmpFileName)) ? true : false)
			{
				File.Delete(tmpFileName);
			}
			tmpFileName = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	void IDisposable.Dispose()
	{
		//ILSpy generated this explicit interface implementation from .override directive in Dispose
		this.Dispose();
	}

	public void SetInvoiceVariables()
	{
		try
		{
			InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
			DataTable dataTable = invoicePageSettingsDal.GetAll(Environment.MachineName.ToString()).Copy();
			if (dataTable.Rows.Count > 0)
			{
				ModUtlVariables.InvoicePrinter = dataTable.Rows[0]["InvoicePrinterName"].ToString();
				if (Operators.CompareString(dataTable.Rows[0]["InvoiceType"].ToString(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlVariables.InvoiceName = "SR-04 Small (3 Inch) with Price and Qty";
					ModUtlVariables.PageHieght = 11.0;
					ModUtlVariables.PageWidth = 3.2;
				}
				else
				{
					ModUtlVariables.InvoiceName = Conversions.ToString(dataTable.Rows[0]["InvoiceType"]);
					ModUtlVariables.PageHieght = Conversion.Val(dataTable.Rows[0]["InvoiceHeight"].ToString());
					ModUtlVariables.PageWidth = Conversion.Val(dataTable.Rows[0]["InvoiceWidth"].ToString());
				}
				ModUtlVariables.TopMargin = Conversion.Val(dataTable.Rows[0]["TopMargin"].ToString());
				ModUtlVariables.BottomMargin = Conversion.Val(dataTable.Rows[0]["BottomMargin"].ToString());
				ModUtlVariables.RightMargin = Conversion.Val(dataTable.Rows[0]["RightMargin"].ToString());
				ModUtlVariables.LeftMargin = Conversion.Val(dataTable.Rows[0]["LeftMargin"].ToString());
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public SQLReportUtils()
	{
		InvoiceConSTr = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
		tmpFileName = string.Empty;
	}
}
