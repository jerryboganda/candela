using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace FPAX_TAN2000;

[ComImport]
[TypeIdentifier]
[CompilerGenerated]
[Guid("0D66AF0E-5E12-400C-B36F-3AA63A5ABDBB")]
public interface IFPAX_TAN200
{
	[DispId(201)]
	int INIT_MY_FP([In] int TRGT_PORT, [In] int TRGT_BAUDRATE, [In] bool SET_DTR_TO, [In] bool SET_RTS_TO, [In] int MODEL_INDX);

	[DispId(202)]
	int CONNECT_TO_PRINTER();

	[DispId(203)]
	int CLOSE_CONNECTION();

	void _VtblGap1_13();

	[DispId(217)]
	int CMD_48_0_0([In][MarshalAs(UnmanagedType.BStr)] string OpCode, [In][MarshalAs(UnmanagedType.BStr)] string OpPwd, [In][MarshalAs(UnmanagedType.BStr)] string TillNmb, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string RecCnt, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string GlobRecCnt);

	void _VtblGap2_2();

	[DispId(220)]
	int CMD_49_0_1([In][MarshalAs(UnmanagedType.BStr)] string L1, [In][MarshalAs(UnmanagedType.BStr)] string L2, [In][MarshalAs(UnmanagedType.BStr)] string TaxCd, [In][MarshalAs(UnmanagedType.BStr)] string Price, [In][MarshalAs(UnmanagedType.BStr)] string Quan, [In][MarshalAs(UnmanagedType.BStr)] string UN, [In][MarshalAs(UnmanagedType.BStr)] string Perc);

	void _VtblGap3_10();

	[DispId(231)]
	int CMD_51_0_2([In][MarshalAs(UnmanagedType.BStr)] string ToPrint, [In][MarshalAs(UnmanagedType.BStr)] string ToDisplay, [In][MarshalAs(UnmanagedType.BStr)] string AbsSum, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string SubTotal, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string TaxA, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string TaxB, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string TaxC, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string TaxD, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string TaxE, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string TaxF);

	void _VtblGap4_3();

	[DispId(235)]
	int CMD_53_0_0([In][MarshalAs(UnmanagedType.BStr)] string PaidMode, [In][MarshalAs(UnmanagedType.BStr)] string Amount_In, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string PaidCode, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string Amount_Out);

	void _VtblGap5_3();

	[DispId(239)]
	int CMD_54_0_0([In][MarshalAs(UnmanagedType.BStr)] string Input_Text);

	[DispId(240)]
	int CMD_56_0_0([In][Out][MarshalAs(UnmanagedType.BStr)] ref string RecCnt, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string GlobRecCnt);

	void _VtblGap6_26();

	[DispId(267)]
	int CMD_90_0_0([In][Out][MarshalAs(UnmanagedType.BStr)] ref string PrinterName, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string FwRev_FwDate, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string Chk, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string ConfigSwitches, [In][Out][MarshalAs(UnmanagedType.BStr)] ref string Serial);

	void _VtblGap7_88();

	[DispId(356)]
	int CMD_49_0_10([In][MarshalAs(UnmanagedType.BStr)] string L1, [In][MarshalAs(UnmanagedType.BStr)] string L2, [In][MarshalAs(UnmanagedType.BStr)] string TaxCd, [In][MarshalAs(UnmanagedType.BStr)] string Price, [In][MarshalAs(UnmanagedType.BStr)] string Quan, [In][MarshalAs(UnmanagedType.BStr)] string UN);
}
