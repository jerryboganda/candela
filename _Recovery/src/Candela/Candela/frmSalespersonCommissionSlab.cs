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
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSalespersonCommissionSlab : Form, IGeneral
{
	private enum EnumGridCommissionRange
	{
		RangeID,
		StartRange,
		EndRange,
		Percentage,
		AddNewRow,
		Delete
	}

	private enum EnumGridCommissionRecord
	{
		SlabID,
		SlabCode,
		EnteredDate
	}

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

	[AccessedThroughProperty("NotifyIcon1")]
	private NotifyIcon _NotifyIcon1;

	[AccessedThroughProperty("dlgPrescriptionImage")]
	private OpenFileDialog _dlgPrescriptionImage;

	[AccessedThroughProperty("FileSystemWatcher1")]
	private FileSystemWatcher _FileSystemWatcher1;

	[AccessedThroughProperty("CachedcrptPosDayEndClosingReport1")]
	private CachedcrptPosDayEndClosingReport _CachedcrptPosDayEndClosingReport1;

	[AccessedThroughProperty("TabSalespersonCommissionSlab")]
	private TabControl _TabSalespersonCommissionSlab;

	[AccessedThroughProperty("TabPgBookOrder")]
	private TabPage _TabPgBookOrder;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdCommissionRange")]
	private GridEX _grdCommissionRange;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("lblCommissionPer")]
	private Label _lblCommissionPer;

	[AccessedThroughProperty("lblEndRange")]
	private Label _lblEndRange;

	[AccessedThroughProperty("lblStartRange")]
	private Label _lblStartRange;

	[AccessedThroughProperty("txtStartRange")]
	private TextBox _txtStartRange;

	[AccessedThroughProperty("txtEndRange")]
	private TextBox _txtEndRange;

	[AccessedThroughProperty("btnAddRangeGrd")]
	private Button _btnAddRangeGrd;

	[AccessedThroughProperty("txtPercentage")]
	private TextBox _txtPercentage;

	[AccessedThroughProperty("SlabGroupBox")]
	private GroupBox _SlabGroupBox;

	[AccessedThroughProperty("txtSlabCode")]
	private TextBox _txtSlabCode;

	[AccessedThroughProperty("lblSlabCode")]
	private Label _lblSlabCode;

	[AccessedThroughProperty("lstSalePersonInfo")]
	private uiListControl _lstSalePersonInfo;

	[AccessedThroughProperty("TabPgSearchOrders")]
	private TabPage _TabPgSearchOrders;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	private NameValueCollection mobjControlList;

	private List<SalespersonCommissionSlabModel> mobjModel;

	private int intPkId;

	private DataTable RangeDT;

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

	internal virtual NotifyIcon NotifyIcon1
	{
		[DebuggerNonUserCode]
		get
		{
			return _NotifyIcon1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_NotifyIcon1 = value;
		}
	}

	internal virtual OpenFileDialog dlgPrescriptionImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _dlgPrescriptionImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dlgPrescriptionImage = value;
		}
	}

	internal virtual FileSystemWatcher FileSystemWatcher1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FileSystemWatcher1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FileSystemWatcher1 = value;
		}
	}

	internal virtual CachedcrptPosDayEndClosingReport CachedcrptPosDayEndClosingReport1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CachedcrptPosDayEndClosingReport1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CachedcrptPosDayEndClosingReport1 = value;
		}
	}

	internal virtual TabControl TabSalespersonCommissionSlab
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSalespersonCommissionSlab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSalespersonCommissionSlab = value;
		}
	}

	internal virtual TabPage TabPgBookOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBookOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBookOrder = value;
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

	internal virtual GridEX grdCommissionRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdCommissionRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdCommissionRange_Click;
			if (_grdCommissionRange != null)
			{
				_grdCommissionRange.Click -= value2;
			}
			_grdCommissionRange = value;
			if (_grdCommissionRange != null)
			{
				_grdCommissionRange.Click += value2;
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

	internal virtual Label lblCommissionPer
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCommissionPer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCommissionPer = value;
		}
	}

	internal virtual Label lblEndRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblEndRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblEndRange = value;
		}
	}

	internal virtual Label lblStartRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStartRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStartRange = value;
		}
	}

	internal virtual TextBox txtStartRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtStartRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtStartRange_KeyPress;
			if (_txtStartRange != null)
			{
				_txtStartRange.KeyPress -= value2;
			}
			_txtStartRange = value;
			if (_txtStartRange != null)
			{
				_txtStartRange.KeyPress += value2;
			}
		}
	}

	internal virtual TextBox txtEndRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtEndRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtEndRange_KeyPress;
			if (_txtEndRange != null)
			{
				_txtEndRange.KeyPress -= value2;
			}
			_txtEndRange = value;
			if (_txtEndRange != null)
			{
				_txtEndRange.KeyPress += value2;
			}
		}
	}

	internal virtual Button btnAddRangeGrd
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAddRangeGrd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAddRangeGrd_Click;
			if (_btnAddRangeGrd != null)
			{
				_btnAddRangeGrd.Click -= value2;
			}
			_btnAddRangeGrd = value;
			if (_btnAddRangeGrd != null)
			{
				_btnAddRangeGrd.Click += value2;
			}
		}
	}

	internal virtual TextBox txtPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtPercentage_KeyPress;
			if (_txtPercentage != null)
			{
				_txtPercentage.KeyPress -= value2;
			}
			_txtPercentage = value;
			if (_txtPercentage != null)
			{
				_txtPercentage.KeyPress += value2;
			}
		}
	}

	internal virtual GroupBox SlabGroupBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _SlabGroupBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SlabGroupBox = value;
		}
	}

	internal virtual TextBox txtSlabCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSlabCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSlabCode = value;
		}
	}

	internal virtual Label lblSlabCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSlabCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSlabCode = value;
		}
	}

	internal virtual uiListControl lstSalePersonInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSalePersonInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSalePersonInfo = value;
		}
	}

	internal virtual TabPage TabPgSearchOrders
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSearchOrders;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSearchOrders = value;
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

	internal virtual GroupBox GroupBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox9 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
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
			EventHandler value2 = grdAllRecords_DoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DoubleClick += value2;
			}
		}
	}

	public frmSalespersonCommissionSlab()
	{
		base.Load += frmSalespersonCommissionSlab_Load;
		base.Activated += frmSalespersonCommissionSlab_Activated;
		base.KeyDown += frmSalespersonCommissionSlab_KeyDown;
		__ENCAddToList(this);
		mobjModel = new List<SalespersonCommissionSlabModel>();
		RangeDT = new DataTable();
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
		this.dlgPrescriptionImage = new System.Windows.Forms.OpenFileDialog();
		this.FileSystemWatcher1 = new System.IO.FileSystemWatcher();
		this.CachedcrptPosDayEndClosingReport1 = new Candela.CachedcrptPosDayEndClosingReport();
		this.TabSalespersonCommissionSlab = new System.Windows.Forms.TabControl();
		this.TabPgBookOrder = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdCommissionRange = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.lblCommissionPer = new System.Windows.Forms.Label();
		this.lblEndRange = new System.Windows.Forms.Label();
		this.lblStartRange = new System.Windows.Forms.Label();
		this.txtStartRange = new System.Windows.Forms.TextBox();
		this.txtEndRange = new System.Windows.Forms.TextBox();
		this.btnAddRangeGrd = new System.Windows.Forms.Button();
		this.txtPercentage = new System.Windows.Forms.TextBox();
		this.SlabGroupBox = new System.Windows.Forms.GroupBox();
		this.txtSlabCode = new System.Windows.Forms.TextBox();
		this.lblSlabCode = new System.Windows.Forms.Label();
		this.lstSalePersonInfo = new Candela.uiListControl();
		this.TabPgSearchOrders = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.FileSystemWatcher1).BeginInit();
		this.TabSalespersonCommissionSlab.SuspendLayout();
		this.TabPgBookOrder.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdCommissionRange).BeginInit();
		this.GroupBox3.SuspendLayout();
		this.SlabGroupBox.SuspendLayout();
		this.TabPgSearchOrders.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(965, 0);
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
		this.btnCancel.TabIndex = 8;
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
		this.btnDelete.TabIndex = 7;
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
		this.btnUpdate.TabIndex = 6;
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
		this.btnSave.TabIndex = 5;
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
		this.btnNew.TabIndex = 4;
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
		location = new System.Drawing.Point(0, 575);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		this.dlgPrescriptionImage.FileName = "OpenFileDialog1";
		this.FileSystemWatcher1.EnableRaisingEvents = true;
		this.FileSystemWatcher1.SynchronizingObject = this;
		this.TabSalespersonCommissionSlab.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabSalespersonCommissionSlab.Controls.Add(this.TabPgBookOrder);
		this.TabSalespersonCommissionSlab.Controls.Add(this.TabPgSearchOrders);
		System.Windows.Forms.TabControl tabSalespersonCommissionSlab = this.TabSalespersonCommissionSlab;
		location = new System.Drawing.Point(0, -1);
		tabSalespersonCommissionSlab.Location = location;
		System.Windows.Forms.TabControl tabSalespersonCommissionSlab2 = this.TabSalespersonCommissionSlab;
		margin = new System.Windows.Forms.Padding(0);
		tabSalespersonCommissionSlab2.Margin = margin;
		this.TabSalespersonCommissionSlab.Name = "TabSalespersonCommissionSlab";
		System.Windows.Forms.TabControl tabSalespersonCommissionSlab3 = this.TabSalespersonCommissionSlab;
		location = new System.Drawing.Point(0, 0);
		tabSalespersonCommissionSlab3.Padding = location;
		this.TabSalespersonCommissionSlab.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSalespersonCommissionSlab4 = this.TabSalespersonCommissionSlab;
		size = new System.Drawing.Size(1028, 573);
		tabSalespersonCommissionSlab4.Size = size;
		this.TabSalespersonCommissionSlab.TabIndex = 0;
		this.TabPgBookOrder.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgBookOrder = this.TabPgBookOrder;
		location = new System.Drawing.Point(4, 22);
		tabPgBookOrder.Location = location;
		System.Windows.Forms.TabPage tabPgBookOrder2 = this.TabPgBookOrder;
		margin = new System.Windows.Forms.Padding(0);
		tabPgBookOrder2.Margin = margin;
		this.TabPgBookOrder.Name = "TabPgBookOrder";
		System.Windows.Forms.TabPage tabPgBookOrder3 = this.TabPgBookOrder;
		size = new System.Drawing.Size(1020, 547);
		tabPgBookOrder3.Size = size;
		this.TabPgBookOrder.TabIndex = 0;
		this.TabPgBookOrder.Text = "Slab";
		this.TabPgBookOrder.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.GroupBox2);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.Controls.Add(this.SlabGroupBox);
		this.GroupBox1.Controls.Add(this.lstSalePersonInfo);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(4, 4);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1013, 540);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdCommissionRange);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(10, 145);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(742, 368);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdCommissionRange.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdCommissionRange.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdCommissionRange.EmptyRows = true;
		this.grdCommissionRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdCommissionRange.GroupByBoxVisible = false;
		this.grdCommissionRange.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdCommissionRange;
		location = new System.Drawing.Point(6, 45);
		gridEX.Location = location;
		this.grdCommissionRange.Name = "grdCommissionRange";
		this.grdCommissionRange.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdCommissionRange;
		size = new System.Drawing.Size(730, 317);
		gridEX2.Size = size;
		this.grdCommissionRange.TabIndex = 4;
		this.grdCommissionRange.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdCommissionRange.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 13);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdCommissionRange;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(732, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox3.Controls.Add(this.lblCommissionPer);
		this.GroupBox3.Controls.Add(this.lblEndRange);
		this.GroupBox3.Controls.Add(this.lblStartRange);
		this.GroupBox3.Controls.Add(this.txtStartRange);
		this.GroupBox3.Controls.Add(this.txtEndRange);
		this.GroupBox3.Controls.Add(this.btnAddRangeGrd);
		this.GroupBox3.Controls.Add(this.txtPercentage);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(10, 72);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(507, 67);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 43;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Label label = this.lblCommissionPer;
		location = new System.Drawing.Point(319, 14);
		label.Location = location;
		this.lblCommissionPer.Name = "lblCommissionPer";
		System.Windows.Forms.Label label2 = this.lblCommissionPer;
		size = new System.Drawing.Size(78, 15);
		label2.Size = size;
		this.lblCommissionPer.TabIndex = 44;
		this.lblCommissionPer.Text = "Commission %";
		System.Windows.Forms.Label label3 = this.lblEndRange;
		location = new System.Drawing.Point(161, 14);
		label3.Location = location;
		this.lblEndRange.Name = "lblEndRange";
		System.Windows.Forms.Label label4 = this.lblEndRange;
		size = new System.Drawing.Size(78, 15);
		label4.Size = size;
		this.lblEndRange.TabIndex = 43;
		this.lblEndRange.Text = "End Range";
		System.Windows.Forms.Label label5 = this.lblStartRange;
		location = new System.Drawing.Point(3, 14);
		label5.Location = location;
		this.lblStartRange.Name = "lblStartRange";
		System.Windows.Forms.Label label6 = this.lblStartRange;
		size = new System.Drawing.Size(78, 15);
		label6.Size = size;
		this.lblStartRange.TabIndex = 42;
		this.lblStartRange.Text = "Start Range";
		System.Windows.Forms.TextBox textBox = this.txtStartRange;
		location = new System.Drawing.Point(6, 35);
		textBox.Location = location;
		this.txtStartRange.MaxLength = 8;
		this.txtStartRange.Name = "txtStartRange";
		System.Windows.Forms.TextBox textBox2 = this.txtStartRange;
		size = new System.Drawing.Size(152, 20);
		textBox2.Size = size;
		this.txtStartRange.TabIndex = 38;
		this.txtStartRange.Tag = "IsRequired";
		this.txtStartRange.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.TextBox textBox3 = this.txtEndRange;
		location = new System.Drawing.Point(164, 34);
		textBox3.Location = location;
		this.txtEndRange.MaxLength = 8;
		this.txtEndRange.Name = "txtEndRange";
		System.Windows.Forms.TextBox textBox4 = this.txtEndRange;
		size = new System.Drawing.Size(152, 20);
		textBox4.Size = size;
		this.txtEndRange.TabIndex = 39;
		this.txtEndRange.Tag = "IsRequired";
		this.txtEndRange.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button21 = this.btnAddRangeGrd;
		location = new System.Drawing.Point(395, 31);
		button21.Location = location;
		this.btnAddRangeGrd.Name = "btnAddRangeGrd";
		System.Windows.Forms.Button button22 = this.btnAddRangeGrd;
		size = new System.Drawing.Size(57, 26);
		button22.Size = size;
		this.btnAddRangeGrd.TabIndex = 41;
		this.btnAddRangeGrd.Tag = "";
		this.btnAddRangeGrd.Text = "Add";
		this.btnAddRangeGrd.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox5 = this.txtPercentage;
		location = new System.Drawing.Point(322, 34);
		textBox5.Location = location;
		this.txtPercentage.MaxLength = 3;
		this.txtPercentage.Name = "txtPercentage";
		System.Windows.Forms.TextBox textBox6 = this.txtPercentage;
		size = new System.Drawing.Size(67, 20);
		textBox6.Size = size;
		this.txtPercentage.TabIndex = 40;
		this.txtPercentage.Tag = "IsRequired";
		this.txtPercentage.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.SlabGroupBox.Controls.Add(this.txtSlabCode);
		this.SlabGroupBox.Controls.Add(this.lblSlabCode);
		System.Windows.Forms.GroupBox slabGroupBox = this.SlabGroupBox;
		location = new System.Drawing.Point(10, 16);
		slabGroupBox.Location = location;
		this.SlabGroupBox.Name = "SlabGroupBox";
		System.Windows.Forms.GroupBox slabGroupBox2 = this.SlabGroupBox;
		size = new System.Drawing.Size(507, 50);
		slabGroupBox2.Size = size;
		this.SlabGroupBox.TabIndex = 42;
		this.SlabGroupBox.TabStop = false;
		System.Windows.Forms.TextBox textBox7 = this.txtSlabCode;
		location = new System.Drawing.Point(85, 19);
		textBox7.Location = location;
		this.txtSlabCode.MaxLength = 50;
		this.txtSlabCode.Name = "txtSlabCode";
		System.Windows.Forms.TextBox textBox8 = this.txtSlabCode;
		size = new System.Drawing.Size(212, 20);
		textBox8.Size = size;
		this.txtSlabCode.TabIndex = 37;
		this.txtSlabCode.Tag = "IsRequired";
		System.Windows.Forms.Label label7 = this.lblSlabCode;
		location = new System.Drawing.Point(1, 19);
		label7.Location = location;
		this.lblSlabCode.Name = "lblSlabCode";
		System.Windows.Forms.Label label8 = this.lblSlabCode;
		size = new System.Drawing.Size(78, 15);
		label8.Size = size;
		this.lblSlabCode.TabIndex = 0;
		this.lblSlabCode.Text = "Slab Code";
		this.lstSalePersonInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSalePersonInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lstSalePersonInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSalePersonInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstSalePersonInfo.disableWhenChecked = false;
		this.lstSalePersonInfo.FBREnabled = false;
		this.lstSalePersonInfo.HeadingLabelName = null;
		this.lstSalePersonInfo.HeadingText = "Salesperson";
		Candela.uiListControl obj = this.lstSalePersonInfo;
		location = new System.Drawing.Point(779, 19);
		obj.Location = location;
		this.lstSalePersonInfo.Name = "lstSalePersonInfo";
		this.lstSalePersonInfo.OnlyActiveShops = false;
		this.lstSalePersonInfo.ShopOwnerID = null;
		this.lstSalePersonInfo.ShowAddNewButton = false;
		this.lstSalePersonInfo.ShowFilterButton = true;
		this.lstSalePersonInfo.ShowInverse = true;
		this.lstSalePersonInfo.ShowMagnifierButton = false;
		this.lstSalePersonInfo.ShowNoCheck = false;
		this.lstSalePersonInfo.ShowResetAllButton = false;
		this.lstSalePersonInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstSalePersonInfo;
		size = new System.Drawing.Size(225, 467);
		obj2.Size = size;
		this.lstSalePersonInfo.TabIndex = 3;
		this.lstSalePersonInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabPgSearchOrders.Controls.Add(this.GroupBox6);
		System.Windows.Forms.TabPage tabPgSearchOrders = this.TabPgSearchOrders;
		location = new System.Drawing.Point(4, 22);
		tabPgSearchOrders.Location = location;
		System.Windows.Forms.TabPage tabPgSearchOrders2 = this.TabPgSearchOrders;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSearchOrders2.Margin = margin;
		this.TabPgSearchOrders.Name = "TabPgSearchOrders";
		System.Windows.Forms.TabPage tabPgSearchOrders3 = this.TabPgSearchOrders;
		size = new System.Drawing.Size(1020, 547);
		tabPgSearchOrders3.Size = size;
		this.TabPgSearchOrders.TabIndex = 1;
		this.TabPgSearchOrders.Text = "Record";
		this.TabPgSearchOrders.UseVisualStyleBackColor = true;
		this.GroupBox6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox6.Controls.Add(this.GroupBox9);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox6;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox6;
		size = new System.Drawing.Size(1014, 541);
		groupBox8.Size = size;
		this.GroupBox6.TabIndex = 0;
		this.GroupBox6.TabStop = false;
		this.GroupBox9.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox9.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox9.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox9;
		location = new System.Drawing.Point(7, 19);
		groupBox9.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox9;
		size = new System.Drawing.Size(1001, 516);
		groupBox10.Size = size;
		this.GroupBox9.TabIndex = 2;
		this.GroupBox9.TabStop = false;
		this.UiCtrlGridBar3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(989, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar3.TabIndex = 7;
		this.UiCtrlGridBar3.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(6, 50);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(989, 460);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 6;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 625);
		this.ClientSize = size;
		this.Controls.Add(this.TabSalespersonCommissionSlab);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmSalespersonCommissionSlab";
		this.Text = "Salesperson Commission Slab";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.FileSystemWatcher1).EndInit();
		this.TabSalespersonCommissionSlab.ResumeLayout(false);
		this.TabPgBookOrder.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdCommissionRange).EndInit();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.SlabGroupBox.ResumeLayout(false);
		this.SlabGroupBox.PerformLayout();
		this.TabPgSearchOrders.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox9.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void SetButtonImages()
	{
	}

	void IGeneral.SetButtonImages()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetButtonImages
		this.SetButtonImages();
	}

	public void FillCombos(string Condition = "")
	{
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetShopEmployeeList.ToString()]).Copy(), "[Is Sales Person] = '1' AND [End Date] IS NULL");
			if (filterDataFromDataTable != null)
			{
				if (filterDataFromDataTable.Count != 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(filterDataFromDataTable[0]["Shop Employee Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
					{
						filterDataFromDataTable.Table.Rows.RemoveAt(0);
					}
					lstSalePersonInfo.ListItem.DataSource = null;
					lstSalePersonInfo.ListItem.DisplayMember = "Shop Employee Name";
					lstSalePersonInfo.ListItem.ValueMember = "Shop Employee ID";
					lstSalePersonInfo.ListItem.DataSource = filterDataFromDataTable;
				}
				else
				{
					lstSalePersonInfo.ListItem.DataSource = null;
				}
			}
			else
			{
				lstSalePersonInfo.ListItem.DataSource = null;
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

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			DataTable all = new SalespersonCommissionSlabDal().GetAll();
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings("grdAllRecords");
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

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdCommissionRange", TextCompare: false) == 0)
			{
				grdCommissionRange.RootTable.Columns[0].Visible = false;
				grdCommissionRange.RootTable.Columns[1].EditType = EditType.NoEdit;
				grdCommissionRange.RootTable.Columns[2].EditType = EditType.NoEdit;
				grdCommissionRange.RootTable.Columns[3].EditType = EditType.NoEdit;
				grdCommissionRange.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				grdCommissionRange.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdCommissionRange.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdCommissionRange.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCommissionRange.RootTable.Columns[1].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCommissionRange.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCommissionRange.RootTable.Columns[2].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCommissionRange.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdCommissionRange.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "grdAllRecords", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
				grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	public void SetConfigurationBaseSetting()
	{
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			TabSalespersonCommissionSlab.SelectedIndex = 0;
			grdCommissionRange.DataSource = null;
			grdCommissionRange.RetrieveStructure();
			btnAddRangeGrd.Text = "Add";
			RangeDT = new DataTable();
			lstSalePersonInfo.ListItem.SelectedIndex = -1;
			btnAddRangeGrd.Enabled = true;
			txtStartRange.Enabled = true;
			txtStartRange.Text = "";
			txtSlabCode.Text = "";
			txtEndRange.Text = "";
			txtPercentage.Text = "";
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			txtSlabCode.Focus();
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
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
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
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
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
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSlabCode.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Slab code is required");
					txtSlabCode.Focus();
					return false;
				}
				if (grdCommissionRange.RecordCount == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Range is required");
					txtStartRange.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstSalePersonInfo.SelectedIDs, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Please Select Salesperson");
					lstSalePersonInfo.Focus();
					return false;
				}
				switch (Mode)
				{
				case global::Utility.Utility.EnumDataMode.New:
				{
					new SalespersonCommissionSlabDal().IsValidateForSave(txtSlabCode.Text);
					string text2 = new SalespersonCommissionSlabDal().IsValidateForSaveSalespersom(lstSalePersonInfo.SelectedIDs);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, "", TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Salesperson '" + text2 + "' already exists");
						lstSalePersonInfo.Focus();
						return false;
					}
					break;
				}
				case global::Utility.Utility.EnumDataMode.Edit:
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSlabCode.Text.ToUpper(), Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()).ToString().ToUpper(), TextCompare: false) != 0)
					{
						new SalespersonCommissionSlabDal().IsValidateForSave(txtSlabCode.Text);
					}
					string text = new SalespersonCommissionSlabDal().IsValidateForSaveSalespersom(lstSalePersonInfo.SelectedIDs, intPkId);
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Salesperson '" + text + "' already exists");
						lstSalePersonInfo.Focus();
						return false;
					}
					break;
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModel = new List<SalespersonCommissionSlabModel>();
				if (RangeDT == null || RangeDT.Rows.Count <= 0)
				{
					return;
				}
				List<SalespersonCommissionSlabModel> list = mobjModel;
				int num = RangeDT.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					SalespersonCommissionSlabModel salespersonCommissionSlabModel = new SalespersonCommissionSlabModel();
					SalespersonCommissionSlabModel salespersonCommissionSlabModel2 = salespersonCommissionSlabModel;
					salespersonCommissionSlabModel2.SlabCode = txtSlabCode.Text;
					salespersonCommissionSlabModel2.StartRange = Convert.ToInt32(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(RangeDT.Rows[num2]["Start_Range"])));
					salespersonCommissionSlabModel2.EndRange = Convert.ToInt32(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(RangeDT.Rows[num2]["End_Range"])));
					salespersonCommissionSlabModel2.Percentage = Convert.ToInt32(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(RangeDT.Rows[num2]["Percentage"])));
					salespersonCommissionSlabModel2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
					salespersonCommissionSlabModel2.EnteredDate = CBOCollectionDAL.GetServerDateTime();
					salespersonCommissionSlabModel2.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
					salespersonCommissionSlabModel2.EditedDate = CBOCollectionDAL.GetServerDateTime();
					if (num2 == 0)
					{
						string[] array = lstSalePersonInfo.SelectedIDs.Split(',');
						string[] array2 = array;
						foreach (string value in array2)
						{
							SalespersonCommissionSlabDetailModel salespersonCommissionSlabDetailModel = new SalespersonCommissionSlabDetailModel();
							SalespersonCommissionSlabDetailModel salespersonCommissionSlabDetailModel2 = salespersonCommissionSlabDetailModel;
							salespersonCommissionSlabDetailModel2.SalespersonId = Conversions.ToInteger(value);
							salespersonCommissionSlabDetailModel2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
							salespersonCommissionSlabDetailModel2.EnteredDate = CBOCollectionDAL.GetServerDateTime();
							salespersonCommissionSlabDetailModel2.EditedBy = ModUtlVariables.gObjUserInfo.UserID;
							salespersonCommissionSlabDetailModel2.EditedDate = CBOCollectionDAL.GetServerDateTime();
							salespersonCommissionSlabDetailModel2 = null;
							salespersonCommissionSlabModel.lstSlabDetail.Add(salespersonCommissionSlabDetailModel);
						}
					}
					salespersonCommissionSlabModel2 = null;
					mobjModel.Add(salespersonCommissionSlabModel);
					num2++;
				}
				list = null;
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

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				FillModel();
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new SalespersonCommissionSlabDal().Add(mobjModel))
				{
					GetAllRecords();
					grdAllRecords_SelectionChanged(null, null);
					ReSetControls();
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					FillModel();
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new SalespersonCommissionSlabDal().Deleted(intPkId) && new SalespersonCommissionSlabDal().Add(mobjModel))
					{
						GetAllRecords();
						int num = grdAllRecords.Row;
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						Application.DoEvents();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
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
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new SalespersonCommissionSlabDal().Deleted(intPkId))
					{
						int num = grdAllRecords.Row;
						grdAllRecords.SelectionChanged -= grdAllRecords_SelectionChanged;
						GetAllRecords();
						grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
						Application.DoEvents();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				throw ex2;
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

	private void frmSalespersonCommissionSlab_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			GetAllRecords();
			FillCombos();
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

	private void frmSalespersonCommissionSlab_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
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
				grdAllRecords_SelectionChanged(null, null);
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdAllRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdAllRecords.GetValue(0).ToString())));
					txtSlabCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(1).ToString()), "", grdAllRecords.GetValue(1).ToString()));
					ShowDetail();
					if (false)
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
	}

	private void grdAllRecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			if (grdAllRecords.RowCount > 0 && grdAllRecords.GetRow().RowType != RowType.FilterRow)
			{
				TabSalespersonCommissionSlab.SelectedIndex = 0;
				grdAllRecords_SelectionChanged(null, null);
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

	private void frmSalespersonCommissionSlab_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdAllRecords_SelectionChanged(null, null);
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "City");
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

	private void btnAddRangeGrd_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(txtStartRange.Text))
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Please Enter Start Range");
			txtStartRange.Focus();
		}
		else if (string.IsNullOrEmpty(txtEndRange.Text))
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Please Enter End Range");
			txtEndRange.Focus();
		}
		else if (string.IsNullOrEmpty(txtPercentage.Text))
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Please Enter Commission Percentage");
			txtPercentage.Focus();
		}
		else if (Convert.ToInt32(txtStartRange.Text) > Convert.ToInt32(txtEndRange.Text))
		{
			ModUtlGlobalFunctions.ShowErrorMessage("End Range must be greater than from Start Range");
			txtEndRange.Focus();
		}
		else if (Conversions.ToDouble(txtPercentage.Text) > 100.0)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Percentage cannot be greater than 100 %");
			txtPercentage.Focus();
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnAddRangeGrd.Text, "Add", TextCompare: false) == 0)
		{
			if (RangeDT == null)
			{
				RangeDT.Columns.Add("RangeID");
				RangeDT.Columns.Add("Start_Range");
				RangeDT.Columns.Add("End_Range");
				RangeDT.Columns.Add("Percentage");
				RangeDT.Columns[0].AutoIncrement = true;
			}
			else if (RangeDT.Rows.Count == 0)
			{
				RangeDT.Columns.Add("RangeID");
				RangeDT.Columns.Add("Start_Range");
				RangeDT.Columns.Add("End_Range");
				RangeDT.Columns.Add("Percentage");
			}
			DataRow dataRow = RangeDT.NewRow();
			dataRow["Start_Range"] = txtStartRange.Text;
			dataRow["End_Range"] = txtEndRange.Text;
			dataRow["Percentage"] = txtPercentage.Text;
			RangeDT.Rows.Add(dataRow);
			grdCommissionRange.DataSource = RangeDT;
			grdCommissionRange.RetrieveStructure();
			ApplyGridSettings("grdCommissionRange");
			txtStartRange.Text = Conversions.ToString(checked(Convert.ToInt32(txtEndRange.Text) + 1));
			txtStartRange.Enabled = false;
			txtEndRange.Text = string.Empty;
			txtPercentage.Text = string.Empty;
			txtEndRange.Focus();
		}
	}

	private void txtStartRange_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
		{
			e.Handled = false;
		}
	}

	private void txtEndRange_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
		{
			e.Handled = false;
		}
	}

	private void txtPercentage_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (!char.IsDigit(e.KeyChar))
		{
			e.Handled = true;
		}
		if ((e.KeyChar == '\b') | (e.KeyChar == '.'))
		{
			e.Handled = false;
		}
	}

	private void ShowDetail()
	{
		TabSalespersonCommissionSlab.SelectedIndex = 0;
		txtStartRange.Enabled = true;
		txtStartRange.Text = "";
		btnAddRangeGrd.Enabled = false;
		RangeDT = new SalespersonCommissionSlabDal().GetAllRanges(intPkId);
		DataTable allSalespersons = new SalespersonCommissionSlabDal().GetAllSalespersons(intPkId);
		grdCommissionRange.DataSource = RangeDT;
		lstSalePersonInfo.SelectItemsByIDs(Conversions.ToString(allSalespersons.Rows[0]["salespersonID"]));
		grdCommissionRange.RetrieveStructure();
		ApplyGridSettings("grdCommissionRange");
	}

	private void grdCommissionRange_Click(object sender, EventArgs e)
	{
	}
}
