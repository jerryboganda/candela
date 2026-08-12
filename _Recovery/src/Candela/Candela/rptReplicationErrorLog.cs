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
public class rptReplicationErrorLog : Form, IGeneral, IReportsInterface
{
	private enum EnumAllGrid
	{
		ErrorMsg,
		ErrDate,
		MsgBody,
		ConvHandler,
		ShopName,
		FileNo,
		Status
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

	[AccessedThroughProperty("lblrptReplicationErrorLog")]
	private Label _lblrptReplicationErrorLog;

	[AccessedThroughProperty("TabShopRepReport")]
	private TabControl _TabShopRepReport;

	[AccessedThroughProperty("TbPgCriteria")]
	private TabPage _TbPgCriteria;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TbPgResult")]
	private TabPage _TbPgResult;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	[DebuggerNonUserCode]
	public rptReplicationErrorLog()
	{
		base.KeyDown += rptReplicationErrorLog_KeyDown;
		base.Load += rptReplicationErrorLog_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.rptReplicationErrorLog));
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
		this.lblrptReplicationErrorLog = new System.Windows.Forms.Label();
		this.TabShopRepReport = new System.Windows.Forms.TabControl();
		this.TbPgCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.TbPgResult = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1.SuspendLayout();
		this.TabShopRepReport.SuspendLayout();
		this.TbPgCriteria.SuspendLayout();
		this.TbPgResult.SuspendLayout();
		this.GroupBox1.SuspendLayout();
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
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(4, 549);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1015, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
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
		this.lblrptReplicationErrorLog.AutoSize = true;
		this.lblrptReplicationErrorLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblrptReplicationErrorLog.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblrptReplicationErrorLog;
		location = new System.Drawing.Point(0, 9);
		label.Location = location;
		this.lblrptReplicationErrorLog.Name = "lblrptReplicationErrorLog";
		System.Windows.Forms.Label label2 = this.lblrptReplicationErrorLog;
		size = new System.Drawing.Size(324, 24);
		label2.Size = size;
		this.lblrptReplicationErrorLog.TabIndex = 29;
		this.lblrptReplicationErrorLog.Text = "K-03 Replication Error Log Report";
		this.TabShopRepReport.Controls.Add(this.TbPgCriteria);
		this.TabShopRepReport.Controls.Add(this.TbPgResult);
		System.Windows.Forms.TabControl tabShopRepReport = this.TabShopRepReport;
		location = new System.Drawing.Point(4, 36);
		tabShopRepReport.Location = location;
		this.TabShopRepReport.Name = "TabShopRepReport";
		this.TabShopRepReport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabShopRepReport2 = this.TabShopRepReport;
		size = new System.Drawing.Size(1013, 506);
		tabShopRepReport2.Size = size;
		this.TabShopRepReport.TabIndex = 31;
		this.TabShopRepReport.TabStop = false;
		this.TbPgCriteria.Controls.Add(this.btnGenerateReport);
		System.Windows.Forms.TabPage tbPgCriteria = this.TbPgCriteria;
		location = new System.Drawing.Point(4, 22);
		tbPgCriteria.Location = location;
		this.TbPgCriteria.Name = "TbPgCriteria";
		System.Windows.Forms.TabPage tbPgCriteria2 = this.TbPgCriteria;
		margin = new System.Windows.Forms.Padding(3);
		tbPgCriteria2.Padding = margin;
		System.Windows.Forms.TabPage tbPgCriteria3 = this.TbPgCriteria;
		size = new System.Drawing.Size(1005, 480);
		tbPgCriteria3.Size = size;
		this.TbPgCriteria.TabIndex = 0;
		this.TbPgCriteria.Text = "Criteria";
		this.TbPgCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(764, 412);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(235, 39);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 6;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.TbPgResult.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tbPgResult = this.TbPgResult;
		location = new System.Drawing.Point(4, 22);
		tbPgResult.Location = location;
		this.TbPgResult.Name = "TbPgResult";
		System.Windows.Forms.TabPage tbPgResult2 = this.TbPgResult;
		margin = new System.Windows.Forms.Padding(3);
		tbPgResult2.Padding = margin;
		System.Windows.Forms.TabPage tbPgResult3 = this.TbPgResult;
		size = new System.Drawing.Size(1005, 480);
		tbPgResult3.Size = size;
		this.TbPgResult.TabIndex = 1;
		this.TbPgResult.Text = "Result";
		this.TbPgResult.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox1.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(0, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1002, 477);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 18;
		this.GroupBox1.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(71, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(865, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 19;
		this.UiCtrlGridBar1.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.ColumnAutoResize = true;
		this.grdAllRecords.DefaultBackColorAlphaMode = Janus.Windows.GridEX.AlphaMode.UseAlpha;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(2, 44);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.PreviewRowFormatStyle.FontItalic = Janus.Windows.GridEX.TriState.True;
		this.grdAllRecords.PreviewRowFormatStyle.ForeColor = System.Drawing.Color.Red;
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.ScrollBars = Janus.Windows.GridEX.ScrollBars.None;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 427);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 18;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1018, 600);
		this.ClientSize = size;
		this.Controls.Add(this.TabShopRepReport);
		this.Controls.Add(this.lblrptReplicationErrorLog);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "rptReplicationErrorLog";
		this.Text = "rptReplicationErrorLog";
		this.Panel1.ResumeLayout(false);
		this.TabShopRepReport.ResumeLayout(false);
		this.TbPgCriteria.ResumeLayout(false);
		this.TbPgResult.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdAllRecords.Name, grdAllRecords);
			grdAllRecords.RootTable.Columns[0].Visible = true;
			grdAllRecords.RootTable.Columns[1].Visible = true;
			grdAllRecords.RootTable.Columns[2].Visible = true;
			grdAllRecords.RootTable.Columns[3].Visible = true;
			grdAllRecords.RootTable.Columns[4].Visible = true;
			grdAllRecords.RootTable.Columns[5].Visible = true;
			grdAllRecords.RootTable.Columns[6].Visible = true;
			grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Operators.ConcatenateObject(global::Utility.Utility.gstrDisplayDateFormat, " hh:mm:ss tt"));
			grdAllRecords.TotalRow = InheritableBoolean.False;
			grdAllRecords.ColumnAutoResize = false;
			grdAllRecords.AutoSizeColumns();
			grdAllRecords.ScrollBars = Janus.Windows.GridEX.ScrollBars.Automatic;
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			string text = "";
			text = "      SELECT  tblSSB_ErrorLog.ErrMsg as [Error Message], tblSSB_ErrorLog.TimeStamp AS [Date] , tblSSB_ErrorLog.MessageBody as [Message Body],     tblSSB_ErrorLog.ConversationHandler  AS [Conversation Handler],tblSSB_ErrorLog.File_No as [File No] , tblSSB_ErrorLog.shopname as [Shop Name] , MSG.status as [Status]       FROM tblSSB_ErrorLog LEFT OUTER JOIN   (select tblSSBMessageStatus.Status As [Status], tblSSBMessageStatus.File_No  from tblSSBMessageStatus where  tblSSBMessageStatus.type = 'Received') as MSg   ON  tblSSB_ErrorLog.File_No = MSg.File_No where   tblSSB_ErrorLog.ErrSeverity <> 11  ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(text);
			if (dataTable.Rows.Count != 0)
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				TabShopRepReport.SelectedIndex = 1;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			else
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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

	private void rptReplicationErrorLog_KeyDown(object sender, KeyEventArgs e)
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

	private void rptReplicationErrorLog_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			rptReplicationErrorLog objCtrl = new rptReplicationErrorLog();
			ModUtlGlobalFunctions.ApplyStyleSheet(objCtrl, "rptReplicationErrorLog");
			ApplyGridSettings();
			SetButtonImages();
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

	private void grdAllRecords_RowDoubleClick(object sender, RowActionEventArgs e)
	{
	}
}
