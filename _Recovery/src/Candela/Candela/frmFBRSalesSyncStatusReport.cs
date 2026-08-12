using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
public class frmFBRSalesSyncStatusReport : Form, IGeneral, IReportsInterface
{
	private enum EnumGridDetail
	{
		Shop,
		shop_id,
		POSID,
		SaleDate,
		SaleId,
		GrossSales,
		Tax,
		NetSales,
		FBRInvoiceNo,
		FBRInvoiceCode,
		Status,
		SyncMessage,
		FBRResponseCode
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

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("cboPOS")]
	private ComboBox _cboPOS;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("rdNotSynced")]
	private RadioButton _rdNotSynced;

	[AccessedThroughProperty("rdsynced")]
	private RadioButton _rdsynced;

	[AccessedThroughProperty("TabFilterReport")]
	private TabControl _TabFilterReport;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("grdAllRecords1")]
	private GridEX _grdAllRecords1;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("rdAll")]
	private RadioButton _rdAll;

	[AccessedThroughProperty("btnChangeStatus")]
	private Button _btnChangeStatus;

	[AccessedThroughProperty("chkFBRResponseCode")]
	private CheckBox _chkFBRResponseCode;

	private NameValueCollection mobjControlList;

	private string strQry;

	private double pos_id;

	private int FBRModelLength;

	private DataTable dtitems;

	private bool FBRIntegration;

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

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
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

	internal virtual GroupBox grpShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grpShopInfo_Enter;
			if (_grpShopInfo != null)
			{
				_grpShopInfo.Enter -= value2;
			}
			_grpShopInfo = value;
			if (_grpShopInfo != null)
			{
				_grpShopInfo.Enter += value2;
			}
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

	internal virtual GroupBox GroupBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox10 = value;
		}
	}

	internal virtual ComboBox cboPOS
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboPOS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboPOS = value;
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

	internal virtual RadioButton rdNotSynced
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdNotSynced;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdNotSynced = value;
		}
	}

	internal virtual RadioButton rdsynced
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdsynced;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdsynced = value;
		}
	}

	internal virtual TabControl TabFilterReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabFilterReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabFilterReport_Selecting;
			if (_TabFilterReport != null)
			{
				_TabFilterReport.Selecting -= value2;
			}
			_TabFilterReport = value;
			if (_TabFilterReport != null)
			{
				_TabFilterReport.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgResult = value;
		}
	}

	internal virtual GridEX grdAllRecords1
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdAllRecords1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdAllRecords1 = value;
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

	internal virtual RadioButton rdAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdAll = value;
		}
	}

	internal virtual Button btnChangeStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnChangeStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnChangeStatus_Click;
			if (_btnChangeStatus != null)
			{
				_btnChangeStatus.Click -= value2;
			}
			_btnChangeStatus = value;
			if (_btnChangeStatus != null)
			{
				_btnChangeStatus.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkFBRResponseCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkFBRResponseCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkFBRResponseCode_CheckedChanged;
			if (_chkFBRResponseCode != null)
			{
				_chkFBRResponseCode.CheckedChanged -= value2;
			}
			_chkFBRResponseCode = value;
			if (_chkFBRResponseCode != null)
			{
				_chkFBRResponseCode.CheckedChanged += value2;
			}
		}
	}

	public frmFBRSalesSyncStatusReport()
	{
		base.Load += frmFBRSalesSyncStatusReport_Load;
		base.KeyDown += frmFBRSalesSyncStatusReport_KeyDown;
		__ENCAddToList(this);
		strQry = string.Empty;
		pos_id = 0.0;
		FBRModelLength = 0;
		FBRIntegration = false;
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
		this.btnChangeStatus = new System.Windows.Forms.Button();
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
		this.lblTitle = new System.Windows.Forms.Label();
		this.grdAllRecords1 = new Janus.Windows.GridEX.GridEX();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.cboPOS = new System.Windows.Forms.ComboBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.rdAll = new System.Windows.Forms.RadioButton();
		this.rdNotSynced = new System.Windows.Forms.RadioButton();
		this.rdsynced = new System.Windows.Forms.RadioButton();
		this.TabFilterReport = new System.Windows.Forms.TabControl();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.chkFBRResponseCode = new System.Windows.Forms.CheckBox();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords1).BeginInit();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabFilterReport.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.SuspendLayout();
		this.Panel1.Controls.Add(this.btnChangeStatus);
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
		System.Drawing.Point location = new System.Drawing.Point(0, 410);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 25;
		this.btnChangeStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.btnChangeStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnChangeStatus;
		location = new System.Drawing.Point(619, 3);
		button.Location = location;
		this.btnChangeStatus.Name = "btnChangeStatus";
		System.Windows.Forms.Button button2 = this.btnChangeStatus;
		size = new System.Drawing.Size(139, 39);
		button2.Size = size;
		this.btnChangeStatus.TabIndex = 28;
		this.btnChangeStatus.Text = "Re-Consider Error Invoices";
		this.btnChangeStatus.UseVisualStyleBackColor = false;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(967, 0);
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
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		location = new System.Drawing.Point(8, 9);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		size = new System.Drawing.Size(1019, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 26;
		this.lblTitle.Text = "C-25 FBR Sales Sync Status Report";
		this.grdAllRecords1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords1.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		this.grdAllRecords1.EmptyRows = true;
		this.grdAllRecords1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords1.GroupByBoxVisible = false;
		this.grdAllRecords1.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		this.grdAllRecords1.KeepRowSettings = true;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords1;
		location = new System.Drawing.Point(8, 41);
		gridEX.Location = location;
		this.grdAllRecords1.Name = "grdAllRecords1";
		this.grdAllRecords1.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords1.SettingsKey = "grdAllRecords1";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords1;
		size = new System.Drawing.Size(999, 302);
		gridEX2.Size = size;
		this.grdAllRecords1.TabIndex = 4;
		this.grdAllRecords1.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords1.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1015, 349);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.grpShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		this.grpShopInfo.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(779, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(231, 337);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 6;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.FBREnabled = true;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 6);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.OnlyReplicatedShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(218, 241);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.btnGenerateReport.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Button button23 = this.btnGenerateReport;
		location = new System.Drawing.Point(3, 295);
		button23.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button24 = this.btnGenerateReport;
		size = new System.Drawing.Size(225, 39);
		button24.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.GroupBox1);
		this.GroupBox3.Controls.Add(this.GroupBox10);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(767, 61);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.dtpToDate);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(6, 9);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(215, 43);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(116, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(100, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(91, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox10.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox10.Controls.Add(this.cboPOS);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox10;
		location = new System.Drawing.Point(248, 9);
		groupBox7.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox10;
		size = new System.Drawing.Size(213, 43);
		groupBox8.Size = size;
		this.GroupBox10.TabIndex = 7;
		this.GroupBox10.TabStop = false;
		this.GroupBox10.Text = "FBR POS Id";
		this.cboPOS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboPOS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboPOS;
		location = new System.Drawing.Point(6, 15);
		comboBox.Location = location;
		this.cboPOS.Name = "cboPOS";
		System.Windows.Forms.ComboBox comboBox2 = this.cboPOS;
		size = new System.Drawing.Size(201, 21);
		comboBox2.Size = size;
		this.cboPOS.TabIndex = 1;
		this.GroupBox4.Controls.Add(this.rdAll);
		this.GroupBox4.Controls.Add(this.rdNotSynced);
		this.GroupBox4.Controls.Add(this.rdsynced);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(467, 9);
		groupBox9.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		size = new System.Drawing.Size(278, 43);
		groupBox10.Size = size;
		this.GroupBox4.TabIndex = 6;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Status";
		this.rdAll.AutoSize = true;
		this.rdAll.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rdAll;
		location = new System.Drawing.Point(18, 16);
		radioButton.Location = location;
		this.rdAll.Name = "rdAll";
		System.Windows.Forms.RadioButton radioButton2 = this.rdAll;
		size = new System.Drawing.Size(36, 17);
		radioButton2.Size = size;
		this.rdAll.TabIndex = 2;
		this.rdAll.TabStop = true;
		this.rdAll.Text = "All";
		this.rdAll.UseVisualStyleBackColor = true;
		this.rdNotSynced.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdNotSynced;
		location = new System.Drawing.Point(180, 17);
		radioButton3.Location = location;
		this.rdNotSynced.Name = "rdNotSynced";
		System.Windows.Forms.RadioButton radioButton4 = this.rdNotSynced;
		size = new System.Drawing.Size(81, 17);
		radioButton4.Size = size;
		this.rdNotSynced.TabIndex = 1;
		this.rdNotSynced.Text = "Not Synced";
		this.rdNotSynced.UseVisualStyleBackColor = true;
		this.rdsynced.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdsynced;
		location = new System.Drawing.Point(87, 16);
		radioButton5.Location = location;
		this.rdsynced.Name = "rdsynced";
		System.Windows.Forms.RadioButton radioButton6 = this.rdsynced;
		size = new System.Drawing.Size(61, 17);
		radioButton6.Size = size;
		this.rdsynced.TabIndex = 0;
		this.rdsynced.Text = "Synced";
		this.rdsynced.UseVisualStyleBackColor = true;
		this.TabFilterReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabFilterReport.Controls.Add(this.TabPgCriteria);
		this.TabFilterReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabFilterReport = this.TabFilterReport;
		location = new System.Drawing.Point(4, 33);
		tabFilterReport.Location = location;
		System.Windows.Forms.TabControl tabFilterReport2 = this.TabFilterReport;
		margin = new System.Windows.Forms.Padding(0);
		tabFilterReport2.Margin = margin;
		this.TabFilterReport.Name = "TabFilterReport";
		System.Windows.Forms.TabControl tabFilterReport3 = this.TabFilterReport;
		location = new System.Drawing.Point(0, 0);
		tabFilterReport3.Padding = location;
		this.TabFilterReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabFilterReport4 = this.TabFilterReport;
		size = new System.Drawing.Size(1023, 375);
		tabFilterReport4.Size = size;
		this.TabFilterReport.TabIndex = 27;
		this.TabPgResult.Controls.Add(this.chkFBRResponseCode);
		this.TabPgResult.Controls.Add(this.UiCtrlGridBar2);
		this.TabPgResult.Controls.Add(this.grdAllRecords1);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1015, 349);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.UiCtrlGridBar2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(201, 8);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords1;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(804, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 5;
		this.UiCtrlGridBar2.TabStop = false;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 0);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords1;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(999, 28);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		System.Windows.Forms.CheckBox checkBox = this.chkFBRResponseCode;
		location = new System.Drawing.Point(9, 18);
		checkBox.Location = location;
		this.chkFBRResponseCode.Name = "chkFBRResponseCode";
		System.Windows.Forms.CheckBox checkBox2 = this.chkFBRResponseCode;
		size = new System.Drawing.Size(170, 17);
		checkBox2.Size = size;
		this.chkFBRResponseCode.TabIndex = 6;
		this.chkFBRResponseCode.Text = "More Details";
		this.chkFBRResponseCode.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 460);
		this.ClientSize = size;
		this.Controls.Add(this.TabFilterReport);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmFBRSalesSyncStatusReport";
		this.Text = "C-81 FBR Sales Sync Status Report";
		this.Panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords1).EndInit();
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabFilterReport.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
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
			cboPOS.ValueMember = "POSID";
			cboPOS.DisplayMember = "POS";
			object machineName = Environment.MachineName;
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetComputerList.ToString()]).Copy();
			if (dataTable != null)
			{
				DataGridView dataGridView = new DataGridView();
				DataRow[] array = dataTable.Select("[posid] is not null  ");
				if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1)) && !((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & (pos_id == 0.0)) && pos_id != 0.0)
				{
					array = dataTable.Select(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" [Computer Name] = '", machineName), "'")));
				}
				if (array.Length != 0)
				{
					dataGridView.DataSource = array.CopyToDataTable();
					dataTable = (DataTable)dataGridView.DataSource;
				}
				else
				{
					dataTable.Rows.Clear();
				}
			}
			try
			{
				if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3) & (pos_id == 0.0))
				{
					dataTable.Rows.Clear();
				}
				DataRow dataRow = dataTable.NewRow();
				dataRow["posid"] = "----All-----";
				dataTable.Rows.InsertAt(dataRow, 0);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			DataColumn dataColumn = new DataColumn("POS", typeof(string));
			dataColumn.Expression = "'' + [POSID] + '  ' ";
			dataTable.Columns.Add(dataColumn);
			if (dataTable != null)
			{
			}
			if (((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2) & (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1) & (dataTable.Rows.Count <= 2)) && pos_id != 0.0)
			{
				dataTable.Rows.Remove(dataTable.Rows[0]);
			}
			cboPOS.DataSource = dataTable;
			lstShopInfo.ConfigureControl();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	private void TabFilterReport_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (grdAllRecords1.RowCount > 0 && e.TabPage == TabPgCriteria)
			{
				btnChangeStatus.Visible = false;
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

	public void GetAllRecords(string Condition = "")
	{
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
			grdAllRecords1.RootTable.Columns[1].Visible = false;
			grdAllRecords1.RootTable.Columns[2].FormatString = "";
			grdAllRecords1.RootTable.Columns[4].FormatString = "";
			grdAllRecords1.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords1.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords1.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords1.RootTable.Columns[6].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords1.RootTable.Columns[6].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords1.RootTable.Columns[7].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords1.RootTable.Columns[7].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords1.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords1.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords1.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[10].HeaderAlignment = TextAlignment.Near;
			grdAllRecords1.RootTable.Columns[10].TextAlignment = TextAlignment.Near;
			grdAllRecords1.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[8].Width = 200;
			grdAllRecords1.RootTable.Columns[8].Caption = "FBR Invoice No";
			grdAllRecords1.RootTable.Columns[9].HeaderAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[9].TextAlignment = TextAlignment.Far;
			grdAllRecords1.RootTable.Columns[9].Width = 200;
			grdAllRecords1.RootTable.Columns[9].Caption = "FBR Response Code";
			grdAllRecords1.RootTable.Columns[9].Visible = chkFBRResponseCode.Checked;
			grdAllRecords1.RootTable.Columns[11].Width = 850;
			grdAllRecords1.RootTable.Columns[11].Visible = false;
			grdAllRecords1.RootTable.Columns[7].Caption = "Gross Sale";
			grdAllRecords1.RootTable.Columns[5].Caption = "Sales + Tax";
			grdAllRecords1.RootTable.Columns[7].Position = 5;
			grdAllRecords1.RootTable.Columns[5].Position = 7;
			grdAllRecords1.RootTable.Columns[12].Visible = false;
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"), "1", TextCompare: false) == 0)
			{
				grdAllRecords1.RootTable.Columns[0].Visible = false;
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

	public object ApplyGridFormat(string Condition = "")
	{
		try
		{
			if (grdAllRecords1.RootTable != null)
			{
				GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords1.RootTable.Columns[11], ConditionOperator.Contains, "Successfully");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Green;
				grdAllRecords1.RootTable.FormatConditions.Add(gridEXFormatCondition);
				gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords1.RootTable.Columns[11], ConditionOperator.Contains, "Error");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords1.RootTable.FormatConditions.Add(gridEXFormatCondition);
				gridEXFormatCondition = new GridEXFormatCondition(grdAllRecords1.RootTable.Columns[11], ConditionOperator.Contains, "Exception");
				gridEXFormatCondition.FormatStyle.ForeColor = Color.Red;
				grdAllRecords1.RootTable.FormatConditions.Add(gridEXFormatCondition);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	public void SetConfigurationBaseSetting()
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords1.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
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
			if (lstShopInfo.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstShopInfo.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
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
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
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

	private void frmFBRSalesSyncStatusReport_Load(object sender, EventArgs e)
	{
		try
		{
			ToolTip toolTip = new ToolTip();
			ToolTip toolTip2 = new ToolTip();
			toolTip2.SetToolTip(btnChangeStatus, "Click to Re-Consider Error Invoices");
			btnChangeStatus.Visible = false;
			btnChangeStatus.Text = "Re-Consider Error Invoices";
			if (Operators.CompareString(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("EnableFBRIntegration"), "f").ToString().ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				FBRIntegration = true;
			}
			else
			{
				FBRIntegration = false;
			}
			pos_id = GetPOSID();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
			}
			UiCtrlGridBar2.lblGridTitle.Font = new Font("Microsoft Sans Serif", 8.25f);
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
			}
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching")))
			{
				UiCtrlGridBar2.txtGridTitle.Text = "C-25 Customize FBR Sync Report";
				lblTitle.Text = "C-25 Customize FBR Sync Report";
			}
			else
			{
				UiCtrlGridBar2.txtGridTitle.Text = "C-25 FBR Sales Sync Status Report";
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

	public int GetPOSID()
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		try
		{
			object machineName = Environment.MachineName;
			string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select Isnull(POSID,0) from tblComputerList where computer_name = '", machineName), "' "));
			SqlCommand sqlCommand = new SqlCommand(cmdText, sqlConnection);
			return Conversions.ToInteger(sqlCommand.ExecuteScalar());
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			showResult();
			if (grdAllRecords1.RowCount == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				return;
			}
			TabFilterReport.SelectedIndex = 1;
			int num = Conversions.ToInteger(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f"));
			if (num == 1)
			{
				if (Conversions.ToBoolean(Operators.AndObject(rdNotSynced.Checked & (grdAllRecords1.RowCount > 0) & (pos_id != 0.0), Operators.CompareObjectEqual(cboPOS.SelectedValue, pos_id.ToString(), TextCompare: false))))
				{
					grdAllRecords1.RootTable.Columns[8].Visible = false;
				}
				else
				{
					grdAllRecords1.RootTable.Columns[8].Visible = true;
				}
			}
			else if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.AndObject(rdNotSynced.Checked & (grdAllRecords1.RowCount > 0) & (pos_id != 0.0), Operators.CompareObjectEqual(cboPOS.SelectedValue, pos_id.ToString(), TextCompare: false)), ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 2), ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 1), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)))
			{
				grdAllRecords1.RootTable.Columns[8].Visible = false;
			}
			if (!rdNotSynced.Checked)
			{
			}
			DataTable dataTable = (DataTable)grdAllRecords1.DataSource;
			DataRow[] array = dataTable.Select("FBRResponseCode='1' or FBRInvoiceNo='Not Available' ");
			if (array.Length <= 0)
			{
				btnChangeStatus.Visible = false;
			}
			if (num != 1 && ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1)))
			{
				btnChangeStatus.Visible = false;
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

	private void showResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			grdAllRecords1.DataSource = null;
			if (!IsValidate())
			{
				return;
			}
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching")))
			{
				stringBuilder.AppendLine("select s.shop_name as [Shop Name],s.shop_id as [shop_id],sal.posid as [FBR POS ID],sal.sale_date as [Sale Date],sal.sale_id as [Sale ID],sal.NT_amount as [Gross Sale],sal.vat as [Tax],sal.NT_amount-sal.vat as [Net Sales],FBRInvoiceNo as [FBRInvoiceNo],FBRResponseCode as [FBRResponseCode]");
				if (rdAll.Checked)
				{
					stringBuilder.AppendLine(",case when (FBRInvoiceNo is null ) then   case when (isnull(iswebsale,0)=0) then 'Not Synced' Else 'Not Synced (Online Sale)' End  else  'Synced' end as [Status] ");
				}
				else if (rdsynced.Checked)
				{
					stringBuilder.AppendLine(",'Synced' as [Status]");
				}
				else
				{
					stringBuilder.AppendLine(",case when (isnull(iswebsale,0)=0) then 'Not Synced' Else 'Not Synced (Online Sale)' End as [Status]");
				}
				stringBuilder.AppendLine(",'' as [SyncMessage]");
				stringBuilder.AppendLine(",FBRResponseCode from tblfbrsales sal inner join tbldefshops s on sal.shop_id=s.shop_id");
				stringBuilder.AppendLine("where sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
				if (rdAll.Checked)
				{
					stringBuilder.AppendLine(" and (sal.FBRInvoiceNo is not null or sal.FBRInvoiceNo is null) ");
				}
				else if (rdsynced.Checked)
				{
					stringBuilder.AppendLine(" and sal.FBRInvoiceNo is not null  and sal.FBRInvoiceNo<>'Not Available'");
				}
				else
				{
					stringBuilder.AppendLine(" and (sal.FBRInvoiceNo is null or sal.FBRInvoiceNo='Not Available')");
				}
				stringBuilder.AppendLine(" and sal.shop_id in(" + lstShopInfo.SelectedIDs + ")");
				if (Operators.CompareString(cboPOS.SelectedValue.ToString(), "----All-----", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("and sal.posid='" + cboPOS.SelectedValue.ToString() + "'");
				}
				DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
				grdAllRecords1.DataSource = dataTable;
			}
			else
			{
				stringBuilder.AppendLine("select s.shop_name as [Shop Name],s.shop_id as [shop_id],sal.posid as [FBR POS ID],sal.sale_date as [Sale Date],sal.sale_id as [Sale ID],sal.NT_amount as [Gross Sale],sal.vat as [Tax],sal.NT_amount-sal.vat as [Net Sales],FBRInvoiceNo as [FBRInvoiceNo],FBRResponseCode as [FBRResponseCode]");
				if (rdAll.Checked)
				{
					stringBuilder.AppendLine(",case when (FBRInvoiceNo is null ) then   case when (isnull(iswebsale,0)=0) then 'Not Synced' Else 'Not Synced (Online Sale)' End  when (FBRInvoiceNo = 'N/A' or FBRInvoiceNo ='Not Available' ) then   'N/A'  else    'Synced' end as [Status] ");
				}
				else if (rdsynced.Checked)
				{
					stringBuilder.AppendLine(",'Synced' as [Status]");
				}
				else
				{
					stringBuilder.AppendLine(",case when (FBRInvoiceNo = 'N/A' or FBRInvoiceNo ='Not Available') then 'N/A' when (isnull(iswebsale,0)=0) then 'Not Synced' Else 'Not Synced (Online Sale)' End as [Status]");
				}
				stringBuilder.AppendLine(",'' as [SyncMessage]");
				stringBuilder.AppendLine(",FBRResponseCode from tblsales sal inner join tbldefshops s on sal.shop_id=s.shop_id");
				stringBuilder.AppendLine("where sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
				if (rdAll.Checked)
				{
					stringBuilder.AppendLine(" and (sal.FBRInvoiceNo is not null or sal.FBRInvoiceNo is null) ");
				}
				else if (rdsynced.Checked)
				{
					stringBuilder.AppendLine(" and (sal.FBRInvoiceNo is not null and sal.FBRInvoiceNo<>'N/A' and sal.FBRInvoiceNo<>'Not Available')");
				}
				else
				{
					stringBuilder.AppendLine(" and (sal.FBRInvoiceNo is null or sal.FBRInvoiceNo = 'N/A' or sal.FBRInvoiceNo='Not Available')");
				}
				stringBuilder.AppendLine(" and sal.shop_id in(" + lstShopInfo.SelectedIDs + ")");
				if (Operators.CompareString(cboPOS.SelectedValue.ToString(), "----All-----", TextCompare: false) != 0)
				{
					stringBuilder.AppendLine("and sal.posid='" + cboPOS.SelectedValue.ToString() + "'");
				}
				DataTable dataTable2 = new DALReports().GetDataTable(stringBuilder.ToString());
				grdAllRecords1.DataSource = dataTable2;
			}
			grdAllRecords1.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.EndProgressBar();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grpShopInfo_Enter(object sender, EventArgs e)
	{
	}

	private void frmFBRSalesSyncStatusReport_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
		{
			Close();
		}
	}

	private void btnChangeStatus_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Are you sure to update the sync status of failed invoices?", MessageBoxDefaultButton.Button1);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DelayedFBRSynching")))
		{
			stringBuilder.AppendLine("update tblFBRSales set FBRResponseCode=NULL,FBRInvoiceNo=null where FBRResponseCode='1' or FBRInvoiceNo='Not Available'");
			stringBuilder.AppendLine("and sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
			stringBuilder.AppendLine(" and shopid in(" + lstShopInfo.SelectedIDs + ")");
			if (Operators.CompareString(cboPOS.SelectedValue.ToString(), "----All-----", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine("and POSID='" + cboPOS.SelectedValue.ToString() + "'");
			}
		}
		else
		{
			stringBuilder.AppendLine("update tblSales set FBRResponseCode=NULL,FBRInvoiceNo = NULL where FBRResponseCode='1' or FBRInvoiceNo='Not Available' ");
			stringBuilder.AppendLine("and sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd 00:00:00") + "' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd 23:59:59") + "'");
			stringBuilder.AppendLine(" and shop_id in(" + lstShopInfo.SelectedIDs + ")");
			if (Operators.CompareString(cboPOS.SelectedValue.ToString(), "----All-----", TextCompare: false) != 0)
			{
				stringBuilder.AppendLine("and POSID='" + cboPOS.SelectedValue.ToString() + "'");
			}
		}
		DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
		btnGenerateReport_Click(null, null);
	}

	private void chkFBRResponseCode_CheckedChanged(object sender, EventArgs e)
	{
		grdAllRecords1.RootTable.Columns[9].Visible = chkFBRResponseCode.Checked;
	}
}
