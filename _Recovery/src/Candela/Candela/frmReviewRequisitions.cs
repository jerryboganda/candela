using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmReviewRequisitions : Form, IGeneral
{
	private enum EnumGridReq
	{
		RoID,
		ShopID,
		Shop_Name,
		RO_Date,
		RO_Ref_No,
		RO_Status,
		RO_Comments,
		Is_Processed,
		Processed_By,
		Process_Date
	}

	private enum EnumGridReqDtl
	{
		ProductCode,
		ProductName,
		Req_Qty,
		Approved_Qty,
		Available_Qty,
		Intransit_Qty,
		Product_item_id,
		Cost_Price,
		Retail_Price,
		Value_At_Retail_Price,
		Count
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

	[AccessedThroughProperty("Tab")]
	private TabControl _Tab;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("TabpgRecords")]
	private TabPage _TabpgRecords;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("chkRejected")]
	private CheckBox _chkRejected;

	[AccessedThroughProperty("chkApproved")]
	private CheckBox _chkApproved;

	[AccessedThroughProperty("chkOpen")]
	private CheckBox _chkOpen;

	[AccessedThroughProperty("btnSearch")]
	private Button _btnSearch;

	[AccessedThroughProperty("chkIsProcessed")]
	private CheckBox _chkIsProcessed;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grdRequisitions")]
	private GridEX _grdRequisitions;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("cmbStatus")]
	private ComboBox _cmbStatus;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtRemarks")]
	private TextBox _txtRemarks;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbSource")]
	private ComboBox _cmbSource;

	private int req_ID;

	private int shop_id;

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
			EventHandler value2 = btnUpdate_Click;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual TabControl Tab
	{
		[DebuggerNonUserCode]
		get
		{
			return _Tab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Tab_SelectedIndexChanged;
			if (_Tab != null)
			{
				_Tab.SelectedIndexChanged -= value2;
			}
			_Tab = value;
			if (_Tab != null)
			{
				_Tab.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCriteria = value;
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

	internal virtual uiListControl lstShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShopInfo = value;
		}
	}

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
			ColumnActionEventHandler value2 = grdAllRecords_CellUpdated;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.CellUpdated += value2;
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

	internal virtual DateTimePicker dtpToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpToDate = value;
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

	internal virtual DateTimePicker dtpFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFromDate = value;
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

	internal virtual CheckBox chkRejected
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkRejected;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkRejected_CheckedChanged;
			if (_chkRejected != null)
			{
				_chkRejected.CheckedChanged -= value2;
			}
			_chkRejected = value;
			if (_chkRejected != null)
			{
				_chkRejected.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkApproved
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkApproved;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkApproved_CheckedChanged;
			if (_chkApproved != null)
			{
				_chkApproved.CheckedChanged -= value2;
			}
			_chkApproved = value;
			if (_chkApproved != null)
			{
				_chkApproved.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkOpen_CheckedChanged;
			if (_chkOpen != null)
			{
				_chkOpen.CheckedChanged -= value2;
			}
			_chkOpen = value;
			if (_chkOpen != null)
			{
				_chkOpen.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnSearch
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSearch;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSearch_Click;
			if (_btnSearch != null)
			{
				_btnSearch.Click -= value2;
			}
			_btnSearch = value;
			if (_btnSearch != null)
			{
				_btnSearch.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkIsProcessed
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIsProcessed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkIsProcessed_CheckedChanged;
			if (_chkIsProcessed != null)
			{
				_chkIsProcessed.CheckedChanged -= value2;
			}
			_chkIsProcessed = value;
			if (_chkIsProcessed != null)
			{
				_chkIsProcessed.CheckedChanged += value2;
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

	internal virtual GridEX grdRequisitions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdRequisitions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = grdRequisitions_RowDoubleClick;
			if (_grdRequisitions != null)
			{
				_grdRequisitions.RowDoubleClick -= value2;
			}
			_grdRequisitions = value;
			if (_grdRequisitions != null)
			{
				_grdRequisitions.RowDoubleClick += value2;
			}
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

	internal virtual ComboBox cmbStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbStatus = value;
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

	internal virtual TextBox txtRemarks
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtRemarks;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtRemarks = value;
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

	internal virtual ComboBox cmbSource
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSource;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSource = value;
		}
	}

	public frmReviewRequisitions()
	{
		base.KeyDown += frmReviewRequisitions_KeyDown;
		base.Load += frmReviewRequisitions_Load;
		__ENCAddToList(this);
		req_ID = 0;
		shop_id = 0;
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
		this.Tab = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdRequisitions = new Janus.Windows.GridEX.GridEX();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbSource = new System.Windows.Forms.ComboBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.chkRejected = new System.Windows.Forms.CheckBox();
		this.chkApproved = new System.Windows.Forms.CheckBox();
		this.chkOpen = new System.Windows.Forms.CheckBox();
		this.btnSearch = new System.Windows.Forms.Button();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.chkIsProcessed = new System.Windows.Forms.CheckBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.TabpgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtRemarks = new System.Windows.Forms.TextBox();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.cmbStatus = new System.Windows.Forms.ComboBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.Tab.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdRequisitions).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabpgRecords.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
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
		System.Drawing.Point location = new System.Drawing.Point(0, 559);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 26;
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(982, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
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
		this.btnCancel.Enabled = false;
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
		this.btnPrevious.Enabled = false;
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
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		this.btnSave.Enabled = false;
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
		this.btnNew.Enabled = false;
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
		this.Tab.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Tab.Controls.Add(this.TabPgCriteria);
		this.Tab.Controls.Add(this.TabpgRecords);
		System.Windows.Forms.TabControl tab = this.Tab;
		location = new System.Drawing.Point(2, 0);
		tab.Location = location;
		System.Windows.Forms.TabControl tab2 = this.Tab;
		margin = new System.Windows.Forms.Padding(0);
		tab2.Margin = margin;
		this.Tab.Name = "Tab";
		System.Windows.Forms.TabControl tab3 = this.Tab;
		location = new System.Drawing.Point(0, 0);
		tab3.Padding = location;
		this.Tab.SelectedIndex = 0;
		System.Windows.Forms.TabControl tab4 = this.Tab;
		size = new System.Drawing.Size(1028, 556);
		tab4.Size = size;
		this.Tab.TabIndex = 25;
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 530);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Approve Requisition";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox1.Controls.Add(this.grdRequisitions);
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.lstShopInfo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(8, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1007, 524);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 277);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdRequisitions;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(999, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 15;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdRequisitions.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdRequisitions.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdRequisitions.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdRequisitions.EmptyRows = true;
		this.grdRequisitions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdRequisitions.GroupByBoxVisible = false;
		this.grdRequisitions.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdRequisitions;
		location = new System.Drawing.Point(4, 306);
		gridEX.Location = location;
		this.grdRequisitions.Name = "grdRequisitions";
		this.grdRequisitions.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdRequisitions;
		size = new System.Drawing.Size(999, 212);
		gridEX2.Size = size;
		this.grdRequisitions.TabIndex = 14;
		this.grdRequisitions.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdRequisitions.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox2.Controls.Add(this.Label2);
		this.GroupBox2.Controls.Add(this.cmbSource);
		this.GroupBox2.Controls.Add(this.GroupBox3);
		this.GroupBox2.Controls.Add(this.btnSearch);
		this.GroupBox2.Controls.Add(this.GroupBox4);
		this.GroupBox2.Controls.Add(this.chkIsProcessed);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(188, 19);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(278, 218);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 13;
		this.GroupBox2.TabStop = false;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(13, 139);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(41, 13);
		label2.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "Source";
		this.cmbSource.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSource.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbSource;
		location = new System.Drawing.Point(93, 135);
		comboBox.Location = location;
		this.cmbSource.Name = "cmbSource";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbSource;
		size = new System.Drawing.Size(177, 21);
		comboBox2.Size = size;
		this.cmbSource.TabIndex = 13;
		this.GroupBox3.Controls.Add(this.chkRejected);
		this.GroupBox3.Controls.Add(this.chkApproved);
		this.GroupBox3.Controls.Add(this.chkOpen);
		this.GroupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(6, 15);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(265, 48);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Select Status";
		this.chkRejected.AutoSize = true;
		this.chkRejected.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox = this.chkRejected;
		location = new System.Drawing.Point(180, 20);
		checkBox.Location = location;
		this.chkRejected.Name = "chkRejected";
		System.Windows.Forms.CheckBox checkBox2 = this.chkRejected;
		size = new System.Drawing.Size(69, 17);
		checkBox2.Size = size;
		this.chkRejected.TabIndex = 2;
		this.chkRejected.Text = "Rejected";
		this.chkRejected.UseVisualStyleBackColor = true;
		this.chkApproved.AutoSize = true;
		this.chkApproved.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox3 = this.chkApproved;
		location = new System.Drawing.Point(81, 20);
		checkBox3.Location = location;
		this.chkApproved.Name = "chkApproved";
		System.Windows.Forms.CheckBox checkBox4 = this.chkApproved;
		size = new System.Drawing.Size(72, 17);
		checkBox4.Size = size;
		this.chkApproved.TabIndex = 1;
		this.chkApproved.Text = "Approved";
		this.chkApproved.UseVisualStyleBackColor = true;
		this.chkOpen.AutoSize = true;
		this.chkOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox5 = this.chkOpen;
		location = new System.Drawing.Point(7, 20);
		checkBox5.Location = location;
		this.chkOpen.Name = "chkOpen";
		System.Windows.Forms.CheckBox checkBox6 = this.chkOpen;
		size = new System.Drawing.Size(52, 17);
		checkBox6.Size = size;
		this.chkOpen.TabIndex = 0;
		this.chkOpen.Text = "Open";
		this.chkOpen.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSearch;
		location = new System.Drawing.Point(195, 178);
		button21.Location = location;
		this.btnSearch.Name = "btnSearch";
		System.Windows.Forms.Button button22 = this.btnSearch;
		size = new System.Drawing.Size(75, 23);
		button22.Size = size;
		this.btnSearch.TabIndex = 12;
		this.btnSearch.Text = "Search";
		this.btnSearch.UseVisualStyleBackColor = true;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		this.GroupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(9, 70);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(261, 54);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 10;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(134, 20);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(118, 24);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(11, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "-";
		this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(7, 20);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.chkIsProcessed.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkIsProcessed;
		location = new System.Drawing.Point(7, 182);
		checkBox7.Location = location;
		this.chkIsProcessed.Name = "chkIsProcessed";
		System.Windows.Forms.CheckBox checkBox8 = this.chkIsProcessed;
		size = new System.Drawing.Size(87, 17);
		checkBox8.Size = size;
		this.chkIsProcessed.TabIndex = 11;
		this.chkIsProcessed.Text = "Is Processed";
		this.chkIsProcessed.UseVisualStyleBackColor = true;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 10);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(179, 248);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 8;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.TabpgRecords.Controls.Add(this.GroupBox7);
		System.Windows.Forms.TabPage tabpgRecords = this.TabpgRecords;
		location = new System.Drawing.Point(4, 22);
		tabpgRecords.Location = location;
		this.TabpgRecords.Name = "TabpgRecords";
		System.Windows.Forms.TabPage tabpgRecords2 = this.TabpgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabpgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabpgRecords3 = this.TabpgRecords;
		size = new System.Drawing.Size(1020, 530);
		tabpgRecords3.Size = size;
		this.TabpgRecords.TabIndex = 1;
		this.TabpgRecords.Text = "Result";
		this.TabpgRecords.UseVisualStyleBackColor = true;
		this.GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox7.Controls.Add(this.GroupBox6);
		this.GroupBox7.Controls.Add(this.GroupBox5);
		this.GroupBox7.Controls.Add(this.grdAllRecords);
		this.GroupBox7.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox7.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox7;
		location = new System.Drawing.Point(3, 6);
		groupBox9.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox7;
		size = new System.Drawing.Size(1011, 523);
		groupBox10.Size = size;
		this.GroupBox7.TabIndex = 13;
		this.GroupBox7.TabStop = false;
		this.GroupBox6.Controls.Add(this.txtRemarks);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox6;
		location = new System.Drawing.Point(10, 67);
		groupBox11.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox6;
		size = new System.Drawing.Size(324, 87);
		groupBox12.Size = size;
		this.GroupBox6.TabIndex = 8;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Remarks";
		System.Windows.Forms.TextBox textBox = this.txtRemarks;
		location = new System.Drawing.Point(7, 20);
		textBox.Location = location;
		this.txtRemarks.MaxLength = 140;
		this.txtRemarks.Multiline = true;
		this.txtRemarks.Name = "txtRemarks";
		System.Windows.Forms.TextBox textBox2 = this.txtRemarks;
		size = new System.Drawing.Size(311, 61);
		textBox2.Size = size;
		this.txtRemarks.TabIndex = 0;
		this.GroupBox5.Controls.Add(this.cmbStatus);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox5;
		location = new System.Drawing.Point(10, 10);
		groupBox13.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox5;
		size = new System.Drawing.Size(180, 51);
		groupBox14.Size = size;
		this.GroupBox5.TabIndex = 7;
		this.GroupBox5.TabStop = false;
		this.GroupBox5.Text = "Status";
		this.cmbStatus.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
		this.cmbStatus.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
		this.cmbStatus.FormattingEnabled = true;
		this.cmbStatus.Items.AddRange(new object[3] { "---Select---", "Approved", "Rejected" });
		System.Windows.Forms.ComboBox comboBox3 = this.cmbStatus;
		location = new System.Drawing.Point(7, 20);
		comboBox3.Location = location;
		this.cmbStatus.Name = "cmbStatus";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbStatus;
		size = new System.Drawing.Size(165, 21);
		comboBox4.Size = size;
		this.cmbStatus.TabIndex = 0;
		this.cmbStatus.Tag = "IsRequired";
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 191);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 326);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 160);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(999, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 609);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Tab);
		this.KeyPreview = true;
		this.Name = "frmReviewRequisitions";
		this.Text = "Approve Requisition";
		this.Panel1.ResumeLayout(false);
		this.Tab.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdRequisitions).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabpgRecords.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdRequisitions.RootTable.Columns[0].Visible = false;
			grdRequisitions.RootTable.Columns[1].Visible = false;
			grdRequisitions.RootTable.Columns[3].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdRequisitions.RootTable.Columns[9].FormatString = Conversions.ToString(global::Utility.Utility.gstrDisplayDateFormat);
			grdRequisitions.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdRequisitions.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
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
				UiCtrlGridBar1.btnCSV.Enabled = false;
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
			cmbSource.DisplayMember = "Name";
			cmbSource.ValueMember = "ID";
			cmbSource.DataSource = ModUtlGlobalFunctions.FillRequisitionSource();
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

	private void frmReviewRequisitions_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				Close();
			}
			if ((e.Control & (e.KeyCode == Keys.U)) && btnUpdate.Enabled)
			{
				btnUpdate_Click(null, null);
			}
			if (e.KeyCode != Keys.H || !e.Control || 1 == 0)
			{
				return;
			}
			try
			{
				ModUtlVariables.gblnShowHelp = false;
				if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
				{
					Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Approve Requisition");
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

	private void frmReviewRequisitions_Load(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
				cmbStatus.SelectedIndex = 0;
				configureShopList();
				AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
				int num = cmbStatus.Items.Count - 1;
				int num2 = 1;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					autoCompleteStringCollection.Add(Convert.ToString(RuntimeHelpers.GetObjectValue(cmbStatus.Items[num2])));
					num2++;
				}
				cmbStatus.AutoCompleteCustomSource = autoCompleteStringCollection;
				chkOpen.Checked = true;
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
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
	}

	private void btnSearch_Click(object sender, EventArgs e)
	{
		try
		{
			if (lstShopInfo.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoShopSelected"));
				return;
			}
			if (!chkIsProcessed.Checked && ((!chkOpen.Checked && !chkApproved.Checked && !chkRejected.Checked) ? true : false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgStatusSelectionValidation"));
				return;
			}
			string text = "SELECT  distinct tblRequisitionRequest.ro_id, tblRequisitionRequest.shop_id,   tblDefShops.shop_name AS Shop, tblRequisitionRequest.ro_date AS Date, tblRequisitionRequest.ro_ref_no AS [Reference No.],  CASE WHEN tblRequisitionRequest.approved_status = 'Awaited' THEN 'Open' ELSE tblRequisitionRequest.approved_status END AS Status,  tblRequisitionRequest.comments AS Remarks, isnull(tblRequisitionRequest.is_consolidate,0) AS [Is Processed],TblSecurityUser.user_name as [Process By], tblRequisitionRequest.consolidate_Date as [Process Date]  FROM         tblRequisitionRequest INNER JOIN  tblRequisitionRequestDetail ON tblRequisitionRequest.ro_id = tblRequisitionRequestDetail.ro_id AND  tblRequisitionRequest.shop_id = tblRequisitionRequestDetail.shop_id INNER JOIN  tblDefShops ON tblRequisitionRequest.shop_id = tblDefShops.shop_id LEFT OUTER JOIN  TblSecurityUser ON tblRequisitionRequest.is_consolidate_by = TblSecurityUser.User_id where  tblRequisitionRequest.ro_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' and tblRequisitionRequest.shop_id in (" + lstShopInfo.SelectedIDs + ")";
			if (chkOpen.Checked)
			{
				text += " and tblRequisitionRequest.approved_status = 'Awaited' and  tblRequisitionRequest.is_consolidate=0 ";
			}
			else if (chkApproved.Checked)
			{
				text += " and tblRequisitionRequest.approved_status = 'Approved' and  tblRequisitionRequest.is_consolidate=0 ";
			}
			else if (chkRejected.Checked)
			{
				text += " and tblRequisitionRequest.approved_status = 'Rejected' and  tblRequisitionRequest.is_consolidate=0 ";
			}
			if (chkIsProcessed.Checked)
			{
				text += " and  tblRequisitionRequest.is_consolidate=1";
			}
			if (cmbSource.SelectedIndex > 0)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(text + " and  isnull(tblRequisitionRequest.requisition_source,0) = ", cmbSource.SelectedValue));
			}
			text += " order by tblRequisitionRequest.ro_id Desc";
			DataTable dataTable = new DALReports().GetDataTable(text);
			grdRequisitions.DataSource = null;
			grdRequisitions.DataSource = dataTable;
			grdRequisitions.RetrieveStructure();
			ApplyGridSettings();
			cmbStatus.SelectedIndex = 0;
			grdAllRecords.DataSource = null;
			grdAllRecords.RetrieveStructure();
			txtRemarks.Text = string.Empty;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkOpen_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkOpen.Checked)
			{
				chkApproved.Checked = false;
				chkRejected.Checked = false;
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

	private object getAvailableQty(string strCriteria)
	{
		object result = default(object);
		try
		{
			SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
			SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.CommandText = "sp_stock";
			sqlCommand.Connection = connection;
			sqlCommand.CommandTimeout = 2000;
			sqlCommand.Parameters.Add("@todate", SqlDbType.DateTime);
			sqlCommand.Parameters.Add("@ShopId", SqlDbType.Int);
			sqlCommand.Parameters.Add("@StrCriteria", SqlDbType.NVarChar, int.MaxValue);
			sqlCommand.Parameters["@todate"].Value = DateTime.Now;
			sqlCommand.Parameters["@ShopId"].Value = Convert.ToInt32(grdRequisitions.GetValue(1).ToString());
			sqlCommand.Parameters["@StrCriteria"].Value = strCriteria;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
			DataTable dataTable = new DataTable("GetRecords");
			sqlDataAdapter.Fill(dataTable);
			sqlCommand.Dispose();
			sqlCommand = null;
			result = dataTable;
			return result;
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
			SqlDataAdapter sqlDataAdapter = null;
		}
		return result;
	}

	private void grdRequisitions_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			req_ID = Convert.ToInt32(grdRequisitions.GetValue(0).ToString());
			shop_id = Convert.ToInt32(grdRequisitions.GetValue(1).ToString());
			string strSql = "SELECT     CASE WHEN tbldeflineitems.isassortmentenabled = 1 THEN dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code  ELSE tblDefProducts.Product_number END AS [Product Code], tblDefProducts.item_name as [Product Name], SUM(tblRequisitionRequestDetail.row_qty) as [Requisition Qty],  SUM(tblRequisitionRequestDetail.approved_qty) as [Approved Qty],0.0 As [Current Stock],isnull(tblIntransit.strQuantity,0)  As [Intransit Qty ],tblRequisitionRequestDetail.product_Item_id,tblProductItem.Avg_Cost_Price As [Cost Price], tblDefProductPrice.product_price As [Retail Price], SUM(0.00) As [Value At Retail Price], COUNT(*) As [Count] FROM         tblRequisitionRequestDetail INNER JOIN  tblRequisitionRequest ON tblRequisitionRequest.ro_id = tblRequisitionRequestDetail.ro_id AND   tblRequisitionRequest.shop_id = tblRequisitionRequestDetail.shop_id INNER JOIN  tblProductItem ON tblRequisitionRequestDetail.product_item_id = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID INNER JOIN  tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN  tblDefLineItems ON tblDefLineItems.line_item_id = tblDefProducts.line_item_id INNER JOIN  tblDefSizes ON tblDefSizes.size_id = tblProductItem.size_id INNER JOIN  tblDefCombinitions ON tblDefCombinitions.combinition_id = tblProductItem.combinition_id  left outer join (Select Sum(Case When dispatch_quantity is null then str_quantity else dispatch_quantity end) As strQuantity,Product_Item_ID from tblStrItems  inner join tblStrs ON tblStrs.str_id = tblStrItems.Str_id  where tblStrItems.Receive_Shop_ID = " + Conversions.ToString(shop_id) + "  and tblStrs.receive_status = 'Awaited' and str_status <> 'Close' group by tblStrItems.Product_Item_ID) As tblIntransit  On tblIntransit.Product_Item_ID =  tblRequisitionRequestDetail.product_item_id  where tblDefProductPrice.end_date Is Null And tblRequisitionRequestDetail.ro_id = " + Conversions.ToString(req_ID) + " And tblRequisitionRequestDetail.shop_id = " + Conversions.ToString(shop_id) + " group by  CASE WHEN tbldeflineitems.isassortmentenabled = 1 THEN dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code ELSE tblDefProducts.Product_number END, tblDefProducts.item_name, tblIntransit.strQuantity,tblRequisitionRequestDetail.product_Item_id,tblProductItem.Avg_Cost_Price, tblDefProductPrice.product_price ";
			DataTable dataTable = new DALReports().GetDataTable(strSql);
			dataTable.Columns[9].Expression = "isnull([Retail Price],0) * isnull([Approved Qty],0)";
			string text = "tblProductItem.Product_Item_ID in (";
			text += string.Join(",", (from object row in dataTable.Rows
				select Conversions.ToString(NewLateBinding.LateGet(row, null, "Item", new object[1] { "product_Item_id" }, null, null, null))).ToArray());
			text += ")";
			text += " AND tblDefProductPrice.end_date Is Null ";
			object objectValue = RuntimeHelpers.GetObjectValue(getAvailableQty(text));
			if (Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Rows", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
			{
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow[] array = (DataRow[])NewLateBinding.LateGet(objectValue, null, "Select", new object[1] { Operators.ConcatenateObject(Operators.ConcatenateObject("product_item_id=", row["Product_Item_Id"]), " ") }, null, null, null);
					if (array.Length != 0)
					{
						row["Current Stock"] = RuntimeHelpers.GetObjectValue(array[0]["ClosingStock"]);
					}
				}
			}
			grdAllRecords.DataSource = null;
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].Caption = "STR Intransit";
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[0].Width = 150;
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[8].Width = 150;
			grdAllRecords.RootTable.Columns[7].Width = 150;
			grdAllRecords.RootTable.Columns[9].Width = 150;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[7].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[9].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[9].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[9].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[10].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			if (ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[7].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[7].Visible = false;
			}
			txtRemarks.Text = Conversions.ToString(grdRequisitions.GetValue(6));
			Tab.SelectedIndex = 1;
			if (Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(grdRequisitions.GetValue(7), true, TextCompare: false), (Operators.CompareString(grdRequisitions.GetValue(5).ToString().ToUpper(), "REJECTED", TextCompare: false) == 0 && mobjControlList["AllowApproval"] == null) ? true : false)))
			{
				btnUpdate.Enabled = false;
			}
			else
			{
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

	private void Tab_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Tab.SelectedIndex == 0)
			{
				btnUpdate.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				btnFirst.Enabled = false;
				btnLast.Enabled = false;
			}
			else
			{
				btnNext.Enabled = true;
				btnPrevious.Enabled = true;
				btnFirst.Enabled = true;
				btnLast.Enabled = true;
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			if (cmbStatus.Enabled && cmbStatus.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a valid status.");
				return;
			}
			if (!cmbStatus.Items.Contains(cmbStatus.Text))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a valid status.");
				return;
			}
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSaveDetailValidation"));
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			if ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(grdAllRecords.GetTotal(grdAllRecords.RootTable.Columns[3], AggregateFunction.Sum))) == 0) & (cmbStatus.SelectedIndex == 1))
			{
				DialogResult dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage("Total approved quantity is zero. Do you want to reject it?", MessageBoxDefaultButton.Button1);
				if (dialogResult2 != DialogResult.Yes)
				{
					return;
				}
				cmbStatus.SelectedIndex = 2;
			}
			bool flag = new RequisitionRequestDAL().ApproveRequisition(dataTable.GetChanges(DataRowState.Modified), cmbStatus.Text, req_ID, shop_id, txtRemarks.Text);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
			grdRequisitions_RowDoubleClick(null, null);
			btnSearch_Click(null, null);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkIsProcessed_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkIsProcessed.Checked)
			{
				chkOpen.Checked = false;
				chkApproved.Checked = false;
				chkRejected.Checked = false;
				chkOpen.Enabled = false;
				chkApproved.Enabled = false;
				chkRejected.Enabled = false;
			}
			else
			{
				chkOpen.Enabled = true;
				chkApproved.Enabled = true;
				chkRejected.Enabled = true;
				chkOpen.Checked = true;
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

	private void chkApproved_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkApproved.Checked)
			{
				chkOpen.Checked = false;
				chkRejected.Checked = false;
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

	private void chkRejected_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (chkRejected.Checked)
			{
				chkOpen.Checked = false;
				chkApproved.Checked = false;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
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
				if (grdRequisitions.RowCount == 0)
				{
					return;
				}
				Button button = (Button)sender;
				if (Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdRequisitions.Row = 0;
				}
				else if (Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdRequisitions.Row > 0)
					{
						grdRequisitions.Row -= 1;
					}
				}
				else if (Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdRequisitions.Row < grdRequisitions.RowCount - 1)
					{
						grdRequisitions.Row += 1;
					}
				}
				else if (Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdRequisitions.Row = grdRequisitions.RowCount - 1;
				}
				grdRequisitions_RowDoubleClick(null, null);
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

	private void grdAllRecords_CellUpdated(object sender, ColumnActionEventArgs e)
	{
		if (e.Column.Index == 3)
		{
			grdAllRecords.SetValue(9, Operators.MultiplyObject(grdAllRecords.GetValue(8), grdAllRecords.GetValue(3)));
		}
	}

	private void btnNew_Click(object sender, EventArgs e)
	{
	}

	public void configureShopList()
	{
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow("select count(*) as cnt from tblorderday");
			if (dataRow != null)
			{
				if (Operators.ConditionalCompareObjectGreater(dataRow[0], 0, TextCompare: false))
				{
					string text = CBOCollectionDAL.GetServerDateTime().Date.DayOfWeek.ToString();
					DataTable dataTable = new DALReports().GetDataTable("select ShopID as [Shop ID],'['+ shop_code + '] ' + Shop_name as Shop from tblorderday inner join tbldefshops on tbldefshops.shop_id=tblorderday.shopID where Days like '%" + text + "%'");
					if (dataTable != null && dataTable.Rows.Count > 0)
					{
						lstShopInfo.ListItem.DataSource = null;
						lstShopInfo.ListItem.DisplayMember = "Shop";
						lstShopInfo.ListItem.ValueMember = "Shop ID";
						lstShopInfo.ListItem.DataSource = dataTable;
					}
				}
				else
				{
					lstShopInfo.ConfigureControl();
				}
			}
			else
			{
				lstShopInfo.ConfigureControl();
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
