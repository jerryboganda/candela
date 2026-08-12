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
public class frmCustomerSKUCode : Form, IGeneral
{
	public enum EnumGridSKU
	{
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Combination,
		CustomerCode,
		CustomerCode2,
		CustomerCode3,
		CustomerCode4,
		CustomerCode5
	}

	public enum EnumTabPages
	{
		Criteria,
		Results
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCustomerBarcodes")]
	private TabControl _TabCustomerBarcodes;

	[AccessedThroughProperty("TabPgCustomerBarcodes")]
	private TabPage _TabPgCustomerBarcodes;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grpBoxSearchCriteria")]
	private GroupBox _grpBoxSearchCriteria;

	[AccessedThroughProperty("btnGetSKUs")]
	private Button _btnGetSKUs;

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

	[AccessedThroughProperty("TabPageResults")]
	private TabPage _TabPageResults;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("chkShowDetail")]
	private CheckBox _chkShowDetail;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("txtCustomerBarCode_To")]
	private TextBox _txtCustomerBarCode_To;

	[AccessedThroughProperty("txtCustomerBarCode_From")]
	private TextBox _txtCustomerBarCode_From;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	private NameValueCollection mobjControlList;

	private List<ProductItem> lstProductItems;

	internal virtual TabControl TabCustomerBarcodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCustomerBarcodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabCustomerBarcodes_Selecting;
			if (_TabCustomerBarcodes != null)
			{
				_TabCustomerBarcodes.Selecting -= value2;
			}
			_TabCustomerBarcodes = value;
			if (_TabCustomerBarcodes != null)
			{
				_TabCustomerBarcodes.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgCustomerBarcodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCustomerBarcodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCustomerBarcodes = value;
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

	internal virtual GroupBox grpBoxSearchCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpBoxSearchCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpBoxSearchCriteria = value;
		}
	}

	internal virtual Button btnGetSKUs
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGetSKUs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGetSKUs_Click;
			if (_btnGetSKUs != null)
			{
				_btnGetSKUs.Click -= value2;
			}
			_btnGetSKUs = value;
			if (_btnGetSKUs != null)
			{
				_btnGetSKUs.Click += value2;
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

	internal virtual TabPage TabPageResults
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPageResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPageResults = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_CellUpdated;
			UpdatingCellEventHandler value3 = grdAllRecords_UpdatingCell;
			KeyPressEventHandler value4 = grdAllRecords_KeyPress;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated -= value2;
				_grdAllRecords.UpdatingCell -= value3;
				_grdAllRecords.KeyPress -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated += value2;
				_grdAllRecords.UpdatingCell += value3;
				_grdAllRecords.KeyPress += value4;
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

	internal virtual CheckBox chkShowDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkShowDetail_CheckedChanged;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged -= value2;
			}
			_chkShowDetail = value;
			if (_chkShowDetail != null)
			{
				_chkShowDetail.CheckedChanged += value2;
			}
		}
	}

	internal virtual uiCtrlReportCriteria ctrlProductSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _ctrlProductSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ctrlProductSelection = value;
		}
	}

	internal virtual TextBox txtCustomerBarCode_To
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerBarCode_To;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerBarCode_To = value;
		}
	}

	internal virtual TextBox txtCustomerBarCode_From
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCustomerBarCode_From;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCustomerBarCode_From = value;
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

	[DebuggerNonUserCode]
	public frmCustomerSKUCode()
	{
		base.KeyDown += frmCustomerSKUCode_KeyDown;
		base.Load += frmCustomerSKUCode_Load;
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
		this.TabCustomerBarcodes = new System.Windows.Forms.TabControl();
		this.TabPgCustomerBarcodes = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.grpBoxSearchCriteria = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtCustomerBarCode_To = new System.Windows.Forms.TextBox();
		this.txtCustomerBarCode_From = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPageResults = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkShowDetail = new System.Windows.Forms.CheckBox();
		this.btnGetSKUs = new System.Windows.Forms.Button();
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
		this.TabCustomerBarcodes.SuspendLayout();
		this.TabPgCustomerBarcodes.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpBoxSearchCriteria.SuspendLayout();
		this.TabPageResults.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCustomerBarcodes.Controls.Add(this.TabPgCustomerBarcodes);
		this.TabCustomerBarcodes.Controls.Add(this.TabPageResults);
		System.Windows.Forms.TabControl tabCustomerBarcodes = this.TabCustomerBarcodes;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCustomerBarcodes.Location = location;
		System.Windows.Forms.TabControl tabCustomerBarcodes2 = this.TabCustomerBarcodes;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCustomerBarcodes2.Margin = margin;
		this.TabCustomerBarcodes.Name = "TabCustomerBarcodes";
		System.Windows.Forms.TabControl tabCustomerBarcodes3 = this.TabCustomerBarcodes;
		location = new System.Drawing.Point(0, 0);
		tabCustomerBarcodes3.Padding = location;
		this.TabCustomerBarcodes.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCustomerBarcodes4 = this.TabCustomerBarcodes;
		System.Drawing.Size size = new System.Drawing.Size(1028, 551);
		tabCustomerBarcodes4.Size = size;
		this.TabCustomerBarcodes.TabIndex = 4;
		this.TabPgCustomerBarcodes.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCustomerBarcodes = this.TabPgCustomerBarcodes;
		location = new System.Drawing.Point(4, 22);
		tabPgCustomerBarcodes.Location = location;
		System.Windows.Forms.TabPage tabPgCustomerBarcodes2 = this.TabPgCustomerBarcodes;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCustomerBarcodes2.Margin = margin;
		this.TabPgCustomerBarcodes.Name = "TabPgCustomerBarcodes";
		System.Windows.Forms.TabPage tabPgCustomerBarcodes3 = this.TabPgCustomerBarcodes;
		size = new System.Drawing.Size(1020, 525);
		tabPgCustomerBarcodes3.Size = size;
		this.TabPgCustomerBarcodes.TabIndex = 0;
		this.TabPgCustomerBarcodes.Text = "Customer Barcodes";
		this.TabPgCustomerBarcodes.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.grpBoxSearchCriteria);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(996, 516);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.grpBoxSearchCriteria.Controls.Add(this.Label2);
		this.grpBoxSearchCriteria.Controls.Add(this.txtCustomerBarCode_To);
		this.grpBoxSearchCriteria.Controls.Add(this.txtCustomerBarCode_From);
		this.grpBoxSearchCriteria.Controls.Add(this.Label1);
		this.grpBoxSearchCriteria.Controls.Add(this.ctrlProductSelection);
		System.Windows.Forms.GroupBox groupBox3 = this.grpBoxSearchCriteria;
		location = new System.Drawing.Point(6, 9);
		groupBox3.Location = location;
		this.grpBoxSearchCriteria.Name = "grpBoxSearchCriteria";
		System.Windows.Forms.GroupBox groupBox4 = this.grpBoxSearchCriteria;
		size = new System.Drawing.Size(984, 501);
		groupBox4.Size = size;
		this.grpBoxSearchCriteria.TabIndex = 3;
		this.grpBoxSearchCriteria.TabStop = false;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(204, 12);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(12, 16);
		label2.Size = size;
		this.Label2.TabIndex = 5;
		this.Label2.Text = "-";
		System.Windows.Forms.TextBox textBox = this.txtCustomerBarCode_To;
		location = new System.Drawing.Point(226, 12);
		textBox.Location = location;
		this.txtCustomerBarCode_To.Name = "txtCustomerBarCode_To";
		System.Windows.Forms.TextBox textBox2 = this.txtCustomerBarCode_To;
		size = new System.Drawing.Size(86, 20);
		textBox2.Size = size;
		this.txtCustomerBarCode_To.TabIndex = 4;
		System.Windows.Forms.TextBox textBox3 = this.txtCustomerBarCode_From;
		location = new System.Drawing.Point(111, 12);
		textBox3.Location = location;
		this.txtCustomerBarCode_From.Name = "txtCustomerBarCode_From";
		System.Windows.Forms.TextBox textBox4 = this.txtCustomerBarCode_From;
		size = new System.Drawing.Size(86, 20);
		textBox4.Size = size;
		this.txtCustomerBarCode_From.TabIndex = 3;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(13, 18);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(94, 13);
		label4.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Customer Barcode";
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = true;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(10, 44);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(765, 451);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 1;
		this.ctrlProductSelection.WhereString = "And tblDefProductPrice.end_date Is Null\r\n";
		this.TabPageResults.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPageResults = this.TabPageResults;
		location = new System.Drawing.Point(4, 22);
		tabPageResults.Location = location;
		this.TabPageResults.Name = "TabPageResults";
		System.Windows.Forms.TabPage tabPageResults2 = this.TabPageResults;
		margin = new System.Windows.Forms.Padding(3);
		tabPageResults2.Padding = margin;
		System.Windows.Forms.TabPage tabPageResults3 = this.TabPageResults;
		size = new System.Drawing.Size(1020, 525);
		tabPageResults3.Size = size;
		this.TabPageResults.TabIndex = 1;
		this.TabPageResults.Text = "Result";
		this.TabPageResults.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.chkShowDetail);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(3, 6);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(996, 513);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 10;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(4, 41);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(986, 466);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(885, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.chkShowDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkShowDetail;
		location = new System.Drawing.Point(895, 15);
		checkBox.Location = location;
		this.chkShowDetail.Name = "chkShowDetail";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowDetail;
		size = new System.Drawing.Size(93, 17);
		checkBox2.Size = size;
		this.chkShowDetail.TabIndex = 30;
		this.chkShowDetail.Text = "Product Detail";
		this.chkShowDetail.UseVisualStyleBackColor = true;
		this.btnGetSKUs.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnGetSKUs;
		location = new System.Drawing.Point(766, 8);
		button.Location = location;
		this.btnGetSKUs.Name = "btnGetSKUs";
		System.Windows.Forms.Button button2 = this.btnGetSKUs;
		size = new System.Drawing.Size(111, 33);
		button2.Size = size;
		this.btnGetSKUs.TabIndex = 8;
		this.btnGetSKUs.Text = "Get SKUs>>>";
		this.btnGetSKUs.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnGetSKUs);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 8;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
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
		this.btnFirst.TabIndex = 0;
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
		this.btnCancel.TabIndex = 8;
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
		this.btnPrevious.TabIndex = 1;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnNext.TabIndex = 2;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnLast.TabIndex = 3;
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
		this.btnSave.TabIndex = 5;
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
		size = new System.Drawing.Size(1028, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCustomerBarcodes);
		this.KeyPreview = true;
		this.Name = "frmCustomerSKUCode";
		this.Text = "Customer Barcodes";
		this.TabCustomerBarcodes.ResumeLayout(false);
		this.TabPgCustomerBarcodes.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.grpBoxSearchCriteria.ResumeLayout(false);
		this.grpBoxSearchCriteria.PerformLayout();
		this.TabPageResults.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[5].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[5].MaxLength = 50;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
			grdAllRecords.ColumnAutoResize = true;
			grdAllRecords.RootTable.Columns[5].Caption = "Customer SKU Code 1";
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[6].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[6].MaxLength = 50;
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[7].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[7].MaxLength = 50;
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[8].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[8].MaxLength = 50;
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[9].EditType = EditType.TextBox;
			grdAllRecords.RootTable.Columns[9].MaxLength = 50;
			grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[6].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[7].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[8].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[9].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			switch (Mode)
			{
			case global::Utility.Utility.EnumDataMode.Edit:
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBar1.btnExport.Enabled = false;
				}
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBar1.btnPrint.Enabled = false;
				}
				break;
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdAllRecords.Enabled = true;
				if (mobjControlList["btnExport"] == null)
				{
					UiCtrlGridBar1.btnExport.Enabled = false;
					UiCtrlGridBar1.btnCSV.Enabled = false;
				}
				if (mobjControlList["btnPrint"] == null)
				{
					UiCtrlGridBar1.btnPrint.Enabled = false;
				}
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			DataTable dataTable = null;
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
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			DataTable changes = dataTable.GetChanges(DataRowState.Modified);
			if (changes == null || changes.Rows.Count == 0 || 1 == 0)
			{
				return;
			}
			foreach (DataRow row in changes.Rows)
			{
				ProductItem productItem = new ProductItem();
				productItem.ProductItemID = Conversions.ToInteger(row["Product Item ID"]);
				productItem.CustomerSKUCode = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Customer SKU Code"])), string.Empty, RuntimeHelpers.GetObjectValue(row["Customer SKU Code"])));
				productItem.CustomerSKUCode = productItem.CustomerSKUCode.Replace("'", "''");
				productItem.CustomerSKUCode2 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Customer SKU Code 2"])), string.Empty, RuntimeHelpers.GetObjectValue(row["Customer SKU Code 2"])));
				productItem.CustomerSKUCode2 = productItem.CustomerSKUCode2.Replace("'", "''");
				productItem.CustomerSKUCode3 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Customer SKU Code 3"])), string.Empty, RuntimeHelpers.GetObjectValue(row["Customer SKU Code 3"])));
				productItem.CustomerSKUCode3 = productItem.CustomerSKUCode3.Replace("'", "''");
				productItem.CustomerSKUCode4 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Customer SKU Code 4"])), string.Empty, RuntimeHelpers.GetObjectValue(row["Customer SKU Code 4"])));
				productItem.CustomerSKUCode4 = productItem.CustomerSKUCode4.Replace("'", "''");
				productItem.CustomerSKUCode5 = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["Customer SKU Code 5"])), string.Empty, RuntimeHelpers.GetObjectValue(row["Customer SKU Code 5"])));
				productItem.CustomerSKUCode5 = productItem.CustomerSKUCode5.Replace("'", "''");
				lstProductItems.Add(productItem);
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
		bool result = default(bool);
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("IsCutomerOldBarcodeEnabled").ToUpper(), "TRUE", TextCompare: false) != 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAltCustBarcodeUpdate"));
				result = false;
				return result;
			}
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFillSKUValidation"));
				result = false;
				return result;
			}
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			DataTable changes = dataTable.GetChanges(DataRowState.Modified);
			if (changes == null || changes.Rows.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage("There is no record for update");
				result = false;
				return result;
			}
			FillModel();
			result = true;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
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
			chkShowDetail.Checked = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail"));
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
				if (dialogResult == DialogResult.Yes)
				{
					ModUtlGlobalFunctions.ShowProgressBar("Saving", this);
					if (new CustomerSKUCodeDAL().UpdateCustomerSKUCode(lstProductItems))
					{
						GetAllRecords();
						ModUtlGlobalFunctions.EndProgressBar(this);
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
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

	private void frmCustomerSKUCode_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				grdAllRecords.UpdateData();
				Update();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerSKUCode_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			TabCustomerBarcodes.SelectedIndex = 0;
			chkShowDetail_CheckedChanged(chkShowDetail, null);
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
		Button button = (Button)sender;
		try
		{
			string name = button.Name;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "btnUpdate", TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(name, "btnExit", TextCompare: false) == 0)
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

	private void lstLineItems_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void lstProductCode_Magnifire(object sender, EventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Arrow;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Arrow;
		}
	}

	private void lstProductCode_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
	}

	private void chkShowDetail_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RecordCount != 0)
			{
				grdAllRecords.RootTable.Columns[2].Visible = chkShowDetail.Checked;
				if (!Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
				{
					grdAllRecords.RootTable.Columns[3].Visible = chkShowDetail.Checked;
					grdAllRecords.RootTable.Columns[4].Visible = chkShowDetail.Checked;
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

	private void btnGetSKUs_Click(object sender, EventArgs e)
	{
		string text = "";
		try
		{
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			text = ctrlProductSelection.WhereString + " AND tblDefProductPrice.end_date IS NULL";
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerBarCode_From.Text, "", TextCompare: false) != 0)
			{
				text = text + " AND tblProductItem.CustomerSKUCode BETWEEN '" + txtCustomerBarCode_From.Text + "' ";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCustomerBarCode_To.Text, "", TextCompare: false) != 0)
				{
					text = text + " AND '" + txtCustomerBarCode_To.Text + "' ";
				}
				else
				{
					txtCustomerBarCode_To.Text = txtCustomerBarCode_From.Text;
					text = text + " AND '" + txtCustomerBarCode_From.Text + "' ";
				}
			}
			DataTable sKUs = new CustomerSKUCodeDAL().GetSKUs(text);
			if (sKUs.Rows.Count > 0)
			{
				grdAllRecords.DataSource = sKUs;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				TabCustomerBarcodes.SelectedIndex = 1;
				chkShowDetail_CheckedChanged(chkShowDetail, null);
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void TabCustomerBarcodes_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 1)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				btnGetSKUs.Visible = false;
			}
			else
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				btnGetSKUs.Visible = true;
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

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.UpdateData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!((grdAllRecords.Col == 5) | (grdAllRecords.Col == 6) | (grdAllRecords.Col == 7) | (grdAllRecords.Col == 8) | (grdAllRecords.Col == 9)))
			{
				return;
			}
			if ((Strings.Asc(e.KeyChar) == 32) | (Strings.Asc(e.KeyChar) == 34))
			{
				e.Handled = true;
			}
			else if (Strings.Asc(e.KeyChar) != 8)
			{
				string @string = "~`!@#$%^&*()=+[]{}\\|';:/.,<>?";
				if (Strings.InStr(1, @string, Conversions.ToString(e.KeyChar)) > 0)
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

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		if (!((e.Column.Index == 5) | (e.Column.Index == 6) | (e.Column.Index == 7) | (e.Column.Index == 8) | (e.Column.Index == 9)) || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), string.Empty, TextCompare: false) == 0)
		{
			return;
		}
		DataTable dataTable = (DataTable)grdAllRecords.DataSource;
		foreach (DataRow row in dataTable.Rows)
		{
			ProductItem productItem = new ProductItem();
			if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[5])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[5].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[5], e.Value.ToString(), TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
				e.Value = "";
				return;
			}
			if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[6])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[6].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[6], e.Value.ToString(), TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
				e.Value = "";
				return;
			}
			if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[7])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[7].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[7], e.Value.ToString(), TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
				e.Value = "";
				return;
			}
			if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[8])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[8].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[8], e.Value.ToString(), TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
				e.Value = "";
				return;
			}
			if (((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[9])) && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[9].ToString(), "", TextCompare: false) != 0) ? true : false) && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row[9], e.Value.ToString(), TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
				e.Value = "";
				return;
			}
		}
		DALReports dALReports = new DALReports();
		string strSql = "Select Count(*) as Counti From tblProductItem Where CustomerSKUCode = '" + e.Value.ToString() + "' or CustomerSKUCode2 = '" + e.Value.ToString() + "'  or CustomerSKUCode3 = '" + e.Value.ToString() + "' or CustomerSKUCode4 = '" + e.Value.ToString() + "' or CustomerSKUCode5 = '" + e.Value.ToString() + "'";
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dALReports.ReturnDataRow(strSql)[0], 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustomrCodeAlreadyExists"));
			e.Value = "";
			return;
		}
		strSql = "Select Count(*) as Counti From tblDefProducts Where Product_Code = '" + e.Value.ToString() + "'";
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dALReports.ReturnDataRow(strSql)[0], 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgCustCodeProductCodeExists"));
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			return;
		}
		strSql = "select Count(*) as Counti from tbldefProductAlternateBarcode where Barcode = '" + e.Value.ToString() + "'";
		if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dALReports.ReturnDataRow(strSql)[0], 0, TextCompare: false))
		{
			ModUtlGlobalFunctions.ShowValidationMessage("This alternate barcode is already defined as a nested code");
			e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
		}
		else
		{
			if (!e.Value.ToString().Contains("-"))
			{
				return;
			}
			string[] array = e.Value.ToString().Split('-');
			if (array.Length != 3)
			{
				return;
			}
			strSql = "Select line_item_id From tblDefProducts Where Product_Code = '" + array[0] + "'";
			DataRow dataRow2 = dALReports.ReturnDataRow(strSql);
			if (dataRow2 == null || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow2[0], 0, TextCompare: false))
			{
				return;
			}
			strSql = "";
			strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select size_id  From tblDefSizes Where line_item_id = ", dataRow2[0]), " and field_code = '"), array[1]), "'"));
			DataRow dataRow3 = dALReports.ReturnDataRow(strSql);
			if (dataRow3 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow3[0], 0, TextCompare: false))
			{
				strSql = "";
				strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select combinition_id  From tblDefCombinitions Where line_item_id = ", dataRow2[0]), " and field_code = '"), array[2]), "'"));
				DataRow dataRow4 = dALReports.ReturnDataRow(strSql);
				if (dataRow4 != null && Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(dataRow4[0], 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("This Code is already defined as a complete sku");
					e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				}
			}
		}
	}
}
