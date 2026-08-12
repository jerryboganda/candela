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
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerFeedbackSummaryReport : Form, IGeneral
{
	private enum Enumgridsummarywise
	{
		ShopName,
		DateOfFeedback,
		Bad,
		Good,
		Excellent,
		TotalCustomer
	}

	private enum EnumgridDetailwise
	{
		DateOfFeedback,
		FeedbackTime,
		Bad,
		Good,
		Excellent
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

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("HeaderLabel")]
	private Label _HeaderLabel;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabPgFeedbackReport")]
	private TabPage _TabPgFeedbackReport;

	[AccessedThroughProperty("GridSummaryWise")]
	private GridEX _GridSummaryWise;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("Generate")]
	private Button _Generate;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("rdoSummaryFeedbackReport")]
	private RadioButton _rdoSummaryFeedbackReport;

	[AccessedThroughProperty("rdoDetailWiseFeedbackReport")]
	private RadioButton _rdoDetailWiseFeedbackReport;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("TabLineItemWiseSales")]
	private TabControl _TabLineItemWiseSales;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grpTimeRange")]
	private GroupBox _grpTimeRange;

	[AccessedThroughProperty("chkTimeRange")]
	private CheckBox _chkTimeRange;

	[AccessedThroughProperty("dtpfrom")]
	private DateTimePicker _dtpfrom;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtpto")]
	private DateTimePicker _dtpto;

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

	internal virtual Label HeaderLabel
	{
		[DebuggerNonUserCode]
		get
		{
			return _HeaderLabel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HeaderLabel = value;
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
			_btnGenerateReport = value;
		}
	}

	internal virtual TabPage TabPgFeedbackReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgFeedbackReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgFeedbackReport = value;
		}
	}

	internal virtual GridEX GridSummaryWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridSummaryWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridSummaryWise = value;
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

	internal virtual Button Generate
	{
		[DebuggerNonUserCode]
		get
		{
			return _Generate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Generate_Click;
			if (_Generate != null)
			{
				_Generate.Click -= value2;
			}
			_Generate = value;
			if (_Generate != null)
			{
				_Generate.Click += value2;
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
			uiListControl.SelectionChange obj = lstShopInfo_SelectedIndexChaned;
			uiListControl.SelectionChange obj2 = lstShopInfo_SelectedIndexChaned;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
				_lstShopInfo.SelectedIndexChaned -= obj2;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
				_lstShopInfo.SelectedIndexChaned += obj2;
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

	internal virtual RadioButton rdoSummaryFeedbackReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoSummaryFeedbackReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDetailWiseFeedbackReport_Click;
			if (_rdoSummaryFeedbackReport != null)
			{
				_rdoSummaryFeedbackReport.Click -= value2;
			}
			_rdoSummaryFeedbackReport = value;
			if (_rdoSummaryFeedbackReport != null)
			{
				_rdoSummaryFeedbackReport.Click += value2;
			}
		}
	}

	internal virtual RadioButton rdoDetailWiseFeedbackReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDetailWiseFeedbackReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdoDetailWiseFeedbackReport_Click;
			if (_rdoDetailWiseFeedbackReport != null)
			{
				_rdoDetailWiseFeedbackReport.Click -= value2;
			}
			_rdoDetailWiseFeedbackReport = value;
			if (_rdoDetailWiseFeedbackReport != null)
			{
				_rdoDetailWiseFeedbackReport.Click += value2;
			}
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

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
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

	internal virtual TabControl TabLineItemWiseSales
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabLineItemWiseSales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabLineItemWiseSales = value;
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

	internal virtual GroupBox grpTimeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpTimeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpTimeRange = value;
		}
	}

	internal virtual CheckBox chkTimeRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkTimeRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkTimeRange_Click;
			if (_chkTimeRange != null)
			{
				_chkTimeRange.Click -= value2;
			}
			_chkTimeRange = value;
			if (_chkTimeRange != null)
			{
				_chkTimeRange.Click += value2;
			}
		}
	}

	internal virtual DateTimePicker dtpfrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpfrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpfrom = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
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

	internal virtual DateTimePicker dtpto
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpto = value;
		}
	}

	[DebuggerNonUserCode]
	public frmCustomerFeedbackSummaryReport()
	{
		base.KeyDown += frmCustomerFeedbackSummaryReport_KeyDown;
		base.Load += frmCustomerFeedbackSummaryReport_Load;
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
		this.Panel2 = new System.Windows.Forms.Panel();
		this.HeaderLabel = new System.Windows.Forms.Label();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabPgFeedbackReport = new System.Windows.Forms.TabPage();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GridSummaryWise = new Janus.Windows.GridEX.GridEX();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.Generate = new System.Windows.Forms.Button();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grpTimeRange = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtpto = new System.Windows.Forms.DateTimePicker();
		this.dtpfrom = new System.Windows.Forms.DateTimePicker();
		this.chkTimeRange = new System.Windows.Forms.CheckBox();
		this.rdoSummaryFeedbackReport = new System.Windows.Forms.RadioButton();
		this.rdoDetailWiseFeedbackReport = new System.Windows.Forms.RadioButton();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.TabLineItemWiseSales = new System.Windows.Forms.TabControl();
		this.DateTimePicker1 = new System.Windows.Forms.DateTimePicker();
		this.Panel1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.TabPgFeedbackReport.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridSummaryWise).BeginInit();
		this.TabPgCriteria.SuspendLayout();
		this.grpShopInfo.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.grpTimeRange.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.TabLineItemWiseSales.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(1, 555);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 14;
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
		this.Panel2.Controls.Add(this.HeaderLabel);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 4);
		panel4.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel5 = this.Panel2;
		size = new System.Drawing.Size(1027, 31);
		panel5.Size = size;
		this.Panel2.TabIndex = 15;
		this.HeaderLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.HeaderLabel.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label headerLabel = this.HeaderLabel;
		location = new System.Drawing.Point(0, 3);
		headerLabel.Location = location;
		this.HeaderLabel.Name = "HeaderLabel";
		System.Windows.Forms.Label headerLabel2 = this.HeaderLabel;
		size = new System.Drawing.Size(558, 24);
		headerLabel2.Size = size;
		this.HeaderLabel.TabIndex = 9;
		this.HeaderLabel.Text = "J-15 Customer Feedback Report";
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(789, 455);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 16;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabPgFeedbackReport.Controls.Add(this.UiCtrlGridBar1);
		this.TabPgFeedbackReport.Controls.Add(this.GridSummaryWise);
		System.Windows.Forms.TabPage tabPgFeedbackReport = this.TabPgFeedbackReport;
		location = new System.Drawing.Point(4, 22);
		tabPgFeedbackReport.Location = location;
		this.TabPgFeedbackReport.Name = "TabPgFeedbackReport";
		System.Windows.Forms.TabPage tabPgFeedbackReport2 = this.TabPgFeedbackReport;
		size = new System.Drawing.Size(1020, 488);
		tabPgFeedbackReport2.Size = size;
		this.TabPgFeedbackReport.TabIndex = 3;
		this.TabPgFeedbackReport.Text = "Result";
		this.TabPgFeedbackReport.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 6);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.GridSummaryWise;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1006, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 4;
		this.UiCtrlGridBar1.TabStop = false;
		this.GridSummaryWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.GridSummaryWise.GroupTotals = Janus.Windows.GridEX.GroupTotals.Always;
		Janus.Windows.GridEX.GridEX gridSummaryWise = this.GridSummaryWise;
		location = new System.Drawing.Point(5, 37);
		gridSummaryWise.Location = location;
		this.GridSummaryWise.Name = "GridSummaryWise";
		this.GridSummaryWise.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridSummaryWise2 = this.GridSummaryWise;
		size = new System.Drawing.Size(1010, 448);
		gridSummaryWise2.Size = size;
		this.GridSummaryWise.TabIndex = 3;
		this.GridSummaryWise.Tag = "NotSearchScreen";
		this.GridSummaryWise.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.TabPgCriteria.Controls.Add(this.Generate);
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
		size = new System.Drawing.Size(1020, 488);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button generate = this.Generate;
		location = new System.Drawing.Point(778, 445);
		generate.Location = location;
		this.Generate.Name = "Generate";
		System.Windows.Forms.Button generate2 = this.Generate;
		size = new System.Drawing.Size(235, 39);
		generate2.Size = size;
		this.Generate.TabIndex = 5;
		this.Generate.Text = "Generate Report >>>>>>";
		this.Generate.UseVisualStyleBackColor = true;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		System.Windows.Forms.GroupBox groupBox = this.grpShopInfo;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox2 = this.grpShopInfo;
		size = new System.Drawing.Size(237, 436);
		groupBox2.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(6, 9);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = false;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(225, 400);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 0;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.grpTimeRange);
		this.GroupBox3.Controls.Add(this.rdoSummaryFeedbackReport);
		this.GroupBox3.Controls.Add(this.rdoDetailWiseFeedbackReport);
		this.GroupBox3.Controls.Add(this.GroupBox4);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(1008, 480);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		this.grpTimeRange.BackColor = System.Drawing.SystemColors.Control;
		this.grpTimeRange.Controls.Add(this.Label2);
		this.grpTimeRange.Controls.Add(this.dtpto);
		this.grpTimeRange.Controls.Add(this.dtpfrom);
		this.grpTimeRange.Controls.Add(this.chkTimeRange);
		this.grpTimeRange.Enabled = false;
		System.Windows.Forms.GroupBox groupBox5 = this.grpTimeRange;
		location = new System.Drawing.Point(9, 87);
		groupBox5.Location = location;
		this.grpTimeRange.Name = "grpTimeRange";
		System.Windows.Forms.GroupBox groupBox6 = this.grpTimeRange;
		size = new System.Drawing.Size(406, 43);
		groupBox6.Size = size;
		this.grpTimeRange.TabIndex = 7;
		this.grpTimeRange.TabStop = false;
		this.grpTimeRange.Text = "Time Range";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(116, 16);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label2.TabIndex = 15;
		this.Label2.Text = "_";
		this.dtpto.CustomFormat = "hh:mm tt";
		this.dtpto.Enabled = false;
		this.dtpto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpto;
		location = new System.Drawing.Point(133, 17);
		dateTimePicker.Location = location;
		this.dtpto.Name = "dtpto";
		this.dtpto.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpto;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker2.Size = size;
		this.dtpto.TabIndex = 14;
		this.dtpfrom.CustomFormat = "hh:mm tt";
		this.dtpfrom.Enabled = false;
		this.dtpfrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpfrom;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpfrom.Name = "dtpfrom";
		this.dtpfrom.ShowUpDown = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpfrom;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker4.Size = size;
		this.dtpfrom.TabIndex = 13;
		System.Windows.Forms.CheckBox checkBox = this.chkTimeRange;
		location = new System.Drawing.Point(73, -2);
		checkBox.Location = location;
		this.chkTimeRange.Name = "chkTimeRange";
		System.Windows.Forms.CheckBox checkBox2 = this.chkTimeRange;
		size = new System.Drawing.Size(19, 18);
		checkBox2.Size = size;
		this.chkTimeRange.TabIndex = 3;
		this.chkTimeRange.UseVisualStyleBackColor = true;
		this.rdoSummaryFeedbackReport.AutoSize = true;
		this.rdoSummaryFeedbackReport.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoSummaryFeedbackReport;
		location = new System.Drawing.Point(459, 25);
		radioButton.Location = location;
		this.rdoSummaryFeedbackReport.Name = "rdoSummaryFeedbackReport";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoSummaryFeedbackReport;
		size = new System.Drawing.Size(103, 17);
		radioButton2.Size = size;
		this.rdoSummaryFeedbackReport.TabIndex = 3;
		this.rdoSummaryFeedbackReport.TabStop = true;
		this.rdoSummaryFeedbackReport.Text = "Summary Report";
		this.rdoSummaryFeedbackReport.UseVisualStyleBackColor = true;
		this.rdoDetailWiseFeedbackReport.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoDetailWiseFeedbackReport;
		location = new System.Drawing.Point(459, 48);
		radioButton3.Location = location;
		this.rdoDetailWiseFeedbackReport.Name = "rdoDetailWiseFeedbackReport";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoDetailWiseFeedbackReport;
		size = new System.Drawing.Size(87, 17);
		radioButton4.Size = size;
		this.rdoDetailWiseFeedbackReport.TabIndex = 2;
		this.rdoDetailWiseFeedbackReport.Text = "Detail Report";
		this.rdoDetailWiseFeedbackReport.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.CheckBox1);
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(9, 9);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(406, 43);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 0;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.CheckBox1.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.CheckBox1;
		location = new System.Drawing.Point(187, 55);
		checkBox3.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox4 = this.CheckBox1;
		size = new System.Drawing.Size(81, 17);
		checkBox4.Size = size;
		this.CheckBox1.TabIndex = 3;
		this.CheckBox1.Text = "CheckBox1";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpToDate;
		location = new System.Drawing.Point(133, 17);
		dateTimePicker5.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpToDate;
		size = new System.Drawing.Size(103, 20);
		dateTimePicker6.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(117, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker7 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker7.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker8 = this.dtpFromDate;
		size = new System.Drawing.Size(105, 20);
		dateTimePicker8.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.TabLineItemWiseSales.Controls.Add(this.TabPgCriteria);
		this.TabLineItemWiseSales.Controls.Add(this.TabPgFeedbackReport);
		System.Windows.Forms.TabControl tabLineItemWiseSales = this.TabLineItemWiseSales;
		location = new System.Drawing.Point(-1, 41);
		tabLineItemWiseSales.Location = location;
		System.Windows.Forms.TabControl tabLineItemWiseSales2 = this.TabLineItemWiseSales;
		margin = new System.Windows.Forms.Padding(0);
		tabLineItemWiseSales2.Margin = margin;
		this.TabLineItemWiseSales.Name = "TabLineItemWiseSales";
		System.Windows.Forms.TabControl tabLineItemWiseSales3 = this.TabLineItemWiseSales;
		location = new System.Drawing.Point(0, 0);
		tabLineItemWiseSales3.Padding = location;
		this.TabLineItemWiseSales.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabLineItemWiseSales4 = this.TabLineItemWiseSales;
		size = new System.Drawing.Size(1028, 514);
		tabLineItemWiseSales4.Size = size;
		this.TabLineItemWiseSales.TabIndex = 17;
		System.Windows.Forms.DateTimePicker dateTimePicker9 = this.DateTimePicker1;
		location = new System.Drawing.Point(0, 0);
		dateTimePicker9.Location = location;
		this.DateTimePicker1.Name = "DateTimePicker1";
		System.Windows.Forms.DateTimePicker dateTimePicker10 = this.DateTimePicker1;
		size = new System.Drawing.Size(200, 20);
		dateTimePicker10.Size = size;
		this.DateTimePicker1.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1026, 607);
		this.ClientSize = size;
		this.Controls.Add(this.TabLineItemWiseSales);
		this.Controls.Add(this.btnGenerateReport);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmCustomerFeedbackSummaryReport";
		this.Text = "J-15 Customer Feedback Report";
		this.Panel1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.TabPgFeedbackReport.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GridSummaryWise).EndInit();
		this.TabPgCriteria.ResumeLayout(false);
		this.grpShopInfo.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.grpTimeRange.ResumeLayout(false);
		this.grpTimeRange.PerformLayout();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.TabLineItemWiseSales.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		if (Operators.CompareString(Condition, "DetailReport", TextCompare: false) == 0)
		{
			GridSummaryWise.RootTable.Columns[1].Caption = "Time";
			GridSummaryWise.RootTable.Columns[0].Caption = "Date";
			GridSummaryWise.RootTable.Columns[0].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[2].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[3].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[4].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[1].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[0].TextAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
			GridSummaryWise.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			GridSummaryWise.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			GridSummaryWise.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			GridSummaryWise.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			GridSummaryWise.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			GridSummaryWise.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[1].FormatString = "HH:mm tt";
			GridSummaryWise.RootTable.Groups.Clear();
			GridEXGroup gridEXGroup = new GridEXGroup(GridSummaryWise.RootTable.Columns[0]);
			gridEXGroup.GroupPrefix = string.Empty;
			GridSummaryWise.RootTable.Groups.Add(gridEXGroup);
			GridSummaryWise.RootTable.Columns[0].HideWhenGrouped = InheritableBoolean.True;
		}
		else
		{
			GridSummaryWise.RootTable.Columns[0].Visible = true;
			GridSummaryWise.RootTable.Columns[1].Caption = "Date";
			GridSummaryWise.RootTable.Columns[1].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[2].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[3].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[4].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[0].EditType = EditType.NoEdit;
			GridSummaryWise.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[0].HeaderAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
			GridSummaryWise.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			GridSummaryWise.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			GridSummaryWise.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
			GridSummaryWise.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
			GridSummaryWise.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
			GridSummaryWise.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
			GridSummaryWise.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			GridSummaryWise.RootTable.Groups.Clear();
			GridEXGroup gridEXGroup2 = new GridEXGroup(GridSummaryWise.RootTable.Columns[0]);
			gridEXGroup2.GroupPrefix = string.Empty;
			GridSummaryWise.RootTable.Groups.Add(gridEXGroup2);
			GridSummaryWise.RootTable.Columns[0].HideWhenGrouped = InheritableBoolean.True;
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
			GridSummaryWise.Enabled = true;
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
			lstShopInfo.ConfigureControl();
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

	private void chkTimeRange_Click(object sender, EventArgs e)
	{
		try
		{
			if (chkTimeRange.Checked)
			{
				dtpfrom.Enabled = true;
				dtpto.Enabled = true;
			}
			else
			{
				dtpfrom.Enabled = false;
				dtpto.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void rdoDetailWiseFeedbackReport_Click(object sender, EventArgs e)
	{
		try
		{
			RadioButton radioButton = (RadioButton)sender;
			chkTimeRange.Checked = false;
			if (Operators.CompareString(radioButton.Name, rdoDetailWiseFeedbackReport.Name, TextCompare: false) == 0)
			{
				grpTimeRange.Enabled = true;
				lstShopInfo.ShowSelectall = false;
				lstShopInfo.ShowFilterButton = false;
				dtpfrom.Enabled = false;
				dtpto.Enabled = false;
				lstShopInfo.ShowInverse = false;
				lstShopInfo.ConfigureControl();
			}
			else if (Operators.CompareString(radioButton.Name, rdoSummaryFeedbackReport.Name, TextCompare: false) == 0)
			{
				grpTimeRange.Enabled = false;
				lstShopInfo.ShowSelectall = true;
				lstShopInfo.ShowFilterButton = true;
				lstShopInfo.ShowInverse = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, EventArgs e)
	{
		if (rdoDetailWiseFeedbackReport.Checked && lstShopInfo.SelectedIDs.ToString().Split(',').Length > 1)
		{
			lstShopInfo.DeSelect();
		}
	}

	private void Generate_Click(object sender, EventArgs e)
	{
		try
		{
			if (rdoDetailWiseFeedbackReport.Checked)
			{
				GenerateReport("DetailReport");
			}
			else if (rdoSummaryFeedbackReport.Checked)
			{
				GenerateReport("SummaryReport");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void GenerateReport(string Condition = "")
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!IsValidate())
			{
				return;
			}
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Application.DoEvents();
			if (Operators.CompareString(Condition, "DetailReport", TextCompare: false) == 0)
			{
				stringBuilder.AppendLine("  select feedbackDate,feedbackTime,isnull(Bad,0) as Bad,isnull(good,0) as Good,isnull(Excellent,0) as Excellent  from (");
				stringBuilder.AppendLine("  select count(feedback_id) totalCount, Feedback_value, CONVERT(VARCHAR(10), cf.EnteredDate ,105) as feedbackDate   ");
				stringBuilder.AppendLine("    ,  LTRIM(RIGHT(CONVERT(VARCHAR(20),cf.EnteredDate, 100), 7)) as feedbackTime         ");
				stringBuilder.AppendLine("                        from tblDefCustomerFeedback cf         ");
				stringBuilder.AppendLine("  where cf.shop_id in(" + lstShopInfo.SelectedIDs + ") ");
				if (chkTimeRange.Checked)
				{
					stringBuilder.AppendLine("  and DATEADD(D, 0, DATEDIFF(D, 0, cf.EnteredDate )) between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'  ");
					stringBuilder.AppendLine("  and dateadd(day, -DATEDIFF(day,0,cf.EnteredDate ),cf.EnteredDate ) between '" + dtpfrom.Value.ToString("hh:mm:00 tt") + "' AND '" + dtpto.Value.ToString("hh:mm:59 tt") + "'  ");
				}
				else
				{
					stringBuilder.AppendLine(" and  cf.EnteredDate between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 12:00:00 AM' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 11:59:59 PM'  ");
				}
				stringBuilder.AppendLine("  group by            EnteredDate  ,Feedback_value       ");
				stringBuilder.AppendLine(" ) src  pivot(  sum(totalCount)  ");
				stringBuilder.AppendLine(" for Feedback_value in ([Bad], [Good], [Excellent]) ) piv ");
			}
			else
			{
				stringBuilder.AppendLine("  select ShopName,DateOfFeedback,isnull(Bad,0) as Bad,isnull(good,0) as Good,isnull(Excellent,0) as Excellent from (");
				stringBuilder.AppendLine(" select t.ShopName, count(t.feedback_id) as totalcount, t.feedbackDate as DateOfFeedback, t.Feedback_value  from  (  ");
				stringBuilder.AppendLine("    select feedback_id, Feedback_value,s.shop_name as ShopName,  CONVERT(VARCHAR(10), cf.EnteredDate ,105) as feedbackDate          ");
				stringBuilder.AppendLine("   from tblDefCustomerFeedback cf inner join tblDefShops s on cf.Shop_ID = s.shop_id          ");
				stringBuilder.AppendLine("  where s.shop_id in(" + lstShopInfo.SelectedIDs + ") and     DATEADD(D, 0, DATEDIFF(D, 0, cf.EnteredDate)) between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' And '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "'               ");
				stringBuilder.AppendLine(" ) as t group by t.feedbackDate,  t.Feedback_value, t.ShopName         ");
				stringBuilder.AppendLine(" ) src  pivot(  sum(totalcount)  ");
				stringBuilder.AppendLine(" for Feedback_value in ([Bad], [Good], [Excellent]) ) piv ");
			}
			Application.DoEvents();
			DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder.ToString());
			GridSummaryWise.DataSource = null;
			Application.DoEvents();
			GridSummaryWise.DataSource = dataTable;
			GridSummaryWise.RetrieveStructure();
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					TabLineItemWiseSales.SelectTab(TabPgFeedbackReport);
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					ApplyGridSettings(Condition);
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgrecordnofoundvalidatin"));
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void frmCustomerFeedbackSummaryReport_KeyDown(object sender, KeyEventArgs e)
	{
		if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
		{
			Close();
		}
	}

	private void frmCustomerFeedbackSummaryReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			if (!ModUtlGlobalFunctions.ApplyDataViewLimitation(dtpFromDate, 30))
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().AddMonths(-1);
			}
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			dtpfrom.Value = CBOCollectionDAL.GetServerDateTime().AddHours(-1.0);
			dtpto.Value = CBOCollectionDAL.GetServerDateTime();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlGridBar1.lblGridTitle.Font = new Font(UiCtrlGridBar1.lblGridTitle.Font.FontFamily, UiCtrlGridBar1.lblGridTitle.Font.Size, FontStyle.Regular);
			UiCtrlGridBar1.lblGridTitle.Text = "Title";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
			if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				return false;
			}
			if (DateTime.Compare(dtpfrom.Value, dtpto.Value) >= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpfrom.Focus();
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
	}
}
