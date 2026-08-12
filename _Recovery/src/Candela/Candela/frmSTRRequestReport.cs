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
public class frmSTRRequestReport : Form, IReportsInterface, IGeneral
{
	public enum GridCells
	{
		STR_Request_No,
		CreationDate,
		CreatedBy,
		ProductItemID,
		ProductCode,
		ProductName,
		Size,
		Color,
		Qty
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

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("chkProductGroup")]
	private CheckBox _chkProductGroup;

	[AccessedThroughProperty("lstDispShopInfo")]
	private uiListControl _lstDispShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("TabPgResult")]
	private TabPage _TabPgResult;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("chkPrdDetail")]
	private CheckBox _chkPrdDetail;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("lstRcvShopInfo")]
	private uiListControl _lstRcvShopInfo;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbStrStatus")]
	private ComboBox _cmbStrStatus;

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

	internal virtual TabControl TabCategoryWiseSalesReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCategoryWiseSalesReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabCategoryWiseSalesReport_Selecting;
			if (_TabCategoryWiseSalesReport != null)
			{
				_TabCategoryWiseSalesReport.Selecting -= value2;
			}
			_TabCategoryWiseSalesReport = value;
			if (_TabCategoryWiseSalesReport != null)
			{
				_TabCategoryWiseSalesReport.Selecting += value2;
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
			_grpShopInfo = value;
		}
	}

	internal virtual CheckBox chkProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkProductGroup = value;
		}
	}

	internal virtual uiListControl lstDispShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDispShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDispShopInfo = value;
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

	internal virtual CheckBox chkPrdDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkPrdDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkPrdDetail_CheckedChanged;
			if (_chkPrdDetail != null)
			{
				_chkPrdDetail.CheckedChanged -= value2;
			}
			_chkPrdDetail = value;
			if (_chkPrdDetail != null)
			{
				_chkPrdDetail.CheckedChanged += value2;
			}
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

	internal virtual uiCtrlReportTemplate UiCtrlReportTemplate1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlReportTemplate1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlReportTemplate1 = value;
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

	internal virtual uiListControl lstRcvShopInfo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstRcvShopInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstRcvShopInfo = value;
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

	internal virtual ComboBox cmbStrStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbStrStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbStrStatus = value;
		}
	}

	[DebuggerNonUserCode]
	public frmSTRRequestReport()
	{
		base.Activated += frmStockTransferReportForShops_Activated;
		base.KeyDown += frmStockTransferReportForShops_KeyDown;
		base.Load += frmStockTransferReportForShops_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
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
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstRcvShopInfo = new Candela.uiListControl();
		this.chkProductGroup = new System.Windows.Forms.CheckBox();
		this.lstDispShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbStrStatus = new System.Windows.Forms.ComboBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.chkPrdDetail = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel1.SuspendLayout();
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.TabPgResult.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel2.SuspendLayout();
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
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1025, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 23;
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
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgResult);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(-3, 27);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		size = new System.Drawing.Size(1028, 529);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 21;
		this.TabPgCriteria.Controls.Add(this.btnGenerateReport);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox3);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 503);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(774, 471);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 29);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 5;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstRcvShopInfo);
		this.grpShopInfo.Controls.Add(this.chkProductGroup);
		this.grpShopInfo.Controls.Add(this.lstDispShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 459);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstRcvShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstRcvShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstRcvShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstRcvShopInfo.disableWhenChecked = false;
		this.lstRcvShopInfo.HeadingLabelName = null;
		this.lstRcvShopInfo.HeadingText = "Receive Shop Info";
		Candela.uiListControl obj = this.lstRcvShopInfo;
		location = new System.Drawing.Point(6, 221);
		obj.Location = location;
		this.lstRcvShopInfo.Name = "lstRcvShopInfo";
		this.lstRcvShopInfo.ShopOwnerID = null;
		this.lstRcvShopInfo.ShowAddNewButton = false;
		this.lstRcvShopInfo.ShowFilterButton = true;
		this.lstRcvShopInfo.ShowInverse = true;
		this.lstRcvShopInfo.ShowMagnifierButton = true;
		this.lstRcvShopInfo.ShowNoCheck = false;
		this.lstRcvShopInfo.ShowResetAllButton = true;
		this.lstRcvShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstRcvShopInfo;
		size = new System.Drawing.Size(225, 200);
		obj2.Size = size;
		this.lstRcvShopInfo.TabIndex = 11;
		this.lstRcvShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.chkProductGroup.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkProductGroup;
		location = new System.Drawing.Point(6, 431);
		checkBox.Location = location;
		this.chkProductGroup.Name = "chkProductGroup";
		System.Windows.Forms.CheckBox checkBox2 = this.chkProductGroup;
		size = new System.Drawing.Size(111, 17);
		checkBox2.Size = size;
		this.chkProductGroup.TabIndex = 10;
		this.chkProductGroup.Text = "Attribute Grouping";
		this.chkProductGroup.UseVisualStyleBackColor = true;
		this.lstDispShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDispShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDispShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstDispShopInfo.disableWhenChecked = false;
		this.lstDispShopInfo.HeadingLabelName = null;
		this.lstDispShopInfo.HeadingText = "Dispatch Shop Info";
		Candela.uiListControl obj3 = this.lstDispShopInfo;
		location = new System.Drawing.Point(6, 8);
		obj3.Location = location;
		this.lstDispShopInfo.Name = "lstDispShopInfo";
		this.lstDispShopInfo.ShopOwnerID = null;
		this.lstDispShopInfo.ShowAddNewButton = false;
		this.lstDispShopInfo.ShowFilterButton = true;
		this.lstDispShopInfo.ShowInverse = true;
		this.lstDispShopInfo.ShowMagnifierButton = true;
		this.lstDispShopInfo.ShowNoCheck = false;
		this.lstDispShopInfo.ShowResetAllButton = true;
		this.lstDispShopInfo.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstDispShopInfo;
		size = new System.Drawing.Size(225, 200);
		obj4.Size = size;
		this.lstDispShopInfo.TabIndex = 0;
		this.lstDispShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.cmbStrStatus);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(765, 64);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(275, 25);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(105, 13);
		label2.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "STR Request Status";
		this.cmbStrStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbStrStatus.FormattingEnabled = true;
		this.cmbStrStatus.Items.AddRange(new object[3] { "Open", "Close", "Both" });
		System.Windows.Forms.ComboBox comboBox = this.cmbStrStatus;
		location = new System.Drawing.Point(375, 22);
		comboBox.Location = location;
		this.cmbStrStatus.Name = "cmbStrStatus";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbStrStatus;
		size = new System.Drawing.Size(110, 21);
		comboBox2.Size = size;
		this.cmbStrStatus.TabIndex = 1;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(248, 43);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(124, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpToDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(105, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker4.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker5.Size = size;
		this.dtpFromDate.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFromDate;
		value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker6.Value = value;
		this.GroupBox1.Controls.Add(this.ctrlProductSelection);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		location = new System.Drawing.Point(5, 64);
		groupBox7.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(767, 436);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		Candela.uiCtrlReportCriteria obj5 = this.ctrlProductSelection;
		location = new System.Drawing.Point(6, 19);
		obj5.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		Candela.uiCtrlReportCriteria obj6 = this.ctrlProductSelection;
		size = new System.Drawing.Size(752, 344);
		obj6.Size = size;
		this.ctrlProductSelection.TabIndex = 0;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgResult.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgResult = this.TabPgResult;
		location = new System.Drawing.Point(4, 22);
		tabPgResult.Location = location;
		this.TabPgResult.Name = "TabPgResult";
		System.Windows.Forms.TabPage tabPgResult2 = this.TabPgResult;
		size = new System.Drawing.Size(1020, 503);
		tabPgResult2.Size = size;
		this.TabPgResult.TabIndex = 1;
		this.TabPgResult.Text = "Result";
		this.TabPgResult.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.GroupBox7);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(3, 3);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 529);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.chkPrdDetail);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox7;
		location = new System.Drawing.Point(8, 11);
		groupBox11.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox7;
		size = new System.Drawing.Size(216, 45);
		groupBox12.Size = size;
		this.GroupBox7.TabIndex = 10;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "View Options";
		this.chkPrdDetail.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkPrdDetail;
		location = new System.Drawing.Point(6, 17);
		checkBox3.Location = location;
		this.chkPrdDetail.Name = "chkPrdDetail";
		System.Windows.Forms.CheckBox checkBox4 = this.chkPrdDetail;
		size = new System.Drawing.Size(93, 17);
		checkBox4.Size = size;
		this.chkPrdDetail.TabIndex = 0;
		this.chkPrdDetail.Text = "Product Detail";
		this.chkPrdDetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><FormatStyles Collection=\"true\" ElementName=\"Style\"><Style0 ID=\"FS\"><ForeColor>Red</ForeColor><Key>FS</Key></Style0></FormatStyles></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 96);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 398);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 9;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 62);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = this.ctrlProductSelection;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(783, 29);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = this.lstDispShopInfo;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(237, 21);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 22;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(3, 0);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(480, 24);
		label6.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Text = "E-09 STR Request Report";
		this.Panel2.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 3);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1025, 24);
		panel5.Size = size;
		this.Panel2.TabIndex = 24;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "frmSTRRequestReport";
		this.Text = "E-09 STR Request Report";
		this.Panel1.ResumeLayout(false);
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.grpShopInfo.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.TabPgResult.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox7.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.TotalRow = InheritableBoolean.True;
				chkPrdDetail_CheckedChanged(null, null);
				grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[8].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[8].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[1].Width = 150;
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
				{
					grdAllRecords.RootTable.Groups.Clear();
					string[] array = ModUtlVariables.gstrSelectedAttribute.Split(',');
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 <= num4)
						{
							GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[array[num2].ToString()]);
							gridEXGroup.GroupPrefix = string.Empty;
							grdAllRecords.RootTable.Groups.Add(gridEXGroup);
							grdAllRecords.RootTable.Columns[array[num2].ToString()].HideWhenGrouped = InheritableBoolean.True;
							num2++;
							continue;
						}
						break;
					}
				}
				else
				{
					grdAllRecords.RootTable.Groups.Clear();
				}
				UiCtrlGridBar1.txtGridTitle.Text = "E-09 STR Request Report From: " + dtpFromDate.Value.ToString("dd-MMM-yyyy") + " To: " + dtpToDate.Value.ToString("dd-MMM-yyyy");
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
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
			lstDispShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstRcvShopInfo.WhichHelp = uiListControl.enumWhichHelpForm._ShopSearchHelp;
			lstDispShopInfo.ConfigureControl();
			lstRcvShopInfo.ConfigureControl();
			ModUtlGlobalFunctions.proEnableShops(lstDispShopInfo);
			ModUtlGlobalFunctions.proEnableShops(lstRcvShopInfo);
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
		if (chkProductGroup.Checked)
		{
			frmAttributeSelection frmAttributeSelection2 = new frmAttributeSelection();
			frmAttributeSelection2.ShowInTaskbar = false;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelection2, Name);
			frmAttributeSelection2.ShowDialog();
		}
		else
		{
			ModUtlVariables.gstrSelectedAttribute = "";
		}
		ModUtlGlobalFunctions.ShowProgressBar("", this);
		Cursor = Cursors.WaitCursor;
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			string text = string.Empty;
			DataTable dataTable = new DataTable();
			if (cmbStrStatus.SelectedIndex == 0)
			{
				text = "(tblSTRrequest.HO_STR_Status = 'False') AND ";
			}
			else if (cmbStrStatus.SelectedIndex == 1)
			{
				text = "(tblSTRrequest.HO_STR_Status = 'True') AND ";
			}
			stringBuilder.AppendLine("SELECT     tblSTRrequest.STR_NO as [STR Request No.], tblSTRrequest.STR_Date as [Creation Date], tbldefshops.shop_name as [Created By],  ");
			stringBuilder.AppendLine("tblSTRrequestDetail.Product_item_ID,   ");
			stringBuilder.AppendLine("CASE WHEN isassortmentenabled = 1 THEN Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE Product_number END AS [Product Code], ");
			stringBuilder.AppendLine("tblDefProducts.item_name AS [Product Name], tblDefSizes.field_name AS Size, tblDefCombinitions.field_name AS Color, SUM(ISNULL(tblSTRrequestDetail.Qty, 0)) AS Qty ");
			stringBuilder.AppendLine("FROM         tblSTRrequestDetail INNER JOIN ");
			stringBuilder.AppendLine("tblDefProducts INNER JOIN ");
			stringBuilder.AppendLine("tblProductItem ON tblDefProducts.product_id = tblProductItem.Product_ID ON tblSTRrequestDetail.Product_item_ID = tblProductItem.Product_Item_ID INNER JOIN ");
			stringBuilder.AppendLine("tblSTRrequest ON tblSTRrequestDetail.Str_ID = tblSTRrequest.STR_ID AND tblSTRrequestDetail.Str_Shop_ID = tblSTRrequest.Str_shop_ID INNER JOIN ");
			stringBuilder.AppendLine("tbldefshops on tblSTRrequest.Str_shop_id=tbldefshops.shop_id INNER JOIN");
			stringBuilder.AppendLine("tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN ");
			stringBuilder.AppendLine("tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id ");
			stringBuilder.AppendLine("WHERE     " + text + " (tblSTRrequest.STR_Date BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + " 00:00:00' AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + " 23:59:59') ");
			stringBuilder.AppendLine("AND (tblSTRrequest.Des_Shop_ID IN (" + lstRcvShopInfo.SelectedIDs + ")) AND (tblSTRrequest.src_Shop_ID IN (" + lstDispShopInfo.SelectedIDs + ")) AND " + ctrlProductSelection.WhereString);
			stringBuilder.AppendLine("GROUP BY tblDefProducts.Product_number, tblDefProducts.item_name, tblSTRrequestDetail.Product_item_ID, tblDefSizes.field_name, tblDefCombinitions.field_name, ");
			stringBuilder.AppendLine("tblDefLineItems.IsAssortmentEnabled, tblDefSizes.field_code, tblDefCombinitions.field_code, ");
			stringBuilder.AppendLine("tblSTRrequest.STR_NO, tblSTRrequest.STR_Date, tbldefshops.shop_name");
			stringBuilder.AppendLine("ORDER BY  tblSTRrequest.STR_NO, tbldefshops.shop_name, tblDefProducts.Product_number ");
			dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			if (dataTable.Rows.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				return;
			}
			Application.DoEvents();
			Application.DoEvents();
			if (chkProductGroup.Checked && Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
			{
				dataTable = ModUtlGlobalFunctions.MergeProductBasedAttribute(dataTable, "Product_Item_ID", ModUtlVariables.gstrSelectedAttribute);
			}
			Application.DoEvents();
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			TabCategoryWiseSalesReport.SelectTab(TabPgResult);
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
			Cursor = Cursors.Default;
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
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				return false;
			}
			if ((lstDispShopInfo.Visible && lstDispShopInfo.ListItem.SelectedItems.Count == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstDispShopInfo.ListItem.Focus();
				return false;
			}
			if ((lstRcvShopInfo.Visible && lstRcvShopInfo.ListItem.SelectedItems.Count == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				lstRcvShopInfo.ListItem.Focus();
				return false;
			}
			if (DateTime.Compare(dtpFromDate.Value, dtpToDate.Value) > 0)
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

	private void frmStockTransferReportForShops_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmStockTransferReportForShops_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.X))
		{
			if (btnExit.Enabled)
			{
				Close();
			}
		}
		else if (e.KeyCode == Keys.F2)
		{
			UiCtrlReportTemplate1.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
		}
	}

	private void frmStockTransferReportForShops_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ctrlProductSelection.ConfigureControl();
			UiCtrlGridBar1.lblGridTitle.Text = "Title";
			cmbStrStatus.SelectedIndex = 0;
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.Form = this;
			UiCtrlReportTemplate1.ShopList = lstDispShopInfo;
			UiCtrlReportTemplate1.StartDateTimePicker = dtpFromDate;
			UiCtrlReportTemplate1.EndDateTimePicker = dtpToDate;
			UiCtrlReportTemplate1.Control = ctrlProductSelection;
			UiCtrlReportTemplate1.ConfigureControl();
			if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Product_Detail").ToUpper(), "TRUE", TextCompare: false) == 0)
			{
				chkPrdDetail.Checked = true;
			}
			else
			{
				chkPrdDetail.Checked = false;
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

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		if (IsValidate())
		{
			GetAllRecords();
		}
	}

	private void TabCategoryWiseSalesReport_Selecting(object sender, TabControlCancelEventArgs e)
	{
		if (grdAllRecords.RowCount <= 0)
		{
			e.Cancel = true;
		}
	}

	private void chkPrdDetail_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RowCount > 0)
		{
			if (chkPrdDetail.Checked)
			{
				grdAllRecords.RootTable.Columns[6].Visible = true;
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[5].Visible = true;
			}
			else
			{
				grdAllRecords.RootTable.Columns[6].Visible = false;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[5].Visible = false;
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}
}
