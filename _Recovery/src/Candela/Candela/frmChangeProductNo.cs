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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmChangeProductNo : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabChangeProductNo")]
	private TabControl _TabChangeProductNo;

	[AccessedThroughProperty("TabPgChangeProductNo")]
	private TabPage _TabPgChangeProductNo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblNewProductFrom")]
	private Label _lblNewProductFrom;

	[AccessedThroughProperty("lblOldProductFrom")]
	private Label _lblOldProductFrom;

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

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("optSelectedProducts")]
	private RadioButton _optSelectedProducts;

	[AccessedThroughProperty("optProductRange")]
	private RadioButton _optProductRange;

	[AccessedThroughProperty("lblOldProductTo")]
	private Label _lblOldProductTo;

	[AccessedThroughProperty("lblNewProductTo")]
	private Label _lblNewProductTo;

	[AccessedThroughProperty("txtOldProductTo")]
	private uiCtrlProductCode _txtOldProductTo;

	[AccessedThroughProperty("txtOldProductFrom")]
	private uiCtrlProductCode _txtOldProductFrom;

	[AccessedThroughProperty("txtNewProductTo")]
	private MaskedTextBox _txtNewProductTo;

	[AccessedThroughProperty("txtNewProductFrom")]
	private MaskedTextBox _txtNewProductFrom;

	private NameValueCollection mobjControlList;

	private ChangeProductNo mobjModel;

	private int intProductCodeLength;

	private int intProductDataType;

	private bool blnAssortmentEnabled;

	internal virtual TabControl TabChangeProductNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabChangeProductNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabChangeProductNo = value;
		}
	}

	internal virtual TabPage TabPgChangeProductNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgChangeProductNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgChangeProductNo = value;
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

	internal virtual Label lblNewProductFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNewProductFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNewProductFrom = value;
		}
	}

	internal virtual Label lblOldProductFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOldProductFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOldProductFrom = value;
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

	internal virtual RadioButton optSelectedProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSelectedProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optSelectedProducts_CheckedChanged;
			if (_optSelectedProducts != null)
			{
				_optSelectedProducts.CheckedChanged -= value2;
			}
			_optSelectedProducts = value;
			if (_optSelectedProducts != null)
			{
				_optSelectedProducts.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optProductRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _optProductRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optProductRange = value;
		}
	}

	internal virtual Label lblOldProductTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOldProductTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOldProductTo = value;
		}
	}

	internal virtual Label lblNewProductTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblNewProductTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblNewProductTo = value;
		}
	}

	internal virtual uiCtrlProductCode txtOldProductTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOldProductTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtOldProductTo_LostFocus;
			if (_txtOldProductTo != null)
			{
				_txtOldProductTo.Leave -= value2;
			}
			_txtOldProductTo = value;
			if (_txtOldProductTo != null)
			{
				_txtOldProductTo.Leave += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode txtOldProductFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOldProductFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtOldProductFrom_Load;
			EventHandler value3 = txtOldProductFrom_LostFocus;
			uiCtrlProductCode.Product obj = txtOldProductFrom_GetProduct;
			if (_txtOldProductFrom != null)
			{
				_txtOldProductFrom.Load -= value2;
				_txtOldProductFrom.Leave -= value3;
				_txtOldProductFrom.GetProduct -= obj;
			}
			_txtOldProductFrom = value;
			if (_txtOldProductFrom != null)
			{
				_txtOldProductFrom.Load += value2;
				_txtOldProductFrom.Leave += value3;
				_txtOldProductFrom.GetProduct += obj;
			}
		}
	}

	internal virtual MaskedTextBox txtNewProductTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNewProductTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtNewProductFrom_KeyPress;
			EventHandler value3 = txtNewProductTo_LostFocus;
			if (_txtNewProductTo != null)
			{
				_txtNewProductTo.KeyPress -= value2;
				_txtNewProductTo.LostFocus -= value3;
			}
			_txtNewProductTo = value;
			if (_txtNewProductTo != null)
			{
				_txtNewProductTo.KeyPress += value2;
				_txtNewProductTo.LostFocus += value3;
			}
		}
	}

	internal virtual MaskedTextBox txtNewProductFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtNewProductFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtNewProductFrom_KeyPress;
			EventHandler value3 = txtNewProductFrom_LostFocus;
			EventHandler value4 = txtNewProductFrom_GotFocus;
			if (_txtNewProductFrom != null)
			{
				_txtNewProductFrom.KeyPress -= value2;
				_txtNewProductFrom.LostFocus -= value3;
				_txtNewProductFrom.GotFocus -= value4;
			}
			_txtNewProductFrom = value;
			if (_txtNewProductFrom != null)
			{
				_txtNewProductFrom.KeyPress += value2;
				_txtNewProductFrom.LostFocus += value3;
				_txtNewProductFrom.GotFocus += value4;
			}
		}
	}

	public frmChangeProductNo()
	{
		base.FormClosing += frmChangeProductNo_FormClosing;
		base.Resize += frmChangeProductNo_Resize;
		base.Load += frmChangeProductNo_Load;
		base.Activated += frmChangeProductNo_Activated;
		base.KeyDown += frmChangeProductNo_KeyDown;
		__ENCAddToList(this);
		blnAssortmentEnabled = false;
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
		this.TabChangeProductNo = new System.Windows.Forms.TabControl();
		this.TabPgChangeProductNo = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.txtNewProductTo = new System.Windows.Forms.MaskedTextBox();
		this.txtNewProductFrom = new System.Windows.Forms.MaskedTextBox();
		this.txtOldProductFrom = new Candela.uiCtrlProductCode();
		this.txtOldProductTo = new Candela.uiCtrlProductCode();
		this.lblOldProductTo = new System.Windows.Forms.Label();
		this.lblNewProductTo = new System.Windows.Forms.Label();
		this.lblOldProductFrom = new System.Windows.Forms.Label();
		this.lblNewProductFrom = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.optSelectedProducts = new System.Windows.Forms.RadioButton();
		this.optProductRange = new System.Windows.Forms.RadioButton();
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
		this.TabChangeProductNo.SuspendLayout();
		this.TabPgChangeProductNo.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabChangeProductNo.Controls.Add(this.TabPgChangeProductNo);
		System.Windows.Forms.TabControl tabChangeProductNo = this.TabChangeProductNo;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabChangeProductNo.Location = location;
		System.Windows.Forms.TabControl tabChangeProductNo2 = this.TabChangeProductNo;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabChangeProductNo2.Margin = margin;
		this.TabChangeProductNo.Name = "TabChangeProductNo";
		System.Windows.Forms.TabControl tabChangeProductNo3 = this.TabChangeProductNo;
		location = new System.Drawing.Point(0, 0);
		tabChangeProductNo3.Padding = location;
		this.TabChangeProductNo.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabChangeProductNo4 = this.TabChangeProductNo;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabChangeProductNo4.Size = size;
		this.TabChangeProductNo.TabIndex = 0;
		this.TabPgChangeProductNo.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgChangeProductNo = this.TabPgChangeProductNo;
		location = new System.Drawing.Point(4, 22);
		tabPgChangeProductNo.Location = location;
		System.Windows.Forms.TabPage tabPgChangeProductNo2 = this.TabPgChangeProductNo;
		margin = new System.Windows.Forms.Padding(0);
		tabPgChangeProductNo2.Margin = margin;
		this.TabPgChangeProductNo.Name = "TabPgChangeProductNo";
		System.Windows.Forms.TabPage tabPgChangeProductNo3 = this.TabPgChangeProductNo;
		size = new System.Drawing.Size(1020, 530);
		tabPgChangeProductNo3.Size = size;
		this.TabPgChangeProductNo.TabIndex = 0;
		this.TabPgChangeProductNo.Text = "Change Product No.";
		this.TabPgChangeProductNo.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1005, 519);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Controls.Add(this.txtNewProductTo);
		this.GroupBox3.Controls.Add(this.txtNewProductFrom);
		this.GroupBox3.Controls.Add(this.txtOldProductFrom);
		this.GroupBox3.Controls.Add(this.txtOldProductTo);
		this.GroupBox3.Controls.Add(this.lblOldProductTo);
		this.GroupBox3.Controls.Add(this.lblNewProductTo);
		this.GroupBox3.Controls.Add(this.lblOldProductFrom);
		this.GroupBox3.Controls.Add(this.lblNewProductFrom);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(8, 104);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(620, 97);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.txtNewProductTo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.MaskedTextBox maskedTextBox = this.txtNewProductTo;
		location = new System.Drawing.Point(380, 53);
		maskedTextBox.Location = location;
		this.txtNewProductTo.Name = "txtNewProductTo";
		this.txtNewProductTo.PromptChar = ' ';
		this.txtNewProductTo.ReadOnly = true;
		System.Windows.Forms.MaskedTextBox maskedTextBox2 = this.txtNewProductTo;
		size = new System.Drawing.Size(191, 20);
		maskedTextBox2.Size = size;
		this.txtNewProductTo.TabIndex = 7;
		this.txtNewProductFrom.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.MaskedTextBox maskedTextBox3 = this.txtNewProductFrom;
		location = new System.Drawing.Point(98, 53);
		maskedTextBox3.Location = location;
		this.txtNewProductFrom.Name = "txtNewProductFrom";
		this.txtNewProductFrom.PromptChar = ' ';
		System.Windows.Forms.MaskedTextBox maskedTextBox4 = this.txtNewProductFrom;
		size = new System.Drawing.Size(192, 20);
		maskedTextBox4.Size = size;
		this.txtNewProductFrom.TabIndex = 5;
		this.txtOldProductFrom.AllowHold = false;
		this.txtOldProductFrom.AllowiWeightBarCodeScanning = false;
		this.txtOldProductFrom.ApplyLineItemFilter = false;
		this.txtOldProductFrom.BarcodeType = "";
		this.txtOldProductFrom.batchNo = "";
		this.txtOldProductFrom.ClearAfterSelection = false;
		this.txtOldProductFrom.CombinitionCode = "";
		this.txtOldProductFrom.CombinitionID = 0;
		this.txtOldProductFrom.CombinitionName = "";
		this.txtOldProductFrom.CompleteLengthWhenEmpty = true;
		this.txtOldProductFrom.ConFactor = 0.0;
		this.txtOldProductFrom.CostPrice = 0.0;
		this.txtOldProductFrom.CustomerBarCodeEnabled = false;
		this.txtOldProductFrom.EditMask = "";
		this.txtOldProductFrom.FilterByLineItemCombo = null;
		this.txtOldProductFrom.IsLoyaltyClubItem = false;
		this.txtOldProductFrom.IsNestedBarcode = false;
		this.txtOldProductFrom.IsNewRecord = true;
		this.txtOldProductFrom.IsOneLoadLineItem = false;
		this.txtOldProductFrom.IsWeightedBarcode = false;
		this.txtOldProductFrom.KeepFocus = true;
		this.txtOldProductFrom.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.LastSelectedLineItem = null;
		this.txtOldProductFrom.LineItemID = 0;
		this.txtOldProductFrom.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.txtOldProductFrom;
		location = new System.Drawing.Point(98, 28);
		obj.Location = location;
		this.txtOldProductFrom.Name = "txtOldProductFrom";
		this.txtOldProductFrom.NestedBarcodeID = 0L;
		this.txtOldProductFrom.NestedBarcodePackQty = 0.0;
		this.txtOldProductFrom.NewMode = false;
		this.txtOldProductFrom.Price = 0.0;
		this.txtOldProductFrom.ProdControl = null;
		this.txtOldProductFrom.ProductCode = "";
		this.txtOldProductFrom.ProductCombinitionID = 0;
		this.txtOldProductFrom.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtOldProductFrom.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.ProductID = 0;
		this.txtOldProductFrom.ProductItemID = 0;
		this.txtOldProductFrom.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtOldProductFrom.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtOldProductFrom;
		size = new System.Drawing.Size(212, 20);
		obj2.Size = size;
		this.txtOldProductFrom.SizeCode = "";
		this.txtOldProductFrom.SizeID = 0;
		this.txtOldProductFrom.SizeName = "";
		this.txtOldProductFrom.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtOldProductFrom.Stock = 0.0;
		this.txtOldProductFrom.SupplierID = "";
		this.txtOldProductFrom.TabIndex = 1;
		this.txtOldProductFrom.Tag = "";
		this.txtOldProductFrom.UsingForSessions = false;
		this.txtOldProductFrom.VAT = 0.0;
		this.txtOldProductFrom.VatType = "";
		this.txtOldProductFrom.VatValue = 0.0;
		this.txtOldProductFrom.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.AllowHold = false;
		this.txtOldProductTo.AllowiWeightBarCodeScanning = false;
		this.txtOldProductTo.ApplyLineItemFilter = false;
		this.txtOldProductTo.BarcodeType = "";
		this.txtOldProductTo.batchNo = "";
		this.txtOldProductTo.ClearAfterSelection = false;
		this.txtOldProductTo.CombinitionCode = "";
		this.txtOldProductTo.CombinitionID = 0;
		this.txtOldProductTo.CombinitionName = "";
		this.txtOldProductTo.CompleteLengthWhenEmpty = true;
		this.txtOldProductTo.ConFactor = 0.0;
		this.txtOldProductTo.CostPrice = 0.0;
		this.txtOldProductTo.CustomerBarCodeEnabled = false;
		this.txtOldProductTo.EditMask = "";
		this.txtOldProductTo.FilterByLineItemCombo = null;
		this.txtOldProductTo.IsLoyaltyClubItem = false;
		this.txtOldProductTo.IsNestedBarcode = false;
		this.txtOldProductTo.IsNewRecord = false;
		this.txtOldProductTo.IsOneLoadLineItem = false;
		this.txtOldProductTo.IsWeightedBarcode = false;
		this.txtOldProductTo.KeepFocus = true;
		this.txtOldProductTo.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.LastSelectedLineItem = null;
		this.txtOldProductTo.LineItemID = 0;
		this.txtOldProductTo.LineItemName = "";
		Candela.uiCtrlProductCode obj3 = this.txtOldProductTo;
		location = new System.Drawing.Point(380, 27);
		obj3.Location = location;
		this.txtOldProductTo.Name = "txtOldProductTo";
		this.txtOldProductTo.NestedBarcodeID = 0L;
		this.txtOldProductTo.NestedBarcodePackQty = 0.0;
		this.txtOldProductTo.NewMode = false;
		this.txtOldProductTo.Price = 0.0;
		this.txtOldProductTo.ProdControl = null;
		this.txtOldProductTo.ProductCode = "";
		this.txtOldProductTo.ProductCombinitionID = 0;
		this.txtOldProductTo.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.txtOldProductTo.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.ProductID = 0;
		this.txtOldProductTo.ProductItemID = 0;
		this.txtOldProductTo.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtOldProductTo.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj4 = this.txtOldProductTo;
		size = new System.Drawing.Size(212, 20);
		obj4.Size = size;
		this.txtOldProductTo.SizeCode = "";
		this.txtOldProductTo.SizeID = 0;
		this.txtOldProductTo.SizeName = "";
		this.txtOldProductTo.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtOldProductTo.Stock = 0.0;
		this.txtOldProductTo.SupplierID = "";
		this.txtOldProductTo.TabIndex = 3;
		this.txtOldProductTo.Tag = "";
		this.txtOldProductTo.UsingForSessions = false;
		this.txtOldProductTo.VAT = 0.0;
		this.txtOldProductTo.VatType = "";
		this.txtOldProductTo.VatValue = 0.0;
		this.txtOldProductTo.WhichKeyPressed = System.Windows.Forms.Keys.None;
		System.Windows.Forms.Label label = this.lblOldProductTo;
		location = new System.Drawing.Point(327, 28);
		label.Location = location;
		this.lblOldProductTo.Name = "lblOldProductTo";
		System.Windows.Forms.Label label2 = this.lblOldProductTo;
		size = new System.Drawing.Size(49, 20);
		label2.Size = size;
		this.lblOldProductTo.TabIndex = 2;
		this.lblOldProductTo.Text = "To";
		this.lblOldProductTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Label label3 = this.lblNewProductTo;
		location = new System.Drawing.Point(328, 54);
		label3.Location = location;
		this.lblNewProductTo.Name = "lblNewProductTo";
		System.Windows.Forms.Label label4 = this.lblNewProductTo;
		size = new System.Drawing.Size(49, 20);
		label4.Size = size;
		this.lblNewProductTo.TabIndex = 6;
		this.lblNewProductTo.Text = "To";
		this.lblNewProductTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Label label5 = this.lblOldProductFrom;
		location = new System.Drawing.Point(9, 27);
		label5.Location = location;
		this.lblOldProductFrom.Name = "lblOldProductFrom";
		System.Windows.Forms.Label label6 = this.lblOldProductFrom;
		size = new System.Drawing.Size(86, 20);
		label6.Size = size;
		this.lblOldProductFrom.TabIndex = 0;
		this.lblOldProductFrom.Text = "Old Product #";
		this.lblOldProductFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		System.Windows.Forms.Label label7 = this.lblNewProductFrom;
		location = new System.Drawing.Point(9, 53);
		label7.Location = location;
		this.lblNewProductFrom.Name = "lblNewProductFrom";
		System.Windows.Forms.Label label8 = this.lblNewProductFrom;
		size = new System.Drawing.Size(84, 20);
		label8.Size = size;
		this.lblNewProductFrom.TabIndex = 4;
		this.lblNewProductFrom.Text = "New Product #";
		this.lblNewProductFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.GroupBox2.Controls.Add(this.optSelectedProducts);
		this.GroupBox2.Controls.Add(this.optProductRange);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(8, 26);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(620, 72);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.optSelectedProducts.AutoSize = true;
		this.optSelectedProducts.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optSelectedProducts;
		location = new System.Drawing.Point(98, 28);
		radioButton.Location = location;
		this.optSelectedProducts.Name = "optSelectedProducts";
		System.Windows.Forms.RadioButton radioButton2 = this.optSelectedProducts;
		size = new System.Drawing.Size(122, 17);
		radioButton2.Size = size;
		this.optSelectedProducts.TabIndex = 0;
		this.optSelectedProducts.TabStop = true;
		this.optSelectedProducts.Text = "By Selected Product";
		this.optSelectedProducts.UseVisualStyleBackColor = true;
		this.optProductRange.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optProductRange;
		location = new System.Drawing.Point(380, 28);
		radioButton3.Location = location;
		this.optProductRange.Name = "optProductRange";
		System.Windows.Forms.RadioButton radioButton4 = this.optProductRange;
		size = new System.Drawing.Size(112, 17);
		radioButton4.Size = size;
		this.optProductRange.TabIndex = 1;
		this.optProductRange.Text = "By Product Range";
		this.optProductRange.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 1;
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
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabChangeProductNo);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmChangeProductNo";
		this.Text = "Change Product No";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabChangeProductNo.ResumeLayout(false);
		this.TabPgChangeProductNo.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void HidToSection()
	{
		lblOldProductTo.Visible = false;
		txtOldProductTo.Visible = false;
		lblNewProductTo.Visible = false;
		txtNewProductTo.Visible = false;
	}

	public void ShowToSection()
	{
		lblOldProductTo.Visible = true;
		txtOldProductTo.Visible = true;
		lblNewProductTo.Visible = true;
		txtNewProductTo.Visible = true;
	}

	private void optSelectedProducts_CheckedChanged(object sender, EventArgs e)
	{
		if (optSelectedProducts.Checked)
		{
			HidToSection();
		}
		else
		{
			ShowToSection();
		}
	}

	private void txtOldProductFrom_GetProduct(uiCtrlProductCode sender)
	{
		txtNewProductFrom.Text = string.Empty;
	}

	private void txtOldProductFrom_LostFocus(object sender, EventArgs e)
	{
		string text = txtOldProductFrom.Text;
		txtOldProductTo.Text = txtOldProductFrom.txtProductCode.Text;
	}

	private void txtNewProductFrom_GotFocus(object sender, EventArgs e)
	{
		if (txtOldProductFrom.txtProductCode.TextLength > 0 && txtOldProductFrom.LineItemID > 0)
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], "[Line Item ID] = " + Conversions.ToString(txtOldProductFrom.LineItemID));
			if (filterDataFromDataTable.Count > 0)
			{
				blnAssortmentEnabled = Conversions.ToBoolean(filterDataFromDataTable.ToTable().Rows[0]["With Size color"].ToString());
			}
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")) && !blnAssortmentEnabled)
			{
			}
		}
	}

	private void txtNewProductFrom_LostFocus(object sender, EventArgs e)
	{
		try
		{
			string text = txtNewProductFrom.Text;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()], "[Line Item ID] = " + Conversions.ToString(txtOldProductFrom.LineItemID));
			blnAssortmentEnabled = Conversions.ToBoolean(filterDataFromDataTable.ToTable().Rows[0]["With Size color"]);
			if (blnAssortmentEnabled)
			{
				txtNewProductFrom.Text = text.PadLeft(checked(txtNewProductFrom.Mask.Length - 1), '0');
			}
			txtNewProductTo.Text = txtNewProductFrom.Text;
			if (optProductRange.Checked)
			{
				txtNewProductTo.Text = Conversions.ToString(Conversions.ToDouble(txtNewProductTo.Text) + (Conversions.ToDouble(txtOldProductTo.Text) - Conversions.ToDouble(txtOldProductFrom.Text)));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void txtOldProductTo_LostFocus(object sender, EventArgs e)
	{
		string text = txtOldProductTo.txtProductCode.Text;
		if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
		{
			txtOldProductTo.Text = text.PadLeft(checked(txtOldProductTo.txtProductCode.Mask.Length - 1), '0');
		}
	}

	private void txtNewProductTo_LostFocus(object sender, EventArgs e)
	{
		string text = txtNewProductTo.Text;
		if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
		{
			txtNewProductTo.Text = text.PadLeft(checked(txtNewProductTo.Mask.Length - 1), '0');
		}
		else if (Strings.Len(txtNewProductTo.Text) < 3)
		{
			txtNewProductTo.Text = text.PadLeft(3, '0');
		}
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
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
		try
		{
			mobjModel = new ChangeProductNo();
			ChangeProductNo changeProductNo = mobjModel;
			if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code")))
			{
				changeProductNo.CodeLength = checked(txtNewProductFrom.Mask.Length - 1);
			}
			else
			{
				changeProductNo.CodeLength = 3;
			}
			changeProductNo.OldProductIdFrom = txtOldProductFrom.txtProductCode.Text;
			changeProductNo.OldProductIdTo = txtOldProductTo.txtProductCode.Text;
			string text = txtNewProductFrom.Text;
			while (text.IndexOf(" ") != -1)
			{
				text = text.Replace(" ", string.Empty);
			}
			changeProductNo.NewProductIdFrom = text;
			changeProductNo.NewProductIdTo = txtNewProductTo.Text;
			if (optSelectedProducts.Checked)
			{
				changeProductNo.ChangeType = "Single";
			}
			else
			{
				changeProductNo.ChangeType = "Range";
			}
			changeProductNo.ActivityLog.ShopID = -1;
			changeProductNo.ActivityLog.ScreenTitle = TabPgChangeProductNo.Text;
			changeProductNo.ActivityLog.LogGroup = "Utilities";
			changeProductNo.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			changeProductNo.ProductID = txtOldProductFrom.ProductID;
			changeProductNo = null;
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
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtNewProductFrom.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtNewProductFrom.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtOldProductFrom.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
					txtOldProductFrom.Focus();
					return false;
				}
			}
			FillModel();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0)
			{
			}
			new ChangePorductNoDal().IsValidateForSave(mobjModel);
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

	public void ReSetControls(string Condition = "")
	{
		txtOldProductFrom.ResetText();
		txtOldProductTo.ResetText();
		txtNewProductFrom.ResetText();
		txtNewProductTo.ResetText();
		ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		txtOldProductFrom.txtProductCode.Focus();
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
				if (dialogResult == DialogResult.Yes && new ChangePorductNoDal().Update(mobjModel))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
					ReSetControls();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtNewProductFrom.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				txtNewProductFrom.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gMsgSourceRangeValidation"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message);
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gMsgCodeInGivenRangeValidation"), TextCompare: false) != 0)
				{
					txtNewProductFrom.Focus();
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message);
			}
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

	private void frmChangeProductNo_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmChangeProductNo_Resize(object sender, EventArgs e)
	{
	}

	private void frmChangeProductNo_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ReSetControls();
			optProductRange.Visible = false;
			txtNewProductFrom.Width = txtOldProductFrom.txtProductCode.Width;
			txtNewProductTo.Width = txtOldProductTo.txtProductCode.Width;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmChangeProductNo_Activated(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				GetAllRecords();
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
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void cmbLineItems_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void frmChangeProductNo_KeyDown(object sender, KeyEventArgs e)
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
				else if (e.KeyCode == Keys.F1)
				{
					txtOldProductFrom.Focus();
					txtOldProductFrom.txtProductCode.SelectAll();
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Change Product Code");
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

	private void txtNewProductFrom_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.Asc(e.KeyChar) == 32)
		{
			e.Handled = true;
			e.KeyChar = '\0';
		}
	}

	private void txtOldProductFrom_Load(object sender, EventArgs e)
	{
	}
}
