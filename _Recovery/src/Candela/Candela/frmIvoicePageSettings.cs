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
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmIvoicePageSettings : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbPrinter")]
	private ComboBox _cmbPrinter;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cmbInvoice")]
	private ComboBox _cmbInvoice;

	[AccessedThroughProperty("txtWidth")]
	private NumericUpDown _txtWidth;

	[AccessedThroughProperty("txtHeight")]
	private NumericUpDown _txtHeight;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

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

	[AccessedThroughProperty("LinkLabel1")]
	private LinkLabel _LinkLabel1;

	[AccessedThroughProperty("cmbComputers")]
	private ComboBox _cmbComputers;

	[AccessedThroughProperty("LinkLabel2")]
	private LinkLabel _LinkLabel2;

	[AccessedThroughProperty("LinkLabel3")]
	private LinkLabel _LinkLabel3;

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

	[AccessedThroughProperty("TabPrintSetup")]
	private TabControl _TabPrintSetup;

	[AccessedThroughProperty("TabPgPrintSetup")]
	private TabPage _TabPgPrintSetup;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("btnMovetoCustom")]
	private Button _btnMovetoCustom;

	[AccessedThroughProperty("PicBxInvoicePreview")]
	private PictureBox _PicBxInvoicePreview;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("ofdInvoiceLogo")]
	private OpenFileDialog _ofdInvoiceLogo;

	[AccessedThroughProperty("PictureBoxLogo")]
	private PictureBox _PictureBoxLogo;

	[AccessedThroughProperty("btnBrowseLogo")]
	private Button _btnBrowseLogo;

	[AccessedThroughProperty("SecondryGroupBox")]
	private GroupBox _SecondryGroupBox;

	[AccessedThroughProperty("SecBtnBrowseLogo")]
	private Button _SecBtnBrowseLogo;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("SecTxtHeight")]
	private NumericUpDown _SecTxtHeight;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("SecTxtWidth")]
	private NumericUpDown _SecTxtWidth;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("SecTxtRight")]
	private NumericUpDown _SecTxtRight;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("SecTxtBottom")]
	private NumericUpDown _SecTxtBottom;

	[AccessedThroughProperty("SecTxtLeft")]
	private NumericUpDown _SecTxtLeft;

	[AccessedThroughProperty("SecTxtTop")]
	private NumericUpDown _SecTxtTop;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("SecInvoiceType")]
	private ComboBox _SecInvoiceType;

	[AccessedThroughProperty("SecPrinterName")]
	private ComboBox _SecPrinterName;

	[AccessedThroughProperty("SecPictureBoxLogo")]
	private PictureBox _SecPictureBoxLogo;

	[AccessedThroughProperty("LinkLabel4")]
	private LinkLabel _LinkLabel4;

	[AccessedThroughProperty("PrimaryGroupBox")]
	private GroupBox _PrimaryGroupBox;

	[AccessedThroughProperty("LinkLabel5")]
	private LinkLabel _LinkLabel5;

	[AccessedThroughProperty("GotoReceiptDesignerLinkLabel")]
	private LinkLabel _GotoReceiptDesignerLinkLabel;

	[AccessedThroughProperty("SecGotoReceiptDesignerLinkLabel")]
	private LinkLabel _SecGotoReceiptDesignerLinkLabel;

	[AccessedThroughProperty("cmbInvoiceSize")]
	private ComboBox _cmbInvoiceSize;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("chkFBR")]
	private CheckBox _chkFBR;

	[AccessedThroughProperty("chkLedger")]
	private CheckBox _chkLedger;

	[AccessedThroughProperty("chkLoyalty")]
	private CheckBox _chkLoyalty;

	[AccessedThroughProperty("chkTender")]
	private CheckBox _chkTender;

	[AccessedThroughProperty("chkWholeSale")]
	private CheckBox _chkWholeSale;

	[AccessedThroughProperty("chkTagPrice")]
	private CheckBox _chkTagPrice;

	[AccessedThroughProperty("chkArabic")]
	private CheckBox _chkArabic;

	[AccessedThroughProperty("chkUrdu")]
	private CheckBox _chkUrdu;

	[AccessedThroughProperty("chkNpTill")]
	private CheckBox _chkNpTill;

	private NameValueCollection mobjControlList;

	private Area mobjModel;

	private int intPkId;

	private bool EnableIndex;

	private string FBRIntegration;

	private bool InitialPageLoad;

	private string InitialInvoiceName;

	private string SelectedPrinter;

	private string InvoiceHeight;

	private string InvoiceWidth;

	private ToolTip tooltip;

	internal virtual ComboBox cmbPrinter
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbPrinter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbPrinter = value;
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

	internal virtual ComboBox cmbInvoice
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbInvoice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbInvoice_MouseHover;
			EventHandler value3 = cmbInvoice_SelectedIndexChanged;
			if (_cmbInvoice != null)
			{
				_cmbInvoice.MouseHover -= value2;
				_cmbInvoice.SelectedIndexChanged -= value3;
			}
			_cmbInvoice = value;
			if (_cmbInvoice != null)
			{
				_cmbInvoice.MouseHover += value2;
				_cmbInvoice.SelectedIndexChanged += value3;
			}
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

	internal virtual LinkLabel LinkLabel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked;
			if (_LinkLabel1 != null)
			{
				_LinkLabel1.LinkClicked -= value2;
			}
			_LinkLabel1 = value;
			if (_LinkLabel1 != null)
			{
				_LinkLabel1.LinkClicked += value2;
			}
		}
	}

	internal virtual ComboBox cmbComputers
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbComputers;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbComputers_SelectedIndexChanged;
			if (_cmbComputers != null)
			{
				_cmbComputers.SelectedIndexChanged -= value2;
			}
			_cmbComputers = value;
			if (_cmbComputers != null)
			{
				_cmbComputers.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual LinkLabel LinkLabel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel2_LinkClicked;
			if (_LinkLabel2 != null)
			{
				_LinkLabel2.LinkClicked -= value2;
			}
			_LinkLabel2 = value;
			if (_LinkLabel2 != null)
			{
				_LinkLabel2.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel LinkLabel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel1_LinkClicked;
			if (_LinkLabel3 != null)
			{
				_LinkLabel3.LinkClicked -= value2;
			}
			_LinkLabel3 = value;
			if (_LinkLabel3 != null)
			{
				_LinkLabel3.LinkClicked += value2;
			}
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

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual Button btnMovetoCustom
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMovetoCustom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMovetoCustom_Click;
			if (_btnMovetoCustom != null)
			{
				_btnMovetoCustom.Click -= value2;
			}
			_btnMovetoCustom = value;
			if (_btnMovetoCustom != null)
			{
				_btnMovetoCustom.Click += value2;
			}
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

	internal virtual GroupBox SecondryGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecondryGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecondryGroupBox = value;
		}
	}

	internal virtual Button SecBtnBrowseLogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecBtnBrowseLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SecBtnBrowseLogo_Click;
			if (_SecBtnBrowseLogo != null)
			{
				_SecBtnBrowseLogo.Click -= value2;
			}
			_SecBtnBrowseLogo = value;
			if (_SecBtnBrowseLogo != null)
			{
				_SecBtnBrowseLogo.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual NumericUpDown SecTxtHeight
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecTxtHeight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecTxtHeight = value;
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

	internal virtual NumericUpDown SecTxtWidth
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecTxtWidth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecTxtWidth = value;
		}
	}

	internal virtual GroupBox GroupBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox7 = value;
		}
	}

	internal virtual NumericUpDown SecTxtRight
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecTxtRight;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecTxtRight = value;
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

	internal virtual NumericUpDown SecTxtBottom
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecTxtBottom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecTxtBottom = value;
		}
	}

	internal virtual NumericUpDown SecTxtLeft
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecTxtLeft;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecTxtLeft = value;
		}
	}

	internal virtual NumericUpDown SecTxtTop
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecTxtTop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecTxtTop = value;
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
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

	internal virtual ComboBox SecInvoiceType
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecInvoiceType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SecInvoiceType_SelectedIndexChanged;
			if (_SecInvoiceType != null)
			{
				_SecInvoiceType.SelectedIndexChanged -= value2;
			}
			_SecInvoiceType = value;
			if (_SecInvoiceType != null)
			{
				_SecInvoiceType.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox SecPrinterName
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecPrinterName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecPrinterName = value;
		}
	}

	internal virtual PictureBox SecPictureBoxLogo
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecPictureBoxLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SecPictureBoxLogo = value;
		}
	}

	internal virtual LinkLabel LinkLabel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel4_LinkClicked;
			if (_LinkLabel4 != null)
			{
				_LinkLabel4.LinkClicked -= value2;
			}
			_LinkLabel4 = value;
			if (_LinkLabel4 != null)
			{
				_LinkLabel4.LinkClicked += value2;
			}
		}
	}

	internal virtual GroupBox PrimaryGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrimaryGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrimaryGroupBox = value;
		}
	}

	internal virtual LinkLabel LinkLabel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _LinkLabel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = LinkLabel5_LinkClicked;
			if (_LinkLabel5 != null)
			{
				_LinkLabel5.LinkClicked -= value2;
			}
			_LinkLabel5 = value;
			if (_LinkLabel5 != null)
			{
				_LinkLabel5.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel GotoReceiptDesignerLinkLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _GotoReceiptDesignerLinkLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = GotoReceiptDesignerLinkLabel_LinkClicked;
			if (_GotoReceiptDesignerLinkLabel != null)
			{
				_GotoReceiptDesignerLinkLabel.LinkClicked -= value2;
			}
			_GotoReceiptDesignerLinkLabel = value;
			if (_GotoReceiptDesignerLinkLabel != null)
			{
				_GotoReceiptDesignerLinkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual LinkLabel SecGotoReceiptDesignerLinkLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _SecGotoReceiptDesignerLinkLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = GotoReceiptDesignerLinkLabel_LinkClicked;
			if (_SecGotoReceiptDesignerLinkLabel != null)
			{
				_SecGotoReceiptDesignerLinkLabel.LinkClicked -= value2;
			}
			_SecGotoReceiptDesignerLinkLabel = value;
			if (_SecGotoReceiptDesignerLinkLabel != null)
			{
				_SecGotoReceiptDesignerLinkLabel.LinkClicked += value2;
			}
		}
	}

	internal virtual ComboBox cmbInvoiceSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbInvoiceSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbInvoiceSize_SelectedIndexChanged;
			if (_cmbInvoiceSize != null)
			{
				_cmbInvoiceSize.SelectedIndexChanged -= value2;
			}
			_cmbInvoiceSize = value;
			if (_cmbInvoiceSize != null)
			{
				_cmbInvoiceSize.SelectedIndexChanged += value2;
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

	internal virtual CheckBox chkFBR
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFBR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkFBR != null)
			{
				_chkFBR.CheckedChanged -= value2;
			}
			_chkFBR = value;
			if (_chkFBR != null)
			{
				_chkFBR.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkLedger
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLedger;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkLedger != null)
			{
				_chkLedger.CheckedChanged -= value2;
			}
			_chkLedger = value;
			if (_chkLedger != null)
			{
				_chkLedger.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkLoyalty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkLoyalty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkLoyalty != null)
			{
				_chkLoyalty.CheckedChanged -= value2;
			}
			_chkLoyalty = value;
			if (_chkLoyalty != null)
			{
				_chkLoyalty.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkTender
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTender;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkTender != null)
			{
				_chkTender.CheckedChanged -= value2;
			}
			_chkTender = value;
			if (_chkTender != null)
			{
				_chkTender.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkWholeSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkWholeSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkWholeSale != null)
			{
				_chkWholeSale.CheckedChanged -= value2;
			}
			_chkWholeSale = value;
			if (_chkWholeSale != null)
			{
				_chkWholeSale.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkTagPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTagPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkTagPrice != null)
			{
				_chkTagPrice.CheckedChanged -= value2;
			}
			_chkTagPrice = value;
			if (_chkTagPrice != null)
			{
				_chkTagPrice.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkArabic
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkArabic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkArabic != null)
			{
				_chkArabic.CheckedChanged -= value2;
			}
			_chkArabic = value;
			if (_chkArabic != null)
			{
				_chkArabic.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkUrdu
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkUrdu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkUrdu != null)
			{
				_chkUrdu.CheckedChanged -= value2;
			}
			_chkUrdu = value;
			if (_chkUrdu != null)
			{
				_chkUrdu.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkNpTill
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkNpTill;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox_CheckedChanged;
			if (_chkNpTill != null)
			{
				_chkNpTill.CheckedChanged -= value2;
			}
			_chkNpTill = value;
			if (_chkNpTill != null)
			{
				_chkNpTill.CheckedChanged += value2;
			}
		}
	}

	public frmIvoicePageSettings()
	{
		base.LocationChanged += frmIvoicePageSettings_LocationChanged;
		base.FormClosing += frmIvoicePageSettings_FormClosing;
		base.Activated += frmDefArea_Activated;
		base.Resize += frmDefArea_Resize;
		base.Load += frmDefArea_Load;
		base.KeyDown += frmDefArea_KeyDown;
		__ENCAddToList(this);
		EnableIndex = true;
		FBRIntegration = string.Empty;
		InitialPageLoad = true;
		InitialInvoiceName = "";
		SelectedPrinter = "";
		InvoiceHeight = "";
		InvoiceWidth = "";
		tooltip = new ToolTip();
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
		this.cmbPrinter = new System.Windows.Forms.ComboBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbInvoiceSize = new System.Windows.Forms.ComboBox();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.cmbInvoice = new System.Windows.Forms.ComboBox();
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
		this.LinkLabel1 = new System.Windows.Forms.LinkLabel();
		this.cmbComputers = new System.Windows.Forms.ComboBox();
		this.LinkLabel2 = new System.Windows.Forms.LinkLabel();
		this.LinkLabel3 = new System.Windows.Forms.LinkLabel();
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
		this.TabPrintSetup = new System.Windows.Forms.TabControl();
		this.TabPgPrintSetup = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.LinkLabel5 = new System.Windows.Forms.LinkLabel();
		this.LinkLabel4 = new System.Windows.Forms.LinkLabel();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.PicBxInvoicePreview = new System.Windows.Forms.PictureBox();
		this.PrimaryGroupBox = new System.Windows.Forms.GroupBox();
		this.chkTender = new System.Windows.Forms.CheckBox();
		this.chkWholeSale = new System.Windows.Forms.CheckBox();
		this.chkTagPrice = new System.Windows.Forms.CheckBox();
		this.chkArabic = new System.Windows.Forms.CheckBox();
		this.chkUrdu = new System.Windows.Forms.CheckBox();
		this.chkLedger = new System.Windows.Forms.CheckBox();
		this.chkLoyalty = new System.Windows.Forms.CheckBox();
		this.chkFBR = new System.Windows.Forms.CheckBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GotoReceiptDesignerLinkLabel = new System.Windows.Forms.LinkLabel();
		this.btnBrowseLogo = new System.Windows.Forms.Button();
		this.btnMovetoCustom = new System.Windows.Forms.Button();
		this.PictureBoxLogo = new System.Windows.Forms.PictureBox();
		this.SecondryGroupBox = new System.Windows.Forms.GroupBox();
		this.SecGotoReceiptDesignerLinkLabel = new System.Windows.Forms.LinkLabel();
		this.SecBtnBrowseLogo = new System.Windows.Forms.Button();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.SecTxtHeight = new System.Windows.Forms.NumericUpDown();
		this.Label9 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.SecTxtWidth = new System.Windows.Forms.NumericUpDown();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.SecTxtRight = new System.Windows.Forms.NumericUpDown();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.SecTxtBottom = new System.Windows.Forms.NumericUpDown();
		this.SecTxtLeft = new System.Windows.Forms.NumericUpDown();
		this.SecTxtTop = new System.Windows.Forms.NumericUpDown();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.SecInvoiceType = new System.Windows.Forms.ComboBox();
		this.SecPrinterName = new System.Windows.Forms.ComboBox();
		this.SecPictureBoxLogo = new System.Windows.Forms.PictureBox();
		this.ofdInvoiceLogo = new System.Windows.Forms.OpenFileDialog();
		this.chkNpTill = new System.Windows.Forms.CheckBox();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtHeight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtWidth).BeginInit();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.txtRight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtBottom).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtLeft).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.txtTop).BeginInit();
		this.Panel1.SuspendLayout();
		this.TabPrintSetup.SuspendLayout();
		this.TabPgPrintSetup.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PicBxInvoicePreview).BeginInit();
		this.PrimaryGroupBox.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBoxLogo).BeginInit();
		this.SecondryGroupBox.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.SecTxtHeight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SecTxtWidth).BeginInit();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.SecTxtRight).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SecTxtBottom).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SecTxtLeft).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.SecTxtTop).BeginInit();
		this.GroupBox8.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.SecPictureBoxLogo).BeginInit();
		this.SuspendLayout();
		this.cmbPrinter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbPrinter;
		System.Drawing.Point location = new System.Drawing.Point(115, 19);
		comboBox.Location = location;
		this.cmbPrinter.Name = "cmbPrinter";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbPrinter;
		System.Drawing.Size size = new System.Drawing.Size(385, 21);
		comboBox2.Size = size;
		this.cmbPrinter.TabIndex = 1;
		this.GroupBox1.Controls.Add(this.cmbInvoiceSize);
		this.GroupBox1.Controls.Add(this.Label17);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.cmbPrinter);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(7, 24);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(506, 72);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Printer and Invoice";
		this.cmbInvoiceSize.DropDownHeight = 100;
		this.cmbInvoiceSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbInvoiceSize.DropDownWidth = 140;
		this.cmbInvoiceSize.FormattingEnabled = true;
		this.cmbInvoiceSize.IntegralHeight = false;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbInvoiceSize;
		location = new System.Drawing.Point(115, 45);
		comboBox3.Location = location;
		this.cmbInvoiceSize.MaxDropDownItems = 100;
		this.cmbInvoiceSize.Name = "cmbInvoiceSize";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbInvoiceSize;
		size = new System.Drawing.Size(140, 21);
		comboBox4.Size = size;
		this.cmbInvoiceSize.TabIndex = 14;
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label = this.Label17;
		location = new System.Drawing.Point(7, 48);
		label.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label2 = this.Label17;
		size = new System.Drawing.Size(68, 13);
		label2.Size = size;
		this.Label17.TabIndex = 14;
		this.Label17.Text = "&Invoice Size:";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(6, 22);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(71, 13);
		label4.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "&Printer Name:";
		this.cmbInvoice.DropDownHeight = 280;
		this.cmbInvoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbInvoice.DropDownWidth = 385;
		this.cmbInvoice.FormattingEnabled = true;
		this.cmbInvoice.IntegralHeight = false;
		System.Windows.Forms.ComboBox comboBox5 = this.cmbInvoice;
		location = new System.Drawing.Point(122, 190);
		comboBox5.Location = location;
		this.cmbInvoice.MaxDropDownItems = 100;
		this.cmbInvoice.Name = "cmbInvoice";
		System.Windows.Forms.ComboBox comboBox6 = this.cmbInvoice;
		size = new System.Drawing.Size(385, 21);
		comboBox6.Size = size;
		this.cmbInvoice.TabIndex = 3;
		this.GroupBox2.Controls.Add(this.txtHeight);
		this.GroupBox2.Controls.Add(this.Label8);
		this.GroupBox2.Controls.Add(this.Label7);
		this.GroupBox2.Controls.Add(this.txtWidth);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(297, 220);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(216, 65);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 2;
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
		System.Windows.Forms.Label label5 = this.Label8;
		location = new System.Drawing.Point(6, 16);
		label5.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label6 = this.Label8;
		size = new System.Drawing.Size(38, 13);
		label6.Size = size;
		this.Label8.TabIndex = 0;
		this.Label8.Text = "Width:";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label7;
		location = new System.Drawing.Point(7, 40);
		label7.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label8 = this.Label7;
		size = new System.Drawing.Size(41, 13);
		label8.Size = size;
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
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(7, 220);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(284, 65);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 1;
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
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(150, 16);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(43, 13);
		label10.Size = size;
		this.Label6.TabIndex = 2;
		this.Label6.Text = "Bottom:";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(150, 42);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(35, 13);
		label12.Size = size;
		this.Label5.TabIndex = 6;
		this.Label5.Text = "Right:";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label4;
		location = new System.Drawing.Point(7, 42);
		label13.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label14 = this.Label4;
		size = new System.Drawing.Size(28, 13);
		label14.Size = size;
		this.Label4.TabIndex = 4;
		this.Label4.Text = "Left:";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label3;
		location = new System.Drawing.Point(7, 16);
		label15.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label16 = this.Label3;
		size = new System.Drawing.Size(29, 13);
		label16.Size = size;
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
		location = new System.Drawing.Point(50, 40);
		numericUpDown10.Location = location;
		this.txtLeft.Name = "txtLeft";
		System.Windows.Forms.NumericUpDown numericUpDown11 = this.txtLeft;
		size = new System.Drawing.Size(78, 20);
		numericUpDown11.Size = size;
		this.txtLeft.TabIndex = 5;
		this.txtTop.DecimalPlaces = 2;
		increment = (this.txtTop.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown numericUpDown12 = this.txtTop;
		location = new System.Drawing.Point(50, 14);
		numericUpDown12.Location = location;
		this.txtTop.Name = "txtTop";
		System.Windows.Forms.NumericUpDown numericUpDown13 = this.txtTop;
		size = new System.Drawing.Size(78, 20);
		numericUpDown13.Size = size;
		this.txtTop.TabIndex = 1;
		this.LinkLabel1.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel = this.LinkLabel1;
		location = new System.Drawing.Point(182, 3);
		linkLabel.Location = location;
		this.LinkLabel1.Name = "LinkLabel1";
		System.Windows.Forms.LinkLabel linkLabel2 = this.LinkLabel1;
		size = new System.Drawing.Size(152, 13);
		linkLabel2.Size = size;
		this.LinkLabel1.TabIndex = 3;
		this.LinkLabel1.TabStop = true;
		this.LinkLabel1.Text = "Choose from another computer";
		this.cmbComputers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbComputers.FormattingEnabled = true;
		this.cmbComputers.Items.AddRange(new object[5] { "Rai", "Candelaserver", "Fahad", "Rasif", "Mkhalid" });
		System.Windows.Forms.ComboBox comboBox7 = this.cmbComputers;
		location = new System.Drawing.Point(185, 19);
		comboBox7.Location = location;
		this.cmbComputers.Name = "cmbComputers";
		System.Windows.Forms.ComboBox comboBox8 = this.cmbComputers;
		size = new System.Drawing.Size(149, 21);
		comboBox8.Size = size;
		this.cmbComputers.TabIndex = 4;
		this.cmbComputers.Visible = false;
		this.LinkLabel2.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel3 = this.LinkLabel2;
		location = new System.Drawing.Point(340, 3);
		linkLabel3.Location = location;
		this.LinkLabel2.Name = "LinkLabel2";
		System.Windows.Forms.LinkLabel linkLabel4 = this.LinkLabel2;
		size = new System.Drawing.Size(72, 13);
		linkLabel4.Size = size;
		this.LinkLabel2.TabIndex = 4;
		this.LinkLabel2.TabStop = true;
		this.LinkLabel2.Text = "Reset Default";
		this.LinkLabel2.Visible = false;
		this.LinkLabel3.AutoSize = true;
		System.Windows.Forms.LinkLabel linkLabel5 = this.LinkLabel3;
		location = new System.Drawing.Point(343, 23);
		linkLabel5.Location = location;
		this.LinkLabel3.Name = "LinkLabel3";
		System.Windows.Forms.LinkLabel linkLabel6 = this.LinkLabel3;
		size = new System.Drawing.Size(48, 13);
		linkLabel6.Size = size;
		this.LinkLabel3.TabIndex = 5;
		this.LinkLabel3.TabStop = true;
		this.LinkLabel3.Text = "<< Close";
		this.LinkLabel3.Visible = false;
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
		location = new System.Drawing.Point(0, 543);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 8;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		this.TabPrintSetup.Controls.Add(this.TabPgPrintSetup);
		System.Windows.Forms.TabControl tabPrintSetup = this.TabPrintSetup;
		location = new System.Drawing.Point(1, 1);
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
		size = new System.Drawing.Size(1028, 688);
		tabPrintSetup4.Size = size;
		this.TabPrintSetup.TabIndex = 0;
		this.TabPgPrintSetup.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgPrintSetup = this.TabPgPrintSetup;
		location = new System.Drawing.Point(4, 22);
		tabPgPrintSetup.Location = location;
		System.Windows.Forms.TabPage tabPgPrintSetup2 = this.TabPgPrintSetup;
		margin = new System.Windows.Forms.Padding(0);
		tabPgPrintSetup2.Margin = margin;
		this.TabPgPrintSetup.Name = "TabPgPrintSetup";
		System.Windows.Forms.TabPage tabPgPrintSetup3 = this.TabPgPrintSetup;
		size = new System.Drawing.Size(1020, 662);
		tabPgPrintSetup3.Size = size;
		this.TabPgPrintSetup.TabIndex = 0;
		this.TabPgPrintSetup.Text = "Computer Name";
		this.TabPgPrintSetup.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.LinkLabel5);
		this.GroupBox5.Controls.Add(this.LinkLabel4);
		this.GroupBox5.Controls.Add(this.GroupBox4);
		this.GroupBox5.Controls.Add(this.PrimaryGroupBox);
		this.GroupBox5.Controls.Add(this.SecondryGroupBox);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(0, 0);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(1029, 529);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		this.LinkLabel5.AutoSize = true;
		this.LinkLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.LinkLabel5.LinkColor = System.Drawing.Color.Blue;
		System.Windows.Forms.LinkLabel linkLabel7 = this.LinkLabel5;
		location = new System.Drawing.Point(12, 16);
		linkLabel7.Location = location;
		this.LinkLabel5.Name = "LinkLabel5";
		System.Windows.Forms.LinkLabel linkLabel8 = this.LinkLabel5;
		size = new System.Drawing.Size(131, 15);
		linkLabel8.Size = size;
		this.LinkLabel5.TabIndex = 12;
		this.LinkLabel5.TabStop = true;
		this.LinkLabel5.Text = "Add Primary Printer";
		this.LinkLabel4.AutoSize = true;
		this.LinkLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.LinkLabel linkLabel9 = this.LinkLabel4;
		location = new System.Drawing.Point(158, 16);
		linkLabel9.Location = location;
		this.LinkLabel4.Name = "LinkLabel4";
		System.Windows.Forms.LinkLabel linkLabel10 = this.LinkLabel4;
		size = new System.Drawing.Size(149, 15);
		linkLabel10.Size = size;
		this.LinkLabel4.TabIndex = 12;
		this.LinkLabel4.TabStop = true;
		this.LinkLabel4.Text = "Add Secondary Printer";
		this.GroupBox4.Controls.Add(this.PicBxInvoicePreview);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(538, 37);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(386, 474);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 8;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Primary Receipt Preview";
		this.PicBxInvoicePreview.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		System.Windows.Forms.PictureBox picBxInvoicePreview = this.PicBxInvoicePreview;
		location = new System.Drawing.Point(19, 22);
		picBxInvoicePreview.Location = location;
		this.PicBxInvoicePreview.Name = "PicBxInvoicePreview";
		System.Windows.Forms.PictureBox picBxInvoicePreview2 = this.PicBxInvoicePreview;
		size = new System.Drawing.Size(345, 433);
		picBxInvoicePreview2.Size = size;
		this.PicBxInvoicePreview.TabIndex = 7;
		this.PicBxInvoicePreview.TabStop = false;
		this.PrimaryGroupBox.Controls.Add(this.chkNpTill);
		this.PrimaryGroupBox.Controls.Add(this.chkTender);
		this.PrimaryGroupBox.Controls.Add(this.chkWholeSale);
		this.PrimaryGroupBox.Controls.Add(this.chkTagPrice);
		this.PrimaryGroupBox.Controls.Add(this.chkArabic);
		this.PrimaryGroupBox.Controls.Add(this.chkUrdu);
		this.PrimaryGroupBox.Controls.Add(this.chkLedger);
		this.PrimaryGroupBox.Controls.Add(this.chkLoyalty);
		this.PrimaryGroupBox.Controls.Add(this.chkFBR);
		this.PrimaryGroupBox.Controls.Add(this.Label2);
		this.PrimaryGroupBox.Controls.Add(this.GotoReceiptDesignerLinkLabel);
		this.PrimaryGroupBox.Controls.Add(this.cmbComputers);
		this.PrimaryGroupBox.Controls.Add(this.cmbInvoice);
		this.PrimaryGroupBox.Controls.Add(this.btnBrowseLogo);
		this.PrimaryGroupBox.Controls.Add(this.GroupBox1);
		this.PrimaryGroupBox.Controls.Add(this.btnMovetoCustom);
		this.PrimaryGroupBox.Controls.Add(this.LinkLabel1);
		this.PrimaryGroupBox.Controls.Add(this.PictureBoxLogo);
		this.PrimaryGroupBox.Controls.Add(this.LinkLabel2);
		this.PrimaryGroupBox.Controls.Add(this.GroupBox2);
		this.PrimaryGroupBox.Controls.Add(this.GroupBox3);
		this.PrimaryGroupBox.Controls.Add(this.LinkLabel3);
		System.Windows.Forms.GroupBox primaryGroupBox = this.PrimaryGroupBox;
		location = new System.Drawing.Point(8, 65);
		primaryGroupBox.Location = location;
		this.PrimaryGroupBox.Name = "PrimaryGroupBox";
		System.Windows.Forms.GroupBox primaryGroupBox2 = this.PrimaryGroupBox;
		size = new System.Drawing.Size(524, 446);
		primaryGroupBox2.Size = size;
		this.PrimaryGroupBox.TabIndex = 12;
		this.PrimaryGroupBox.TabStop = false;
		this.PrimaryGroupBox.Text = "Primary Printer";
		this.chkTender.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkTender;
		location = new System.Drawing.Point(401, 133);
		checkBox.Location = location;
		this.chkTender.Name = "chkTender";
		System.Windows.Forms.CheckBox checkBox2 = this.chkTender;
		size = new System.Drawing.Size(90, 17);
		checkBox2.Size = size;
		this.chkTender.TabIndex = 21;
		this.chkTender.Text = "With Tenders";
		this.chkTender.UseVisualStyleBackColor = true;
		this.chkWholeSale.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkWholeSale;
		location = new System.Drawing.Point(251, 133);
		checkBox3.Location = location;
		this.chkWholeSale.Name = "chkWholeSale";
		System.Windows.Forms.CheckBox checkBox4 = this.chkWholeSale;
		size = new System.Drawing.Size(78, 17);
		checkBox4.Size = size;
		this.chkWholeSale.TabIndex = 20;
		this.chkWholeSale.Text = "WholeSale";
		this.chkWholeSale.UseVisualStyleBackColor = true;
		this.chkTagPrice.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkTagPrice;
		location = new System.Drawing.Point(122, 133);
		checkBox5.Location = location;
		this.chkTagPrice.Name = "chkTagPrice";
		System.Windows.Forms.CheckBox checkBox6 = this.chkTagPrice;
		size = new System.Drawing.Size(72, 17);
		checkBox6.Size = size;
		this.chkTagPrice.TabIndex = 19;
		this.chkTagPrice.Text = "Tag Price";
		this.chkTagPrice.UseVisualStyleBackColor = true;
		this.chkArabic.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkArabic;
		location = new System.Drawing.Point(13, 133);
		checkBox7.Location = location;
		this.chkArabic.Name = "chkArabic";
		System.Windows.Forms.CheckBox checkBox8 = this.chkArabic;
		size = new System.Drawing.Size(56, 17);
		checkBox8.Size = size;
		this.chkArabic.TabIndex = 18;
		this.chkArabic.Text = "Arabic";
		this.chkArabic.UseVisualStyleBackColor = true;
		this.chkUrdu.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox9 = this.chkUrdu;
		location = new System.Drawing.Point(401, 110);
		checkBox9.Location = location;
		this.chkUrdu.Name = "chkUrdu";
		System.Windows.Forms.CheckBox checkBox10 = this.chkUrdu;
		size = new System.Drawing.Size(49, 17);
		checkBox10.Size = size;
		this.chkUrdu.TabIndex = 17;
		this.chkUrdu.Text = "Urdu";
		this.chkUrdu.UseVisualStyleBackColor = true;
		this.chkLedger.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox11 = this.chkLedger;
		location = new System.Drawing.Point(251, 109);
		checkBox11.Location = location;
		this.chkLedger.Name = "chkLedger";
		System.Windows.Forms.CheckBox checkBox12 = this.chkLedger;
		size = new System.Drawing.Size(106, 17);
		checkBox12.Size = size;
		this.chkLedger.TabIndex = 16;
		this.chkLedger.Text = "Customer Ledger";
		this.chkLedger.UseVisualStyleBackColor = true;
		this.chkLoyalty.AutoSize = true;
		this.chkLoyalty.Enabled = false;
		System.Windows.Forms.CheckBox checkBox13 = this.chkLoyalty;
		location = new System.Drawing.Point(122, 108);
		checkBox13.Location = location;
		this.chkLoyalty.Name = "chkLoyalty";
		System.Windows.Forms.CheckBox checkBox14 = this.chkLoyalty;
		size = new System.Drawing.Size(59, 17);
		checkBox14.Size = size;
		this.chkLoyalty.TabIndex = 15;
		this.chkLoyalty.Text = "Loyalty";
		this.chkLoyalty.UseVisualStyleBackColor = true;
		this.chkFBR.AutoSize = true;
		this.chkFBR.Enabled = false;
		System.Windows.Forms.CheckBox checkBox15 = this.chkFBR;
		location = new System.Drawing.Point(13, 109);
		checkBox15.Location = location;
		this.chkFBR.Name = "chkFBR";
		System.Windows.Forms.CheckBox checkBox16 = this.chkFBR;
		size = new System.Drawing.Size(47, 17);
		checkBox16.Size = size;
		this.chkFBR.TabIndex = 14;
		this.chkFBR.Text = "FBR";
		this.chkFBR.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label2;
		location = new System.Drawing.Point(13, 193);
		label17.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label18 = this.Label2;
		size = new System.Drawing.Size(72, 13);
		label18.Size = size;
		this.Label2.TabIndex = 2;
		this.Label2.Text = "&Invoice Type:";
		this.GotoReceiptDesignerLinkLabel.AutoSize = true;
		System.Windows.Forms.LinkLabel gotoReceiptDesignerLinkLabel = this.GotoReceiptDesignerLinkLabel;
		location = new System.Drawing.Point(196, 339);
		gotoReceiptDesignerLinkLabel.Location = location;
		this.GotoReceiptDesignerLinkLabel.Name = "GotoReceiptDesignerLinkLabel";
		System.Windows.Forms.LinkLabel gotoReceiptDesignerLinkLabel2 = this.GotoReceiptDesignerLinkLabel;
		size = new System.Drawing.Size(118, 13);
		gotoReceiptDesignerLinkLabel2.Size = size;
		this.GotoReceiptDesignerLinkLabel.TabIndex = 13;
		this.GotoReceiptDesignerLinkLabel.TabStop = true;
		this.GotoReceiptDesignerLinkLabel.Text = "Go to Receipt Designer";
		System.Windows.Forms.Button button21 = this.btnBrowseLogo;
		location = new System.Drawing.Point(5, 286);
		button21.Location = location;
		this.btnBrowseLogo.Name = "btnBrowseLogo";
		System.Windows.Forms.Button button22 = this.btnBrowseLogo;
		size = new System.Drawing.Size(185, 42);
		button22.Size = size;
		this.btnBrowseLogo.TabIndex = 9;
		this.btnBrowseLogo.Text = "Browse Logo";
		this.btnBrowseLogo.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnMovetoCustom;
		location = new System.Drawing.Point(300, 291);
		button23.Location = location;
		this.btnMovetoCustom.Name = "btnMovetoCustom";
		System.Windows.Forms.Button button24 = this.btnMovetoCustom;
		size = new System.Drawing.Size(212, 42);
		button24.Size = size;
		this.btnMovetoCustom.TabIndex = 6;
		this.btnMovetoCustom.Text = "Set Current Invoice As Custom Invoice";
		this.btnMovetoCustom.UseVisualStyleBackColor = true;
		this.PictureBoxLogo.ImageLocation = "";
		System.Windows.Forms.PictureBox pictureBoxLogo = this.PictureBoxLogo;
		location = new System.Drawing.Point(6, 339);
		pictureBoxLogo.Location = location;
		this.PictureBoxLogo.Name = "PictureBoxLogo";
		System.Windows.Forms.PictureBox pictureBoxLogo2 = this.PictureBoxLogo;
		size = new System.Drawing.Size(184, 101);
		pictureBoxLogo2.Size = size;
		this.PictureBoxLogo.TabIndex = 10;
		this.PictureBoxLogo.TabStop = false;
		this.SecondryGroupBox.Controls.Add(this.SecGotoReceiptDesignerLinkLabel);
		this.SecondryGroupBox.Controls.Add(this.SecBtnBrowseLogo);
		this.SecondryGroupBox.Controls.Add(this.GroupBox6);
		this.SecondryGroupBox.Controls.Add(this.GroupBox7);
		this.SecondryGroupBox.Controls.Add(this.GroupBox8);
		this.SecondryGroupBox.Controls.Add(this.SecPictureBoxLogo);
		System.Windows.Forms.GroupBox secondryGroupBox = this.SecondryGroupBox;
		location = new System.Drawing.Point(8, 65);
		secondryGroupBox.Location = location;
		this.SecondryGroupBox.Name = "SecondryGroupBox";
		System.Windows.Forms.GroupBox secondryGroupBox2 = this.SecondryGroupBox;
		size = new System.Drawing.Size(524, 331);
		secondryGroupBox2.Size = size;
		this.SecondryGroupBox.TabIndex = 11;
		this.SecondryGroupBox.TabStop = false;
		this.SecondryGroupBox.Text = "Secondary Printer";
		this.SecGotoReceiptDesignerLinkLabel.AutoSize = true;
		System.Windows.Forms.LinkLabel secGotoReceiptDesignerLinkLabel = this.SecGotoReceiptDesignerLinkLabel;
		location = new System.Drawing.Point(200, 215);
		secGotoReceiptDesignerLinkLabel.Location = location;
		this.SecGotoReceiptDesignerLinkLabel.Name = "SecGotoReceiptDesignerLinkLabel";
		System.Windows.Forms.LinkLabel secGotoReceiptDesignerLinkLabel2 = this.SecGotoReceiptDesignerLinkLabel;
		size = new System.Drawing.Size(118, 13);
		secGotoReceiptDesignerLinkLabel2.Size = size;
		this.SecGotoReceiptDesignerLinkLabel.TabIndex = 13;
		this.SecGotoReceiptDesignerLinkLabel.TabStop = true;
		this.SecGotoReceiptDesignerLinkLabel.Text = "Go to Receipt Designer";
		System.Windows.Forms.Button secBtnBrowseLogo = this.SecBtnBrowseLogo;
		location = new System.Drawing.Point(7, 162);
		secBtnBrowseLogo.Location = location;
		this.SecBtnBrowseLogo.Name = "SecBtnBrowseLogo";
		System.Windows.Forms.Button secBtnBrowseLogo2 = this.SecBtnBrowseLogo;
		size = new System.Drawing.Size(185, 42);
		secBtnBrowseLogo2.Size = size;
		this.SecBtnBrowseLogo.TabIndex = 19;
		this.SecBtnBrowseLogo.Text = "Browse Logo";
		this.SecBtnBrowseLogo.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.SecTxtHeight);
		this.GroupBox6.Controls.Add(this.Label9);
		this.GroupBox6.Controls.Add(this.Label10);
		this.GroupBox6.Controls.Add(this.SecTxtWidth);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(299, 102);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(216, 65);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 13;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Paper Size";
		this.SecTxtHeight.DecimalPlaces = 2;
		increment = (this.SecTxtHeight.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown secTxtHeight = this.SecTxtHeight;
		location = new System.Drawing.Point(115, 40);
		secTxtHeight.Location = location;
		this.SecTxtHeight.Name = "SecTxtHeight";
		System.Windows.Forms.NumericUpDown secTxtHeight2 = this.SecTxtHeight;
		size = new System.Drawing.Size(78, 20);
		secTxtHeight2.Size = size;
		this.SecTxtHeight.TabIndex = 3;
		increment = (this.SecTxtHeight.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label9;
		location = new System.Drawing.Point(6, 16);
		label19.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label20 = this.Label9;
		size = new System.Drawing.Size(38, 13);
		label20.Size = size;
		this.Label9.TabIndex = 0;
		this.Label9.Text = "Width:";
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label10;
		location = new System.Drawing.Point(7, 40);
		label21.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label22 = this.Label10;
		size = new System.Drawing.Size(41, 13);
		label22.Size = size;
		this.Label10.TabIndex = 2;
		this.Label10.Text = "Height:";
		this.SecTxtWidth.DecimalPlaces = 2;
		increment = (this.SecTxtWidth.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown secTxtWidth = this.SecTxtWidth;
		location = new System.Drawing.Point(115, 14);
		secTxtWidth.Location = location;
		this.SecTxtWidth.Name = "SecTxtWidth";
		System.Windows.Forms.NumericUpDown secTxtWidth2 = this.SecTxtWidth;
		size = new System.Drawing.Size(78, 20);
		secTxtWidth2.Size = size;
		this.SecTxtWidth.TabIndex = 1;
		increment = (this.SecTxtWidth.Value = new decimal(new int[4] { 1, 0, 0, 0 }));
		this.GroupBox7.Controls.Add(this.SecTxtRight);
		this.GroupBox7.Controls.Add(this.Label11);
		this.GroupBox7.Controls.Add(this.Label12);
		this.GroupBox7.Controls.Add(this.Label13);
		this.GroupBox7.Controls.Add(this.Label14);
		this.GroupBox7.Controls.Add(this.SecTxtBottom);
		this.GroupBox7.Controls.Add(this.SecTxtLeft);
		this.GroupBox7.Controls.Add(this.SecTxtTop);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox7;
		location = new System.Drawing.Point(9, 91);
		groupBox13.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox7;
		size = new System.Drawing.Size(284, 65);
		groupBox14.Size = size;
		this.GroupBox7.TabIndex = 12;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Margins";
		this.SecTxtRight.DecimalPlaces = 2;
		increment = (this.SecTxtRight.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown secTxtRight = this.SecTxtRight;
		location = new System.Drawing.Point(199, 40);
		secTxtRight.Location = location;
		this.SecTxtRight.Name = "SecTxtRight";
		System.Windows.Forms.NumericUpDown secTxtRight2 = this.SecTxtRight;
		size = new System.Drawing.Size(78, 20);
		secTxtRight2.Size = size;
		this.SecTxtRight.TabIndex = 7;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label11;
		location = new System.Drawing.Point(150, 16);
		label23.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label24 = this.Label11;
		size = new System.Drawing.Size(43, 13);
		label24.Size = size;
		this.Label11.TabIndex = 2;
		this.Label11.Text = "Bottom:";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label12;
		location = new System.Drawing.Point(150, 42);
		label25.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label26 = this.Label12;
		size = new System.Drawing.Size(35, 13);
		label26.Size = size;
		this.Label12.TabIndex = 6;
		this.Label12.Text = "Right:";
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label13;
		location = new System.Drawing.Point(7, 42);
		label27.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label28 = this.Label13;
		size = new System.Drawing.Size(28, 13);
		label28.Size = size;
		this.Label13.TabIndex = 4;
		this.Label13.Text = "Left:";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label14;
		location = new System.Drawing.Point(7, 16);
		label29.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label30 = this.Label14;
		size = new System.Drawing.Size(29, 13);
		label30.Size = size;
		this.Label14.TabIndex = 0;
		this.Label14.Text = "Top:";
		this.SecTxtBottom.DecimalPlaces = 2;
		increment = (this.SecTxtBottom.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown secTxtBottom = this.SecTxtBottom;
		location = new System.Drawing.Point(199, 14);
		secTxtBottom.Location = location;
		this.SecTxtBottom.Name = "SecTxtBottom";
		System.Windows.Forms.NumericUpDown secTxtBottom2 = this.SecTxtBottom;
		size = new System.Drawing.Size(78, 20);
		secTxtBottom2.Size = size;
		this.SecTxtBottom.TabIndex = 3;
		this.SecTxtLeft.DecimalPlaces = 2;
		increment = (this.SecTxtLeft.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown secTxtLeft = this.SecTxtLeft;
		location = new System.Drawing.Point(50, 40);
		secTxtLeft.Location = location;
		this.SecTxtLeft.Name = "SecTxtLeft";
		System.Windows.Forms.NumericUpDown secTxtLeft2 = this.SecTxtLeft;
		size = new System.Drawing.Size(78, 20);
		secTxtLeft2.Size = size;
		this.SecTxtLeft.TabIndex = 5;
		this.SecTxtTop.DecimalPlaces = 2;
		increment = (this.SecTxtTop.Increment = new decimal(new int[4] { 1, 0, 0, 65536 }));
		System.Windows.Forms.NumericUpDown secTxtTop = this.SecTxtTop;
		location = new System.Drawing.Point(50, 14);
		secTxtTop.Location = location;
		this.SecTxtTop.Name = "SecTxtTop";
		System.Windows.Forms.NumericUpDown secTxtTop2 = this.SecTxtTop;
		size = new System.Drawing.Size(78, 20);
		secTxtTop2.Size = size;
		this.SecTxtTop.TabIndex = 1;
		this.GroupBox8.Controls.Add(this.Label15);
		this.GroupBox8.Controls.Add(this.Label16);
		this.GroupBox8.Controls.Add(this.SecInvoiceType);
		this.GroupBox8.Controls.Add(this.SecPrinterName);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox8;
		location = new System.Drawing.Point(9, 18);
		groupBox15.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox8;
		size = new System.Drawing.Size(506, 72);
		groupBox16.Size = size;
		this.GroupBox8.TabIndex = 11;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Printer and Receipt";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label15;
		location = new System.Drawing.Point(6, 49);
		label31.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label32 = this.Label15;
		size = new System.Drawing.Size(74, 13);
		label32.Size = size;
		this.Label15.TabIndex = 2;
		this.Label15.Text = "&Receipt Type:";
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label16;
		location = new System.Drawing.Point(6, 22);
		label33.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label34 = this.Label16;
		size = new System.Drawing.Size(71, 13);
		label34.Size = size;
		this.Label16.TabIndex = 0;
		this.Label16.Text = "&Printer Name:";
		this.SecInvoiceType.DropDownHeight = 280;
		this.SecInvoiceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.SecInvoiceType.DropDownWidth = 385;
		this.SecInvoiceType.FormattingEnabled = true;
		this.SecInvoiceType.IntegralHeight = false;
		System.Windows.Forms.ComboBox secInvoiceType = this.SecInvoiceType;
		location = new System.Drawing.Point(115, 46);
		secInvoiceType.Location = location;
		this.SecInvoiceType.MaxDropDownItems = 100;
		this.SecInvoiceType.Name = "SecInvoiceType";
		System.Windows.Forms.ComboBox secInvoiceType2 = this.SecInvoiceType;
		size = new System.Drawing.Size(385, 21);
		secInvoiceType2.Size = size;
		this.SecInvoiceType.TabIndex = 3;
		this.SecPrinterName.FormattingEnabled = true;
		System.Windows.Forms.ComboBox secPrinterName = this.SecPrinterName;
		location = new System.Drawing.Point(115, 19);
		secPrinterName.Location = location;
		this.SecPrinterName.Name = "SecPrinterName";
		System.Windows.Forms.ComboBox secPrinterName2 = this.SecPrinterName;
		size = new System.Drawing.Size(385, 21);
		secPrinterName2.Size = size;
		this.SecPrinterName.TabIndex = 1;
		this.SecPictureBoxLogo.ImageLocation = "";
		System.Windows.Forms.PictureBox secPictureBoxLogo = this.SecPictureBoxLogo;
		location = new System.Drawing.Point(9, 215);
		secPictureBoxLogo.Location = location;
		this.SecPictureBoxLogo.Name = "SecPictureBoxLogo";
		System.Windows.Forms.PictureBox secPictureBoxLogo2 = this.SecPictureBoxLogo;
		size = new System.Drawing.Size(185, 101);
		secPictureBoxLogo2.Size = size;
		this.SecPictureBoxLogo.TabIndex = 20;
		this.SecPictureBoxLogo.TabStop = false;
		this.ofdInvoiceLogo.FileName = "OpenFileDialog1";
		this.chkNpTill.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox17 = this.chkNpTill;
		location = new System.Drawing.Point(13, 159);
		checkBox17.Location = location;
		this.chkNpTill.Name = "chkNpTill";
		System.Windows.Forms.CheckBox checkBox18 = this.chkNpTill;
		size = new System.Drawing.Size(106, 17);
		checkBox18.Size = size;
		this.chkNpTill.TabIndex = 22;
		this.chkNpTill.Text = "Non-Payment Till";
		this.chkNpTill.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 593);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPrintSetup);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmIvoicePageSettings";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Invoice Print Setup";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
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
		this.Panel1.ResumeLayout(false);
		this.TabPrintSetup.ResumeLayout(false);
		this.TabPgPrintSetup.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox5.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.PicBxInvoicePreview).EndInit();
		this.PrimaryGroupBox.ResumeLayout(false);
		this.PrimaryGroupBox.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.PictureBoxLogo).EndInit();
		this.SecondryGroupBox.ResumeLayout(false);
		this.SecondryGroupBox.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.SecTxtHeight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SecTxtWidth).EndInit();
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.SecTxtRight).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SecTxtBottom).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SecTxtLeft).EndInit();
		((System.ComponentModel.ISupportInitialize)this.SecTxtTop).EndInit();
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.SecPictureBoxLogo).EndInit();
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
			if (mobjControlList["CurrentInvcAsCustm"] == null)
			{
				btnMovetoCustom.Enabled = false;
			}
			else
			{
				btnMovetoCustom.Enabled = true;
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
		checked
		{
			try
			{
				string empty = string.Empty;
				string empty2 = string.Empty;
				string empty3 = string.Empty;
				string empty4 = string.Empty;
				string empty5 = string.Empty;
				string empty6 = string.Empty;
				string empty7 = string.Empty;
				string empty8 = string.Empty;
				string empty9 = string.Empty;
				string empty10 = string.Empty;
				string empty11 = string.Empty;
				string empty12 = string.Empty;
				string empty13 = string.Empty;
				try
				{
					FBRIntegration = global::Utility.Utility.SymmetricEncryption.Decrypt(ShopDAL.GetShopConfigurationValue(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, "EnableFBRIntegration"), "f").ToUpper();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					FBRIntegration = "FALSE";
					ProjectData.ClearProjectError();
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FBRIntegration, "TRUE", TextCompare: false) == 0)
				{
					empty = "SR-13 Standard (5 Inch) with Product Discount Percentage & Tenders (FBR)";
					empty2 = "SR-16 Full page (A4) with Product Discount and customer ledger (FBR)";
					empty3 = "SR-18 Small (3 Inch) with Tag Price and Qty (FBR)";
					empty4 = "SR-28 Small (3 Inch) with Tag Price, Qty & Discount (FBR)";
					empty5 = "SR-30 Small (3 Inch) with Discount & Without Tag Price (FBR)";
					empty6 = "SR-31 A4 with Product Discount, Customer Ledger & Tag Price (FBR)";
					empty7 = "SR-34 Small (3 Inch) with Item Wise Tax (FBR)";
					empty8 = "SR-34 A (3 Inch) with Item Wise Tax (With full Product Name) (FBR)";
					empty9 = "SR-18 A (3 Inch) with Tag Price and Qty (With full Product Name) (FBR)";
					empty10 = "SR-35 Small (3 Inch) with Tag Price, Qty, Disc and Tax (FBR)";
					empty11 = "SR-36 Small (3 inch) with Rack and Product Discount (FBR)";
					empty12 = "SR-37 Small (3 inch) Customer Designed Receipt (FBR)";
					empty13 = "SR-38 Standard 5 Inch with Product Discount, Tax & Tag Price (FBR)";
				}
				else
				{
					empty = "SR-13 Standard (5 Inch) with Product Discount Percentage & Tenders";
					empty2 = "SR-16 Full page (A4) with Product Discount and customer ledger";
					empty3 = "SR-18 Small (3 Inch) with Tag Price and Qty";
					empty4 = "SR-28 Small (3 Inch) with Tag Price, Qty & Discount";
					empty5 = "SR-30 Small (3 Inch) with Discount & Without Tag Price";
					empty6 = "SR-31 A4 with Product Discount, Customer Ledger & Tag Price";
					empty7 = "SR-34 Small (3 Inch) with Item Wise Tax";
					empty8 = "SR-34 A (3 Inch) with Item Wise Tax (With full Product Name)";
					empty9 = "SR-18 A (3 Inch) with Tag Price and Qty (With full Product Name)";
					empty10 = "SR-35 Small (3 Inch) with Tag Price, Qty, Disc and Tax";
					empty11 = "SR-36 Small (3 inch) with Rack and Product Discount";
					empty12 = "SR-37 Small (3 inch) Customer Designed Receipt";
					empty13 = "SR-38 Standard 5 Inch with Product Discount, Tax & Tag Price";
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowFullProductNameOnReceipts").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					cmbInvoice.Items.AddRange(new object[55]
					{
						"SR-01 Custom Receipt", "SR-02 SS Receipt", "SR-03 Small (3 Inch)", "SR-03 A 3 inch (With full Product Name)", "SR-04 Small (3 Inch) with Price and Qty", "SR-04 A 3 inch with Price and Qty (With full Product Name)", "SR-05 Small (3 Inch) with Price and Qty (Tax %)", "SR-05 A 3 inch with Price and Qty (Tax%) (With full Product Name)", "SR-06 Small (3 inch) with Product Discount", "SR-06 A 3 inch with Product Discount (With full Product Name)",
						"SR-07 Small (3 inch) with Price and Qty-Urdu", "SR-07 A 3 inch with Price and Qty-Urdu (With full Product Name)", "SR-08 Small (3 Inch) text Receipt", "SR-09 3 inch Receipt with price,Qty & Tenders", "SR-09 A 3 inch Receipt with price,Qty and Tenders (With full Product Name)", "SR-10 Product Based Small (3 Inch) with Price and Qty", "SR-10 A Product Based 3 inch with Price and Qty (With full Product Name)", "SR-11 Standard (5 Inch) with customer ledger", "SR-12 Standard (5 Inch) with Product Discount", empty,
						"SR-14 Standard (5 inch) with Category", "SR-15 Full Page (A4) with Customer Ledger & Tenders", empty2, "SR-17 Standard (A4) with Product Discount Percentage and customer ledger", empty3, empty9, "SR-19 Small (3 Inch) with Promo points LC", "SR-19 A 3 inch with Promo points LC (With full Product Name)", "XR-01 Text Receipt for South Africa", "XR-02 Fiscal Print",
						"XR-03 Tax Receipt for Malaysia", "XR-04 3 inch Dual Receipt For Malaysia", "XR-04 A 3 inch Dual receipt For Malaysia (With full Product Name)", "SR-20 Standard (5 Inch) with Price and Qty-Urdu", "SR-21 Small (3 Inch) with Price, Qty and without Tax", "SR-21 A 3 inch with Price, Qty and without Tax (With full Product Name)", "SR-22 (3 Inch) with Price and Qty (Arabic)", "SR-22 A 3 inch Arabic with Price and Qty (With full Product Name)", "SR-23 Small (3 inch) with Product Discount-Urdu (With full Product Name)", "SR-24 Small (3 Inch) with Price and Qty (Wholesale)",
						"SR-25 Small (3 Inch) with Price and Qty (Touch POS)", "SR-26 Standard (A4) with Batch No. and Expiry Date (Wholesale)", "SR-27 Small (3 inch) with Discounted Price", empty4, "SR-29 Standard (5 Inch) with Product Discount Percentage, Tenders & Tag Price", empty5, empty6, "SR-32 Small (3 Inch) with Product Discount & Customer Ledger", "SR-33 A4 with Customer Ledger, Tenders & Tag Price", empty7,
						empty8, empty10, empty11, empty12, empty13
					});
					SecInvoiceType.Items.AddRange(new object[55]
					{
						"SR-01 Custom Receipt", "SR-02 SS Receipt", "SR-03 Small (3 Inch)", "SR-03 A 3 inch (With full Product Name)", "SR-04 Small (3 Inch) with Price and Qty", "SR-04 A 3 inch with Price and Qty (With full Product Name)", "SR-05 Small (3 Inch) with Price and Qty (Tax %)", "SR-05 A 3 inch with Price and Qty (Tax%) (With full Product Name)", "SR-06 Small (3 inch) with Product Discount", "SR-06 A 3 inch with Product Discount (With full Product Name)",
						"SR-07 Small (3 inch) with Price and Qty-Urdu", "SR-07 A 3 inch with Price and Qty-Urdu (With full Product Name)", "SR-08 Small (3 Inch) text Receipt", "SR-09 3 inch Receipt with price,Qty & Tenders", "SR-09 A 3 inch Receipt with price,Qty and Tenders (With full Product Name)", "SR-10 Product Based Small (3 Inch) with Price and Qty", "SR-10 A Product Based 3 inch with Price and Qty (With full Product Name)", "SR-11 Standard (5 Inch) with customer ledger", "SR-12 Standard (5 Inch) with Product Discount", empty,
						"SR-14 Standard (5 inch) with Category", "SR-15 Full Page (A4) with Customer Ledger & Tenders", empty2, "SR-17 Standard (A4) with Product Discount Percentage and customer ledger", empty3, empty9, "SR-19 Small (3 Inch) with Promo points LC", "SR-19 A 3 inch with Promo points LC (With full Product Name)", "XR-01 Text Receipt for South Africa", "XR-02 Fiscal Print",
						"XR-03 Tax Receipt for Malaysia", "XR-04 3 inch Dual Receipt For Malaysia", "XR-04 A 3 inch Dual receipt For Malaysia (With full Product Name)", "SR-20 Standard (5 Inch) with Price and Qty-Urdu", "SR-21 Small (3 Inch) with Price, Qty and without Tax", "SR-21 A 3 inch with Price, Qty and without Tax (With full Product Name)", "SR-22 (3 Inch) with Price and Qty (Arabic)", "SR-22 A 3 inch Arabic with Price and Qty (With full Product Name)", "SR-23 Small (3 inch) with Product Discount-Urdu (With full Product Name)", "SR-24 Small (3 Inch) with Price and Qty (Wholesale)",
						"SR-25 Small (3 Inch) with Price and Qty (Touch POS)", "SR-26 Standard (A4) with Batch No. and Expiry Date (Wholesale)", "SR-27 Small (3 inch) with Discounted Price", empty4, "SR-29 Standard (5 Inch) with Product Discount Percentage, Tenders & Tag Price", empty5, empty6, "SR-32 Small (3 Inch) with Product Discount & Customer Ledger", "SR-33 A4 with Customer Ledger, Tenders & Tag Price", empty7,
						empty8, empty10, empty11, empty12, empty13
					});
				}
				else
				{
					cmbInvoice.Items.AddRange(new object[41]
					{
						"SR-01 Custom Receipt", "SR-02 SS Receipt", "SR-03 Small (3 Inch)", "SR-04 Small (3 Inch) with Price and Qty", "SR-05 Small (3 Inch) with Price and Qty (Tax %)", "SR-06 Small (3 inch) with Product Discount", "SR-07 Small (3 inch) with Price and Qty-Urdu", "SR-08 Small (3 Inch) text Receipt", "SR-09 3 inch Receipt with price,Qty & Tenders", "SR-10 Product Based Small (3 Inch) with Price and Qty",
						"SR-11 Standard (5 Inch) with customer ledger", "SR-12 Standard (5 Inch) with Product Discount", empty, "SR-14 Standard (5 inch) with Category", "SR-15 Full Page (A4) with Customer Ledger & Tenders", empty2, "SR-17 Standard (A4) with Product Discount Percentage and customer ledger", empty3, "SR-19 Small (3 Inch) with Promo points LC", "XR-01 Text Receipt for South Africa",
						"XR-02 Fiscal Print", "XR-03 Tax Receipt for Malaysia", "XR-04 3 inch Dual Receipt For Malaysia", "SR-20 Standard (5 Inch) with Price and Qty-Urdu", "SR-21 Small (3 Inch) with Price, Qty and without Tax", "SR-22 (3 Inch) with Price and Qty (Arabic)", "SR-24 Small (3 Inch) with Price and Qty (Wholesale)", "SR-25 Small (3 Inch) with Price and Qty (Touch POS)", "SR-26 Standard (A4) with Batch No. and Expiry Date (Wholesale)", "SR-27 Small (3 inch) with Discounted Price",
						empty4, "SR-29 Standard (5 Inch) with Product Discount Percentage, Tenders & Tag Price", empty5, empty6, "SR-32 Small (3 Inch) with Product Discount & Customer Ledger", "SR-33 A4 with Customer Ledger, Tenders & Tag Price", empty7, empty10, empty11, empty12,
						empty13
					});
					SecInvoiceType.Items.AddRange(new object[41]
					{
						"SR-01 Custom Receipt", "SR-02 SS Receipt", "SR-03 Small (3 Inch)", "SR-04 Small (3 Inch) with Price and Qty", "SR-05 Small (3 Inch) with Price and Qty (Tax %)", "SR-06 Small (3 inch) with Product Discount", "SR-07 Small (3 inch) with Price and Qty-Urdu", "SR-08 Small (3 Inch) text Receipt", "SR-09 3 inch Receipt with price,Qty & Tenders", "SR-10 Product Based Small (3 Inch) with Price and Qty",
						"SR-11 Standard (5 Inch) with customer ledger", "SR-12 Standard (5 Inch) with Product Discount", empty, "SR-14 Standard (5 inch) with Category", "SR-15 Full Page (A4) with Customer Ledger & Tenders", empty2, "SR-17 Standard (A4) with Product Discount Percentage and customer ledger", empty3, "SR-19 Small (3 Inch) with Promo points LC", "XR-01 Text Receipt for South Africa",
						"XR-02 Fiscal Print", "XR-03 Tax Receipt for Malaysia", "XR-04 3 inch Dual Receipt For Malaysia", "SR-20 Standard (5 Inch) with Price and Qty-Urdu", "SR-21 Small (3 Inch) with Price, Qty and without Tax", "SR-22 (3 Inch) with Price and Qty (Arabic)", "SR-24 Small (3 Inch) with Price and Qty (Wholesale)", "SR-25 Small (3 Inch) with Price and Qty (Touch POS)", "SR-26 Standard (A4) with Batch No. and Expiry Date (Wholesale)", "SR-27 Small (3 inch) with Discounted Price",
						empty4, "SR-29 Standard (5 Inch) with Product Discount Percentage, Tenders & Tag Price", empty5, empty6, "SR-32 Small (3 Inch) with Product Discount & Customer Ledger", "SR-33 A4 with Customer Ledger, Tenders & Tag Price", empty7, empty10, empty11, empty12,
						empty13
					});
				}
				InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
				int num = PrinterSettings.InstalledPrinters.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					cmbPrinter.Items.Add(PrinterSettings.InstalledPrinters[num2].ToString());
					SecPrinterName.Items.Add(PrinterSettings.InstalledPrinters[num2].ToString());
					num2++;
				}
				object instance = new PrinterSettings();
				cmbPrinter.SelectedItem = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PrinterName", new object[0], null, null, null));
				SecPrinterName.SelectedItem = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PrinterName", new object[0], null, null, null));
				DataTable dataTable = invoicePageSettingsDal.GetAll().Copy();
				if (dataTable.Rows.Count <= 0)
				{
					LinkLabel1.Visible = false;
					return;
				}
				cmbComputers.DisplayMember = dataTable.Columns[1].ColumnName;
				if (!PrinterInstalled())
				{
					ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPrinterInstall"), MessageBoxDefaultButton.Button1);
				}
				cmbComputers.ValueMember = dataTable.Columns[0].ColumnName;
				cmbComputers.DataSource = dataTable;
				if (global::Utility.Utility.blnIsLoyaltyClubOn)
				{
					int index = cmbInvoice.Items.IndexOf("SR-04 Small (3 Inch) with Price and Qty");
					cmbInvoice.Items.RemoveAt(index);
					SecInvoiceType.Items.RemoveAt(index);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowFullProductNameOnReceipts").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FBRIntegration, "TRUE", TextCompare: false) == 0)
						{
							int index2 = cmbInvoice.Items.IndexOf("SR-04 A 3 inch with Price and Qty (With full Product Name)");
							cmbInvoice.Items.RemoveAt(index2);
							cmbInvoice.Items.Insert(index2, "SR-04 A 3 inch with Price and Qty LC (With full Product Name) (FBR)");
							SecInvoiceType.Items.RemoveAt(index2);
							SecInvoiceType.Items.Insert(index2, "SR-04 A 3 inch with Price and Qty LC (With full Product Name) (FBR)");
						}
						else
						{
							int index2 = cmbInvoice.Items.IndexOf("SR-04 A 3 inch with Price and Qty (With full Product Name)");
							cmbInvoice.Items.RemoveAt(index2);
							cmbInvoice.Items.Insert(index2, "SR-04 A 3 inch with Price and Qty LC (With full Product Name)");
							SecInvoiceType.Items.RemoveAt(index2);
							SecInvoiceType.Items.Insert(index2, "SR-04 A 3 inch with Price and Qty LC (With full Product Name)");
						}
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FBRIntegration, "TRUE", TextCompare: false) == 0)
					{
						cmbInvoice.Items.Insert(index, "SR-04 Small (3 Inch) with Price and Qty LC (FBR)");
						SecInvoiceType.Items.Insert(index, "SR-04 Small (3 Inch) with Price and Qty LC (FBR)");
					}
					else
					{
						cmbInvoice.Items.Insert(index, "SR-04 Small (3 Inch) with Price and Qty LC");
						SecInvoiceType.Items.Insert(index, "SR-04 Small (3 Inch) with Price and Qty LC");
					}
					index = cmbInvoice.Items.IndexOf("SR-12 Standard (5 Inch) with Product Discount");
					cmbInvoice.Items.RemoveAt(index);
					cmbInvoice.Items.Insert(index, "SR-12 Standard (5 Inch) with Product Discount LC");
					index = SecInvoiceType.Items.IndexOf("SR-12 Standard (5 Inch) with Product Discount");
					SecInvoiceType.Items.RemoveAt(index);
					SecInvoiceType.Items.Insert(index, "SR-12 Standard (5 Inch) with Product Discount LC");
					index = cmbInvoice.Items.IndexOf("SR-09 3 inch Receipt with price,Qty & Tenders");
					cmbInvoice.Items.RemoveAt(index);
					cmbInvoice.Items.Insert(index, "SR-09 3 inch Receipt with price,Qty & Tenders LC");
					index = SecInvoiceType.Items.IndexOf("SR-09 3 inch Receipt with price,Qty & Tenders");
					SecInvoiceType.Items.RemoveAt(index);
					SecInvoiceType.Items.Insert(index, "SR-09 3 inch Receipt with price,Qty & Tenders LC");
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowFullProductNameOnReceipts").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						int index2 = cmbInvoice.Items.IndexOf("SR-09 A 3 inch Receipt with price,Qty and Tenders (With full Product Name)");
						cmbInvoice.Items.RemoveAt(index2);
						cmbInvoice.Items.Insert(index2, "SR-09 A 3 inch Receipt with price,Qty & Tenders LC (With full Product Name)");
						index2 = SecInvoiceType.Items.IndexOf("SR-09 A 3 inch Receipt with price,Qty and Tenders (With full Product Name)");
						SecInvoiceType.Items.RemoveAt(index2);
						SecInvoiceType.Items.Insert(index2, "SR-09 A 3 inch Receipt with price,Qty & Tenders LC (With full Product Name)");
					}
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToUpper(), "FALSE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation"), string.Empty, TextCompare: false) == 0))
					{
						index = cmbInvoice.Items.IndexOf("SR-19 Small (3 Inch) with Promo points LC");
						cmbInvoice.Items.RemoveAt(index);
						index = SecInvoiceType.Items.IndexOf("SR-19 Small (3 Inch) with Promo points LC");
						SecInvoiceType.Items.RemoveAt(index);
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowFullProductNameOnReceipts").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
						{
							int index2 = cmbInvoice.Items.IndexOf("SR-19 A 3 inch with Promo points LC (With full Product Name)");
							cmbInvoice.Items.RemoveAt(index2);
							index2 = SecInvoiceType.Items.IndexOf("SR-19 A 3 inch with Promo points LC (With full Product Name)");
							SecInvoiceType.Items.RemoveAt(index2);
						}
					}
				}
				else
				{
					int index3 = cmbInvoice.Items.IndexOf("SR-19 Small (3 Inch) with Promo points LC");
					cmbInvoice.Items.RemoveAt(index3);
					index3 = SecInvoiceType.Items.IndexOf("SR-19 Small (3 Inch) with Promo points LC");
					SecInvoiceType.Items.RemoveAt(index3);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowFullProductNameOnReceipts").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
					{
						int index4 = cmbInvoice.Items.IndexOf("SR-19 A 3 inch with Promo points LC (With full Product Name)");
						cmbInvoice.Items.RemoveAt(index4);
						index4 = SecInvoiceType.Items.IndexOf("SR-19 A 3 inch with Promo points LC (With full Product Name)");
						SecInvoiceType.Items.RemoveAt(index4);
					}
				}
				int num5 = 0;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public bool PrinterInstalled(string Condition = "")
	{
		InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
		DataTable dataTable = invoicePageSettingsDal.GetAll(Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToString(), "", TextCompare: false) == 0, Environment.MachineName.ToString(), Condition.ToString()))).Copy();
		checked
		{
			if (dataTable.Rows.Count > 0)
			{
				int num = 0;
				int num2 = PrinterSettings.InstalledPrinters.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["InvoicePrinterName"].ToString(), PrinterSettings.InstalledPrinters[num3].ToString(), TextCompare: false) == 0)
					{
						num = 1;
					}
					num3++;
				}
				if (num == 0)
				{
					return false;
				}
				return true;
			}
			bool result = default(bool);
			return result;
		}
	}

	public void FillModel(string Condition = "")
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

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
			DataTable dataTable = invoicePageSettingsDal.GetAll(Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition.ToString(), "", TextCompare: false) == 0, Environment.MachineName.ToString(), Condition.ToString()))).Copy();
			if (dataTable.Rows.Count > 0)
			{
				cmbPrinter.Text = dataTable.Rows[0]["InvoicePrinterName"].ToString();
				SecInvoiceType.Text = dataTable.Rows[0]["Sec_InvoiceType"].ToString();
				cmbInvoice.Text = dataTable.Rows[0]["InvoiceType"].ToString();
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-37 Small (3 inch) Customer Designed Receipt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-37 Small (3 inch) Customer Designed Receipt (FBR)", TextCompare: false) == 0))
				{
					GroupBox2.Visible = false;
					GroupBox3.Visible = false;
					GroupBox4.Visible = false;
					btnMovetoCustom.Visible = false;
					btnBrowseLogo.Visible = false;
					PictureBoxLogo.Visible = false;
					GotoReceiptDesignerLinkLabel.Visible = true;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SecInvoiceType.Text, "SR-37 Small (3 inch) Customer Designed Receipt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SecInvoiceType.Text, "SR-37 Small (3 inch) Customer Designed Receipt (FBR)", TextCompare: false) == 0))
				{
					GroupBox4.Visible = false;
					GroupBox6.Visible = false;
					GroupBox7.Visible = false;
					SecBtnBrowseLogo.Visible = false;
					SecPictureBoxLogo.Visible = false;
					SecGotoReceiptDesignerLinkLabel.Visible = true;
				}
				txtHeight.Value = new decimal(Conversion.Val(dataTable.Rows[0]["InvoiceHeight"].ToString()));
				txtWidth.Value = new decimal(Conversion.Val(dataTable.Rows[0]["InvoiceWidth"].ToString()));
				txtTop.Value = new decimal(Conversion.Val(dataTable.Rows[0]["TopMargin"].ToString()));
				txtBottom.Value = new decimal(Conversion.Val(dataTable.Rows[0]["BottomMargin"].ToString()));
				txtRight.Value = new decimal(Conversion.Val(dataTable.Rows[0]["RightMargin"].ToString()));
				txtLeft.Value = new decimal(Conversion.Val(dataTable.Rows[0]["LeftMargin"].ToString()));
				SelectedPrinter = dataTable.Rows[0]["InvoiceType"].ToString();
				InvoiceHeight = Conversions.ToString(Conversion.Val(dataTable.Rows[0]["InvoiceHeight"].ToString()));
				InvoiceWidth = Conversions.ToString(Conversion.Val(dataTable.Rows[0]["InvoiceWidth"].ToString()));
				SecPrinterName.Text = dataTable.Rows[0]["Sec_InvoicePrinterName"].ToString();
				SecTxtHeight.Value = new decimal(Conversion.Val(dataTable.Rows[0]["Sec_InvoiceHeight"].ToString()));
				SecTxtWidth.Value = new decimal(Conversion.Val(dataTable.Rows[0]["Sec_InvoiceWidth"].ToString()));
				SecTxtTop.Value = new decimal(Conversion.Val(dataTable.Rows[0]["Sec_TopMargin"].ToString()));
				SecTxtBottom.Value = new decimal(Conversion.Val(dataTable.Rows[0]["Sec_BottomMargin"].ToString()));
				SecTxtRight.Value = new decimal(Conversion.Val(dataTable.Rows[0]["Sec_RightMargin"].ToString()));
				SecTxtLeft.Value = new decimal(Conversion.Val(dataTable.Rows[0]["Sec_LeftMargin"].ToString()));
			}
			else
			{
				ReSetControls();
			}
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			bool result = default(bool);
			return result;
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0)
			{
				object instance = new PrinterSettings();
				cmbPrinter.SelectedItem = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PrinterName", new object[0], null, null, null));
				cmbInvoice.SelectedIndex = 1;
			}
			if (cmbInvoice.SelectedIndex == 0)
			{
				txtHeight.Value = 6m;
				txtWidth.Value = 4m;
			}
			else if (cmbInvoice.SelectedIndex == 1)
			{
				txtHeight.Value = 5m;
				txtWidth.Value = 3m;
			}
			else if (cmbInvoice.SelectedIndex == 2)
			{
				txtHeight.Value = 6m;
				txtWidth.Value = 4m;
			}
			else if (cmbInvoice.SelectedIndex == 3)
			{
				txtHeight.Value = 11m;
				txtWidth.Value = 8.5m;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("BussinessType").ToUpper(), "Pharmacy".ToUpper(), TextCompare: false) == 0)
			{
				cmbInvoice.SelectedIndex = 6;
			}
			txtTop.Value = 0.1m;
			txtBottom.Value = 0.1m;
			txtRight.Value = 0.1m;
			txtLeft.Value = 0.1m;
			txtTop.Update();
			txtBottom.Update();
			txtRight.Update();
			txtLeft.Update();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	public bool Save(string Condition = "")
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				EnableIndex = false;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				EnableIndex = true;
				if (dialogResult == DialogResult.Yes)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvoiceSetToComp"));
				}
			}
			if (dialogResult == DialogResult.Yes)
			{
				InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
				string empty = string.Empty;
				empty = "UPDATE    tblComputerList  SET              InvoicePrinterName ='" + cmbPrinter.Text.ToString().Replace("'", "''") + "', InvoiceType ='" + cmbInvoice.Text.ToString().Replace("'", "''") + "', TopMargin =" + Conversions.ToString(txtTop.Value) + ", BottomMargin =" + Conversions.ToString(txtBottom.Value) + ", LeftMargin =" + Conversions.ToString(txtLeft.Value) + ", RightMargin =" + Conversions.ToString(txtRight.Value) + ", InvoiceHeight =" + Conversions.ToString(txtHeight.Value) + ", InvoiceWidth =" + Conversions.ToString(txtWidth.Value) + "  , Sec_InvoicePrinterName ='" + SecPrinterName.Text.ToString().Replace("'", "''") + "', Sec_InvoiceType ='" + SecInvoiceType.Text.ToString().Replace("'", "''") + "', Sec_TopMargin =" + Conversions.ToString(SecTxtTop.Value) + ", Sec_BottomMargin =" + Conversions.ToString(SecTxtBottom.Value) + ", Sec_LeftMargin =" + Conversions.ToString(SecTxtLeft.Value) + ", Sec_RightMargin =" + Conversions.ToString(SecTxtRight.Value) + ", Sec_InvoiceHeight =" + Conversions.ToString(SecTxtHeight.Value) + ", Sec_InvoiceWidth =" + Conversions.ToString(SecTxtWidth.Value) + "  WHERE     (computer_name = '" + Environment.MachineName + "') ";
				if (invoicePageSettingsDal.Save(empty))
				{
					GetAllRecords();
					SQLReportUtils sQLReportUtils = new SQLReportUtils();
					sQLReportUtils.SetInvoiceVariables();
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
		try
		{
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmDefArea_Activated(object sender, EventArgs e)
	{
	}

	private void frmDefArea_Resize(object sender, EventArgs e)
	{
	}

	private void frmDefArea_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			DataTable dataTable = new DALReports().GetDataTable("select distinct (size) from tblSalesInvoices");
			if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
			{
				cmbInvoiceSize.SelectedIndexChanged -= cmbInvoiceSize_SelectedIndexChanged;
				DataRow dataRow = dataTable.NewRow();
				dataRow["size"] = "--Select any value--";
				dataTable.Rows.InsertAt(dataRow, 0);
				cmbInvoiceSize.DisplayMember = "size";
				cmbInvoiceSize.ValueMember = "size";
				cmbInvoiceSize.DataSource = dataTable;
				cmbInvoiceSize.SelectedIndexChanged += cmbInvoiceSize_SelectedIndexChanged;
			}
			FillCombos();
			TabPgPrintSetup.Text = TabPgPrintSetup.Text + " " + Environment.MachineName.ToString();
			GetAllRecords();
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports\\Sales Reports\\Sales Invoices\\logo.jpg");
			if (File.Exists(text))
			{
				PictureBoxLogo.SizeMode = PictureBoxSizeMode.AutoSize;
				PictureBoxLogo.ImageLocation = text;
			}
			string text2 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports\\Sales Reports\\Sales Invoices\\SecondryLogo\\logo.jpg");
			if (File.Exists(text2))
			{
				SecPictureBoxLogo.SizeMode = PictureBoxSizeMode.AutoSize;
				SecPictureBoxLogo.ImageLocation = text2;
			}
			LinkLabel5.LinkVisited = true;
			InitialInvoiceSelectionFromDB();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefArea_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control)
			{
				txtTop.Focus();
			}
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				GetAllRecords();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Receipt Page Setup");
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				GetAllRecords();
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
		finally
		{
			mobjModel = null;
		}
	}

	private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		if (cmbComputers.Visible)
		{
			cmbComputers.Visible = false;
			LinkLabel3.Visible = false;
		}
		else
		{
			cmbComputers.Visible = true;
			LinkLabel3.Visible = true;
		}
	}

	private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		ResetDefaults();
	}

	public void ResetDefaults(string Condition = "All")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "All", TextCompare: false) == 0)
			{
				object instance = new PrinterSettings();
				cmbPrinter.SelectedItem = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PrinterName", new object[0], null, null, null));
				cmbInvoice.SelectedIndex = 2;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-01 Custom Receipt", TextCompare: false) == 0)
			{
				txtHeight.Value = 6m;
				txtWidth.Value = 4m;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-02 SS Receipt", TextCompare: false) == 0)
			{
				txtHeight.Value = 5m;
				txtWidth.Value = 3m;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-03 Small (3 Inch)", TextCompare: false) == 0)
			{
				txtHeight.Value = 11m;
				txtWidth.Value = 3.2m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-03 A 3 inch (With full Product Name)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-03 A 3 inch", TextCompare: false) == 0))
			{
				txtHeight.Value = 11m;
				txtWidth.Value = 3.2m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-04 Small (3 Inch) with Price and Qty", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-04 Small (3 Inch) with Price and Qty LC", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-04 Small (3 Inch) with Price and Qty LC (FBR)", TextCompare: false) == 0))
			{
				txtHeight.Value = 11m;
				txtWidth.Value = 3.2m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-04 A 3 inch with Price and Qty (With full Product Name)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-04 A 3 inch with Price and Qty", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-04 A 3 inch with Price and Qty LC (With full Product Name)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-04 A 3 inch with Price and Qty LC (With full Product Name) (FBR)", TextCompare: false) == 0))
			{
				txtHeight.Value = 7.45m;
				txtWidth.Value = 5m;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-05 Small (3 Inch) with Price and Qty (Tax %)", TextCompare: false) == 0)
			{
				txtHeight.Value = 6.86m;
				txtWidth.Value = 5m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-05 A 3 inch with Price and Qty (Tax%) (With full Product Name)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-05 A 3 inch with Price and Qty (Tax%)", TextCompare: false) == 0))
			{
				txtHeight.Value = 6.86m;
				txtWidth.Value = 5m;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-06 Small (3 inch) with Product Discount", TextCompare: false) == 0)
			{
				txtHeight.Value = 7.32m;
				txtWidth.Value = 6.39m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-06 A 3 inch with Product Discount (With full Product Name)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-06 A 3 inch with Product Discount", TextCompare: false) == 0))
			{
				txtHeight.Value = 7.32m;
				txtWidth.Value = 6.39m;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-07 Small (3 inch) with Price and Qty-Urdu", TextCompare: false) == 0)
			{
				txtHeight.Value = 5.75m;
				txtWidth.Value = 7.25m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-07 A 3 inch with Price and Qty-Urdu (With full Product Name)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-07 A 3 inch with Price and Qty-Urdu", TextCompare: false) == 0))
			{
				txtHeight.Value = 6m;
				txtWidth.Value = 8m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-09 A 3 inch Receipt with price,Qty and Tenders (With full Product Name)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-09 A 3 inch Receipt with price,Qty and Tenders", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-09 3 inch Receipt with price,Qty & Tenders LC", TextCompare: false) == 0))
			{
				txtHeight.Value = 11m;
				txtWidth.Value = 3m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-10 A Product Based 3 inch with Price and Qty (With full Product Name)", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-10 A Product Based 3 inch with Price and Qty", TextCompare: false) == 0))
			{
				txtHeight.Value = 11m;
				txtWidth.Value = 3.2m;
			}
			else if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-19 Small (3 Inch) with Promo points LC", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "SR-19 A 3 inch with Promo points LC (With full Product Name)", TextCompare: false) == 0))
			{
				txtHeight.Value = 11m;
				txtWidth.Value = 3.2m;
			}
			if (cmbInvoice.Text == null)
			{
				cmbInvoice.SelectedIndex = 4;
			}
			if (!string.IsNullOrEmpty(SelectedPrinter) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, SelectedPrinter, TextCompare: false) == 0)
			{
				if (!string.IsNullOrEmpty(InvoiceHeight))
				{
					txtHeight.Value = Conversions.ToDecimal(InvoiceHeight);
				}
				else
				{
					txtHeight.Value = 6.5m;
				}
				if (!string.IsNullOrEmpty(InvoiceWidth))
				{
					txtWidth.Value = Conversions.ToDecimal(InvoiceWidth);
				}
				else
				{
					txtWidth.Value = 3.2m;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbInvoice_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (!EnableIndex)
			{
				return;
			}
			ResetDefaults("Invoice");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
		try
		{
			PicBxInvoicePreview.Image = null;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.SelectedValue.ToString(), "SR-37 Small (3 inch) Customer Designed Receipt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.SelectedValue.ToString(), "SR-37 Small (3 inch) Customer Designed Receipt (FBR)", TextCompare: false) == 0))
			{
				GroupBox2.Visible = false;
				GroupBox3.Visible = false;
				GroupBox4.Visible = false;
				btnMovetoCustom.Visible = false;
				btnBrowseLogo.Visible = false;
				PictureBoxLogo.Visible = false;
				GotoReceiptDesignerLinkLabel.Visible = true;
				return;
			}
			GroupBox2.Visible = true;
			GroupBox3.Visible = true;
			GroupBox4.Visible = true;
			btnMovetoCustom.Visible = true;
			btnBrowseLogo.Visible = true;
			PictureBoxLogo.Visible = true;
			GotoReceiptDesignerLinkLabel.Visible = false;
			string text = Application.StartupPath + "\\Reports\\Print Preview";
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (directoryInfo.Exists)
			{
				string text2 = cmbInvoice.SelectedValue.ToString();
				PicBxInvoicePreview.Image = Image.FromFile(text + "\\" + text2 + ".JPG");
			}
			else
			{
				directoryInfo.Create();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Console.WriteLine(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbComputers_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!cmbComputers.Visible)
		{
			return;
		}
		try
		{
			GetAllRecords(cmbComputers.Text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnMovetoCustom_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMoveInvoicetoCustome"), MessageBoxDefaultButton.Button2);
		if (dialogResult == DialogResult.Yes && File.Exists(Application.StartupPath + "\\Reports\\Sales Reports\\rptSaleInvoice.rdlc"))
		{
			File.Copy(Application.StartupPath + "\\Reports\\Sales Reports\\rptSaleInvoice.rdlc", Application.StartupPath + "\\Reports\\Sales Reports\\rptSaleInvoice_Temp.rdlc", overwrite: true);
			string text = "";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-03 Small (3 Inch)", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptInvoice3Inch.rdlc";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-04 Small (3 Inch) with Price and Qty", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptInvoice3InchWithPriceQty.rdlc";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-11 Standard (5 Inch)", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptInvoice5Inch.rdlc";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-12 Standard (5 Inch) with Product Discount", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptInvoice5InchWithDisc.rdlc";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-15 Full page (A4)", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptInvoiceA4.rdlc";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-16 Full page (A4) with Product Discount", TextCompare: false) == 0)
			{
				text = "Sales Invoices\\rptInvoiceA4WithDisc.rdlc";
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0)
			{
				File.Copy(Application.StartupPath + "\\Reports\\Sales Reports\\" + text + "", Application.StartupPath + "\\Reports\\Sales Reports\\rptSaleInvoice.rdlc", overwrite: true);
			}
			else
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageReportSelection"));
			}
		}
	}

	private void frmIvoicePageSettings_LocationChanged(object sender, EventArgs e)
	{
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

	private void frmIvoicePageSettings_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void SecInvoiceType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (!EnableIndex)
			{
				return;
			}
			ResetDefaults("Invoice");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message);
			ProjectData.ClearProjectError();
		}
		try
		{
			PicBxInvoicePreview.Image = null;
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SecInvoiceType.SelectedItem.ToString(), "SR-37 Small (3 inch) Customer Designed Receipt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SecInvoiceType.SelectedItem.ToString(), "SR-37 Small (3 inch) Customer Designed Receipt (FBR)", TextCompare: false) == 0))
			{
				GroupBox4.Visible = false;
				GroupBox6.Visible = false;
				GroupBox7.Visible = false;
				btnMovetoCustom.Visible = false;
				SecBtnBrowseLogo.Visible = false;
				SecPictureBoxLogo.Visible = false;
				SecGotoReceiptDesignerLinkLabel.Visible = true;
				return;
			}
			GroupBox4.Visible = true;
			GroupBox6.Visible = true;
			GroupBox7.Visible = true;
			btnMovetoCustom.Visible = true;
			SecBtnBrowseLogo.Visible = true;
			SecPictureBoxLogo.Visible = true;
			SecGotoReceiptDesignerLinkLabel.Visible = false;
			string text = Application.StartupPath + "\\Reports\\Print Preview";
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			if (directoryInfo.Exists)
			{
				string text2 = SecInvoiceType.SelectedItem.ToString();
				PicBxInvoicePreview.Image = null;
				PicBxInvoicePreview.Image = Image.FromFile(text + "\\" + text2 + ".JPG");
			}
			else
			{
				directoryInfo.Create();
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			Console.WriteLine(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void SecBtnBrowseLogo_Click(object sender, EventArgs e)
	{
		try
		{
			string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports\\Sales Reports\\Sales Invoices\\SecondryLogo");
			ofdInvoiceLogo.FileName = "";
			if (Directory.Exists(text))
			{
				ofdInvoiceLogo.InitialDirectory = text;
			}
			else
			{
				ofdInvoiceLogo.InitialDirectory = "@C:\\";
				Directory.CreateDirectory(text);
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
				SecPictureBoxLogo.SizeMode = PictureBoxSizeMode.AutoSize;
				SecPictureBoxLogo.ImageLocation = Path.Combine(text, "Logo.jpg");
			}
			else if (File.Exists(Path.Combine(text, "Logo.jpg")))
			{
				SecPictureBoxLogo.ImageLocation = Path.Combine(text, "Logo.jpg");
			}
			else
			{
				SecPictureBoxLogo.Image = null;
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

	private void LinkLabel4_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		SecondryGroupBox.Visible = true;
		LinkLabel4.LinkVisited = true;
		PrimaryGroupBox.Visible = false;
		LinkLabel5.LinkVisited = false;
		GroupBox4.Text = "Secondary Receipt Preview";
		SecInvoiceType_SelectedIndexChanged(null, null);
	}

	private void LinkLabel5_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		LinkLabel4.LinkVisited = false;
		PrimaryGroupBox.Visible = true;
		LinkLabel5.LinkVisited = true;
		cmbInvoice_SelectedIndexChanged(null, null);
		GroupBox4.Text = "Primary Receipt Preview";
	}

	private void GotoReceiptDesignerLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		MDIParent1 mDIParent = default(MDIParent1);
		foreach (Form openForm in Application.OpenForms)
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
			{
				mDIParent = (MDIParent1)openForm;
				break;
			}
		}
		mDIParent.ShowForm(MyProject.Forms.frmCustomReceiptDesigner);
	}

	private void cmbInvoice_MouseHover(object sender, EventArgs e)
	{
		string text = string.Empty;
		if (cmbInvoice.SelectedValue != null)
		{
			text = cmbInvoice.SelectedValue.ToString();
		}
		if (!string.IsNullOrEmpty(text))
		{
			string caption = "";
			switch (text)
			{
			case "SR-01 Custom Receipt":
				caption = "rptSaleInvoice.rdlc";
				break;
			case "SR-02 SS Receipt":
				caption = "rptInvoice.rpt";
				break;
			case "SR-03 Small (3 Inch) (FBR)":
				caption = "rptInvoice3Inch.rdlc";
				break;
			case "SR-03 Small (3 Inch)":
				caption = "rptInvoice3Inch.rdlc";
				break;
			case "SR-03 A 3 inch (With full Product Name)":
				caption = "rptInvoice3Inch (With full Product Name).rdlc";
				break;
			case "SR-04 Small (3 Inch) with Price and Qty":
				caption = "rptInvoice3InchWithPriceQty.rdlc";
				break;
			case "SR-04 Small (3 Inch) with Price and Qty LC":
				caption = "rptInvoice3InchWithPriceQtyLC.rdlc";
				break;
			case "SR-04 A 3 inch with Price and Qty LC (With full Product Name)":
				caption = "rptInvoice3InchWithPriceQtyLC (With full Product Name).rdlc";
				break;
			case "SR-04 A 3 inch with Price and Qty (With full Product Name)":
				caption = "rptInvoice3InchWithPriceQty (With full Product Name).rdlc";
				break;
			case "SR-05 Small (3 Inch) with Price and Qty (Tax %)":
				caption = "rptInvoice3InchWithPriceQtyTax.rdlc";
				break;
			case "SR-05 A 3 inch with Price and Qty (Tax%) (With full Product Name)":
				caption = "rptInvoice3InchWithPriceQtyTax (With full Product Name).rdlc";
				break;
			case "SR-06 Small (3 inch) with Product Discount":
				caption = "rptinvoice3inchwithdiscount.rdlc";
				break;
			case "SR-06 A 3 inch with Product Discount (With full Product Name)":
				caption = "rptinvoice3inchwithdiscount (With full Product Name).rdlc";
				break;
			case "SR-07 Small (3 inch) with Price and Qty-Urdu":
				caption = "rptSaleInvoiceUrdu.rdlc";
				break;
			case "SR-07 A 3 inch with Price and Qty-Urdu (With full Product Name)":
				caption = "rptSaleInvoiceUrdu (With full Product Name).rdlc";
				break;
			case "SR-09 3 inch Receipt with price,Qty & Tenders LC":
				caption = "rptInvoice3InchWithPriceQtyTenderLC.rdlc";
				break;
			case "SR-09 A 3 inch Receipt with price,Qty & Tenders LC (With full Product Name)":
				caption = "rptInvoice3InchWithPriceQtyTenderLC (With full Product Name).rdlc";
				break;
			case "SR-09 3 inch Receipt with price,Qty & Tenders":
				caption = "3inchinvoicePriceandQtywithTenderSummary.rdlc";
				break;
			case "SR-09 A 3 inch Receipt with price,Qty and Tenders (With full Product Name)":
				caption = "3inchinvoicePriceandQtywithTenderSummary (With full Product Name).rdlc";
				break;
			case "SR-10 Product Based Small (3 Inch) with Price and Qty":
				caption = "rptInvoice3InchWithPriceQty(Product Based).rdlc";
				break;
			case "SR-10 A Product Based 3 inch with Price and Qty (With full Product Name)":
				caption = "rptInvoice3InchWithPriceQty(Product Based) (With full Product Name).rdlc";
				break;
			case "SR-11 Standard (5 Inch) with customer ledger":
				caption = "rptInvoice5Inch.rdlc";
				break;
			case "SR-12 Standard (5 Inch) with Product Discount":
				caption = "rptInvoice5InchWithDisc.rdlc";
				break;
			case "SR-12 Standard (5 Inch) with Product Discount LC":
				caption = "rptInvoice5InchWithDisc_LC.rdlc";
				break;
			case "SR-13 Standard (5 Inch) with Product Discount Percentage & Tenders (FBR) with Product Discount":
				caption = "rptInvoice5InchWithDiscPercnt.rdlc";
				break;
			case "SR-13 Standard (5 Inch) with Product Discount Percentage & Tenders":
				caption = "rptInvoice5InchWithDiscPercnt.rdlc";
				break;
			case "SR-14 Standard (5 inch) with Category":
				caption = "wholeSalesInvoice5Inch.rdlc";
				break;
			case "SR-15 Full Page (A4) with Customer Ledger & Tenders":
				caption = "rptInvoiceA4.rdlc";
				break;
			case "SR-16 Full page (A4) with Product Discount and customer ledger (FBR)":
				caption = "rptInvoiceA4WithDisc.rdlc";
				break;
			case "SR-16 Full page (A4) with Product Discount and customer ledger":
				caption = "rptInvoiceA4WithDisc.rdlc";
				break;
			case "SR-17 Standard (A4) with Product Discount Percentage and customer ledger":
				caption = "rptInvoiceA4WithDiscPercnt.rdlc";
				break;
			case "SR-18 Small (3 Inch) with Tag Price and Qty (FBR)":
				caption = "rptInvoice3InchWithPriceQtyTax_WithTagPrice.rdlc";
				break;
			case "SR-18 Small (3 Inch) with Tag Price and Qty":
				caption = "rptInvoice3InchWithPriceQtyTax_WithTagPrice.rdlc";
				break;
			case "SR-18 A (3 Inch) with Tag Price and Qty (With full Product Name) (FBR)":
				caption = "rptInvoice3InchWithPriceQtyTax_WithTagPrice (With full Product Name).rdlc";
				break;
			case "SR-18 A (3 Inch) with Tag Price and Qty (With full Product Name)":
				caption = "rptInvoice3InchWithPriceQtyTax_WithTagPrice (With full Product Name).rdlc";
				break;
			case "SR-19 Small (3 Inch) with Promo points LC":
				caption = "rptInvoice3InchWithPromoPointsLC.rdlc";
				break;
			case "SR-19 A 3 inch with Promo points LC (With full Product Name)":
				caption = "rptInvoice3InchWithPromoPointsLC (With full Product Name).rdlc";
				break;
			case "XR-03 Tax Receipt for Malaysia":
				caption = "rptTaxInvoice3inchforMalaysia.rdlc";
				break;
			case "XR-04 3 inch Dual Receipt For Malaysia":
				caption = "3inchDualInvoiceForMalaysia.rdlc";
				break;
			case "XR-04 A 3 inch Dual receipt For Malaysia (With full Product Name)":
				caption = "3inchDualInvoiceForMalaysia (With full Product Name).rdlc";
				break;
			case "SR-20 Standard (5 Inch) with Price and Qty-Urdu":
				caption = "rptInvoice5InchWithPriceQty-Urdu.rdlc";
				break;
			case "SR-21 Small (3 Inch) with Price, Qty and without Tax":
				caption = "rptInvoice3InchWithPriceQty_WithTagPrice.rdlc";
				break;
			case "SR-21 A 3 inch with Price, Qty and without Tax (With full Product Name)":
				caption = "rptInvoice3InchWithPriceQty_WithTagPrice (With full Product Name).rdlc";
				break;
			case "SR-22 (3 Inch) with Price and Qty (Arabic)":
				caption = "rptinvoice3inchPriceandQtyArabic.rdlc";
				break;
			case "SR-22 A 3 inch Arabic with Price and Qty (With full Product Name)":
				caption = "rptinvoice3inchPriceandQtyArabic (With full Product Name).rdlc";
				break;
			case "SR-23 Small (3 inch) with Product Discount-Urdu (With full Product Name)":
				caption = "rptSaleInvoiceUrduWithProductDiscount(With full Product Name).rdlc";
				break;
			case "SR-24 Small (3 Inch) with Price and Qty (Wholesale)":
				caption = "rptInvoice3InchWithPricePackQty(WholeSale).rdlc";
				break;
			case "SR-25 Small (3 Inch) with Price and Qty (Touch POS)":
				caption = "rptInvoice3InchWithPriceQtyTax_WithTagPrice(New).rdlc";
				break;
			case "SR-26 Standard (A4) with Batch No. and Expiry Date (Wholesale)":
				caption = "rptInvoiceA4-WholeInvoice.rdlc";
				break;
			case "SR-27 Small (3 inch) with Discounted Price":
				caption = "rptinvoice3inchwithdiscountedPrice.rdlc";
				break;
			case "SR-28 Small (3 Inch) with Tag Price, Qty & Discount (FBR)":
				caption = "rptInvoice3InchWithTagPriceAndDiscount.rdlc";
				break;
			case "SR-28 Small (3 Inch) with Tag Price, Qty & Discount":
				caption = "rptInvoice3InchWithTagPriceAndDiscount.rdlc";
				break;
			case "SR-29 Standard (5 Inch) with Product Discount Percentage, Tenders & Tag Price":
				caption = "rptInvoice5InchWithDiscPercnt&Tagprice.rdlc";
				break;
			case "SR-30 Small (3 Inch) with Discount & Without Tag Price (FBR)":
				caption = "rptInvoice3InchWithoutTagPriceAndDiscount.rdlc";
				break;
			case "SR-30 Small (3 Inch) with Discount & Without Tag Price":
				caption = "rptInvoice3InchWithoutTagPriceAndDiscount.rdlc";
				break;
			case "SR-31 A4 with Product Discount, Customer Ledger & Tag Price (FBR)":
				caption = "rptInvoiceA4WithDisc&TagPrice.rdlc";
				break;
			case "SR-31 A4 with Product Discount, Customer Ledger & Tag Price":
				caption = "rptInvoiceA4WithDisc&TagPrice.rdlc";
				break;
			case "SR-32 Small (3 Inch) with Product Discount & Customer Ledger":
				caption = "rptinvoice3inchwithdiscountandCustomerLedger.rdlc";
				break;
			case "SR-33 A4 with Customer Ledger, Tenders & Tag Price":
				caption = "rptInvoiceA4WithCustomerLedgerTendersAndTagPrice.rdlc";
				break;
			case "SR-34 Small (3 Inch) with Item Wise Tax (FBR)":
				caption = "rptInvoice3InchWithPriceQtyTax_WithoutTagPrice.rdlc";
				break;
			case "SR-34 Small (3 Inch) with Item Wise Tax":
				caption = "rptInvoice3InchWithPriceQtyTax_WithoutTagPrice.rdlc";
				break;
			case "SR-34 A (3 Inch) with Item Wise Tax (With full Product Name) (FBR)":
				caption = "rptInvoice3InchWithPriceQtyTax_WithoutTagPrice (With full Product Name).rdlc";
				break;
			case "SR-34 A (3 Inch) with Item Wise Tax (With full Product Name)":
				caption = "rptInvoice3InchWithPriceQtyTax_WithoutTagPrice (With full Product Name).rdlc";
				break;
			case "SR-35 Small (3 Inch) with Tag Price, Qty, Disc and Tax (FBR)":
				caption = "rptInvoice3InchWithTagPriceQtyAndDiscount.rdlc";
				break;
			case "SR-35 Small (3 Inch) with Tag Price, Qty, Disc and Tax":
				caption = "rptInvoice3InchWithTagPriceQtyAndDiscount.rdlc";
				break;
			case "SR-36 Small (3 inch) with Rack and Product Discount (FBR)":
				caption = "rptInvoice3InchWithRackAndDiscount.rdlc";
				break;
			case "SR-36 Small (3 inch) with Rack and Product Discount":
				caption = "rptInvoice3InchWithRackAndDiscount.rdlc";
				break;
			case "SR-37 Small (3 inch) Customer Designed Receipt (FBR)":
				caption = "rptCustomDesignedReceipt.rdlc";
				break;
			case "SR-37 Small (3 inch) Customer Designed Receipt":
				caption = "rptCustomDesignedReceipt.rdlc";
				break;
			case "SR-38 Standard 5 Inch with Product Discount, Tax & Tag Price (FBR)":
				caption = "rptInvoice5InchWithDiscTaxTag.rdlc";
				break;
			case "SR-38 Standard 5 Inch with Product Discount, Tax & Tag Price":
				caption = "rptInvoice5InchWithDiscTaxTag.rdlc";
				break;
			}
			tooltip.SetToolTip(cmbInvoice, caption);
		}
	}

	private void CheckBox_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			CheckBox checkBox = (CheckBox)sender;
			if (checkBox.Checked)
			{
				chkFBR.CheckedChanged -= CheckBox_CheckedChanged;
				chkLoyalty.CheckedChanged -= CheckBox_CheckedChanged;
				chkLedger.CheckedChanged -= CheckBox_CheckedChanged;
				chkUrdu.CheckedChanged -= CheckBox_CheckedChanged;
				chkArabic.CheckedChanged -= CheckBox_CheckedChanged;
				chkTagPrice.CheckedChanged -= CheckBox_CheckedChanged;
				chkWholeSale.CheckedChanged -= CheckBox_CheckedChanged;
				chkTender.CheckedChanged -= CheckBox_CheckedChanged;
				chkNpTill.CheckedChanged -= CheckBox_CheckedChanged;
				chkFBR.Checked = checkBox == chkFBR;
				chkLoyalty.Checked = checkBox == chkLoyalty;
				chkLedger.Checked = checkBox == chkLedger;
				chkUrdu.Checked = checkBox == chkUrdu;
				chkArabic.Checked = checkBox == chkArabic;
				chkTagPrice.Checked = checkBox == chkTagPrice;
				chkWholeSale.Checked = checkBox == chkWholeSale;
				chkTender.Checked = checkBox == chkTender;
				chkNpTill.Checked = checkBox == chkNpTill;
				string size = Conversions.ToString(cmbInvoiceSize.SelectedValue);
				FillReceiptTypeFromDB(size);
				chkFBR.CheckedChanged += CheckBox_CheckedChanged;
				chkLoyalty.CheckedChanged += CheckBox_CheckedChanged;
				chkLedger.CheckedChanged += CheckBox_CheckedChanged;
				chkUrdu.CheckedChanged += CheckBox_CheckedChanged;
				chkArabic.CheckedChanged += CheckBox_CheckedChanged;
				chkTagPrice.CheckedChanged += CheckBox_CheckedChanged;
				chkWholeSale.CheckedChanged += CheckBox_CheckedChanged;
				chkTender.CheckedChanged += CheckBox_CheckedChanged;
				chkNpTill.CheckedChanged += CheckBox_CheckedChanged;
			}
			else
			{
				string size2 = Conversions.ToString(cmbInvoiceSize.SelectedValue);
				FillReceiptTypeFromDB(size2);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void cmbInvoiceSize_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			string size = Conversions.ToString(cmbInvoiceSize.SelectedValue);
			FillReceiptTypeFromDB(size);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void FillReceiptTypeFromDB(string Size = "", string isFBR = "", string isLoyalty = "", string isCustomerLedger = "", string isUrdu = "", string isArabic = "", string isTagPrice = "", string isWholeSale = "", string isTender = "", string isNpTill = "")
	{
		try
		{
			string text = "";
			string text2 = "";
			text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("AllowFullProductNameOnReceipts").ToString().ToUpper(), "TRUE", TextCompare: false) != 0) ? " and isFullName = 'False' " : "  ");
			string text3 = "";
			isFBR = (((!Conversions.ToBoolean(FBRIntegration) || !chkFBR.Checked) && 0 == 0) ? (((!Conversions.ToBoolean(FBRIntegration) || chkFBR.Checked) && 0 == 0) ? " and isFBR = 'False' " : "  ") : " and isFBR = 'True' ");
			isLoyalty = ((!global::Utility.Utility.blnIsLoyaltyClubOn) ? " and isLoyalty = 'False' " : "  ");
			if ((global::Utility.Utility.blnIsLoyaltyClubOn && chkLoyalty.Checked) ? true : false)
			{
				isLoyalty = " and isLoyalty = 'True' ";
			}
			if (chkLedger.Checked)
			{
				isCustomerLedger = " and isCustomerLedger = 'True' ";
			}
			if (chkUrdu.Checked)
			{
				isUrdu = " and isUrdu = 'True' ";
			}
			if (chkArabic.Checked)
			{
				isArabic = " and isArabic = 'True' ";
			}
			if (chkTagPrice.Checked)
			{
				isTagPrice = " and isTagPrice = 'True' ";
			}
			if (chkWholeSale.Checked)
			{
				isWholeSale = " and isWholeSale = 'True' ";
			}
			if (chkTender.Checked)
			{
				isTender = " and isTenders = 'True' ";
			}
			if (chkNpTill.Checked)
			{
				isNpTill = " and isNpTill = 'True' ";
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation").ToUpper(), "FALSE", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("LoyaltyClubUpgradation"), string.Empty, TextCompare: false) == 0))
			{
				text2 = " and Name Not in ('SR-19 Small (3 Inch) with Promo points LC','SR-19 A 3 inch with Promo points LC (With full Product Name)') ";
			}
			text3 = isFBR + isLoyalty + text + isCustomerLedger + isUrdu + isArabic + isTagPrice + isWholeSale + isTender + text2 + isNpTill;
			DataTable dataTable = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Size, "--Select any value--", TextCompare: false) != 0) ? new DALReports().GetDataTable("SELECT Name FROM tblSalesInvoices WHERE Size = '" + Size + "' " + text3) : new DALReports().GetDataTable("SELECT Name FROM tblSalesInvoices WHERE Size <> '" + Size + "' " + text3));
			if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
			{
				cmbInvoice.DataSource = null;
				cmbInvoice.DataSource = dataTable;
				cmbInvoice.DisplayMember = "Name";
				cmbInvoice.ValueMember = "Name";
			}
			else
			{
				cmbInvoice.DataSource = null;
			}
			if (InitialPageLoad)
			{
				InitialPageLoad = false;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Size, "--Select any value--", TextCompare: false) == 0)
				{
					cmbInvoice.SelectedIndex = 0;
				}
				else
				{
					cmbInvoice.SelectedValue = InitialInvoiceName;
				}
			}
			else if (cmbInvoice.Items.Count > 0)
			{
				cmbInvoice.SelectedIndex = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void InitialInvoiceSelectionFromDB()
	{
		try
		{
			if (global::Utility.Utility.blnIsLoyaltyClubOn)
			{
				chkLoyalty.Enabled = true;
			}
			if (Conversions.ToBoolean(FBRIntegration))
			{
				chkFBR.Enabled = true;
			}
			DataRow dataRow = new DALReports().ReturnDataRow("SELECT InvoiceType FROM tblComputerList WHERE Computer_Name = '" + Environment.MachineName.ToString() + "'");
			if (string.IsNullOrEmpty(dataRow[0].ToString()))
			{
				cmbInvoiceSize.SelectedIndexChanged -= cmbInvoiceSize_SelectedIndexChanged;
				cmbInvoiceSize.SelectedValue = "--Select any value--";
				cmbInvoiceSize.SelectedIndexChanged += cmbInvoiceSize_SelectedIndexChanged;
				FillReceiptTypeFromDB(cmbInvoiceSize.SelectedValue.ToString());
			}
			else
			{
				if (cmbInvoice.Text == null)
				{
					return;
				}
				try
				{
					string text = "";
					text = (InitialInvoiceName = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(cmbInvoice.Text, "", TextCompare: false) != 0) ? cmbInvoice.Text : dataRow[0].ToString()));
					DataRow dataRow2 = new DALReports().ReturnDataRow("SELECT Size FROM tblSalesInvoices WHERE Name = '" + text + "'");
					if (dataRow2 != null)
					{
						string selectedValue = dataRow2[0].ToString();
						cmbInvoiceSize.SelectedIndexChanged -= cmbInvoiceSize_SelectedIndexChanged;
						cmbInvoiceSize.SelectedValue = selectedValue;
						cmbInvoiceSize.SelectedIndexChanged += cmbInvoiceSize_SelectedIndexChanged;
					}
					FillReceiptTypeFromDB(dataRow2[0].ToString());
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					throw ex2;
				}
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}
}
