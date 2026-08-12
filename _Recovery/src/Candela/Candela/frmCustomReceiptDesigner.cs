using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomReceiptDesigner : Form, IGeneral
{
	private enum EnumGridDetail
	{
		Label,
		Visibility,
		Font,
		Size,
		Bold,
		Italic
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("TabPgPrintSetup")]
	private TabPage _TabPgPrintSetup;

	[AccessedThroughProperty("TabPrintSetup")]
	private TabControl _TabPrintSetup;

	[AccessedThroughProperty("uiCtrlProductCode1")]
	private GridEX _uiCtrlProductCode1;

	[AccessedThroughProperty("ResetDefault")]
	private Button _ResetDefault;

	[AccessedThroughProperty("PictureBoxLogo")]
	private PictureBox _PictureBoxLogo;

	[AccessedThroughProperty("btnBrowseLogo")]
	private Button _btnBrowseLogo;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtHeight")]
	private NumericUpDown _txtHeight;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("txtWidth")]
	private NumericUpDown _txtWidth;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtRight")]
	private NumericUpDown _txtRight;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtBottom")]
	private NumericUpDown _txtBottom;

	[AccessedThroughProperty("txtLeft")]
	private NumericUpDown _txtLeft;

	[AccessedThroughProperty("txtTop")]
	private NumericUpDown _txtTop;

	[AccessedThroughProperty("grdCustomerLedgerSection")]
	private GridEX _grdCustomerLedgerSection;

	[AccessedThroughProperty("grdFooterSection")]
	private GridEX _grdFooterSection;

	[AccessedThroughProperty("grdProductDetailSection")]
	private GridEX _grdProductDetailSection;

	[AccessedThroughProperty("grdHeaderSection")]
	private GridEX _grdHeaderSection;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("PicBxInvoicePreview")]
	private PictureBox _PicBxInvoicePreview;

	[AccessedThroughProperty("GroupBoxCustomerLedgerSection")]
	private GroupBox _GroupBoxCustomerLedgerSection;

	[AccessedThroughProperty("GroupBoxFooterSection")]
	private GroupBox _GroupBoxFooterSection;

	[AccessedThroughProperty("GroupBoxProductDetailSection")]
	private GroupBox _GroupBoxProductDetailSection;

	[AccessedThroughProperty("ofdInvoiceLogo")]
	private OpenFileDialog _ofdInvoiceLogo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("PrintReceiptPreview")]
	private Button _PrintReceiptPreview;

	[AccessedThroughProperty("GroupBoxHeaderSection")]
	private GroupBox _GroupBoxHeaderSection;

	private NameValueCollection mobjControlList;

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
			_btnFirst = value;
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
			_btnPrevious = value;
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
			_btnNext = value;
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
			_btnLast = value;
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

	internal virtual TabPage TabPgPrintSetup
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPrintSetup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPrintSetup = value;
		}
	}

	internal virtual TabControl TabPrintSetup
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPrintSetup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPrintSetup = value;
		}
	}

	internal virtual GridEX uiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiCtrlProductCode1 = value;
		}
	}

	internal virtual Button ResetDefault
	{
		[DebuggerNonUserCode]
		get
		{
			return _ResetDefault;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ResetDefault_Click;
			if (_ResetDefault != null)
			{
				_ResetDefault.Click -= value2;
			}
			_ResetDefault = value;
			if (_ResetDefault != null)
			{
				_ResetDefault.Click += value2;
			}
		}
	}

	internal virtual PictureBox PictureBoxLogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBoxLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBoxLogo = value;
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

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual NumericUpDown txtHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHeight = value;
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

	internal virtual NumericUpDown txtWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtWidth = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual NumericUpDown txtRight
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRight = value;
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

	internal virtual NumericUpDown txtBottom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBottom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBottom = value;
		}
	}

	internal virtual NumericUpDown txtLeft
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLeft;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLeft = value;
		}
	}

	internal virtual NumericUpDown txtTop
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTop = value;
		}
	}

	internal virtual GridEX grdCustomerLedgerSection
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCustomerLedgerSection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdCustomerLedgerSection = value;
		}
	}

	internal virtual GridEX grdFooterSection
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdFooterSection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdFooterSection = value;
		}
	}

	internal virtual GridEX grdProductDetailSection
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductDetailSection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdProductDetailSection = value;
		}
	}

	internal virtual GridEX grdHeaderSection
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdHeaderSection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdHeaderSection = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual PictureBox PicBxInvoicePreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _PicBxInvoicePreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PicBxInvoicePreview = value;
		}
	}

	internal virtual GroupBox GroupBoxCustomerLedgerSection
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxCustomerLedgerSection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxCustomerLedgerSection = value;
		}
	}

	internal virtual GroupBox GroupBoxFooterSection
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxFooterSection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxFooterSection = value;
		}
	}

	internal virtual GroupBox GroupBoxProductDetailSection
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxProductDetailSection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxProductDetailSection = value;
		}
	}

	internal virtual OpenFileDialog ofdInvoiceLogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _ofdInvoiceLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ofdInvoiceLogo = value;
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

	internal virtual Button PrintReceiptPreview
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintReceiptPreview;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = PrintReceiptPreview_Click;
			if (_PrintReceiptPreview != null)
			{
				_PrintReceiptPreview.Click -= value2;
			}
			_PrintReceiptPreview = value;
			if (_PrintReceiptPreview != null)
			{
				_PrintReceiptPreview.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBoxHeaderSection
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxHeaderSection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxHeaderSection = value;
		}
	}

	[DebuggerNonUserCode]
	public frmCustomReceiptDesigner()
	{
		base.Load += frmCustomReceiptDesigner_Load;
		base.KeyDown += frmCustomReceiptDesigner_KeyDown;
		__ENCAddToList(this);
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmCustomReceiptDesigner));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout3 = new Janus.Windows.GridEX.GridEXLayout();
		Janus.Windows.GridEX.GridEXLayout gridEXLayout4 = new Janus.Windows.GridEX.GridEXLayout();
		this.Panel1 = new System.Windows.Forms.Panel();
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
		this.TabPgPrintSetup = new System.Windows.Forms.TabPage();
		this.PrintReceiptPreview = new System.Windows.Forms.Button();
		this.ResetDefault = new System.Windows.Forms.Button();
		this.btnBrowseLogo = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txtHeight = new System.Windows.Forms.NumericUpDown();
		this.Label8 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.txtWidth = new System.Windows.Forms.NumericUpDown();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtRight = new System.Windows.Forms.NumericUpDown();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtBottom = new System.Windows.Forms.NumericUpDown();
		this.txtLeft = new System.Windows.Forms.NumericUpDown();
		this.txtTop = new System.Windows.Forms.NumericUpDown();
		this.grdCustomerLedgerSection = new Janus.Windows.GridEX.GridEX();
		this.grdFooterSection = new Janus.Windows.GridEX.GridEX();
		this.grdProductDetailSection = new Janus.Windows.GridEX.GridEX();
		this.grdHeaderSection = new Janus.Windows.GridEX.GridEX();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.PicBxInvoicePreview = new System.Windows.Forms.PictureBox();
		this.GroupBoxCustomerLedgerSection = new System.Windows.Forms.GroupBox();
		this.GroupBoxFooterSection = new System.Windows.Forms.GroupBox();
		this.GroupBoxProductDetailSection = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.PictureBoxLogo = new System.Windows.Forms.PictureBox();
		this.GroupBoxHeaderSection = new System.Windows.Forms.GroupBox();
		this.TabPrintSetup = new System.Windows.Forms.TabControl();
		this.ofdInvoiceLogo = new System.Windows.Forms.OpenFileDialog();
		this.Panel1.SuspendLayout();
		this.TabPgPrintSetup.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtHeight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtWidth).BeginInit();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtBottom).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtLeft).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtTop).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerLedgerSection).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdFooterSection).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdProductDetailSection).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.grdHeaderSection).BeginInit();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PicBxInvoicePreview).BeginInit();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBoxLogo).BeginInit();
		this.TabPrintSetup.SuspendLayout();
		this.SuspendLayout();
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1245, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 12;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(1192, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabPgPrintSetup.Controls.Add(this.PrintReceiptPreview);
		this.TabPgPrintSetup.Controls.Add(this.ResetDefault);
		this.TabPgPrintSetup.Controls.Add(this.btnBrowseLogo);
		this.TabPgPrintSetup.Controls.Add(this.GroupBox2);
		this.TabPgPrintSetup.Controls.Add(this.GroupBox3);
		this.TabPgPrintSetup.Controls.Add(this.grdCustomerLedgerSection);
		this.TabPgPrintSetup.Controls.Add(this.grdFooterSection);
		this.TabPgPrintSetup.Controls.Add(this.grdProductDetailSection);
		this.TabPgPrintSetup.Controls.Add(this.grdHeaderSection);
		this.TabPgPrintSetup.Controls.Add(this.GroupBox4);
		this.TabPgPrintSetup.Controls.Add(this.GroupBoxCustomerLedgerSection);
		this.TabPgPrintSetup.Controls.Add(this.GroupBoxFooterSection);
		this.TabPgPrintSetup.Controls.Add(this.GroupBoxProductDetailSection);
		this.TabPgPrintSetup.Controls.Add(this.GroupBox1);
		this.TabPgPrintSetup.Controls.Add(this.GroupBoxHeaderSection);
		System.Windows.Forms.TabPage tabPgPrintSetup = this.TabPgPrintSetup;
		location = new System.Drawing.Point(4, 22);
		tabPgPrintSetup.Location = location;
		System.Windows.Forms.TabPage tabPgPrintSetup2 = this.TabPgPrintSetup;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPrintSetup2.Margin = margin;
		this.TabPgPrintSetup.Name = "TabPgPrintSetup";
		System.Windows.Forms.TabPage tabPgPrintSetup3 = this.TabPgPrintSetup;
		size = new System.Drawing.Size(1237, 530);
		tabPgPrintSetup3.Size = size;
		this.TabPgPrintSetup.TabIndex = 0;
		this.TabPgPrintSetup.Text = "Receipt Designer";
		this.TabPgPrintSetup.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button printReceiptPreview = this.PrintReceiptPreview;
		location = new System.Drawing.Point(174, 75);
		printReceiptPreview.Location = location;
		this.PrintReceiptPreview.Name = "PrintReceiptPreview";
		System.Windows.Forms.Button printReceiptPreview2 = this.PrintReceiptPreview;
		size = new System.Drawing.Size(92, 35);
		printReceiptPreview2.Size = size;
		this.PrintReceiptPreview.TabIndex = 337;
		this.PrintReceiptPreview.Text = "Preview";
		this.PrintReceiptPreview.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button resetDefault = this.ResetDefault;
		location = new System.Drawing.Point(272, 75);
		resetDefault.Location = location;
		this.ResetDefault.Name = "ResetDefault";
		System.Windows.Forms.Button resetDefault2 = this.ResetDefault;
		size = new System.Drawing.Size(92, 35);
		resetDefault2.Size = size;
		this.ResetDefault.TabIndex = 333;
		this.ResetDefault.Text = "Reset Default";
		this.ResetDefault.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnBrowseLogo;
		location = new System.Drawing.Point(370, 75);
		button21.Location = location;
		this.btnBrowseLogo.Name = "btnBrowseLogo";
		System.Windows.Forms.Button button22 = this.btnBrowseLogo;
		size = new System.Drawing.Size(92, 35);
		button22.Size = size;
		this.btnBrowseLogo.TabIndex = 331;
		this.btnBrowseLogo.Text = "Browse Logo";
		this.btnBrowseLogo.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.txtHeight);
		this.GroupBox2.Controls.Add(this.Label8);
		this.GroupBox2.Controls.Add(this.Label7);
		this.GroupBox2.Controls.Add(this.txtWidth);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(295, 4);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(206, 65);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 330;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Paper Size";
		this.txtHeight.DecimalPlaces = 2;
		System.Windows.Forms.NumericUpDown numericUpDown = this.txtHeight;
		decimal increment = new decimal(new int[4] { 1, 0, 0, 65536 });
		numericUpDown.Increment = increment;
		System.Windows.Forms.NumericUpDown numericUpDown2 = this.txtHeight;
		location = new System.Drawing.Point(115, 40);
		numericUpDown2.Location = location;
		this.txtHeight.Name = "txtHeight";
		System.Windows.Forms.NumericUpDown numericUpDown3 = this.txtHeight;
		size = new System.Drawing.Size(78, 20);
		numericUpDown3.Size = size;
		this.txtHeight.TabIndex = 3;
		increment = (this.txtHeight.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label = this.Label8;
		location = new System.Drawing.Point(6, 16);
		label.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label2 = this.Label8;
		size = new System.Drawing.Size(38, 13);
		label2.Size = size;
		this.Label8.TabIndex = 0;
		this.Label8.Text = "Width:";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label7;
		location = new System.Drawing.Point(7, 40);
		label3.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label4 = this.Label7;
		size = new System.Drawing.Size(41, 13);
		label4.Size = size;
		this.Label7.TabIndex = 2;
		this.Label7.Text = "Height:";
		this.txtWidth.DecimalPlaces = 2;
		increment = (this.txtWidth.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown numericUpDown4 = this.txtWidth;
		location = new System.Drawing.Point(115, 14);
		numericUpDown4.Location = location;
		this.txtWidth.Name = "txtWidth";
		System.Windows.Forms.NumericUpDown numericUpDown5 = this.txtWidth;
		size = new System.Drawing.Size(78, 20);
		numericUpDown5.Size = size;
		this.txtWidth.TabIndex = 1;
		increment = (this.txtWidth.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.GroupBox3.Controls.Add(this.txtRight);
		this.GroupBox3.Controls.Add(this.Label6);
		this.GroupBox3.Controls.Add(this.Label5);
		this.GroupBox3.Controls.Add(this.Label4);
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.txtBottom);
		this.GroupBox3.Controls.Add(this.txtLeft);
		this.GroupBox3.Controls.Add(this.txtTop);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(9, 4);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(280, 65);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 329;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Margins";
		this.txtRight.DecimalPlaces = 2;
		increment = (this.txtRight.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown numericUpDown6 = this.txtRight;
		location = new System.Drawing.Point(199, 40);
		numericUpDown6.Location = location;
		this.txtRight.Name = "txtRight";
		System.Windows.Forms.NumericUpDown numericUpDown7 = this.txtRight;
		size = new System.Drawing.Size(78, 20);
		numericUpDown7.Size = size;
		this.txtRight.TabIndex = 7;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label6;
		location = new System.Drawing.Point(150, 16);
		label5.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label6 = this.Label6;
		size = new System.Drawing.Size(43, 13);
		label6.Size = size;
		this.Label6.TabIndex = 2;
		this.Label6.Text = "Bottom:";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label5;
		location = new System.Drawing.Point(150, 42);
		label7.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label8 = this.Label5;
		size = new System.Drawing.Size(35, 13);
		label8.Size = size;
		this.Label5.TabIndex = 6;
		this.Label5.Text = "Right:";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(22, 42);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(28, 13);
		label10.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Left:";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(22, 16);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(29, 13);
		label12.Size = size;
		this.Label3.TabIndex = 0;
		this.Label3.Text = "Top:";
		this.txtBottom.DecimalPlaces = 2;
		increment = (this.txtBottom.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown numericUpDown8 = this.txtBottom;
		location = new System.Drawing.Point(199, 14);
		numericUpDown8.Location = location;
		this.txtBottom.Name = "txtBottom";
		System.Windows.Forms.NumericUpDown numericUpDown9 = this.txtBottom;
		size = new System.Drawing.Size(78, 20);
		numericUpDown9.Size = size;
		this.txtBottom.TabIndex = 3;
		this.txtLeft.DecimalPlaces = 2;
		increment = (this.txtLeft.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown numericUpDown10 = this.txtLeft;
		location = new System.Drawing.Point(65, 40);
		numericUpDown10.Location = location;
		this.txtLeft.Name = "txtLeft";
		System.Windows.Forms.NumericUpDown numericUpDown11 = this.txtLeft;
		size = new System.Drawing.Size(78, 20);
		numericUpDown11.Size = size;
		this.txtLeft.TabIndex = 5;
		this.txtTop.DecimalPlaces = 2;
		increment = (this.txtTop.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown numericUpDown12 = this.txtTop;
		location = new System.Drawing.Point(65, 14);
		numericUpDown12.Location = location;
		this.txtTop.Name = "txtTop";
		System.Windows.Forms.NumericUpDown numericUpDown13 = this.txtTop;
		size = new System.Drawing.Size(78, 20);
		numericUpDown13.Size = size;
		this.txtTop.TabIndex = 1;
		this.grdCustomerLedgerSection.AutomaticSort = false;
		gridEXLayout.LayoutString = resources.GetString("grdCustomerLedgerSection_DesignTimeLayout.LayoutString");
		this.grdCustomerLedgerSection.DesignTimeLayout = gridEXLayout;
		this.grdCustomerLedgerSection.EmptyRows = true;
		this.grdCustomerLedgerSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdCustomerLedgerSection.GroupByBoxVisible = false;
		this.grdCustomerLedgerSection.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdCustomerLedgerSection;
		location = new System.Drawing.Point(15, 327);
		gridEX.Location = location;
		this.grdCustomerLedgerSection.Name = "grdCustomerLedgerSection";
		this.grdCustomerLedgerSection.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdCustomerLedgerSection;
		size = new System.Drawing.Size(440, 170);
		gridEX2.Size = size;
		this.grdCustomerLedgerSection.TabIndex = 322;
		this.grdCustomerLedgerSection.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCustomerLedgerSection.Tag = "NotSearchScreen";
		this.grdCustomerLedgerSection.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdFooterSection.AutomaticSort = false;
		gridEXLayout2.LayoutString = resources.GetString("grdFooterSection_DesignTimeLayout.LayoutString");
		this.grdFooterSection.DesignTimeLayout = gridEXLayout2;
		this.grdFooterSection.EmptyRows = true;
		this.grdFooterSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdFooterSection.GroupByBoxVisible = false;
		this.grdFooterSection.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdFooterSection;
		location = new System.Drawing.Point(474, 327);
		gridEX3.Location = location;
		this.grdFooterSection.Name = "grdFooterSection";
		this.grdFooterSection.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdFooterSection;
		size = new System.Drawing.Size(440, 170);
		gridEX4.Size = size;
		this.grdFooterSection.TabIndex = 323;
		this.grdFooterSection.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdFooterSection.Tag = "NotSearchScreen";
		this.grdFooterSection.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdProductDetailSection.AutomaticSort = false;
		gridEXLayout3.LayoutString = resources.GetString("grdProductDetailSection_DesignTimeLayout.LayoutString");
		this.grdProductDetailSection.DesignTimeLayout = gridEXLayout3;
		this.grdProductDetailSection.EmptyRows = true;
		this.grdProductDetailSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdProductDetailSection.GroupByBoxVisible = false;
		this.grdProductDetailSection.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdProductDetailSection;
		location = new System.Drawing.Point(474, 126);
		gridEX5.Location = location;
		this.grdProductDetailSection.Name = "grdProductDetailSection";
		this.grdProductDetailSection.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdProductDetailSection;
		size = new System.Drawing.Size(440, 170);
		gridEX6.Size = size;
		this.grdProductDetailSection.TabIndex = 321;
		this.grdProductDetailSection.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdProductDetailSection.Tag = "NotSearchScreen";
		this.grdProductDetailSection.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdHeaderSection.AutomaticSort = false;
		gridEXLayout4.LayoutString = resources.GetString("grdHeaderSection_DesignTimeLayout.LayoutString");
		this.grdHeaderSection.DesignTimeLayout = gridEXLayout4;
		this.grdHeaderSection.EmptyRows = true;
		this.grdHeaderSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdHeaderSection.GroupByBoxVisible = false;
		this.grdHeaderSection.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX7 = this.grdHeaderSection;
		location = new System.Drawing.Point(15, 126);
		gridEX7.Location = location;
		this.grdHeaderSection.Name = "grdHeaderSection";
		this.grdHeaderSection.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX8 = this.grdHeaderSection;
		size = new System.Drawing.Size(440, 170);
		gridEX8.Size = size;
		this.grdHeaderSection.TabIndex = 320;
		this.grdHeaderSection.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdHeaderSection.Tag = "NotSearchScreen";
		this.grdHeaderSection.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox4.Controls.Add(this.PicBxInvoicePreview);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(924, 4);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(305, 493);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 324;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Primary Receipt Preview";
		this.PicBxInvoicePreview.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.PicBxInvoicePreview.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		System.Windows.Forms.PictureBox picBxInvoicePreview = this.PicBxInvoicePreview;
		location = new System.Drawing.Point(6, 22);
		picBxInvoicePreview.Location = location;
		this.PicBxInvoicePreview.Name = "PicBxInvoicePreview";
		System.Windows.Forms.PictureBox picBxInvoicePreview2 = this.PicBxInvoicePreview;
		size = new System.Drawing.Size(293, 465);
		picBxInvoicePreview2.Size = size;
		this.PicBxInvoicePreview.TabIndex = 7;
		this.PicBxInvoicePreview.TabStop = false;
		System.Windows.Forms.GroupBox groupBoxCustomerLedgerSection = this.GroupBoxCustomerLedgerSection;
		location = new System.Drawing.Point(9, 308);
		groupBoxCustomerLedgerSection.Location = location;
		this.GroupBoxCustomerLedgerSection.Name = "GroupBoxCustomerLedgerSection";
		System.Windows.Forms.GroupBox groupBoxCustomerLedgerSection2 = this.GroupBoxCustomerLedgerSection;
		size = new System.Drawing.Size(453, 195);
		groupBoxCustomerLedgerSection2.Size = size;
		this.GroupBoxCustomerLedgerSection.TabIndex = 326;
		this.GroupBoxCustomerLedgerSection.TabStop = false;
		this.GroupBoxCustomerLedgerSection.Text = "Customer Ledger Section";
		System.Windows.Forms.GroupBox groupBoxFooterSection = this.GroupBoxFooterSection;
		location = new System.Drawing.Point(467, 308);
		groupBoxFooterSection.Location = location;
		this.GroupBoxFooterSection.Name = "GroupBoxFooterSection";
		System.Windows.Forms.GroupBox groupBoxFooterSection2 = this.GroupBoxFooterSection;
		size = new System.Drawing.Size(453, 195);
		groupBoxFooterSection2.Size = size;
		this.GroupBoxFooterSection.TabIndex = 328;
		this.GroupBoxFooterSection.TabStop = false;
		this.GroupBoxFooterSection.Text = "Footer Section";
		System.Windows.Forms.GroupBox groupBoxProductDetailSection = this.GroupBoxProductDetailSection;
		location = new System.Drawing.Point(467, 107);
		groupBoxProductDetailSection.Location = location;
		this.GroupBoxProductDetailSection.Name = "GroupBoxProductDetailSection";
		System.Windows.Forms.GroupBox groupBoxProductDetailSection2 = this.GroupBoxProductDetailSection;
		size = new System.Drawing.Size(453, 195);
		groupBoxProductDetailSection2.Size = size;
		this.GroupBoxProductDetailSection.TabIndex = 327;
		this.GroupBoxProductDetailSection.TabStop = false;
		this.GroupBoxProductDetailSection.Text = "Product Detail Section";
		this.GroupBox1.Controls.Add(this.PictureBoxLogo);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(507, 4);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(413, 100);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 334;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Logo";
		this.PictureBoxLogo.ImageLocation = "";
		System.Windows.Forms.PictureBox pictureBoxLogo = this.PictureBoxLogo;
		location = new System.Drawing.Point(6, 13);
		pictureBoxLogo.Location = location;
		this.PictureBoxLogo.Name = "PictureBoxLogo";
		System.Windows.Forms.PictureBox pictureBoxLogo2 = this.PictureBoxLogo;
		size = new System.Drawing.Size(401, 81);
		pictureBoxLogo2.Size = size;
		this.PictureBoxLogo.TabIndex = 332;
		this.PictureBoxLogo.TabStop = false;
		System.Windows.Forms.GroupBox groupBoxHeaderSection = this.GroupBoxHeaderSection;
		location = new System.Drawing.Point(9, 107);
		groupBoxHeaderSection.Location = location;
		this.GroupBoxHeaderSection.Name = "GroupBoxHeaderSection";
		System.Windows.Forms.GroupBox groupBoxHeaderSection2 = this.GroupBoxHeaderSection;
		size = new System.Drawing.Size(453, 195);
		groupBoxHeaderSection2.Size = size;
		this.GroupBoxHeaderSection.TabIndex = 325;
		this.GroupBoxHeaderSection.TabStop = false;
		this.GroupBoxHeaderSection.Text = "Header Section";
		this.TabPrintSetup.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabPrintSetup.Controls.Add(this.TabPgPrintSetup);
		System.Windows.Forms.TabControl tabPrintSetup = this.TabPrintSetup;
		location = new System.Drawing.Point(0, 0);
		tabPrintSetup.Location = location;
		System.Windows.Forms.TabControl tabPrintSetup2 = this.TabPrintSetup;
		margin = new System.Windows.Forms.Padding(0);
		tabPrintSetup2.Margin = margin;
		this.TabPrintSetup.Name = "TabPrintSetup";
		System.Windows.Forms.TabControl tabPrintSetup3 = this.TabPrintSetup;
		location = new System.Drawing.Point(0, 0);
		tabPrintSetup3.Padding = location;
		this.TabPrintSetup.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPrintSetup4 = this.TabPrintSetup;
		size = new System.Drawing.Size(1245, 556);
		tabPrintSetup4.Size = size;
		this.TabPrintSetup.TabIndex = 11;
		this.ofdInvoiceLogo.FileName = "OpenFileDialog1";
		this.AccessibleDescription = "True";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1245, 606);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPrintSetup);
		this.KeyPreview = true;
		this.Name = "frmCustomReceiptDesigner";
		this.Tag = "frmCustomReceiptDesigner";
		this.Text = "Custom Receipt Designer";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabPgPrintSetup.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtHeight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtWidth).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtBottom).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtLeft).EndInit();
		((System.ComponentModel.ISupportInitialize)this.txtTop).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdCustomerLedgerSection).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdFooterSection).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdProductDetailSection).EndInit();
		((System.ComponentModel.ISupportInitialize)this.grdHeaderSection).EndInit();
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PicBxInvoicePreview).EndInit();
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PictureBoxLogo).EndInit();
		this.TabPrintSetup.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			if (mobjControlList["btnSave"] == null)
			{
				btnSave.Enabled = false;
			}
			else
			{
				btnSave.Enabled = true;
			}
			btnCancel.Enabled = true;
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
		bool result = default(bool);
		return result;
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
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
		object instance = invoicePageSettingsDal.GetAll(Conversions.ToString(Interaction.IIf(Operators.CompareString(Condition.ToString(), "", TextCompare: false) == 0, Environment.MachineName.ToString(), Condition.ToString()))).Copy();
		if (Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			if ((Operators.CompareString(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "InvoiceType" }, null, null, null).ToString(), "SR-37 Small (3 inch) Customer Designed Receipt", TextCompare: false) == 0) | (Operators.CompareString(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "InvoiceType" }, null, null, null).ToString(), "SR-37 Small (3 inch) Customer Designed Receipt (FBR)", TextCompare: false) == 0))
			{
				txtHeight.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "InvoiceHeight" }, null, null, null).ToString()));
				txtWidth.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "InvoiceWidth" }, null, null, null).ToString()));
				txtTop.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "TopMargin" }, null, null, null).ToString()));
				txtBottom.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "BottomMargin" }, null, null, null).ToString()));
				txtRight.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "RightMargin" }, null, null, null).ToString()));
				txtLeft.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "LeftMargin" }, null, null, null).ToString()));
			}
			else if ((Operators.CompareString(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "Sec_InvoiceType" }, null, null, null).ToString(), "SR-37 Small (3 inch) Customer Designed Receipt", TextCompare: false) == 0) | (Operators.CompareString(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "Sec_InvoiceType" }, null, null, null).ToString(), "SR-37 Small (3 inch) Customer Designed Receipt (FBR)", TextCompare: false) == 0))
			{
				txtHeight.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "InvoiceHeight" }, null, null, null).ToString()));
				txtWidth.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "InvoiceWidth" }, null, null, null).ToString()));
				txtTop.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "TopMargin" }, null, null, null).ToString()));
				txtBottom.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "BottomMargin" }, null, null, null).ToString()));
				txtRight.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "RightMargin" }, null, null, null).ToString()));
				txtLeft.Value = new decimal(Conversion.Val(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Rows", new object[1] { 0 }, null, null, null), null, "Item", new object[1] { "LeftMargin" }, null, null, null).ToString()));
			}
		}
		CustomReceiptDesignerDal customReceiptDesignerDal = new CustomReceiptDesignerDal();
		object all = customReceiptDesignerDal.GetAll();
		NewLateBinding.LateSet(all, null, "PrimaryKey", new object[1] { new DataColumn[1] { (DataColumn)NewLateBinding.LateGet(all, null, "Columns", new object[1] { "Label" }, null, null, null) } }, null, null);
		DataRow dataRow = (DataRow)NewLateBinding.LateGet(all, null, "NewRow", new object[0], null, null, null);
		object obj = new DataView((DataTable)all, "[Label]='InitializeDataTable'", "", DataViewRowState.CurrentRows).ToTable();
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Receipt Caption" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Caption'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Caption'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Caption'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Caption'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Caption'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Caption'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance2 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance2, null, "Add", arguments, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Company Name" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Company Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Company Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Company Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Company Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Company Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Company Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance3 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments2 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance3, null, "Add", arguments2, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Address" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Address'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Address'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Address'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Address'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Address'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Address'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance4 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments3 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance4, null, "Add", arguments3, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "STN/NTN" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='STN/NTN'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='STN/NTN'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='STN/NTN'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='STN/NTN'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='STN/NTN'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='STN/NTN'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance5 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments4 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance5, null, "Add", arguments4, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Tax Formation" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Tax Formation'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Tax Formation'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Tax Formation'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Tax Formation'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Tax Formation'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Tax Formation'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance6 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments5 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance6, null, "Add", arguments5, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "POS Code" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='POS Code'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='POS Code'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='POS Code'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='POS Code'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='POS Code'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='POS Code'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance7 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments6 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance7, null, "Add", arguments6, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "MOP" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='MOP'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='MOP'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='MOP'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='MOP'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='MOP'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='MOP'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance8 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments7 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance8, null, "Add", arguments7, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Receipt No" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt No'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt No'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt No'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt No'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt No'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt No'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance9 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments8 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance9, null, "Add", arguments8, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Sale Date" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sale Date'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sale Date'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sale Date'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sale Date'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sale Date'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sale Date'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance10 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments9 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance10, null, "Add", arguments9, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Customer Name" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance11 = NewLateBinding.LateGet(obj, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments10 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance11, null, "Add", arguments10, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		grdHeaderSection.DataSource = RuntimeHelpers.GetObjectValue(obj);
		object obj2 = new DataView((DataTable)all, "[Label]='InitializeDataTable'", "", DataViewRowState.CurrentRows).ToTable();
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Product Discount %" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance12 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments11 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance12, null, "Add", arguments11, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Product Discount Value" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product Discount Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance13 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments12 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance13, null, "Add", arguments12, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Product GST %" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance14 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments13 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance14, null, "Add", arguments13, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Product GST Value" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Product GST Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance15 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments14 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance15, null, "Add", arguments14, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Gross Total" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Gross Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Gross Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Gross Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Gross Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Gross Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Gross Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance16 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments15 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance16, null, "Add", arguments15, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Total Discount" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance17 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments16 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance17, null, "Add", arguments16, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Customer Discount" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Discount'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance18 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments17 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance18, null, "Add", arguments17, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Adjustment" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Adjustment'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Adjustment'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Adjustment'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Adjustment'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Adjustment'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Adjustment'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance19 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments18 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance19, null, "Add", arguments18, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Receipt Disc" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Disc'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Disc'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Disc'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Disc'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Disc'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Receipt Disc'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance20 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments19 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance20, null, "Add", arguments19, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Cash" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Cash'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Cash'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Cash'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Cash'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Cash'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Cash'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance21 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments20 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance21, null, "Add", arguments20, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Total Sales Tax" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Sales Tax'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Sales Tax'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Sales Tax'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Sales Tax'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Sales Tax'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Sales Tax'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance22 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments21 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance22, null, "Add", arguments21, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Balance" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance23 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments22 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance23, null, "Add", arguments22, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Net Total" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj2, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Total'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance24 = NewLateBinding.LateGet(obj2, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments23 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance24, null, "Add", arguments23, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		grdProductDetailSection.DataSource = RuntimeHelpers.GetObjectValue(obj2);
		object obj3 = new DataView((DataTable)all, "[Label]='InitializeDataTable'", "", DataViewRowState.CurrentRows).ToTable();
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Previous Balance" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj3, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Previous Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Previous Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Previous Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Previous Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Previous Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Previous Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance25 = NewLateBinding.LateGet(obj3, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments24 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance25, null, "Add", arguments24, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Current Invoice" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj3, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Current Invoice'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Current Invoice'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Current Invoice'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Current Invoice'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Current Invoice'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Current Invoice'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance26 = NewLateBinding.LateGet(obj3, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments25 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance26, null, "Add", arguments25, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Total Receivable" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj3, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Receivable'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Receivable'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Receivable'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Receivable'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Receivable'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Total Receivable'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance27 = NewLateBinding.LateGet(obj3, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments26 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance27, null, "Add", arguments26, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Customer Receipt" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj3, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Receipt'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Receipt'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Receipt'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Receipt'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Receipt'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Customer Receipt'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance28 = NewLateBinding.LateGet(obj3, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments27 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance28, null, "Add", arguments27, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Net Balance" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj3, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Net Balance'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance29 = NewLateBinding.LateGet(obj3, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments28 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance29, null, "Add", arguments28, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		grdCustomerLedgerSection.DataSource = RuntimeHelpers.GetObjectValue(obj3);
		object obj4 = new DataView((DataTable)all, "[Label]='InitializeDataTable'", "", DataViewRowState.CurrentRows).ToTable();
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Sales Person Name" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj4, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sales Person Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sales Person Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sales Person Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sales Person Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sales Person Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Sales Person Name'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance30 = NewLateBinding.LateGet(obj4, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments29 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance30, null, "Add", arguments29, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Comments" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj4, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Comments'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Comments'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Comments'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Comments'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Comments'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Comments'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance31 = NewLateBinding.LateGet(obj4, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments30 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance31, null, "Add", arguments30, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(all, null, "Rows", new object[0], null, null, null), null, "Contains", new object[1] { "Footer" }, null, null, null)))
		{
			dataRow = (DataRow)NewLateBinding.LateGet(obj4, null, "NewRow", new object[0], null, null, null);
			dataRow[0] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Footer'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Label" }, null, null, null).ToString();
			dataRow[1] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Footer'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString();
			dataRow[2] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Footer'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Font" }, null, null, null).ToString();
			dataRow[3] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Footer'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Size" }, null, null, null).ToString();
			dataRow[4] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Footer'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Bold" }, null, null, null).ToString();
			dataRow[5] = NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(all, null, "Select", new object[1] { "[Label]='Footer'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Italic" }, null, null, null).ToString();
			object instance32 = NewLateBinding.LateGet(obj4, null, "Rows", new object[0], null, null, null);
			object[] array = new object[1] { dataRow };
			object[] arguments31 = array;
			bool[] array2 = new bool[1] { true };
			NewLateBinding.LateCall(instance32, null, "Add", arguments31, null, null, array2, IgnoreReturn: true);
			if (array2[0])
			{
				dataRow = (DataRow)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(DataRow));
			}
		}
		grdFooterSection.DataSource = RuntimeHelpers.GetObjectValue(obj4);
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		object left = 0;
		if (Convert.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(grdProductDetailSection.DataSource, null, "Select", new object[1] { "[Label]='Product Discount %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString()))
		{
			left = Operators.AddObject(left, 1);
		}
		if (Convert.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(grdProductDetailSection.DataSource, null, "Select", new object[1] { "[Label]='Product Discount Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString()))
		{
			left = Operators.AddObject(left, 1);
		}
		if (Convert.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(grdProductDetailSection.DataSource, null, "Select", new object[1] { "[Label]='Product GST %'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString()))
		{
			left = Operators.AddObject(left, 1);
		}
		if (Convert.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(NewLateBinding.LateGet(grdProductDetailSection.DataSource, null, "Select", new object[1] { "[Label]='Product GST Value'" }, null, null, null), new object[1] { 0 }, null), null, "Item", new object[1] { "Visibility" }, null, null, null).ToString()))
		{
			left = Operators.AddObject(left, 1);
		}
		if (Operators.ConditionalCompareObjectGreater(left, 2, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("You can display any of two Columns (Product Discount %,Product Discount Value,Product GST %,Product GST Value) in 3 Inch Receipt");
			return false;
		}
		return true;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				DataTable dataTable = new DataTable();
				dataTable.Merge((DataTable)grdHeaderSection.DataSource);
				dataTable.Merge((DataTable)grdProductDetailSection.DataSource);
				dataTable.Merge((DataTable)grdCustomerLedgerSection.DataSource);
				dataTable.Merge((DataTable)grdFooterSection.DataSource);
				string empty = string.Empty;
				empty = "IF EXISTS (SELECT * FROM tblComputerList WHERE computer_name = '" + Environment.MachineName + "' and InvoiceType  IN ('SR-37 Small (3 inch) Customer Designed Receipt (FBR)','SR-37 Small (3 inch) Customer Designed Receipt'))  UPDATE    tblComputerList  SET             TopMargin =" + Conversions.ToString(txtTop.Value) + ", BottomMargin =" + Conversions.ToString(txtBottom.Value) + ", LeftMargin =" + Conversions.ToString(txtLeft.Value) + ", RightMargin =" + Conversions.ToString(txtRight.Value) + ", InvoiceHeight =" + Conversions.ToString(txtHeight.Value) + ", InvoiceWidth =" + Conversions.ToString(txtWidth.Value) + "  WHERE     (computer_name = '" + Environment.MachineName + "') ELSE IF EXISTS (SELECT * FROM tblComputerList WHERE computer_name = '" + Environment.MachineName + "' and Sec_InvoiceType  IN ('SR-37 Small (3 inch) Customer Designed Receipt (FBR)','SR-37 Small (3 inch) Customer Designed Receipt'))  UPDATE    tblComputerList  SET             Sec_TopMargin =" + Conversions.ToString(txtTop.Value) + ", Sec_BottomMargin =" + Conversions.ToString(txtBottom.Value) + ", Sec_LeftMargin =" + Conversions.ToString(txtLeft.Value) + ", Sec_RightMargin =" + Conversions.ToString(txtRight.Value) + ", Sec_InvoiceHeight =" + Conversions.ToString(txtHeight.Value) + ", Sec_InvoiceWidth =" + Conversions.ToString(txtWidth.Value) + "  WHERE     (computer_name = '" + Environment.MachineName + "') ";
				if (dialogResult == DialogResult.Yes)
				{
					CustomReceiptDesignerDal customReceiptDesignerDal = new CustomReceiptDesignerDal();
					if (customReceiptDesignerDal.Save(dataTable, "Save", empty))
					{
						SQLReportUtils sQLReportUtils = new SQLReportUtils();
						sQLReportUtils.SetInvoiceVariables();
						GetAllRecords();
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
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmCustomReceiptDesigner_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		PicBxInvoicePreview.Image = null;
		string text = Application.StartupPath + "\\Reports\\Print Preview";
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (directoryInfo.Exists)
		{
			PicBxInvoicePreview.Image = Image.FromFile(text + "\\SR-37 Customer Designed Receipt.jpg");
		}
		else
		{
			directoryInfo.Create();
		}
		string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports\\Sales Reports\\Sales Invoices\\logo.jpg");
		if (File.Exists(text2))
		{
			PictureBoxLogo.SizeMode = PictureBoxSizeMode.AutoSize;
			PictureBoxLogo.ImageLocation = text2;
		}
		ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		FillCombos();
		GetAllRecords();
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				GetAllRecords();
			}
			else if (Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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

	private void btnBrowseLogo_Click(object sender, EventArgs e)
	{
		try
		{
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports\\Sales Reports\\Sales Invoices");
			ofdInvoiceLogo.FileName = "";
			if (Directory.Exists(text))
			{
				ofdInvoiceLogo.InitialDirectory = text;
			}
			else
			{
				ofdInvoiceLogo.InitialDirectory = "@C:\\";
			}
			ofdInvoiceLogo.Filter = "Image File (*.jpg)|*.jpg";
			ofdInvoiceLogo.Multiselect = false;
			ofdInvoiceLogo.Title = "Select Company Logo Image";
			ofdInvoiceLogo.FilterIndex = 1;
			DialogResult dialogResult = ofdInvoiceLogo.ShowDialog();
			if (dialogResult == DialogResult.OK)
			{
				FileInfo fileInfo = new FileInfo(ofdInvoiceLogo.FileName);
				fileInfo.CopyTo(Path.Combine(text, "Logo.jpg"), overwrite: true);
				PictureBoxLogo.SizeMode = PictureBoxSizeMode.AutoSize;
				PictureBoxLogo.ImageLocation = Path.Combine(text, "Logo.jpg");
			}
			else if (File.Exists(Path.Combine(text, "Logo.jpg")))
			{
				PictureBoxLogo.ImageLocation = Path.Combine(text, "Logo.jpg");
			}
			else
			{
				PictureBoxLogo.Image = null;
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

	private void ResetDefault_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("All saved settings will be restored to default.", MessageBoxDefaultButton.Button1);
		DataTable dataTable = new DataTable();
		dataTable.Merge((DataTable)grdHeaderSection.DataSource);
		dataTable.Merge((DataTable)grdProductDetailSection.DataSource);
		dataTable.Merge((DataTable)grdCustomerLedgerSection.DataSource);
		dataTable.Merge((DataTable)grdFooterSection.DataSource);
		if (dialogResult == DialogResult.Yes)
		{
			CustomReceiptDesignerDal customReceiptDesignerDal = new CustomReceiptDesignerDal();
			if (customReceiptDesignerDal.Save(dataTable, "Reset"))
			{
				SQLReportUtils sQLReportUtils = new SQLReportUtils();
				sQLReportUtils.SetInvoiceVariables();
				GetAllRecords();
			}
		}
	}

	private void PrintReceiptPreview_Click(object sender, EventArgs e)
	{
		ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
		InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
		DataTable dataTable = invoicePageSettingsDal.GetAll(Environment.MachineName.ToString()).Copy();
		if (dataTable.Rows.Count > 0)
		{
			ModUtlVariables.InvoiceName = "SR-37 Small (3 inch) Customer Designed Receipt";
			reportViewerFor.PrinterName = dataTable.Rows[0]["InvoicePrinterName"].ToString();
			ModUtlVariables.IsSecondryPrinter = false;
			ModUtlVariables.InvoicePrinter = dataTable.Rows[0]["InvoicePrinterName"].ToString();
		}
		ModUtlVariables.PageHieght = Conversion.Val(txtHeight.Value);
		ModUtlVariables.PageWidth = Conversion.Val(txtWidth.Value);
		ModUtlVariables.TopMargin = Conversion.Val(txtTop.Value);
		ModUtlVariables.BottomMargin = Conversion.Val(txtBottom.Value);
		ModUtlVariables.RightMargin = Conversion.Val(txtRight.Value);
		ModUtlVariables.LeftMargin = Conversion.Val(txtLeft.Value);
		CustomReceiptDesignerDal customReceiptDesignerDal = new CustomReceiptDesignerDal();
		object saleDataToPrint = customReceiptDesignerDal.GetSaleDataToPrint(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID.ToString());
		if (saleDataToPrint == null)
		{
			ModUtlGlobalFunctions.ShowInformationMessage("No sale invoice exists");
			return;
		}
		reportViewerFor.InvoiceId = Conversions.ToInteger(saleDataToPrint.ToString().Split(',')[0]);
		reportViewerFor.ShopId = Conversions.ToInteger(saleDataToPrint.ToString().Split(',')[1]);
		reportViewerFor.HideDetail = false;
		reportViewerFor.Mode = 0;
		reportViewerFor.ShowDialog();
	}

	private void frmCustomReceiptDesigner_KeyDown(object sender, KeyEventArgs e)
	{
		try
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
					Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "custom receipt designer");
					ModUtlVariables.gblnShowHelp = true;
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}
}
