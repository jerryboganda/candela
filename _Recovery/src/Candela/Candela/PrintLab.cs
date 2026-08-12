using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Candela;

public class PrintLab
{
	[DebuggerNonUserCode]
	public PrintLab()
	{
	}

	[DllImport("WINPSK.dll")]
	public static extern int PTK_DrawBarcode(int px, int py, int pdirec, string pCode, int NarrowWidth, int pHorizontal, int pVertical, char ptext, string pstr);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_RWRFIDLabel(int nRWMode, int nWForm, int nStartBlock, int nWDataNum, int nWArea, string pstr);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_DrawText(int px, int py, int pdirec, int pFont, int pHorizontal, int pVertical, char ptext, string pstr);

	[DllImport("WINPSK.dll")]
	public static extern int OpenPort(string printname);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_SetPrintSpeed(uint px);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_SetDarkness(uint id);

	[DllImport("WINPSK.dll")]
	public static extern int ClosePort();

	[DllImport("WINPSK.dll")]
	public static extern int PTK_PrintLabel(uint number, uint cpnumber);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_DrawTextTrueTypeW(int x, int y, int FHeight, int FWidth, string FType, int Fspin, int FWeight, bool FItalic, bool FUnline, bool FStrikeOut, string id_name, string data);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_SetLabelHeight(uint lheight, uint gapH);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_SetLabelWidth(uint lwidth);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_ClearBuffer();

	[DllImport("WINPSK.dll")]
	public static extern int PTK_DrawRectangle(uint px, uint py, uint thickness, uint pEx, uint pEy);

	[DllImport("WINPSK.dll")]
	public static extern int PTK_DrawLineOr(uint px, uint py, uint pLength, uint pH);
}
