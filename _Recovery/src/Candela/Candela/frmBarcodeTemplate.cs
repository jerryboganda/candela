using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Neodynamic.SDK.Barcode;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmBarcodeTemplate : Form, IGeneral
{
	public enum EnumDDLTemplateName
	{
		ID,
		TemplateName,
		Columns,
		Rows,
		LabelWidth,
		LabelHeight,
		LabelTopGap,
		LabelLeftGap,
		VerticalGap,
		HorizontalGap,
		BarWidth,
		BarHeight,
		SheetTopMargin,
		SheetLeftMargin,
		Scale,
		PrinterType,
		LabelTemplateId
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("PrintDialog1")]
	private PrintDialog _PrintDialog1;

	[AccessedThroughProperty("PrintDocument1")]
	private PrintDocument _PrintDocument1;

	[AccessedThroughProperty("PrintPreviewDialog1")]
	private PrintPreviewDialog _PrintPreviewDialog1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("barcodeTemplateDesigner")]
	private TabPage _barcodeTemplateDesigner;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("chkbxSheetPreview")]
	private CheckBox _chkbxSheetPreview;

	[AccessedThroughProperty("grpbxBarcodeSettings")]
	private GroupBox _grpbxBarcodeSettings;

	[AccessedThroughProperty("txtbxBarWidth")]
	private TextBox _txtbxBarWidth;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("txtbxBarHeight")]
	private TextBox _txtbxBarHeight;

	[AccessedThroughProperty("grpbxLabelSettings")]
	private GroupBox _grpbxLabelSettings;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("txtbxLabelTopGap")]
	private TextBox _txtbxLabelTopGap;

	[AccessedThroughProperty("txtbxLabelLeftGap")]
	private TextBox _txtbxLabelLeftGap;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtbxLabelWidth")]
	private TextBox _txtbxLabelWidth;

	[AccessedThroughProperty("txtbxLabelHeight")]
	private TextBox _txtbxLabelHeight;

	[AccessedThroughProperty("grpbxSheetsettings")]
	private GroupBox _grpbxSheetsettings;

	[AccessedThroughProperty("txtbxSheetLeftMargin")]
	private TextBox _txtbxSheetLeftMargin;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("txtbxSheetTopMargin")]
	private TextBox _txtbxSheetTopMargin;

	[AccessedThroughProperty("txtbxHorizontalGap")]
	private TextBox _txtbxHorizontalGap;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtbxVerticalGap")]
	private TextBox _txtbxVerticalGap;

	[AccessedThroughProperty("txtbxRows")]
	private TextBox _txtbxRows;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtbxColumns")]
	private TextBox _txtbxColumns;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("ddlScale")]
	private ComboBox _ddlScale;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("ddlTemplateName")]
	private ComboBox _ddlTemplateName;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("rdoLabelPrinter")]
	private RadioButton _rdoLabelPrinter;

	[AccessedThroughProperty("rdoLaserPrinter")]
	private RadioButton _rdoLaserPrinter;

	[AccessedThroughProperty("lblGenerateCustomizeTemplate")]
	private LinkLabel _lblGenerateCustomizeTemplate;

	[AccessedThroughProperty("lblCustomizeTemplate")]
	private Label _lblCustomizeTemplate;

	[AccessedThroughProperty("ddlCustomizeTempltes")]
	private ComboBox _ddlCustomizeTempltes;

	[AccessedThroughProperty("btnCopyTemplate")]
	private Button _btnCopyTemplate;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	public BarcodeTemplateDesigner mNDBCtemplate;

	public DataTable dtTemplates;

	private string previousIndexValue;

	private NameValueCollection mobjControlList;

	private int RowNumber;

	internal virtual PrintDialog PrintDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintDialog1 = value;
		}
	}

	internal virtual PrintDocument PrintDocument1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDocument1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PrintPageEventHandler value2 = PrintDocument1_PrintPage;
			if (_PrintDocument1 != null)
			{
				_PrintDocument1.PrintPage -= value2;
			}
			_PrintDocument1 = value;
			if (_PrintDocument1 != null)
			{
				_PrintDocument1.PrintPage += value2;
			}
		}
	}

	internal virtual PrintPreviewDialog PrintPreviewDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintPreviewDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintPreviewDialog1 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Button btnExit
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnExit != null)
			{
				_btnExit.Click -= value2;
			}
			_btnExit = value;
			if (_btnExit != null)
			{
				_btnExit.Click += value2;
			}
		}
	}

	internal virtual Button btnCancel
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCancel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
			}
		}
	}

	internal virtual Button btnDelete
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnDelete != null)
			{
				_btnDelete.Click -= value2;
			}
			_btnDelete = value;
			if (_btnDelete != null)
			{
				_btnDelete.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click -= value2;
			}
			_btnUpdate = value;
			if (_btnUpdate != null)
			{
				_btnUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
		}
	}

	internal virtual Button btnNew
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNew;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
			}
		}
	}

	internal virtual TabPage barcodeTemplateDesigner
	{
		[DebuggerNonUserCode]
		get
		{
			return _barcodeTemplateDesigner;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_barcodeTemplateDesigner = value;
		}
	}

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkbxSheetPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkbxSheetPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkbxSheetPreview = value;
		}
	}

	internal virtual GroupBox grpbxBarcodeSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpbxBarcodeSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpbxBarcodeSettings = value;
		}
	}

	internal virtual TextBox txtbxBarWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxBarWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxBarWidth_Leave;
			EventHandler value3 = txtbxColumns_Enter;
			KeyPressEventHandler value4 = txtbxWidth_KeyPress;
			if (_txtbxBarWidth != null)
			{
				_txtbxBarWidth.Leave -= value2;
				_txtbxBarWidth.Enter -= value3;
				_txtbxBarWidth.KeyPress -= value4;
			}
			_txtbxBarWidth = value;
			if (_txtbxBarWidth != null)
			{
				_txtbxBarWidth.Leave += value2;
				_txtbxBarWidth.Enter += value3;
				_txtbxBarWidth.KeyPress += value4;
			}
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual TextBox txtbxBarHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxBarHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxBarHeight_Leave;
			EventHandler value3 = txtbxColumns_Enter;
			KeyPressEventHandler value4 = txtbxWidth_KeyPress;
			if (_txtbxBarHeight != null)
			{
				_txtbxBarHeight.Leave -= value2;
				_txtbxBarHeight.Enter -= value3;
				_txtbxBarHeight.KeyPress -= value4;
			}
			_txtbxBarHeight = value;
			if (_txtbxBarHeight != null)
			{
				_txtbxBarHeight.Leave += value2;
				_txtbxBarHeight.Enter += value3;
				_txtbxBarHeight.KeyPress += value4;
			}
		}
	}

	internal virtual GroupBox grpbxLabelSettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpbxLabelSettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpbxLabelSettings = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual TextBox txtbxLabelTopGap
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxLabelTopGap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxColumns_Enter;
			KeyPressEventHandler value3 = txtbxWidth_KeyPress;
			if (_txtbxLabelTopGap != null)
			{
				_txtbxLabelTopGap.Enter -= value2;
				_txtbxLabelTopGap.KeyPress -= value3;
			}
			_txtbxLabelTopGap = value;
			if (_txtbxLabelTopGap != null)
			{
				_txtbxLabelTopGap.Enter += value2;
				_txtbxLabelTopGap.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtbxLabelLeftGap
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxLabelLeftGap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxColumns_Enter;
			KeyPressEventHandler value3 = txtbxWidth_KeyPress;
			if (_txtbxLabelLeftGap != null)
			{
				_txtbxLabelLeftGap.Enter -= value2;
				_txtbxLabelLeftGap.KeyPress -= value3;
			}
			_txtbxLabelLeftGap = value;
			if (_txtbxLabelLeftGap != null)
			{
				_txtbxLabelLeftGap.Enter += value2;
				_txtbxLabelLeftGap.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual TextBox txtbxLabelWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxLabelWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxLabelWidth_Leave;
			EventHandler value3 = txtbxColumns_Enter;
			KeyPressEventHandler value4 = txtbxWidth_KeyPress;
			if (_txtbxLabelWidth != null)
			{
				_txtbxLabelWidth.Leave -= value2;
				_txtbxLabelWidth.Enter -= value3;
				_txtbxLabelWidth.KeyPress -= value4;
			}
			_txtbxLabelWidth = value;
			if (_txtbxLabelWidth != null)
			{
				_txtbxLabelWidth.Leave += value2;
				_txtbxLabelWidth.Enter += value3;
				_txtbxLabelWidth.KeyPress += value4;
			}
		}
	}

	internal virtual TextBox txtbxLabelHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxLabelHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxLabelHeight_Leave;
			EventHandler value3 = txtbxColumns_Enter;
			KeyPressEventHandler value4 = txtbxWidth_KeyPress;
			if (_txtbxLabelHeight != null)
			{
				_txtbxLabelHeight.Leave -= value2;
				_txtbxLabelHeight.Enter -= value3;
				_txtbxLabelHeight.KeyPress -= value4;
			}
			_txtbxLabelHeight = value;
			if (_txtbxLabelHeight != null)
			{
				_txtbxLabelHeight.Leave += value2;
				_txtbxLabelHeight.Enter += value3;
				_txtbxLabelHeight.KeyPress += value4;
			}
		}
	}

	internal virtual GroupBox grpbxSheetsettings
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpbxSheetsettings;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpbxSheetsettings = value;
		}
	}

	internal virtual TextBox txtbxSheetLeftMargin
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxSheetLeftMargin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxColumns_Enter;
			KeyPressEventHandler value3 = txtbxWidth_KeyPress;
			if (_txtbxSheetLeftMargin != null)
			{
				_txtbxSheetLeftMargin.Enter -= value2;
				_txtbxSheetLeftMargin.KeyPress -= value3;
			}
			_txtbxSheetLeftMargin = value;
			if (_txtbxSheetLeftMargin != null)
			{
				_txtbxSheetLeftMargin.Enter += value2;
				_txtbxSheetLeftMargin.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual TextBox txtbxSheetTopMargin
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxSheetTopMargin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxColumns_Enter;
			KeyPressEventHandler value3 = txtbxWidth_KeyPress;
			if (_txtbxSheetTopMargin != null)
			{
				_txtbxSheetTopMargin.Enter -= value2;
				_txtbxSheetTopMargin.KeyPress -= value3;
			}
			_txtbxSheetTopMargin = value;
			if (_txtbxSheetTopMargin != null)
			{
				_txtbxSheetTopMargin.Enter += value2;
				_txtbxSheetTopMargin.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtbxHorizontalGap
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxHorizontalGap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxColumns_Enter;
			KeyPressEventHandler value3 = txtbxWidth_KeyPress;
			if (_txtbxHorizontalGap != null)
			{
				_txtbxHorizontalGap.Enter -= value2;
				_txtbxHorizontalGap.KeyPress -= value3;
			}
			_txtbxHorizontalGap = value;
			if (_txtbxHorizontalGap != null)
			{
				_txtbxHorizontalGap.Enter += value2;
				_txtbxHorizontalGap.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual TextBox txtbxVerticalGap
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxVerticalGap;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxColumns_Enter;
			KeyPressEventHandler value3 = txtbxWidth_KeyPress;
			if (_txtbxVerticalGap != null)
			{
				_txtbxVerticalGap.Enter -= value2;
				_txtbxVerticalGap.KeyPress -= value3;
			}
			_txtbxVerticalGap = value;
			if (_txtbxVerticalGap != null)
			{
				_txtbxVerticalGap.Enter += value2;
				_txtbxVerticalGap.KeyPress += value3;
			}
		}
	}

	internal virtual TextBox txtbxRows
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxRows;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxColumns_Enter;
			KeyPressEventHandler value3 = txtbxColumns_KeyPress;
			if (_txtbxRows != null)
			{
				_txtbxRows.Enter -= value2;
				_txtbxRows.KeyPress -= value3;
			}
			_txtbxRows = value;
			if (_txtbxRows != null)
			{
				_txtbxRows.Enter += value2;
				_txtbxRows.KeyPress += value3;
			}
		}
	}

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual TextBox txtbxColumns
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtbxColumns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtbxColumns_Enter;
			KeyPressEventHandler value3 = txtbxColumns_KeyPress;
			if (_txtbxColumns != null)
			{
				_txtbxColumns.Enter -= value2;
				_txtbxColumns.KeyPress -= value3;
			}
			_txtbxColumns = value;
			if (_txtbxColumns != null)
			{
				_txtbxColumns.Enter += value2;
				_txtbxColumns.KeyPress += value3;
			}
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual ComboBox ddlScale
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlScale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlScale_SelectedIndexChanged;
			if (_ddlScale != null)
			{
				_ddlScale.SelectedIndexChanged -= value2;
			}
			_ddlScale = value;
			if (_ddlScale != null)
			{
				_ddlScale.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual ComboBox ddlTemplateName
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlTemplateName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlTemplateName_SelectedIndexChanged;
			KeyPressEventHandler value3 = ddlTemplateName_KeyPress;
			if (_ddlTemplateName != null)
			{
				_ddlTemplateName.SelectedIndexChanged -= value2;
				_ddlTemplateName.KeyPress -= value3;
			}
			_ddlTemplateName = value;
			if (_ddlTemplateName != null)
			{
				_ddlTemplateName.SelectedIndexChanged += value2;
				_ddlTemplateName.KeyPress += value3;
			}
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual RadioButton rdoLabelPrinter
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoLabelPrinter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoLabelPrinter = value;
		}
	}

	internal virtual RadioButton rdoLaserPrinter
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoLaserPrinter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoLaserPrinter = value;
		}
	}

	internal virtual LinkLabel lblGenerateCustomizeTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGenerateCustomizeTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblGenerateCustomizeTemplate_Click;
			if (_lblGenerateCustomizeTemplate != null)
			{
				_lblGenerateCustomizeTemplate.Click -= value2;
			}
			_lblGenerateCustomizeTemplate = value;
			if (_lblGenerateCustomizeTemplate != null)
			{
				_lblGenerateCustomizeTemplate.Click += value2;
			}
		}
	}

	internal virtual Label lblCustomizeTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCustomizeTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCustomizeTemplate = value;
		}
	}

	internal virtual ComboBox ddlCustomizeTempltes
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlCustomizeTempltes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlCustomizeTempltes_SelectedIndexChanged;
			if (_ddlCustomizeTempltes != null)
			{
				_ddlCustomizeTempltes.SelectedIndexChanged -= value2;
			}
			_ddlCustomizeTempltes = value;
			if (_ddlCustomizeTempltes != null)
			{
				_ddlCustomizeTempltes.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Button btnCopyTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCopyTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopyTemplate_Click;
			if (_btnCopyTemplate != null)
			{
				_btnCopyTemplate.Click -= value2;
			}
			_btnCopyTemplate = value;
			if (_btnCopyTemplate != null)
			{
				_btnCopyTemplate.Click += value2;
			}
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	public frmBarcodeTemplate()
	{
		base.Load += Form1_Load;
		base.Activated += frmBarcodeTemplate_Activated;
		base.KeyDown += frmBarcodeTemplate_KeyDown;
		base.FormClosing += frmBarcodeTemplate_FormClosing;
		__ENCAddToList(this);
		RowNumber = 0;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	private static void __ENCAddToList(object value)
	{
		checked
		{
			lock (__ENCList)
			{
				if (__ENCList.Count == __ENCList.Capacity)
				{
					int num = 0;
					int num2 = __ENCList.Count - 1;
					int num3 = 0;
					while (true)
					{
						int num4 = num3;
						int num5 = num2;
						if (num4 > num5)
						{
							break;
						}
						WeakReference weakReference = __ENCList[num3];
						if (weakReference.IsAlive)
						{
							if (num3 != num)
							{
								__ENCList[num] = __ENCList[num3];
							}
							num++;
						}
						num3++;
					}
					__ENCList.RemoveRange(num, __ENCList.Count - num);
					__ENCList.Capacity = __ENCList.Count;
				}
				__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
			}
		}
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmBarcodeTemplate));
		this.PrintDialog1 = new System.Windows.Forms.PrintDialog();
		this.PrintDocument1 = new System.Drawing.Printing.PrintDocument();
		this.PrintPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.barcodeTemplateDesigner = new System.Windows.Forms.TabPage();
		this.btnCopyTemplate = new System.Windows.Forms.Button();
		this.lblGenerateCustomizeTemplate = new System.Windows.Forms.LinkLabel();
		this.lblCustomizeTemplate = new System.Windows.Forms.Label();
		this.ddlCustomizeTempltes = new System.Windows.Forms.ComboBox();
		this.rdoLabelPrinter = new System.Windows.Forms.RadioButton();
		this.rdoLaserPrinter = new System.Windows.Forms.RadioButton();
		this.btnPrint = new System.Windows.Forms.Button();
		this.chkbxSheetPreview = new System.Windows.Forms.CheckBox();
		this.grpbxBarcodeSettings = new System.Windows.Forms.GroupBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.txtbxBarWidth = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.txtbxBarHeight = new System.Windows.Forms.TextBox();
		this.grpbxLabelSettings = new System.Windows.Forms.GroupBox();
		this.txtbxSheetLeftMargin = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.txtbxLabelTopGap = new System.Windows.Forms.TextBox();
		this.txtbxSheetTopMargin = new System.Windows.Forms.TextBox();
		this.txtbxLabelLeftGap = new System.Windows.Forms.TextBox();
		this.txtbxVerticalGap = new System.Windows.Forms.TextBox();
		this.txtbxHorizontalGap = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.grpbxSheetsettings = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.txtbxLabelWidth = new System.Windows.Forms.TextBox();
		this.txtbxLabelHeight = new System.Windows.Forms.TextBox();
		this.txtbxRows = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtbxColumns = new System.Windows.Forms.TextBox();
		this.PictureBox1 = new System.Windows.Forms.PictureBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.ddlScale = new System.Windows.Forms.ComboBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.ddlTemplateName = new System.Windows.Forms.ComboBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.Panel1.SuspendLayout();
		this.barcodeTemplateDesigner.SuspendLayout();
		this.grpbxBarcodeSettings.SuspendLayout();
		this.grpbxLabelSettings.SuspendLayout();
		this.grpbxSheetsettings.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
		this.TabControl1.SuspendLayout();
		this.SuspendLayout();
		this.PrintDialog1.UseEXDialog = true;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialog = this.PrintPreviewDialog1;
		System.Drawing.Size autoScrollMargin = new System.Drawing.Size(0, 0);
		printPreviewDialog.AutoScrollMargin = autoScrollMargin;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialog2 = this.PrintPreviewDialog1;
		autoScrollMargin = new System.Drawing.Size(0, 0);
		printPreviewDialog2.AutoScrollMinSize = autoScrollMargin;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialog3 = this.PrintPreviewDialog1;
		autoScrollMargin = new System.Drawing.Size(400, 300);
		printPreviewDialog3.ClientSize = autoScrollMargin;
		this.PrintPreviewDialog1.Enabled = true;
		this.PrintPreviewDialog1.Icon = (System.Drawing.Icon)resources.GetObject("PrintPreviewDialog1.Icon");
		this.PrintPreviewDialog1.Name = "PrintPreviewDialog1";
		this.PrintPreviewDialog1.Visible = false;
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		autoScrollMargin = new System.Drawing.Size(1026, 50);
		panel3.Size = autoScrollMargin;
		this.Panel1.TabIndex = 21;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		autoScrollMargin = new System.Drawing.Size(48, 48);
		button2.Size = autoScrollMargin;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		autoScrollMargin = new System.Drawing.Size(48, 48);
		button4.Size = autoScrollMargin;
		this.btnCancel.TabIndex = 18;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		autoScrollMargin = new System.Drawing.Size(48, 48);
		button6.Size = autoScrollMargin;
		this.btnDelete.TabIndex = 17;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		autoScrollMargin = new System.Drawing.Size(48, 48);
		button8.Size = autoScrollMargin;
		this.btnUpdate.TabIndex = 16;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		autoScrollMargin = new System.Drawing.Size(48, 48);
		button10.Size = autoScrollMargin;
		this.btnSave.TabIndex = 15;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button11.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button12 = this.btnNew;
		autoScrollMargin = new System.Drawing.Size(48, 48);
		button12.Size = autoScrollMargin;
		this.btnNew.TabIndex = 14;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.barcodeTemplateDesigner.Controls.Add(this.btnCopyTemplate);
		this.barcodeTemplateDesigner.Controls.Add(this.lblGenerateCustomizeTemplate);
		this.barcodeTemplateDesigner.Controls.Add(this.lblCustomizeTemplate);
		this.barcodeTemplateDesigner.Controls.Add(this.ddlCustomizeTempltes);
		this.barcodeTemplateDesigner.Controls.Add(this.rdoLabelPrinter);
		this.barcodeTemplateDesigner.Controls.Add(this.rdoLaserPrinter);
		this.barcodeTemplateDesigner.Controls.Add(this.btnPrint);
		this.barcodeTemplateDesigner.Controls.Add(this.chkbxSheetPreview);
		this.barcodeTemplateDesigner.Controls.Add(this.grpbxBarcodeSettings);
		this.barcodeTemplateDesigner.Controls.Add(this.grpbxLabelSettings);
		this.barcodeTemplateDesigner.Controls.Add(this.grpbxSheetsettings);
		this.barcodeTemplateDesigner.Controls.Add(this.PictureBox1);
		this.barcodeTemplateDesigner.Controls.Add(this.Label14);
		this.barcodeTemplateDesigner.Controls.Add(this.ddlScale);
		this.barcodeTemplateDesigner.Controls.Add(this.Label11);
		this.barcodeTemplateDesigner.Controls.Add(this.ddlTemplateName);
		System.Windows.Forms.TabPage tabPage = this.barcodeTemplateDesigner;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.barcodeTemplateDesigner.Name = "barcodeTemplateDesigner";
		System.Windows.Forms.TabPage tabPage2 = this.barcodeTemplateDesigner;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.barcodeTemplateDesigner;
		autoScrollMargin = new System.Drawing.Size(1022, 527);
		tabPage3.Size = autoScrollMargin;
		this.barcodeTemplateDesigner.TabIndex = 0;
		this.barcodeTemplateDesigner.Text = "Barcode Template Designer";
		this.barcodeTemplateDesigner.UseVisualStyleBackColor = true;
		this.btnCopyTemplate.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button13 = this.btnCopyTemplate;
		location = new System.Drawing.Point(350, 19);
		button13.Location = location;
		this.btnCopyTemplate.Name = "btnCopyTemplate";
		System.Windows.Forms.Button button14 = this.btnCopyTemplate;
		autoScrollMargin = new System.Drawing.Size(93, 21);
		button14.Size = autoScrollMargin;
		this.btnCopyTemplate.TabIndex = 73;
		this.btnCopyTemplate.Text = "Copy Template";
		this.btnCopyTemplate.UseVisualStyleBackColor = true;
		this.lblGenerateCustomizeTemplate.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lblGenerateCustomizeTemplate;
		location = new System.Drawing.Point(450, 22);
		linkLabel.Location = location;
		this.lblGenerateCustomizeTemplate.Name = "lblGenerateCustomizeTemplate";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lblGenerateCustomizeTemplate;
		autoScrollMargin = new System.Drawing.Size(149, 13);
		linkLabel2.Size = autoScrollMargin;
		this.lblGenerateCustomizeTemplate.TabIndex = 72;
		this.lblGenerateCustomizeTemplate.TabStop = true;
		this.lblGenerateCustomizeTemplate.Text = "Generate Customize Template";
		this.lblCustomizeTemplate.AutoSize = true;
		System.Windows.Forms.Label label = this.lblCustomizeTemplate;
		location = new System.Drawing.Point(23, 52);
		label.Location = location;
		this.lblCustomizeTemplate.Name = "lblCustomizeTemplate";
		System.Windows.Forms.Label label2 = this.lblCustomizeTemplate;
		autoScrollMargin = new System.Drawing.Size(107, 13);
		label2.Size = autoScrollMargin;
		this.lblCustomizeTemplate.TabIndex = 71;
		this.lblCustomizeTemplate.Text = "Customize Templates";
		this.ddlCustomizeTempltes.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.ddlCustomizeTempltes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlCustomizeTempltes.FormattingEnabled = true;
		this.ddlCustomizeTempltes.Items.AddRange(new object[1] { "Millimeter" });
		System.Windows.Forms.ComboBox comboBox = this.ddlCustomizeTempltes;
		location = new System.Drawing.Point(106, 49);
		comboBox.Location = location;
		this.ddlCustomizeTempltes.Name = "ddlCustomizeTempltes";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlCustomizeTempltes;
		autoScrollMargin = new System.Drawing.Size(208, 21);
		comboBox2.Size = autoScrollMargin;
		this.ddlCustomizeTempltes.TabIndex = 1;
		this.rdoLabelPrinter.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoLabelPrinter;
		location = new System.Drawing.Point(707, 20);
		radioButton.Location = location;
		this.rdoLabelPrinter.Name = "rdoLabelPrinter";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoLabelPrinter;
		autoScrollMargin = new System.Drawing.Size(84, 17);
		radioButton2.Size = autoScrollMargin;
		this.rdoLabelPrinter.TabIndex = 69;
		this.rdoLabelPrinter.TabStop = true;
		this.rdoLabelPrinter.Text = "Label Printer";
		this.rdoLabelPrinter.UseVisualStyleBackColor = true;
		this.rdoLaserPrinter.AutoSize = true;
		this.rdoLaserPrinter.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoLaserPrinter;
		location = new System.Drawing.Point(616, 20);
		radioButton3.Location = location;
		this.rdoLaserPrinter.Name = "rdoLaserPrinter";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoLaserPrinter;
		autoScrollMargin = new System.Drawing.Size(84, 17);
		radioButton4.Size = autoScrollMargin;
		this.rdoLaserPrinter.TabIndex = 68;
		this.rdoLaserPrinter.TabStop = true;
		this.rdoLaserPrinter.Text = "Laser Printer";
		this.rdoLaserPrinter.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnPrint;
		location = new System.Drawing.Point(716, 448);
		button15.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button16 = this.btnPrint;
		autoScrollMargin = new System.Drawing.Size(74, 26);
		button16.Size = autoScrollMargin;
		this.btnPrint.TabIndex = 5;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " Preview";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.chkbxSheetPreview.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkbxSheetPreview;
		location = new System.Drawing.Point(350, 448);
		checkBox.Location = location;
		this.chkbxSheetPreview.Name = "chkbxSheetPreview";
		System.Windows.Forms.CheckBox checkBox2 = this.chkbxSheetPreview;
		autoScrollMargin = new System.Drawing.Size(95, 17);
		checkBox2.Size = autoScrollMargin;
		this.chkbxSheetPreview.TabIndex = 4;
		this.chkbxSheetPreview.Text = "Sheet Preview";
		this.chkbxSheetPreview.UseVisualStyleBackColor = true;
		this.chkbxSheetPreview.Visible = false;
		this.grpbxBarcodeSettings.Controls.Add(this.Label17);
		this.grpbxBarcodeSettings.Controls.Add(this.Label16);
		this.grpbxBarcodeSettings.Controls.Add(this.txtbxBarWidth);
		this.grpbxBarcodeSettings.Controls.Add(this.Label3);
		this.grpbxBarcodeSettings.Controls.Add(this.Label10);
		this.grpbxBarcodeSettings.Controls.Add(this.txtbxBarHeight);
		this.grpbxBarcodeSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox = this.grpbxBarcodeSettings;
		location = new System.Drawing.Point(9, 404);
		groupBox.Location = location;
		this.grpbxBarcodeSettings.Name = "grpbxBarcodeSettings";
		System.Windows.Forms.GroupBox groupBox2 = this.grpbxBarcodeSettings;
		autoScrollMargin = new System.Drawing.Size(305, 117);
		groupBox2.Size = autoScrollMargin;
		this.grpbxBarcodeSettings.TabIndex = 3;
		this.grpbxBarcodeSettings.TabStop = false;
		this.grpbxBarcodeSettings.Text = "Barcode Settings";
		this.Label17.AutoSize = true;
		this.Label17.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		System.Windows.Forms.Label label3 = this.Label17;
		location = new System.Drawing.Point(178, 62);
		label3.Location = location;
		System.Windows.Forms.Label label4 = this.Label17;
		autoScrollMargin = new System.Drawing.Size(114, 0);
		label4.MaximumSize = autoScrollMargin;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label5 = this.Label17;
		autoScrollMargin = new System.Drawing.Size(113, 26);
		label5.Size = autoScrollMargin;
		this.Label17.TabIndex = 16;
		this.Label17.Text = "Bar height must be greater than 5";
		this.Label16.AutoSize = true;
		this.Label16.ForeColor = System.Drawing.Color.FromArgb(192, 0, 0);
		System.Windows.Forms.Label label6 = this.Label16;
		location = new System.Drawing.Point(41, 62);
		label6.Location = location;
		System.Windows.Forms.Label label7 = this.Label16;
		autoScrollMargin = new System.Drawing.Size(110, 0);
		label7.MaximumSize = autoScrollMargin;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label8 = this.Label16;
		autoScrollMargin = new System.Drawing.Size(108, 26);
		label8.Size = autoScrollMargin;
		this.Label16.TabIndex = 15;
		this.Label16.Text = "Bar width must be multiple of .125";
		this.txtbxBarWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtbxBarWidth;
		location = new System.Drawing.Point(97, 25);
		textBox.Location = location;
		this.txtbxBarWidth.MaxLength = 6;
		this.txtbxBarWidth.Name = "txtbxBarWidth";
		System.Windows.Forms.TextBox textBox2 = this.txtbxBarWidth;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox2.Size = autoScrollMargin;
		this.txtbxBarWidth.TabIndex = 12;
		this.txtbxBarWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.Sienna;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(41, 32);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		autoScrollMargin = new System.Drawing.Size(54, 13);
		label10.Size = autoScrollMargin;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "Bar Width";
		this.Label10.AutoSize = true;
		this.Label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label10.ForeColor = System.Drawing.Color.Sienna;
		System.Windows.Forms.Label label11 = this.Label10;
		location = new System.Drawing.Point(178, 32);
		label11.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label12 = this.Label10;
		autoScrollMargin = new System.Drawing.Size(57, 13);
		label12.Size = autoScrollMargin;
		this.Label10.TabIndex = 10;
		this.Label10.Text = "Bar Height";
		this.txtbxBarHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtbxBarHeight;
		location = new System.Drawing.Point(237, 25);
		textBox3.Location = location;
		this.txtbxBarHeight.MaxLength = 6;
		this.txtbxBarHeight.Name = "txtbxBarHeight";
		System.Windows.Forms.TextBox textBox4 = this.txtbxBarHeight;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox4.Size = autoScrollMargin;
		this.txtbxBarHeight.TabIndex = 13;
		this.txtbxBarHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.grpbxLabelSettings.Controls.Add(this.txtbxSheetLeftMargin);
		this.grpbxLabelSettings.Controls.Add(this.Label9);
		this.grpbxLabelSettings.Controls.Add(this.Label13);
		this.grpbxLabelSettings.Controls.Add(this.Label8);
		this.grpbxLabelSettings.Controls.Add(this.Label12);
		this.grpbxLabelSettings.Controls.Add(this.txtbxLabelTopGap);
		this.grpbxLabelSettings.Controls.Add(this.txtbxSheetTopMargin);
		this.grpbxLabelSettings.Controls.Add(this.txtbxLabelLeftGap);
		this.grpbxLabelSettings.Controls.Add(this.txtbxVerticalGap);
		this.grpbxLabelSettings.Controls.Add(this.txtbxHorizontalGap);
		this.grpbxLabelSettings.Controls.Add(this.Label7);
		this.grpbxLabelSettings.Controls.Add(this.Label6);
		this.grpbxLabelSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox3 = this.grpbxLabelSettings;
		location = new System.Drawing.Point(9, 209);
		groupBox3.Location = location;
		this.grpbxLabelSettings.Name = "grpbxLabelSettings";
		System.Windows.Forms.GroupBox groupBox4 = this.grpbxLabelSettings;
		autoScrollMargin = new System.Drawing.Size(305, 182);
		groupBox4.Size = autoScrollMargin;
		this.grpbxLabelSettings.TabIndex = 2;
		this.grpbxLabelSettings.TabStop = false;
		this.grpbxLabelSettings.Text = "Margins and Gaps";
		this.txtbxSheetLeftMargin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtbxSheetLeftMargin;
		location = new System.Drawing.Point(97, 138);
		textBox5.Location = location;
		this.txtbxSheetLeftMargin.MaxLength = 6;
		this.txtbxSheetLeftMargin.Name = "txtbxSheetLeftMargin";
		System.Windows.Forms.TextBox textBox6 = this.txtbxSheetLeftMargin;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox6.Size = autoScrollMargin;
		this.txtbxSheetLeftMargin.TabIndex = 10;
		this.txtbxSheetLeftMargin.Text = "8";
		this.txtbxSheetLeftMargin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label9.AutoSize = true;
		this.Label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label9.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label13 = this.Label9;
		location = new System.Drawing.Point(157, 37);
		label13.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label14 = this.Label9;
		autoScrollMargin = new System.Drawing.Size(78, 13);
		label14.Size = autoScrollMargin;
		this.Label9.TabIndex = 1;
		this.Label9.Text = "Label Top Gap";
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label13.ForeColor = System.Drawing.Color.Firebrick;
		System.Windows.Forms.Label label15 = this.Label13;
		location = new System.Drawing.Point(144, 145);
		label15.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label16 = this.Label13;
		autoScrollMargin = new System.Drawing.Size(92, 13);
		label16.Size = autoScrollMargin;
		this.Label13.TabIndex = 16;
		this.Label13.Text = "Sheet Top Margin";
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label8.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label17 = this.Label8;
		location = new System.Drawing.Point(18, 37);
		label17.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label18 = this.Label8;
		autoScrollMargin = new System.Drawing.Size(77, 13);
		label18.Size = autoScrollMargin;
		this.Label8.TabIndex = 8;
		this.Label8.Text = "Label Left Gap";
		this.Label12.AutoSize = true;
		this.Label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label12.ForeColor = System.Drawing.Color.Firebrick;
		System.Windows.Forms.Label label19 = this.Label12;
		location = new System.Drawing.Point(4, 145);
		label19.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label20 = this.Label12;
		autoScrollMargin = new System.Drawing.Size(91, 13);
		label20.Size = autoScrollMargin;
		this.Label12.TabIndex = 17;
		this.Label12.Text = "Sheet Left Margin";
		this.txtbxLabelTopGap.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.txtbxLabelTopGap;
		location = new System.Drawing.Point(237, 30);
		textBox7.Location = location;
		this.txtbxLabelTopGap.MaxLength = 6;
		this.txtbxLabelTopGap.Name = "txtbxLabelTopGap";
		System.Windows.Forms.TextBox textBox8 = this.txtbxLabelTopGap;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox8.Size = autoScrollMargin;
		this.txtbxLabelTopGap.TabIndex = 7;
		this.txtbxLabelTopGap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtbxSheetTopMargin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.txtbxSheetTopMargin;
		location = new System.Drawing.Point(237, 138);
		textBox9.Location = location;
		this.txtbxSheetTopMargin.MaxLength = 6;
		this.txtbxSheetTopMargin.Name = "txtbxSheetTopMargin";
		System.Windows.Forms.TextBox textBox10 = this.txtbxSheetTopMargin;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox10.Size = autoScrollMargin;
		this.txtbxSheetTopMargin.TabIndex = 11;
		this.txtbxSheetTopMargin.Text = "8";
		this.txtbxSheetTopMargin.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtbxLabelLeftGap.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.txtbxLabelLeftGap;
		location = new System.Drawing.Point(97, 30);
		textBox11.Location = location;
		this.txtbxLabelLeftGap.MaxLength = 6;
		this.txtbxLabelLeftGap.Name = "txtbxLabelLeftGap";
		System.Windows.Forms.TextBox textBox12 = this.txtbxLabelLeftGap;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox12.Size = autoScrollMargin;
		this.txtbxLabelLeftGap.TabIndex = 6;
		this.txtbxLabelLeftGap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtbxVerticalGap.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.txtbxVerticalGap;
		location = new System.Drawing.Point(237, 84);
		textBox13.Location = location;
		this.txtbxVerticalGap.MaxLength = 6;
		this.txtbxVerticalGap.Name = "txtbxVerticalGap";
		System.Windows.Forms.TextBox textBox14 = this.txtbxVerticalGap;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox14.Size = autoScrollMargin;
		this.txtbxVerticalGap.TabIndex = 9;
		this.txtbxVerticalGap.Text = "3";
		this.txtbxVerticalGap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtbxHorizontalGap.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.txtbxHorizontalGap;
		location = new System.Drawing.Point(97, 84);
		textBox15.Location = location;
		this.txtbxHorizontalGap.MaxLength = 6;
		this.txtbxHorizontalGap.Name = "txtbxHorizontalGap";
		System.Windows.Forms.TextBox textBox16 = this.txtbxHorizontalGap;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox16.Size = autoScrollMargin;
		this.txtbxHorizontalGap.TabIndex = 8;
		this.txtbxHorizontalGap.Text = "4";
		this.txtbxHorizontalGap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label7.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label21 = this.Label7;
		location = new System.Drawing.Point(170, 91);
		label21.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label22 = this.Label7;
		autoScrollMargin = new System.Drawing.Size(65, 13);
		label22.Size = autoScrollMargin;
		this.Label7.TabIndex = 7;
		this.Label7.Text = "Vertical Gap";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label6.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label23 = this.Label6;
		location = new System.Drawing.Point(18, 91);
		label23.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label24 = this.Label6;
		autoScrollMargin = new System.Drawing.Size(77, 13);
		label24.Size = autoScrollMargin;
		this.Label6.TabIndex = 6;
		this.Label6.Text = "Horizontal Gap";
		this.grpbxSheetsettings.Controls.Add(this.Label4);
		this.grpbxSheetsettings.Controls.Add(this.Label5);
		this.grpbxSheetsettings.Controls.Add(this.txtbxLabelWidth);
		this.grpbxSheetsettings.Controls.Add(this.txtbxLabelHeight);
		this.grpbxSheetsettings.Controls.Add(this.txtbxRows);
		this.grpbxSheetsettings.Controls.Add(this.Label1);
		this.grpbxSheetsettings.Controls.Add(this.Label2);
		this.grpbxSheetsettings.Controls.Add(this.txtbxColumns);
		this.grpbxSheetsettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.grpbxSheetsettings;
		location = new System.Drawing.Point(9, 78);
		groupBox5.Location = location;
		this.grpbxSheetsettings.Name = "grpbxSheetsettings";
		System.Windows.Forms.GroupBox groupBox6 = this.grpbxSheetsettings;
		autoScrollMargin = new System.Drawing.Size(305, 109);
		groupBox6.Size = autoScrollMargin;
		this.grpbxSheetsettings.TabIndex = 1;
		this.grpbxSheetsettings.TabStop = false;
		this.grpbxSheetsettings.Text = "Sheet Settings";
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label25 = this.Label4;
		location = new System.Drawing.Point(31, 70);
		label25.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label26 = this.Label4;
		autoScrollMargin = new System.Drawing.Size(64, 13);
		label26.Size = autoScrollMargin;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Label Width";
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.Blue;
		System.Windows.Forms.Label label27 = this.Label5;
		location = new System.Drawing.Point(168, 69);
		label27.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label28 = this.Label5;
		autoScrollMargin = new System.Drawing.Size(67, 13);
		label28.Size = autoScrollMargin;
		this.Label5.TabIndex = 5;
		this.Label5.Text = "Label Height";
		this.txtbxLabelWidth.Enabled = false;
		this.txtbxLabelWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.txtbxLabelWidth;
		location = new System.Drawing.Point(97, 68);
		textBox17.Location = location;
		this.txtbxLabelWidth.MaxLength = 6;
		this.txtbxLabelWidth.Name = "txtbxLabelWidth";
		System.Windows.Forms.TextBox textBox18 = this.txtbxLabelWidth;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox18.Size = autoScrollMargin;
		this.txtbxLabelWidth.TabIndex = 4;
		this.txtbxLabelWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtbxLabelHeight.Enabled = false;
		this.txtbxLabelHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox19 = this.txtbxLabelHeight;
		location = new System.Drawing.Point(237, 68);
		textBox19.Location = location;
		this.txtbxLabelHeight.MaxLength = 6;
		this.txtbxLabelHeight.Name = "txtbxLabelHeight";
		System.Windows.Forms.TextBox textBox20 = this.txtbxLabelHeight;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox20.Size = autoScrollMargin;
		this.txtbxLabelHeight.TabIndex = 5;
		this.txtbxLabelHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.txtbxRows.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox21 = this.txtbxRows;
		location = new System.Drawing.Point(237, 24);
		textBox21.Location = location;
		this.txtbxRows.MaxLength = 2;
		this.txtbxRows.Name = "txtbxRows";
		System.Windows.Forms.TextBox textBox22 = this.txtbxRows;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox22.Size = autoScrollMargin;
		this.txtbxRows.TabIndex = 3;
		this.txtbxRows.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label1;
		location = new System.Drawing.Point(16, 26);
		label29.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label30 = this.Label1;
		autoScrollMargin = new System.Drawing.Size(79, 13);
		label30.Size = autoScrollMargin;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "No. of Columns";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label2;
		location = new System.Drawing.Point(170, 25);
		label31.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label32 = this.Label2;
		autoScrollMargin = new System.Drawing.Size(66, 13);
		label32.Size = autoScrollMargin;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "No. of Rows";
		this.txtbxColumns.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox23 = this.txtbxColumns;
		location = new System.Drawing.Point(97, 24);
		textBox23.Location = location;
		this.txtbxColumns.MaxLength = 2;
		this.txtbxColumns.Name = "txtbxColumns";
		System.Windows.Forms.TextBox textBox24 = this.txtbxColumns;
		autoScrollMargin = new System.Drawing.Size(44, 20);
		textBox24.Size = autoScrollMargin;
		this.txtbxColumns.TabIndex = 2;
		this.txtbxColumns.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.PictureBox1.Image = (System.Drawing.Image)resources.GetObject("PictureBox1.Image");
		System.Windows.Forms.PictureBox pictureBox = this.PictureBox1;
		location = new System.Drawing.Point(350, 50);
		pictureBox.Location = location;
		this.PictureBox1.Name = "PictureBox1";
		System.Windows.Forms.PictureBox pictureBox2 = this.PictureBox1;
		autoScrollMargin = new System.Drawing.Size(440, 392);
		pictureBox2.Size = autoScrollMargin;
		this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.PictureBox1.TabIndex = 67;
		this.PictureBox1.TabStop = false;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label14;
		location = new System.Drawing.Point(826, 142);
		label33.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label34 = this.Label14;
		autoScrollMargin = new System.Drawing.Size(34, 13);
		label34.Size = autoScrollMargin;
		this.Label14.TabIndex = 66;
		this.Label14.Text = "Scale";
		this.Label14.Visible = false;
		this.ddlScale.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.ddlScale.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlScale.Enabled = false;
		this.ddlScale.FormattingEnabled = true;
		this.ddlScale.Items.AddRange(new object[1] { "Millimeter" });
		System.Windows.Forms.ComboBox comboBox3 = this.ddlScale;
		location = new System.Drawing.Point(867, 134);
		comboBox3.Location = location;
		this.ddlScale.Name = "ddlScale";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlScale;
		autoScrollMargin = new System.Drawing.Size(116, 21);
		comboBox4.Size = autoScrollMargin;
		this.ddlScale.TabIndex = 60;
		this.ddlScale.Visible = false;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label11;
		location = new System.Drawing.Point(20, 21);
		label35.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label36 = this.Label11;
		autoScrollMargin = new System.Drawing.Size(82, 13);
		label36.Size = autoScrollMargin;
		this.Label11.TabIndex = 65;
		this.Label11.Text = "Template Name";
		this.ddlTemplateName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.ddlTemplateName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
		this.ddlTemplateName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlTemplateName;
		location = new System.Drawing.Point(106, 19);
		comboBox5.Location = location;
		this.ddlTemplateName.Name = "ddlTemplateName";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlTemplateName;
		autoScrollMargin = new System.Drawing.Size(208, 21);
		comboBox6.Size = autoScrollMargin;
		this.ddlTemplateName.TabIndex = 0;
		this.TabControl1.Controls.Add(this.barcodeTemplateDesigner);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		autoScrollMargin = new System.Drawing.Size(1030, 553);
		tabControl2.Size = autoScrollMargin;
		this.TabControl1.TabIndex = 59;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		autoScrollMargin = new System.Drawing.Size(1026, 609);
		this.ClientSize = autoScrollMargin;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmBarcodeTemplate";
		this.Text = "Barcode Template Designer";
		this.Panel1.ResumeLayout(false);
		this.barcodeTemplateDesigner.ResumeLayout(false);
		this.barcodeTemplateDesigner.PerformLayout();
		this.grpbxBarcodeSettings.ResumeLayout(false);
		this.grpbxBarcodeSettings.PerformLayout();
		this.grpbxLabelSettings.ResumeLayout(false);
		this.grpbxLabelSettings.PerformLayout();
		this.grpbxSheetsettings.ResumeLayout(false);
		this.grpbxSheetsettings.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			GetAllRecords();
			if (dtTemplates.Rows.Count <= 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				ReSetControls();
				ddlTemplateName.DataSource = null;
			}
			else
			{
				ddlTemplateName.DataSource = dtTemplates;
				ddlTemplateName.ValueMember = "nd_id";
				ddlTemplateName.DisplayMember = "nd_templateName";
				ddlTemplateName.SelectedIndex = 0;
			}
			DataTable dataTable = new DataTable();
			dataTable = (DataTable)new BarcodeTemplateDesignerDAL().GetAllCustomizeTemplates();
			if (dataTable.Rows.Count <= 0)
			{
				ddlCustomizeTempltes.DataSource = null;
				return;
			}
			DataRow dataRow = dataTable.NewRow();
			dataRow["bpID"] = 0;
			dataRow["bpDesc"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			ddlCustomizeTempltes.DataSource = dataTable;
			ddlCustomizeTempltes.ValueMember = "bpID";
			ddlCustomizeTempltes.DisplayMember = "bpDesc";
			ddlCustomizeTempltes.SelectedValue = RowNumber;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			dtTemplates = new BarcodeTemplateDesignerDAL().GetAllNDBCTemplates();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			foreach (Control control3 in barcodeTemplateDesigner.Controls)
			{
				if (!(control3 is GroupBox))
				{
					continue;
				}
				foreach (Control control4 in control3.Controls)
				{
					if (control4 is TextBox)
					{
						control4.Text = "";
					}
				}
			}
			rdoLaserPrinter.Checked = true;
			ddlTemplateName.Text = "";
			ddlScale.Text = "Millimeter";
			txtbxHorizontalGap.Text = Conversions.ToString(4);
			txtbxVerticalGap.Text = Conversions.ToString(3);
			txtbxBarWidth.Text = Conversions.ToString(0.25);
			txtbxSheetLeftMargin.Text = Conversions.ToString(8);
			txtbxSheetTopMargin.Text = Conversions.ToString(8);
			ddlTemplateName.Focus();
			if (ddlCustomizeTempltes.Items.Count > 0)
			{
				ddlCustomizeTempltes.SelectedIndex = 0;
			}
			btnCopyTemplate.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlTemplateName.Text.Trim(), "", TextCompare: false) == 0)
			{
				ddlTemplateName.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxColumns.Text, "", TextCompare: false) == 0)
			{
				txtbxColumns.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxRows.Text, "", TextCompare: false) == 0)
			{
				txtbxRows.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxLabelWidth.Text, "", TextCompare: false) == 0)
			{
				txtbxLabelWidth.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxLabelHeight.Text, "", TextCompare: false) == 0)
			{
				txtbxLabelHeight.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxHorizontalGap.Text, "", TextCompare: false) == 0)
			{
				txtbxHorizontalGap.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxVerticalGap.Text, "", TextCompare: false) == 0)
			{
				txtbxVerticalGap.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxSheetLeftMargin.Text, "", TextCompare: false) == 0)
			{
				txtbxSheetLeftMargin.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxSheetTopMargin.Text, "", TextCompare: false) == 0)
			{
				txtbxSheetTopMargin.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxBarWidth.Text, "", TextCompare: false) == 0)
			{
				txtbxBarWidth.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxBarHeight.Text, "", TextCompare: false) == 0)
			{
				txtbxBarHeight.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (ddlCustomizeTempltes.SelectedIndex < 0)
			{
				ddlCustomizeTempltes.Focus();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxLabelLeftGap.Text, "", TextCompare: false) == 0)
			{
				txtbxLabelLeftGap.Text = Conversions.ToString(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxLabelTopGap.Text, "", TextCompare: false) == 0)
			{
				txtbxLabelTopGap.Text = Conversions.ToString(0);
			}
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mNDBCtemplate = new BarcodeTemplateDesigner();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "TRUE", TextCompare: false) == 0)
			{
				mNDBCtemplate.ID = Conversions.ToInteger(ddlTemplateName.SelectedValue);
			}
			mNDBCtemplate.TemplateName = ddlTemplateName.Text;
			mNDBCtemplate.SheetTopMargin = Conversion.Val(txtbxSheetTopMargin.Text);
			mNDBCtemplate.SheetLeftMargin = Conversion.Val(txtbxSheetLeftMargin.Text);
			mNDBCtemplate.VerticalGap = Conversion.Val(txtbxVerticalGap.Text);
			mNDBCtemplate.HorizontalGap = Conversion.Val(txtbxHorizontalGap.Text);
			mNDBCtemplate.Columns = Conversion.Val(txtbxColumns.Text);
			mNDBCtemplate.Rows = Conversion.Val(txtbxRows.Text);
			mNDBCtemplate.LabelTopGap = Conversion.Val(txtbxLabelTopGap.Text);
			mNDBCtemplate.LabelLeftGap = Conversion.Val(txtbxLabelLeftGap.Text);
			mNDBCtemplate.LabelWidth = Conversion.Val(txtbxLabelWidth.Text);
			mNDBCtemplate.LabelHeight = Conversion.Val(txtbxLabelHeight.Text);
			mNDBCtemplate.BarWidth = Conversion.Val(txtbxBarWidth.Text);
			mNDBCtemplate.BarHeight = Conversion.Val(txtbxBarHeight.Text);
			mNDBCtemplate.Scale = ddlScale.Text;
			if (rdoLaserPrinter.Checked)
			{
				mNDBCtemplate.PrinterType = true;
			}
			else
			{
				mNDBCtemplate.PrinterType = false;
			}
			mNDBCtemplate.LabelTemplateId = checked((int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(ddlCustomizeTempltes.SelectedValue))));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				FillModel();
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes && new BarcodeTemplateDesignerDAL().Add(mNDBCtemplate, ModUtlVariables.gObjUserInfo.UserID))
				{
					FillCombos();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(ddlTemplateName.SelectedValue, -1, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlTemplateName.Text.Trim(), "", TextCompare: false) != 0) ? true : false)
				{
					FillModel("TRUE");
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new BarcodeTemplateDesignerDAL().UpdateTemplate(mNDBCtemplate, ModUtlVariables.gObjUserInfo.UserID))
					{
						ReSetControls();
						ApplySecurity(global::Utility.Utility.EnumDataMode.New);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(ddlTemplateName.SelectedValue, -1, TextCompare: false) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlTemplateName.Text.Trim(), "", TextCompare: false) != 0) ? true : false)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes && new BarcodeTemplateDesignerDAL().DeleteTemplate(Conversions.ToInteger(ddlTemplateName.SelectedValue), ModUtlVariables.gObjUserInfo.UserID))
				{
					FillCombos();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public double getPageSize()
	{
		return mNDBCtemplate.SheetLeftMargin * 2.0 + mNDBCtemplate.Columns * mNDBCtemplate.LabelWidth + (mNDBCtemplate.Columns - 1.0) * mNDBCtemplate.HorizontalGap;
	}

	private void frmBarcodeTemplate_Activated(object sender, EventArgs e)
	{
		try
		{
			FillCombos();
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			ddlTemplateName.Text = "Enter Template Name";
			ddlTemplateName.SelectAll();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void lblGenerateCustomizeTemplate_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = (MDIParent1)((MdiClient)Parent).Parent;
			mDIParent.mnuCustomizeBarcodePrinting.PerformClick();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnExit", TextCompare: false) == 0)
			{
				Close();
				Dispose();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnCancel", TextCompare: false) == 0)
			{
				FillCombos();
				btnCopyTemplate.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnNew", TextCompare: false) == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				ReSetControls();
				ddlTemplateName.Text = "Enter Template Name";
				ddlTemplateName.SelectAll();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnDelete", TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnUpdate", TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnSave", TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, "btnPrint", TextCompare: false) == 0 && IsValidate())
			{
				FillModel();
				PrintPreviewDialog1.ShowIcon = false;
				PrintPreviewDialog1.Document = PrintDocument1;
				PrintPreviewDialog1.ShowDialog();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
	{
		checked
		{
			try
			{
				double num = 0.0;
				if (!mNDBCtemplate.PrinterType)
				{
					num = 0.0;
				}
				else if (mNDBCtemplate.PrinterType)
				{
					num = Math.Round((210.82 - getPageSize()) / 2.0, 4);
				}
				DataTable dataTable = new DataTable();
				dataTable.Columns.Add("prod_code");
				int num2 = (int)Math.Round(mNDBCtemplate.Rows * mNDBCtemplate.Columns);
				Random random = new Random();
				int num3 = num2;
				int num4 = 0;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					DataRow dataRow = dataTable.NewRow();
					dataRow["prod_code"] = random.Next(1000000, 1000000000).ToString();
					dataTable.Rows.Add(dataRow);
					num4++;
				}
				if (num2 > dataTable.Rows.Count)
				{
					num2 = dataTable.Rows.Count;
				}
				BarcodeProfessional barcodeProfessional = new BarcodeProfessional();
				barcodeProfessional.Symbology = Symbology.Code128;
				double num7 = default(double);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Centimeter.ToString(), TextCompare: false) == 0)
				{
					num7 = 37.7953;
					barcodeProfessional.BarcodeUnit = BarcodeUnit.Centimeter;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Inch.ToString(), TextCompare: false) == 0)
				{
					num7 = 96.0;
					barcodeProfessional.BarcodeUnit = BarcodeUnit.Inch;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Millimeter.ToString(), TextCompare: false) == 0)
				{
					num7 = 3.77;
					barcodeProfessional.BarcodeUnit = BarcodeUnit.Millimeter;
				}
				barcodeProfessional.BarWidth = mNDBCtemplate.BarWidth;
				barcodeProfessional.BarHeight = mNDBCtemplate.BarHeight;
				double num8 = (mNDBCtemplate.SheetLeftMargin + num) * num7;
				double num9 = mNDBCtemplate.SheetTopMargin * num7;
				double num10 = mNDBCtemplate.LabelWidth * num7;
				double num11 = mNDBCtemplate.LabelHeight * num7;
				double num12 = mNDBCtemplate.HorizontalGap * num7;
				double num13 = mNDBCtemplate.VerticalGap * num7;
				DataTable dataTable2 = new DataTable();
				dataTable2 = (DataTable)new BarcodeTemplateDesignerDAL().GetCustomizeSetting(Conversions.ToInteger(ddlCustomizeTempltes.SelectedValue));
				int num14 = 0;
				Font font = new Font("Microsoft Sans Serif", 8f, FontStyle.Regular);
				int num15 = (int)Math.Round(mNDBCtemplate.Columns - 1.0);
				int num16 = 0;
				while (true)
				{
					int num17 = num16;
					int num6 = num15;
					if (num17 > num6)
					{
						break;
					}
					int num18 = (int)Math.Round(mNDBCtemplate.Rows - 1.0);
					int num19 = 0;
					while (true)
					{
						int num20 = num19;
						num6 = num18;
						if (num20 > num6)
						{
							break;
						}
						barcodeProfessional.TextAlignment = Alignment.AboveLeft;
						barcodeProfessional.Code = dataTable.Rows[num14]["prod_code"].ToString();
						barcodeProfessional.CodeAlignment = Alignment.BelowLeft;
						barcodeProfessional.Code128CharSet = Code128.Auto;
						double num21 = mNDBCtemplate.SheetLeftMargin + mNDBCtemplate.LabelLeftGap + num + mNDBCtemplate.LabelWidth * (double)num16 + mNDBCtemplate.HorizontalGap * (double)num16 + Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["CodeX"])) - (double)num16;
						double num22 = mNDBCtemplate.SheetTopMargin - 3.5 + mNDBCtemplate.LabelTopGap + mNDBCtemplate.LabelHeight * (double)num19 + mNDBCtemplate.VerticalGap * (double)num19 + Conversion.Val(RuntimeHelpers.GetObjectValue(dataTable2.Rows[0]["CodeY"])) - (double)num19 * 1.6;
						Graphics graphics = e.Graphics;
						PointF pt = new PointF((float)num21, (float)num22);
						barcodeProfessional.DrawOnCanvas(graphics, pt);
						foreach (DataRow row in dataTable2.Rows)
						{
							string text = "";
							text = ((!((double)row["bpLabelField"].ToString().Length > Conversion.Val(RuntimeHelpers.GetObjectValue(row["bpFieldLength"])))) ? row["bpLabelField"].ToString() : row["bpLabelField"].ToString().Substring(0, (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(row["bpFieldLength"])))));
							double num23 = num8 + 3.5 * num7 + Conversion.Val(RuntimeHelpers.GetObjectValue(row["bpXPosition"])) * num7 + num10 * (double)num16 + num12 * (double)num16 + (double)num16 * 1.5;
							double num24 = num9 - 3.5 * num7 + Conversion.Val(RuntimeHelpers.GetObjectValue(row["bpYPosition"])) * num7 + num11 * (double)num19 + num13 * (double)num19 - (double)(num19 * 2);
							Graphics graphics2 = e.Graphics;
							string s = text;
							Font font2 = barcodeProfessional.Font;
							Brush black = Brushes.Black;
							pt = new PointF((float)num23, (float)num24);
							graphics2.DrawString(s, font2, black, pt);
						}
						num14++;
						num19++;
					}
					num16++;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void txtbxColumns_KeyPress(object sender, KeyPressEventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		if (!char.IsDigit(e.KeyChar) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) != 0))
		{
			e.Handled = true;
		}
	}

	private void ddlScale_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (dtTemplates.Rows.Count <= 0)
			{
				return;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(previousIndexValue, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(previousIndexValue, ddlScale.Text, TextCompare: false) == 0))
			{
				previousIndexValue = ddlScale.Text;
				return;
			}
			double num = 0.0;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(previousIndexValue, BarcodeUnit.Inch.ToString(), TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Centimeter.ToString(), TextCompare: false) == 0))
			{
				num = 2.54;
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(previousIndexValue, BarcodeUnit.Inch.ToString(), TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Millimeter.ToString(), TextCompare: false) == 0))
				{
					num = 25.4;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(previousIndexValue, BarcodeUnit.Centimeter.ToString(), TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Inch.ToString(), TextCompare: false) == 0))
				{
					num = 0.3937;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(previousIndexValue, BarcodeUnit.Centimeter.ToString(), TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Millimeter.ToString(), TextCompare: false) == 0))
				{
					num = 10.0;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(previousIndexValue, BarcodeUnit.Millimeter.ToString(), TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Centimeter.ToString(), TextCompare: false) == 0))
				{
					num = 0.1;
				}
				else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(previousIndexValue, BarcodeUnit.Millimeter.ToString(), TextCompare: false) == 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlScale.Text, BarcodeUnit.Inch.ToString(), TextCompare: false) == 0))
				{
					num = 0.0394;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtbxWidth_KeyPress(object sender, KeyPressEventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		if (((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "0", TextCompare: false) == 0)) & (textBox.Text.Length == 0))
		{
			textBox.Text = "0.";
			e.Handled = true;
			textBox.Select(textBox.Text.Length, 0);
		}
		else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), ".", TextCompare: false) == 0) & !textBox.Text.Contains("."))
		{
			e.Handled = false;
		}
		else if (!char.IsDigit(e.KeyChar) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Conversions.ToString(e.KeyChar), "\b", TextCompare: false) != 0))
		{
			e.Handled = true;
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(textBox.Name, "txtbxBarWidth", TextCompare: false) == 0)
		{
			string inputStr = textBox.Text + e.KeyChar;
			if ((Conversion.Val(inputStr) >= 0.1) & (Conversion.Val(inputStr) <= 0.8))
			{
				e.Handled = false;
			}
			else
			{
				e.Handled = true;
			}
		}
	}

	private void txtbxColumns_Enter(object sender, EventArgs e)
	{
		TextBox textBox = (TextBox)sender;
		textBox.SelectAll();
	}

	private void ddlTemplateName_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((ddlTemplateName.Text.Length == 30) & !char.IsControl(e.KeyChar))
		{
			e.Handled = true;
		}
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ddlTemplateName_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (dtTemplates.Rows.Count > 0)
			{
				int selectedIndex = ddlTemplateName.SelectedIndex;
				txtbxBarHeight.Text = dtTemplates.Rows[selectedIndex][11].ToString();
				txtbxBarWidth.Text = dtTemplates.Rows[selectedIndex][10].ToString();
				txtbxColumns.Text = dtTemplates.Rows[selectedIndex][2].ToString();
				txtbxVerticalGap.Text = dtTemplates.Rows[selectedIndex][8].ToString();
				txtbxHorizontalGap.Text = dtTemplates.Rows[selectedIndex][9].ToString();
				txtbxLabelHeight.Text = dtTemplates.Rows[selectedIndex][5].ToString();
				txtbxLabelLeftGap.Text = dtTemplates.Rows[selectedIndex][7].ToString();
				txtbxLabelTopGap.Text = dtTemplates.Rows[selectedIndex][6].ToString();
				txtbxRows.Text = dtTemplates.Rows[selectedIndex][3].ToString();
				txtbxLabelWidth.Text = dtTemplates.Rows[selectedIndex][4].ToString();
				txtbxSheetTopMargin.Text = dtTemplates.Rows[selectedIndex][12].ToString();
				txtbxSheetLeftMargin.Text = dtTemplates.Rows[selectedIndex][13].ToString();
				ddlScale.Text = dtTemplates.Rows[selectedIndex][14].ToString();
				if (Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[selectedIndex][15].ToString(), "", TextCompare: false) == 0, "True", Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dtTemplates.Rows[selectedIndex][15].ToString(), "True", TextCompare: false) == 0)))
				{
					rdoLaserPrinter.Checked = true;
				}
				else
				{
					rdoLabelPrinter.Checked = true;
				}
				if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dtTemplates.Rows[selectedIndex][16])))
				{
					ddlCustomizeTempltes.SelectedValue = 0;
				}
				else
				{
					ddlCustomizeTempltes.SelectedValue = Convert.ToInt32(dtTemplates.Rows[selectedIndex][16].ToString());
					RowNumber = Convert.ToInt32(dtTemplates.Rows[selectedIndex][16].ToString());
				}
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtbxLabelWidth_Leave(object sender, EventArgs e)
	{
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxLabelLeftGap.Text, "", TextCompare: false) == 0) & (Conversion.Val(txtbxLabelWidth.Text) != 0.0))
		{
			txtbxLabelLeftGap.Text = (Conversion.Val(txtbxLabelWidth.Text) * 0.1).ToString();
		}
	}

	private void txtbxLabelHeight_Leave(object sender, EventArgs e)
	{
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxLabelTopGap.Text, "", TextCompare: false) == 0) & (Conversion.Val(txtbxLabelHeight.Text) != 0.0))
		{
			txtbxLabelTopGap.Text = (Conversion.Val(txtbxLabelHeight.Text) * 0.1).ToString();
		}
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtbxBarHeight.Text, "", TextCompare: false) == 0) & (Conversion.Val(txtbxLabelHeight.Text) != 0.0))
		{
			txtbxBarHeight.Text = (Conversion.Val(txtbxLabelHeight.Text) * 0.2).ToString();
		}
	}

	/// <summary>
	/// </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void txtbxBarWidth_Leave(object sender, EventArgs e)
	{
		try
		{
			if (Convert.ToDouble(Convert.ToDecimal(txtbxBarWidth.Text)) % 0.125 != 0.0)
			{
				decimal value = new decimal(Convert.ToDouble(Convert.ToDecimal(txtbxBarWidth.Text)) / 0.125);
				int num = Convert.ToInt32(value);
				txtbxBarWidth.Text = Conversions.ToString((double)num * 0.125);
			}
			if (Conversion.Val(txtbxBarWidth.Text) < 0.125)
			{
				txtbxBarWidth.Text = Conversions.ToString(0.125);
			}
			else if (Conversion.Val(txtbxBarWidth.Text) > 0.8)
			{
				txtbxBarWidth.Text = Conversions.ToString(0.8);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmBarcodeTemplate_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					Save();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					Delete();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					ReSetControls();
				}
			}
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
				if (e.Control & (e.KeyCode == Keys.X))
				{
					if (btnExit.Enabled)
					{
						Close();
					}
				}
				else
				{
					if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
					{
						return;
					}
					try
					{
						ModUtlVariables.gblnShowHelp = false;
						if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
						{
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Barcode Template Designer");
							ModUtlVariables.gblnShowHelp = true;
						}
						else
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
						}
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
						return;
					}
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ddlCustomizeTempltes_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			txtbxLabelWidth.Text = string.Empty;
			txtbxLabelHeight.Text = string.Empty;
			if (ddlCustomizeTempltes.SelectedIndex > 0)
			{
				DataTable dataTable = (DataTable)new BarcodeTemplateDesignerDAL().GetLabelDetails(Conversions.ToInteger(ddlCustomizeTempltes.SelectedValue));
				if (dataTable.Rows.Count > 0)
				{
					txtbxLabelWidth.Text = dataTable.Rows[0]["bplabelWidth"].ToString();
					txtbxLabelHeight.Text = dataTable.Rows[0]["bpLabelHeight"].ToString();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnCopyTemplate_Click(object sender, EventArgs e)
	{
		try
		{
			ddlTemplateName.Text = string.Empty;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			ddlTemplateName.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBarcodeTemplate_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtbxBarHeight_Leave(object sender, EventArgs e)
	{
		try
		{
			if (Conversions.ToDouble(txtbxBarHeight.Text) < 5.0)
			{
				txtbxBarHeight.Text = Conversions.ToString(5);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
