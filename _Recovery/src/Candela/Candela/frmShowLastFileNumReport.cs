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
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmShowLastFileNumReport : Form, IGeneral
{
	private enum EnumGrid
	{
		ShopName,
		FileType,
		FileNumber
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("lblrptReplicationErrorLog")]
	private Label _lblrptReplicationErrorLog;

	[AccessedThroughProperty("TbPgCriteria")]
	private TabPage _TbPgCriteria;

	[AccessedThroughProperty("lstShopInfo")]
	private uiListControl _lstShopInfo;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabShopRepReport")]
	private TabControl _TabShopRepReport;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("lblFileType")]
	private Label _lblFileType;

	[AccessedThroughProperty("cmbType")]
	private ComboBox _cmbType;

	private NameValueCollection mobjControlList;

	private string strQry;

	private int count;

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

	internal virtual Label lblrptReplicationErrorLog
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblrptReplicationErrorLog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblrptReplicationErrorLog = value;
		}
	}

	internal virtual TabPage TbPgCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TbPgCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TbPgCriteria = value;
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

	internal virtual TabControl TabShopRepReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabShopRepReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabShopRepReport = value;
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

	internal virtual Label lblFileType
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFileType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFileType = value;
		}
	}

	internal virtual ComboBox cmbType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbType_SelectedIndexChanged;
			if (_cmbType != null)
			{
				_cmbType.SelectedIndexChanged -= value2;
			}
			_cmbType = value;
			if (_cmbType != null)
			{
				_cmbType.SelectedIndexChanged += value2;
			}
		}
	}

	public frmShowLastFileNumReport()
	{
		base.KeyDown += frmShowLastFileNumReport_KeyDown;
		base.Load += frmShowLastFileNOReport_Load;
		base.Resize += frmShowLastFileNOReport_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		count = 0;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmShowLastFileNumReport));
		this.btnNew = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblrptReplicationErrorLog = new System.Windows.Forms.Label();
		this.TbPgCriteria = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.lblFileType = new System.Windows.Forms.Label();
		this.cmbType = new System.Windows.Forms.ComboBox();
		this.lstShopInfo = new Candela.uiListControl();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TabShopRepReport = new System.Windows.Forms.TabControl();
		this.Panel1.SuspendLayout();
		this.TbPgCriteria.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabShopRepReport.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnNew;
		System.Drawing.Point location = new System.Drawing.Point(349, 0);
		button.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button2 = this.btnNew;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button5.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button6 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button9 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button9.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button10 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button15.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button16 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button17.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button18 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnExit;
		location = new System.Drawing.Point(946, 0);
		button19.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button20 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnExit.TabIndex = 7;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1015, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 32;
		this.lblrptReplicationErrorLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblrptReplicationErrorLog.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblrptReplicationErrorLog;
		location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.lblrptReplicationErrorLog.Name = "lblrptReplicationErrorLog";
		System.Windows.Forms.Label label2 = this.lblrptReplicationErrorLog;
		size = new System.Drawing.Size(569, 24);
		label2.Size = size;
		this.lblrptReplicationErrorLog.TabIndex = 33;
		this.lblrptReplicationErrorLog.Text = "K-04 Last File Number Report";
		this.TbPgCriteria.Controls.Add(this.GroupBox1);
		this.TbPgCriteria.Controls.Add(this.lstShopInfo);
		this.TbPgCriteria.Controls.Add(this.grdAllRecords);
		this.TbPgCriteria.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tbPgCriteria = this.TbPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tbPgCriteria.Location = location;
		this.TbPgCriteria.Name = "TbPgCriteria";
		System.Windows.Forms.TabPage tbPgCriteria2 = this.TbPgCriteria;
		margin = new System.Windows.Forms.Padding(3);
		tbPgCriteria2.Padding = margin;
		System.Windows.Forms.TabPage tbPgCriteria3 = this.TbPgCriteria;
		size = new System.Drawing.Size(1005, 490);
		tbPgCriteria3.Size = size;
		this.TbPgCriteria.TabIndex = 0;
		this.TbPgCriteria.Text = "File Type";
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox1.Controls.Add(this.lblFileType);
		this.GroupBox1.Controls.Add(this.cmbType);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(8, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(759, 43);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 37;
		this.GroupBox1.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(194, 7);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(555, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 40;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.ColumnAutoResize = true;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(8, 55);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.PreviewRowFormatStyle.FontItalic = Janus.Windows.GridEX.TriState.True;
		this.grdAllRecords.PreviewRowFormatStyle.ForeColor = System.Drawing.Color.Red;
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.ScrollBars = Janus.Windows.GridEX.ScrollBars.None;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(759, 429);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 19;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.lblFileType.AutoSize = true;
		System.Windows.Forms.Label label3 = this.lblFileType;
		location = new System.Drawing.Point(9, 17);
		label3.Location = location;
		this.lblFileType.Name = "lblFileType";
		System.Windows.Forms.Label label4 = this.lblFileType;
		size = new System.Drawing.Size(50, 13);
		label4.Size = size;
		this.lblFileType.TabIndex = 39;
		this.lblFileType.Text = "File Type";
		this.cmbType.FormattingEnabled = true;
		this.cmbType.Items.AddRange(new object[3] { "Both", "Prepare", "Received" });
		System.Windows.Forms.ComboBox comboBox = this.cmbType;
		location = new System.Drawing.Point(65, 14);
		comboBox.Location = location;
		this.cmbType.Name = "cmbType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbType;
		size = new System.Drawing.Size(123, 21);
		comboBox2.Size = size;
		this.cmbType.TabIndex = 38;
		this.lstShopInfo.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShopInfo.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShopInfo.BackColor = System.Drawing.Color.Transparent;
		this.lstShopInfo.disableWhenChecked = false;
		this.lstShopInfo.HeadingLabelName = null;
		this.lstShopInfo.HeadingText = "Shop Info";
		Candela.uiListControl obj = this.lstShopInfo;
		location = new System.Drawing.Point(773, 34);
		obj.Location = location;
		this.lstShopInfo.Name = "lstShopInfo";
		this.lstShopInfo.ShopOwnerID = null;
		this.lstShopInfo.ShowAddNewButton = false;
		this.lstShopInfo.ShowFilterButton = true;
		this.lstShopInfo.ShowInverse = true;
		this.lstShopInfo.ShowMagnifierButton = true;
		this.lstShopInfo.ShowNoCheck = false;
		this.lstShopInfo.ShowResetAllButton = true;
		this.lstShopInfo.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstShopInfo;
		size = new System.Drawing.Size(226, 405);
		obj2.Size = size;
		this.lstShopInfo.TabIndex = 36;
		this.lstShopInfo.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(773, 445);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(204, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 1;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TabShopRepReport.Controls.Add(this.TbPgCriteria);
		System.Windows.Forms.TabControl tabShopRepReport = this.TabShopRepReport;
		location = new System.Drawing.Point(2, 36);
		tabShopRepReport.Location = location;
		this.TabShopRepReport.Name = "TabShopRepReport";
		this.TabShopRepReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopRepReport2 = this.TabShopRepReport;
		size = new System.Drawing.Size(1013, 516);
		tabShopRepReport2.Size = size;
		this.TabShopRepReport.TabIndex = 34;
		this.TabShopRepReport.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.AutoSize = true;
		size = new System.Drawing.Size(1020, 610);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabShopRepReport);
		this.Controls.Add(this.lblrptReplicationErrorLog);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmShowLastFileNumReport";
		this.Text = "K-04 Data Synchronization - Last File Number Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TbPgCriteria.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabShopRepReport.ResumeLayout(false);
		this.ResumeLayout(false);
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
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = true;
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

	public void ApplyGridSettings(string Condition = "")
	{
		grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
		grdAllRecords.RootTable.TotalRow = InheritableBoolean.False;
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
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
		if (!IsValidate())
		{
			return;
		}
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			if (Operators.CompareString(cmbType.Text, "Both", TextCompare: false) == 0)
			{
				Application.DoEvents();
				strQry = "SELECT sn.shop_name AS Shop_Name,sm.Type, max(convert(int,left(File_No,Charindex('-' , File_No , 0 ) -1 )))  AS Last_File_Number from tblDefShops sn INNER JOIN tblSSBMessageStatus sm on sn.shop_id = sm.shop_id  WHERE sn.Shop_id IN (" + lstShopInfo.SelectedIDs + ") AND sm.type <> 'Verify' group by Shop_Name, sm.Type  order by shop_name asc";
			}
			else if (Operators.CompareString(cmbType.Text, "Prepare", TextCompare: false) == 0)
			{
				strQry = "SELECT sn.shop_name AS Shop_Name,sm.Type, max(convert(int,left(File_No,Charindex('-' , File_No , 0 ) -1 )))  AS Last_File_Number from tblDefShops sn INNER JOIN tblSSBMessageStatus sm on sn.shop_id = sm.shop_id  WHERE sn.Shop_id IN (" + lstShopInfo.SelectedIDs + ") AND sm.Type LIKE 'Prepare' group by Shop_Name, sm.Type  order by shop_name asc";
			}
			else if (Operators.CompareString(cmbType.Text, "Received", TextCompare: false) == 0)
			{
				strQry = "SELECT sn.shop_name AS Shop_Name,sm.Type, max(convert(int,left(File_No,Charindex('-' , File_No , 0 ) -1 )))  AS Last_File_Number from tblDefShops sn INNER JOIN tblSSBMessageStatus sm on sn.shop_id = sm.shop_id  WHERE sn.Shop_id IN (" + lstShopInfo.SelectedIDs + ") AND sm.Type LIKE 'Received' group by Shop_Name, sm.Type  order by shop_name asc";
			}
			DataTable dataTable = new DAL.DALReports().GetDataTable(strQry);
			grdAllRecords.DataSource = dataTable;
			Application.DoEvents();
			Application.DoEvents();
			grdAllRecords.RetrieveStructure();
			UiCtrlGridBar1.txtGridTitle.Text = "Show Last File Number Report";
			if (dataTable != null)
			{
				if (dataTable.Rows.Count > 0)
				{
					Application.DoEvents();
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
				}
			}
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
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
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
			if (lstShopInfo.ListItem.SelectedItems.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				count = 0;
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
		lstShopInfo.ConfigureControl();
		DataTable objDataTable = ((!(lstShopInfo.ListItem.DataSource is DataView)) ? ((DataTable)lstShopInfo.ListItem.DataSource) : ((DataView)lstShopInfo.ListItem.DataSource).ToTable());
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(objDataTable, "isreplecatedshop = True");
		lstShopInfo.ListItem.DataSource = filterDataFromDataTable;
	}

	void IGeneral.SetConfigurationBaseSetting()
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetConfigurationBaseSetting
		this.SetConfigurationBaseSetting();
	}

	private void frmShowLastFileNumReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmShowLastFileNOReport_Load(object sender, EventArgs e)
	{
		mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
		SetConfigurationBaseSetting();
		cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
		cmbType.SelectedItem = "Both";
		cmbType.Focus();
		frmShowLastFileNumReport objCtrl = new frmShowLastFileNumReport();
		ModUtlGlobalFunctions.ApplyStyleSheet(objCtrl, "frmShowLastFileNumReport");
		ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		SetButtonImages();
	}

	private void frmShowLastFileNOReport_Resize(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Maximized;
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			count = 1;
			GetAllRecords();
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
		Close();
	}

	private void lstShopInfo_SelectedIndexChaned(object sender, IndexEventArgs e)
	{
		grdAllRecords.DataSource = null;
		count = 0;
	}

	private void cmbType_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (count == 1)
			{
				btnGenerateReport_Click(RuntimeHelpers.GetObjectValue(sender), e);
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
