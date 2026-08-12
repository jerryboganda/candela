using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmBarcodePrintTemplate : Form, IGeneral
{
	private enum EnumGridAll
	{
		TemplateID,
		TemplateName,
		Printer,
		BarType,
		LabelSize,
		LabelColumn
	}

	private enum EnumGridDetail
	{
		ID,
		Sr,
		ProntOnLabel,
		LabelField,
		XPosition,
		YPosition,
		Font,
		Width,
		Height,
		Rotation,
		Bold,
		FieldWidth,
		FieldHeight,
		FieldLength,
		FieldPrefix
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabBarcodeTemplate")]
	private TabControl _TabBarcodeTemplate;

	[AccessedThroughProperty("TabPgTemplate")]
	private TabPage _TabPgTemplate;

	[AccessedThroughProperty("gbPreview")]
	private GroupBox _gbPreview;

	[AccessedThroughProperty("gbMain")]
	private GroupBox _gbMain;

	[AccessedThroughProperty("txtLabelHeight")]
	private TextBox _txtLabelHeight;

	[AccessedThroughProperty("lblLabelHeight")]
	private Label _lblLabelHeight;

	[AccessedThroughProperty("lblLabelWidth")]
	private Label _lblLabelWidth;

	[AccessedThroughProperty("txtLabelWidth")]
	private TextBox _txtLabelWidth;

	[AccessedThroughProperty("ddlColumn")]
	private ComboBox _ddlColumn;

	[AccessedThroughProperty("lblColumns")]
	private Label _lblColumns;

	[AccessedThroughProperty("ddlBarcodeType")]
	private ComboBox _ddlBarcodeType;

	[AccessedThroughProperty("lblBarType")]
	private Label _lblBarType;

	[AccessedThroughProperty("ddlPrinter")]
	private ComboBox _ddlPrinter;

	[AccessedThroughProperty("lblPrinter")]
	private Label _lblPrinter;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("TabPgAllTemplate")]
	private TabPage _TabPgAllTemplate;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("GroupBox17")]
	private GroupBox _GroupBox17;

	[AccessedThroughProperty("UiCtrlGridBarRecord")]
	private uiCtrlGridBar _UiCtrlGridBarRecord;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ddlReadable")]
	private ComboBox _ddlReadable;

	[AccessedThroughProperty("ddlBarRotation")]
	private ComboBox _ddlBarRotation;

	[AccessedThroughProperty("lblRotation")]
	private Label _lblRotation;

	[AccessedThroughProperty("txtBarHeight")]
	private TextBox _txtBarHeight;

	[AccessedThroughProperty("lblBarHeight")]
	private Label _lblBarHeight;

	[AccessedThroughProperty("lblNarrow")]
	private Label _lblNarrow;

	[AccessedThroughProperty("lblReadable")]
	private Label _lblReadable;

	[AccessedThroughProperty("txtBarY")]
	private TextBox _txtBarY;

	[AccessedThroughProperty("txtBarX")]
	private TextBox _txtBarX;

	[AccessedThroughProperty("lblBarY")]
	private Label _lblBarY;

	[AccessedThroughProperty("lblBarX")]
	private Label _lblBarX;

	[AccessedThroughProperty("lblWide")]
	private Label _lblWide;

	[AccessedThroughProperty("lblXDistance")]
	private Label _lblXDistance;

	[AccessedThroughProperty("txtXDistance")]
	private TextBox _txtXDistance;

	[AccessedThroughProperty("grdAllRecord")]
	private GridEX _grdAllRecord;

	[AccessedThroughProperty("UiCtrlGridBar")]
	private uiCtrlGridBar _UiCtrlGridBar;

	[AccessedThroughProperty("grdLableFields")]
	private GridEX _grdLableFields;

	[AccessedThroughProperty("txtMaxLength")]
	private TextBox _txtMaxLength;

	[AccessedThroughProperty("lblMaxLength")]
	private Label _lblMaxLength;

	[AccessedThroughProperty("ImageList")]
	private ImageList _ImageList;

	[AccessedThroughProperty("BtnHelpText")]
	private Button _BtnHelpText;

	[AccessedThroughProperty("lblPrinterPort")]
	private Label _lblPrinterPort;

	[AccessedThroughProperty("txtPrinterPort")]
	private TextBox _txtPrinterPort;

	[AccessedThroughProperty("ddlWide")]
	private ComboBox _ddlWide;

	[AccessedThroughProperty("ddlNarrow")]
	private ComboBox _ddlNarrow;

	[AccessedThroughProperty("pnlLblPreview")]
	private Panel _pnlLblPreview;

	[AccessedThroughProperty("pnlmain")]
	private Panel _pnlmain;

	[AccessedThroughProperty("txtBarWidth")]
	private TextBox _txtBarWidth;

	[AccessedThroughProperty("txtPrintAreaHeight")]
	private TextBox _txtPrintAreaHeight;

	[AccessedThroughProperty("txtPrintAreaWidth")]
	private TextBox _txtPrintAreaWidth;

	[AccessedThroughProperty("lblPrintAreaHeight")]
	private Label _lblPrintAreaHeight;

	[AccessedThroughProperty("lblPrintAreaWidth")]
	private Label _lblPrintAreaWidth;

	[AccessedThroughProperty("chkPrintLogo")]
	private CheckBox _chkPrintLogo;

	[AccessedThroughProperty("btnBrowseLogo")]
	private Button _btnBrowseLogo;

	[AccessedThroughProperty("dlg_Logo")]
	private OpenFileDialog _dlg_Logo;

	[AccessedThroughProperty("LogoBox")]
	private PictureBox _LogoBox;

	[AccessedThroughProperty("lblBarcodeTemplateDesigner")]
	private LinkLabel _lblBarcodeTemplateDesigner;

	[AccessedThroughProperty("lblFont")]
	private Label _lblFont;

	[AccessedThroughProperty("ddlFont")]
	private ComboBox _ddlFont;

	[AccessedThroughProperty("chkDefaultPrinter")]
	private CheckBox _chkDefaultPrinter;

	[AccessedThroughProperty("btnCopyTemplate")]
	private Button _btnCopyTemplate;

	[AccessedThroughProperty("chkRFID")]
	private CheckBox _chkRFID;

	private frmDesigner frm;

	private NameValueCollection mobjControlList;

	private BarcodePrintTemplate mobjModel;

	private int intPkId;

	private int Mode;

	private double XCorrection;

	private double YCorrection;

	private double Factor;

	private new Control ActiveControl;

	internal virtual TabControl TabBarcodeTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabBarcodeTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabBarcodeTemplate = value;
		}
	}

	internal virtual TabPage TabPgTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgTemplate = value;
		}
	}

	internal virtual GroupBox gbPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _gbPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gbPreview = value;
		}
	}

	internal virtual GroupBox gbMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _gbMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_gbMain = value;
		}
	}

	internal virtual TextBox txtLabelHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLabelHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelHeight_Leave;
			KeyPressEventHandler value3 = txtLabelWidth_KeyPress;
			EventHandler value4 = txtLabelWidth_Click;
			if (_txtLabelHeight != null)
			{
				_txtLabelHeight.Leave -= value2;
				_txtLabelHeight.KeyPress -= value3;
				_txtLabelHeight.Click -= value4;
			}
			_txtLabelHeight = value;
			if (_txtLabelHeight != null)
			{
				_txtLabelHeight.Leave += value2;
				_txtLabelHeight.KeyPress += value3;
				_txtLabelHeight.Click += value4;
			}
		}
	}

	internal virtual Label lblLabelHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLabelHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblLabelHeight != null)
			{
				_lblLabelHeight.Click -= value2;
			}
			_lblLabelHeight = value;
			if (_lblLabelHeight != null)
			{
				_lblLabelHeight.Click += value2;
			}
		}
	}

	internal virtual Label lblLabelWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLabelWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblLabelWidth != null)
			{
				_lblLabelWidth.Click -= value2;
			}
			_lblLabelWidth = value;
			if (_lblLabelWidth != null)
			{
				_lblLabelWidth.Click += value2;
			}
		}
	}

	internal virtual TextBox txtLabelWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLabelWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Leave;
			KeyPressEventHandler value3 = txtLabelWidth_KeyPress;
			EventHandler value4 = txtLabelWidth_Click;
			if (_txtLabelWidth != null)
			{
				_txtLabelWidth.Leave -= value2;
				_txtLabelWidth.KeyPress -= value3;
				_txtLabelWidth.Click -= value4;
			}
			_txtLabelWidth = value;
			if (_txtLabelWidth != null)
			{
				_txtLabelWidth.Leave += value2;
				_txtLabelWidth.KeyPress += value3;
				_txtLabelWidth.Click += value4;
			}
		}
	}

	internal virtual ComboBox ddlColumn
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlColumn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_ddlColumn != null)
			{
				_ddlColumn.Click -= value2;
			}
			_ddlColumn = value;
			if (_ddlColumn != null)
			{
				_ddlColumn.Click += value2;
			}
		}
	}

	internal virtual Label lblColumns
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblColumns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblColumns != null)
			{
				_lblColumns.Click -= value2;
			}
			_lblColumns = value;
			if (_lblColumns != null)
			{
				_lblColumns.Click += value2;
			}
		}
	}

	internal virtual ComboBox ddlBarcodeType
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlBarcodeType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			EventHandler value3 = ddlBarcodeType_SelectedIndexChanged;
			if (_ddlBarcodeType != null)
			{
				_ddlBarcodeType.Click -= value2;
				_ddlBarcodeType.SelectedIndexChanged -= value3;
			}
			_ddlBarcodeType = value;
			if (_ddlBarcodeType != null)
			{
				_ddlBarcodeType.Click += value2;
				_ddlBarcodeType.SelectedIndexChanged += value3;
			}
		}
	}

	internal virtual Label lblBarType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblBarType != null)
			{
				_lblBarType.Click -= value2;
			}
			_lblBarType = value;
			if (_lblBarType != null)
			{
				_lblBarType.Click += value2;
			}
		}
	}

	internal virtual ComboBox ddlPrinter
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlPrinter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlPrinter_SelectedIndexChanged;
			EventHandler value3 = ddlPrinter_DragLeave;
			EventHandler value4 = txtLabelWidth_Click;
			if (_ddlPrinter != null)
			{
				_ddlPrinter.SelectedIndexChanged -= value2;
				_ddlPrinter.DragLeave -= value3;
				_ddlPrinter.Click -= value4;
			}
			_ddlPrinter = value;
			if (_ddlPrinter != null)
			{
				_ddlPrinter.SelectedIndexChanged += value2;
				_ddlPrinter.DragLeave += value3;
				_ddlPrinter.Click += value4;
			}
		}
	}

	internal virtual Label lblPrinter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPrinter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblPrinter != null)
			{
				_lblPrinter.Click -= value2;
			}
			_lblPrinter = value;
			if (_lblPrinter != null)
			{
				_lblPrinter.Click += value2;
			}
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_txtName != null)
			{
				_txtName.Click -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.Click += value2;
			}
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblName != null)
			{
				_lblName.Click -= value2;
			}
			_lblName = value;
			if (_lblName != null)
			{
				_lblName.Click += value2;
			}
		}
	}

	internal virtual TabPage TabPgAllTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgAllTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgAllTemplate = value;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual Button btnFirst
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFirst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual Button btnPrevious
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrevious;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual Button btnNext
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual Button btnLast
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLast;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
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
			EventHandler value2 = btnSave_Click;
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
			EventHandler value2 = btnSave_Click;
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

	internal virtual GroupBox GroupBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox17 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBarRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBarRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBarRecord = value;
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual ComboBox ddlReadable
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlReadable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_ddlReadable != null)
			{
				_ddlReadable.Click -= value2;
			}
			_ddlReadable = value;
			if (_ddlReadable != null)
			{
				_ddlReadable.Click += value2;
			}
		}
	}

	internal virtual ComboBox ddlBarRotation
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlBarRotation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_ddlBarRotation != null)
			{
				_ddlBarRotation.Click -= value2;
			}
			_ddlBarRotation = value;
			if (_ddlBarRotation != null)
			{
				_ddlBarRotation.Click += value2;
			}
		}
	}

	internal virtual Label lblRotation
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblRotation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblRotation != null)
			{
				_lblRotation.Click -= value2;
			}
			_lblRotation = value;
			if (_lblRotation != null)
			{
				_lblRotation.Click += value2;
			}
		}
	}

	internal virtual TextBox txtBarHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBarHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_txtBarHeight != null)
			{
				_txtBarHeight.Click -= value2;
			}
			_txtBarHeight = value;
			if (_txtBarHeight != null)
			{
				_txtBarHeight.Click += value2;
			}
		}
	}

	internal virtual Label lblBarHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblBarHeight != null)
			{
				_lblBarHeight.Click -= value2;
			}
			_lblBarHeight = value;
			if (_lblBarHeight != null)
			{
				_lblBarHeight.Click += value2;
			}
		}
	}

	internal virtual Label lblNarrow
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNarrow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblNarrow != null)
			{
				_lblNarrow.Click -= value2;
			}
			_lblNarrow = value;
			if (_lblNarrow != null)
			{
				_lblNarrow.Click += value2;
			}
		}
	}

	internal virtual Label lblReadable
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReadable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblReadable != null)
			{
				_lblReadable.Click -= value2;
			}
			_lblReadable = value;
			if (_lblReadable != null)
			{
				_lblReadable.Click += value2;
			}
		}
	}

	internal virtual TextBox txtBarY
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBarY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtLabelWidth_KeyPress;
			EventHandler value3 = txtLabelWidth_Click;
			EventHandler value4 = txtBarX_GotFocus;
			if (_txtBarY != null)
			{
				_txtBarY.KeyPress -= value2;
				_txtBarY.Click -= value3;
				_txtBarY.GotFocus -= value4;
			}
			_txtBarY = value;
			if (_txtBarY != null)
			{
				_txtBarY.KeyPress += value2;
				_txtBarY.Click += value3;
				_txtBarY.GotFocus += value4;
			}
		}
	}

	internal virtual TextBox txtBarX
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBarX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtLabelWidth_KeyPress;
			EventHandler value3 = txtLabelWidth_Click;
			EventHandler value4 = txtBarX_GotFocus;
			if (_txtBarX != null)
			{
				_txtBarX.KeyPress -= value2;
				_txtBarX.Click -= value3;
				_txtBarX.GotFocus -= value4;
			}
			_txtBarX = value;
			if (_txtBarX != null)
			{
				_txtBarX.KeyPress += value2;
				_txtBarX.Click += value3;
				_txtBarX.GotFocus += value4;
			}
		}
	}

	internal virtual Label lblBarY
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblBarY != null)
			{
				_lblBarY.Click -= value2;
			}
			_lblBarY = value;
			if (_lblBarY != null)
			{
				_lblBarY.Click += value2;
			}
		}
	}

	internal virtual Label lblBarX
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblBarX != null)
			{
				_lblBarX.Click -= value2;
			}
			_lblBarX = value;
			if (_lblBarX != null)
			{
				_lblBarX.Click += value2;
			}
		}
	}

	internal virtual Label lblWide
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblWide != null)
			{
				_lblWide.Click -= value2;
			}
			_lblWide = value;
			if (_lblWide != null)
			{
				_lblWide.Click += value2;
			}
		}
	}

	internal virtual Label lblXDistance
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblXDistance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblXDistance != null)
			{
				_lblXDistance.Click -= value2;
			}
			_lblXDistance = value;
			if (_lblXDistance != null)
			{
				_lblXDistance.Click += value2;
			}
		}
	}

	internal virtual TextBox txtXDistance
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtXDistance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtLabelWidth_KeyPress;
			EventHandler value3 = txtLabelWidth_Click;
			if (_txtXDistance != null)
			{
				_txtXDistance.KeyPress -= value2;
				_txtXDistance.Click -= value3;
			}
			_txtXDistance = value;
			if (_txtXDistance != null)
			{
				_txtXDistance.KeyPress += value2;
				_txtXDistance.Click += value3;
			}
		}
	}

	internal virtual GridEX grdAllRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = grdAllRecord_DoubleClick;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.RowDoubleClick -= value2;
			}
			_grdAllRecord = value;
			if (_grdAllRecord != null)
			{
				_grdAllRecord.RowDoubleClick += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar = value;
		}
	}

	internal virtual GridEX grdLableFields
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdLableFields;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdLableFields_UpdatingCell;
			EventHandler value3 = grdLableFields_GotFocus;
			EditingCellEventHandler value4 = grdLableFields_EditingCell;
			if (_grdLableFields != null)
			{
				_grdLableFields.UpdatingCell -= value2;
				_grdLableFields.GotFocus -= value3;
				_grdLableFields.EditingCell -= value4;
			}
			_grdLableFields = value;
			if (_grdLableFields != null)
			{
				_grdLableFields.UpdatingCell += value2;
				_grdLableFields.GotFocus += value3;
				_grdLableFields.EditingCell += value4;
			}
		}
	}

	internal virtual TextBox txtMaxLength
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMaxLength;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMaxLength_KeyPress;
			EventHandler value3 = txtLabelWidth_Click;
			if (_txtMaxLength != null)
			{
				_txtMaxLength.KeyPress -= value2;
				_txtMaxLength.Click -= value3;
			}
			_txtMaxLength = value;
			if (_txtMaxLength != null)
			{
				_txtMaxLength.KeyPress += value2;
				_txtMaxLength.Click += value3;
			}
		}
	}

	internal virtual Label lblMaxLength
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMaxLength;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblMaxLength != null)
			{
				_lblMaxLength.Click -= value2;
			}
			_lblMaxLength = value;
			if (_lblMaxLength != null)
			{
				_lblMaxLength.Click += value2;
			}
		}
	}

	internal virtual ImageList ImageList
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList = value;
		}
	}

	internal virtual Button BtnHelpText
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnHelpText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnHelpText_Click;
			if (_BtnHelpText != null)
			{
				_BtnHelpText.Click -= value2;
			}
			_BtnHelpText = value;
			if (_BtnHelpText != null)
			{
				_BtnHelpText.Click += value2;
			}
		}
	}

	internal virtual Label lblPrinterPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPrinterPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_lblPrinterPort != null)
			{
				_lblPrinterPort.Click -= value2;
			}
			_lblPrinterPort = value;
			if (_lblPrinterPort != null)
			{
				_lblPrinterPort.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPrinterPort
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrinterPort;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtLabelWidth_Click;
			if (_txtPrinterPort != null)
			{
				_txtPrinterPort.Click -= value2;
			}
			_txtPrinterPort = value;
			if (_txtPrinterPort != null)
			{
				_txtPrinterPort.Click += value2;
			}
		}
	}

	internal virtual ComboBox ddlWide
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlWide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlWide = value;
		}
	}

	internal virtual ComboBox ddlNarrow
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlNarrow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlNarrow = value;
		}
	}

	internal virtual Panel pnlLblPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlLblPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlLblPreview = value;
		}
	}

	internal virtual Panel pnlmain
	{
		[DebuggerNonUserCode]
		get
		{
			return _pnlmain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_pnlmain = value;
		}
	}

	internal virtual TextBox txtBarWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBarWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBarWidth = value;
		}
	}

	internal virtual TextBox txtPrintAreaHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrintAreaHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrintAreaHeight = value;
		}
	}

	internal virtual TextBox txtPrintAreaWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPrintAreaWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPrintAreaWidth = value;
		}
	}

	internal virtual Label lblPrintAreaHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPrintAreaHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPrintAreaHeight = value;
		}
	}

	internal virtual Label lblPrintAreaWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPrintAreaWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPrintAreaWidth = value;
		}
	}

	internal virtual CheckBox chkPrintLogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkPrintLogo_CheckedChanged;
			if (_chkPrintLogo != null)
			{
				_chkPrintLogo.CheckedChanged -= value2;
			}
			_chkPrintLogo = value;
			if (_chkPrintLogo != null)
			{
				_chkPrintLogo.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnBrowseLogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBrowseLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBrowseLogo_Click;
			if (_btnBrowseLogo != null)
			{
				_btnBrowseLogo.Click -= value2;
			}
			_btnBrowseLogo = value;
			if (_btnBrowseLogo != null)
			{
				_btnBrowseLogo.Click += value2;
			}
		}
	}

	internal virtual OpenFileDialog dlg_Logo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlg_Logo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dlg_Logo = value;
		}
	}

	internal virtual PictureBox LogoBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _LogoBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LogoBox = value;
		}
	}

	internal virtual LinkLabel lblBarcodeTemplateDesigner
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBarcodeTemplateDesigner;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = lblBarcodeTemplateDesigner_LinkClicked;
			if (_lblBarcodeTemplateDesigner != null)
			{
				_lblBarcodeTemplateDesigner.LinkClicked -= value2;
			}
			_lblBarcodeTemplateDesigner = value;
			if (_lblBarcodeTemplateDesigner != null)
			{
				_lblBarcodeTemplateDesigner.LinkClicked += value2;
			}
		}
	}

	internal virtual Label lblFont
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFont;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFont = value;
		}
	}

	internal virtual ComboBox ddlFont
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlFont;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlFont = value;
		}
	}

	internal virtual CheckBox chkDefaultPrinter
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDefaultPrinter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkDefaultPrinter_CheckedChanged;
			if (_chkDefaultPrinter != null)
			{
				_chkDefaultPrinter.CheckedChanged -= value2;
			}
			_chkDefaultPrinter = value;
			if (_chkDefaultPrinter != null)
			{
				_chkDefaultPrinter.CheckedChanged += value2;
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

	internal virtual CheckBox chkRFID
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRFID;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkRFID_CheckedChanged;
			if (_chkRFID != null)
			{
				_chkRFID.CheckedChanged -= value2;
			}
			_chkRFID = value;
			if (_chkRFID != null)
			{
				_chkRFID.CheckedChanged += value2;
			}
		}
	}

	public frmBarcodePrintTemplate()
	{
		base.Activated += frmBarcodePrintTemplate_Activated;
		base.FormClosing += frmBarcodePrintTemplate_FormClosing;
		base.KeyDown += frmBarcodePrintTemplate_KeyDown;
		base.Load += frmBarcodePrintTemplate_Load;
		__ENCAddToList(this);
		frm = new frmDesigner();
		XCorrection = 1.0;
		YCorrection = 1.0;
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
		this.components = new System.ComponentModel.Container();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmBarcodePrintTemplate));
		this.TabBarcodeTemplate = new System.Windows.Forms.TabControl();
		this.TabPgTemplate = new System.Windows.Forms.TabPage();
		this.pnlLblPreview = new System.Windows.Forms.Panel();
		this.btnCopyTemplate = new System.Windows.Forms.Button();
		this.lblBarcodeTemplateDesigner = new System.Windows.Forms.LinkLabel();
		this.gbPreview = new System.Windows.Forms.GroupBox();
		this.grdLableFields = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblFont = new System.Windows.Forms.Label();
		this.btnBrowseLogo = new System.Windows.Forms.Button();
		this.ddlFont = new System.Windows.Forms.ComboBox();
		this.LogoBox = new System.Windows.Forms.PictureBox();
		this.ddlWide = new System.Windows.Forms.ComboBox();
		this.ddlNarrow = new System.Windows.Forms.ComboBox();
		this.lblWide = new System.Windows.Forms.Label();
		this.ddlReadable = new System.Windows.Forms.ComboBox();
		this.ddlBarRotation = new System.Windows.Forms.ComboBox();
		this.lblRotation = new System.Windows.Forms.Label();
		this.txtBarHeight = new System.Windows.Forms.TextBox();
		this.lblBarHeight = new System.Windows.Forms.Label();
		this.lblNarrow = new System.Windows.Forms.Label();
		this.lblReadable = new System.Windows.Forms.Label();
		this.txtBarY = new System.Windows.Forms.TextBox();
		this.txtBarX = new System.Windows.Forms.TextBox();
		this.lblBarY = new System.Windows.Forms.Label();
		this.lblBarX = new System.Windows.Forms.Label();
		this.gbMain = new System.Windows.Forms.GroupBox();
		this.chkRFID = new System.Windows.Forms.CheckBox();
		this.chkDefaultPrinter = new System.Windows.Forms.CheckBox();
		this.chkPrintLogo = new System.Windows.Forms.CheckBox();
		this.lblPrintAreaHeight = new System.Windows.Forms.Label();
		this.lblPrintAreaWidth = new System.Windows.Forms.Label();
		this.txtPrintAreaHeight = new System.Windows.Forms.TextBox();
		this.txtPrintAreaWidth = new System.Windows.Forms.TextBox();
		this.txtLabelWidth = new System.Windows.Forms.TextBox();
		this.txtPrinterPort = new System.Windows.Forms.TextBox();
		this.lblLabelWidth = new System.Windows.Forms.Label();
		this.lblPrinterPort = new System.Windows.Forms.Label();
		this.lblLabelHeight = new System.Windows.Forms.Label();
		this.txtLabelHeight = new System.Windows.Forms.TextBox();
		this.lblXDistance = new System.Windows.Forms.Label();
		this.txtXDistance = new System.Windows.Forms.TextBox();
		this.txtMaxLength = new System.Windows.Forms.TextBox();
		this.lblMaxLength = new System.Windows.Forms.Label();
		this.ddlColumn = new System.Windows.Forms.ComboBox();
		this.lblColumns = new System.Windows.Forms.Label();
		this.ddlBarcodeType = new System.Windows.Forms.ComboBox();
		this.lblBarType = new System.Windows.Forms.Label();
		this.ddlPrinter = new System.Windows.Forms.ComboBox();
		this.lblPrinter = new System.Windows.Forms.Label();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.TabPgAllTemplate = new System.Windows.Forms.TabPage();
		this.GroupBox17 = new System.Windows.Forms.GroupBox();
		this.grdAllRecord = new Janus.Windows.GridEX.GridEX();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.txtBarWidth = new System.Windows.Forms.TextBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.ImageList = new System.Windows.Forms.ImageList(this.components);
		this.BtnHelpText = new System.Windows.Forms.Button();
		this.pnlmain = new System.Windows.Forms.Panel();
		this.dlg_Logo = new System.Windows.Forms.OpenFileDialog();
		this.UiCtrlGridBar = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBarRecord = new Candela.uiCtrlGridBar();
		this.TabBarcodeTemplate.SuspendLayout();
		this.TabPgTemplate.SuspendLayout();
		this.pnlLblPreview.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdLableFields).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.LogoBox).BeginInit();
		this.gbMain.SuspendLayout();
		this.TabPgAllTemplate.SuspendLayout();
		this.GroupBox17.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).BeginInit();
		this.Panel1.SuspendLayout();
		this.pnlmain.SuspendLayout();
		this.SuspendLayout();
		this.TabBarcodeTemplate.Controls.Add(this.TabPgTemplate);
		this.TabBarcodeTemplate.Controls.Add(this.TabPgAllTemplate);
		System.Windows.Forms.TabControl tabBarcodeTemplate = this.TabBarcodeTemplate;
		System.Drawing.Point location = new System.Drawing.Point(2, 2);
		tabBarcodeTemplate.Location = location;
		System.Windows.Forms.TabControl tabBarcodeTemplate2 = this.TabBarcodeTemplate;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabBarcodeTemplate2.Margin = margin;
		this.TabBarcodeTemplate.Name = "TabBarcodeTemplate";
		System.Windows.Forms.TabControl tabBarcodeTemplate3 = this.TabBarcodeTemplate;
		location = new System.Drawing.Point(0, 0);
		tabBarcodeTemplate3.Padding = location;
		this.TabBarcodeTemplate.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabBarcodeTemplate4 = this.TabBarcodeTemplate;
		System.Drawing.Size size = new System.Drawing.Size(1027, 549);
		tabBarcodeTemplate4.Size = size;
		this.TabBarcodeTemplate.TabIndex = 0;
		this.TabPgTemplate.Controls.Add(this.pnlLblPreview);
		this.TabPgTemplate.Controls.Add(this.UiCtrlGridBar);
		this.TabPgTemplate.Controls.Add(this.grdLableFields);
		this.TabPgTemplate.Controls.Add(this.GroupBox1);
		this.TabPgTemplate.Controls.Add(this.gbMain);
		System.Windows.Forms.TabPage tabPgTemplate = this.TabPgTemplate;
		location = new System.Drawing.Point(4, 22);
		tabPgTemplate.Location = location;
		System.Windows.Forms.TabPage tabPgTemplate2 = this.TabPgTemplate;
		margin = new System.Windows.Forms.Padding(0);
		tabPgTemplate2.Margin = margin;
		this.TabPgTemplate.Name = "TabPgTemplate";
		System.Windows.Forms.TabPage tabPgTemplate3 = this.TabPgTemplate;
		size = new System.Drawing.Size(1019, 523);
		tabPgTemplate3.Size = size;
		this.TabPgTemplate.TabIndex = 0;
		this.TabPgTemplate.Tag = "3";
		this.TabPgTemplate.Text = "Barcode Template";
		this.TabPgTemplate.UseVisualStyleBackColor = true;
		this.pnlLblPreview.Controls.Add(this.btnCopyTemplate);
		this.pnlLblPreview.Controls.Add(this.lblBarcodeTemplateDesigner);
		this.pnlLblPreview.Controls.Add(this.gbPreview);
		System.Windows.Forms.Panel panel = this.pnlLblPreview;
		location = new System.Drawing.Point(612, 3);
		panel.Location = location;
		this.pnlLblPreview.Name = "pnlLblPreview";
		System.Windows.Forms.Panel panel2 = this.pnlLblPreview;
		size = new System.Drawing.Size(402, 520);
		panel2.Size = size;
		this.pnlLblPreview.TabIndex = 5;
		this.btnCopyTemplate.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnCopyTemplate;
		location = new System.Drawing.Point(12, 13);
		button.Location = location;
		this.btnCopyTemplate.Name = "btnCopyTemplate";
		System.Windows.Forms.Button button2 = this.btnCopyTemplate;
		size = new System.Drawing.Size(93, 21);
		button2.Size = size;
		this.btnCopyTemplate.TabIndex = 55;
		this.btnCopyTemplate.Text = "Copy Template";
		this.btnCopyTemplate.UseVisualStyleBackColor = true;
		this.lblBarcodeTemplateDesigner.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.lblBarcodeTemplateDesigner;
		location = new System.Drawing.Point(111, 16);
		linkLabel.Location = location;
		this.lblBarcodeTemplateDesigner.Name = "lblBarcodeTemplateDesigner";
		System.Windows.Forms.LinkLabel linkLabel2 = this.lblBarcodeTemplateDesigner;
		size = new System.Drawing.Size(139, 13);
		linkLabel2.Size = size;
		this.lblBarcodeTemplateDesigner.TabIndex = 73;
		this.lblBarcodeTemplateDesigner.TabStop = true;
		this.lblBarcodeTemplateDesigner.Text = "Barcode Template Designer";
		this.gbPreview.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.gbPreview;
		location = new System.Drawing.Point(3, 40);
		groupBox.Location = location;
		this.gbPreview.Name = "gbPreview";
		System.Windows.Forms.GroupBox groupBox2 = this.gbPreview;
		size = new System.Drawing.Size(401, 418);
		groupBox2.Size = size;
		this.gbPreview.TabIndex = 4;
		this.gbPreview.TabStop = false;
		this.gbPreview.Text = "Label Preview";
		this.grdLableFields.AutomaticSort = false;
		gridEXLayout.LayoutString = resources.GetString("grdLableFields_DesignTimeLayout.LayoutString");
		this.grdLableFields.DesignTimeLayout = gridEXLayout;
		this.grdLableFields.EmptyRows = true;
		this.grdLableFields.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdLableFields.GroupByBoxVisible = false;
		this.grdLableFields.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdLableFields;
		location = new System.Drawing.Point(8, 197);
		gridEX.Location = location;
		this.grdLableFields.Name = "grdLableFields";
		this.grdLableFields.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdLableFields;
		size = new System.Drawing.Size(603, 318);
		gridEX2.Size = size;
		this.grdLableFields.TabIndex = 3;
		this.grdLableFields.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdLableFields.Tag = "NotSearchScreen";
		this.grdLableFields.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.lblFont);
		this.GroupBox1.Controls.Add(this.btnBrowseLogo);
		this.GroupBox1.Controls.Add(this.ddlFont);
		this.GroupBox1.Controls.Add(this.LogoBox);
		this.GroupBox1.Controls.Add(this.ddlWide);
		this.GroupBox1.Controls.Add(this.ddlNarrow);
		this.GroupBox1.Controls.Add(this.lblWide);
		this.GroupBox1.Controls.Add(this.ddlReadable);
		this.GroupBox1.Controls.Add(this.ddlBarRotation);
		this.GroupBox1.Controls.Add(this.lblRotation);
		this.GroupBox1.Controls.Add(this.txtBarHeight);
		this.GroupBox1.Controls.Add(this.lblBarHeight);
		this.GroupBox1.Controls.Add(this.lblNarrow);
		this.GroupBox1.Controls.Add(this.lblReadable);
		this.GroupBox1.Controls.Add(this.txtBarY);
		this.GroupBox1.Controls.Add(this.txtBarX);
		this.GroupBox1.Controls.Add(this.lblBarY);
		this.GroupBox1.Controls.Add(this.lblBarX);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 105);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(605, 55);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Barcode Setting";
		this.lblFont.AutoSize = true;
		System.Windows.Forms.Label label = this.lblFont;
		location = new System.Drawing.Point(283, 11);
		label.Location = location;
		this.lblFont.Name = "lblFont";
		System.Windows.Forms.Label label2 = this.lblFont;
		size = new System.Drawing.Size(28, 13);
		label2.Size = size;
		this.lblFont.TabIndex = 31;
		this.lblFont.Text = "Font";
		this.lblFont.Visible = false;
		this.btnBrowseLogo.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button3 = this.btnBrowseLogo;
		location = new System.Drawing.Point(555, 26);
		button3.Location = location;
		this.btnBrowseLogo.Name = "btnBrowseLogo";
		System.Windows.Forms.Button button4 = this.btnBrowseLogo;
		size = new System.Drawing.Size(50, 21);
		button4.Size = size;
		this.btnBrowseLogo.TabIndex = 53;
		this.btnBrowseLogo.Text = "Browse Logo";
		this.btnBrowseLogo.UseVisualStyleBackColor = true;
		this.btnBrowseLogo.Visible = false;
		this.ddlFont.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlFont;
		location = new System.Drawing.Point(282, 29);
		comboBox.Location = location;
		this.ddlFont.Name = "ddlFont";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlFont;
		size = new System.Drawing.Size(124, 21);
		comboBox2.Size = size;
		this.ddlFont.TabIndex = 30;
		this.ddlFont.Visible = false;
		this.LogoBox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		this.LogoBox.Image = (System.Drawing.Image)resources.GetObject("LogoBox.Image");
		System.Windows.Forms.PictureBox logoBox = this.LogoBox;
		location = new System.Drawing.Point(412, 24);
		logoBox.Location = location;
		this.LogoBox.Name = "LogoBox";
		System.Windows.Forms.PictureBox logoBox2 = this.LogoBox;
		size = new System.Drawing.Size(141, 25);
		logoBox2.Size = size;
		this.LogoBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.LogoBox.TabIndex = 29;
		this.LogoBox.TabStop = false;
		this.LogoBox.Visible = false;
		this.ddlWide.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlWide.FormattingEnabled = true;
		this.ddlWide.Items.AddRange(new object[4] { "0", "90", "180", "270" });
		System.Windows.Forms.ComboBox comboBox3 = this.ddlWide;
		location = new System.Drawing.Point(518, 30);
		comboBox3.Location = location;
		this.ddlWide.Name = "ddlWide";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlWide;
		size = new System.Drawing.Size(73, 21);
		comboBox4.Size = size;
		this.ddlWide.TabIndex = 15;
		this.ddlWide.Tag = "IsRequired";
		this.ddlNarrow.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlNarrow.FormattingEnabled = true;
		this.ddlNarrow.Items.AddRange(new object[4] { "0", "90", "180", "270" });
		System.Windows.Forms.ComboBox comboBox5 = this.ddlNarrow;
		location = new System.Drawing.Point(439, 30);
		comboBox5.Location = location;
		this.ddlNarrow.Name = "ddlNarrow";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlNarrow;
		size = new System.Drawing.Size(73, 21);
		comboBox6.Size = size;
		this.ddlNarrow.TabIndex = 14;
		this.ddlNarrow.Tag = "IsRequired";
		System.Windows.Forms.Label label3 = this.lblWide;
		location = new System.Drawing.Point(515, 14);
		label3.Location = location;
		this.lblWide.Name = "lblWide";
		System.Windows.Forms.Label label4 = this.lblWide;
		size = new System.Drawing.Size(63, 13);
		label4.Size = size;
		this.lblWide.TabIndex = 6;
		this.lblWide.Text = "Wide";
		this.ddlReadable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlReadable.FormattingEnabled = true;
		this.ddlReadable.Items.AddRange(new object[2] { "No", "Yes" });
		System.Windows.Forms.ComboBox comboBox7 = this.ddlReadable;
		location = new System.Drawing.Point(175, 30);
		comboBox7.Location = location;
		this.ddlReadable.Name = "ddlReadable";
		System.Windows.Forms.ComboBox comboBox8 = this.ddlReadable;
		size = new System.Drawing.Size(100, 21);
		comboBox8.Size = size;
		this.ddlReadable.TabIndex = 9;
		this.ddlReadable.Tag = "IsRequired";
		this.ddlBarRotation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlBarRotation.FormattingEnabled = true;
		this.ddlBarRotation.Items.AddRange(new object[4] { "0", "90", "180", "270" });
		System.Windows.Forms.ComboBox comboBox9 = this.ddlBarRotation;
		location = new System.Drawing.Point(360, 30);
		comboBox9.Location = location;
		this.ddlBarRotation.Name = "ddlBarRotation";
		System.Windows.Forms.ComboBox comboBox10 = this.ddlBarRotation;
		size = new System.Drawing.Size(73, 21);
		comboBox10.Size = size;
		this.ddlBarRotation.TabIndex = 11;
		this.ddlBarRotation.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.lblRotation;
		location = new System.Drawing.Point(357, 14);
		label5.Location = location;
		this.lblRotation.Name = "lblRotation";
		System.Windows.Forms.Label label6 = this.lblRotation;
		size = new System.Drawing.Size(73, 13);
		label6.Size = size;
		this.lblRotation.TabIndex = 4;
		this.lblRotation.Text = "Rotation";
		System.Windows.Forms.TextBox textBox = this.txtBarHeight;
		location = new System.Drawing.Point(281, 30);
		textBox.Location = location;
		this.txtBarHeight.MaxLength = 50;
		this.txtBarHeight.Name = "txtBarHeight";
		System.Windows.Forms.TextBox textBox2 = this.txtBarHeight;
		size = new System.Drawing.Size(73, 20);
		textBox2.Size = size;
		this.txtBarHeight.TabIndex = 10;
		this.txtBarHeight.Tag = "IsRequired";
		this.txtBarHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Label label7 = this.lblBarHeight;
		location = new System.Drawing.Point(278, 12);
		label7.Location = location;
		this.lblBarHeight.Name = "lblBarHeight";
		System.Windows.Forms.Label label8 = this.lblBarHeight;
		size = new System.Drawing.Size(73, 13);
		label8.Size = size;
		this.lblBarHeight.TabIndex = 3;
		this.lblBarHeight.Text = "Bar Height";
		System.Windows.Forms.Label label9 = this.lblNarrow;
		location = new System.Drawing.Point(436, 14);
		label9.Location = location;
		this.lblNarrow.Name = "lblNarrow";
		System.Windows.Forms.Label label10 = this.lblNarrow;
		size = new System.Drawing.Size(73, 13);
		label10.Size = size;
		this.lblNarrow.TabIndex = 5;
		this.lblNarrow.Text = "Narrow";
		System.Windows.Forms.Label label11 = this.lblReadable;
		location = new System.Drawing.Point(172, 12);
		label11.Location = location;
		this.lblReadable.Name = "lblReadable";
		System.Windows.Forms.Label label12 = this.lblReadable;
		size = new System.Drawing.Size(100, 13);
		label12.Size = size;
		this.lblReadable.TabIndex = 2;
		this.lblReadable.Text = "Readable Code";
		System.Windows.Forms.TextBox textBox3 = this.txtBarY;
		location = new System.Drawing.Point(96, 31);
		textBox3.Location = location;
		this.txtBarY.MaxLength = 50;
		this.txtBarY.Name = "txtBarY";
		System.Windows.Forms.TextBox textBox4 = this.txtBarY;
		size = new System.Drawing.Size(73, 20);
		textBox4.Size = size;
		this.txtBarY.TabIndex = 8;
		this.txtBarY.Tag = "1";
		this.txtBarY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox5 = this.txtBarX;
		location = new System.Drawing.Point(17, 31);
		textBox5.Location = location;
		this.txtBarX.MaxLength = 50;
		this.txtBarX.Name = "txtBarX";
		System.Windows.Forms.TextBox textBox6 = this.txtBarX;
		size = new System.Drawing.Size(73, 20);
		textBox6.Size = size;
		this.txtBarX.TabIndex = 7;
		this.txtBarX.Tag = "1";
		this.txtBarX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Label label13 = this.lblBarY;
		location = new System.Drawing.Point(93, 15);
		label13.Location = location;
		this.lblBarY.Name = "lblBarY";
		System.Windows.Forms.Label label14 = this.lblBarY;
		size = new System.Drawing.Size(73, 13);
		label14.Size = size;
		this.lblBarY.TabIndex = 1;
		this.lblBarY.Text = "Y Postion";
		System.Windows.Forms.Label label15 = this.lblBarX;
		location = new System.Drawing.Point(14, 15);
		label15.Location = location;
		this.lblBarX.Name = "lblBarX";
		System.Windows.Forms.Label label16 = this.lblBarX;
		size = new System.Drawing.Size(70, 13);
		label16.Size = size;
		this.lblBarX.TabIndex = 0;
		this.lblBarX.Text = "X Postion";
		this.gbMain.Controls.Add(this.chkRFID);
		this.gbMain.Controls.Add(this.chkDefaultPrinter);
		this.gbMain.Controls.Add(this.chkPrintLogo);
		this.gbMain.Controls.Add(this.lblPrintAreaHeight);
		this.gbMain.Controls.Add(this.lblPrintAreaWidth);
		this.gbMain.Controls.Add(this.txtPrintAreaHeight);
		this.gbMain.Controls.Add(this.txtPrintAreaWidth);
		this.gbMain.Controls.Add(this.txtLabelWidth);
		this.gbMain.Controls.Add(this.txtPrinterPort);
		this.gbMain.Controls.Add(this.lblLabelWidth);
		this.gbMain.Controls.Add(this.lblPrinterPort);
		this.gbMain.Controls.Add(this.lblLabelHeight);
		this.gbMain.Controls.Add(this.txtLabelHeight);
		this.gbMain.Controls.Add(this.lblXDistance);
		this.gbMain.Controls.Add(this.txtXDistance);
		this.gbMain.Controls.Add(this.txtMaxLength);
		this.gbMain.Controls.Add(this.lblMaxLength);
		this.gbMain.Controls.Add(this.ddlColumn);
		this.gbMain.Controls.Add(this.lblColumns);
		this.gbMain.Controls.Add(this.ddlBarcodeType);
		this.gbMain.Controls.Add(this.lblBarType);
		this.gbMain.Controls.Add(this.ddlPrinter);
		this.gbMain.Controls.Add(this.lblPrinter);
		this.gbMain.Controls.Add(this.txtName);
		this.gbMain.Controls.Add(this.lblName);
		this.gbMain.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.gbMain;
		location = new System.Drawing.Point(6, 3);
		groupBox5.Location = location;
		this.gbMain.Name = "gbMain";
		System.Windows.Forms.GroupBox groupBox6 = this.gbMain;
		size = new System.Drawing.Size(605, 96);
		groupBox6.Size = size;
		this.gbMain.TabIndex = 0;
		this.gbMain.TabStop = false;
		this.chkRFID.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkRFID;
		location = new System.Drawing.Point(538, 67);
		checkBox.Location = location;
		this.chkRFID.Name = "chkRFID";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRFID;
		size = new System.Drawing.Size(61, 17);
		checkBox2.Size = size;
		this.chkRFID.TabIndex = 55;
		this.chkRFID.Text = "RFID";
		this.chkRFID.UseVisualStyleBackColor = true;
		this.chkDefaultPrinter.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkDefaultPrinter;
		location = new System.Drawing.Point(538, 42);
		checkBox3.Location = location;
		this.chkDefaultPrinter.Name = "chkDefaultPrinter";
		System.Windows.Forms.CheckBox checkBox4 = this.chkDefaultPrinter;
		size = new System.Drawing.Size(61, 17);
		checkBox4.Size = size;
		this.chkDefaultPrinter.TabIndex = 54;
		this.chkDefaultPrinter.Text = "Default";
		this.chkDefaultPrinter.UseVisualStyleBackColor = true;
		this.chkPrintLogo.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkPrintLogo;
		location = new System.Drawing.Point(462, 68);
		checkBox5.Location = location;
		this.chkPrintLogo.Name = "chkPrintLogo";
		System.Windows.Forms.CheckBox checkBox6 = this.chkPrintLogo;
		size = new System.Drawing.Size(77, 17);
		checkBox6.Size = size;
		this.chkPrintLogo.TabIndex = 52;
		this.chkPrintLogo.Text = "Print Logo";
		this.chkPrintLogo.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label17 = this.lblPrintAreaHeight;
		location = new System.Drawing.Point(338, 69);
		label17.Location = location;
		this.lblPrintAreaHeight.Name = "lblPrintAreaHeight";
		System.Windows.Forms.Label label18 = this.lblPrintAreaHeight;
		size = new System.Drawing.Size(68, 15);
		label18.Size = size;
		this.lblPrintAreaHeight.TabIndex = 21;
		this.lblPrintAreaHeight.Text = "Page Height";
		System.Windows.Forms.Label label19 = this.lblPrintAreaWidth;
		location = new System.Drawing.Point(189, 68);
		label19.Location = location;
		this.lblPrintAreaWidth.Name = "lblPrintAreaWidth";
		System.Windows.Forms.Label label20 = this.lblPrintAreaWidth;
		size = new System.Drawing.Size(66, 15);
		label20.Size = size;
		this.lblPrintAreaWidth.TabIndex = 20;
		this.lblPrintAreaWidth.Text = "Page Width";
		System.Windows.Forms.TextBox textBox7 = this.txtPrintAreaHeight;
		location = new System.Drawing.Point(407, 66);
		textBox7.Location = location;
		this.txtPrintAreaHeight.MaxLength = 50;
		this.txtPrintAreaHeight.Name = "txtPrintAreaHeight";
		System.Windows.Forms.TextBox textBox8 = this.txtPrintAreaHeight;
		size = new System.Drawing.Size(54, 20);
		textBox8.Size = size;
		this.txtPrintAreaHeight.TabIndex = 19;
		this.txtPrintAreaHeight.Tag = "IsRequired";
		this.txtPrintAreaHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox9 = this.txtPrintAreaWidth;
		location = new System.Drawing.Point(261, 66);
		textBox9.Location = location;
		this.txtPrintAreaWidth.MaxLength = 50;
		this.txtPrintAreaWidth.Name = "txtPrintAreaWidth";
		System.Windows.Forms.TextBox textBox10 = this.txtPrintAreaWidth;
		size = new System.Drawing.Size(69, 20);
		textBox10.Size = size;
		this.txtPrintAreaWidth.TabIndex = 18;
		this.txtPrintAreaWidth.Tag = "IsRequired";
		this.txtPrintAreaWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox11 = this.txtLabelWidth;
		location = new System.Drawing.Point(97, 37);
		textBox11.Location = location;
		this.txtLabelWidth.MaxLength = 50;
		this.txtLabelWidth.Name = "txtLabelWidth";
		System.Windows.Forms.TextBox textBox12 = this.txtLabelWidth;
		size = new System.Drawing.Size(77, 20);
		textBox12.Size = size;
		this.txtLabelWidth.TabIndex = 7;
		this.txtLabelWidth.Tag = "IsRequired";
		this.txtLabelWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox13 = this.txtPrinterPort;
		location = new System.Drawing.Point(407, 40);
		textBox13.Location = location;
		this.txtPrinterPort.MaxLength = 50;
		this.txtPrinterPort.Name = "txtPrinterPort";
		System.Windows.Forms.TextBox textBox14 = this.txtPrinterPort;
		size = new System.Drawing.Size(130, 20);
		textBox14.Size = size;
		this.txtPrinterPort.TabIndex = 5;
		this.txtPrinterPort.Tag = "IsRequired";
		System.Windows.Forms.Label label21 = this.lblLabelWidth;
		location = new System.Drawing.Point(22, 40);
		label21.Location = location;
		this.lblLabelWidth.Name = "lblLabelWidth";
		System.Windows.Forms.Label label22 = this.lblLabelWidth;
		size = new System.Drawing.Size(65, 15);
		label22.Size = size;
		this.lblLabelWidth.TabIndex = 6;
		this.lblLabelWidth.Text = "Label Width";
		System.Windows.Forms.Label label23 = this.lblPrinterPort;
		location = new System.Drawing.Point(339, 43);
		label23.Location = location;
		this.lblPrinterPort.Name = "lblPrinterPort";
		System.Windows.Forms.Label label24 = this.lblPrinterPort;
		size = new System.Drawing.Size(77, 15);
		label24.Size = size;
		this.lblPrinterPort.TabIndex = 4;
		this.lblPrinterPort.Text = "Printer Port";
		System.Windows.Forms.Label label25 = this.lblLabelHeight;
		location = new System.Drawing.Point(180, 40);
		label25.Location = location;
		this.lblLabelHeight.Name = "lblLabelHeight";
		System.Windows.Forms.Label label26 = this.lblLabelHeight;
		size = new System.Drawing.Size(70, 15);
		label26.Size = size;
		this.lblLabelHeight.TabIndex = 8;
		this.lblLabelHeight.Text = "Label Height";
		System.Windows.Forms.TextBox textBox15 = this.txtLabelHeight;
		location = new System.Drawing.Point(261, 37);
		textBox15.Location = location;
		this.txtLabelHeight.MaxLength = 50;
		this.txtLabelHeight.Name = "txtLabelHeight";
		System.Windows.Forms.TextBox textBox16 = this.txtLabelHeight;
		size = new System.Drawing.Size(69, 20);
		textBox16.Size = size;
		this.txtLabelHeight.TabIndex = 9;
		this.txtLabelHeight.Tag = "IsRequired";
		this.txtLabelHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Label label27 = this.lblXDistance;
		location = new System.Drawing.Point(336, 69);
		label27.Location = location;
		this.lblXDistance.Name = "lblXDistance";
		System.Windows.Forms.Label label28 = this.lblXDistance;
		size = new System.Drawing.Size(65, 15);
		label28.Size = size;
		this.lblXDistance.TabIndex = 14;
		this.lblXDistance.Text = "X Distance";
		System.Windows.Forms.TextBox textBox17 = this.txtXDistance;
		location = new System.Drawing.Point(407, 66);
		textBox17.Location = location;
		this.txtXDistance.MaxLength = 50;
		this.txtXDistance.Name = "txtXDistance";
		System.Windows.Forms.TextBox textBox18 = this.txtXDistance;
		size = new System.Drawing.Size(54, 20);
		textBox18.Size = size;
		this.txtXDistance.TabIndex = 15;
		this.txtXDistance.Tag = "IsRequired";
		this.txtXDistance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.TextBox textBox19 = this.txtMaxLength;
		location = new System.Drawing.Point(543, 66);
		textBox19.Location = location;
		this.txtMaxLength.MaxLength = 50;
		this.txtMaxLength.Name = "txtMaxLength";
		System.Windows.Forms.TextBox textBox20 = this.txtMaxLength;
		size = new System.Drawing.Size(54, 20);
		textBox20.Size = size;
		this.txtMaxLength.TabIndex = 17;
		this.txtMaxLength.Tag = "IsRequired";
		this.txtMaxLength.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		System.Windows.Forms.Label label29 = this.lblMaxLength;
		location = new System.Drawing.Point(467, 69);
		label29.Location = location;
		this.lblMaxLength.Name = "lblMaxLength";
		System.Windows.Forms.Label label30 = this.lblMaxLength;
		size = new System.Drawing.Size(70, 15);
		label30.Size = size;
		this.lblMaxLength.TabIndex = 16;
		this.lblMaxLength.Text = "Max Length";
		this.ddlColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlColumn.FormattingEnabled = true;
		this.ddlColumn.Items.AddRange(new object[3] { "1", "2", "3" });
		System.Windows.Forms.ComboBox comboBox11 = this.ddlColumn;
		location = new System.Drawing.Point(267, 66);
		comboBox11.Location = location;
		this.ddlColumn.Name = "ddlColumn";
		System.Windows.Forms.ComboBox comboBox12 = this.ddlColumn;
		size = new System.Drawing.Size(59, 21);
		comboBox12.Size = size;
		this.ddlColumn.TabIndex = 13;
		this.ddlColumn.Tag = "IsRequired";
		System.Windows.Forms.Label label31 = this.lblColumns;
		location = new System.Drawing.Point(209, 69);
		label31.Location = location;
		this.lblColumns.Name = "lblColumns";
		System.Windows.Forms.Label label32 = this.lblColumns;
		size = new System.Drawing.Size(52, 15);
		label32.Size = size;
		this.lblColumns.TabIndex = 12;
		this.lblColumns.Text = "Columns";
		this.ddlBarcodeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlBarcodeType.FormattingEnabled = true;
		this.ddlBarcodeType.Items.AddRange(new object[4] { "Code39", "Code128", "EAN13", "EAN8" });
		System.Windows.Forms.ComboBox comboBox13 = this.ddlBarcodeType;
		location = new System.Drawing.Point(96, 66);
		comboBox13.Location = location;
		this.ddlBarcodeType.Name = "ddlBarcodeType";
		System.Windows.Forms.ComboBox comboBox14 = this.ddlBarcodeType;
		size = new System.Drawing.Size(78, 21);
		comboBox14.Size = size;
		this.ddlBarcodeType.TabIndex = 11;
		this.ddlBarcodeType.Tag = "IsRequired";
		System.Windows.Forms.Label label33 = this.lblBarType;
		location = new System.Drawing.Point(7, 69);
		label33.Location = location;
		this.lblBarType.Name = "lblBarType";
		System.Windows.Forms.Label label34 = this.lblBarType;
		size = new System.Drawing.Size(77, 15);
		label34.Size = size;
		this.lblBarType.TabIndex = 10;
		this.lblBarType.Text = "Barcode Type";
		this.ddlPrinter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlPrinter.FormattingEnabled = true;
		this.ddlPrinter.Items.AddRange(new object[4] { "TSC Barcode Printer", "Zebera Barcode Printer (ZPL)", "Zebera Barcode Printer (EPL)", "Generic Printer" });
		System.Windows.Forms.ComboBox comboBox15 = this.ddlPrinter;
		location = new System.Drawing.Point(407, 13);
		comboBox15.Location = location;
		this.ddlPrinter.Name = "ddlPrinter";
		System.Windows.Forms.ComboBox comboBox16 = this.ddlPrinter;
		size = new System.Drawing.Size(190, 21);
		comboBox16.Size = size;
		this.ddlPrinter.TabIndex = 3;
		this.ddlPrinter.Tag = "IsRequired";
		System.Windows.Forms.Label label35 = this.lblPrinter;
		location = new System.Drawing.Point(339, 16);
		label35.Location = location;
		this.lblPrinter.Name = "lblPrinter";
		System.Windows.Forms.Label label36 = this.lblPrinter;
		size = new System.Drawing.Size(49, 15);
		label36.Size = size;
		this.lblPrinter.TabIndex = 2;
		this.lblPrinter.Text = "Printer";
		System.Windows.Forms.TextBox textBox21 = this.txtName;
		location = new System.Drawing.Point(96, 13);
		textBox21.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox22 = this.txtName;
		size = new System.Drawing.Size(234, 20);
		textBox22.Size = size;
		this.txtName.TabIndex = 1;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label37 = this.lblName;
		location = new System.Drawing.Point(7, 16);
		label37.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label38 = this.lblName;
		size = new System.Drawing.Size(83, 15);
		label38.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Template Name";
		this.TabPgAllTemplate.Controls.Add(this.GroupBox17);
		System.Windows.Forms.TabPage tabPgAllTemplate = this.TabPgAllTemplate;
		location = new System.Drawing.Point(4, 22);
		tabPgAllTemplate.Location = location;
		this.TabPgAllTemplate.Name = "TabPgAllTemplate";
		System.Windows.Forms.TabPage tabPgAllTemplate2 = this.TabPgAllTemplate;
		size = new System.Drawing.Size(1019, 523);
		tabPgAllTemplate2.Size = size;
		this.TabPgAllTemplate.TabIndex = 2;
		this.TabPgAllTemplate.Text = "Records";
		this.TabPgAllTemplate.UseVisualStyleBackColor = true;
		this.GroupBox17.Controls.Add(this.UiCtrlGridBarRecord);
		this.GroupBox17.Controls.Add(this.grdAllRecord);
		this.GroupBox17.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox17;
		location = new System.Drawing.Point(6, 6);
		groupBox7.Location = location;
		this.GroupBox17.Name = "GroupBox17";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox17;
		size = new System.Drawing.Size(1006, 518);
		groupBox8.Size = size;
		this.GroupBox17.TabIndex = 8;
		this.GroupBox17.TabStop = false;
		this.grdAllRecord.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecord.AutomaticSort = false;
		this.grdAllRecord.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecord.EmptyRows = true;
		this.grdAllRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecord.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecord;
		location = new System.Drawing.Point(10, 58);
		gridEX3.Location = location;
		this.grdAllRecord.Name = "grdAllRecord";
		this.grdAllRecord.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecord;
		size = new System.Drawing.Size(987, 454);
		gridEX4.Size = size;
		this.grdAllRecord.TabIndex = 2;
		this.grdAllRecord.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecord.Tag = "NotSearchScreen";
		this.grdAllRecord.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.Panel1.Controls.Add(this.txtBarWidth);
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(-1, 552);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1026, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 1;
		System.Windows.Forms.TextBox textBox23 = this.txtBarWidth;
		location = new System.Drawing.Point(280, 16);
		textBox23.Location = location;
		this.txtBarWidth.Name = "txtBarWidth";
		System.Windows.Forms.TextBox textBox24 = this.txtBarWidth;
		size = new System.Drawing.Size(35, 20);
		textBox24.Size = size;
		this.txtBarWidth.TabIndex = 10;
		this.txtBarWidth.Visible = false;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(973, 1);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(7, 1);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 1);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(61, 1);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 1);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(115, 1);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 1);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(169, 1);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 1);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 1);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.ImageList.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList.ImageStream");
		this.ImageList.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList.Images.SetKeyName(0, "helpSmall.ico");
		this.ImageList.Images.SetKeyName(1, "Help.ico");
		this.BtnHelpText.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.BtnHelpText.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this.BtnHelpText.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnHelpText.ImageKey = "Help.ico";
		this.BtnHelpText.ImageList = this.ImageList;
		System.Windows.Forms.Button btnHelpText = this.BtnHelpText;
		location = new System.Drawing.Point(996, 0);
		btnHelpText.Location = location;
		this.BtnHelpText.Name = "BtnHelpText";
		System.Windows.Forms.Button btnHelpText2 = this.BtnHelpText;
		size = new System.Drawing.Size(20, 20);
		btnHelpText2.Size = size;
		this.BtnHelpText.TabIndex = 50;
		this.BtnHelpText.TabStop = false;
		this.BtnHelpText.Tag = "HideText";
		this.BtnHelpText.UseVisualStyleBackColor = true;
		this.pnlmain.Controls.Add(this.BtnHelpText);
		this.pnlmain.Controls.Add(this.TabBarcodeTemplate);
		System.Windows.Forms.Panel panel6 = this.pnlmain;
		location = new System.Drawing.Point(0, 0);
		panel6.Location = location;
		this.pnlmain.Name = "pnlmain";
		System.Windows.Forms.Panel panel7 = this.pnlmain;
		size = new System.Drawing.Size(1027, 549);
		panel7.Size = size;
		this.pnlmain.TabIndex = 51;
		this.dlg_Logo.FileName = "OpenFileDialog1";
		Candela.uiCtrlGridBar obj = this.UiCtrlGridBar;
		location = new System.Drawing.Point(4, 168);
		obj.Location = location;
		this.UiCtrlGridBar.MyGrid = this.grdLableFields;
		this.UiCtrlGridBar.Name = "UiCtrlGridBar";
		Candela.uiCtrlGridBar obj2 = this.UiCtrlGridBar;
		size = new System.Drawing.Size(602, 25);
		obj2.Size = size;
		this.UiCtrlGridBar.TabIndex = 2;
		Candela.uiCtrlGridBar uiCtrlGridBarRecord = this.UiCtrlGridBarRecord;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBarRecord.Location = location;
		this.UiCtrlGridBarRecord.MyGrid = this.grdAllRecord;
		this.UiCtrlGridBarRecord.Name = "UiCtrlGridBarRecord";
		Candela.uiCtrlGridBar uiCtrlGridBarRecord2 = this.UiCtrlGridBarRecord;
		size = new System.Drawing.Size(995, 25);
		uiCtrlGridBarRecord2.Size = size;
		this.UiCtrlGridBarRecord.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 604);
		this.ClientSize = size;
		this.Controls.Add(this.pnlmain);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmBarcodePrintTemplate";
		this.Text = "Customize Barcode Printing";
		this.TabBarcodeTemplate.ResumeLayout(false);
		this.TabPgTemplate.ResumeLayout(false);
		this.pnlLblPreview.ResumeLayout(false);
		this.pnlLblPreview.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdLableFields).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.LogoBox).EndInit();
		this.gbMain.ResumeLayout(false);
		this.gbMain.PerformLayout();
		this.TabPgAllTemplate.ResumeLayout(false);
		this.GroupBox17.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecord).EndInit();
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.pnlmain.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecord", grdAllRecord);
			GridEXTable rootTable = grdAllRecord.RootTable;
			rootTable.Columns[0].Visible = false;
			rootTable.Columns[0].FormatString = "";
			rootTable.Columns[5].FormatString = "";
			rootTable = null;
			grdAllRecord.TotalRow = InheritableBoolean.False;
			grdAllRecord.AutoSizeColumns();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
				btnCopyTemplate.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBarRecord.btnPrint.Enabled = false;
				}
				else
				{
					UiCtrlGridBarRecord.btnPrint.Enabled = true;
				}
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBarRecord.btnExport.Enabled = false;
					UiCtrlGridBarRecord.btnCSV.Enabled = false;
				}
				else
				{
					UiCtrlGridBarRecord.btnExport.Enabled = true;
					UiCtrlGridBarRecord.btnCSV.Enabled = true;
				}
				btnCopyTemplate.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				btnCopyTemplate.Enabled = false;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBarRecord.btnExport.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBarRecord.btnPrint.Enabled = false;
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

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				Mode = 1;
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new BarcodePrintTemplateDAL().Deleted(mobjModel))
					{
						int num = grdAllRecord.Row;
						GetAllRecords();
						ShowDetail();
						if (num > grdAllRecord.RowCount - 1)
						{
							num = grdAllRecord.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecord.Row = num;
						}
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
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	public void FillCombos(string Condition = "")
	{
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModel = new BarcodePrintTemplate();
				BarcodePrintTemplate barcodePrintTemplate = mobjModel;
				if (Mode == 1)
				{
					barcodePrintTemplate.TemplateID = intPkId;
				}
				barcodePrintTemplate.TemplateName = txtName.Text;
				barcodePrintTemplate.BarcodePrinter = ddlPrinter.SelectedIndex;
				barcodePrintTemplate.PrinterPort = txtPrinterPort.Text;
				barcodePrintTemplate.BarcodeType = ddlBarcodeType.SelectedIndex;
				barcodePrintTemplate.LabelWidth = Conversions.ToDouble(txtLabelWidth.Text);
				barcodePrintTemplate.LabelHeight = Conversions.ToDouble(txtLabelHeight.Text);
				barcodePrintTemplate.LabelColumns = Conversions.ToInteger(ddlColumn.Text);
				barcodePrintTemplate.ImageName = txtName.Text + ".gif";
				barcodePrintTemplate.Font = ddlFont.Text;
				barcodePrintTemplate.LabelXDistance = Conversions.ToString(Math.Round(Conversion.Val(txtXDistance.Text) * 8.0, 0) - 9.0);
				barcodePrintTemplate.MaxLength = Conversions.ToInteger(txtMaxLength.Text);
				if (ddlPrinter.SelectedIndex == 0)
				{
					barcodePrintTemplate.BarReadable = Conversions.ToString(ddlReadable.SelectedIndex);
				}
				else if (ddlPrinter.SelectedIndex == 1)
				{
					barcodePrintTemplate.BarReadable = Conversions.ToString(ddlReadable.SelectedIndex);
				}
				else if (ddlPrinter.SelectedIndex == 2)
				{
					if (ddlReadable.SelectedIndex == 0)
					{
						barcodePrintTemplate.BarReadable = "N";
					}
					else
					{
						barcodePrintTemplate.BarReadable = "B";
					}
				}
				else if (ddlPrinter.SelectedIndex == 3)
				{
					barcodePrintTemplate.BarReadable = Conversions.ToString(ddlReadable.SelectedIndex);
				}
				barcodePrintTemplate.BarRotation = Conversions.ToInteger(ddlBarRotation.Text);
				barcodePrintTemplate.BarNarrow = ddlNarrow.Text;
				barcodePrintTemplate.BarWide = Conversions.ToInteger(ddlWide.Text);
				if (ddlPrinter.SelectedIndex == 0)
				{
					barcodePrintTemplate.BarHeight = (int)Math.Round(Math.Round(Conversion.Val(txtBarHeight.Text) * Factor, 0));
					barcodePrintTemplate.BarXPosition = (int)Math.Round(Math.Round(Conversion.Val(txtBarX.Text) * Factor, 2));
					barcodePrintTemplate.BarYPosition = (int)Math.Round(Math.Round((Conversion.Val(txtBarY.Text) + YCorrection) * Factor, 2));
				}
				else if (ddlPrinter.SelectedIndex == 3)
				{
					barcodePrintTemplate.BarHeight = (int)Math.Round(Conversion.Val(txtBarHeight.Text));
					barcodePrintTemplate.BarXPosition = (int)Math.Round(Conversion.Val(txtBarX.Text));
					barcodePrintTemplate.BarYPosition = (int)Math.Round(Conversion.Val(txtBarY.Text));
				}
				else
				{
					barcodePrintTemplate.BarHeight = (int)Math.Round(Math.Round(Conversion.Val(txtBarHeight.Text) * Factor, 0));
					barcodePrintTemplate.BarXPosition = (int)Math.Round(Math.Round(Conversion.Val(txtBarX.Text) * Factor, 2));
					barcodePrintTemplate.BarYPosition = (int)Math.Round(Math.Round(Conversion.Val(txtBarY.Text) * Factor, 2));
				}
				barcodePrintTemplate.PrintAreaHeight = Math.Round(Conversion.Val(txtPrintAreaHeight.Text), 2);
				barcodePrintTemplate.PrintAreaWidth = Math.Round(Conversion.Val(txtPrintAreaWidth.Text), 2);
				barcodePrintTemplate.PrintLogo = chkPrintLogo.Checked;
				barcodePrintTemplate.PrintRFID = chkRFID.Checked;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBarWidth.Text, "", TextCompare: false) == 0)
				{
					txtBarWidth.Text = Conversions.ToString(1);
				}
				barcodePrintTemplate.BarWidth = Convert.ToDouble(txtBarWidth.Text);
				barcodePrintTemplate.UserInfo = ModUtlVariables.gObjUserInfo;
				barcodePrintTemplate = null;
				FillDetail();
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		string text = "";
		try
		{
			DataTable allRecord = new BarcodePrintTemplateDAL().GetAllRecord();
			grdAllRecord.DataSource = allRecord;
			grdAllRecord.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result;
		try
		{
			if (!(((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit)) & ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndUpdateValidation", TextCompare: false) == 0))))
			{
				goto IL_049f;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter Template Name");
				txtName.Focus();
				result = false;
			}
			else if (ddlPrinter.SelectedIndex == -1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a printer type");
				ddlPrinter.Focus();
				result = false;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLabelWidth.Text, string.Empty, TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtLabelHeight.Text, string.Empty, TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter Label Widht Or Height");
				txtLabelWidth.Focus();
				result = false;
			}
			else if (ddlBarcodeType.SelectedIndex == -1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a barcode Type");
				ddlBarcodeType.Focus();
				result = false;
			}
			else if (ddlColumn.SelectedIndex == -1)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select No. of column");
				ddlColumn.Focus();
				result = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtBarHeight.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter Barcode Height value");
				TabBarcodeTemplate.SelectedIndex = 0;
				txtBarHeight.Focus();
				result = false;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlNarrow.Text, string.Empty, TextCompare: false) == 0) | (ddlNarrow.SelectedIndex == -1))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter Barcode Narrow value");
				TabBarcodeTemplate.SelectedIndex = 0;
				ddlNarrow.Focus();
				result = false;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ddlWide.Text, string.Empty, TextCompare: false) == 0) | (ddlWide.SelectedIndex == -1))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter Barcode Wide value");
				TabBarcodeTemplate.SelectedIndex = 0;
				ddlWide.Focus();
				result = false;
			}
			else if ((ddlColumn.SelectedIndex > 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtXDistance.Text, string.Empty, TextCompare: false) == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter X Distance value");
				TabBarcodeTemplate.SelectedIndex = 0;
				txtXDistance.Focus();
				result = false;
			}
			else if ((txtMaxLength.Enabled && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMaxLength.Text.Trim(), string.Empty, TextCompare: false) == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter max length value");
				TabBarcodeTemplate.SelectedIndex = 0;
				txtMaxLength.Focus();
				result = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPrinterPort.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter print port");
				txtPrinterPort.Focus();
				result = false;
			}
			else if ((txtPrintAreaHeight.Visible && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPrintAreaHeight.Text, string.Empty, TextCompare: false) == 0) | (Conversion.Val(txtPrintAreaHeight.Text) <= 0.0))) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter Page height");
				txtPrintAreaHeight.Focus();
				result = false;
			}
			else if ((txtPrintAreaWidth.Visible && ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPrintAreaWidth.Text, string.Empty, TextCompare: false) == 0) | (Conversion.Val(txtPrintAreaWidth.Text) <= 0.0))) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter Page Width");
				txtPrintAreaWidth.Focus();
				result = false;
			}
			else
			{
				if (!chkPrintLogo.Checked || File.Exists(ModUtlVariables.gstrReportPath + "\\Print Preview\\BarcodeLogo.Png"))
				{
					goto IL_049f;
				}
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLogoNotexists"));
				btnBrowseLogo.Focus();
				result = false;
			}
			goto end_IL_0002;
			IL_049f:
			FillModel();
			result = new BarcodePrintTemplateDAL().IsValidateForSave(mobjModel);
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			Mode = 0;
			intPkId = 0;
			procReSetControl(this);
			ddlPrinter.SelectedIndex = 3;
			ddlBarcodeType.SelectedIndex = 0;
			ddlColumn.SelectedIndex = 0;
			ddlReadable.SelectedIndex = 0;
			ddlBarRotation.SelectedIndex = 0;
			ddlFont.Text = "";
			ddlFont.SelectedText = "Microsoft Sans Serif";
			InitalizeGrid();
			ApplySecurity((global::Utility.Utility.EnumDataMode)Mode);
			if (TabBarcodeTemplate.SelectedIndex != 0)
			{
				TabBarcodeTemplate.SelectTab(0);
			}
			txtName.Focus();
			SetDummyValues(Visible: false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new BarcodePrintTemplateDAL().Add(mobjModel))
				{
					GetAllRecords();
					File.Copy(Application.StartupPath + "\\\\Images\\BarCode\\barcode01.gif", Application.StartupPath + "\\\\Images\\BarCode\\" + mobjModel.TemplateName + ".gif", overwrite: true);
					ReSetControls(Conversions.ToString(0));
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void SetConfigurationBaseSetting()
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.New:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Edit:
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndUpdateValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new BarcodePrintTemplateDAL().Update(mobjModel))
					{
						GetAllRecords();
						short num = (short)(grdAllRecord.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecord.GetRow(num2).Cells[0].Value, mobjModel.TemplateID, TextCompare: false))
							{
								grdAllRecord.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						ShowDetail();
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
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
			bool result = default(bool);
			return result;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void procClearGroupFeild(GroupBox GroupBox, bool Status)
	{
		try
		{
			foreach (Control control in GroupBox.Controls)
			{
				if (control is TextBox)
				{
					control.Text = string.Empty;
				}
				else if (control is ComboBox)
				{
					ComboBox comboBox = (ComboBox)control;
					if (Status)
					{
						comboBox.SelectedIndex = 0;
					}
					else
					{
						comboBox.SelectedIndex = -1;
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
	}

	private void procReSetControl(Control objControl)
	{
		try
		{
			foreach (Control control in objControl.Controls)
			{
				if (control.HasChildren)
				{
					procReSetControl(control);
				}
				if (control is TextBox)
				{
					control.Text = string.Empty;
				}
				else if (control is CheckBox)
				{
					CheckBox checkBox = (CheckBox)control;
					checkBox.Checked = false;
				}
				else if (control is ComboBox)
				{
					ComboBox comboBox = (ComboBox)control;
					comboBox.SelectedIndex = -1;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void procEnableTextBox(Control objControl, int NoOfColumn, bool Status)
	{
		try
		{
			foreach (Control control in objControl.Controls)
			{
				if (control.HasChildren)
				{
					procEnableTextBox(control, Conversions.ToInteger(ddlColumn.Text), Status: true);
				}
				if (control is TextBox && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(control.Tag, "IsRequired", TextCompare: false))
				{
					if (Conversion.Val(RuntimeHelpers.GetObjectValue(control.Tag)) <= Conversion.Val(NoOfColumn))
					{
						control.Enabled = Status;
					}
					else if (Conversion.Val(RuntimeHelpers.GetObjectValue(control.Tag)) > Conversion.Val(NoOfColumn))
					{
						control.Enabled = false;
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
	}

	private bool CheckEmptyField(GroupBox objGB)
	{
		try
		{
			foreach (Control control in objGB.Controls)
			{
				if (control is TextBox)
				{
					if ((Conversion.Val(RuntimeHelpers.GetObjectValue(control.Tag)) <= Conversion.Val(ddlColumn.Text)) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(control.Text, string.Empty, TextCompare: false) == 0))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Please enter " + control.AccessibleDescription);
						control.Focus();
						return false;
					}
					if ((Conversion.Val(RuntimeHelpers.GetObjectValue(control.Tag)) == 0.0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(control.Text, string.Empty, TextCompare: false) == 0))
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Please enter " + control.AccessibleDescription);
						control.Focus();
						return false;
					}
				}
				else if (control is ComboBox)
				{
					ComboBox comboBox = (ComboBox)control;
					if (comboBox.SelectedIndex == -1)
					{
						ModUtlGlobalFunctions.ShowInformationMessage("Please select " + comboBox.AccessibleDescription);
						comboBox.Focus();
						return false;
					}
				}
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

	private void FillDetail()
	{
		try
		{
			grdLableFields.UpdateData();
			GridEXRow[] rows = grdLableFields.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				BarcodePrintTemplate barcodePrintTemplate = mobjModel;
				BarcodePrintTemplateDetail barcodePrintTemplateDetail = new BarcodePrintTemplateDetail();
				BarcodePrintTemplateDetail barcodePrintTemplateDetail2 = barcodePrintTemplateDetail;
				barcodePrintTemplateDetail2.ID = Conversions.ToInteger(gridEXRow.Cells[0].Text);
				barcodePrintTemplateDetail2.PrintOnLabel = Conversions.ToBoolean(gridEXRow.Cells[2].Value);
				barcodePrintTemplateDetail2.LabelField = gridEXRow.Cells[3].Text;
				barcodePrintTemplateDetail2.Rotation = gridEXRow.Cells[9].Text;
				barcodePrintTemplateDetail2.isBold = Conversions.ToBoolean(gridEXRow.Cells[10].Value);
				if (ddlPrinter.SelectedIndex == 0)
				{
					barcodePrintTemplateDetail2.X = Math.Round(Conversion.Val(gridEXRow.Cells[4].Text) * Factor, 2);
					barcodePrintTemplateDetail2.Y = Math.Round((Conversion.Val(gridEXRow.Cells[5].Text) + YCorrection) * Factor, 2);
					barcodePrintTemplateDetail2.FontHeight = Conversions.ToString(Conversion.Val(gridEXRow.Cells[8].Text));
					barcodePrintTemplateDetail2.FontWidth = Conversions.ToString(Conversion.Val(gridEXRow.Cells[7].Text));
				}
				else if (ddlPrinter.SelectedIndex == 3)
				{
					barcodePrintTemplateDetail2.X = Conversion.Val(gridEXRow.Cells[4].Text);
					barcodePrintTemplateDetail2.Y = Conversion.Val(gridEXRow.Cells[5].Text);
					barcodePrintTemplateDetail2.FontHeight = Conversions.ToString(Conversion.Val(gridEXRow.Cells[8].Text));
					barcodePrintTemplateDetail2.FontWidth = Conversions.ToString(Conversion.Val(gridEXRow.Cells[7].Text));
				}
				else
				{
					barcodePrintTemplateDetail2.X = Math.Round(Conversion.Val(gridEXRow.Cells[4].Text) * Factor, 2);
					barcodePrintTemplateDetail2.Y = Math.Round(Conversion.Val(gridEXRow.Cells[5].Text) * Factor, 2);
					barcodePrintTemplateDetail2.FontHeight = Conversions.ToString(Math.Round(Conversion.Val(gridEXRow.Cells[8].Text) * Factor, 0));
					barcodePrintTemplateDetail2.FontWidth = Conversions.ToString(Math.Round(Conversion.Val(gridEXRow.Cells[7].Text) * Factor, 0));
				}
				barcodePrintTemplateDetail2.Font = gridEXRow.Cells[6].Text.ToString();
				barcodePrintTemplateDetail2.FieldWidth = Conversion.Val(gridEXRow.Cells[11].Text);
				barcodePrintTemplateDetail2.FieldHeight = Conversion.Val(gridEXRow.Cells[12].Text);
				barcodePrintTemplateDetail2.FieldLength = checked((int)Math.Round(Conversion.Val(gridEXRow.Cells[13].Text)));
				barcodePrintTemplateDetail2.FieldPrefix = gridEXRow.Cells[14].Text;
				barcodePrintTemplateDetail2 = null;
				mobjModel.BarcodeDetails.Add(barcodePrintTemplateDetail);
				barcodePrintTemplate = null;
			}
			mobjModel.BarcodeDetails.TrimExcess();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ShowDetail(string Condition = "")
	{
		try
		{
			if (grdAllRecord.RowCount == 0)
			{
				ReSetControls();
				return;
			}
			Mode = 1;
			if (grdAllRecord.GetRow().RowType == RowType.TotalRow)
			{
				grdAllRecord.Row = checked(grdAllRecord.Row - 1);
				return;
			}
			intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecord.GetValue(0).ToString())));
			txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecord.GetValue(1).ToString()), "", grdAllRecord.GetValue(1).ToString()));
			DataRow dataRow = new BarcodePrintTemplateDAL().RetrieveRecord(intPkId);
			if (dataRow != null)
			{
				ddlPrinter.SelectedIndex = Conversions.ToInteger(dataRow["bpPrinter"]);
				txtPrinterPort.Text = Conversions.ToString(dataRow["bpPrinterPort"]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtPrinterPort.Text, "Default Printer", TextCompare: false) == 0)
				{
					chkDefaultPrinter.Checked = true;
				}
				ddlBarcodeType.SelectedIndex = Conversions.ToInteger(dataRow["bpBarType"]);
				ddlColumn.Text = Conversions.ToString(dataRow["bpColumn"]);
				txtLabelWidth.Text = dataRow["bpLabelWidth"].ToString();
				txtLabelHeight.Text = dataRow["bpLabelHeight"].ToString();
				txtPrintAreaHeight.Text = dataRow["bpPrintAreaHeight"].ToString();
				txtPrintAreaWidth.Text = dataRow["bpPrintAreaWidth"].ToString();
				chkPrintLogo.Checked = Conversions.ToBoolean(dataRow["PrintLogo"].ToString());
				chkRFID.Checked = Conversions.ToBoolean(dataRow["PrintRFID"].ToString());
				ddlFont.Text = "";
				ddlFont.SelectedText = dataRow["Font"].ToString();
				if (ddlPrinter.SelectedIndex == 0)
				{
					txtXDistance.Text = Conversions.ToString(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow["bpXDistance"], 9)) / 8.0);
				}
				else if (ddlPrinter.SelectedIndex == 1)
				{
					txtXDistance.Text = Conversions.ToString(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow["bpXDistance"], 9)) / 8.0);
				}
				else if (ddlPrinter.SelectedIndex == 2)
				{
					txtXDistance.Text = Conversions.ToString(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow["bpXDistance"], 9)) / 8.0);
				}
				else if (ddlPrinter.SelectedIndex == 3)
				{
					txtXDistance.Text = Conversions.ToString(Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow["bpXDistance"], 9)) / 8.0);
				}
				if (ddlPrinter.SelectedIndex == 0)
				{
					txtBarHeight.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarHeight"])) / Factor, 0));
					txtBarX.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarX"])) / Factor, 0));
					txtBarY.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarY"])) / Factor - YCorrection, 0));
					try
					{
						txtBarWidth.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["bpBarWidth"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(dataRow["bpBarWidth"])))) / Factor, 0));
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
				else if (ddlPrinter.SelectedIndex == 3)
				{
					txtBarHeight.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarHeight"])), 0));
					txtBarX.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarX"])), 0));
					txtBarY.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarY"])), 0));
					try
					{
						txtBarWidth.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["bpBarWidth"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(dataRow["bpBarWidth"])))), 0));
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				else
				{
					txtBarHeight.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarHeight"])) / Factor, 0));
					txtBarX.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarX"])) / Factor, 0));
					txtBarY.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow["bpBarY"])) / Factor, 0));
					try
					{
						txtBarWidth.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataRow["bpBarWidth"].ToString(), "", TextCompare: false) == 0, 0, RuntimeHelpers.GetObjectValue(dataRow["bpBarWidth"])))) / Factor, 0));
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ProjectData.ClearProjectError();
					}
				}
				if (ddlPrinter.SelectedIndex == 0)
				{
					ddlReadable.SelectedIndex = Conversions.ToInteger(dataRow["bpBarReadable"]);
				}
				else if (ddlPrinter.SelectedIndex == 1)
				{
					ddlReadable.SelectedIndex = Conversions.ToInteger(dataRow["bpBarReadable"]);
				}
				else if (ddlPrinter.SelectedIndex == 2)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["bpBarReadable"], "N", TextCompare: false))
					{
						ddlReadable.SelectedIndex = 0;
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["bpBarReadable"], "B", TextCompare: false))
					{
						ddlReadable.SelectedIndex = 1;
					}
				}
				else if (ddlPrinter.SelectedIndex == 3)
				{
					ddlReadable.SelectedIndex = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataRow["bpBarReadable"], "", TextCompare: false), 0, RuntimeHelpers.GetObjectValue(dataRow["bpBarReadable"])));
				}
				ddlBarRotation.Text = Conversions.ToString(dataRow["bpBarRotation"]);
				ddlNarrow.Text = Conversions.ToString(dataRow["bpBarNarrow"]);
				ddlWide.Text = Conversions.ToString(dataRow["bpBarWide"]);
				txtMaxLength.Text = dataRow["bpMaxLength"].ToString();
			}
			string strSql = default(string);
			if (ddlPrinter.SelectedIndex == 0)
			{
				strSql = "SELECT [bpDetailID],ROW_NUMBER() OVER (ORDER BY [bpID] ASC) [Sr],bpPrintOnLabel,bpLabelField,Convert(numeric(18,2),(Convert(numeric(18,2),bpXPosition) / " + Conversions.ToString(Factor) + ")) [bpXPosition],Case Convert(numeric(18,2),(convert(numeric(18,2),bpYPosition) / " + Conversions.ToString(Factor) + ") - " + Conversions.ToString(YCorrection) + ") when -" + Conversions.ToString(YCorrection) + " then 0 Else convert(numeric(18,2),(convert(numeric(18,2),bpYPosition) / " + Conversions.ToString(Factor) + ") - " + Conversions.ToString(YCorrection) + ") End [bpYPosition],bpFont,bpFontWidth,bpFontHeight,bpRotation,isNull(isBold,0) [isBold],bpFieldWidth,bpFieldHeight,bpFieldLength,bpPrefix FROM tblBarcodePrinterTemplateDetail Where bpID=" + Conversions.ToString(intPkId);
			}
			else if (ddlPrinter.SelectedIndex == 1)
			{
				strSql = "SELECT [bpDetailID],ROW_NUMBER() OVER (ORDER BY [bpID] ASC) [Sr],bpPrintOnLabel,bpLabelField,Convert(numeric(18,2),(Convert(numeric(18,2),bpXPosition) / " + Conversions.ToString(Factor) + ")) [bpXPosition],Case Convert(numeric(18,2),(convert(numeric(18,2),bpYPosition) / " + Conversions.ToString(Factor) + ")) when -" + Conversions.ToString(YCorrection) + " then 0 Else convert(numeric(18,2),(convert(numeric(18,2),bpYPosition) / " + Conversions.ToString(Factor) + ")) End [bpYPosition],bpFont,Round(Convert(int,bpFontWidth) / " + Conversions.ToString(Factor) + ",0) [bpFontWidth],Convert(int,bpFontHeight) / " + Conversions.ToString(Factor) + " [bpFontHeight],bpRotation,isNull(isBold,0) [isBold],bpFieldWidth,bpFieldHeight,bpFieldLength,bpPrefix FROM tblBarcodePrinterTemplateDetail Where bpID=" + Conversions.ToString(intPkId);
			}
			else if (ddlPrinter.SelectedIndex == 2)
			{
				strSql = "SELECT [bpDetailID],ROW_NUMBER() OVER (ORDER BY [bpID] ASC) [Sr],bpPrintOnLabel,bpLabelField,Convert(numeric(18,2),(Convert(numeric(18,2),bpXPosition) / " + Conversions.ToString(Factor) + ")) [bpXPosition],Case Convert(numeric(18,2),(convert(numeric(18,2),bpYPosition) / " + Conversions.ToString(Factor) + ")) when -" + Conversions.ToString(YCorrection) + " then 0 Else convert(numeric(18,2),(convert(numeric(18,2),bpYPosition) / " + Conversions.ToString(Factor) + ")) End [bpYPosition],bpFont,cast(Round(Convert(int,bpFontWidth) / " + Conversions.ToString(Factor) + ",2) as numeric(10,0)) [bpFontWidth],cast(Round(Convert(int,bpFontHeight) / " + Conversions.ToString(Factor) + ",2) as numeric(10,0)) [bpFontHeight],bpRotation,isNull(isBold,0) [isBold],bpFieldWidth,bpFieldHeight,bpFieldLength,bpPrefix FROM tblBarcodePrinterTemplateDetail Where bpID=" + Conversions.ToString(intPkId);
			}
			else if (ddlPrinter.SelectedIndex == 3)
			{
				strSql = "SELECT [bpDetailID],ROW_NUMBER() OVER (ORDER BY [bpDetailID] ASC) [Sr],bpPrintOnLabel,bpLabelField,Convert(numeric(18,2),(Convert(numeric(18,2),bpXPosition))) [bpXPosition],Case Convert(numeric(18,2),(convert(numeric(18,2),bpYPosition) )) when -" + Conversions.ToString(YCorrection) + " then 0 Else convert(numeric(18,2),(convert(numeric(18,2),bpYPosition) )) End [bpYPosition],bpFont,cast(Round(Convert(int,bpFontWidth),2) as numeric(10,0)) [bpFontWidth],cast(Round(Convert(int,bpFontHeight),2) as numeric(10,0)) [bpFontHeight],bpRotation,isNull(isBold,0) [isBold], bpFieldWidth,bpFieldHeight,bpFieldLength,bpPrefix FROM tblBarcodePrinterTemplateDetail Where bpID=" + Conversions.ToString(intPkId) + " order by bpDetailId ";
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["Sr"] };
			DataRow dataRow2 = dataTable.NewRow();
			if (!dataTable.Rows.Contains(12))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 12;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "GRN Date";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(13))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 13;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Expiry Date";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(14))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 14;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Technical Detail";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(15))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 15;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Additional Attribute";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(16))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 16;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Discounted Price";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(17))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 17;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Product Code";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(18))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 18;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Alternate Code";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(19))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 19;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Print Date";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(20))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 20;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Price with Tax";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(21))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 21;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Price without Tax";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(22))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 22;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Tax";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(23))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 23;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(24))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 24;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(25))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 25;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(26))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 26;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(27))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 27;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(28))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 28;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Cal Season";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(29))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 29;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Acquire Type";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			if (!dataTable.Rows.Contains(30))
			{
				dataRow2 = dataTable.NewRow();
				dataRow2[0] = 0;
				dataRow2[1] = 30;
				dataRow2[4] = "0.00";
				dataRow2[5] = "0.00";
				dataRow2[11] = 0;
				dataRow2[12] = 0;
				dataRow2[13] = 0;
				dataRow2[8] = 1;
				dataRow2[7] = 1;
				dataRow2[9] = 0;
				dataRow2[6] = 1;
				dataRow2[10] = false;
				dataRow2[3] = "Purchase Type";
				dataRow2[2] = false;
				dataTable.Rows.Add(dataRow2);
			}
			grdLableFields.DataSource = dataTable;
			frm.nuWidth.Value = Conversions.ToDecimal(txtLabelWidth.Text);
			frm.nuHeight.Value = Conversions.ToDecimal(txtLabelHeight.Text);
			ApplyDetailGridSettings();
			if (intPkId != 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
		}
		catch (Exception ex7)
		{
			ProjectData.SetProjectError(ex7);
			Exception ex8 = ex7;
			ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void InitalizeGrid()
	{
		try
		{
			string strSql = "SELECT [bpDetailID],'' as Sr, [bpPrintOnLabel], [bpLabelField],[bpXPosition] , [bpYPosition], [bpFont], [bpFontWidth], [bpFontHeight], [bpRotation],cast([isBold] as bit) as [isBold], [bpFieldWidth] , [bpFieldHeight], [bpFieldLength] FROM [tblBarcodePrinterTemplateDetail]  where bpID = 0 ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			DataRow dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 1;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[3] = "Company";
			dataRow[2] = false;
			dataRow[10] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 2;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Product Name";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 3;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Product Price";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 4;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Size";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 5;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Color";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 6;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Category";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 7;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Sub Category";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 8;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Product Group";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 9;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Batch";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 10;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Supplier ID";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 11;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Discount";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 12;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "GRN Date";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 13;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Expiry Date";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 14;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Technical Detail";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 15;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Additional Attribute";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 16;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Discounted Price";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 17;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Product Code";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 18;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Alternate Code";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 19;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Print Date";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 20;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Price with Tax";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 21;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Price without Tax";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 22;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Tax";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 23;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = global::Utility.Utility.GetSystemConfigurationValue("Life Type");
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 24;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = global::Utility.Utility.GetSystemConfigurationValue("Product Gender");
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 25;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = global::Utility.Utility.GetSystemConfigurationValue("Value Addition");
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 26;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = global::Utility.Utility.GetSystemConfigurationValue("Age Group");
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 27;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = global::Utility.Utility.GetSystemConfigurationValue("Packaging Type");
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 28;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Cal Season";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 29;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Acquire Type";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			dataRow = dataTable.NewRow();
			dataRow[0] = 0;
			dataRow[1] = 30;
			dataRow[8] = 1;
			dataRow[7] = 1;
			dataRow[9] = 0;
			dataRow[6] = 1;
			dataRow[10] = false;
			dataRow[3] = "Purchase Type";
			dataRow[2] = false;
			dataTable.Rows.Add(dataRow);
			string left = Strings.Right(global::Utility.Utility.GetSystemConfigurationValue("OnlineRegistrationKey"), 5);
			string right = global::Utility.Utility.GetSystemConfigurationValue("AdditionalAttribute").ToString();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, right, TextCompare: false) == 0)
			{
				string strSql2 = "select 0 as ID, convert(nvarchar(25), 30+ROW_NUMBER() OVER (ORDER BY attributeid)) as Sr, 0 as [bpPrintOnLabel],  AttributeCaption as [bpLabelField],  '' bpXPosition, '' [bpYPosition], '1' as [bpFont], '1' [bpFontWidth], '1' [bpFontHeight], '0' [bpRotation], cast(0 as bit) as [isBold],  '' [bpFieldWidth], '' [bpFieldHeight], '' [bpFieldLength]  from tblDefAttributes ";
				DataTable dataTable2 = new DALReports().GetDataTable(strSql2);
				if (dataTable2 != null)
				{
					foreach (DataRow row in dataTable2.Rows)
					{
						dataTable.LoadDataRow(row.ItemArray, fAcceptChanges: false);
					}
				}
			}
			grdLableFields.DataSource = dataTable;
			ApplyDetailGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ApplyDetailGridSettings()
	{
		try
		{
			grdLableFields.TotalRow = InheritableBoolean.False;
			grdLableFields.RootTable.AllowRemoveColumns = InheritableBoolean.False;
			grdLableFields.AutomaticSort = false;
			grdLableFields.RootTable.Columns[10].EditType = EditType.CheckBox;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void GetSettings(object sender, EventArgs e)
	{
		try
		{
			List<double> list = (List<double>)sender;
			if (ActiveControl == null)
			{
				return;
			}
			Control control = ActiveControl;
			if (control is TextBox)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(control.Name, "txtBarX", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(control.Name, "txtBarY", TextCompare: false) == 0))
				{
					txtBarX.Text = Conversions.ToString(Math.Round(list[0], 0));
					txtBarY.Text = Conversions.ToString(Math.Round(list[1], 0));
					txtBarWidth.Text = Conversions.ToString(Math.Round(list[2], 0));
					txtBarHeight.Text = Conversions.ToString(Math.Round(list[3], 0));
				}
			}
			else if (control is GridEX && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(control.Name, "grdLableFields", TextCompare: false) == 0 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdLableFields.GetRow().Cells[2].Value, true, TextCompare: false))
			{
				grdLableFields.GetRow().Cells[4].Value = Math.Round(list[0], 0);
				grdLableFields.GetRow().Cells[5].Value = Math.Round(list[1], 0);
				grdLableFields.GetRow().Cells[11].Value = Math.Round(list[2], 0);
				grdLableFields.GetRow().Cells[12].Value = Math.Round(list[3], 0);
				grdLableFields.GetRow().Cells[6].Value = GetFont(Math.Round(list[3] * Factor, 0));
				grdLableFields.GetRow().Cells[13].Value = GetFieldLength(checked((int)Math.Round(Math.Round(list[2], 0))), Conversions.ToInteger(grdLableFields.GetRow().Cells[6].Value));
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

	private void redraw()
	{
		checked
		{
			try
			{
				int num = 0;
				int num4;
				int num5;
				do
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdLableFields.GetRow(num).Cells[2].Value, true, TextCompare: false))
					{
						int num2 = Conversions.ToInteger(grdLableFields.GetRow(num).Cells[4].Value.ToString());
						int num3 = Conversions.ToInteger(grdLableFields.GetRow(num).Cells[5].Value.ToString());
						int h = Conversions.ToInteger(grdLableFields.GetRow(num).Cells[11].Value.ToString());
						int d = Conversions.ToInteger(grdLableFields.GetRow(num).Cells[12].Value.ToString());
						frm.CreatePN(num2, num3, h, d);
					}
					num++;
					num4 = num;
					num5 = 30;
				}
				while (num4 <= num5);
				frm.CreatePN(Convert.ToInt32(txtBarX.Text), Convert.ToInt32(txtBarY.Text), (int)Math.Round((double)Convert.ToInt32(txtBarWidth.Text) * Factor), Convert.ToInt32(txtBarHeight.Text));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Console.WriteLine(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private int GetFont(double Height, int Ratio = 1)
	{
		if (Height / (double)Ratio <= 15.0)
		{
			return 1;
		}
		if ((Height / (double)Ratio > 15.0) & (Height / (double)Ratio <= 22.0))
		{
			return 2;
		}
		if ((Height / (double)Ratio > 22.0) & (Height / (double)Ratio <= 28.0))
		{
			return 3;
		}
		if ((Height / (double)Ratio > 28.0) & (Height / (double)Ratio <= 40.0))
		{
			return 4;
		}
		return 5;
	}

	private int GetFieldLength(int Width, int FontSize = 1, int Ratio = 1)
	{
		checked
		{
			Width = (int)Math.Round((double)Width * Factor);
			int num = default(int);
			return FontSize switch
			{
				1 => (int)Math.Round(Math.Round((double)Width / (double)(9 * Ratio), 0)), 
				2 => (int)Math.Round(Math.Round((double)Width / (double)(13 * Ratio), 0)), 
				3 => (int)Math.Round(Math.Round((double)Width / (double)(16 * Ratio), 0)), 
				4 => (int)Math.Round(Math.Round((double)Width / (double)(24 * Ratio), 0)), 
				5 => (int)Math.Round(Math.Round((double)Width / (double)(32 * Ratio), 0)), 
				_ => num, 
			};
		}
	}

	private void procShowHelp(Control Control)
	{
		checked
		{
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Point location2;
				if (ModUtlVariables.gObjUserInfo.IsRightToLeft)
				{
					string name = Control.Name;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblLabelWidth", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtLabelWidth", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtLabelWidthCustBarPrHelp"));
						string caption = stringBuilder.ToString();
						Point location = new Point(Control.Location.X + 505, Control.Location.Y + 168);
						Help.ShowPopup(Control, caption, location);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblPrinterPort", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtPrinterPort", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtPrinterPortCustBarPrHelp"));
						string caption2 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 250, Control.Location.Y + 168);
						Help.ShowPopup(Control, caption2, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblLabelHeight", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtLabelHeight", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtLabelHeightCustBarPrHelp"));
						string caption3 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 168);
						Help.ShowPopup(Control, caption3, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblColumns", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "ddlColumn", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgddlColumnCustBarPrHelp"));
						string caption4 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 168);
						Help.ShowPopup(Control, caption4, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblXDistance", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtXDistance", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtXDistanceCustBarPrHelp"));
						string caption5 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 168);
						Help.ShowPopup(Control, caption5, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblMaxLength", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtMaxLength", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtMaxLengthCustBarPrHelp"));
						string caption6 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 168);
						Help.ShowPopup(Control, caption6, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblBarX", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtBarX", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarXCustBarPrHelp"));
						string caption7 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 300, Control.Location.Y + 268);
						Help.ShowPopup(Control, caption7, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblBarY", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtBarY", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarYCustBarPrHelp"));
						string caption8 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 268);
						Help.ShowPopup(Control, caption8, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblBarHeight", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtBarHeight", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarHeightCustBarPrHelp"));
						string caption9 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 268);
						Help.ShowPopup(Control, caption9, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblReadable", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "ddlReadable", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgddlReadableCustBarPrHelp"));
						string caption10 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 268);
						Help.ShowPopup(Control, caption10, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblNarrow", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtBarNarrow", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarNarrowCustBarPrHelp"));
						string caption11 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 268);
						Help.ShowPopup(Control, caption11, location2);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "lblWide", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "txtBarWide", TextCompare: false) == 0)
					{
						stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarWideCustBarPrHelp"));
						string caption12 = stringBuilder.ToString();
						location2 = new Point(Control.Location.X + 505, Control.Location.Y + 268);
						Help.ShowPopup(Control, caption12, location2);
					}
					return;
				}
				string name2 = Control.Name;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblLabelWidth", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtLabelWidth", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtLabelWidthCustBarPrHelp"));
					string caption13 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 105, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption13, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblPrinterPort", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtPrinterPort", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtPrinterPortCustBarPrHelp"));
					string caption14 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 150, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption14, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblLabelHeight", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtLabelHeight", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtLabelHeightCustBarPrHelp"));
					string caption15 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 105, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption15, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblColumns", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "ddlColumn", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgddlColumnCustBarPrHelp"));
					string caption16 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 105, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption16, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblXDistance", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtXDistance", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtXDistanceCustBarPrHelp"));
					string caption17 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 105, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption17, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblMaxLength", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtMaxLength", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtMaxLengthCustBarPrHelp"));
					string caption18 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 105, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption18, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblBarX", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtBarX", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarXCustBarPrHelp"));
					string caption19 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 158, Control.Location.Y + 268);
					Help.ShowPopup(Control, caption19, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblBarY", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtBarY", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarYCustBarPrHelp"));
					string caption20 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 158, Control.Location.Y + 268);
					Help.ShowPopup(Control, caption20, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblBarHeight", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtBarHeight", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarHeightCustBarPrHelp"));
					string caption21 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 133, Control.Location.Y + 268);
					Help.ShowPopup(Control, caption21, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblReadable", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "ddlReadable", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgddlReadableCustBarPrHelp"));
					string caption22 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 158, Control.Location.Y + 268);
					Help.ShowPopup(Control, caption22, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblNarrow", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtBarNarrow", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarNarrowCustBarPrHelp"));
					string caption23 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 173, Control.Location.Y + 268);
					Help.ShowPopup(Control, caption23, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblWide", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtBarWide", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtBarWideCustBarPrHelp"));
					string caption24 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 105, Control.Location.Y + 268);
					Help.ShowPopup(Control, caption24, location2);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "lblName", TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name2, "txtName", TextCompare: false) == 0)
				{
					stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgtxtNameCustBarPrHelp"));
					string caption25 = stringBuilder.ToString();
					location2 = new Point(Control.Location.X + 105, Control.Location.Y + 168);
					Help.ShowPopup(Control, caption25, location2);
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

	private void GenericPrinterSettings(bool Visible)
	{
		try
		{
			txtPrintAreaHeight.Visible = !Visible;
			txtPrintAreaWidth.Visible = !Visible;
			lblPrintAreaHeight.Visible = !Visible;
			lblPrintAreaWidth.Visible = !Visible;
			chkPrintLogo.Visible = !Visible;
			btnBrowseLogo.Visible = !Visible;
			LogoBox.Visible = !Visible;
			chkRFID.Visible = !Visible;
			chkPrintLogo_CheckedChanged(chkPrintLogo, new EventArgs());
			lblColumns.Visible = Visible;
			ddlColumn.Visible = Visible;
			lblXDistance.Visible = Visible;
			txtXDistance.Visible = Visible;
			lblMaxLength.Visible = Visible;
			txtMaxLength.Visible = Visible;
			lblBarHeight.Visible = Visible;
			txtBarHeight.Visible = Visible;
			lblRotation.Visible = Visible;
			ddlBarRotation.Visible = Visible;
			lblNarrow.Visible = Visible;
			ddlNarrow.Visible = Visible;
			lblWide.Visible = Visible;
			ddlWide.Visible = Visible;
			SetDummyValues(Visible: false);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void SetDummyValues(bool Visible)
	{
		if (!Visible)
		{
			txtMaxLength.Text = Conversions.ToString(15);
			txtBarHeight.Text = Conversions.ToString(5);
			ddlNarrow.SelectedIndex = 0;
			ddlWide.SelectedIndex = 0;
			txtPrintAreaHeight.Text = Conversions.ToString(0);
			txtPrintAreaWidth.Text = Conversions.ToString(0);
		}
	}

	private void txtLabelWidth_Leave(object sender, EventArgs e)
	{
		try
		{
			if (txtLabelWidth.Text.Length > 0)
			{
				frm.nuWidth.Maximum = 200m;
				frm.nuWidth.Value = Conversions.ToDecimal(txtLabelWidth.Text);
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

	private void txtLabelHeight_Leave(object sender, EventArgs e)
	{
		try
		{
			if (txtLabelHeight.Text.Length > 0)
			{
				frm.nuHeight.Value = Conversions.ToDecimal(txtLabelHeight.Text);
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

	private void frmBarcodePrintTemplate_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBarcodePrintTemplate_FormClosing(object sender, FormClosingEventArgs e)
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

	private void frmBarcodePrintTemplate_KeyDown(object sender, KeyEventArgs e)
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
					Update1();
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecord_DoubleClick(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Barcode Label Designer");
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBarcodePrintTemplate_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			frm.GetSettings += GetSettings;
			frm.TopLevel = false;
			frm.FormBorderStyle = FormBorderStyle.None;
			frm.Dock = DockStyle.Fill;
			gbPreview.Controls.Add(frm);
			ModUtlGlobalFunctions.ApplyStyleSheet(frm, frm.Name.ToString());
			frm.Visible = true;
			ReSetControls();
			AddFonts();
			GetAllRecords();
			SetConfigurationBaseSetting();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void AddFonts()
	{
		try
		{
			FontCollection fontCollection = new InstalledFontCollection();
			FontFamily[] families = fontCollection.Families;
			Font font = default(Font);
			foreach (FontFamily fontFamily in families)
			{
				if (fontFamily.IsStyleAvailable(FontStyle.Regular))
				{
					font = new Font(fontFamily, 14f, FontStyle.Regular);
				}
				else if (fontFamily.IsStyleAvailable(FontStyle.Bold))
				{
					font = new Font(fontFamily, 14f, FontStyle.Bold);
				}
				else if (fontFamily.IsStyleAvailable(FontStyle.Italic))
				{
					font = new Font(fontFamily, 14f, FontStyle.Italic);
				}
				ListViewItem listViewItem = new ListViewItem();
				ddlFont.Items.Add(font.FontFamily.Name);
			}
			ddlFont.SelectedText = "Microsoft Sans Serif";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void BtnHelpText_Click(object sender, EventArgs e)
	{
		Cursor = Cursors.Help;
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
				frm.clearPannel();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
				frm.clearPannel();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				if (grdAllRecord.RecordCount != 0)
				{
					Update1();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				if (grdAllRecord.RecordCount != 0)
				{
					Delete();
					frm.clearPannel();
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ShowDetail();
				frm.clearPannel();
				redraw();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
			{
				Close();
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecord.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecord.Row > 0)
					{
						grdAllRecord.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecord.Row < grdAllRecord.RowCount - 1)
					{
						grdAllRecord.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecord.Row = grdAllRecord.RowCount - 1;
				}
				ShowDetail();
				frm.clearPannel();
				redraw();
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

	private void ddlPrinter_DragLeave(object sender, EventArgs e)
	{
	}

	private void ddlPrinter_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if ((ddlPrinter.SelectedIndex == 0) | (ddlPrinter.SelectedIndex == 2))
				{
					ddlFont.Visible = false;
					lblFont.Visible = false;
					GridEXTable rootTable = grdLableFields.RootTable;
					rootTable.Columns[6].ValueList.Clear();
					rootTable.Columns[6].ValueList.Add(new GridEXValueListItem(0, "0"));
					rootTable.Columns[6].ValueList.Add(new GridEXValueListItem(1, "1"));
					rootTable.Columns[6].ValueList.Add(new GridEXValueListItem(2, "2"));
					rootTable.Columns[6].ValueList.Add(new GridEXValueListItem(3, "3"));
					rootTable.Columns[6].ValueList.Add(new GridEXValueListItem(4, "4"));
					rootTable.Columns[6].ValueList.Add(new GridEXValueListItem(5, "5"));
					rootTable = null;
					if (ddlPrinter.SelectedIndex == 0)
					{
						ddlNarrow.Items.Clear();
						int num = 1;
						int num2;
						int num3;
						do
						{
							ddlNarrow.Items.Add(num);
							num++;
							num2 = num;
							num3 = 3;
						}
						while (num2 <= num3);
						ddlNarrow.SelectedIndex = 1;
						ddlWide.Items.Clear();
						int num4 = 1;
						int num5;
						do
						{
							ddlWide.Items.Add(num4);
							num4++;
							num5 = num4;
							num3 = 7;
						}
						while (num5 <= num3);
						ddlWide.SelectedIndex = 1;
					}
					else
					{
						ddlNarrow.Items.Clear();
						int num6 = 1;
						int num7;
						int num3;
						do
						{
							ddlNarrow.Items.Add(num6);
							num6++;
							num7 = num6;
							num3 = 10;
						}
						while (num7 <= num3);
						ddlNarrow.SelectedIndex = 1;
						ddlWide.Items.Clear();
						int num8 = 2;
						int num9;
						do
						{
							ddlWide.Items.Add(num8);
							num8++;
							num9 = num8;
							num3 = 30;
						}
						while (num9 <= num3);
						ddlWide.SelectedIndex = 1;
					}
					Factor = 7.7;
				}
				else if (ddlPrinter.SelectedIndex == 1)
				{
					ddlFont.Visible = false;
					lblFont.Visible = false;
					GridEXTable rootTable2 = grdLableFields.RootTable;
					rootTable2.Columns[6].ValueList.Clear();
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(0, "0"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(1, "1"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(2, "2"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(3, "3"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(4, "4"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(5, "5"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(6, "6"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(7, "7"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(8, "8"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem(9, "9"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("A", "A"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("B", "B"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("C", "C"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("D", "D"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("E", "E"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("F", "F"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("G", "G"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("H", "H"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("I", "I"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("J", "J"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("K", "K"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("L", "L"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("M", "M"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("N", "N"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("O", "O"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("P", "P"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("Q", "Q"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("R", "R"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("S", "S"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("T", "T"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("U", "U"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("V", "V"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("W", "V"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("X", "X"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("Y", "Y"));
					rootTable2.Columns[6].ValueList.Add(new GridEXValueListItem("Z", "Z"));
					ddlNarrow.Items.Clear();
					for (double num10 = 2.0; num10 <= 3.1; num10 += 0.1)
					{
						ddlNarrow.Items.Add(Math.Round(num10, 1));
					}
					ddlNarrow.SelectedIndex = 0;
					ddlWide.Items.Clear();
					int num11 = 1;
					int num12;
					int num3;
					do
					{
						ddlWide.Items.Add(num11);
						num11++;
						num12 = num11;
						num3 = 10;
					}
					while (num12 <= num3);
					ddlWide.SelectedIndex = 0;
					rootTable2 = null;
					Factor = 8.0;
				}
				if (ddlPrinter.SelectedIndex == 3)
				{
					ddlFont.Visible = true;
					lblFont.Visible = true;
					GridEXTable rootTable3 = grdLableFields.RootTable;
					rootTable3.Columns[6].ValueList.Clear();
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(-6, "-6"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(-5, "-5"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(-4, "-4"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(-3, "-3"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(-2, "-2"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(-1, "-1"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(0, "0"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(1, "1"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(2, "2"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(3, "3"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(4, "4"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(5, "5"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(6, "6"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(7, "7"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(8, "8"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(9, "9"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(10, "10"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(12, "12"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(14, "14"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(16, "16"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(20, "20"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(24, "24"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(28, "28"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(36, "36"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(42, "42"));
					rootTable3.Columns[6].ValueList.Add(new GridEXValueListItem(48, "48"));
					rootTable3 = null;
					if (ddlBarcodeType.Items.Contains("EAN8"))
					{
						ddlBarcodeType.Items.Remove("EAN8");
					}
					GenericPrinterSettings(Visible: false);
					Factor = 8.0;
				}
				else
				{
					GenericPrinterSettings(Visible: true);
					if (!ddlBarcodeType.Items.Contains("EAN8"))
					{
						ddlBarcodeType.Items.Add("EAN8");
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
	}

	private void ddlBarcodeType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (ddlBarcodeType.SelectedIndex == 3)
			{
				txtMaxLength.Enabled = false;
				txtMaxLength.Text = Conversions.ToString(8);
			}
			else if (ddlBarcodeType.SelectedIndex == 2)
			{
				txtMaxLength.Enabled = false;
				txtMaxLength.Text = Conversions.ToString(13);
			}
			else if (ddlPrinter.SelectedIndex == 3)
			{
				txtMaxLength.Text = Conversions.ToString(15);
			}
			else
			{
				txtMaxLength.Text = string.Empty;
				txtMaxLength.Enabled = true;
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

	private void grdAllRecord_DoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			chkDefaultPrinter.Checked = false;
			TabBarcodeTemplate.SelectedIndex = 0;
			ShowDetail();
			frm.clearPannel();
			redraw();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdLableFields_EditingCell(object sender, EditingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index == 2 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(e.Value, true, TextCompare: false))
			{
				GridEX gridEX = grdLableFields;
				gridEX.SetValue(4, "0.00");
				gridEX.SetValue(5, "0.00");
				gridEX.SetValue(11, "");
				gridEX.SetValue(12, "");
				gridEX.SetValue(13, "");
				gridEX = null;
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

	private void grdLableFields_GotFocus(object sender, EventArgs e)
	{
		ActiveControl = grdLableFields;
	}

	private void grdLableFields_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index == 2 && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(e.Value, false, TextCompare: false))
			{
				GridEX gridEX = grdLableFields;
				gridEX.SetValue(4, "0.00");
				gridEX.SetValue(5, "0.00");
				gridEX.SetValue(11, "");
				gridEX.SetValue(12, "");
				gridEX.SetValue(13, "");
				gridEX = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void txtBarX_GotFocus(object sender, EventArgs e)
	{
		ActiveControl = (Control)sender;
	}

	private void txtLabelWidth_Click(object sender, EventArgs e)
	{
		if (!(Cursor == Cursors.Help))
		{
			return;
		}
		Control control = (Control)sender;
		if ((object)control.GetType() == typeof(CheckBox))
		{
			CheckBox checkBox = (CheckBox)control;
			if (checkBox.CheckState == CheckState.Checked)
			{
				checkBox.Checked = false;
			}
			else
			{
				checkBox.Checked = true;
			}
		}
		Cursor = Cursors.Default;
		procShowHelp(control);
	}

	private void txtLabelWidth_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (Strings.Asc(e.KeyChar) != 8)
			{
				string @string = "0123456789.";
				if (Strings.InStr(1, @string, Conversions.ToString(e.KeyChar)) == 0)
				{
					e.Handled = true;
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

	private void txtMaxLength_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (Strings.Asc(e.KeyChar) != 8)
			{
				string @string = "0123456789";
				if (Strings.InStr(1, @string, Conversions.ToString(e.KeyChar)) == 0)
				{
					e.Handled = true;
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

	private void chkPrintLogo_CheckedChanged(object sender, EventArgs e)
	{
		if ((chkPrintLogo.Visible && chkPrintLogo.Checked) ? true : false)
		{
			btnBrowseLogo.Visible = true;
			if (File.Exists(ModUtlVariables.gstrReportPath + "\\Print Preview\\BarcodeLogo.Png"))
			{
				Image image = new Bitmap(ModUtlVariables.gstrReportPath + "\\Print Preview\\BarcodeLogo.Png");
				LogoBox.Image = image.GetThumbnailImage(141, 25, null, default(IntPtr));
				image.Dispose();
			}
			LogoBox.Visible = true;
		}
		else
		{
			btnBrowseLogo.Visible = false;
			LogoBox.Image = null;
			LogoBox.Visible = false;
		}
	}

	private void btnBrowseLogo_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = ModUtlVariables.gstrReportPath + "\\Print Preview";
			OpenFileDialog openFileDialog = dlg_Logo;
			openFileDialog.Title = "Please Select an Image";
			openFileDialog.Filter = "JPG Files (*.jpg)|*.jpg|JPEG Files (*.jpeg)|*.jpeg|PNG Files (*.png)|*.png|GIF Files (*.gif)|*.gif";
			openFileDialog.FilterIndex = 0;
			openFileDialog.FileName = "";
			object left = openFileDialog.ShowDialog();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(left, DialogResult.OK, TextCompare: false))
			{
				Image image = Image.FromFile(dlg_Logo.FileName);
				if (!Directory.Exists(Conversions.ToString(obj)))
				{
					Directory.CreateDirectory(Conversions.ToString(obj));
				}
				LogoBox.Image = image;
				image.Save(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(obj, "\\BarcodeLogo.Png")));
			}
			openFileDialog = null;
		}
		catch (ExternalException ex)
		{
			ProjectData.SetProjectError(ex);
			ExternalException ex2 = ex;
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lblBarcodeTemplateDesigner_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = (MDIParent1)((MdiClient)Parent).Parent;
			mDIParent.BarcodeTemplateDesignerToolStripMenuItem.PerformClick();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void chkDefaultPrinter_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkDefaultPrinter.Checked)
			{
				txtPrinterPort.Text = "Default Printer";
				txtPrinterPort.Enabled = false;
			}
			else
			{
				txtPrinterPort.Text = "";
				txtPrinterPort.Enabled = true;
				txtPrinterPort.Focus();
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
			txtName.Text = string.Empty;
			intPkId = 0;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			txtName.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkRFID_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkRFID.Checked)
			{
				lblPrinterPort.Text = "Printer Name";
			}
			else
			{
				lblPrinterPort.Text = "Printer Port";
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
