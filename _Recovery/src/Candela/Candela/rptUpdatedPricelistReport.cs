using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
public class rptUpdatedPricelistReport : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductCode,
		ProductName,
		RetailPrice,
		weight,
		ExpiryDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("UiCtrlReportTemplate1")]
	private uiCtrlReportTemplate _UiCtrlReportTemplate1;

	[AccessedThroughProperty("Exportcsv")]
	private Button _Exportcsv;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("lblUserGuide")]
	private Label _lblUserGuide;

	private NameValueCollection mobjControlList;

	private StringBuilder strQry;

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
			uiCtrlReportTemplate.SelectIndexChangeEventHandler obj = UiCtrlReportTemplate1_SelectIndexChange;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange -= obj;
			}
			_UiCtrlReportTemplate1 = value;
			if (_UiCtrlReportTemplate1 != null)
			{
				_UiCtrlReportTemplate1.SelectIndexChange += obj;
			}
		}
	}

	internal virtual Button Exportcsv
	{
		[DebuggerNonUserCode]
		get
		{
			return _Exportcsv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Exportcsv_Click;
			if (_Exportcsv != null)
			{
				_Exportcsv.Click -= value2;
			}
			_Exportcsv = value;
			if (_Exportcsv != null)
			{
				_Exportcsv.Click += value2;
			}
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

	internal virtual Label lblUserGuide
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblUserGuide;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblUserGuide = value;
		}
	}

	[DebuggerNonUserCode]
	public rptUpdatedPricelistReport()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmUpdatedPriceReport_Load;
		base.Activated += frmUpdatedPriceReport_Activated;
		base.Resize += frmUpdatedPriceReport_Resize;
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
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Exportcsv = new System.Windows.Forms.Button();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.UiCtrlReportTemplate1 = new Candela.uiCtrlReportTemplate();
		this.lblUserGuide = new System.Windows.Forms.Label();
		this.Panel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		System.Drawing.Point location = new System.Drawing.Point(2, 9);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		System.Drawing.Size size = new System.Drawing.Size(667, 24);
		label2.Size = size;
		this.Label2.TabIndex = 12;
		this.Label2.Text = "G-11 Updated Price list Report";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.Exportcsv);
		this.Panel1.Controls.Add(this.btnGenerateReport);
		this.Panel1.Controls.Add(this.GroupBox1);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(6, 41);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1016, 60);
		panel2.Size = size;
		this.Panel1.TabIndex = 13;
		this.Exportcsv.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button exportcsv = this.Exportcsv;
		location = new System.Drawing.Point(778, 10);
		exportcsv.Location = location;
		this.Exportcsv.Name = "Exportcsv";
		System.Windows.Forms.Button exportcsv2 = this.Exportcsv;
		size = new System.Drawing.Size(221, 39);
		exportcsv2.Size = size;
		this.Exportcsv.TabIndex = 12;
		this.Exportcsv.Text = "Export to csv";
		this.Exportcsv.UseVisualStyleBackColor = true;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnGenerateReport;
		location = new System.Drawing.Point(533, 10);
		button.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button2 = this.btnGenerateReport;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateReport.TabIndex = 11;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.dtpToDate);
		this.GroupBox1.Controls.Add(this.dtpFromDate);
		this.GroupBox1.Controls.Add(this.Label1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(52, 4);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(271, 47);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Date Range";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(147, 18);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 4;
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(10, 18);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(112, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 3;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(128, 19);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(13, 13);
		label4.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "_";
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdAllRecords);
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(7, 104);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(1015, 448);
		panel4.Size = size;
		this.Panel2.TabIndex = 17;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(-1, 39);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1015, 394);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 7;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(997, 30);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.Panel3.Controls.Add(this.lblUserGuide);
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel5 = this.Panel3;
		location = new System.Drawing.Point(0, 555);
		panel5.Location = location;
		System.Windows.Forms.Panel panel6 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel6.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel7 = this.Panel3;
		size = new System.Drawing.Size(1025, 50);
		panel7.Size = size;
		this.Panel3.TabIndex = 19;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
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
		this.UiCtrlReportTemplate1.AdvanceComments = "";
		this.UiCtrlReportTemplate1.AdvanceQuery = "";
		this.UiCtrlReportTemplate1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.UiCtrlReportTemplate1.CategoryIDs = "";
		this.UiCtrlReportTemplate1.Control = null;
		this.UiCtrlReportTemplate1.EndDateTimePicker = this.dtpToDate;
		this.UiCtrlReportTemplate1.Form = this;
		System.DateTime? dateTime = default(System.DateTime?);
		this.UiCtrlReportTemplate1.FromDate = dateTime;
		this.UiCtrlReportTemplate1.GroupIDs = "";
		this.UiCtrlReportTemplate1.HashTable = null;
		this.UiCtrlReportTemplate1.IsBasicReport = false;
		this.UiCtrlReportTemplate1.LineItemIDs = "";
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate2 = this.UiCtrlReportTemplate1;
		location = new System.Drawing.Point(771, 9);
		uiCtrlReportTemplate2.Location = location;
		this.UiCtrlReportTemplate1.Name = "UiCtrlReportTemplate1";
		this.UiCtrlReportTemplate1.ProductBaseAttribute1 = "";
		this.UiCtrlReportTemplate1.ProductBaseAttribute2 = "";
		this.UiCtrlReportTemplate1.ReportHeader = "";
		this.UiCtrlReportTemplate1.ReportReference = "";
		this.UiCtrlReportTemplate1.SalePersonIDs = "";
		this.UiCtrlReportTemplate1.SalePersonList = null;
		this.UiCtrlReportTemplate1.ShopIDs = "";
		this.UiCtrlReportTemplate1.ShopList = null;
		Candela.uiCtrlReportTemplate uiCtrlReportTemplate3 = this.UiCtrlReportTemplate1;
		size = new System.Drawing.Size(236, 22);
		uiCtrlReportTemplate3.Size = size;
		this.UiCtrlReportTemplate1.StartDateTimePicker = this.dtpFromDate;
		this.UiCtrlReportTemplate1.TabIndex = 18;
		this.UiCtrlReportTemplate1.TemplateID = 0;
		this.UiCtrlReportTemplate1.TemplateName = "";
		this.UiCtrlReportTemplate1.ToDate = dateTime;
		this.lblUserGuide.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblUserGuide;
		location = new System.Drawing.Point(7, 7);
		label5.Location = location;
		this.lblUserGuide.Name = "lblUserGuide";
		System.Windows.Forms.Label label6 = this.lblUserGuide;
		size = new System.Drawing.Size(0, 13);
		label6.Size = size;
		this.lblUserGuide.TabIndex = 10;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1025, 605);
		this.ClientSize = size;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.UiCtrlReportTemplate1);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label2);
		this.KeyPreview = true;
		this.Name = "rptUpdatedPricelistReport";
		this.Text = "G-11 Updated Price list Report";
		this.Panel1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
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
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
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
			grdAllRecords.RootTable.Columns[2].Caption = "Retail Price";
			grdAllRecords.RootTable.Columns[0].Caption = "Item Code";
			grdAllRecords.RootTable.Columns[1].Caption = "Item Description";
			grdAllRecords.RootTable.Columns[3].Caption = "weight/pcs";
			grdAllRecords.RootTable.Columns[1].Width = 300;
			grdAllRecords.RootTable.Columns[0].Width = 150;
			grdAllRecords.RootTable.Columns[2].Width = 150;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].FormatString = "dd-MMM-yyy";
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
			lblUserGuide.Font = new Font(lblUserGuide.Font, FontStyle.Bold);
			lblUserGuide.ForeColor = Color.Red;
			lblUserGuide.Text = "NOTE: Only those products will be shown in this report for which any attribute in \"Product Variable 5\" is mapped on Product Definition screen";
			dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddMonths(-1);
			dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			grdAllRecords.Enabled = true;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				Exportcsv.Enabled = false;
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
			if (Operators.CompareString(dtpFromDate.Value.ToString("yyyy-MM-dd"), dtpToDate.Value.ToString("yyyy-MM-dd"), TextCompare: false) > 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
				dtpFromDate.Focus();
				grdAllRecords.DataSource = null;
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

	private void ShowResult()
	{
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (IsValidate())
			{
				Application.DoEvents();
				Cursor = Cursors.WaitCursor;
				Application.DoEvents();
				stringBuilder.AppendLine(" select case when tbldeflineitems.isassortmentenabled=1 then tbldefproducts.product_code + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code else tbldefproducts.product_code end AS product_code, item_name,product_price,tblDefProductValueAdditionBy.field_name as weight, exp.Expiry_Date as [Expiry Date]");
				stringBuilder.AppendLine("  from tblDefProductPrice inner join(select Product_Item_ID, max(start_Date) SD from tblDefProductPrice");
				stringBuilder.AppendLine(" where  ( convert(datetime,  convert(varchar ,  left(end_date,11) , 102),102)  BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "'  AND  '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "') OR (( convert(datetime,  convert(varchar ,  left(start_date,11) , 102),102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "'  AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "'))group by Product_Item_ID) Pr on Pr.Product_Item_ID = tblDefProductPrice.Product_Item_ID and PR.SD = tblDefProductPrice.start_date");
				stringBuilder.AppendLine(" inner join tblproductitem p on p.Product_Item_ID = tblDefProductPrice.Product_Item_ID inner join tbldefproducts on p.product_id = tbldefproducts.product_id  INNER JOIN tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id INNER JOIN");
				stringBuilder.AppendLine(" tblDefCombinitions ON p.Combinition_id = tblDefCombinitions.combinition_id INNER JOIN tblDefSizes ON p.Size_ID = tblDefSizes.size_id");
				stringBuilder.AppendLine("  inner join tblDefProductValueAdditionBy ON tblDefProducts.Value_addition_by_ID = tblDefProductValueAdditionBy.Value_addition_by_ID");
				stringBuilder.AppendLine("Left outer join (select product_item_id, max(expiry_date) as Expiry_Date from tblproductioninventory where expiry_date is not null group by product_item_id) Exp ");
				stringBuilder.AppendLine(" on p.Product_Item_ID = exp.product_item_id ");
				stringBuilder.AppendLine(" where ( convert(datetime,  convert(varchar ,  left(end_date,11) , 102),102)  BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "'  AND  '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "') OR (( convert(datetime,  convert(varchar ,  left(start_date,11) , 102),102) BETWEEN '" + dtpFromDate.Value.ToString("yyyy-MM-dd") + "'  AND '" + dtpToDate.Value.ToString("yyyy-MM-dd") + "')) and tblDefProductValueAdditionBy.field_name <> '' ");
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable records = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
				if (records.Rows.Count <= 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
					grdAllRecords.DataSource = null;
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("", this);
				grdAllRecords.DataSource = null;
				Application.DoEvents();
				Application.DoEvents();
				grdAllRecords.DataSource = records;
				Application.DoEvents();
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				Application.DoEvents();
				ApplyGridSettings();
				UiCtrlGridBar1.txtGridTitle.Text = "Updated Price list Report";
				ModUtlGlobalFunctions.EndProgressBar(this);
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
		}
	}

	private void frmUpdatedPriceReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ReSetControls();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			UiCtrlReportTemplate1.ConfigureControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmUpdatedPriceReport_Activated(object sender, EventArgs e)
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.KeyCode == Keys.F2)
			{
				UiCtrlReportTemplate1.btnManageTemplate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmUpdatedPriceReport_Resize(object sender, EventArgs e)
	{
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

	private void UiCtrlReportTemplate1_SelectIndexChange(DataTable tbl)
	{
		try
		{
			if (UiCtrlReportTemplate1.cmbTemplate.SelectedIndex == 0)
			{
				dtpFromDate.Value = CBOCollectionDAL.GetServerDateTime().Date.AddMonths(-1);
				dtpToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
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

	private void Exportcsv_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (grdAllRecords.RowCount <= 0)
				{
					Interaction.MsgBox("No data to export", MsgBoxStyle.Critical);
					return;
				}
				if (ModUtlVariables.gObjUserInfo.ShopInfo.ShopID != 0)
				{
					string path = new ShopDeviceConfigDAL().getPath(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					if (Operators.CompareString(path, string.Empty, TextCompare: false) == 0)
					{
						SaveFileDialog saveFileDialog = new SaveFileDialog();
						saveFileDialog.AddExtension = true;
						saveFileDialog.DefaultExt = ".CSV";
						saveFileDialog.Filter = "CSV Files|*.CSV";
						if (saveFileDialog.ShowDialog() != DialogResult.OK)
						{
							return;
						}
						string fileName = saveFileDialog.FileName;
						if (fileName.Length <= 0)
						{
							return;
						}
						StringBuilder stringBuilder = new StringBuilder();
						StreamWriter streamWriter;
						if (!File.Exists(fileName))
						{
							streamWriter = new StreamWriter(fileName);
						}
						else
						{
							File.Delete(fileName);
							streamWriter = new StreamWriter(fileName);
						}
						StringBuilder stringBuilder2 = stringBuilder;
						object obj = "";
						int num = grdAllRecords.RootTable.Columns.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (grdAllRecords.RootTable.Columns[num2].Visible)
							{
								obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, grdAllRecords.RootTable.Columns[num2].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
							}
							num2++;
						}
						stringBuilder2.AppendLine(Conversions.ToString(obj));
						obj = ", ";
						int num5 = grdAllRecords.RootTable.ChildTables.Count - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							int num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							int num8 = grdAllRecords.RootTable.ChildTables[num6].Columns.Count - 1;
							int num9 = 0;
							while (true)
							{
								int num10 = num9;
								num4 = num8;
								if (num10 > num4)
								{
									break;
								}
								if (grdAllRecords.RootTable.ChildTables[num6].Columns[num9].Visible)
								{
									obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, Strings.Replace(grdAllRecords.RootTable.ChildTables[num6].Columns[num9].Caption, ",", "")), ", ");
								}
								num9++;
							}
							stringBuilder2.AppendLine(Conversions.ToString(obj));
							num6++;
						}
						int num11 = grdAllRecords.RowCount - 1;
						int num12 = 0;
						while (true)
						{
							int num13 = num12;
							int num4 = num11;
							if (num13 > num4)
							{
								break;
							}
							obj = "";
							int num14 = grdAllRecords.RootTable.Columns.Count - 1;
							int num15 = 0;
							while (true)
							{
								int num16 = num15;
								num4 = num14;
								if (num16 > num4)
								{
									break;
								}
								if (grdAllRecords.RootTable.Columns[num15].Visible)
								{
									obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, Strings.Replace(grdAllRecords.GetRow(num12).Cells[num15].Text, ",", "")), ", ");
								}
								num15++;
							}
							stringBuilder2.AppendLine(Conversions.ToString(obj));
							num12++;
						}
						stringBuilder2 = null;
						streamWriter.Write(stringBuilder.ToString());
						streamWriter.AutoFlush = true;
						streamWriter.Close();
						stringBuilder = null;
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
						return;
					}
					string path2 = new ShopDeviceConfigDAL().getPath(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
					path2 += "\\digiscale.csv";
					if (path2.Length <= 0)
					{
						return;
					}
					StringBuilder stringBuilder3 = new StringBuilder();
					StreamWriter streamWriter2;
					if (!File.Exists(path2))
					{
						streamWriter2 = new StreamWriter(path2);
					}
					else
					{
						File.Delete(path2);
						streamWriter2 = new StreamWriter(path2);
					}
					StringBuilder stringBuilder4 = stringBuilder3;
					object obj2 = "";
					int num17 = grdAllRecords.RootTable.Columns.Count - 1;
					int num18 = 0;
					while (true)
					{
						int num19 = num18;
						int num4 = num17;
						if (num19 > num4)
						{
							break;
						}
						if (grdAllRecords.RootTable.Columns[num18].Visible)
						{
							obj2 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj2, grdAllRecords.RootTable.Columns[num18].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
						}
						num18++;
					}
					stringBuilder4.AppendLine(Conversions.ToString(obj2));
					obj2 = ", ";
					int num20 = grdAllRecords.RootTable.ChildTables.Count - 1;
					int num21 = 0;
					while (true)
					{
						int num22 = num21;
						int num4 = num20;
						if (num22 > num4)
						{
							break;
						}
						int num23 = grdAllRecords.RootTable.ChildTables[num21].Columns.Count - 1;
						int num24 = 0;
						while (true)
						{
							int num25 = num24;
							num4 = num23;
							if (num25 > num4)
							{
								break;
							}
							if (grdAllRecords.RootTable.ChildTables[num21].Columns[num24].Visible)
							{
								obj2 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj2, Strings.Replace(grdAllRecords.RootTable.ChildTables[num21].Columns[num24].Caption, ",", "")), ", ");
							}
							num24++;
						}
						stringBuilder4.AppendLine(Conversions.ToString(obj2));
						num21++;
					}
					int num26 = grdAllRecords.RowCount - 1;
					int num27 = 0;
					while (true)
					{
						int num28 = num27;
						int num4 = num26;
						if (num28 > num4)
						{
							break;
						}
						obj2 = "";
						int num29 = grdAllRecords.RootTable.Columns.Count - 1;
						int num30 = 0;
						while (true)
						{
							int num31 = num30;
							num4 = num29;
							if (num31 > num4)
							{
								break;
							}
							if (grdAllRecords.RootTable.Columns[num30].Visible)
							{
								obj2 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj2, Strings.Replace(grdAllRecords.GetRow(num27).Cells[num30].Text, ",", "")), ", ");
							}
							num30++;
						}
						stringBuilder4.AppendLine(Conversions.ToString(obj2));
						num27++;
					}
					stringBuilder4 = null;
					streamWriter2.Write(stringBuilder3.ToString());
					streamWriter2.AutoFlush = true;
					streamWriter2.Close();
					stringBuilder3 = null;
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
					return;
				}
				SaveFileDialog saveFileDialog2 = new SaveFileDialog();
				saveFileDialog2.AddExtension = true;
				saveFileDialog2.DefaultExt = ".CSV";
				saveFileDialog2.Filter = "CSV Files|*.CSV";
				if (saveFileDialog2.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				string fileName2 = saveFileDialog2.FileName;
				if (fileName2.Length <= 0)
				{
					return;
				}
				StringBuilder stringBuilder5 = new StringBuilder();
				StreamWriter streamWriter3;
				if (!File.Exists(fileName2))
				{
					streamWriter3 = new StreamWriter(fileName2);
				}
				else
				{
					File.Delete(fileName2);
					streamWriter3 = new StreamWriter(fileName2);
				}
				StringBuilder stringBuilder6 = stringBuilder5;
				object obj3 = "";
				int num32 = grdAllRecords.RootTable.Columns.Count - 1;
				int num33 = 0;
				while (true)
				{
					int num34 = num33;
					int num4 = num32;
					if (num34 > num4)
					{
						break;
					}
					if (grdAllRecords.RootTable.Columns[num33].Visible)
					{
						obj3 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj3, grdAllRecords.RootTable.Columns[num33].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
					}
					num33++;
				}
				stringBuilder6.AppendLine(Conversions.ToString(obj3));
				obj3 = ", ";
				int num35 = grdAllRecords.RootTable.ChildTables.Count - 1;
				int num36 = 0;
				while (true)
				{
					int num37 = num36;
					int num4 = num35;
					if (num37 > num4)
					{
						break;
					}
					int num38 = grdAllRecords.RootTable.ChildTables[num36].Columns.Count - 1;
					int num39 = 0;
					while (true)
					{
						int num40 = num39;
						num4 = num38;
						if (num40 > num4)
						{
							break;
						}
						if (grdAllRecords.RootTable.ChildTables[num36].Columns[num39].Visible)
						{
							obj3 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj3, Strings.Replace(grdAllRecords.RootTable.ChildTables[num36].Columns[num39].Caption, ",", "")), ", ");
						}
						num39++;
					}
					stringBuilder6.AppendLine(Conversions.ToString(obj3));
					num36++;
				}
				int num41 = grdAllRecords.RowCount - 1;
				int num42 = 0;
				while (true)
				{
					int num43 = num42;
					int num4 = num41;
					if (num43 > num4)
					{
						break;
					}
					obj3 = "";
					int num44 = grdAllRecords.RootTable.Columns.Count - 1;
					int num45 = 0;
					while (true)
					{
						int num46 = num45;
						num4 = num44;
						if (num46 > num4)
						{
							break;
						}
						if (grdAllRecords.RootTable.Columns[num45].Visible)
						{
							obj3 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj3, Strings.Replace(grdAllRecords.GetRow(num42).Cells[num45].Text, ",", "")), ", ");
						}
						num45++;
					}
					stringBuilder6.AppendLine(Conversions.ToString(obj3));
					num42++;
				}
				stringBuilder6 = null;
				streamWriter3.Write(stringBuilder5.ToString());
				streamWriter3.AutoFlush = true;
				streamWriter3.Close();
				stringBuilder5 = null;
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (ex2.Message.Contains("Could not find a part of the path"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("The mentioned path on Shop Configuration screen to export file is not valid. Do you still want to export? ", MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes)
					{
						SaveFileDialog saveFileDialog3 = new SaveFileDialog();
						saveFileDialog3.AddExtension = true;
						saveFileDialog3.DefaultExt = ".CSV";
						saveFileDialog3.Filter = "CSV Files|*.CSV";
						if (saveFileDialog3.ShowDialog() == DialogResult.OK)
						{
							string fileName3 = saveFileDialog3.FileName;
							if (fileName3.Length > 0)
							{
								StringBuilder stringBuilder7 = new StringBuilder();
								StreamWriter streamWriter4;
								if (!File.Exists(fileName3))
								{
									streamWriter4 = new StreamWriter(fileName3);
								}
								else
								{
									File.Delete(fileName3);
									streamWriter4 = new StreamWriter(fileName3);
								}
								StringBuilder stringBuilder8 = stringBuilder7;
								object obj4 = "";
								int num47 = grdAllRecords.RootTable.Columns.Count - 1;
								int num48 = 0;
								while (true)
								{
									int num49 = num48;
									int num4 = num47;
									if (num49 > num4)
									{
										break;
									}
									if (grdAllRecords.RootTable.Columns[num48].Visible)
									{
										obj4 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj4, grdAllRecords.RootTable.Columns[num48].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
									}
									num48++;
								}
								stringBuilder8.AppendLine(Conversions.ToString(obj4));
								obj4 = ", ";
								int num50 = grdAllRecords.RootTable.ChildTables.Count - 1;
								int num51 = 0;
								while (true)
								{
									int num52 = num51;
									int num4 = num50;
									if (num52 > num4)
									{
										break;
									}
									int num53 = grdAllRecords.RootTable.ChildTables[num51].Columns.Count - 1;
									int num54 = 0;
									while (true)
									{
										int num55 = num54;
										num4 = num53;
										if (num55 > num4)
										{
											break;
										}
										if (grdAllRecords.RootTable.ChildTables[num51].Columns[num54].Visible)
										{
											obj4 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj4, Strings.Replace(grdAllRecords.RootTable.ChildTables[num51].Columns[num54].Caption, ",", "")), ", ");
										}
										num54++;
									}
									stringBuilder8.AppendLine(Conversions.ToString(obj4));
									num51++;
								}
								int num56 = grdAllRecords.RowCount - 1;
								int num57 = 0;
								while (true)
								{
									int num58 = num57;
									int num4 = num56;
									if (num58 > num4)
									{
										break;
									}
									obj4 = "";
									int num59 = grdAllRecords.RootTable.Columns.Count - 1;
									int num60 = 0;
									while (true)
									{
										int num61 = num60;
										num4 = num59;
										if (num61 > num4)
										{
											break;
										}
										if (grdAllRecords.RootTable.Columns[num60].Visible)
										{
											obj4 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj4, Strings.Replace(grdAllRecords.GetRow(num57).Cells[num60].Text, ",", "")), ", ");
										}
										num60++;
									}
									stringBuilder8.AppendLine(Conversions.ToString(obj4));
									num57++;
								}
								stringBuilder8 = null;
								streamWriter4.Write(stringBuilder7.ToString());
								streamWriter4.AutoFlush = true;
								streamWriter4.Close();
								stringBuilder7 = null;
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
							}
						}
					}
				}
				else if (ex2.Message.Contains("device is not ready"))
				{
					DialogResult dialogResult2 = DialogResult.Yes;
					dialogResult2 = ModUtlGlobalFunctions.ShowConfirmationMessage("The mentioned path on Shop Configuration screen to export file is not valid. Do you still want to export? ", MessageBoxDefaultButton.Button1);
					if (dialogResult2 == DialogResult.Yes)
					{
						SaveFileDialog saveFileDialog4 = new SaveFileDialog();
						saveFileDialog4.AddExtension = true;
						saveFileDialog4.DefaultExt = ".CSV";
						saveFileDialog4.Filter = "CSV Files|*.CSV";
						if (saveFileDialog4.ShowDialog() == DialogResult.OK)
						{
							string fileName4 = saveFileDialog4.FileName;
							if (fileName4.Length > 0)
							{
								StringBuilder stringBuilder9 = new StringBuilder();
								StreamWriter streamWriter5;
								if (!File.Exists(fileName4))
								{
									streamWriter5 = new StreamWriter(fileName4);
								}
								else
								{
									File.Delete(fileName4);
									streamWriter5 = new StreamWriter(fileName4);
								}
								StringBuilder stringBuilder10 = stringBuilder9;
								object obj5 = "";
								int num62 = grdAllRecords.RootTable.Columns.Count - 1;
								int num63 = 0;
								while (true)
								{
									int num64 = num63;
									int num4 = num62;
									if (num64 > num4)
									{
										break;
									}
									if (grdAllRecords.RootTable.Columns[num63].Visible)
									{
										obj5 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj5, grdAllRecords.RootTable.Columns[num63].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
									}
									num63++;
								}
								stringBuilder10.AppendLine(Conversions.ToString(obj5));
								obj5 = ", ";
								int num65 = grdAllRecords.RootTable.ChildTables.Count - 1;
								int num66 = 0;
								while (true)
								{
									int num67 = num66;
									int num4 = num65;
									if (num67 > num4)
									{
										break;
									}
									int num68 = grdAllRecords.RootTable.ChildTables[num66].Columns.Count - 1;
									int num69 = 0;
									while (true)
									{
										int num70 = num69;
										num4 = num68;
										if (num70 > num4)
										{
											break;
										}
										if (grdAllRecords.RootTable.ChildTables[num66].Columns[num69].Visible)
										{
											obj5 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj5, Strings.Replace(grdAllRecords.RootTable.ChildTables[num66].Columns[num69].Caption, ",", "")), ", ");
										}
										num69++;
									}
									stringBuilder10.AppendLine(Conversions.ToString(obj5));
									num66++;
								}
								int num71 = grdAllRecords.RowCount - 1;
								int num72 = 0;
								while (true)
								{
									int num73 = num72;
									int num4 = num71;
									if (num73 > num4)
									{
										break;
									}
									obj5 = "";
									int num74 = grdAllRecords.RootTable.Columns.Count - 1;
									int num75 = 0;
									while (true)
									{
										int num76 = num75;
										num4 = num74;
										if (num76 > num4)
										{
											break;
										}
										if (grdAllRecords.RootTable.Columns[num75].Visible)
										{
											obj5 = Operators.ConcatenateObject(Operators.ConcatenateObject(obj5, Strings.Replace(grdAllRecords.GetRow(num72).Cells[num75].Text, ",", "")), ", ");
										}
										num75++;
									}
									stringBuilder10.AppendLine(Conversions.ToString(obj5));
									num72++;
								}
								stringBuilder10 = null;
								streamWriter5.Write(stringBuilder9.ToString());
								streamWriter5.AutoFlush = true;
								streamWriter5.Close();
								stringBuilder9 = null;
								ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
							}
						}
					}
				}
				else
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				}
				ProjectData.ClearProjectError();
			}
		}
	}
}
