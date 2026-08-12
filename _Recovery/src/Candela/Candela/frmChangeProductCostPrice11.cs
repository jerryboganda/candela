using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
public class frmChangeProductCostPrice11 : Form, IGeneral
{
	public enum EnumGridChangeProductCostPrice
	{
		ProductItemId,
		ProductCode,
		ProductName,
		Sizes,
		Combinations,
		RRate,
		CRate,
		NRate
	}

	public enum EnumGridLineItems
	{
		Selector,
		LineItemId,
		LineItemCode
	}

	public enum EnumGridProductInfo
	{
		Selector,
		ProductItemId,
		ProductCode
	}

	public enum EnumCboActions
	{
		SelectVal,
		Per_Of_RetailPrice,
		Per_Of_CostPrice,
		Flate_Increament,
		Flate_Decreament
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabChangeProdCostPrice")]
	private TabControl _TabChangeProdCostPrice;

	[AccessedThroughProperty("TabPgChangeProdCostPrice")]
	private TabPage _TabPgChangeProdCostPrice;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblSelectProduct")]
	private Label _lblSelectProduct;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("chkShowProductDetails")]
	private CheckBox _chkShowProductDetails;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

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

	[AccessedThroughProperty("lstProducts")]
	private uiListControl _lstProducts;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnGeneratePrice")]
	private Button _btnGeneratePrice;

	[AccessedThroughProperty("txtValue")]
	private TextBox _txtValue;

	[AccessedThroughProperty("cboActions")]
	private ComboBox _cboActions;

	[AccessedThroughProperty("lblValue")]
	private Label _lblValue;

	[AccessedThroughProperty("lblAction")]
	private Label _lblAction;

	private NameValueCollection mobjControlList;

	private ProductItem mobjModel;

	private List<ProductItem> lstProductItems;

	private int intPkId;

	internal virtual TabControl TabChangeProdCostPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabChangeProdCostPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabChangeProdCostPrice = value;
		}
	}

	internal virtual TabPage TabPgChangeProdCostPrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgChangeProdCostPrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgChangeProdCostPrice = value;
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
			RowLoadEventHandler value2 = grdAllRecords_LoadingRow;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.LoadingRow += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar1 = value;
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

	internal virtual Label lblSelectProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSelectProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSelectProduct = value;
		}
	}

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkShowProductDetails
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowProductDetails;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowProductDetails_CheckedChanged;
			if (_chkShowProductDetails != null)
			{
				_chkShowProductDetails.CheckedChanged -= value2;
			}
			_chkShowProductDetails = value;
			if (_chkShowProductDetails != null)
			{
				_chkShowProductDetails.CheckedChanged += value2;
			}
		}
	}

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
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
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChaned;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned -= obj;
			}
			_lstLineItems = value;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned += obj;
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

	internal virtual Button btnGeneratePrice
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGeneratePrice;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGeneratePrice_Click;
			if (_btnGeneratePrice != null)
			{
				_btnGeneratePrice.Click -= value2;
			}
			_btnGeneratePrice = value;
			if (_btnGeneratePrice != null)
			{
				_btnGeneratePrice.Click += value2;
			}
		}
	}

	internal virtual TextBox txtValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtValue_TextChanged;
			if (_txtValue != null)
			{
				_txtValue.TextChanged -= value2;
			}
			_txtValue = value;
			if (_txtValue != null)
			{
				_txtValue.TextChanged += value2;
			}
		}
	}

	internal virtual ComboBox cboActions
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboActions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboActions = value;
		}
	}

	internal virtual Label lblValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblValue = value;
		}
	}

	internal virtual Label lblAction
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblAction;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblAction = value;
		}
	}

	[DebuggerNonUserCode]
	public frmChangeProductCostPrice11()
	{
		base.Resize += frmChangeProductCostPrice_Resize;
		base.Load += frmChangeProductCostPrice_Load;
		base.KeyDown += frmChangeProductCostPrice_KeyDown;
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
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.TabChangeProdCostPrice = new System.Windows.Forms.TabControl();
		this.TabPgChangeProdCostPrice = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnGeneratePrice = new System.Windows.Forms.Button();
		this.txtValue = new System.Windows.Forms.TextBox();
		this.cboActions = new System.Windows.Forms.ComboBox();
		this.lblValue = new System.Windows.Forms.Label();
		this.lblAction = new System.Windows.Forms.Label();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lstProducts = new Candela.uiListControl();
		this.lstLineItems = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.chkShowProductDetails = new System.Windows.Forms.CheckBox();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lblSelectProduct = new System.Windows.Forms.Label();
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
		this.TabChangeProdCostPrice.SuspendLayout();
		this.TabPgChangeProdCostPrice.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabChangeProdCostPrice.Controls.Add(this.TabPgChangeProdCostPrice);
		System.Windows.Forms.TabControl tabChangeProdCostPrice = this.TabChangeProdCostPrice;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabChangeProdCostPrice.Location = location;
		System.Windows.Forms.TabControl tabChangeProdCostPrice2 = this.TabChangeProdCostPrice;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabChangeProdCostPrice2.Margin = margin;
		this.TabChangeProdCostPrice.Name = "TabChangeProdCostPrice";
		System.Windows.Forms.TabControl tabChangeProdCostPrice3 = this.TabChangeProdCostPrice;
		location = new System.Drawing.Point(0, 0);
		tabChangeProdCostPrice3.Padding = location;
		this.TabChangeProdCostPrice.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabChangeProdCostPrice4 = this.TabChangeProdCostPrice;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabChangeProdCostPrice4.Size = size;
		this.TabChangeProdCostPrice.TabIndex = 0;
		this.TabPgChangeProdCostPrice.Controls.Add(this.GroupBox2);
		this.TabPgChangeProdCostPrice.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgChangeProdCostPrice = this.TabPgChangeProdCostPrice;
		location = new System.Drawing.Point(4, 22);
		tabPgChangeProdCostPrice.Location = location;
		System.Windows.Forms.TabPage tabPgChangeProdCostPrice2 = this.TabPgChangeProdCostPrice;
		margin = new System.Windows.Forms.Padding(0);
		tabPgChangeProdCostPrice2.Margin = margin;
		this.TabPgChangeProdCostPrice.Name = "TabPgChangeProdCostPrice";
		System.Windows.Forms.TabPage tabPgChangeProdCostPrice3 = this.TabPgChangeProdCostPrice;
		size = new System.Drawing.Size(1020, 530);
		tabPgChangeProdCostPrice3.Size = size;
		this.TabPgChangeProdCostPrice.TabIndex = 0;
		this.TabPgChangeProdCostPrice.Text = "Change Product Cost Price";
		this.TabPgChangeProdCostPrice.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.GroupBox3);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 230);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(996, 295);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.GroupBox3.Controls.Add(this.btnGeneratePrice);
		this.GroupBox3.Controls.Add(this.txtValue);
		this.GroupBox3.Controls.Add(this.cboActions);
		this.GroupBox3.Controls.Add(this.lblValue);
		this.GroupBox3.Controls.Add(this.lblAction);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(7, 7);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(981, 41);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button button = this.btnGeneratePrice;
		location = new System.Drawing.Point(644, 12);
		button.Location = location;
		this.btnGeneratePrice.Name = "btnGeneratePrice";
		System.Windows.Forms.Button button2 = this.btnGeneratePrice;
		size = new System.Drawing.Size(131, 23);
		button2.Size = size;
		this.btnGeneratePrice.TabIndex = 4;
		this.btnGeneratePrice.Text = "Generate Price";
		this.btnGeneratePrice.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtValue;
		location = new System.Drawing.Point(502, 13);
		textBox.Location = location;
		this.txtValue.MaxLength = 15;
		this.txtValue.Name = "txtValue";
		System.Windows.Forms.TextBox textBox2 = this.txtValue;
		size = new System.Drawing.Size(101, 20);
		textBox2.Size = size;
		this.txtValue.TabIndex = 3;
		this.txtValue.TabStop = false;
		this.txtValue.Tag = "";
		this.cboActions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboActions.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboActions;
		location = new System.Drawing.Point(80, 13);
		comboBox.Location = location;
		this.cboActions.Name = "cboActions";
		System.Windows.Forms.ComboBox comboBox2 = this.cboActions;
		size = new System.Drawing.Size(315, 21);
		comboBox2.Size = size;
		this.cboActions.TabIndex = 1;
		this.cboActions.Tag = "";
		System.Windows.Forms.Label label = this.lblValue;
		location = new System.Drawing.Point(450, 16);
		label.Location = location;
		this.lblValue.Name = "lblValue";
		System.Windows.Forms.Label label2 = this.lblValue;
		size = new System.Drawing.Size(56, 15);
		label2.Size = size;
		this.lblValue.TabIndex = 2;
		this.lblValue.Text = "Value";
		System.Windows.Forms.Label label3 = this.lblAction;
		location = new System.Drawing.Point(16, 16);
		label3.Location = location;
		this.lblAction.Name = "lblAction";
		System.Windows.Forms.Label label4 = this.lblAction;
		size = new System.Drawing.Size(63, 15);
		label4.Size = size;
		this.lblAction.TabIndex = 0;
		this.lblAction.Text = "Action";
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 81);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 209);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 52);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 2;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.lstProducts);
		this.GroupBox1.Controls.Add(this.lstLineItems);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.chkShowProductDetails);
		this.GroupBox1.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox1.Controls.Add(this.lblSelectProduct);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(996, 221);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.lstProducts.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProducts.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProducts.BackColor = System.Drawing.Color.Transparent;
		this.lstProducts.disableWhenChecked = false;
		this.lstProducts.HeadingLabelName = null;
		this.lstProducts.HeadingText = "Product Info";
		Candela.uiListControl obj = this.lstProducts;
		location = new System.Drawing.Point(161, 13);
		obj.Location = location;
		this.lstProducts.Name = "lstProducts";
		this.lstProducts.ShopOwnerID = null;
		this.lstProducts.ShowAddNewButton = false;
		this.lstProducts.ShowInverse = true;
		this.lstProducts.ShowMagnifierButton = false;
		this.lstProducts.ShowNoCheck = false;
		this.lstProducts.ShowResetAllButton = false;
		this.lstProducts.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstProducts;
		size = new System.Drawing.Size(178, 203);
		obj2.Size = size;
		this.lstProducts.TabIndex = 1;
		this.lstProducts.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.HeadingLabelName = null;
		this.lstLineItems.HeadingText = "Line Items";
		Candela.uiListControl obj3 = this.lstLineItems;
		location = new System.Drawing.Point(12, 13);
		obj3.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowInverse = true;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstLineItems;
		size = new System.Drawing.Size(143, 203);
		obj4.Size = size;
		this.lstLineItems.TabIndex = 0;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		location = new System.Drawing.Point(552, 192);
		button3.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button4 = this.btnGenerateReport;
		size = new System.Drawing.Size(124, 23);
		button4.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.chkShowProductDetails.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkShowProductDetails;
		location = new System.Drawing.Point(509, 83);
		checkBox.Location = location;
		this.chkShowProductDetails.Name = "chkShowProductDetails";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowProductDetails;
		size = new System.Drawing.Size(128, 17);
		checkBox2.Size = size;
		this.chkShowProductDetails.TabIndex = 4;
		this.chkShowProductDetails.Text = "Show Product Details";
		this.chkShowProductDetails.UseVisualStyleBackColor = true;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(509, 45);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(163, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.TabIndex = 3;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.VAT = 0.0;
		System.Windows.Forms.Label label5 = this.lblSelectProduct;
		location = new System.Drawing.Point(506, 21);
		label5.Location = location;
		this.lblSelectProduct.Name = "lblSelectProduct";
		System.Windows.Forms.Label label6 = this.lblSelectProduct;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblSelectProduct.TabIndex = 2;
		this.lblSelectProduct.Text = "Select Product";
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
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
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
		location = new System.Drawing.Point(12, 0);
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
		location = new System.Drawing.Point(565, 0);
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
		location = new System.Drawing.Point(66, 0);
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
		location = new System.Drawing.Point(511, 0);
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
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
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
		location = new System.Drawing.Point(174, 0);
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
		location = new System.Drawing.Point(403, 0);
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
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 744);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabChangeProdCostPrice);
		this.KeyPreview = true;
		this.Name = "frmChangeProductCostPrice";
		this.Text = "Change Product Cost Price";
		this.TabChangeProdCostPrice.ResumeLayout(false);
		this.TabPgChangeProdCostPrice.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			switch (Condition)
			{
			case "ProductInfo":
				break;
			case "AllRecords":
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[5].FormatString = "";
				grdAllRecords.RootTable.Columns[6].FormatString = "";
				grdAllRecords.RootTable.Columns[7].FormatString = "";
				grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[6].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[7].EditType = EditType.TextBox;
				if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
				{
					grdAllRecords.RootTable.Columns[3].Visible = false;
					grdAllRecords.RootTable.Columns[4].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.Columns[3].Visible = true;
					grdAllRecords.RootTable.Columns[4].Visible = true;
				}
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = true;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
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
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new ChangeProductCostPriceDAL().GetLineItems();
			lstLineItems.ListItem.DisplayMember = "Field_Name";
			lstLineItems.ListItem.ValueMember = "Line_Item_ID";
			lstLineItems.ListItem.DataSource = dataTable;
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.AddProdPriceActions.ToString()], "");
			cboActions.ValueMember = "Action ID";
			cboActions.DisplayMember = "Action Name";
			cboActions.DataSource = filterDataFromDataTable;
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
		try
		{
			lstProductItems = new List<ProductItem>();
			GridEXRow[] rows = grdAllRecords.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[7].Value)) && Conversion.Val(RuntimeHelpers.GetObjectValue(gridEXRow.Cells[7].Value)) > 0.0) ? true : false)
				{
					mobjModel = new ProductItem();
					mobjModel.ProductItemID = Conversions.ToInteger(gridEXRow.Cells[0].Value);
					mobjModel.AvgCostPrice = Math.Round(Conversions.ToDouble(gridEXRow.Cells[7].Value), global::Utility.Utility.gintAmountRound);
					mobjModel.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					mobjModel.ActivityLog.ScreenTitle = "Change Product Cost Price";
					mobjModel.ActivityLog.LogGroup = "Utilities";
					mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					lstProductItems.Add(mobjModel);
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
		FillModel();
		return true;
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
			intPkId = 0;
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
			chkShowProductDetails.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes && new ChangeProductCostPriceDAL().Update(lstProductItems))
				{
					btnGenerateReport_Click(btnGenerateReport, new EventArgs());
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

	private void ApplyPrice()
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			switch (cboActions.SelectedIndex)
			{
			case 1:
			{
				GridEXRow[] rows4 = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow4 in rows4)
				{
					Application.DoEvents();
					gridEXRow4.BeginEdit();
					gridEXRow4.Cells[7].Value = Math.Round(Conversions.ToDouble(gridEXRow4.Cells[5].Value.ToString()) * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
					gridEXRow4.EndEdit();
				}
				break;
			}
			case 2:
			{
				GridEXRow[] rows2 = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow2 in rows2)
				{
					Application.DoEvents();
					gridEXRow2.BeginEdit();
					gridEXRow2.Cells[7].Value = Math.Round(Conversions.ToDouble(gridEXRow2.Cells[6].Value.ToString()) * Conversions.ToDouble(txtValue.Text) / 100.0, global::Utility.Utility.gintAmountRound);
					gridEXRow2.EndEdit();
				}
				break;
			}
			case 3:
			{
				GridEXRow[] rows3 = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow3 in rows3)
				{
					Application.DoEvents();
					gridEXRow3.BeginEdit();
					gridEXRow3.Cells[7].Value = Math.Round(Conversions.ToDouble(gridEXRow3.Cells[6].Value.ToString()) + Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
					gridEXRow3.EndEdit();
				}
				break;
			}
			case 4:
			{
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					Application.DoEvents();
					gridEXRow.BeginEdit();
					gridEXRow.Cells[7].Value = Math.Round(Conversions.ToDouble(gridEXRow.Cells[6].Value.ToString()) - Conversions.ToDouble(txtValue.Text), global::Utility.Utility.gintAmountRound);
					gridEXRow.EndEdit();
				}
				break;
			}
			default:
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
				cboActions.Focus();
				break;
			}
			ApplyGridSettings("AllRecords");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void frmChangeProductCostPrice_Resize(object sender, EventArgs e)
	{
	}

	private void frmChangeProductCostPrice_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmChangeProductCostPrice_KeyDown(object sender, KeyEventArgs e)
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
			else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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
			mobjModel = null;
		}
	}

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		if (e.IDs.Trim().Length == 0)
		{
			return;
		}
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = new ChangeProductCostPriceDAL().GetProducts(e.IDs);
			lstProducts.ListItem.DisplayMember = "Product_Number";
			lstProducts.ListItem.ValueMember = "product_id";
			lstProducts.ListItem.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = new DataTable();
			dataTable = ((UiCtrlProductCode1.Text.Trim().Length <= 0) ? new ChangeProductCostPriceDAL().GenerateReport(lstLineItems.SelectedIDs, lstProducts.SelectedIDs) : new ChangeProductCostPriceDAL().GenerateReport(Conversions.ToString(UiCtrlProductCode1.LineItemID), Conversions.ToString(UiCtrlProductCode1.ProductID)));
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("AllRecords");
			chkShowProductDetails_CheckedChanged(chkShowProductDetails, null);
			UiCtrlProductCode1.Text = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_LoadingRow(object sender, RowLoadEventArgs e)
	{
		try
		{
			if (e.Row.RowType == RowType.TotalRow)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type]= 'DataDictionary'  AND [Control Name] = 'GridRowCount'");
				string text = string.Empty;
				if (filterDataFromDataTable != null && filterDataFromDataTable.Count != 0)
				{
					text = Conversions.ToString(filterDataFromDataTable[0][filterDataFromDataTable.Table.Columns[global::Utility.Utility.gstrSystemLanguage].ColumnName]);
				}
				e.Row.Cells[1].Text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(text + " (", grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[1], AggregateFunction.Count)), ") "));
				e.Row.Cells[5].Text = Conversions.ToString(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[5], AggregateFunction.Sum));
				e.Row.Cells[6].Text = Conversions.ToString(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[6], AggregateFunction.Sum));
				e.Row.Cells[7].Text = Conversions.ToString(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[7], AggregateFunction.Sum));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Row.Cells[5].Text, string.Empty, TextCompare: false) != 0)
				{
					e.Row.Cells[5].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(e.Row.Cells[5].Text), 0, e.Row.Cells[5].Text)), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.True);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Row.Cells[6].Text, string.Empty, TextCompare: false) != 0)
				{
					e.Row.Cells[6].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(e.Row.Cells[6].Text), 0, e.Row.Cells[6].Text)), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.True);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Row.Cells[7].Text, string.Empty, TextCompare: false) != 0)
				{
					e.Row.Cells[7].Text = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(e.Row.Cells[7].Text), 0, e.Row.Cells[7].Text)), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.True);
				}
			}
			if (e.Row.RowType == RowType.Record && global::Utility.Utility.gintAmountRound != 0)
			{
				e.Row.BeginEdit();
				e.Row.Cells[6].Value = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[6].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[6].Value))), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.True);
				e.Row.Cells[5].Value = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[5].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[5].Value))), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.True);
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Row.Cells[7].Value.ToString(), "", TextCompare: false) != 0)
				{
					e.Row.Cells[7].Value = Strings.FormatNumber(RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Row.Cells[7].Value)), 0, RuntimeHelpers.GetObjectValue(e.Row.Cells[7].Value))), global::Utility.Utility.gintAmountRound, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.UseDefault, Microsoft.VisualBasic.TriState.True);
				}
				e.Row.EndEdit();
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

	private void chkShowProductDetails_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount != 0)
		{
			grdAllRecords.RootTable.Columns[2].Visible = chkShowProductDetails.Checked;
			if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				grdAllRecords.RootTable.Columns[3].Visible = chkShowProductDetails.Checked;
				grdAllRecords.RootTable.Columns[4].Visible = chkShowProductDetails.Checked;
			}
		}
	}

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			lstProducts.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstProducts.ListItem.SelectedValue = UiCtrlProductCode1.ProductID;
			lstProducts.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGeneratePrice_Click(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.DataSource != null)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtValue.Text.Trim(), string.Empty, TextCompare: false) == 0))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
					txtValue.Focus();
				}
				else if (cboActions.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgActionRequired"));
					cboActions.Focus();
				}
				else
				{
					ApplyPrice();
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

	private void txtValue_TextChanged(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(txtValue.Text.Trim()))
		{
			txtValue.Text = "";
		}
	}
}
