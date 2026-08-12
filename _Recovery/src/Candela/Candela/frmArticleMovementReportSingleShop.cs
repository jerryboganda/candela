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
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmArticleMovementReportSingleShop : Form, IGeneral
{
	private enum GridCol
	{
		colProductItemID,
		colProductNumber,
		ColProductCode,
		ColProductName,
		ColSize,
		ColColor,
		colOpeningBalance,
		colOpeningAmount,
		colOpeningbAmount,
		colPrice,
		colCostPrice,
		colStockIn,
		colStockInAmount,
		colStockInbAmount,
		ColStockOut,
		colStockoutAmount,
		colStockoutbAmount,
		colSales,
		colSalesAmount,
		colSalesbAmount,
		colSalesReturn,
		colSalesReturnAmount,
		colSalesReturnbAmount,
		colNetSales,
		colNetSalesAmount,
		colNetSalesbAmount,
		colProductionIn,
		colProductionInAmount,
		colProductionInbAmount,
		colProductionOut,
		colProductionOutAmount,
		colProductionOutbAmount,
		colPhysical,
		colPhysicalAmount,
		colPhysicalbAmount,
		colPriceChange,
		colRateChange,
		colClosingBalance,
		colClosingAmount,
		colClosingbAmount
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("UitabControl")]
	private TabControl _UitabControl;

	[AccessedThroughProperty("tabCriteria")]
	private TabPage _tabCriteria;

	[AccessedThroughProperty("btnGenerateButton")]
	private Button _btnGenerateButton;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("UilstShop")]
	private uiListControl _UilstShop;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("GroupBox9")]
	private GroupBox _GroupBox9;

	[AccessedThroughProperty("dtToDate")]
	private DateTimePicker _dtToDate;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("dtFromDate")]
	private DateTimePicker _dtFromDate;

	[AccessedThroughProperty("GroupBox10")]
	private GroupBox _GroupBox10;

	[AccessedThroughProperty("uiReportCriteria")]
	private uiCtrlReportCriteria _uiReportCriteria;

	[AccessedThroughProperty("tabResult")]
	private TabPage _tabResult;

	[AccessedThroughProperty("GroupBox11")]
	private GroupBox _GroupBox11;

	[AccessedThroughProperty("GroupBox14")]
	private GroupBox _GroupBox14;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("optBoth")]
	private RadioButton _optBoth;

	[AccessedThroughProperty("optAmount")]
	private RadioButton _optAmount;

	[AccessedThroughProperty("optQuantity")]
	private RadioButton _optQuantity;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("optBothView")]
	private RadioButton _optBothView;

	[AccessedThroughProperty("optCost")]
	private RadioButton _optCost;

	[AccessedThroughProperty("optRetail")]
	private RadioButton _optRetail;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("optSummary")]
	private RadioButton _optSummary;

	[AccessedThroughProperty("optProductDetail")]
	private RadioButton _optProductDetail;

	private NameValueCollection mobjControlList;

	private string strQry;

	private string strShopIDs;

	private string strSalePersonIDs;

	internal virtual TabControl UitabControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _UitabControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UitabControl = value;
		}
	}

	internal virtual TabPage tabCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabCriteria = value;
		}
	}

	internal virtual Button btnGenerateButton
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateButton_Click;
			if (_btnGenerateButton != null)
			{
				_btnGenerateButton.Click -= value2;
			}
			_btnGenerateButton = value;
			if (_btnGenerateButton != null)
			{
				_btnGenerateButton.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual uiListControl UilstShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _UilstShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UilstShop = value;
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

	internal virtual DateTimePicker dtToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtToDate = value;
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

	internal virtual DateTimePicker dtFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtFromDate = value;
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

	internal virtual uiCtrlReportCriteria uiReportCriteria
	{
		[DebuggerNonUserCode]
		get
		{
			return _uiReportCriteria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_uiReportCriteria = value;
		}
	}

	internal virtual TabPage tabResult
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabResult;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabResult = value;
		}
	}

	internal virtual GroupBox GroupBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox11 = value;
		}
	}

	internal virtual GroupBox GroupBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox14 = value;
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

	internal virtual RadioButton optBoth
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBoth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optBoth_CheckedChanged;
			if (_optBoth != null)
			{
				_optBoth.CheckedChanged -= value2;
			}
			_optBoth = value;
			if (_optBoth != null)
			{
				_optBoth.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optAmount
	{
		[DebuggerNonUserCode]
		get
		{
			return _optAmount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_optAmount != null)
			{
				_optAmount.CheckedChanged -= value2;
			}
			_optAmount = value;
			if (_optAmount != null)
			{
				_optAmount.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optQuantity
	{
		[DebuggerNonUserCode]
		get
		{
			return _optQuantity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optQuantity_CheckedChanged;
			if (_optQuantity != null)
			{
				_optQuantity.CheckedChanged -= value2;
			}
			_optQuantity = value;
			if (_optQuantity != null)
			{
				_optQuantity.CheckedChanged += value2;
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

	internal virtual RadioButton optBothView
	{
		[DebuggerNonUserCode]
		get
		{
			return _optBothView;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optBoth_CheckedChanged;
			if (_optBothView != null)
			{
				_optBothView.CheckedChanged -= value2;
			}
			_optBothView = value;
			if (_optBothView != null)
			{
				_optBothView.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optCost
	{
		[DebuggerNonUserCode]
		get
		{
			return _optCost;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_optCost != null)
			{
				_optCost.CheckedChanged -= value2;
			}
			_optCost = value;
			if (_optCost != null)
			{
				_optCost.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton optRetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optRetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optQuantity_CheckedChanged;
			if (_optRetail != null)
			{
				_optRetail.CheckedChanged -= value2;
			}
			_optRetail = value;
			if (_optRetail != null)
			{
				_optRetail.CheckedChanged += value2;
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

	internal virtual RadioButton optSummary
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSummary;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSummary = value;
		}
	}

	internal virtual RadioButton optProductDetail
	{
		[DebuggerNonUserCode]
		get
		{
			return _optProductDetail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optProductDetail = value;
		}
	}

	public frmArticleMovementReportSingleShop()
	{
		base.KeyDown += frmArticleMovementReportSingleShop_KeyDown;
		base.Load += frmArticleMovementReportSingleShop_Load;
		base.Resize += frmArticleMovementReportSingleShop_Resize;
		__ENCAddToList(this);
		strQry = string.Empty;
		strShopIDs = string.Empty;
		strSalePersonIDs = string.Empty;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmArticleMovementReportSingleShop));
		this.UitabControl = new System.Windows.Forms.TabControl();
		this.tabCriteria = new System.Windows.Forms.TabPage();
		this.btnGenerateButton = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.UilstShop = new Candela.uiListControl();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.optSummary = new System.Windows.Forms.RadioButton();
		this.optProductDetail = new System.Windows.Forms.RadioButton();
		this.GroupBox9 = new System.Windows.Forms.GroupBox();
		this.dtToDate = new System.Windows.Forms.DateTimePicker();
		this.Label2 = new System.Windows.Forms.Label();
		this.dtFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox10 = new System.Windows.Forms.GroupBox();
		this.uiReportCriteria = new Candela.uiCtrlReportCriteria();
		this.tabResult = new System.Windows.Forms.TabPage();
		this.GroupBox11 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.optBothView = new System.Windows.Forms.RadioButton();
		this.optCost = new System.Windows.Forms.RadioButton();
		this.optRetail = new System.Windows.Forms.RadioButton();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox14 = new System.Windows.Forms.GroupBox();
		this.optBoth = new System.Windows.Forms.RadioButton();
		this.optAmount = new System.Windows.Forms.RadioButton();
		this.optQuantity = new System.Windows.Forms.RadioButton();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.UitabControl.SuspendLayout();
		this.tabCriteria.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox7.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.GroupBox9.SuspendLayout();
		this.GroupBox10.SuspendLayout();
		this.tabResult.SuspendLayout();
		this.GroupBox11.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox14.SuspendLayout();
		this.SuspendLayout();
		this.UitabControl.Controls.Add(this.tabCriteria);
		this.UitabControl.Controls.Add(this.tabResult);
		System.Windows.Forms.TabControl uitabControl = this.UitabControl;
		System.Drawing.Point location = new System.Drawing.Point(9, 9);
		uitabControl.Location = location;
		System.Windows.Forms.TabControl uitabControl2 = this.UitabControl;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		uitabControl2.Margin = margin;
		this.UitabControl.Name = "UitabControl";
		System.Windows.Forms.TabControl uitabControl3 = this.UitabControl;
		location = new System.Drawing.Point(0, 0);
		uitabControl3.Padding = location;
		this.UitabControl.SelectedIndex = 0;
		System.Windows.Forms.TabControl uitabControl4 = this.UitabControl;
		System.Drawing.Size size = new System.Drawing.Size(1028, 529);
		uitabControl4.Size = size;
		this.UitabControl.TabIndex = 12;
		this.tabCriteria.Controls.Add(this.btnGenerateButton);
		this.tabCriteria.Controls.Add(this.GroupBox5);
		this.tabCriteria.Controls.Add(this.GroupBox7);
		this.tabCriteria.Controls.Add(this.GroupBox10);
		System.Windows.Forms.TabPage tabPage = this.tabCriteria;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.tabCriteria;
		margin = new System.Windows.Forms.Padding(0);
		tabPage2.Margin = margin;
		this.tabCriteria.Name = "tabCriteria";
		System.Windows.Forms.TabPage tabPage3 = this.tabCriteria;
		size = new System.Drawing.Size(1020, 503);
		tabPage3.Size = size;
		this.tabCriteria.TabIndex = 0;
		this.tabCriteria.Text = "Criteria";
		this.tabCriteria.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnGenerateButton;
		location = new System.Drawing.Point(777, 461);
		button.Location = location;
		this.btnGenerateButton.Name = "btnGenerateButton";
		System.Windows.Forms.Button button2 = this.btnGenerateButton;
		size = new System.Drawing.Size(233, 39);
		button2.Size = size;
		this.btnGenerateButton.TabIndex = 5;
		this.btnGenerateButton.Text = "Generate Report >>>>>>";
		this.btnGenerateButton.UseVisualStyleBackColor = true;
		this.GroupBox5.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox5.Controls.Add(this.UilstShop);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox5;
		location = new System.Drawing.Point(776, 6);
		groupBox.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox5;
		size = new System.Drawing.Size(237, 450);
		groupBox2.Size = size;
		this.GroupBox5.TabIndex = 1;
		this.GroupBox5.TabStop = false;
		this.UilstShop.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.UilstShop.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.UilstShop.BackColor = System.Drawing.Color.Transparent;
		this.UilstShop.HeadingLabelName = null;
		this.UilstShop.HeadingText = "Shop Info";
		Candela.uiListControl uilstShop = this.UilstShop;
		location = new System.Drawing.Point(6, 8);
		uilstShop.Location = location;
		this.UilstShop.Name = "UilstShop";
		this.UilstShop.ShowAddNewButton = false;
		this.UilstShop.ShowMagnifierButton = false;
		this.UilstShop.ShowNoCheck = false;
		this.UilstShop.ShowResetAllButton = false;
		Candela.uiListControl uilstShop2 = this.UilstShop;
		size = new System.Drawing.Size(225, 428);
		uilstShop2.Size = size;
		this.UilstShop.TabIndex = 0;
		this.UilstShop.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.GroupBox7.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox7.Controls.Add(this.GroupBox3);
		this.GroupBox7.Controls.Add(this.GroupBox9);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox7;
		location = new System.Drawing.Point(5, 6);
		groupBox3.Location = location;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox7;
		size = new System.Drawing.Size(765, 64);
		groupBox4.Size = size;
		this.GroupBox7.TabIndex = 0;
		this.GroupBox7.TabStop = false;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.optSummary);
		this.GroupBox3.Controls.Add(this.optProductDetail);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(265, 9);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(216, 45);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 5;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Report Type";
		this.optSummary.AutoSize = true;
		this.optSummary.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton = this.optSummary;
		location = new System.Drawing.Point(126, 19);
		radioButton.Location = location;
		this.optSummary.Name = "optSummary";
		System.Windows.Forms.RadioButton radioButton2 = this.optSummary;
		size = new System.Drawing.Size(81, 17);
		radioButton2.Size = size;
		this.optSummary.TabIndex = 1;
		this.optSummary.Text = "Summary";
		this.optSummary.UseVisualStyleBackColor = true;
		this.optProductDetail.AutoSize = true;
		this.optProductDetail.Checked = true;
		this.optProductDetail.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton3 = this.optProductDetail;
		location = new System.Drawing.Point(15, 19);
		radioButton3.Location = location;
		this.optProductDetail.Name = "optProductDetail";
		System.Windows.Forms.RadioButton radioButton4 = this.optProductDetail;
		size = new System.Drawing.Size(105, 17);
		radioButton4.Size = size;
		this.optProductDetail.TabIndex = 0;
		this.optProductDetail.TabStop = true;
		this.optProductDetail.Text = "Product Detail";
		this.optProductDetail.UseVisualStyleBackColor = true;
		this.GroupBox9.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox9.Controls.Add(this.dtToDate);
		this.GroupBox9.Controls.Add(this.Label2);
		this.GroupBox9.Controls.Add(this.dtFromDate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox9;
		location = new System.Drawing.Point(9, 9);
		groupBox7.Location = location;
		this.GroupBox9.Name = "GroupBox9";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox9;
		size = new System.Drawing.Size(250, 43);
		groupBox8.Size = size;
		this.GroupBox9.TabIndex = 0;
		this.GroupBox9.TabStop = false;
		this.GroupBox9.Text = "Date Range";
		this.dtToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtToDate;
		location = new System.Drawing.Point(123, 17);
		dateTimePicker.Location = location;
		this.dtToDate.Name = "dtToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtToDate;
		size = new System.Drawing.Size(118, 20);
		dateTimePicker2.Size = size;
		this.dtToDate.TabIndex = 2;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtToDate;
		System.DateTime value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker3.Value = value;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(106, 16);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "_";
		this.dtFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker4.Location = location;
		this.dtFromDate.Name = "dtFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtFromDate;
		size = new System.Drawing.Size(96, 20);
		dateTimePicker5.Size = size;
		this.dtFromDate.TabIndex = 0;
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtFromDate;
		value = new System.DateTime(2009, 1, 6, 0, 0, 0, 0);
		dateTimePicker6.Value = value;
		this.GroupBox10.Controls.Add(this.uiReportCriteria);
		this.GroupBox10.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox10;
		location = new System.Drawing.Point(5, 76);
		groupBox9.Location = location;
		this.GroupBox10.Name = "GroupBox10";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox10;
		size = new System.Drawing.Size(767, 424);
		groupBox10.Size = size;
		this.GroupBox10.TabIndex = 2;
		this.GroupBox10.TabStop = false;
		this.uiReportCriteria.BackColor = System.Drawing.Color.Transparent;
		this.uiReportCriteria.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Candela.uiCtrlReportCriteria obj = this.uiReportCriteria;
		location = new System.Drawing.Point(6, 19);
		obj.Location = location;
		this.uiReportCriteria.Name = "uiReportCriteria";
		Candela.uiCtrlReportCriteria obj2 = this.uiReportCriteria;
		size = new System.Drawing.Size(752, 399);
		obj2.Size = size;
		this.uiReportCriteria.TabIndex = 0;
		this.tabResult.Controls.Add(this.GroupBox11);
		System.Windows.Forms.TabPage tabPage4 = this.tabResult;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.tabResult.Name = "tabResult";
		System.Windows.Forms.TabPage tabPage5 = this.tabResult;
		size = new System.Drawing.Size(1020, 503);
		tabPage5.Size = size;
		this.tabResult.TabIndex = 1;
		this.tabResult.Text = "Result";
		this.tabResult.UseVisualStyleBackColor = true;
		this.GroupBox11.Controls.Add(this.GroupBox1);
		this.GroupBox11.Controls.Add(this.grdAllRecords);
		this.GroupBox11.Controls.Add(this.GroupBox14);
		this.GroupBox11.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox11.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox11;
		location = new System.Drawing.Point(3, 3);
		groupBox11.Location = location;
		this.GroupBox11.Name = "GroupBox11";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox11;
		size = new System.Drawing.Size(1011, 529);
		groupBox12.Size = size;
		this.GroupBox11.TabIndex = 0;
		this.GroupBox11.TabStop = false;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.optBothView);
		this.GroupBox1.Controls.Add(this.optCost);
		this.GroupBox1.Controls.Add(this.optRetail);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox1;
		location = new System.Drawing.Point(264, 53);
		groupBox13.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox1;
		size = new System.Drawing.Size(216, 45);
		groupBox14.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "View Option";
		this.optBothView.AutoSize = true;
		this.optBothView.Checked = true;
		this.optBothView.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton5 = this.optBothView;
		location = new System.Drawing.Point(153, 19);
		radioButton5.Location = location;
		this.optBothView.Name = "optBothView";
		System.Windows.Forms.RadioButton radioButton6 = this.optBothView;
		size = new System.Drawing.Size(51, 17);
		radioButton6.Size = size;
		this.optBothView.TabIndex = 2;
		this.optBothView.TabStop = true;
		this.optBothView.Text = "Both";
		this.optBothView.UseVisualStyleBackColor = true;
		this.optCost.AutoSize = true;
		this.optCost.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton7 = this.optCost;
		location = new System.Drawing.Point(87, 19);
		radioButton7.Location = location;
		this.optCost.Name = "optCost";
		System.Windows.Forms.RadioButton radioButton8 = this.optCost;
		size = new System.Drawing.Size(51, 17);
		radioButton8.Size = size;
		this.optCost.TabIndex = 1;
		this.optCost.Text = "Cost";
		this.optCost.UseVisualStyleBackColor = true;
		this.optRetail.AutoSize = true;
		this.optRetail.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton9 = this.optRetail;
		location = new System.Drawing.Point(15, 19);
		radioButton9.Location = location;
		this.optRetail.Name = "optRetail";
		System.Windows.Forms.RadioButton radioButton10 = this.optRetail;
		size = new System.Drawing.Size(57, 17);
		radioButton10.Size = size;
		this.optRetail.TabIndex = 0;
		this.optRetail.Text = "Retail";
		this.optRetail.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		gridEXLayout.LayoutString = resources.GetString("GridEXLayout1.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 104);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX2.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		size = new System.Drawing.Size(1001, 385);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox14.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox14.Controls.Add(this.optBoth);
		this.GroupBox14.Controls.Add(this.optAmount);
		this.GroupBox14.Controls.Add(this.optQuantity);
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox14;
		location = new System.Drawing.Point(7, 53);
		groupBox15.Location = location;
		this.GroupBox14.Name = "GroupBox14";
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox14;
		size = new System.Drawing.Size(251, 45);
		groupBox16.Size = size;
		this.GroupBox14.TabIndex = 0;
		this.GroupBox14.TabStop = false;
		this.GroupBox14.Text = "Report Detail";
		this.optBoth.AutoSize = true;
		this.optBoth.Checked = true;
		this.optBoth.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton11 = this.optBoth;
		location = new System.Drawing.Point(185, 19);
		radioButton11.Location = location;
		this.optBoth.Name = "optBoth";
		System.Windows.Forms.RadioButton radioButton12 = this.optBoth;
		size = new System.Drawing.Size(51, 17);
		radioButton12.Size = size;
		this.optBoth.TabIndex = 2;
		this.optBoth.TabStop = true;
		this.optBoth.Text = "Both";
		this.optBoth.UseVisualStyleBackColor = true;
		this.optAmount.AutoSize = true;
		this.optAmount.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton13 = this.optAmount;
		location = new System.Drawing.Point(102, 19);
		radioButton13.Location = location;
		this.optAmount.Name = "optAmount";
		System.Windows.Forms.RadioButton radioButton14 = this.optAmount;
		size = new System.Drawing.Size(69, 17);
		radioButton14.Size = size;
		this.optAmount.TabIndex = 1;
		this.optAmount.Text = "Amount";
		this.optAmount.UseVisualStyleBackColor = true;
		this.optQuantity.AutoSize = true;
		this.optQuantity.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton15 = this.optQuantity;
		location = new System.Drawing.Point(15, 19);
		radioButton15.Location = location;
		this.optQuantity.Name = "optQuantity";
		System.Windows.Forms.RadioButton radioButton16 = this.optQuantity;
		size = new System.Drawing.Size(73, 17);
		radioButton16.Size = size;
		this.optQuantity.TabIndex = 0;
		this.optQuantity.Text = "Quantity";
		this.optQuantity.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(6, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 1;
		this.UiCtrlGridBar2.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1284, 801);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.UitabControl);
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmArticleMovementReportSingleShop";
		this.Text = "E-17 Article Movement Report";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.UitabControl.ResumeLayout(false);
		this.tabCriteria.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox7.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.GroupBox9.ResumeLayout(false);
		this.GroupBox9.PerformLayout();
		this.GroupBox10.ResumeLayout(false);
		this.tabResult.ResumeLayout(false);
		this.GroupBox11.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox14.ResumeLayout(false);
		this.GroupBox14.PerformLayout();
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
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				UilstShop.ListItem.DataSource = null;
				UilstShop.ListItem.DisplayMember = "Shop";
				UilstShop.ListItem.ValueMember = "Shop ID";
				UilstShop.ListItem.DataSource = dataSource;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				DataTable dataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataSource, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID));
				UilstShop.ListItem.DataSource = null;
				UilstShop.ListItem.DisplayMember = "Shop";
				UilstShop.ListItem.ValueMember = "Shop ID";
				UilstShop.ListItem.DataSource = filterDataFromDataTable;
			}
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

	private void frmArticleMovementReportSingleShop_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void frmArticleMovementReportSingleShop_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			UilstShop.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			uiReportCriteria.ConfigureControl();
			SetButtonImages();
			FillCombos();
			dtFromDate.Value = dtFromDate.Value.AddDays(-365.0);
			dtToDate.Value = CBOCollectionDAL.GetServerDateTime().Date;
			SetConfigurationBaseSetting();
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

	private void frmArticleMovementReportSingleShop_Resize(object sender, EventArgs e)
	{
	}

	private void btnGenerateButton_Click(object sender, EventArgs e)
	{
		if (optProductDetail.Checked)
		{
			ShowResult();
			grdAllRecords.RootTable.Columns[4].Visible = true;
			grdAllRecords.RootTable.Columns[5].Visible = true;
			grdAllRecords.RootTable.Columns[2].Visible = true;
			grdAllRecords.RootTable.Columns[1].Visible = true;
		}
		else if (optSummary.Checked)
		{
			ShowSummaryResult();
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[5].Visible = false;
			grdAllRecords.RootTable.Columns[2].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
		}
		if (grdAllRecords.RowCount > 0)
		{
			UitabControl.SelectedTab = tabResult;
		}
	}

	private string getProductInformation()
	{
		return Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" SELECT tblProductItem.Product_Item_ID, tblDefProducts.Product_number, ", Interaction.IIf(Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "TRUE", TextCompare: false) == 0, "tblDefProducts.Product_number AS ProductCode", "tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS ProductCode")), ", tblDefProducts.item_name AS prodname, tblDefSizes.field_code, tblDefCombinitions.field_name AS combname, 0 AS quantity, 0 AS Amount, 0 AS bAmount, dbo.tblDefProductPrice.product_price AS product_price, isnull(Production.Rate, 0) AS Avg_Cost_Price "), " FROM   tblProductItem INNER JOIN tblDefCombinitions ON tblDefCombinitions.Combinition_id = tblProductItem.Combinition_ID INNER JOIN tblDefSizes ON tblDefSizes.size_id = tblProductItem.Size_ID INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN dbo.tblDefProductPrice ON dbo.tblProductItem.Product_Item_ID = dbo.tblDefProductPrice.product_item_id LEFT OUTER JOIN (SELECT ROUND(ISNULL(SUM(transfer_quantity * Product_Unit_Price) / (CASE WHEN SUM(transfer_quantity) = 0 THEN 1 ELSE SUM(transfer_quantity) END), 0), 2) AS Rate, Product_Item_ID "), " FROM dbo.tblProductionInventory WHERE (transaction_date <= '"), Strings.Format(dtFromDate.Value.AddDays(-1.0).Date, "yyyy-MM-dd")), "') GROUP BY Product_Item_ID) Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID "), " WHERE 1 = 1 AND "), uiReportCriteria.WhereString), " AND (tblDefProducts.status <> 0) AND (dbo.tblDefProductPrice.product_price_id IN "), " ((SELECT MAX(product_price_id) FROM tblDefProductPrice WHERE (start_date <= '"), Strings.Format(dtFromDate.Value.AddDays(-1.0).Date, "yyy-MM-dd")), "') GROUP BY product_item_id))) "));
	}

	private string getStockOpening(int ShopID, DateTime dtFromDate, DateTime ToDate)
	{
		DataTable dataTable = new DataTable();
		DateTime dateTime = DateAndTime.DateAdd(DateInterval.Day, -1.0, dtFromDate);
		DALReports dALReports = new DALReports();
		string text = " SELECT isnull(product_price,0) as product_price , product_item_id  From   dbo.tblDefProductPrice WHERE (product_price_id IN ((SELECT MAX(product_price_id) From tblDefProductPrice  WHERE  (start_date <= '" + Conversions.ToString(dtFromDate) + "') GROUP BY product_item_id))) ";
		string text2 = " SELECT  dbo.tblProductItem.Product_Item_ID, SUM(ISNULL(Production.Rate, 0)) AS Rate  FROM    dbo.tblProductItem LEFT OUTER JOIN (SELECT ROUND(ISNULL(SUM(transfer_quantity * Product_Unit_Price) / (CASE WHEN SUM(transfer_quantity) = 0 THEN 1 ELSE SUM(transfer_quantity)  END), 0),2) AS Rate, Product_Item_ID From dbo.tblProductionInventory Where (transaction_date < '" + Conversions.ToString(dtFromDate) + "' )  GROUP BY Product_Item_ID) Production ON dbo.tblProductItem.Product_Item_ID = Production.Product_Item_ID GROUP BY dbo.tblProductItem.Product_Item_ID ";
		string strSql = "Select max(Check_Date) as Check_Date from tblPhysicalInventoryChecks WHERE Shop_ID = " + Conversions.ToString(ShopID) + " AND Status = 'Close' AND (check_date < '" + Strings.Format(dtFromDate, "yyyy-MM-dd") + "')";
		DataRow dataRow = dALReports.ReturnDataRow(strSql);
		if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
		{
			DateTime dateTime2 = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
			strSql = " SELECT tblShopProductInventory.Product_Item_ID,   SUM(ISNULL(Production.Production, 0) + ISNULL(SI.STockIn, 0) - ISNULL(SO.STockOut, 0)  - ISNULL(S.Sales, 0) + ISNULL(R.SaleReturns, 0)) AS ClosingStock,  SUM(DISTINCT ISNULL(Production.ProductionAmt, 0)) + SUM(DISTINCT ISNULL(SI.StockInAmt, 0)) - SUM(DISTINCT ISNULL(SO.StockOutAmt, 0))  - SUM(DISTINCT ISNULL(S.SalesAmt, 0)) AS OpeningAmt, SUM(DISTINCT ISNULL(Production.ProductionbAmt, 0)) + SUM(DISTINCT ISNULL(SI.StockInbAmt, 0)) - SUM(DISTINCT ISNULL(SO.StockOutbAmt, 0))  - SUM(DISTINCT ISNULL(S.SalesbAmt, 0)) AS OpeningbAmt  FROM tblShopProductInventory LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn ,   SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS STockInAmt,  SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.cost_price, 0)) As STockInbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dateTime2) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dateTime) + " 00:00:00' , 102)) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + Conversions.ToString(ShopID) + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.dispatch_quantity), 0) - ISNULL(SUM(ChildStrs.ChildStrQty), 0) - ISNULL(SUM(dbo.tblStrItemAdjustment.str_Shop_Adj), 0) AS STockOut, (SUM(ISNULL(dbo.tblStrItems.dispatch_quantity, 0)) - SUM(ISNULL(ChildStrs.ChildStrQty, 0)) - SUM(ISNULL(dbo.tblStrItemAdjustment.str_Shop_Adj, 0))) * SUM(DISTINCT ISNULL(dbo.tblStrItems.product_price, 0)) AS StockOutAmt, (SUM(ISNULL(dbo.tblStrItems.dispatch_quantity, 0))  - SUM(ISNULL(ChildStrs.ChildStrQty, 0)) - SUM(ISNULL(dbo.tblStrItemAdjustment.str_Shop_Adj, 0)))  * SUM(DISTINCT ISNULL(dbo.tblStrItems.cost_price, 0)) AS StockOutbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN     dbo.tblStrItemAdjustment ON dbo.tblStrItems.str_item_id = dbo.tblStrItemAdjustment.str_item_id AND  dbo.tblStrItems.Receive_Shop_ID = dbo.tblStrItemAdjustment.Receive_Shop_ID LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id  WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID  WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dateTime2) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dateTime) + " 00:00:00' , 102)) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(ShopID) + ")) SO  ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID  LEFT OUTER JOIN (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0) AS Adjustment, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj * dbo.tblStrItems.Product_Price), 0) AS AdjustmentAmt, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj * dbo.tblStrItems.cost_price), 0) AS AdjustmentbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID  WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT(DATETIME, '" + Conversions.ToString(dateTime2) + " 00:00:00', 102) AND CONVERT(DATETIME, '" + Conversions.ToString(dateTime) + " 00:00:00', 102)) GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(ShopID) + ")) S_Adjustment  ON tblShopProductInventory.Product_Item_ID = S_Adjustment.Product_Item_ID AND tblShopProductInventory.shop_id = S_Adjustment.ShopID  LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID ,  tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales ,SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) AS SalesAmt ,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) AS SalesbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "'  AND '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' ) AND (tblSalesLineItems.is_return_item = 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID  HAVING (tblSales.shop_id = " + Conversions.ToString(ShopID) + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN  '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "'  AND '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' ) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(ShopID) + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production , SUM(transfer_quantity * price) AS ProductionAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionbAmt FROM  tblProductionInventory WHERE (transaction_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dateTime2) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dateTime) + " 00:00:00' , 102)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + Conversions.ToString(ShopID) + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID  WHERE tblShopProductInventory.shop_id = " + Conversions.ToString(ShopID) + " Group By tblShopProductInventory.Product_Item_ID ";
		}
		else
		{
			DateTime dateTime2 = Conversions.ToDate(dataRow[0].ToString());
			dateTime2 = DateAndTime.DateAdd(DateInterval.Day, 1.0, dateTime2);
			strSql = " SELECT tblShopProductInventory.Product_Item_ID, SUM(ISNULL(dbo.tblPhysicalInventoryItems.Physical_Quantity, 0))  + SUM(DISTINCT ISNULL(Production.Production, 0)) + SUM(DISTINCT ISNULL(SI.STockIn, 0)) - SUM( DISTINCT ISNULL(SO.STockOut, 0))  - SUM(DISTINCT ISNULL(S.Sales, 0)) AS ClosingStock,  SUM(ISNULL(dbo.tblPhysicalInventoryItems.Physical_Quantity, 0) * ISNULL(dbo.tblPhysicalInventoryItems.Product_price, 0)) + SUM(DISTINCT ISNULL(Production.ProductionAmt, 0)) + SUM(DISTINCT ISNULL(SI.StockInAmt, 0)) - SUM(DISTINCT ISNULL(SO.StockOutAmt, 0))  - SUM(DISTINCT ISNULL(S.SalesAmt, 0)) AS OpeningAmt,  SUM(ISNULL(dbo.tblPhysicalInventoryItems.Physical_Quantity, 0) * ISNULL(dbo.tblPhysicalInventoryItems.cost_price, 0)) + SUM(DISTINCT ISNULL(Production.ProductionbAmt, 0)) + SUM(DISTINCT ISNULL(SI.StockInbAmt, 0)) - SUM(DISTINCT ISNULL(SO.StockOutbAmt, 0))  - SUM(DISTINCT ISNULL(S.SalesbAmt, 0)) AS OpeningbAmt  FROM tblShopProductInventory LEFT OUTER JOIN tblPhysicalInventoryChecks ON tblShopProductInventory.shop_id = tblPhysicalInventoryChecks.shop_id LEFT OUTER JOIN  tblPhysicalInventoryItems ON tblShopProductInventory.shop_id = tblPhysicalInventoryItems.shop_id AND  tblPhysicalInventoryChecks.pcheck_id = tblPhysicalInventoryItems.pcheck_id AND tblPhysicalInventoryChecks.shop_id = tblPhysicalInventoryItems.shop_id AND  tblShopProductInventory.product_item_id = tblPhysicalInventoryItems.product_item_id LEFT OUTER JOIN  (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn ,   SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS STockInAmt,  SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.cost_price, 0)) As STockInbAmt FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dateTime2) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dateTime) + " 00:00:00' , 102)) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + Conversions.ToString(ShopID) + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.dispatch_quantity), 0) - ISNULL(SUM(ChildStrs.ChildStrQty), 0) - ISNULL(SUM(dbo.tblStrItemAdjustment.str_Shop_Adj), 0) AS STockOut  , (SUM((ISNULL(dbo.tblStrItems.dispatch_quantity, 0) - ISNULL(ChildStrs.ChildStrQty, 0) - ISNULL(dbo.tblStrItemAdjustment.str_Shop_Adj, 0))  * ISNULL(dbo.tblStrItems.product_price, 0))) AS StockOutAmt, (SUM((ISNULL(dbo.tblStrItems.dispatch_quantity, 0) - ISNULL(ChildStrs.ChildStrQty, 0) - ISNULL(dbo.tblStrItemAdjustment.str_Shop_Adj, 0)) * ISNULL(dbo.tblStrItems.cost_price, 0))) AS StockOutbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN dbo.tblStrItemAdjustment ON dbo.tblStrItems.str_item_id = dbo.tblStrItemAdjustment.str_item_id AND  dbo.tblStrItems.Receive_Shop_ID = dbo.tblStrItemAdjustment.Receive_Shop_ID LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id  WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID  WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dateTime2) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dateTime) + " 00:00:00' , 102)) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(ShopID) + ")) SO  ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID LEFT OUTER JOIN (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0) AS Adjustment, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj * dbo.tblStrItems.Product_Price), 0) AS AdjustmentAmt, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj * dbo.tblStrItems.cost_price), 0) AS AdjustmentbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID  WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT(DATETIME, '" + Conversions.ToString(dateTime2) + " 00:00:00', 102) AND CONVERT(DATETIME, '" + Conversions.ToString(dateTime) + " 00:00:00', 102)) GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + Conversions.ToString(ShopID) + ")) S_Adjustment ON tblShopProductInventory.Product_Item_ID = S_Adjustment.Product_Item_ID AND tblShopProductInventory.shop_id = S_Adjustment.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID ,  tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales ,SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) AS SalesAmt ,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) AS SalesbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "'  AND '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' )  GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID  HAVING (tblSales.shop_id = " + Conversions.ToString(ShopID) + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN  '" + Strings.Format(dateTime2, "yyyy-MM-dd") + "'  AND '" + Strings.Format(dateTime, "yyyy-MM-dd") + "' ) AND (tblSalesLineItems.is_return_item <> 0) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + Conversions.ToString(ShopID) + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production , SUM(transfer_quantity * price) AS ProductionAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionbAmt FROM  tblProductionInventory WHERE (transaction_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dateTime2) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dateTime) + " 00:00:00' , 102)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + Conversions.ToString(ShopID) + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID  WHERE tblShopProductInventory.shop_id= " + Conversions.ToString(ShopID) + " AND (dbo.tblPhysicalInventoryChecks.check_date = '" + Conversions.ToString(DateAndTime.DateAdd(DateInterval.Day, -1.0, dateTime2)) + "') AND (dbo.tblPhysicalInventoryChecks.status = 'Close') Group By tblShopProductInventory.Product_Item_ID ";
		}
		return " Select A.Product_Item_ID ,A.ClosingStock ,A.ClosingStock * PriceActicle.product_price As OpeningAmt,A.ClosingStock * RateActicle.Rate As OpeningbAmt  From ( " + strSql + ") A INNER JOIN    ( " + text + ") PriceActicle ON A.Product_Item_ID = PriceActicle.product_item_id  INNER JOIN    ( " + text2 + ") RateActicle ON A.Product_Item_ID = RateActicle.Product_Item_ID  ";
	}

	private string funGetStockMovement(string strShopId, DateTime dtStartDate, DateTime dtEndDate)
	{
		return " SELECT dbo.tblShopProductInventory.Product_Item_ID, SUM(ISNULL(Phy.PhysicalQty, 0)) AS Phy,  SUM(DISTINCT ISNULL(Production.Production, 0)) AS Production, SUM(DISTINCT ISNULL(ProductionOut.Productionout, 0)) AS ProductionOut,  SUM(DISTINCT ISNULL(SI.STockIn, 0)) AS SI, SUM(DISTINCT ISNULL(SO.STockOut, 0)) AS SO, SUM(DISTINCT ISNULL(S.Sales, 0)) AS Sales, SUM(DISTINCT ISNULL(R.SaleReturns, 0)) AS Retn,  SUM(ISNULL(PHY.PhyAmt,0)) AS PhyAmt, SUM(DISTINCT ISNULL(Production.ProductionAmt, 0)) AS productionAmt, SUM(DISTINCT ISNULL(ProductionOut.ProductionOutAmt, 0))  AS productionOutAmt, SUM(DISTINCT ISNULL(SI.STockInAmt, 0)) AS SIAmt, SUM(DISTINCT ISNULL(SO.StockOutAmt, 0)) AS SOAmt, SUM(DISTINCT ISNULL(S.SalesAmt, 0)) AS SalesAmt,  SUM(DISTINCT ISNULL(R.ReturnAmt, 0)) AS ReturnAmt, SUM(ISNULL(PHY.PhybAmt,0)) AS PhyBAmt, SUM(DISTINCT ISNULL(Production.ProductionbAmt, 0)) AS ProductionBAmt, SUM(DISTINCT ISNULL(ProductionOut.ProductionOutbAmt, 0)) AS ProductionOutBAmt, SUM(DISTINCT ISNULL(SI.STockInbAmt, 0)) AS SIbAmt,  SUM(DISTINCT ISNULL(SO.StockOutbAmt, 0)) AS SObAmrt, SUM(DISTINCT ISNULL(S.SalesbAmt, 0)) AS SalesbAmt, SUM(DISTINCT ISNULL(R.returnbAmt, 0)) AS ReturnbAmt FROM tblShopProductInventory LEFT OUTER JOIN  (SELECT tblPhysicalInventoryItems.Product_Item_ID, SUM(dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) AS PhysicalQty, SUM((dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * dbo.tblPhysicalInventoryItems.Product_price) AS PhyAmt, SUM((dbo.tblPhysicalInventoryItems.System_Quantity - dbo.tblPhysicalInventoryItems.Physical_Quantity) * dbo.tblPhysicalInventoryItems.cost_price ) AS PhybAmt  FROM dbo.tblPhysicalInventoryItems  INNER JOIN dbo.tblPhysicalInventoryChecks ON dbo.tblPhysicalInventoryItems.pcheck_id = dbo.tblPhysicalInventoryChecks.pcheck_id AND dbo.tblPhysicalInventoryItems.shop_id = dbo.tblPhysicalInventoryChecks.shop_id  WHERE (dbo.tblPhysicalInventoryChecks.check_date BETWEEN  '" + Conversions.ToString(dtStartDate) + "' AND '" + Conversions.ToString(dtEndDate) + "') AND (dbo.tblPhysicalInventoryChecks.shop_id = " + strShopId + ") and ( tblPhysicalInventoryChecks.Status = 'Close')  GROUP BY tblPhysicalInventoryItems.Product_Item_ID) PHY ON tblShopProductInventory.product_item_id = PHY.product_item_id LEFT OUTER JOIN (SELECT tblStrs.receive_shop_id AS ShopID , tblStrItems.Product_Item_ID , SUM(tblStrItems.receive_quantity) AS STockIn ,   SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.product_price, 0)) AS STockInAmt,  SUM(ISNULL(dbo.tblStrItems.receive_quantity * dbo.tblStrItems.cost_price, 0)) As STockInbAmt FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id WHERE (tblStrs.receive_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dtStartDate) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dtEndDate) + " 00:00:00' , 102)) AND (tblStrs.receive_status = 'Received') GROUP BY tblStrs.receive_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.receive_shop_id = " + strShopId + ")) SI ON tblShopProductInventory.shop_id = SI.ShopID AND tblShopProductInventory.Product_Item_ID = SI.Product_Item_ID LEFT OUTER JOIN  (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItems.dispatch_quantity), 0) - ISNULL(SUM(ChildStrs.ChildStrQty), 0) - ISNULL(SUM(dbo.tblStrItemAdjustment.str_Shop_Adj), 0) AS STockOut  , (SUM((ISNULL(dbo.tblStrItems.dispatch_quantity, 0) - ISNULL(ChildStrs.ChildStrQty, 0) - ISNULL(dbo.tblStrItemAdjustment.str_Shop_Adj, 0)) * ISNULL(dbo.tblStrItems.product_price, 0))) AS StockOutAmt, (SUM((ISNULL(dbo.tblStrItems.dispatch_quantity, 0)  - ISNULL(ChildStrs.ChildStrQty, 0) - ISNULL(dbo.tblStrItemAdjustment.str_Shop_Adj, 0)) * ISNULL(dbo.tblStrItems.cost_price, 0))) AS StockOutbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id LEFT OUTER JOIN     dbo.tblStrItemAdjustment ON dbo.tblStrItems.str_item_id = dbo.tblStrItemAdjustment.str_item_id AND  dbo.tblStrItems.Receive_Shop_ID = dbo.tblStrItemAdjustment.Receive_Shop_ID LEFT OUTER JOIN (SELECT tblStrChain.str_id AS ParentStrID, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID, SUM(tblStrItems.dispatch_quantity) AS ChildStrQty FROM tblStrItems INNER JOIN tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblStrChain ON tblStrs.str_id = tblStrChain.next_str_id  WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') GROUP BY tblStrChain.str_id, tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID) ChildStrs ON tblStrItems.str_id = ChildStrs.ParentStrID AND tblStrItems.Product_Item_ID = ChildStrs.Product_Item_ID  WHERE (tblStrs.dispatch_status = 'Dispatched' OR tblStrs.dispatch_status = 'Inventory Update' OR tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dtStartDate) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dtEndDate) + " 00:00:00' , 102)) GROUP BY tblStrs.dispatch_shop_id , tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + strShopId + ")) SO  ON tblShopProductInventory.Product_Item_ID = SO.Product_Item_ID AND tblShopProductInventory.shop_id = SO.ShopID  LEFT OUTER JOIN (SELECT tblStrs.dispatch_shop_id AS ShopID, tblStrItems.Product_Item_ID, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj), 0) AS Adjustment, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj * dbo.tblStrItems.Product_Price), 0) AS AdjustmentAmt, ISNULL(SUM(tblStrItemAdjustment.str_Shop_Adj * dbo.tblStrItems.cost_price), 0) AS AdjustmentbAmt  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN tblStrItemAdjustment ON tblStrItems.str_item_id = tblStrItemAdjustment.str_item_id AND tblStrItems.Dispatch_Shop_ID = tblStrItemAdjustment.Dispatch_Shop_ID AND tblStrItems.Receive_Shop_ID = tblStrItemAdjustment.Receive_Shop_ID  WHERE (tblStrs.dispatch_status = 'Inventory Adjusted') AND (tblStrs.dispatch_date BETWEEN CONVERT(DATETIME, '" + Conversions.ToString(dtStartDate) + " 00:00:00', 102) AND CONVERT(DATETIME, '" + Conversions.ToString(dtEndDate) + " 00:00:00', 102)) GROUP BY tblStrs.dispatch_shop_id, tblStrItems.Product_Item_ID HAVING (tblStrs.dispatch_shop_id = " + strShopId + ")) S_Adjustment  ON tblShopProductInventory.Product_Item_ID = S_Adjustment.Product_Item_ID AND tblShopProductInventory.shop_id = S_Adjustment.ShopID  LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID, tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) AS Sales ,SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price) AS SalesAmt ,SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost) AS SalesbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN CONVERT(DATETIME, '" + Conversions.ToString(dtStartDate) + " 00:00:00', 102) AND CONVERT(DATETIME, '" + Conversions.ToString(dtEndDate) + " 00:00:00', 102) and  (tblSalesLineItems.qty> 0)) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID  HAVING (tblSales.shop_id = " + strShopId + ")) S ON tblShopProductInventory.Product_Item_ID = S.Product_Item_ID AND tblShopProductInventory.shop_id = S.ShopID LEFT OUTER JOIN (SELECT tblSales.shop_id AS ShopID , tblSalesLineItems.Product_Item_ID , SUM(tblSalesLineItems.qty) * - 1 AS SaleReturns , SUM(tblSalesLineItems.qty * tblsaleslineitems.unit_price)*-1 AS ReturnAmt, SUM(tblSalesLineItems.qty * tblsaleslineitems.avg_Cost)   *-1  AS returnbAmt FROM tblSales INNER JOIN tblSalesLineItems ON tblSales.sale_id = tblSalesLineItems.sale_id AND tblSales.shop_id = tblSalesLineItems.shop_id WHERE (LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) BETWEEN  CONVERT(DATETIME, '" + Conversions.ToString(dtStartDate) + " 00:00:00', 102) AND CONVERT(DATETIME, '" + Conversions.ToString(dtEndDate) + " 00:00:00', 102) AND (tblSalesLineItems.qty< 0)) GROUP BY tblSales.shop_id , tblSalesLineItems.Product_Item_ID HAVING (tblSales.shop_id = " + strShopId + ")) R ON tblShopProductInventory.Product_Item_ID = R.Product_Item_ID AND tblShopProductInventory.shop_id = R.ShopID LEFT OUTER JOIN (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Production , SUM(transfer_quantity * price) AS ProductionAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionbAmt FROM  tblProductionInventory WHERE (transfer_quantity > 0) and (transaction_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dtStartDate) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dtEndDate) + " 00:00:00' , 102)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + strShopId + ")) Production ON tblShopProductInventory.shop_id = Production.ShopID AND tblShopProductInventory.Product_Item_ID = Production.Product_Item_ID LEFT OUTER JOIN  (SELECT shop_id AS ShopID , Product_Item_ID , SUM(transfer_quantity) AS Productionout , SUM(transfer_quantity * price) AS ProductionOutAmt , SUM(transfer_quantity * Product_unit_price) AS ProductionOutbAmt FROM  tblProductionInventory WHERE ( transfer_quantity < 0 ) and  (transaction_date BETWEEN CONVERT (DATETIME , '" + Conversions.ToString(dtStartDate) + " 00:00:00' , 102) AND CONVERT (DATETIME , '" + Conversions.ToString(dtEndDate) + " 00:00:00' , 102)) GROUP BY shop_id , Product_Item_ID HAVING (shop_id = " + strShopId + ")) ProductionOut ON tblShopProductInventory.shop_id = ProductionOut.ShopID AND tblShopProductInventory.Product_Item_ID = ProductionOut.Product_Item_ID  WHERE tblShopProductInventory.shop_id= " + strShopId + "  Group By tblShopProductInventory.Product_Item_ID ";
	}

	private void ShowResult()
	{
		string text = "";
		text = " SELECT TOP 100 PERCENT ProductActicle.Product_Item_ID, ProductActicle.Product_number, ProductActicle.ProductCode, ProductActicle.prodname,  ProductActicle.field_code AS [Size], ProductActicle.combname, OpenningStock.ClosingStock, OpenningStock.OpeningAmt,  OpenningStock.OpeningbAmt, ProductActicle.product_price, ProductActicle.Avg_Cost_Price, TransStock.SI, TransStock.SIAmt,  TransStock.SIbAmt, TransStock.SO, TransStock.SOAmt, TransStock.SObAmrt, TransStock.Sales, TransStock.SalesAmt, TransStock.SalesbAmt, TransStock.Retn, TransStock.ReturnAmt, TransStock.ReturnbAmt,  TransStock.Sales - TransStock.Retn AS NetS, TransStock.SalesbAmt - TransStock.ReturnAmt AS NetSA, TransStock.SalesbAmt - TransStock.ReturnbAmt AS NetSBA, TransStock.Production, TransStock.productionAmt,  TransStock.ProductionBAmt, TransStock.ProductionOut, TransStock.productionOutAmt, TransStock.ProductionOutBAmt, TransStock.Phy , TransStock.PhyAmt, TransStock.PhyBAmt,0 as ChangePrice,0 as ChangeCost, 0 as A, 0 as B, 0 as C  FROM dbo.tblProductItem INNER JOIN ( " + getProductInformation() + ") ProductActicle ON dbo.tblProductItem.Product_Item_ID = ProductActicle.Product_Item_ID  LEFT OUTER JOIN  ( " + funGetStockMovement(UilstShop.SelectedIDs, Conversions.ToDate(dtFromDate.Text), Conversions.ToDate(dtToDate.Text)) + ") TransStock ON dbo.tblProductItem.Product_Item_ID = TransStock.Product_Item_ID LEFT OUTER JOIN  ( " + getStockOpening(Conversions.ToInteger(UilstShop.SelectedIDs), Conversions.ToDate(dtFromDate.Text), Conversions.ToDate(dtToDate.Text)) + ") OpenningStock ON dbo.tblProductItem.Product_Item_ID = OpenningStock.Product_Item_ID  ORDER BY ProductActicle.Product_number, ProductActicle.ProductCode, ProductActicle.field_code, ProductActicle.combname ";
		DALReports dALReports = new DALReports();
		DataTable dataTable = new DataTable();
		dataTable = dALReports.GetDataTable(text);
		grdAllRecords.DataSource = dataTable;
		grdAllRecords.DataSource = null;
		grdAllRecords.DataSource = dataTable;
		if (grdAllRecords.RowCount > 0)
		{
			UitabControl.SelectedTab = tabResult;
		}
	}

	private void optQuantity_CheckedChanged(object sender, EventArgs e)
	{
		grdAllRecords.RootTable.Columns[6].Visible = true;
		grdAllRecords.RootTable.Columns[11].Visible = true;
		grdAllRecords.RootTable.Columns[14].Visible = true;
		grdAllRecords.RootTable.Columns[17].Visible = true;
		grdAllRecords.RootTable.Columns[20].Visible = true;
		grdAllRecords.RootTable.Columns[23].Visible = true;
		grdAllRecords.RootTable.Columns[26].Visible = true;
		grdAllRecords.RootTable.Columns[29].Visible = true;
		grdAllRecords.RootTable.Columns[32].Visible = true;
		grdAllRecords.RootTable.Columns[37].Visible = true;
		grdAllRecords.RootTable.Columns[35].Visible = false;
		grdAllRecords.RootTable.Columns[7].Visible = false;
		grdAllRecords.RootTable.Columns[12].Visible = false;
		grdAllRecords.RootTable.Columns[15].Visible = false;
		grdAllRecords.RootTable.Columns[18].Visible = false;
		grdAllRecords.RootTable.Columns[21].Visible = false;
		grdAllRecords.RootTable.Columns[24].Visible = false;
		grdAllRecords.RootTable.Columns[27].Visible = false;
		grdAllRecords.RootTable.Columns[30].Visible = false;
		grdAllRecords.RootTable.Columns[33].Visible = false;
		grdAllRecords.RootTable.Columns[38].Visible = false;
		grdAllRecords.RootTable.Columns[8].Visible = false;
		grdAllRecords.RootTable.Columns[13].Visible = false;
		grdAllRecords.RootTable.Columns[16].Visible = false;
		grdAllRecords.RootTable.Columns[19].Visible = false;
		grdAllRecords.RootTable.Columns[22].Visible = false;
		grdAllRecords.RootTable.Columns[25].Visible = false;
		grdAllRecords.RootTable.Columns[28].Visible = false;
		grdAllRecords.RootTable.Columns[31].Visible = false;
		grdAllRecords.RootTable.Columns[34].Visible = false;
		grdAllRecords.RootTable.Columns[39].Visible = false;
		grdAllRecords.RootTable.Columns[36].Visible = false;
	}

	private void RadioButton1_CheckedChanged(object sender, EventArgs e)
	{
		grdAllRecords.RootTable.Columns[6].Visible = false;
		grdAllRecords.RootTable.Columns[11].Visible = false;
		grdAllRecords.RootTable.Columns[14].Visible = false;
		grdAllRecords.RootTable.Columns[17].Visible = false;
		grdAllRecords.RootTable.Columns[20].Visible = false;
		grdAllRecords.RootTable.Columns[23].Visible = false;
		grdAllRecords.RootTable.Columns[26].Visible = false;
		grdAllRecords.RootTable.Columns[29].Visible = false;
		grdAllRecords.RootTable.Columns[32].Visible = false;
		grdAllRecords.RootTable.Columns[37].Visible = false;
		if (optCost.Checked)
		{
			grdAllRecords.RootTable.Columns[7].Visible = true;
			grdAllRecords.RootTable.Columns[12].Visible = true;
			grdAllRecords.RootTable.Columns[15].Visible = true;
			grdAllRecords.RootTable.Columns[18].Visible = true;
			grdAllRecords.RootTable.Columns[21].Visible = true;
			grdAllRecords.RootTable.Columns[24].Visible = true;
			grdAllRecords.RootTable.Columns[27].Visible = true;
			grdAllRecords.RootTable.Columns[30].Visible = true;
			grdAllRecords.RootTable.Columns[33].Visible = true;
			grdAllRecords.RootTable.Columns[38].Visible = true;
			grdAllRecords.RootTable.Columns[35].Visible = true;
			grdAllRecords.RootTable.Columns[8].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[16].Visible = false;
			grdAllRecords.RootTable.Columns[19].Visible = false;
			grdAllRecords.RootTable.Columns[22].Visible = false;
			grdAllRecords.RootTable.Columns[25].Visible = false;
			grdAllRecords.RootTable.Columns[28].Visible = false;
			grdAllRecords.RootTable.Columns[31].Visible = false;
			grdAllRecords.RootTable.Columns[34].Visible = false;
			grdAllRecords.RootTable.Columns[39].Visible = false;
			grdAllRecords.RootTable.Columns[36].Visible = false;
		}
		if (optRetail.Checked)
		{
			grdAllRecords.RootTable.Columns[8].Visible = true;
			grdAllRecords.RootTable.Columns[13].Visible = true;
			grdAllRecords.RootTable.Columns[16].Visible = true;
			grdAllRecords.RootTable.Columns[19].Visible = true;
			grdAllRecords.RootTable.Columns[22].Visible = true;
			grdAllRecords.RootTable.Columns[25].Visible = true;
			grdAllRecords.RootTable.Columns[28].Visible = true;
			grdAllRecords.RootTable.Columns[31].Visible = true;
			grdAllRecords.RootTable.Columns[34].Visible = true;
			grdAllRecords.RootTable.Columns[39].Visible = true;
			grdAllRecords.RootTable.Columns[36].Visible = true;
			grdAllRecords.RootTable.Columns[7].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[18].Visible = false;
			grdAllRecords.RootTable.Columns[21].Visible = false;
			grdAllRecords.RootTable.Columns[24].Visible = false;
			grdAllRecords.RootTable.Columns[27].Visible = false;
			grdAllRecords.RootTable.Columns[30].Visible = false;
			grdAllRecords.RootTable.Columns[33].Visible = false;
			grdAllRecords.RootTable.Columns[38].Visible = false;
			grdAllRecords.RootTable.Columns[35].Visible = false;
		}
		if (optBothView.Checked)
		{
			grdAllRecords.RootTable.Columns[7].Visible = true;
			grdAllRecords.RootTable.Columns[12].Visible = true;
			grdAllRecords.RootTable.Columns[15].Visible = true;
			grdAllRecords.RootTable.Columns[18].Visible = true;
			grdAllRecords.RootTable.Columns[21].Visible = true;
			grdAllRecords.RootTable.Columns[24].Visible = true;
			grdAllRecords.RootTable.Columns[27].Visible = true;
			grdAllRecords.RootTable.Columns[30].Visible = true;
			grdAllRecords.RootTable.Columns[33].Visible = true;
			grdAllRecords.RootTable.Columns[38].Visible = true;
			grdAllRecords.RootTable.Columns[8].Visible = true;
			grdAllRecords.RootTable.Columns[13].Visible = true;
			grdAllRecords.RootTable.Columns[16].Visible = true;
			grdAllRecords.RootTable.Columns[19].Visible = true;
			grdAllRecords.RootTable.Columns[22].Visible = true;
			grdAllRecords.RootTable.Columns[25].Visible = true;
			grdAllRecords.RootTable.Columns[28].Visible = true;
			grdAllRecords.RootTable.Columns[31].Visible = true;
			grdAllRecords.RootTable.Columns[34].Visible = true;
			grdAllRecords.RootTable.Columns[39].Visible = true;
			grdAllRecords.RootTable.Columns[35].Visible = true;
			grdAllRecords.RootTable.Columns[36].Visible = true;
		}
	}

	private void optBoth_CheckedChanged(object sender, EventArgs e)
	{
		if (grdAllRecords.RecordCount > 0)
		{
			grdAllRecords.RootTable.Columns[6].Visible = true;
			grdAllRecords.RootTable.Columns[11].Visible = true;
			grdAllRecords.RootTable.Columns[14].Visible = true;
			grdAllRecords.RootTable.Columns[17].Visible = true;
			grdAllRecords.RootTable.Columns[20].Visible = true;
			grdAllRecords.RootTable.Columns[23].Visible = true;
			grdAllRecords.RootTable.Columns[26].Visible = true;
			grdAllRecords.RootTable.Columns[29].Visible = true;
			grdAllRecords.RootTable.Columns[32].Visible = true;
			grdAllRecords.RootTable.Columns[37].Visible = true;
			grdAllRecords.RootTable.Columns[35].Visible = true;
			if (optBothView.Checked)
			{
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[15].Visible = true;
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[21].Visible = true;
				grdAllRecords.RootTable.Columns[24].Visible = true;
				grdAllRecords.RootTable.Columns[27].Visible = true;
				grdAllRecords.RootTable.Columns[30].Visible = true;
				grdAllRecords.RootTable.Columns[33].Visible = true;
				grdAllRecords.RootTable.Columns[38].Visible = true;
				grdAllRecords.RootTable.Columns[8].Visible = true;
				grdAllRecords.RootTable.Columns[13].Visible = true;
				grdAllRecords.RootTable.Columns[16].Visible = true;
				grdAllRecords.RootTable.Columns[19].Visible = true;
				grdAllRecords.RootTable.Columns[22].Visible = true;
				grdAllRecords.RootTable.Columns[25].Visible = true;
				grdAllRecords.RootTable.Columns[28].Visible = true;
				grdAllRecords.RootTable.Columns[31].Visible = true;
				grdAllRecords.RootTable.Columns[34].Visible = true;
				grdAllRecords.RootTable.Columns[39].Visible = true;
			}
			else if (optRetail.Checked)
			{
				grdAllRecords.RootTable.Columns[7].Visible = true;
				grdAllRecords.RootTable.Columns[12].Visible = true;
				grdAllRecords.RootTable.Columns[15].Visible = true;
				grdAllRecords.RootTable.Columns[18].Visible = true;
				grdAllRecords.RootTable.Columns[21].Visible = true;
				grdAllRecords.RootTable.Columns[24].Visible = true;
				grdAllRecords.RootTable.Columns[27].Visible = true;
				grdAllRecords.RootTable.Columns[30].Visible = true;
				grdAllRecords.RootTable.Columns[33].Visible = true;
				grdAllRecords.RootTable.Columns[38].Visible = true;
				grdAllRecords.RootTable.Columns[8].Visible = false;
				grdAllRecords.RootTable.Columns[13].Visible = false;
				grdAllRecords.RootTable.Columns[16].Visible = false;
				grdAllRecords.RootTable.Columns[19].Visible = false;
				grdAllRecords.RootTable.Columns[22].Visible = false;
				grdAllRecords.RootTable.Columns[25].Visible = false;
				grdAllRecords.RootTable.Columns[28].Visible = false;
				grdAllRecords.RootTable.Columns[31].Visible = false;
				grdAllRecords.RootTable.Columns[34].Visible = false;
				grdAllRecords.RootTable.Columns[39].Visible = false;
				grdAllRecords.RootTable.Columns[36].Visible = false;
			}
			else if (optCost.Checked)
			{
				grdAllRecords.RootTable.Columns[8].Visible = true;
				grdAllRecords.RootTable.Columns[13].Visible = true;
				grdAllRecords.RootTable.Columns[16].Visible = true;
				grdAllRecords.RootTable.Columns[19].Visible = true;
				grdAllRecords.RootTable.Columns[22].Visible = true;
				grdAllRecords.RootTable.Columns[25].Visible = true;
				grdAllRecords.RootTable.Columns[28].Visible = true;
				grdAllRecords.RootTable.Columns[31].Visible = true;
				grdAllRecords.RootTable.Columns[34].Visible = true;
				grdAllRecords.RootTable.Columns[39].Visible = true;
				grdAllRecords.RootTable.Columns[36].Visible = true;
				grdAllRecords.RootTable.Columns[7].Visible = false;
				grdAllRecords.RootTable.Columns[12].Visible = false;
				grdAllRecords.RootTable.Columns[15].Visible = false;
				grdAllRecords.RootTable.Columns[18].Visible = false;
				grdAllRecords.RootTable.Columns[21].Visible = false;
				grdAllRecords.RootTable.Columns[24].Visible = false;
				grdAllRecords.RootTable.Columns[27].Visible = false;
				grdAllRecords.RootTable.Columns[30].Visible = false;
				grdAllRecords.RootTable.Columns[33].Visible = false;
				grdAllRecords.RootTable.Columns[38].Visible = false;
				grdAllRecords.RootTable.Columns[35].Visible = false;
			}
		}
	}

	private void ShowSummaryResult()
	{
		string text = "";
		text = " Select prodname, Sum(ClosingStock) ClosingStock, Sum(OpeningAmt) OpeningAmt, Sum(OpeningbAmt) OpeningbAmt, Sum(product_price) product_price, Sum(Avg_Cost_Price) Avg_Cost_Price, Sum(SI) SI, Sum(SIAmt) SIAmt, Sum(SIbAmt) SIbAmt, Sum(SO) SO, Sum(SOAmt) SOAmt, Sum(SObAmrt) SObAmrt, Sum(Sales) Sales, Sum(SalesAmt) SalesAmt, Sum(SIbAmt) SIbAmt, Sum(Retn) Retn, Sum(ReturnAmt) ReturnAmt, Sum(ReturnbAmt) ReturnbAmt, Sum(NetS) NetS, Sum(NetSA) NetSA, Sum(NetS) NetS, Sum(NetSBA) NetSBA, Sum(Production) Production, Sum(productionAmt) productionAmt, Sum(ProductionBAmt) ProductionBAmt, Sum(ProductionOut) ProductionOut, Sum(productionOutAmt) productionOutAmt,Sum(ProductionOutBAmt) ProductionOutBAmt, Sum(Phy) Phy, Sum(PhyAmt) PhyAmt, Sum(PhyAmt) PhyBAmt, 0 AS ChangePrice, 0 AS ChangeCost, 0 AS A, 0 AS B, 0 AS C From (  SELECT TOP 100 PERCENT ProductActicle.Product_Item_ID, ProductActicle.Product_number, ProductActicle.ProductCode, ProductActicle.prodname,  ProductActicle.field_code AS [Size], ProductActicle.combname, OpenningStock.ClosingStock, OpenningStock.OpeningAmt,  OpenningStock.OpeningbAmt, ProductActicle.product_price, ProductActicle.Avg_Cost_Price, TransStock.SI, TransStock.SIAmt,  TransStock.SIbAmt, TransStock.SO, TransStock.SOAmt, TransStock.SObAmrt, TransStock.Sales, TransStock.SalesAmt, TransStock.SalesbAmt, TransStock.Retn, TransStock.ReturnAmt, TransStock.ReturnbAmt,  TransStock.Sales - TransStock.Retn AS NetS, TransStock.SalesbAmt - TransStock.ReturnAmt AS NetSA, TransStock.SalesbAmt - TransStock.ReturnbAmt AS NetSBA, TransStock.Production, TransStock.productionAmt,  TransStock.ProductionBAmt, TransStock.ProductionOut, TransStock.productionOutAmt, TransStock.ProductionOutBAmt, TransStock.Phy , TransStock.PhyAmt, TransStock.PhyBAmt,0 as ChangePrice,0 as ChangeCost, 0 as A, 0 as B, 0 as C  FROM dbo.tblProductItem INNER JOIN ( " + getProductInformation() + ") ProductActicle ON dbo.tblProductItem.Product_Item_ID = ProductActicle.Product_Item_ID  LEFT OUTER JOIN  ( " + funGetStockMovement(UilstShop.SelectedIDs, Conversions.ToDate(dtFromDate.Text), Conversions.ToDate(dtToDate.Text)) + ") TransStock ON dbo.tblProductItem.Product_Item_ID = TransStock.Product_Item_ID LEFT OUTER JOIN  ( " + getStockOpening(Conversions.ToInteger(UilstShop.SelectedIDs), Conversions.ToDate(dtFromDate.Text), Conversions.ToDate(dtToDate.Text)) + ") OpenningStock ON dbo.tblProductItem.Product_Item_ID = OpenningStock.Product_Item_ID  ORDER BY ProductActicle.Product_number, ProductActicle.ProductCode, ProductActicle.field_code, ProductActicle.combname  ) Data GROUP BY prodname ";
		DALReports dALReports = new DALReports();
		DataTable dataTable = new DataTable();
		dataTable = dALReports.GetDataTable(text);
		grdAllRecords.DataSource = dataTable;
		grdAllRecords.DataSource = null;
		grdAllRecords.DataSource = dataTable;
	}
}
