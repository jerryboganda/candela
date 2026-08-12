using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

public class ZebraEPLPrinting
{
	public struct DOCINFO
	{
		[MarshalAs(UnmanagedType.LPWStr)]
		public string DocumentName;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string OutputFile;

		[MarshalAs(UnmanagedType.LPWStr)]
		public string DataType;
	}

	[DebuggerNonUserCode]
	public ZebraEPLPrinting()
	{
	}

	[DllImport("winspool.drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern long OpenPrinter(string pPrinterName, ref IntPtr phPrinter, int pDefault);

	[DllImport("winspool.drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	private static extern long StartDocPrinter(IntPtr hPrinter, int Level, ref DOCINFO pDocInfo);

	[DllImport("winspool.drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern long StartPagePrinter(IntPtr hPrinter);

	[DllImport("winspool.drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Ansi, ExactSpelling = true)]
	private static extern long WritePrinter(IntPtr hPrinter, string data, int buf, ref int pcWritten);

	[DllImport("winspool.drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern long EndPagePrinter(IntPtr hPrinter);

	[DllImport("winspool.drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern long EndDocPrinter(IntPtr hPrinter);

	[DllImport("winspool.drv", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern long ClosePrinter(IntPtr hPrinter);

	public static void SendToPrinter(StringBuilder PrintingText, string PrinterName)
	{
		try
		{
			Version version = Environment.OSVersion.Version;
			object obj = default(IntPtr);
			object obj2 = default(DOCINFO);
			object value = 0;
			NewLateBinding.LateSet(obj2, null, "DocumentName", new object[1] { "Zebra Printing --using TLP 2844 by AJ" }, null, null);
			NewLateBinding.LateSet(obj2, null, "DataType", new object[1] { null }, null, null);
			NewLateBinding.LateSet(obj2, null, "OutputFile", new object[1] { null }, null, null);
			object obj3 = obj;
			IntPtr intPtr = default(IntPtr);
			IntPtr phPrinter = ((obj3 != null) ? ((IntPtr)obj3) : intPtr);
			OpenPrinter(PrinterName, ref phPrinter, 0);
			obj = phPrinter;
			object obj4 = obj;
			IntPtr hPrinter = ((obj4 != null) ? ((IntPtr)obj4) : intPtr);
			object obj5 = obj2;
			DOCINFO dOCINFO = default(DOCINFO);
			DOCINFO pDocInfo = ((obj5 != null) ? ((DOCINFO)obj5) : dOCINFO);
			StartDocPrinter(hPrinter, 1, ref pDocInfo);
			obj2 = pDocInfo;
			object obj6 = obj;
			StartPagePrinter((obj6 != null) ? ((IntPtr)obj6) : intPtr);
			object obj7 = obj;
			IntPtr hPrinter2 = ((obj7 != null) ? ((IntPtr)obj7) : intPtr);
			string data = PrintingText.ToString();
			int length = PrintingText.Length;
			int pcWritten = Conversions.ToInteger(value);
			WritePrinter(hPrinter2, data, length, ref pcWritten);
			value = pcWritten;
			object obj8 = obj;
			EndPagePrinter((obj8 != null) ? ((IntPtr)obj8) : intPtr);
			object obj9 = obj;
			EndDocPrinter((obj9 != null) ? ((IntPtr)obj9) : intPtr);
			object obj10 = obj;
			ClosePrinter((obj10 != null) ? ((IntPtr)obj10) : intPtr);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
