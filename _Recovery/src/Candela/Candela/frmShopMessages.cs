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
public class frmShopMessages : Form, IGeneral
{
	private enum EnumGrid
	{
		Message_ID,
		Message_From_ID,
		Message_To_ID,
		Message_Date,
		Message_Conent,
		Message_From,
		Message_To,
		Message_Status
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCategoryWiseSalesReport")]
	private TabControl _TabCategoryWiseSalesReport;

	[AccessedThroughProperty("TabPgCriteria")]
	private TabPage _TabPgCriteria;

	[AccessedThroughProperty("grpShopInfo")]
	private GroupBox _grpShopInfo;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("uiPanelStatus")]
	private GroupBox _uiPanelStatus;

	[AccessedThroughProperty("optAll")]
	private RadioButton _optAll;

	[AccessedThroughProperty("optUnRead")]
	private RadioButton _optUnRead;

	[AccessedThroughProperty("optRead")]
	private RadioButton _optRead;

	[AccessedThroughProperty("uiPanelDateRange")]
	private GroupBox _uiPanelDateRange;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("txtMessage")]
	private TextBox _txtMessage;

	[AccessedThroughProperty("grdResult")]
	private GroupBox _grdResult;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("uigrdMessages")]
	private GridEX _uigrdMessages;

	[AccessedThroughProperty("lblMessage")]
	private Label _lblMessage;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("uictrlButtonPanels")]
	private Panel _uictrlButtonPanels;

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

	[AccessedThroughProperty("lblWordCounter")]
	private Label _lblWordCounter;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	private NameValueCollection mobjControlList;

	private ShopMessage mobjModel;

	private string strShops;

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
			_TabCategoryWiseSalesReport = value;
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
			_grpShopInfo = value;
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

	internal virtual GroupBox uiPanelStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiPanelStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiPanelStatus = value;
		}
	}

	internal virtual RadioButton optAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optAll = value;
		}
	}

	internal virtual RadioButton optUnRead
	{
		[DebuggerNonUserCode]
		get
		{
			return _optUnRead;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optUnRead = value;
		}
	}

	internal virtual RadioButton optRead
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRead;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optRead = value;
		}
	}

	internal virtual GroupBox uiPanelDateRange
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiPanelDateRange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiPanelDateRange = value;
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

	internal virtual TextBox txtMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtMessage_KeyPress;
			if (_txtMessage != null)
			{
				_txtMessage.KeyPress -= value2;
			}
			_txtMessage = value;
			if (_txtMessage != null)
			{
				_txtMessage.KeyPress += value2;
			}
		}
	}

	internal virtual GroupBox grdResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdResult = value;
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

	internal virtual GridEX uigrdMessages
	{
		[DebuggerNonUserCode]
		get
		{
			return _uigrdMessages;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = uigrdMessages_DoubleClick;
			EventHandler value3 = uigrdMessages_SelectionChanged;
			RowLoadEventHandler value4 = uigrdMessages_FormattingRow;
			if (_uigrdMessages != null)
			{
				_uigrdMessages.DoubleClick -= value2;
				_uigrdMessages.SelectionChanged -= value3;
				_uigrdMessages.FormattingRow -= value4;
			}
			_uigrdMessages = value;
			if (_uigrdMessages != null)
			{
				_uigrdMessages.DoubleClick += value2;
				_uigrdMessages.SelectionChanged += value3;
				_uigrdMessages.FormattingRow += value4;
			}
		}
	}

	internal virtual Label lblMessage
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblMessage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblMessage = value;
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

	internal virtual Panel uictrlButtonPanels
	{
		[DebuggerNonUserCode]
		get
		{
			return _uictrlButtonPanels;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uictrlButtonPanels = value;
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

	internal virtual Label lblWordCounter
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblWordCounter;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblWordCounter = value;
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
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned -= obj;
			}
			_lstShopInfo = value;
			if (_lstShopInfo != null)
			{
				_lstShopInfo.SelectedIndexChaned += obj;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmShopMessages()
	{
		base.Resize += frmShopMessages_Resize;
		base.KeyDown += frmDefArea_KeyDown;
		base.Activated += frmShopMessages_Activated;
		base.FormClosing += frmShopMessages_FormClosing;
		base.Load += frmShopMessages_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmShopMessages));
		this.TabCategoryWiseSalesReport = new System.Windows.Forms.TabControl();
		this.TabPgCriteria = new System.Windows.Forms.TabPage();
		this.grdResult = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.uigrdMessages = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grpShopInfo = new System.Windows.Forms.GroupBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.uiPanelDateRange = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.uiPanelStatus = new System.Windows.Forms.GroupBox();
		this.optAll = new System.Windows.Forms.RadioButton();
		this.optUnRead = new System.Windows.Forms.RadioButton();
		this.optRead = new System.Windows.Forms.RadioButton();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblMessage = new System.Windows.Forms.Label();
		this.lblWordCounter = new System.Windows.Forms.Label();
		this.txtMessage = new System.Windows.Forms.TextBox();
		this.uictrlButtonPanels = new System.Windows.Forms.Panel();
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
		this.TabCategoryWiseSalesReport.SuspendLayout();
		this.TabPgCriteria.SuspendLayout();
		this.grdResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.uigrdMessages).BeginInit();
		this.grpShopInfo.SuspendLayout();
		this.uiPanelDateRange.SuspendLayout();
		this.uiPanelStatus.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.uictrlButtonPanels.SuspendLayout();
		this.SuspendLayout();
		this.TabCategoryWiseSalesReport.Controls.Add(this.TabPgCriteria);
		this.TabCategoryWiseSalesReport.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport = this.TabCategoryWiseSalesReport;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport.Location = location;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport2 = this.TabCategoryWiseSalesReport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCategoryWiseSalesReport2.Margin = margin;
		this.TabCategoryWiseSalesReport.Name = "TabCategoryWiseSalesReport";
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport3 = this.TabCategoryWiseSalesReport;
		location = new System.Drawing.Point(0, 0);
		tabCategoryWiseSalesReport3.Padding = location;
		this.TabCategoryWiseSalesReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCategoryWiseSalesReport4 = this.TabCategoryWiseSalesReport;
		System.Drawing.Size size = new System.Drawing.Size(1028, 549);
		tabCategoryWiseSalesReport4.Size = size;
		this.TabCategoryWiseSalesReport.TabIndex = 12;
		this.TabPgCriteria.Controls.Add(this.grdResult);
		this.TabPgCriteria.Controls.Add(this.grpShopInfo);
		this.TabPgCriteria.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCriteria = this.TabPgCriteria;
		location = new System.Drawing.Point(4, 23);
		tabPgCriteria.Location = location;
		System.Windows.Forms.TabPage tabPgCriteria2 = this.TabPgCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCriteria2.Margin = margin;
		this.TabPgCriteria.Name = "TabPgCriteria";
		System.Windows.Forms.TabPage tabPgCriteria3 = this.TabPgCriteria;
		size = new System.Drawing.Size(1020, 522);
		tabPgCriteria3.Size = size;
		this.TabPgCriteria.TabIndex = 0;
		this.TabPgCriteria.Text = "Criteria";
		this.TabPgCriteria.UseVisualStyleBackColor = true;
		this.grdResult.Controls.Add(this.Label2);
		this.grdResult.Controls.Add(this.uigrdMessages);
		this.grdResult.Controls.Add(this.UiCtrlGridBar2);
		this.grdResult.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.grdResult;
		location = new System.Drawing.Point(7, 252);
		groupBox.Location = location;
		this.grdResult.Name = "grdResult";
		System.Windows.Forms.GroupBox groupBox2 = this.grdResult;
		size = new System.Drawing.Size(699, 265);
		groupBox2.Size = size;
		this.grdResult.TabIndex = 6;
		this.grdResult.TabStop = false;
		this.grdResult.Text = "Result";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(6, 236);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(426, 14);
		label2.Size = size;
		this.Label2.TabIndex = 17;
		this.Label2.Text = "Double click on message to change the status (Read to Unread)";
		this.uigrdMessages.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("uigrdMessages_DesignTimeLayout.LayoutString");
		this.uigrdMessages.DesignTimeLayout = gridEXLayout;
		this.uigrdMessages.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.uigrdMessages.EmptyRows = true;
		this.uigrdMessages.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.uigrdMessages.GroupByBoxVisible = false;
		this.uigrdMessages.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.uigrdMessages;
		location = new System.Drawing.Point(2, 51);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.uigrdMessages;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX2.Margin = margin;
		this.uigrdMessages.Name = "uigrdMessages";
		this.uigrdMessages.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.uigrdMessages;
		size = new System.Drawing.Size(683, 182);
		gridEX3.Size = size;
		this.uigrdMessages.TabIndex = 7;
		this.uigrdMessages.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.uigrdMessages.Tag = "NotSearchScreen";
		this.uigrdMessages.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 20);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.uigrdMessages;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(681, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 6;
		this.UiCtrlGridBar2.TabStop = false;
		this.grpShopInfo.BackColor = System.Drawing.SystemColors.Control;
		this.grpShopInfo.Controls.Add(this.lstShopInfo);
		this.grpShopInfo.Controls.Add(this.btnGenerateReport);
		this.grpShopInfo.Controls.Add(this.uiPanelDateRange);
		this.grpShopInfo.Controls.Add(this.uiPanelStatus);
		System.Windows.Forms.GroupBox groupBox3 = this.grpShopInfo;
		location = new System.Drawing.Point(713, 3);
		groupBox3.Location = location;
		System.Windows.Forms.GroupBox groupBox4 = this.grpShopInfo;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox4.Margin = margin;
		this.grpShopInfo.Name = "grpShopInfo";
		System.Windows.Forms.GroupBox groupBox5 = this.grpShopInfo;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox5.Padding = margin;
		System.Windows.Forms.GroupBox groupBox6 = this.grpShopInfo;
		size = new System.Drawing.Size(297, 514);
		groupBox6.Size = size;
		this.grpShopInfo.TabIndex = 1;
		this.grpShopInfo.TabStop = false;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(8, 21);
		obj.Location = location;
		Candela.uiListControl obj2 = this.lstShopInfo;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		obj2.Margin = margin;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.OnlyActiveShops = true;
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = false;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj3 = this.lstShopInfo;
		size = new System.Drawing.Size(281, 212);
		obj3.Size = size;
		this.lstShopInfo.TabIndex = 15;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(153, 355);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		button2.Margin = margin;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button3 = this.btnGenerateReport;
		size = new System.Drawing.Size(130, 25);
		button3.Size = size;
		this.btnGenerateReport.TabIndex = 14;
		this.btnGenerateReport.Text = "Show Messages";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.uiPanelDateRange.BackColor = System.Drawing.SystemColors.Control;
		this.uiPanelDateRange.Controls.Add(this.dtpToDate);
		this.uiPanelDateRange.Controls.Add(this.Label1);
		this.uiPanelDateRange.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.uiPanelDateRange;
		location = new System.Drawing.Point(15, 251);
		groupBox7.Location = location;
		this.uiPanelDateRange.Name = "uiPanelDateRange";
		System.Windows.Forms.GroupBox groupBox8 = this.uiPanelDateRange;
		size = new System.Drawing.Size(266, 47);
		groupBox8.Size = size;
		this.uiPanelDateRange.TabIndex = 12;
		this.uiPanelDateRange.TabStop = false;
		this.uiPanelDateRange.Text = "Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(140, 20);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(110, 22);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(119, 16);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(15, 14);
		label4.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 20);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(110, 22);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.uiPanelStatus.BackColor = System.Drawing.SystemColors.Control;
		this.uiPanelStatus.Controls.Add(this.optAll);
		this.uiPanelStatus.Controls.Add(this.optUnRead);
		this.uiPanelStatus.Controls.Add(this.optRead);
		System.Windows.Forms.GroupBox groupBox9 = this.uiPanelStatus;
		location = new System.Drawing.Point(15, 303);
		groupBox9.Location = location;
		this.uiPanelStatus.Name = "uiPanelStatus";
		System.Windows.Forms.GroupBox groupBox10 = this.uiPanelStatus;
		size = new System.Drawing.Size(266, 47);
		groupBox10.Size = size;
		this.uiPanelStatus.TabIndex = 11;
		this.uiPanelStatus.TabStop = false;
		this.uiPanelStatus.Text = "Status";
		this.optAll.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.optAll;
		location = new System.Drawing.Point(169, 18);
		radioButton.Location = location;
		this.optAll.Name = "optAll";
		System.Windows.Forms.RadioButton radioButton2 = this.optAll;
		size = new System.Drawing.Size(40, 18);
		radioButton2.Size = size;
		this.optAll.TabIndex = 2;
		this.optAll.TabStop = true;
		this.optAll.Text = "All";
		this.optAll.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton3 = this.optUnRead;
		location = new System.Drawing.Point(77, 18);
		radioButton3.Location = location;
		this.optUnRead.Name = "optUnRead";
		System.Windows.Forms.RadioButton radioButton4 = this.optUnRead;
		size = new System.Drawing.Size(80, 18);
		radioButton4.Size = size;
		this.optUnRead.TabIndex = 1;
		this.optUnRead.Text = "Un-Read";
		this.optUnRead.UseVisualStyleBackColor = true;
		System.Windows.Forms.RadioButton radioButton5 = this.optRead;
		location = new System.Drawing.Point(6, 18);
		radioButton5.Location = location;
		this.optRead.Name = "optRead";
		System.Windows.Forms.RadioButton radioButton6 = this.optRead;
		size = new System.Drawing.Size(59, 18);
		radioButton6.Size = size;
		this.optRead.TabIndex = 0;
		this.optRead.Text = "Read";
		this.optRead.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.lblMessage);
		this.GroupBox1.Controls.Add(this.lblWordCounter);
		this.GroupBox1.Controls.Add(this.txtMessage);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(7, 3);
		groupBox11.Location = location;
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox12.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		groupBox13.Padding = margin;
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(699, 243);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.lblMessage.AutoSize = true;
		this.lblMessage.Font = new System.Drawing.Font("Verdana", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblMessage;
		location = new System.Drawing.Point(15, 16);
		label5.Location = location;
		this.lblMessage.Name = "lblMessage";
		System.Windows.Forms.Label label6 = this.lblMessage;
		size = new System.Drawing.Size(64, 14);
		label6.Size = size;
		this.lblMessage.TabIndex = 16;
		this.lblMessage.Text = "Message";
		this.lblWordCounter.AutoSize = true;
		System.Windows.Forms.Label label7 = this.lblWordCounter;
		location = new System.Drawing.Point(15, 219);
		label7.Location = location;
		this.lblWordCounter.Name = "lblWordCounter";
		System.Windows.Forms.Label label8 = this.lblWordCounter;
		size = new System.Drawing.Size(49, 14);
		label8.Size = size;
		this.lblWordCounter.TabIndex = 15;
		this.lblWordCounter.Text = "Label2";
		this.txtMessage.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtMessage;
		location = new System.Drawing.Point(12, 33);
		textBox.Location = location;
		this.txtMessage.MaxLength = 1500;
		this.txtMessage.Multiline = true;
		this.txtMessage.Name = "txtMessage";
		System.Windows.Forms.TextBox textBox2 = this.txtMessage;
		size = new System.Drawing.Size(673, 176);
		textBox2.Size = size;
		this.txtMessage.TabIndex = 13;
		this.uictrlButtonPanels.Controls.Add(this.btnExit);
		this.uictrlButtonPanels.Controls.Add(this.btnFirst);
		this.uictrlButtonPanels.Controls.Add(this.btnCancel);
		this.uictrlButtonPanels.Controls.Add(this.btnPrevious);
		this.uictrlButtonPanels.Controls.Add(this.btnDelete);
		this.uictrlButtonPanels.Controls.Add(this.btnNext);
		this.uictrlButtonPanels.Controls.Add(this.btnUpdate);
		this.uictrlButtonPanels.Controls.Add(this.btnLast);
		this.uictrlButtonPanels.Controls.Add(this.btnSave);
		this.uictrlButtonPanels.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.uictrlButtonPanels;
		location = new System.Drawing.Point(9, 552);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.uictrlButtonPanels;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.uictrlButtonPanels.Name = "uictrlButtonPanels";
		System.Windows.Forms.Panel panel3 = this.uictrlButtonPanels;
		size = new System.Drawing.Size(1019, 50);
		panel3.Size = size;
		this.uictrlButtonPanels.TabIndex = 13;
		System.Windows.Forms.Button button4 = this.btnExit;
		location = new System.Drawing.Point(950, 0);
		button4.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button5 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button5.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button6 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button6.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button7 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button7.Size = size;
		this.btnFirst.TabIndex = 9;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button8 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button8.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button9 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button9.Size = size;
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button10 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button10.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button11 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnPrevious.TabIndex = 8;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button12 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button12.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button13 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button13.Size = size;
		this.btnDelete.TabIndex = 2;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button14 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button14.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button15 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button15.Size = size;
		this.btnNext.TabIndex = 7;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button16 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button16.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button17 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnUpdate.TabIndex = 1;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button18 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button18.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button19 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button19.Size = size;
		this.btnLast.TabIndex = 6;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button20 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button20.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button21 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button21.Size = size;
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button22 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button22.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button23 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 603);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.uictrlButtonPanels);
		this.Controls.Add(this.TabCategoryWiseSalesReport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShopMessages";
		this.Text = "Shop Messages";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabCategoryWiseSalesReport.ResumeLayout(false);
		this.TabPgCriteria.ResumeLayout(false);
		this.grdResult.ResumeLayout(false);
		this.grdResult.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.uigrdMessages).EndInit();
		this.grpShopInfo.ResumeLayout(false);
		this.uiPanelDateRange.ResumeLayout(false);
		this.uiPanelDateRange.PerformLayout();
		this.uiPanelStatus.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.uictrlButtonPanels.ResumeLayout(false);
		this.ResumeLayout(false);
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				uigrdMessages.Enabled = true;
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
				uigrdMessages.Enabled = false;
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
					btnUpdate.Enabled = false;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = false;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				uigrdMessages.Enabled = true;
				uigrdMessages.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				uigrdMessages.Enabled = true;
				uigrdMessages.Focus();
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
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
		lstShopInfo.ConfigureControl();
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMessage.Text.Trim(), "", TextCompare: false) == 0)
		{
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMessageValidation"));
			txtMessage.Focus();
			return false;
		}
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
			txtMessage.Text = string.Empty;
			dtpFromDate.Value = DateAndTime.DateAdd(DateInterval.Day, -7.0, CBOCollectionDAL.GetServerDateTime());
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime();
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				lstShopInfo.ListItem.SelectedValue = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			}
			optUnRead.Checked = true;
			txtMessage.Focus();
			lblWordCounter.Text = "Chars : 0 / 1500";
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

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			mobjModel = new ShopMessage();
			ShopMessage shopMessage = mobjModel;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				strShops = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			}
			else
			{
				if (lstShopInfo.SelectedItems.Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
					lstShopInfo.Focus();
					return;
				}
				if (DateTime.Compare(dtpFromDate.Value.Date, dtpToDate.Value.Date) > 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
					dtpFromDate.Focus();
					return;
				}
			}
			shopMessage.ShopIDs = strShops;
			shopMessage.FromDate = dtpFromDate.Value;
			shopMessage.ToDate = dtpToDate.Value;
			if (optRead.Checked)
			{
				shopMessage.MessageStatus = 1;
			}
			else if (optUnRead.Checked)
			{
				shopMessage.MessageStatus = 0;
			}
			else
			{
				shopMessage.MessageStatus = 2;
			}
			shopMessage = null;
			DataTable records = new ShopMessages().GetRecords(mobjModel);
			uigrdMessages.DataSource = records;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			mobjModel = null;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				mobjModel = new ShopMessage();
				ShopMessage shopMessage = mobjModel;
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					strShops = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				}
				shopMessage.ShopIDs = strShops;
				shopMessage.MessageDate = CBOCollectionDAL.GetServerDateTime();
				shopMessage.MessageFrom = Conversions.ToString(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, strShops, "-1"));
				shopMessage.MessageTo = Conversions.ToString(Interaction.IIf(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3, "-1", strShops));
				shopMessage.MessageContext = Strings.Replace(txtMessage.Text.Trim(), "'", "''");
				shopMessage.MessageStatus = 0;
				shopMessage = null;
				if (new ShopMessages().AddRcords(mobjModel))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopMsgSaveConfirm"));
					GetAllRecords();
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
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				mobjModel = new ShopMessage();
				ShopMessage shopMessage = mobjModel;
				shopMessage.MessageID = Conversions.ToInteger(uigrdMessages.GetRow().Cells[0].Text);
				shopMessage.MessageStatus = 1;
				shopMessage.MessageFrom = uigrdMessages.GetRow().Cells[1].Text;
				shopMessage = null;
				if (new ShopMessages().UpdateRcords(mobjModel))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopMsgUpdateConfirm"));
					GetAllRecords();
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

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmShopMessages_Activated(object sender, EventArgs e)
	{
	}

	private void frmShopMessages_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmDefArea_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSave.Enabled)
				{
					btnSave.PerformClick();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate.PerformClick();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.D))
			{
				if (btnDelete.Enabled)
				{
					btnDelete.PerformClick();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.N))
			{
				if (btnNew.Enabled)
				{
					btnNew.PerformClick();
				}
			}
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					uigrdMessages_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					btnExit.PerformClick();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Shop Messages");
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

	private void frmShopMessages_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				strShops = Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				lstShopInfo.Enabled = false;
			}
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				lstShopInfo.ListItem.SelectedValue = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				lstShopInfo.Visible = false;
				GetAllRecords();
			}
			else
			{
				lstShopInfo.DeSelect();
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

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		strShops = e.IDs;
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		GetAllRecords();
	}

	private void uigrdMessages_DoubleClick(object sender, EventArgs e)
	{
		if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(uigrdMessages.GetRow().Cells[7].Text, "Read", TextCompare: false) != 0)
		{
			Update();
		}
	}

	private void uigrdMessages_SelectionChanged(object sender, EventArgs e)
	{
		if (uigrdMessages.RowCount > 0)
		{
			txtMessage.Text = uigrdMessages.GetRow().Cells[4].Text;
			lblWordCounter.Text = "Chars : " + Conversions.ToString(Strings.Len(txtMessage.Text)) + " / 1500";
		}
		else
		{
			txtMessage.Text = string.Empty;
			lblWordCounter.Text = "Chars : 0 / 1500";
		}
		ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
	}

	private void txtMessage_KeyPress(object sender, KeyPressEventArgs e)
	{
		lblWordCounter.Text = "Chars : " + Conversions.ToString(Strings.Len(txtMessage.Text)) + " / 1500";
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
					uigrdMessages.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (uigrdMessages.Row > 0)
					{
						uigrdMessages.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (uigrdMessages.Row >= 0)
					{
						uigrdMessages.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					uigrdMessages.Row = uigrdMessages.RowCount - 1;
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

	private void frmShopMessages_Resize(object sender, EventArgs e)
	{
	}

	private void uigrdMessages_FormattingRow(object sender, RowLoadEventArgs e)
	{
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
				if (lstShopInfo.SelectedItems.Length <= 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(" Please Select Any Shop First ");
					lstShopInfo.Focus();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtMessage.Text.Trim(), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(" Please Enter Message ");
					txtMessage.Focus();
				}
				else
				{
					Save();
				}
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
				uigrdMessages_SelectionChanged(null, null);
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
}
