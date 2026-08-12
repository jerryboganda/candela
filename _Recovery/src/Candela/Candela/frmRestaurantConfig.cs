using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmRestaurantConfig : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("chkbxPrintKitchenSummary")]
	private CheckBox _chkbxPrintKitchenSummary;

	[AccessedThroughProperty("chkCompleteReceipt")]
	private CheckBox _chkCompleteReceipt;

	[AccessedThroughProperty("ChkPrintChildtemsKitchenReceip")]
	private CheckBox _ChkPrintChildtemsKitchenReceip;

	[AccessedThroughProperty("ddlRestaurantModeSelection")]
	private ComboBox _ddlRestaurantModeSelection;

	[AccessedThroughProperty("Label195")]
	private Label _Label195;

	[AccessedThroughProperty("cmbPrinter")]
	private ComboBox _cmbPrinter;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("KitchenSummaryCopies")]
	private TextBox _KitchenSummaryCopies;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("ComboBox")]
	private ComboBox _ComboBox;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("ComboBox4")]
	private ComboBox _ComboBox4;

	[AccessedThroughProperty("PrintChildtemsKitchenReceip")]
	private CheckBox _PrintChildtemsKitchenReceip;

	[AccessedThroughProperty("chkPrintCompleteReceipt")]
	private CheckBox _chkPrintCompleteReceipt;

	[AccessedThroughProperty("chkPrintKitchenSummary")]
	private CheckBox _chkPrintKitchenSummary;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("textServiceChargesItem")]
	private uiCtrlProductCode _textServiceChargesItem;

	[AccessedThroughProperty("textServiceChargesPercent")]
	private TextBox _textServiceChargesPercent;

	[AccessedThroughProperty("textchargesItem")]
	private TextBox _textchargesItem;

	[AccessedThroughProperty("ChkServiceChargesItem")]
	private Label _ChkServiceChargesItem;

	[AccessedThroughProperty("ChkServiceChargesPer")]
	private Label _ChkServiceChargesPer;

	[AccessedThroughProperty("GrpServiceCharges")]
	private GroupBox _GrpServiceCharges;

	[AccessedThroughProperty("Label209")]
	private Label _Label209;

	[AccessedThroughProperty("chkEnableBatch")]
	private CheckBox _chkEnableBatch;

	private NameValueCollection mobjControlList;

	private SystemConfiguration mobjSysConfg;

	private ArrayList objModelArray;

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

	internal virtual GridEX grdAllRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecords = value;
		}
	}

	internal virtual CheckBox chkbxPrintKitchenSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkbxPrintKitchenSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkbxPrintKitchenSummary = value;
		}
	}

	internal virtual CheckBox chkCompleteReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCompleteReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCompleteReceipt_CheckedChanged;
			if (_chkCompleteReceipt != null)
			{
				_chkCompleteReceipt.CheckedChanged -= value2;
			}
			_chkCompleteReceipt = value;
			if (_chkCompleteReceipt != null)
			{
				_chkCompleteReceipt.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox ChkPrintChildtemsKitchenReceip
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkPrintChildtemsKitchenReceip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkPrintChildtemsKitchenReceip = value;
		}
	}

	internal virtual ComboBox ddlRestaurantModeSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlRestaurantModeSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlRestaurantModeSelection_SelectedIndexChanged;
			if (_ddlRestaurantModeSelection != null)
			{
				_ddlRestaurantModeSelection.SelectedIndexChanged -= value2;
			}
			_ddlRestaurantModeSelection = value;
			if (_ddlRestaurantModeSelection != null)
			{
				_ddlRestaurantModeSelection.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label Label195
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label195;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Label195_Click;
			if (_Label195 != null)
			{
				_Label195.Click -= value2;
			}
			_Label195 = value;
			if (_Label195 != null)
			{
				_Label195.Click += value2;
			}
		}
	}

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
			EventHandler value2 = cmbPrinter_SelectedIndexChanged;
			if (_cmbPrinter != null)
			{
				_cmbPrinter.SelectedIndexChanged -= value2;
			}
			_cmbPrinter = value;
			if (_cmbPrinter != null)
			{
				_cmbPrinter.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = lblComments_Click;
			if (_lblComments != null)
			{
				_lblComments.Click -= value2;
			}
			_lblComments = value;
			if (_lblComments != null)
			{
				_lblComments.Click += value2;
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
			EventHandler value2 = Label1_Click;
			if (_Label1 != null)
			{
				_Label1.Click -= value2;
			}
			_Label1 = value;
			if (_Label1 != null)
			{
				_Label1.Click += value2;
			}
		}
	}

	internal virtual ComboBox ComboBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ComboBox2_SelectedIndexChanged;
			if (_ComboBox2 != null)
			{
				_ComboBox2.SelectedIndexChanged -= value2;
			}
			_ComboBox2 = value;
			if (_ComboBox2 != null)
			{
				_ComboBox2.SelectedIndexChanged += value2;
			}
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
			EventHandler value2 = Label2_Click;
			if (_Label2 != null)
			{
				_Label2.Click -= value2;
			}
			_Label2 = value;
			if (_Label2 != null)
			{
				_Label2.Click += value2;
			}
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual TextBox KitchenSummaryCopies
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenSummaryCopies;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = KitchenSummaryCopies_TextChanged;
			KeyPressEventHandler value3 = KitchenSummaryCopies_KeyPress;
			if (_KitchenSummaryCopies != null)
			{
				_KitchenSummaryCopies.TextChanged -= value2;
				_KitchenSummaryCopies.KeyPress -= value3;
			}
			_KitchenSummaryCopies = value;
			if (_KitchenSummaryCopies != null)
			{
				_KitchenSummaryCopies.TextChanged += value2;
				_KitchenSummaryCopies.KeyPress += value3;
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

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ComboBox1_SelectedIndexChanged;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged -= value2;
			}
			_ComboBox1 = value;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged += value2;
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

	internal virtual ComboBox ComboBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ComboBox_SelectedIndexChanged;
			if (_ComboBox != null)
			{
				_ComboBox.SelectedIndexChanged -= value2;
			}
			_ComboBox = value;
			if (_ComboBox != null)
			{
				_ComboBox.SelectedIndexChanged += value2;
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

	internal virtual ComboBox ComboBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ComboBox4_SelectedIndexChanged;
			if (_ComboBox4 != null)
			{
				_ComboBox4.SelectedIndexChanged -= value2;
			}
			_ComboBox4 = value;
			if (_ComboBox4 != null)
			{
				_ComboBox4.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual CheckBox PrintChildtemsKitchenReceip
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintChildtemsKitchenReceip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintChildtemsKitchenReceip = value;
		}
	}

	internal virtual CheckBox chkPrintCompleteReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintCompleteReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintCompleteReceipt = value;
		}
	}

	internal virtual CheckBox chkPrintKitchenSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrintKitchenSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPrintKitchenSummary = value;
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

	internal virtual uiCtrlProductCode textServiceChargesItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _textServiceChargesItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = textServiceChargesItem_GetProduct;
			if (_textServiceChargesItem != null)
			{
				_textServiceChargesItem.GetProduct -= obj;
			}
			_textServiceChargesItem = value;
			if (_textServiceChargesItem != null)
			{
				_textServiceChargesItem.GetProduct += obj;
			}
		}
	}

	internal virtual TextBox textServiceChargesPercent
	{
		[DebuggerNonUserCode]
		get
		{
			return _textServiceChargesPercent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = textServiceChargesPercent_TextChanged;
			if (_textServiceChargesPercent != null)
			{
				_textServiceChargesPercent.KeyPress -= value2;
			}
			_textServiceChargesPercent = value;
			if (_textServiceChargesPercent != null)
			{
				_textServiceChargesPercent.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox textchargesItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _textchargesItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_textchargesItem = value;
		}
	}

	internal virtual Label ChkServiceChargesItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkServiceChargesItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkServiceChargesItem = value;
		}
	}

	internal virtual Label ChkServiceChargesPer
	{
		[DebuggerNonUserCode]
		get
		{
			return _ChkServiceChargesPer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ChkServiceChargesPer = value;
		}
	}

	internal virtual GroupBox GrpServiceCharges
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrpServiceCharges;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrpServiceCharges = value;
		}
	}

	internal virtual Label Label209
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label209;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label209 = value;
		}
	}

	internal virtual CheckBox chkEnableBatch
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkEnableBatch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkEnableBatch = value;
		}
	}

	public frmRestaurantConfig()
	{
		base.FormClosing += frmRestaurantConfig_FormClosing;
		base.Resize += frmRestaurantConfig_Resize;
		base.Load += frmRestaurantConfig_Load;
		base.Activated += frmRestaurantConfig_Activated;
		base.KeyDown += frmSystemConfiguration_KeyDown;
		__ENCAddToList(this);
		objModelArray = new ArrayList();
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
		Model.ProductControl productControl = new Model.ProductControl();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chkbxPrintKitchenSummary = new System.Windows.Forms.CheckBox();
		this.chkCompleteReceipt = new System.Windows.Forms.CheckBox();
		this.ChkPrintChildtemsKitchenReceip = new System.Windows.Forms.CheckBox();
		this.ddlRestaurantModeSelection = new System.Windows.Forms.ComboBox();
		this.Label195 = new System.Windows.Forms.Label();
		this.cmbPrinter = new System.Windows.Forms.ComboBox();
		this.lblComments = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.ComboBox2 = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.KitchenSummaryCopies = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.ComboBox = new System.Windows.Forms.ComboBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.ComboBox4 = new System.Windows.Forms.ComboBox();
		this.PrintChildtemsKitchenReceip = new System.Windows.Forms.CheckBox();
		this.chkPrintCompleteReceipt = new System.Windows.Forms.CheckBox();
		this.chkPrintKitchenSummary = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GrpServiceCharges = new System.Windows.Forms.GroupBox();
		this.Label209 = new System.Windows.Forms.Label();
		this.ChkServiceChargesPer = new System.Windows.Forms.Label();
		this.ChkServiceChargesItem = new System.Windows.Forms.Label();
		this.textServiceChargesPercent = new System.Windows.Forms.TextBox();
		this.textchargesItem = new System.Windows.Forms.TextBox();
		this.textServiceChargesItem = new Candela.uiCtrlProductCode();
		this.Label8 = new System.Windows.Forms.Label();
		this.chkEnableBatch = new System.Windows.Forms.CheckBox();
		this.Panel1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GrpServiceCharges.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(1236, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 9;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnDelete.TabIndex = 8;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnUpdate.TabIndex = 8;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnSave.TabIndex = 7;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button11.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button12 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button13.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button14 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button17.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button19.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button20 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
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
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1288, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		this.chkbxPrintKitchenSummary.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkbxPrintKitchenSummary;
		location = new System.Drawing.Point(8, 19);
		checkBox.Location = location;
		this.chkbxPrintKitchenSummary.Name = "chkbxPrintKitchenSummary";
		System.Windows.Forms.CheckBox checkBox2 = this.chkbxPrintKitchenSummary;
		size = new System.Drawing.Size(263, 20);
		checkBox2.Size = size;
		this.chkbxPrintKitchenSummary.TabIndex = 236;
		this.chkbxPrintKitchenSummary.Tag = "PrintKitchenSummary";
		this.chkbxPrintKitchenSummary.Text = "Print Kitchen Summary";
		this.chkbxPrintKitchenSummary.UseVisualStyleBackColor = true;
		this.chkCompleteReceipt.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox3 = this.chkCompleteReceipt;
		location = new System.Drawing.Point(6, 45);
		checkBox3.Location = location;
		this.chkCompleteReceipt.Name = "chkCompleteReceipt";
		System.Windows.Forms.CheckBox checkBox4 = this.chkCompleteReceipt;
		size = new System.Drawing.Size(265, 20);
		checkBox4.Size = size;
		this.chkCompleteReceipt.TabIndex = 233;
		this.chkCompleteReceipt.Tag = "PrintCompleteReceipt";
		this.chkCompleteReceipt.Text = "Show All Items on Kitchen Receipt(s)";
		this.chkCompleteReceipt.UseVisualStyleBackColor = true;
		this.ChkPrintChildtemsKitchenReceip.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox chkPrintChildtemsKitchenReceip = this.ChkPrintChildtemsKitchenReceip;
		location = new System.Drawing.Point(6, 71);
		chkPrintChildtemsKitchenReceip.Location = location;
		this.ChkPrintChildtemsKitchenReceip.Name = "ChkPrintChildtemsKitchenReceip";
		System.Windows.Forms.CheckBox chkPrintChildtemsKitchenReceip2 = this.ChkPrintChildtemsKitchenReceip;
		size = new System.Drawing.Size(265, 20);
		chkPrintChildtemsKitchenReceip2.Size = size;
		this.ChkPrintChildtemsKitchenReceip.TabIndex = 245;
		this.ChkPrintChildtemsKitchenReceip.Tag = "ChkPrintChildtemsKitchenReceip";
		this.ChkPrintChildtemsKitchenReceip.Text = "Print Child Items on Kitchen Receipt";
		this.ChkPrintChildtemsKitchenReceip.UseVisualStyleBackColor = true;
		this.ddlRestaurantModeSelection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlRestaurantModeSelection.FormattingEnabled = true;
		this.ddlRestaurantModeSelection.Items.AddRange(new object[5] { "---- Select ----", "Fine Dining", "Quick Serve", "Take Away", "Home Delivery" });
		System.Windows.Forms.ComboBox comboBox = this.ddlRestaurantModeSelection;
		location = new System.Drawing.Point(135, 111);
		comboBox.Location = location;
		this.ddlRestaurantModeSelection.Name = "ddlRestaurantModeSelection";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlRestaurantModeSelection;
		size = new System.Drawing.Size(140, 21);
		comboBox2.Size = size;
		this.ddlRestaurantModeSelection.TabIndex = 246;
		this.ddlRestaurantModeSelection.Tag = "RestaurantModeSelection";
		this.Label195.AutoSize = true;
		System.Windows.Forms.Label label = this.Label195;
		location = new System.Drawing.Point(7, 114);
		label.Location = location;
		this.Label195.Name = "Label195";
		System.Windows.Forms.Label label2 = this.Label195;
		size = new System.Drawing.Size(89, 13);
		label2.Size = size;
		this.Label195.TabIndex = 247;
		this.cmbPrinter.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbPrinter;
		location = new System.Drawing.Point(135, 141);
		comboBox3.Location = location;
		this.cmbPrinter.Name = "cmbPrinter";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbPrinter;
		size = new System.Drawing.Size(141, 21);
		comboBox4.Size = size;
		this.cmbPrinter.TabIndex = 249;
		System.Windows.Forms.Label label3 = this.lblComments;
		location = new System.Drawing.Point(7, 147);
		label3.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label4 = this.lblComments;
		size = new System.Drawing.Size(117, 15);
		label4.Size = size;
		this.lblComments.TabIndex = 249;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(7, 206);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(123, 15);
		label6.Size = size;
		this.Label1.TabIndex = 250;
		this.ComboBox2.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ComboBox2;
		location = new System.Drawing.Point(135, 200);
		comboBox5.Location = location;
		this.ComboBox2.Name = "ComboBox2";
		System.Windows.Forms.ComboBox comboBox6 = this.ComboBox2;
		size = new System.Drawing.Size(140, 21);
		comboBox6.Size = size;
		this.ComboBox2.TabIndex = 249;
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(7, 177);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(155, 15);
		label8.Size = size;
		this.Label2.TabIndex = 250;
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(164, 174);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(41, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 251;
		System.Windows.Forms.TextBox kitchenSummaryCopies = this.KitchenSummaryCopies;
		location = new System.Drawing.Point(288, 268);
		kitchenSummaryCopies.Location = location;
		this.KitchenSummaryCopies.Name = "KitchenSummaryCopies";
		System.Windows.Forms.TextBox kitchenSummaryCopies2 = this.KitchenSummaryCopies;
		size = new System.Drawing.Size(41, 20);
		kitchenSummaryCopies2.Size = size;
		this.KitchenSummaryCopies.TabIndex = 6;
		this.KitchenSummaryCopies.Tag = "KitchenSummaryCopies";
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(63, 271);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(159, 15);
		label10.Size = size;
		this.Label3.TabIndex = 11;
		this.Label3.Text = "Kitchen Summary No. of Copies ";
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.ComboBox1;
		location = new System.Drawing.Point(189, 309);
		comboBox7.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox8 = this.ComboBox1;
		size = new System.Drawing.Size(140, 21);
		comboBox8.Size = size;
		this.ComboBox1.TabIndex = 7;
		this.ComboBox1.Tag = "KitchenSummaryPrinter";
		System.Windows.Forms.Label label11 = this.Label4;
		location = new System.Drawing.Point(63, 315);
		label11.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label12 = this.Label4;
		size = new System.Drawing.Size(123, 15);
		label12.Size = size;
		this.Label4.TabIndex = 12;
		this.Label4.Text = "Kitchen Summary Printer";
		System.Windows.Forms.Label label13 = this.Label5;
		location = new System.Drawing.Point(63, 232);
		label13.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label14 = this.Label5;
		size = new System.Drawing.Size(117, 15);
		label14.Size = size;
		this.Label5.TabIndex = 0;
		this.Label5.Text = "Provisional Bill Printer";
		this.ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox9 = this.ComboBox;
		location = new System.Drawing.Point(188, 226);
		comboBox9.Location = location;
		this.ComboBox.Name = "ComboBox";
		System.Windows.Forms.ComboBox comboBox10 = this.ComboBox;
		size = new System.Drawing.Size(141, 21);
		comboBox10.Size = size;
		this.ComboBox.TabIndex = 5;
		this.ComboBox.Tag = "ProvisionalBillPrinter";
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label6;
		location = new System.Drawing.Point(63, 187);
		label15.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label16 = this.Label6;
		size = new System.Drawing.Size(89, 13);
		label16.Size = size;
		this.Label6.TabIndex = 0;
		this.Label6.Text = "Restaurant Mode";
		this.ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox4.FormattingEnabled = true;
		this.ComboBox4.Items.AddRange(new object[5] { "---- Select ----", "Fine Dining", "Quick Serve", "Take Away", "Home Delivery" });
		System.Windows.Forms.ComboBox comboBox11 = this.ComboBox4;
		location = new System.Drawing.Point(189, 184);
		comboBox11.Location = location;
		this.ComboBox4.Name = "ComboBox4";
		System.Windows.Forms.ComboBox comboBox12 = this.ComboBox4;
		size = new System.Drawing.Size(140, 21);
		comboBox12.Size = size;
		this.ComboBox4.TabIndex = 4;
		this.ComboBox4.Tag = "RestaurantModeSelection";
		this.PrintChildtemsKitchenReceip.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox printChildtemsKitchenReceip = this.PrintChildtemsKitchenReceip;
		location = new System.Drawing.Point(64, 116);
		printChildtemsKitchenReceip.Location = location;
		this.PrintChildtemsKitchenReceip.Name = "PrintChildtemsKitchenReceip";
		System.Windows.Forms.CheckBox printChildtemsKitchenReceip2 = this.PrintChildtemsKitchenReceip;
		size = new System.Drawing.Size(265, 20);
		printChildtemsKitchenReceip2.Size = size;
		this.PrintChildtemsKitchenReceip.TabIndex = 3;
		this.PrintChildtemsKitchenReceip.Tag = "ChkPrintChildtemsKitchenReceip";
		this.PrintChildtemsKitchenReceip.Text = "Print Child Items on Kitchen Receipt";
		this.PrintChildtemsKitchenReceip.UseVisualStyleBackColor = true;
		this.chkPrintCompleteReceipt.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox5 = this.chkPrintCompleteReceipt;
		location = new System.Drawing.Point(64, 89);
		checkBox5.Location = location;
		this.chkPrintCompleteReceipt.Name = "chkPrintCompleteReceipt";
		System.Windows.Forms.CheckBox checkBox6 = this.chkPrintCompleteReceipt;
		size = new System.Drawing.Size(265, 20);
		checkBox6.Size = size;
		this.chkPrintCompleteReceipt.TabIndex = 2;
		this.chkPrintCompleteReceipt.Tag = "PrintCompleteReceipt";
		this.chkPrintCompleteReceipt.Text = "Show All Items on Kitchen Receipt(s)";
		this.chkPrintCompleteReceipt.UseVisualStyleBackColor = true;
		this.chkPrintKitchenSummary.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox7 = this.chkPrintKitchenSummary;
		location = new System.Drawing.Point(64, 61);
		checkBox7.Location = location;
		this.chkPrintKitchenSummary.Name = "chkPrintKitchenSummary";
		System.Windows.Forms.CheckBox checkBox8 = this.chkPrintKitchenSummary;
		size = new System.Drawing.Size(265, 20);
		checkBox8.Size = size;
		this.chkPrintKitchenSummary.TabIndex = 1;
		this.chkPrintKitchenSummary.Tag = "PrintKitchenSummary";
		this.chkPrintKitchenSummary.Text = "Print Kitchen Summary";
		this.chkPrintKitchenSummary.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.chkEnableBatch);
		this.GroupBox2.Controls.Add(this.GrpServiceCharges);
		this.GroupBox2.Controls.Add(this.Label4);
		this.GroupBox2.Controls.Add(this.Panel1);
		this.GroupBox2.Controls.Add(this.ComboBox1);
		this.GroupBox2.Controls.Add(this.Label3);
		this.GroupBox2.Controls.Add(this.KitchenSummaryCopies);
		this.GroupBox2.Controls.Add(this.Label8);
		this.GroupBox2.Controls.Add(this.chkPrintKitchenSummary);
		this.GroupBox2.Controls.Add(this.chkPrintCompleteReceipt);
		this.GroupBox2.Controls.Add(this.Label5);
		this.GroupBox2.Controls.Add(this.PrintChildtemsKitchenReceip);
		this.GroupBox2.Controls.Add(this.ComboBox);
		this.GroupBox2.Controls.Add(this.ComboBox4);
		this.GroupBox2.Controls.Add(this.Label6);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(2, 0);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1284, 746);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GrpServiceCharges.Controls.Add(this.Label209);
		this.GrpServiceCharges.Controls.Add(this.ChkServiceChargesPer);
		this.GrpServiceCharges.Controls.Add(this.ChkServiceChargesItem);
		this.GrpServiceCharges.Controls.Add(this.textServiceChargesPercent);
		this.GrpServiceCharges.Controls.Add(this.textchargesItem);
		this.GrpServiceCharges.Controls.Add(this.textServiceChargesItem);
		System.Windows.Forms.GroupBox grpServiceCharges = this.GrpServiceCharges;
		location = new System.Drawing.Point(55, 354);
		grpServiceCharges.Location = location;
		this.GrpServiceCharges.Name = "GrpServiceCharges";
		System.Windows.Forms.GroupBox grpServiceCharges2 = this.GrpServiceCharges;
		size = new System.Drawing.Size(284, 104);
		grpServiceCharges2.Size = size;
		this.GrpServiceCharges.TabIndex = 274;
		this.GrpServiceCharges.TabStop = false;
		this.GrpServiceCharges.Text = "Service Charges";
		System.Windows.Forms.Label label17 = this.Label209;
		location = new System.Drawing.Point(414, 174);
		label17.Location = location;
		this.Label209.Name = "Label209";
		System.Windows.Forms.Label label18 = this.Label209;
		size = new System.Drawing.Size(67, 18);
		label18.Size = size;
		this.Label209.TabIndex = 77;
		this.Label209.Text = "mins";
		System.Windows.Forms.Label chkServiceChargesPer = this.ChkServiceChargesPer;
		location = new System.Drawing.Point(6, 67);
		chkServiceChargesPer.Location = location;
		this.ChkServiceChargesPer.Name = "ChkServiceChargesPer";
		System.Windows.Forms.Label chkServiceChargesPer2 = this.ChkServiceChargesPer;
		size = new System.Drawing.Size(113, 18);
		chkServiceChargesPer2.Size = size;
		this.ChkServiceChargesPer.TabIndex = 272;
		this.ChkServiceChargesPer.Text = "Service Charges %";
		System.Windows.Forms.Label chkServiceChargesItem = this.ChkServiceChargesItem;
		location = new System.Drawing.Point(6, 33);
		chkServiceChargesItem.Location = location;
		this.ChkServiceChargesItem.Name = "ChkServiceChargesItem";
		System.Windows.Forms.Label chkServiceChargesItem2 = this.ChkServiceChargesItem;
		size = new System.Drawing.Size(123, 21);
		chkServiceChargesItem2.Size = size;
		this.ChkServiceChargesItem.TabIndex = 273;
		this.ChkServiceChargesItem.Text = "Service Charges Item";
		System.Windows.Forms.TextBox textBox3 = this.textServiceChargesPercent;
		location = new System.Drawing.Point(134, 65);
		textBox3.Location = location;
		this.textServiceChargesPercent.MaxLength = 100;
		this.textServiceChargesPercent.Name = "textServiceChargesPercent";
		System.Windows.Forms.TextBox textBox4 = this.textServiceChargesPercent;
		size = new System.Drawing.Size(141, 20);
		textBox4.Size = size;
		this.textServiceChargesPercent.TabIndex = 270;
		this.textServiceChargesPercent.Tag = "ServiceChargesFeeItemPer";
		System.Windows.Forms.TextBox textBox5 = this.textchargesItem;
		location = new System.Drawing.Point(135, 33);
		textBox5.Location = location;
		this.textchargesItem.MaxLength = 100;
		this.textchargesItem.Name = "textchargesItem";
		this.textchargesItem.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.textchargesItem;
		size = new System.Drawing.Size(120, 20);
		textBox6.Size = size;
		this.textchargesItem.TabIndex = 271;
		this.textchargesItem.Tag = "";
		this.textServiceChargesItem.AllowHold = false;
		this.textServiceChargesItem.AllowiWeightBarCodeScanning = true;
		this.textServiceChargesItem.ApplyLineItemFilter = false;
		this.textServiceChargesItem.BarcodeType = "";
		this.textServiceChargesItem.batchNo = "";
		this.textServiceChargesItem.ClearAfterSelection = true;
		this.textServiceChargesItem.CombinitionCode = "";
		this.textServiceChargesItem.CombinitionID = 0;
		this.textServiceChargesItem.CombinitionName = "";
		this.textServiceChargesItem.CompleteLengthWhenEmpty = true;
		this.textServiceChargesItem.ConFactor = 1.0;
		this.textServiceChargesItem.CostPrice = 0.0;
		this.textServiceChargesItem.CustomerBarCodeEnabled = true;
		this.textServiceChargesItem.EditMask = null;
		this.textServiceChargesItem.EnableMissedSale = false;
		this.textServiceChargesItem.EnableProductCodeSecurity = false;
		this.textServiceChargesItem.FilterByLineItemCombo = null;
		this.textServiceChargesItem.HSCode = "";
		this.textServiceChargesItem.IsLoyaltyClubItem = false;
		this.textServiceChargesItem.IsNestedBarcode = false;
		this.textServiceChargesItem.IsNewRecord = false;
		this.textServiceChargesItem.IsOneLoadLineItem = false;
		this.textServiceChargesItem.IsWeightedBarcode = false;
		this.textServiceChargesItem.KeepFocus = true;
		this.textServiceChargesItem.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.textServiceChargesItem.LastSelectedLineItem = null;
		this.textServiceChargesItem.LineItemID = 0;
		this.textServiceChargesItem.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.textServiceChargesItem;
		location = new System.Drawing.Point(135, 33);
		obj.Location = location;
		this.textServiceChargesItem.Name = "textServiceChargesItem";
		this.textServiceChargesItem.NestedBarcodeID = 0L;
		this.textServiceChargesItem.NestedBarcodePackQty = 0.0;
		this.textServiceChargesItem.NewMode = false;
		this.textServiceChargesItem.NotForDiscount = false;
		this.textServiceChargesItem.Price = 0.0;
		productControl.AllowHold = false;
		productControl.AllowiWeightBarCodeScanning = false;
		productControl.ApplyLineItemFilter = false;
		productControl.BarcodeType = "";
		productControl.batchNo = "";
		productControl.ClearAfterSelection = true;
		productControl.CombinitionCode = "";
		productControl.CombinitionID = 0;
		productControl.CombinitionName = "";
		productControl.ConFactor = 1.0;
		productControl.CostPrice = 0.0;
		productControl.CustomerBarCodeEnabled = false;
		productControl.EditMask = "";
		productControl.HSCode = "";
		productControl.IsLoyaltyClubItem = false;
		productControl.IsNestedBarcode = false;
		productControl.IsNewRecord = false;
		productControl.IsOneLoadLineItem = false;
		productControl.IsUserDefine = false;
		productControl.IsWeightedBarcode = false;
		productControl.KeepFocus = true;
		productControl.LastSelectedLineItem = null;
		productControl.LastSelectedSKUID = 0L;
		productControl.LineItemID = 0;
		productControl.LineItemName = "";
		productControl.NestedBarcodeID = 0L;
		productControl.NestedBarcodePackQty = 0.0;
		productControl.NewMode = false;
		productControl.NotForDiscount = false;
		productControl.OtherCode = null;
		productControl.Price = 0.0;
		productControl.ProductCode = "";
		productControl.ProductCombinitionID = 0;
		productControl.ProductID = 0;
		productControl.ProductItemID = 0;
		productControl.ProductName = "";
		productControl.Qty = 0.0;
		productControl.Remarks = "";
		productControl.RFIDProduct = false;
		productControl.RRP = 0.0;
		productControl.ScanningMode = Model.ProductControl.BarCodeStyles.StandardBarCode;
		productControl.SessionQty = 0.0;
		productControl.SizeCode = "";
		productControl.SizeID = 0;
		productControl.SizeName = "";
		productControl.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		productControl.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		productControl.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		productControl.Stock = 0.0;
		productControl.SupplierID = "";
		productControl.Tag = "";
		productControl.Tax_at_Retail_Price = false;
		productControl.Text = "";
		productControl.Unit = "";
		productControl.UsingForSessions = false;
		productControl.VAT = 0.0;
		productControl.VatType = "";
		productControl.VatValue = 0.0;
		productControl.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.textServiceChargesItem.ProdControl = productControl;
		this.textServiceChargesItem.ProductCode = "";
		this.textServiceChargesItem.ProductCombinitionID = 0;
		this.textServiceChargesItem.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.textServiceChargesItem.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.textServiceChargesItem.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.textServiceChargesItem.ProductID = 0;
		this.textServiceChargesItem.ProductItemID = 0;
		this.textServiceChargesItem.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.textServiceChargesItem.Remarks = "";
		this.textServiceChargesItem.RFIDProduct = false;
		this.textServiceChargesItem.RFIDScanned = true;
		this.textServiceChargesItem.RFIDWhere = false;
		this.textServiceChargesItem.RRP = 0.0;
		this.textServiceChargesItem.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.textServiceChargesItem.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.textServiceChargesItem;
		size = new System.Drawing.Size(141, 20);
		obj2.Size = size;
		this.textServiceChargesItem.SizeCode = "";
		this.textServiceChargesItem.SizeID = 0;
		this.textServiceChargesItem.SizeName = "";
		this.textServiceChargesItem.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.textServiceChargesItem.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.textServiceChargesItem.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.F4;
		this.textServiceChargesItem.SKUShopWiseHelpKey = System.Windows.Forms.Keys.F5;
		this.textServiceChargesItem.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.textServiceChargesItem.Stock = 0.0;
		this.textServiceChargesItem.SupplierID = "";
		this.textServiceChargesItem.TabIndex = 269;
		this.textServiceChargesItem.Tag = "ServiceChargesFeeItem";
		this.textServiceChargesItem.Tax_at_Retail_Price = false;
		this.textServiceChargesItem.Unit = "";
		this.textServiceChargesItem.UsingForSessions = false;
		this.textServiceChargesItem.VAT = 0.0;
		this.textServiceChargesItem.VatType = "";
		this.textServiceChargesItem.VatValue = 0.0;
		this.textServiceChargesItem.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label8;
		location = new System.Drawing.Point(6, 16);
		label19.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label20 = this.Label8;
		size = new System.Drawing.Size(275, 25);
		label20.Size = size;
		this.Label8.TabIndex = 11;
		this.Label8.Text = "Restaurant Configuration";
		this.chkEnableBatch.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox9 = this.chkEnableBatch;
		location = new System.Drawing.Point(64, 144);
		checkBox9.Location = location;
		this.chkEnableBatch.Name = "chkEnableBatch";
		System.Windows.Forms.CheckBox checkBox10 = this.chkEnableBatch;
		size = new System.Drawing.Size(265, 22);
		checkBox10.Size = size;
		this.chkEnableBatch.TabIndex = 275;
		this.chkEnableBatch.Tag = "EnableBatchOnSale";
		this.chkEnableBatch.Text = "Allow Item Instructions";
		this.chkEnableBatch.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1292, 746);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox2);
		this.KeyPreview = true;
		this.Name = "frmRestaurantConfig";
		this.Text = "Restaurant Config";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GrpServiceCharges.ResumeLayout(false);
		this.GrpServiceCharges.PerformLayout();
		this.ResumeLayout(false);
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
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
			mobjSysConfg = null;
		}
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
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

	public bool Update(string Condition = "")
	{
		mobjSysConfg = null;
		objModelArray.Clear();
		try
		{
			if ((!string.IsNullOrEmpty(textchargesItem.Text) && string.IsNullOrEmpty(textServiceChargesPercent.Text)) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Service charges percentage cannot be empty when an item is selected. Please enter a positive number.");
				return false;
			}
			if ((string.IsNullOrEmpty(textchargesItem.Text) && !string.IsNullOrEmpty(textServiceChargesPercent.Text)) ? true : false)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select an item before entering a service charge percentage.");
				return false;
			}
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				string text = "";
				btnUpdate.Enabled = false;
				FillModelLocal(this);
				if (new SystemConfigurationDAL().Update(mobjSysConfg))
				{
				}
				if (ModUtlVariables.gblnShowAfterUpdateMessages)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					if (mobjControlList["btnUpdate"] != null)
					{
						btnUpdate.Enabled = true;
					}
				}
			}
			SystemConfigurationDAL systemConfigurationDAL = new SystemConfigurationDAL();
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

	public void ReSetControls(string Condition = "")
	{
		try
		{
			btnFirst.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnLast.Enabled = false;
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnNew.Enabled = false;
			btnCancel.Enabled = false;
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	private void FillModelLocal(Control obj)
	{
		int num = 0;
		foreach (Control control in obj.Controls)
		{
			if (control.HasChildren)
			{
				FillModelLocal(control);
			}
			num = checked(num + 1);
			mobjSysConfg = new SystemConfiguration();
			if (control is TextBox)
			{
				mobjSysConfg.Config_Name = Conversions.ToString(control.Tag);
				mobjSysConfg.Config_Value = control.Text;
				mobjSysConfg.Saved_In = "RC";
				objModelArray.Add(mobjSysConfg);
			}
			else if (control is CheckBox)
			{
				CheckBox checkBox = (CheckBox)control;
				mobjSysConfg.Config_Name = Conversions.ToString(checkBox.Tag);
				mobjSysConfg.Config_Value = Conversions.ToString(checkBox.Checked);
				mobjSysConfg.Saved_In = "RC";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(checkBox.Name, "", TextCompare: false) != 0)
				{
					objModelArray.Add(mobjSysConfg);
				}
			}
			if (control is MaskedTextBox)
			{
				mobjSysConfg.Config_Name = Conversions.ToString(control.Tag);
				mobjSysConfg.Config_Value = Strings.Replace(control.Text, "'", "''");
				mobjSysConfg.Saved_In = "RC";
				objModelArray.Add(mobjSysConfg);
			}
			if (!(control is ComboBox))
			{
				continue;
			}
			ComboBox comboBox = (ComboBox)control;
			mobjSysConfg.Config_Name = Conversions.ToString(comboBox.Tag);
			mobjSysConfg.Config_Value = Conversions.ToString(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.AccessibleDescription, "", TextCompare: false) == 0, RuntimeHelpers.GetObjectValue(comboBox.SelectedValue), comboBox.Text));
			mobjSysConfg.Saved_In = "RC";
			objModelArray.Add(mobjSysConfg);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.Name, "ComboBox4", TextCompare: false) == 0)
			{
				mobjSysConfg.Config_Name = Conversions.ToString(comboBox.Tag);
				if (comboBox.SelectedIndex == 0)
				{
					mobjSysConfg.Config_Value = "---- Selec ----";
				}
				else
				{
					mobjSysConfg.Config_Value = comboBox.Text;
				}
				mobjSysConfg.Saved_In = "RC";
				objModelArray.Add(mobjSysConfg);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.Name, "ComboBox", TextCompare: false) == 0)
			{
				mobjSysConfg.Config_Name = Conversions.ToString(comboBox.Tag);
				mobjSysConfg.Config_Value = comboBox.Text;
				mobjSysConfg.Saved_In = "RC";
				objModelArray.Add(mobjSysConfg);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.Name, "ComboBox1", TextCompare: false) == 0)
			{
				mobjSysConfg.Config_Name = Conversions.ToString(comboBox.Tag);
				mobjSysConfg.Config_Value = comboBox.Text;
				mobjSysConfg.Saved_In = "RC";
				objModelArray.Add(mobjSysConfg);
			}
		}
		mobjSysConfg.SELECTEDRECORD_ARRAYLIST = objModelArray;
	}

	private void frmRestaurantConfig_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmRestaurantConfig_Resize(object sender, EventArgs e)
	{
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	private void frmRestaurantConfig_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ReSetControls();
			FillCombos();
			string connectionString = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
			string text = connectionString;
			if (!text.Contains("Data Source"))
			{
				text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
				connectionString = text;
			}
			chkPrintKitchenSummary.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrintKitchenSummary", text).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0));
			chkPrintCompleteReceipt.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrintCompleteReceipt", text).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0));
			PrintChildtemsKitchenReceip.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("ChkPrintChildtemsKitchenReceip", text).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0));
			KitchenSummaryCopies.Text = global::Utility.Utility.GetSystemConfigurationValue("KitchenSummaryCopies", text);
			ComboBox4.Text = global::Utility.Utility.GetSystemConfigurationValue("RestaurantModeSelection", text);
			ComboBox.Text = global::Utility.Utility.GetSystemConfigurationValue("ProvisionalBillPrinter", text);
			ComboBox1.Text = global::Utility.Utility.GetSystemConfigurationValue("KitchenSummaryPrinter", text);
			chkEnableBatch.Checked = Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableBatchOnSale", text).ToString().ToUpper(), "TRUE", TextCompare: false) == 0, 1, 0));
			textServiceChargesPercent.Text = global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItemPer", text);
			string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("ServiceChargesFeeItem", text);
			textServiceChargesItem.Text = systemConfigurationValue;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(systemConfigurationValue, "", TextCompare: false) != 0)
			{
				using SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				string cmdText = "Select item_name from tblDefProducts inner Join tblProductItem On tbldefproducts.product_id = tblproductitem.Product_ID where tblProductItem.Product_item_ID = @ServiceChargesItem";
				using SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
				sqlCommand.Parameters.AddWithValue("@ServiceChargesItem", systemConfigurationValue);
				SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
				if (sqlDataReader.HasRows)
				{
					sqlDataReader.Read();
					textchargesItem.Text = sqlDataReader["item_name"].ToString();
				}
			}
			Label[] array = new Label[1] { Label8 };
			Label[] array2 = array;
			foreach (Label label in array2)
			{
				label.Font = new Font(label.Font.FontFamily, label.Font.Size + 5f, label.Font.Style);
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

	private void frmRestaurantConfig_Activated(object sender, EventArgs e)
	{
	}

	private void txtRestaurantTimer_TextChanged(object sender, EventArgs e)
	{
	}

	private void chkFinalBillOnKitchenBill_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void Label195_Click(object sender, EventArgs e)
	{
	}

	public void FillCombos(string Condition = "")
	{
		checked
		{
			try
			{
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
					ComboBox.Items.Add(PrinterSettings.InstalledPrinters[num2].ToString());
					ComboBox1.Items.Add(PrinterSettings.InstalledPrinters[num2].ToString());
					num2++;
				}
				object instance = new PrinterSettings();
				ComboBox.SelectedItem = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PrinterName", new object[0], null, null, null));
				ComboBox1.SelectedItem = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, null, "PrinterName", new object[0], null, null, null));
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

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void SetConfigurationBaseSetting()
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplySecurity
		this.ApplySecurity(Mode, Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		throw new NotImplementedException();
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	private void ddlRestaurantModeSelection_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void Label160_Click(object sender, EventArgs e)
	{
	}

	private void chkCompleteReceipt_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void GrpRestaurant_Enter(object sender, EventArgs e)
	{
	}

	private void cmbPrinter_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void lblComments_Click(object sender, EventArgs e)
	{
	}

	private void Label1_Click(object sender, EventArgs e)
	{
	}

	private void ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	public void GetAllRecords(string Condition = "")
	{
		throw new NotImplementedException();
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	private void Label2_Click(object sender, EventArgs e)
	{
	}

	private void KitchenSummaryCopies_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.Asc(e.KeyChar) != 8 && ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57)))
		{
			e.Handled = true;
		}
	}

	private void frmSystemConfiguration_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.U))
		{
			if (btnUpdate.Enabled)
			{
				Update();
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
					Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "System Configuration");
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
	}

	private void textServiceChargesItem_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			sender.ClearAfterSelection = false;
			textchargesItem.Text = textServiceChargesItem.ProductName;
			textServiceChargesItem.Text = Conversions.ToString(textServiceChargesItem.ProductItemID);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void textServiceChargesPercent_TextChanged(object sender, KeyPressEventArgs e)
	{
		if (Strings.Asc(e.KeyChar) != 8 && ((Strings.Asc(e.KeyChar) < 48) | (Strings.Asc(e.KeyChar) > 57)))
		{
			e.Handled = true;
		}
	}

	private void ComboBox4_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void ComboBox_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void KitchenSummaryCopies_TextChanged(object sender, EventArgs e)
	{
	}
}
