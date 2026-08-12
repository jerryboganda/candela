using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDataAuditReport : Form, IGeneral
{
	public enum EnumRecords
	{
		Shop_ID,
		Shop_Name,
		Sale_master,
		Sale_Detail,
		GRN_master,
		GRN_Detail,
		PO_Master,
		PO_Detail,
		Acc_Trans,
		Shop_product_inventory,
		Dispatch_Qty,
		Receive_Qty,
		Physical_Audit_master,
		Physical_Audit_Detail,
		Product_Count,
		Product_Item_Count,
		Price_Count,
		Discount_count,
		Discounted_Prd_Count,
		Discounted_shop_count,
		Size_Count,
		Color_Count
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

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

	private NameValueCollection mobjControlList;

	private string strQry;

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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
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

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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
			EventHandler value2 = btnExit_Click;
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

	public frmDataAuditReport()
	{
		base.KeyDown += frmDataAuditReport_KeyDown;
		base.Load += frmDataAuditReport_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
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
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.lstShops = new Candela.uiListControl();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnGenerateReport = new System.Windows.Forms.Button();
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
		this.Panel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(1, 5);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(659, 24);
		label2.Size = size;
		this.Label2.TabIndex = 25;
		this.Label2.Text = "B-13 Data Audit Report";
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.GroupBox1);
		this.Panel1.Controls.Add(this.lstShops);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(5, 32);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(252, 518);
		panel2.Size = size;
		this.Panel1.TabIndex = 26;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpTo);
		this.GroupBox1.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(243, 45);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(113, 18);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 9;
		this.Label1.Text = "_";
		this.dtpTo.CustomFormat = "dd/MM/yyyy";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(132, 19);
		dateTimePicker.Location = location;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker2.Size = size;
		this.dtpTo.TabIndex = 30;
		this.dtpFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFrom;
		location = new System.Drawing.Point(5, 19);
		dateTimePicker3.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		size = new System.Drawing.Size(102, 20);
		dateTimePicker4.Size = size;
		this.dtpFrom.TabIndex = 29;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.HeadingLabelName = null;
		this.lstShops.HeadingText = "Shops";
		Candela.uiListControl obj = this.lstShops;
		location = new System.Drawing.Point(3, 50);
		obj.Location = location;
		this.lstShops.Name = "lstShops";
		this.lstShops.ShopOwnerID = null;
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowFilterButton = true;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = true;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = true;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShops;
		size = new System.Drawing.Size(234, 450);
		obj2.Size = size;
		this.lstShops.TabIndex = 3;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdAllRecords);
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(260, 32);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(759, 518);
		panel4.Size = size;
		this.Panel2.TabIndex = 27;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 37);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(749, 476);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(752, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 4;
		this.UiCtrlGridBar1.TabStop = false;
		this.Panel3.Controls.Add(this.btnGenerateReport);
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(5, 553);
		panel5.Location = location;
		System.Windows.Forms.Panel panel6 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel6.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1014, 50);
		panel7.Size = size;
		this.Panel3.TabIndex = 33;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(793, 0);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(166, 48);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 10;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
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
		this.btnFirst.Enabled = false;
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
		this.btnCancel.Enabled = false;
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
		this.btnPrevious.Enabled = false;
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
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		this.btnSave.Enabled = false;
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
		this.btnNew.Enabled = false;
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
		size = new System.Drawing.Size(1022, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label2);
		this.KeyPreview = true;
		this.Name = "frmDataAuditReport";
		this.Text = "B-13 Data Audit Report";
		this.Panel1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.RootTable.Columns[0].FormatString = "";
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[8].FormatString = "";
			grdAllRecords.RootTable.Columns[10].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[13].FormatString = "";
			grdAllRecords.RootTable.Columns[12].FormatString = "";
			grdAllRecords.RootTable.Columns[7].FormatString = "";
			grdAllRecords.RootTable.Columns[6].FormatString = "";
			grdAllRecords.RootTable.Columns[11].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[9].FormatString = "";
			grdAllRecords.RootTable.Columns[20].FormatString = "";
			grdAllRecords.RootTable.Columns[21].FormatString = "";
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[13].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[12].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[11].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[20].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[21].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[16].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[17].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[18].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[19].TextAlignment = TextAlignment.Far;
			grdAllRecords.GroupMode = GroupMode.Expanded;
			GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
			gridEXGroup.GroupPrefix = string.Empty;
			gridEXGroup.HeaderCaption = "Shop Name";
			grdAllRecords.RootTable.Groups.Add(gridEXGroup);
			grdAllRecords.GroupTotals = GroupTotals.Always;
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
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			lstShops.ConfigureControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
		try
		{
			if (DateTime.Compare(dtpFrom.Value.Date, dtpTo.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gstrDateRangechk "));
				dtpFrom.Focus();
				result = false;
				return result;
			}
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

	private void frmDataAuditReport_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmDataAuditReport_Load(object sender, EventArgs e)
	{
		try
		{
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFrom, 1))
			{
				dtpFrom.Value = dtpFrom.Value.AddDays(-1.0);
			}
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
			UiCtrlGridBar1.txtGridTitle.Text = "Data Audit Report";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			ShowResult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Cursor = Cursors.WaitCursor;
			if (!IsValidate(global::Utility.Utility.EnumDataMode.ReadOnly))
			{
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("Generating....");
			stringBuilder.AppendLine(" Select Shops.Shop_ID,Shops.Shop_name,isnull(Sales.Sale_master,0) as Sale_master,isnull(Sales.Sale_Detail,0) as Sale_detail ,  ");
			stringBuilder.AppendLine(" isnull(GRN.GRN_Master,0) as GRN_Master,isnull(GRN.GRN_Detail,0) as GRN_detail,isnull(PO.PO_Master,0) as PO_Master, ");
			stringBuilder.AppendLine(" isnull(PO.PO_Detail,0) as PO_Detail, isnull(Acctrans.ACC_trans,0) as Acc_Trans, ");
			stringBuilder.AppendLine(" isnull(ShopINventory.Shop_inv,0) as Shop_Product_inventory,isnull(Dispatch_Qty.dispatch_Quantity,0) as Dipstach_Quantity,  ");
			stringBuilder.AppendLine("  isnull(Receive_Qty.receive_Quantity,0) as Receive_Quantity, ");
			stringBuilder.AppendLine(" isnull(phy_Audit.Physical_Audit_Master,0) as Physical_Audit_Master,isnull(phy_Audit.Physical_Audit_Detail,0) as Physical_Audit_Detail  ");
			stringBuilder.AppendLine("  from (select shop_id ,shop_name from tbldefshops) as Shops  ");
			stringBuilder.AppendLine(" Left outer  join  (select s.shop_id, count(distinct s.sale_id) as Sale_Master, count(sl.sale_id) as sale_Detail from tblsales s  ");
			stringBuilder.AppendLine(" inner join tblsaleslineitems sl on s.sale_id=sl.sale_id and s.shop_id = sl.shop_id where s.Sale_date between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ");
			stringBuilder.AppendLine(" group by s.shop_id ) as Sales on shops.shop_id=Sales.shop_ID   ");
			stringBuilder.AppendLine(" Left Outer join ( select si.shop_id, count(distinct si.batch_no) as GRN_Master, count(pinv.batch_no) as GRN_Detail from tblsupplierinvoice si  ");
			stringBuilder.AppendLine(" inner join tblproductioninventory pinv on si.batch_no=pinv.batch_no and si.shop_id = pinv.shop_id where si.invoice_date between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ");
			stringBuilder.AppendLine(" group by si.shop_id ) as GRN on shops.shop_id=GRN.shop_id  ");
			stringBuilder.AppendLine(" Left Outer join ( select PO.shop_id, count(distinct convert(nvarchar(50),PO.po_id) + po.usertype) as PO_Master, count(POD.PO_ID) as PO_Detail from tblpurchaseOrders PO   ");
			stringBuilder.AppendLine(" inner join tblPurchaseOrderDetail POD on PO.PO_Id=POD.PO_Id and PO.shop_id = POD.shop_id and po.usertype = pod.usertype where PO.PO_date between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' ");
			stringBuilder.AppendLine(" group by PO.shop_id)as PO on shops.shop_ID=PO.Shop_id Left Outer Join   ");
			stringBuilder.AppendLine(" (Select Shop_ID ,Count(*) as Acc_Trans from tblaccounttransactions where tblaccounttransactions.transaction_date between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' group by shop_ID) as Acctrans   ");
			stringBuilder.AppendLine(" ON Shops.Shop_ID=Acctrans.Shop_ID  Left Outer join  ");
			stringBuilder.AppendLine(" ( Select Shop_ID,Count(*) as Shop_inv from tblshopProductInventory Group by shop_id) as ShopINventory   ");
			stringBuilder.AppendLine("  ON Shops.Shop_ID=ShopINventory.Shop_ID   ");
			stringBuilder.AppendLine(" Left Outer join (select tblstrs.dispatch_shop_id,isnull(sum(tblstritems.dispatch_quantity),0) as Dispatch_Quantity from tblstrs   ");
			stringBuilder.AppendLine(" inner join tblstritems on  tblstrs.str_id=tblstritems.str_id  where  tblstrs.dispatch_date between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'   group by tblstrs.dispatch_shop_id  ");
			stringBuilder.AppendLine(" ) As Dispatch_Qty ");
			stringBuilder.AppendLine(" ON shops.shop_id=Dispatch_Qty.dispatch_shop_id  ");
			stringBuilder.AppendLine(" Left Outer join (select tblstrs.receive_shop_id,isnull(sum(tblstritems.receive_quantity),0) as receive_Quantity from tblstrs   ");
			stringBuilder.AppendLine(" inner join tblstritems on tblstrs.str_id=tblstritems.str_id where  tblstrs.receive_date between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'  ");
			stringBuilder.AppendLine(" group by tblstrs.receive_shop_id ) As Receive_Qty ON shops.shop_id=Receive_Qty.receive_shop_id   ");
			stringBuilder.AppendLine("  Left outer join ");
			stringBuilder.AppendLine(" (select PAM.shop_id, count(distinct PAM.pcheck_id) as Physical_Audit_Master, count(PAD.pcheck_id) as Physical_Audit_Detail");
			stringBuilder.AppendLine(" from tblphysicalinventorychecks PAM inner join tblphysicalinventoryitems PAD on PAM.pcheck_id=PAD.pcheck_id and PAM.shop_id = PAD.shop_id where  PAM.Check_date between '" + dtpFrom.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpTo.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59'");
			stringBuilder.AppendLine(" group by PAM.shop_id) as phy_Audit on Shops.shop_id=phy_Audit.shop_id  ");
			if (Operators.CompareString(lstShops.SelectedIDs, string.Empty, TextCompare: false) != 0 && Conversions.ToDouble(lstShops.SelectedIDs) > 0.0)
			{
				stringBuilder.AppendLine(" where Shops.shop_id in (" + lstShops.SelectedIDs + ")");
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			string empty = string.Empty;
			DataColumn column = new DataColumn("Product Count", Type.GetType("System.Int32"));
			DataColumn column2 = new DataColumn("Product Item Count", Type.GetType("System.Int32"));
			DataColumn column3 = new DataColumn("Price Count", Type.GetType("System.Int32"));
			DataColumn column4 = new DataColumn("Discount Count", Type.GetType("System.Int32"));
			DataColumn column5 = new DataColumn("Discounted Product Count", Type.GetType("System.Int32"));
			DataColumn column6 = new DataColumn("Discounted Shop Count", Type.GetType("System.Int32"));
			DataColumn column7 = new DataColumn("Size Count", Type.GetType("System.Int32"));
			DataColumn column8 = new DataColumn("Color Count", Type.GetType("System.Int32"));
			empty = "select count(Product_id) as [Product Count] from tbldefproducts";
			DataTable dataTable2 = new DAL.DALReports().GetDataTable(empty.ToString());
			empty = "select count(product_item_id) as [Product Item Count] from tblproductitem  ";
			DataTable dataTable3 = new DAL.DALReports().GetDataTable(empty.ToString());
			empty = " Select count(product_price_id) as [Price Count] from tbldefproductprice ";
			DataTable dataTable4 = new DAL.DALReports().GetDataTable(empty.ToString());
			empty = "select count(isnull((discount_id),0)) As DiscntCount from tbldefdiscounts  WHERE ((Convert(Datetime,'" + Strings.Format(dtpFrom.Value, "dd-MMM-yyyy") + "',106) BETWEEN convert(datetime,discount_start_date,106) AND convert(datetime,discount_end_date,106)) OR (convert(datetime,'" + Strings.Format(dtpTo.Value, "dd-MMM-yyyy") + "',106) BETWEEN convert(datetime,discount_start_date,106) AND convert(datetime,discount_end_date,106)) OR (convert(Datetime,discount_start_date,106) BETWEEN convert(DateTime,'" + Strings.Format(dtpFrom.Value, "dd-MMM-yyyy") + "',106) AND  Convert(DateTime,'" + Strings.Format(dtpTo.Value, "dd-MMM-yyyy") + "',106)) OR (convert(DateTime,discount_end_date,106) BETWEEN Convert(DateTime,'" + Strings.Format(dtpFrom.Value, "dd-MMM-yyyy") + "',106) AND Convert(DateTime,'" + Strings.Format(dtpTo.Value, "dd-MMM-yyyy") + "',106)))";
			empty = "select count(isnull((discount_id),0)) As DiscntCount from tbldefdiscounts  WHERE (( '" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' BETWEEN discount_start_date AND discount_end_date) OR ('" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59' BETWEEN discount_start_date AND discount_end_date) OR (discount_start_date BETWEEN '" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' AND  '" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59') OR (discount_end_date BETWEEN '" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' AND '" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59'))";
			DataTable dataTable5 = new DAL.DALReports().GetDataTable(empty.ToString());
			empty = "SELECT     COUNT(isnull((tblDefDiscountProducts.discount_product_id),0)) AS DsctdProductPrice  FROM         tblDefDiscounts INNER JOIN  tblDefDiscountProducts ON tblDefDiscounts.discount_id = tblDefDiscountProducts.discount_id WHERE ('" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' BETWEEN discount_start_date AND discount_end_date) OR ('" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59' BETWEEN discount_start_date AND discount_end_date) OR (discount_start_date BETWEEN '" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' AND  '" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59') OR (discount_end_date BETWEEN '" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' AND  '" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59') ";
			DataTable dataTable6 = new DAL.DALReports().GetDataTable(empty.ToString());
			empty = "SELECT     count(isnull((tblDefDiscountShops.shop_id),0)) as DisdntdShop  FROM         tblDefDiscounts INNER JOIN  tblDefDiscountShops ON tblDefDiscounts.discount_id = tblDefDiscountShops.discount_id WHERE ('" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' BETWEEN discount_start_date AND discount_end_date) OR ('" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59' BETWEEN discount_start_date AND discount_end_date) OR (discount_start_date BETWEEN '" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' AND  '" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59') OR (discount_end_date BETWEEN '" + Strings.Format(dtpFrom.Value, "yyyy-MM-dd") + " 00:00:00' AND  '" + Strings.Format(dtpTo.Value, "yyyy-MM-dd") + " 23:59:59') ";
			DataTable dataTable7 = new DAL.DALReports().GetDataTable(empty.ToString());
			empty = "SELECT        count(tbldefsizes.size_id) AS Size_count  FROM         tblDefSizes INNER JOIN  tblDefLineItems ON tblDefSizes.line_item_id = tblDefLineItems.line_item_id";
			DataTable dataTable8 = new DAL.DALReports().GetDataTable(empty.ToString());
			empty = "SELECT     count(tblDefCombinitions.combinition_id) as Color_count  FROM         tblDefCombinitions INNER JOIN  tblDefLineItems ON tblDefCombinitions.line_item_id = tblDefLineItems.line_item_id";
			DataTable dataTable9 = new DAL.DALReports().GetDataTable(empty.ToString());
			dataTable.Columns.Add(column);
			dataTable.Columns.Add(column2);
			dataTable.Columns.Add(column3);
			dataTable.Columns.Add(column4);
			dataTable.Columns.Add(column5);
			dataTable.Columns.Add(column6);
			dataTable.Columns.Add(column7);
			dataTable.Columns.Add(column8);
			foreach (DataRow row in dataTable.Rows)
			{
				row["Product Count"] = dataTable2.Rows[0][0].ToString();
				row["Product Item Count"] = dataTable3.Rows[0][0].ToString();
				row["Price Count"] = dataTable4.Rows[0][0].ToString();
				row["Discount Count"] = dataTable5.Rows[0][0].ToString();
				row["Discounted Product Count"] = dataTable6.Rows[0][0].ToString();
				row["Discounted Shop Count"] = dataTable7.Rows[0][0].ToString();
				row["Size Count"] = dataTable8.Rows[0][0].ToString();
				row["Color Count"] = dataTable9.Rows[0][0].ToString();
			}
			dataTable.AcceptChanges();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
			ModUtlGlobalFunctions.EndProgressBar();
			Cursor = Cursors.Default;
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
