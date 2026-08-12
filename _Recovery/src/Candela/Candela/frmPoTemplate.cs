using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPoTemplate : Form, IGeneral
{
	public enum EnumGrid
	{
		GrnTemplateId,
		ProductItemId,
		ProductCode,
		ProductName,
		Color,
		Size,
		CurrentRetailPrice,
		Qty,
		Foc,
		TotalQty,
		MRP,
		TP,
		Amount,
		DiscPercent,
		TOffer,
		DiscAmt,
		AmtAfterDisc,
		GstPercentTP,
		GstTpAmt,
		GstPercentMRP,
		GstMrpAmt,
		GstSuggested,
		AmtAfterGst,
		SecondDiscPercent,
		SecondTOffer,
		SecondDiscAmt,
		AmtAfterSecondDisc,
		FocGstPercent,
		FocGstTPAmt,
		FocGstMrpAmt,
		FocGstSuggested,
		FocGstAmt,
		Net,
		NetCost,
		TemplateDate,
		Active
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabPoTemplate")]
	private TabControl _TabPoTemplate;

	[AccessedThroughProperty("TabPgTemplate")]
	private TabPage _TabPgTemplate;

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

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("TabPgConfiguration")]
	private TabPage _TabPgConfiguration;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("lblFindProduct")]
	private Label _lblFindProduct;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	private NameValueCollection mobjControlList;

	private PoTemplate objModel;

	private List<PoTemplate> lstPoTemplate;

	internal virtual TabControl TabPoTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPoTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPoTemplate = value;
		}
	}

	internal virtual TabPage TabPgTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgTemplate = value;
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

	internal virtual TabPage TabPgConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgConfiguration = value;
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

	internal virtual uiCtrlProductCode UiCtrlProductCode1
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlProductCode1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlProductCode1 = value;
		}
	}

	internal virtual Label lblFindProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFindProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFindProduct = value;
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

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmPoTemplate()
	{
		base.FormClosing += frmPoTemplate_FormClosing;
		base.KeyDown += frmPoTemplate_KeyDown;
		base.Load += frmPoTemplate_Load;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPoTemplate));
		this.TabPoTemplate = new System.Windows.Forms.TabControl();
		this.TabPgTemplate = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.TabPgConfiguration = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.lblFindProduct = new System.Windows.Forms.Label();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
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
		this.Button1 = new System.Windows.Forms.Button();
		this.TabPoTemplate.SuspendLayout();
		this.TabPgTemplate.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPgConfiguration.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabPoTemplate.Controls.Add(this.TabPgTemplate);
		this.TabPoTemplate.Controls.Add(this.TabPgConfiguration);
		resources.ApplyResources(this.TabPoTemplate, "TabPoTemplate");
		this.TabPoTemplate.Name = "TabPoTemplate";
		this.TabPoTemplate.SelectedIndex = 0;
		this.TabPgTemplate.Controls.Add(this.GroupBox3);
		resources.ApplyResources(this.TabPgTemplate, "TabPgTemplate");
		this.TabPgTemplate.Name = "TabPgTemplate";
		this.TabPgTemplate.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.Button1);
		this.GroupBox3.Controls.Add(this.btnGenerateReport);
		this.GroupBox3.Controls.Add(this.ctrlProductSelection);
		resources.ApplyResources(this.GroupBox3, "GroupBox3");
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.GroupBox3.Name = "GroupBox3";
		this.GroupBox3.TabStop = false;
		resources.ApplyResources(this.btnGenerateReport, "btnGenerateReport");
		this.btnGenerateReport.Name = "btnGenerateReport";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		resources.ApplyResources(this.ctrlProductSelection, "ctrlProductSelection");
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.TabPgConfiguration.Controls.Add(this.GroupBox1);
		resources.ApplyResources(this.TabPgConfiguration, "TabPgConfiguration");
		this.TabPgConfiguration.Name = "TabPgConfiguration";
		this.TabPgConfiguration.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox1.Controls.Add(this.lblFindProduct);
		this.GroupBox1.Controls.Add(this.UiCtrlProductCode1);
		this.GroupBox1.Controls.Add(this.grdAllRecords);
		resources.ApplyResources(this.GroupBox1, "GroupBox1");
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		this.GroupBox1.Name = "GroupBox1";
		this.GroupBox1.TabStop = false;
		resources.ApplyResources(this.UiCtrlGridBar1, "UiCtrlGridBar1");
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		resources.ApplyResources(this.grdAllRecords, "grdAllRecords");
		this.grdAllRecords.Name = "grdAllRecords";
		resources.ApplyResources(this.lblFindProduct, "lblFindProduct");
		this.lblFindProduct.Name = "lblFindProduct";
		this.UiCtrlProductCode1.AllowHold = true;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		resources.ApplyResources(this.UiCtrlProductCode1, "UiCtrlProductCode1");
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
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
		resources.ApplyResources(this.Panel1, "Panel1");
		this.Panel1.Name = "Panel1";
		resources.ApplyResources(this.btnExit, "btnExit");
		this.btnExit.Name = "btnExit";
		this.btnExit.Tag = "HideText";
		this.btnExit.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnFirst, "btnFirst");
		this.btnFirst.Name = "btnFirst";
		this.btnFirst.Tag = "HideText";
		this.btnFirst.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnCancel, "btnCancel");
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Tag = "HideText";
		this.btnCancel.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnPrevious, "btnPrevious");
		this.btnPrevious.Name = "btnPrevious";
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnDelete, "btnDelete");
		this.btnDelete.Name = "btnDelete";
		this.btnDelete.Tag = "HideText";
		this.btnDelete.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnNext, "btnNext");
		this.btnNext.Name = "btnNext";
		this.btnNext.Tag = "HideText";
		this.btnNext.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnUpdate, "btnUpdate");
		this.btnUpdate.Name = "btnUpdate";
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnLast, "btnLast");
		this.btnLast.Name = "btnLast";
		this.btnLast.Tag = "HideText";
		this.btnLast.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnSave, "btnSave");
		this.btnSave.Name = "btnSave";
		this.btnSave.Tag = "HideText";
		this.btnSave.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.btnNew, "btnNew");
		this.btnNew.Name = "btnNew";
		this.btnNew.Tag = "HideText";
		this.btnNew.UseVisualStyleBackColor = true;
		resources.ApplyResources(this.Button1, "Button1");
		this.Button1.Name = "Button1";
		this.Button1.UseVisualStyleBackColor = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		resources.ApplyResources(this, "$this");
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPoTemplate);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPoTemplate";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabPoTemplate.ResumeLayout(false);
		this.TabPgTemplate.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.TabPgConfiguration.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.AutoSizeColumns();
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				if ((column.DataTypeCode == TypeCode.Int32) | (column.DataTypeCode == TypeCode.Double) | (column.DataTypeCode == TypeCode.Decimal))
				{
					column.FormatString = "N";
					column.HeaderAlignment = TextAlignment.Far;
					column.TextAlignment = TextAlignment.Far;
					column.TotalFormatString = "N";
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "CurrentRetailPrice", TextCompare: false) == 0)
					{
						column.EditType = EditType.NoEdit;
					}
					else
					{
						column.AggregateFunction = AggregateFunction.Sum;
						if ((column.Index == 9) | (column.Index == 15) | (column.Index == 12) | (column.Index == 16) | (column.Index == 22) | (column.Index == 26) | (column.Index == 29) | (column.Index == 28) | (column.Index == 20) | (column.Index == 18) | (column.Index == 32) | (column.Index == 25) | (column.Index == 31) | (column.Index == 32) | (column.Index == 33))
						{
							column.EditType = EditType.NoEdit;
						}
						else
						{
							column.CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
						}
					}
				}
				else
				{
					column.EditType = EditType.NoEdit;
				}
				if (column.EditType == EditType.NoEdit)
				{
					column.FilterEditType = FilterEditType.TextBox;
				}
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "GrnTemplateId", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, "ProductItemId", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, EnumGrid.Active.ToString(), TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Key, EnumGrid.TemplateDate.ToString(), TextCompare: false) == 0))
				{
					column.Visible = false;
				}
			}
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			if (dataTable != null)
			{
				DataTable dataTable2 = dataTable;
				dataTable2.Columns[9].Expression = "[" + EnumGrid.Qty.ToString() + "]+[" + EnumGrid.Foc.ToString() + "]";
				dataTable2.Columns[12].Expression = "[" + EnumGrid.TP.ToString() + "]*[" + EnumGrid.Qty.ToString() + "]";
				dataTable2.Columns[15].Expression = "(([" + EnumGrid.Amount.ToString() + "]*[" + EnumGrid.DiscPercent.ToString() + "])/100)+[" + EnumGrid.TOffer.ToString() + "]";
				dataTable2.Columns[16].Expression = "[" + EnumGrid.Amount.ToString() + "]-[" + EnumGrid.DiscAmt.ToString() + "]";
				dataTable2.Columns[18].Expression = "([" + EnumGrid.AmtAfterDisc.ToString() + "]*[" + EnumGrid.GstPercentTP.ToString() + "])/100";
				dataTable2.Columns[20].Expression = "(([" + EnumGrid.MRP.ToString() + "]*[" + EnumGrid.GstPercentMRP.ToString() + "])/100)*[" + EnumGrid.Qty.ToString() + "]";
				dataTable2.Columns[22].Expression = "[" + EnumGrid.AmtAfterDisc.ToString() + "]+[" + EnumGrid.GstMrpAmt.ToString() + "]+[" + EnumGrid.GstTpAmt.ToString() + "]+[" + EnumGrid.GstSuggested.ToString() + "]";
				dataTable2.Columns[25].Expression = "(([" + EnumGrid.AmtAfterGst.ToString() + "]*[" + EnumGrid.SecondDiscPercent.ToString() + "])/100)+[" + EnumGrid.SecondTOffer.ToString() + "]";
				dataTable2.Columns[26].Expression = "[" + EnumGrid.AmtAfterGst.ToString() + "]-[" + EnumGrid.SecondDiscAmt.ToString() + "]";
				dataTable2.Columns[28].Expression = "(([" + EnumGrid.TP.ToString() + "]*[" + EnumGrid.FocGstPercent.ToString() + "])/100)*[" + EnumGrid.Foc.ToString() + "]";
				dataTable2.Columns[29].Expression = "(([" + EnumGrid.MRP.ToString() + "]*[" + EnumGrid.FocGstPercent.ToString() + "])/100)*[" + EnumGrid.Foc.ToString() + "]";
				dataTable2.Columns[31].Expression = "[" + EnumGrid.FocGstMrpAmt.ToString() + "]+[" + EnumGrid.FocGstTPAmt.ToString() + "]+[" + EnumGrid.FocGstSuggested.ToString() + "]";
				dataTable2.Columns[32].Expression = "[" + EnumGrid.AmtAfterSecondDisc.ToString() + "]+[" + EnumGrid.FocGstAmt.ToString() + "]";
				dataTable2.Columns[33].Expression = "iif([" + EnumGrid.TotalQty.ToString() + "]=0,0,[" + EnumGrid.Net.ToString() + "]/[" + EnumGrid.TotalQty.ToString() + "])";
				dataTable2 = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
			if (Mode != global::Utility.Utility.EnumDataMode.Disabled)
			{
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				btnCancel.Enabled = true;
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
		checked
		{
			try
			{
				List<PoTemplate> list = new List<PoTemplate>();
				DataTable dataTable = new DataTable();
				dataTable = ((DataTable)grdAllRecords.DataSource).GetChanges();
				if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
				{
					int num = dataTable.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						objModel = new PoTemplate();
						PoTemplate poTemplate = objModel;
						poTemplate.GrnTemplateId = Conversions.ToInteger(dataTable.Rows[num2][0]);
						poTemplate.ProductItemId = Conversions.ToInteger(dataTable.Rows[num2][1]);
						poTemplate.CurrentRetailPrice = Conversions.ToDouble(dataTable.Rows[num2][6]);
						poTemplate.Qty = Conversions.ToDouble(dataTable.Rows[num2][7]);
						poTemplate.Foc = Conversions.ToDouble(dataTable.Rows[num2][8]);
						poTemplate.MRP = Conversions.ToDouble(dataTable.Rows[num2][10]);
						poTemplate.TP = Conversions.ToDouble(dataTable.Rows[num2][11]);
						poTemplate.DiscPercent = Conversions.ToDouble(dataTable.Rows[num2][13]);
						poTemplate.TOffer = Conversions.ToDouble(dataTable.Rows[num2][14]);
						poTemplate.GstPercentTP = Conversions.ToDouble(dataTable.Rows[num2][17]);
						poTemplate.GstPercentMRP = Conversions.ToDouble(dataTable.Rows[num2][19]);
						poTemplate.GstSuggested = Conversions.ToDouble(dataTable.Rows[num2][21]);
						poTemplate.SecondDiscPercent = Conversions.ToDouble(dataTable.Rows[num2][13]);
						poTemplate.SecondTOffer = Conversions.ToDouble(dataTable.Rows[num2][24]);
						poTemplate.FocGstPercent = Conversions.ToDouble(dataTable.Rows[num2][27]);
						poTemplate.FocGstSuggested = Conversions.ToDouble(dataTable.Rows[num2][30]);
						poTemplate.NetCost = Conversions.ToDouble(dataTable.Rows[num2][33]);
						poTemplate = null;
						list.Add(objModel);
						num2++;
					}
				}
				lstPoTemplate = list;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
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
			if ((grdAllRecords.RowCount <= 0 || ((DataTable)grdAllRecords.DataSource).GetChanges() == null || ((DataTable)grdAllRecords.DataSource).GetChanges().Rows.Count <= 0 || ModUtlGlobalFunctions.ShowConfirmationMessage("You have few modified records, do you want to clear existing data?", MessageBoxDefaultButton.Button1) == DialogResult.Yes) && 0 == 0)
			{
				grdAllRecords.DataSource = new PoTemplateDal().GetRecords(ctrlProductSelection.WhereString.ToString());
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				ApplyGridSettings();
				Application.DoEvents();
				if (grdAllRecords.RowCount <= 0)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
					ModUtlGlobalFunctions.ShowInformationMessage("No record found");
					return;
				}
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				Application.DoEvents();
				TabPoTemplate.SelectTab(TabPgConfiguration);
				Application.DoEvents();
			}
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			FillModel();
			if (lstPoTemplate.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("No changes found to update");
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

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (!IsValidate())
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
		try
		{
			if (((IsValidate() && ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want update?", MessageBoxDefaultButton.Button1) == DialogResult.Yes) ? true : false) && new PoTemplateDal().AddPotemplate(lstPoTemplate))
			{
				((DataTable)grdAllRecords.DataSource).AcceptChanges();
				ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(lstPoTemplate.Count) + " Record saved successfully");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmPoTemplate_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			if ((grdAllRecords.RowCount > 0 && ((DataTable)grdAllRecords.DataSource).GetChanges() != null && ((DataTable)grdAllRecords.DataSource).GetChanges().Rows.Count > 0 && ModUtlGlobalFunctions.ShowConfirmationMessage("You have few modified records, do you want to close the form?", MessageBoxDefaultButton.Button1) != DialogResult.Yes) ? true : false)
			{
				e.Cancel = true;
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

	private void frmPoTemplate_KeyDown(object sender, KeyEventArgs e)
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
					Update1();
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
			else if (!(e.Control & (e.KeyCode == Keys.E)) && (e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
		}
	}

	private void frmPoTemplate_Load(object sender, EventArgs e)
	{
		try
		{
			UiCtrlProductCode1.Visible = false;
			ctrlProductSelection.ConfigureControl();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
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
			if (ctrlProductSelection.lstLineItems.ListItem.SelectedItems.Count <= 0)
			{
				throw new Exception("Please select atleast one line item");
			}
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			GetAllRecords(ctrlProductSelection.WhereString.ToString());
			Application.DoEvents();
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
			Cursor = Cursors.Default;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			string notesDetails = "100*20|50*12|1000*2|1*13|";
			MyProject.Forms.frmCashFlowNotesEntry.NotesDetails = notesDetails;
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmCashFlowNotesEntry, MyProject.Forms.frmCashFlowNotesEntry.ToString(), Name.ToString());
			MyProject.Forms.frmCashFlowNotesEntry.ShowDialog();
			notesDetails = MyProject.Forms.frmCashFlowNotesEntry.NotesDetails.ToString();
			Interaction.MsgBox(MyProject.Forms.frmCashFlowNotesEntry.NotesDetails.ToString());
			Interaction.MsgBox(MyProject.Forms.frmCashFlowNotesEntry.Amount.ToString());
			MyProject.Forms.frmCashFlowNotesEntry.NotesDetails = notesDetails;
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmCashFlowNotesEntry, MyProject.Forms.frmCashFlowNotesEntry.ToString(), Name.ToString());
			MyProject.Forms.frmCashFlowNotesEntry.ShowDialog();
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
