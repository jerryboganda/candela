using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmInventoryViewer : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("TabGRN")]
	private TabControl _TabGRN;

	[AccessedThroughProperty("TabPgPurchaseOrder")]
	private TabPage _TabPgPurchaseOrder;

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

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

	[AccessedThroughProperty("lstProducts")]
	private uiListControl _lstProducts;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lstColors")]
	private uiListControl _lstColors;

	[AccessedThroughProperty("lstSizes")]
	private uiListControl _lstSizes;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("chkInTransit")]
	private CheckBox _chkInTransit;

	[AccessedThroughProperty("chkPhysicalQty")]
	private CheckBox _chkPhysicalQty;

	[AccessedThroughProperty("btnGenerateBarcode")]
	private Button _btnGenerateBarcode;

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("uiCtrlProductCode")]
	private uiCtrlProductCode _uiCtrlProductCode;

	private NameValueCollection mobjControlList;

	internal virtual TabPage TabpgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgRecords = value;
		}
	}

	internal virtual TabControl TabGRN
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabGRN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabGRN = value;
		}
	}

	internal virtual TabPage TabPgPurchaseOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgPurchaseOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgPurchaseOrder = value;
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
			_btnExit = value;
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
			_btnCancel = value;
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
			_btnDelete = value;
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
			_btnUpdate = value;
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
			_btnSave = value;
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
			_btnNew = value;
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

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
		}
	}

	internal virtual uiListControl lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShops = value;
		}
	}

	internal virtual uiListControl lstProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstProducts = value;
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

	internal virtual uiListControl lstColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstColors = value;
		}
	}

	internal virtual uiListControl lstSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSizes = value;
		}
	}

	internal virtual uiListControl lstLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstLineItems = value;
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

	internal virtual CheckBox chkInTransit
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkInTransit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkInTransit = value;
		}
	}

	internal virtual CheckBox chkPhysicalQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPhysicalQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkPhysicalQty = value;
		}
	}

	internal virtual Button btnGenerateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateBarcode_Click;
			if (_btnGenerateBarcode != null)
			{
				_btnGenerateBarcode.Click -= value2;
			}
			_btnGenerateBarcode = value;
			if (_btnGenerateBarcode != null)
			{
				_btnGenerateBarcode.Click += value2;
			}
		}
	}

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
		}
	}

	internal virtual uiCtrlProductCode uiCtrlProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiCtrlProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiCtrlProductCode = value;
		}
	}

	[DebuggerNonUserCode]
	public frmInventoryViewer()
	{
		base.Load += frmInventoryViewer_Load;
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
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.TabGRN = new System.Windows.Forms.TabControl();
		this.TabPgPurchaseOrder = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnGenerateBarcode = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblProduct = new System.Windows.Forms.Label();
		this.uiCtrlProductCode = new Candela.uiCtrlProductCode();
		this.chkInTransit = new System.Windows.Forms.CheckBox();
		this.chkPhysicalQty = new System.Windows.Forms.CheckBox();
		this.lstColors = new Candela.uiListControl();
		this.lstSizes = new Candela.uiListControl();
		this.lstLineItems = new Candela.uiListControl();
		this.lstShops = new Candela.uiListControl();
		this.lstProducts = new Candela.uiListControl();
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
		this.TabpgRecords.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabGRN.SuspendLayout();
		this.TabPgPurchaseOrder.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabpgRecords.Controls.Add(this.GroupBox6);
		this.TabpgRecords.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgRecords = this.TabpgRecords;
		System.Drawing.Point location = new System.Drawing.Point(4, 22);
		tabpgRecords.Location = location;
		this.TabpgRecords.Name = "TabpgRecords";
		System.Windows.Forms.TabPage tabpgRecords2 = this.TabpgRecords;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabpgRecords2.Padding = padding;
		System.Windows.Forms.TabPage tabpgRecords3 = this.TabpgRecords;
		System.Drawing.Size size = new System.Drawing.Size(1020, 535);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Product(s) Stock View";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox6.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(7, 6);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(1006, 79);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 12;
		this.GroupBox6.TabStop = false;
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox7;
		location = new System.Drawing.Point(7, 91);
		groupBox3.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox7;
		size = new System.Drawing.Size(996, 438);
		groupBox4.Size = size;
		this.GroupBox7.TabIndex = 13;
		this.GroupBox7.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 392);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.TabGRN.Controls.Add(this.TabPgPurchaseOrder);
		this.TabGRN.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tabGRN = this.TabGRN;
		location = new System.Drawing.Point(0, 0);
		tabGRN.Location = location;
		System.Windows.Forms.TabControl tabGRN2 = this.TabGRN;
		padding = new System.Windows.Forms.Padding(0);
		tabGRN2.Margin = padding;
		this.TabGRN.Name = "TabGRN";
		System.Windows.Forms.TabControl tabGRN3 = this.TabGRN;
		location = new System.Drawing.Point(0, 0);
		tabGRN3.Padding = location;
		this.TabGRN.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabGRN4 = this.TabGRN;
		size = new System.Drawing.Size(1028, 561);
		tabGRN4.Size = size;
		this.TabGRN.TabIndex = 12;
		this.TabPgPurchaseOrder.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgPurchaseOrder = this.TabPgPurchaseOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgPurchaseOrder.Location = location;
		System.Windows.Forms.TabPage tabPgPurchaseOrder2 = this.TabPgPurchaseOrder;
		padding = new System.Windows.Forms.Padding(0);
		tabPgPurchaseOrder2.Margin = padding;
		this.TabPgPurchaseOrder.Name = "TabPgPurchaseOrder";
		System.Windows.Forms.TabPage tabPgPurchaseOrder3 = this.TabPgPurchaseOrder;
		size = new System.Drawing.Size(1020, 535);
		tabPgPurchaseOrder3.Size = size;
		this.TabPgPurchaseOrder.TabIndex = 0;
		this.TabPgPurchaseOrder.Text = "Select Product(s)/Shop(s) to view Stocks";
		this.TabPgPurchaseOrder.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnGenerateBarcode);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.lstColors);
		this.GroupBox1.Controls.Add(this.lstSizes);
		this.GroupBox1.Controls.Add(this.lstLineItems);
		this.GroupBox1.Controls.Add(this.lstShops);
		this.GroupBox1.Controls.Add(this.lstProducts);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(8, 3);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1004, 529);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.btnGenerateBarcode.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button = this.btnGenerateBarcode;
		location = new System.Drawing.Point(856, 490);
		button.Location = location;
		this.btnGenerateBarcode.Name = "btnGenerateBarcode";
		System.Windows.Forms.Button button2 = this.btnGenerateBarcode;
		size = new System.Drawing.Size(115, 33);
		button2.Size = size;
		this.btnGenerateBarcode.TabIndex = 13;
		this.btnGenerateBarcode.Text = "Generate Report >>>";
		this.btnGenerateBarcode.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.lblProduct);
		this.GroupBox2.Controls.Add(this.uiCtrlProductCode);
		this.GroupBox2.Controls.Add(this.chkInTransit);
		this.GroupBox2.Controls.Add(this.chkPhysicalQty);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox2;
		location = new System.Drawing.Point(6, 19);
		groupBox7.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox2;
		size = new System.Drawing.Size(626, 55);
		groupBox8.Size = size;
		this.GroupBox2.TabIndex = 12;
		this.GroupBox2.TabStop = false;
		System.Windows.Forms.Label label = this.lblProduct;
		location = new System.Drawing.Point(282, 21);
		label.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label2 = this.lblProduct;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblProduct.TabIndex = 13;
		this.lblProduct.Text = "Product Code";
		this.uiCtrlProductCode.AllowHold = false;
		this.uiCtrlProductCode.ApplyLineItemFilter = false;
		this.uiCtrlProductCode.ClearAfterSelection = true;
		this.uiCtrlProductCode.CombinitionCode = "";
		this.uiCtrlProductCode.CombinitionID = 0;
		this.uiCtrlProductCode.CombinitionName = "";
		this.uiCtrlProductCode.CostPrice = 0.0;
		this.uiCtrlProductCode.CustomerBarCodeEnabled = false;
		this.uiCtrlProductCode.EditMask = null;
		this.uiCtrlProductCode.FilterByLineItemCombo = null;
		this.uiCtrlProductCode.IsNewRecord = false;
		this.uiCtrlProductCode.KeepFocus = true;
		this.uiCtrlProductCode.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.LineItemID = 0;
		this.uiCtrlProductCode.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.uiCtrlProductCode;
		location = new System.Drawing.Point(393, 16);
		obj.Location = location;
		this.uiCtrlProductCode.Name = "uiCtrlProductCode";
		this.uiCtrlProductCode.NewMode = false;
		this.uiCtrlProductCode.Price = 0.0;
		this.uiCtrlProductCode.ProductCode = "";
		this.uiCtrlProductCode.ProductCombinitionID = 0;
		this.uiCtrlProductCode.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.ProductID = 0;
		this.uiCtrlProductCode.ProductItemID = 0;
		this.uiCtrlProductCode.ProductTemplateKey = System.Windows.Forms.Keys.None;
		Candela.uiCtrlProductCode obj2 = this.uiCtrlProductCode;
		size = new System.Drawing.Size(213, 20);
		obj2.Size = size;
		this.uiCtrlProductCode.SizeCode = "";
		this.uiCtrlProductCode.SizeID = 0;
		this.uiCtrlProductCode.SizeName = "";
		this.uiCtrlProductCode.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.uiCtrlProductCode.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.uiCtrlProductCode.Stock = 0.0;
		this.uiCtrlProductCode.TabIndex = 12;
		this.uiCtrlProductCode.Tag = null;
		this.uiCtrlProductCode.VAT = 0.0;
		this.chkInTransit.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkInTransit;
		location = new System.Drawing.Point(141, 19);
		checkBox.Location = location;
		this.chkInTransit.Name = "chkInTransit";
		System.Windows.Forms.CheckBox checkBox2 = this.chkInTransit;
		size = new System.Drawing.Size(67, 17);
		checkBox2.Size = size;
		this.chkInTransit.TabIndex = 0;
		this.chkInTransit.Text = "InTransit";
		this.chkInTransit.UseVisualStyleBackColor = true;
		this.chkPhysicalQty.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPhysicalQty;
		location = new System.Drawing.Point(8, 19);
		checkBox3.Location = location;
		this.chkPhysicalQty.Name = "chkPhysicalQty";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPhysicalQty;
		size = new System.Drawing.Size(84, 17);
		checkBox4.Size = size;
		this.chkPhysicalQty.TabIndex = 0;
		this.chkPhysicalQty.Text = "Physical Qty";
		this.chkPhysicalQty.UseVisualStyleBackColor = true;
		this.lstColors.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstColors.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstColors.BackColor = System.Drawing.Color.Transparent;
		this.lstColors.disableWhenChecked = false;
		this.lstColors.HeadingLabelName = null;
		this.lstColors.HeadingText = "Color";
		Candela.uiListControl obj3 = this.lstColors;
		location = new System.Drawing.Point(771, 279);
		obj3.Location = location;
		this.lstColors.Name = "lstColors";
		this.lstColors.ShowAddNewButton = false;
		this.lstColors.ShowInverse = true;
		this.lstColors.ShowMagnifierButton = false;
		this.lstColors.ShowNoCheck = false;
		this.lstColors.ShowResetAllButton = false;
		this.lstColors.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstColors;
		size = new System.Drawing.Size(227, 192);
		obj4.Size = size;
		this.lstColors.TabIndex = 0;
		this.lstColors.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstSizes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSizes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSizes.BackColor = System.Drawing.Color.Transparent;
		this.lstSizes.disableWhenChecked = false;
		this.lstSizes.HeadingLabelName = null;
		this.lstSizes.HeadingText = "Size";
		Candela.uiListControl obj5 = this.lstSizes;
		location = new System.Drawing.Point(771, 80);
		obj5.Location = location;
		this.lstSizes.Name = "lstSizes";
		this.lstSizes.ShowAddNewButton = false;
		this.lstSizes.ShowInverse = true;
		this.lstSizes.ShowMagnifierButton = false;
		this.lstSizes.ShowNoCheck = false;
		this.lstSizes.ShowResetAllButton = false;
		this.lstSizes.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstSizes;
		size = new System.Drawing.Size(227, 181);
		obj6.Size = size;
		this.lstSizes.TabIndex = 0;
		this.lstSizes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.HeadingLabelName = null;
		this.lstLineItems.HeadingText = "Line Items";
		Candela.uiListControl obj7 = this.lstLineItems;
		location = new System.Drawing.Point(270, 80);
		obj7.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstLineItems;
		size = new System.Drawing.Size(227, 391);
		obj8.Size = size;
		this.lstLineItems.TabIndex = 0;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.HeadingLabelName = null;
		this.lstShops.HeadingText = "Shops";
		Candela.uiListControl obj9 = this.lstShops;
		location = new System.Drawing.Point(15, 80);
		obj9.Location = location;
		this.lstShops.Name = "lstShops";
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = false;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = false;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstShops;
		size = new System.Drawing.Size(227, 391);
		obj10.Size = size;
		this.lstShops.TabIndex = 0;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstProducts.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProducts.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProducts.BackColor = System.Drawing.Color.Transparent;
		this.lstProducts.disableWhenChecked = false;
		this.lstProducts.HeadingLabelName = null;
		this.lstProducts.HeadingText = "Products";
		Candela.uiListControl obj11 = this.lstProducts;
		location = new System.Drawing.Point(512, 80);
		obj11.Location = location;
		this.lstProducts.Name = "lstProducts";
		this.lstProducts.ShowAddNewButton = false;
		this.lstProducts.ShowInverse = true;
		this.lstProducts.ShowMagnifierButton = false;
		this.lstProducts.ShowNoCheck = false;
		this.lstProducts.ShowResetAllButton = false;
		this.lstProducts.ShowSelectall = true;
		Candela.uiListControl obj12 = this.lstProducts;
		size = new System.Drawing.Size(227, 391);
		obj12.Size = size;
		this.lstProducts.TabIndex = 0;
		this.lstProducts.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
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
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 13;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 6;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 8;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 9;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabGRN);
		this.Name = "frmInventoryViewer";
		this.Text = "frmInventoryViewer";
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabGRN.ResumeLayout(false);
		this.TabPgPurchaseOrder.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmInventoryViewer_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetButtonImages();
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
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
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void btnGenerateBarcode_Click(object sender, EventArgs e)
	{
	}
}
