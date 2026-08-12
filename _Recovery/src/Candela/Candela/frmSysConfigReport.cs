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
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSysConfigReport : Form, IGeneral
{
	private enum EnumGrid
	{
		Configuration,
		Form_Label,
		System_configuration,
		config_no,
		Config_name,
		Key_Label,
		Current_Value,
		Default_Value,
		Description
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("TabSysConfigRport")]
	private TabControl _TabSysConfigRport;

	[AccessedThroughProperty("TbPgResult")]
	private TabPage _TbPgResult;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("lblSysTab")]
	private Label _lblSysTab;

	[AccessedThroughProperty("cmbTabSelect")]
	private ComboBox _cmbTabSelect;

	[AccessedThroughProperty("chkShowDescription")]
	private CheckBox _chkShowDescription;

	private NameValueCollection mobjControlList;

	private string strQry;

	private int sysrowcount;

	private int i;

	private DataTable dt;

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

	internal virtual TabControl TabSysConfigRport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSysConfigRport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSysConfigRport = value;
		}
	}

	internal virtual TabPage TbPgResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _TbPgResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TbPgResult = value;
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
			RowActionEventHandler value2 = grdAllRecords_RowDoubleClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.RowDoubleClick += value2;
			}
		}
	}

	internal virtual Label lblSysTab
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSysTab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSysTab = value;
		}
	}

	internal virtual ComboBox cmbTabSelect
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTabSelect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbTabSelect_SelectedIndexChanged;
			if (_cmbTabSelect != null)
			{
				_cmbTabSelect.SelectedIndexChanged -= value2;
			}
			_cmbTabSelect = value;
			if (_cmbTabSelect != null)
			{
				_cmbTabSelect.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkShowDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkShowDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkShowDescription = value;
		}
	}

	public frmSysConfigReport()
	{
		base.FormClosing += frmSysConfigReport_FormClosing;
		base.KeyDown += frmSysConfigReport_KeyDown;
		base.Load += frmSysConfigReport_Load;
		__ENCAddToList(this);
		strQry = string.Empty;
		dt = new DataTable();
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
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.TabSysConfigRport = new System.Windows.Forms.TabControl();
		this.TbPgResult = new System.Windows.Forms.TabPage();
		this.chkShowDescription = new System.Windows.Forms.CheckBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblSysTab = new System.Windows.Forms.Label();
		this.cmbTabSelect = new System.Windows.Forms.ComboBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabSysConfigRport.SuspendLayout();
		this.TbPgResult.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(946, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 7;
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
		System.Windows.Forms.Button button5 = this.btnGenerateReport;
		location = new System.Drawing.Point(773, 484);
		button5.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button6 = this.btnGenerateReport;
		size = new System.Drawing.Size(238, 40);
		button6.Size = size;
		this.btnGenerateReport.TabIndex = 1;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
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
		this.TabSysConfigRport.Controls.Add(this.TbPgResult);
		System.Windows.Forms.TabControl tabSysConfigRport = this.TabSysConfigRport;
		location = new System.Drawing.Point(2, 0);
		tabSysConfigRport.Location = location;
		this.TabSysConfigRport.Name = "TabSysConfigRport";
		this.TabSysConfigRport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSysConfigRport2 = this.TabSysConfigRport;
		size = new System.Drawing.Size(1019, 556);
		tabSysConfigRport2.Size = size;
		this.TabSysConfigRport.TabIndex = 37;
		this.TabSysConfigRport.TabStop = false;
		this.TbPgResult.Controls.Add(this.chkShowDescription);
		this.TbPgResult.Controls.Add(this.grdAllRecords);
		this.TbPgResult.Controls.Add(this.GroupBox1);
		this.TbPgResult.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tbPgResult = this.TbPgResult;
		location = new System.Drawing.Point(4, 22);
		tbPgResult.Location = location;
		this.TbPgResult.Name = "TbPgResult";
		System.Windows.Forms.TabPage tbPgResult2 = this.TbPgResult;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tbPgResult2.Padding = padding;
		System.Windows.Forms.TabPage tbPgResult3 = this.TbPgResult;
		size = new System.Drawing.Size(1011, 530);
		tbPgResult3.Size = size;
		this.TbPgResult.TabIndex = 0;
		this.TbPgResult.Text = "System Configuration Report";
		this.chkShowDescription.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkShowDescription;
		location = new System.Drawing.Point(590, 497);
		checkBox.Location = location;
		this.chkShowDescription.Name = "chkShowDescription";
		System.Windows.Forms.CheckBox checkBox2 = this.chkShowDescription;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkShowDescription.TabIndex = 39;
		this.chkShowDescription.Text = "Show Description";
		this.chkShowDescription.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = "<GridEXLayoutData><FormatStyles Collection=\"true\" ElementName=\"Style\"><Style0 ID=\"FS\"><ForeColor>Red</ForeColor><Key>FS</Key></Style0></FormatStyles></GridEXLayoutData>";
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 49);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 429);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 38;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.lblSysTab);
		this.GroupBox1.Controls.Add(this.cmbTabSelect);
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(5, 10);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1003, 49);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 37;
		this.GroupBox1.TabStop = false;
		this.lblSysTab.AutoSize = true;
		System.Windows.Forms.Label label = this.lblSysTab;
		location = new System.Drawing.Point(761, 15);
		label.Location = location;
		this.lblSysTab.Name = "lblSysTab";
		System.Windows.Forms.Label label2 = this.lblSysTab;
		size = new System.Drawing.Size(63, 13);
		label2.Size = size;
		this.lblSysTab.TabIndex = 42;
		this.lblSysTab.Text = "System Tab";
		this.cmbTabSelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbTabSelect.FormattingEnabled = true;
		this.cmbTabSelect.Items.AddRange(new object[9] { "All", "Company Info", "Customer Club", "External Device", "GL Integration", "Invoice", "Product", "Product BarCode", "Sales/Purchase" });
		System.Windows.Forms.ComboBox comboBox = this.cmbTabSelect;
		location = new System.Drawing.Point(827, 12);
		comboBox.Location = location;
		this.cmbTabSelect.Name = "cmbTabSelect";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbTabSelect;
		size = new System.Drawing.Size(170, 21);
		comboBox2.Size = size;
		this.cmbTabSelect.TabIndex = 41;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 11);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(757, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 40;
		this.UiCtrlGridBar1.TabStop = false;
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
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1019, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 35;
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
		size = new System.Drawing.Size(1023, 609);
		this.ClientSize = size;
		this.Controls.Add(this.TabSysConfigRport);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmSysConfigReport";
		this.Text = "System Configuration Report";
		this.TabSysConfigRport.ResumeLayout(false);
		this.TbPgResult.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		checked
		{
			try
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Visible = false;
				grdAllRecords.RootTable.Columns[2].Visible = false;
				grdAllRecords.RootTable.Columns[3].Visible = false;
				grdAllRecords.RootTable.Columns[4].Visible = false;
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				if (!chkShowDescription.Checked)
				{
					grdAllRecords.RootTable.PreviewRow = false;
					grdAllRecords.RootTable.Columns[8].Visible = false;
				}
				else
				{
					grdAllRecords.RootTable.PreviewRow = true;
					grdAllRecords.RootTable.PreviewRowMember = grdAllRecords.RootTable.Columns[8].Caption;
					grdAllRecords.RootTable.Columns[8].Visible = false;
				}
				if (grdAllRecords.RowCount > 0)
				{
					int num = sysrowcount - 1;
					i = 0;
					while (true)
					{
						int num2 = i;
						int num3 = num;
						if (num2 > num3)
						{
							break;
						}
						string text = grdAllRecords.GetRow(i).Cells["Key_Label"].Value.ToString().ToUpper();
						if (text.Contains("FTP PASSWORD") | text.Contains("FTP SERVER NAME") | text.Contains("PASSWORD") | text.Contains("FTP USER NAME"))
						{
							grdAllRecords.GetRow(i).BeginEdit();
							grdAllRecords.GetRow(i).Cells[6].Value = "*****";
							grdAllRecords.GetRow(i).Cells[7].Value = "*****";
							grdAllRecords.GetRow(i).EndEdit();
						}
						i++;
					}
				}
				GridEXGroup gridEXGroup = new GridEXGroup(grdAllRecords.RootTable.Columns[0]);
				gridEXGroup.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup);
				GridEXGroup gridEXGroup2 = new GridEXGroup(grdAllRecords.RootTable.Columns[1]);
				gridEXGroup2.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup2);
				GridEXGroup gridEXGroup3 = new GridEXGroup(grdAllRecords.RootTable.Columns[2]);
				gridEXGroup3.GroupPrefix = string.Empty;
				grdAllRecords.RootTable.Groups.Add(gridEXGroup3);
				gridEXGroup.Expand();
				gridEXGroup2.Expand();
				gridEXGroup3.Expand();
				grdAllRecords.RootTable.Columns[5].Width = 300;
				grdAllRecords.RootTable.Columns[6].Width = 300;
				grdAllRecords.RootTable.Columns[7].Width = 300;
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
		try
		{
			grdAllRecords.DataSource = null;
			dt.Clear();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			if (Operators.CompareString(cmbTabSelect.Text, "All", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration WHERE Key_Group IN ('Product','Company Info','Sales/Purchase','GL Integration','Invoice','External Device') order by Key_Label asc";
			}
			else if (Operators.CompareString(cmbTabSelect.Text, "Product", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration where Key_Group like 'Product' order by tblRCMSConfiguration.Key_Label asc";
			}
			else if (Operators.CompareString(cmbTabSelect.Text, "Product BarCode", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration where Key_Group like 'Product BarCode' order by Key_Label asc";
			}
			else if (Operators.CompareString(cmbTabSelect.Text, "Invoice", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration where Key_Group like 'Invoice' order by Key_Label asc";
			}
			else if (Operators.CompareString(cmbTabSelect.Text, "GL Integration", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration where Key_Group like 'GL Integration' order by Key_Label asc";
			}
			else if (Operators.CompareString(cmbTabSelect.Text, "External Device", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration where Key_Group like 'External Device' order by Key_Label asc";
			}
			else if (Operators.CompareString(cmbTabSelect.Text, "Customer Club", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration where Key_Group like 'Customer Club' order by Key_Label asc";
			}
			else if (Operators.CompareString(cmbTabSelect.Text, "Company Info", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration where Key_Group like 'Company Info' order by Key_Label asc";
			}
			else if (Operators.CompareString(cmbTabSelect.Text, "Sales/Purchase", TextCompare: false) == 0)
			{
				strQry = "Select 'Configurations' as Configurations,'System Configurations' as [System Configurations],Key_Group as [System Tab],config_No,Config_Name,Key_Label, config_value AS [Current Value],Default_Value, Description FROM tblRCMSConfiguration where Key_Group like 'Sales/Purchase' order by Key_Label asc";
			}
			dt = new DAL.DALReports().GetDataTable(strQry);
			grdAllRecords.DataSource = dt;
			sysrowcount = dt.Rows.Count;
			Application.DoEvents();
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			UiCtrlGridBar1.txtGridTitle.Text = "System Configuration Report";
			if (dt != null && dt.Rows.Count <= 0)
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

	private void frmSysConfigReport_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmSysConfigReport_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "System Configuration Report");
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

	private void cmbTabSelect_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (dt.Rows.Count > 0)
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

	private void frmSysConfigReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			cmbTabSelect.SelectedItem = "All";
			cmbTabSelect.Focus();
			chkShowDescription.Checked = false;
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (grdAllRecords.GetRow().RowType == RowType.Record)
			{
				if (!grdAllRecords.GetRow().PreviewRowVisible)
				{
					string previewRowText = grdAllRecords.GetRow().Cells["Description"].Value.ToString();
					grdAllRecords.GetRow().PreviewRowVisible = true;
					grdAllRecords.GetRow().PreviewRowText = previewRowText;
				}
				else
				{
					grdAllRecords.GetRow().PreviewRowVisible = false;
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
}
