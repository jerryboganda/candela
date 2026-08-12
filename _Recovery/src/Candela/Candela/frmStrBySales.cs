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
using Candela.My;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmStrBySales : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSTRInvLevel")]
	private TabControl _TabSTRInvLevel;

	[AccessedThroughProperty("TabPgSelection")]
	private TabPage _TabPgSelection;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cboShopPriority")]
	private ComboBox _cboShopPriority;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboSourceShopInvLevel")]
	private ComboBox _cboSourceShopInvLevel;

	[AccessedThroughProperty("cboSourceShop")]
	private ComboBox _cboSourceShop;

	[AccessedThroughProperty("lblPayment")]
	private Label _lblPayment;

	[AccessedThroughProperty("lstDestinationShops")]
	private uiListControl _lstDestinationShops;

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

	[AccessedThroughProperty("chkIncludeSourceQty")]
	private CheckBox _chkIncludeSourceQty;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("btnStep")]
	private Button _btnStep;

	[AccessedThroughProperty("ctrlProductSelection")]
	private uiCtrlReportCriteria _ctrlProductSelection;

	private frmProgressBar_Dynamic frmPrgBar;

	private DataTable dtShop;

	private DataTable dtProductHelp;

	private STROneToOne objModel;

	private DataTable dtSourceShop;

	private NameValueCollection mobjControlList;

	private bool DatalogEntry;

	internal virtual TabControl TabSTRInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSTRInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSTRInvLevel = value;
		}
	}

	internal virtual TabPage TabPgSelection
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgSelection;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgSelection = value;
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

	internal virtual ComboBox cboShopPriority
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboShopPriority;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboShopPriority_SelectedIndexChanged;
			if (_cboShopPriority != null)
			{
				_cboShopPriority.SelectedIndexChanged -= value2;
			}
			_cboShopPriority = value;
			if (_cboShopPriority != null)
			{
				_cboShopPriority.SelectedIndexChanged += value2;
			}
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

	internal virtual ComboBox cboSourceShopInvLevel
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSourceShopInvLevel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboSourceShopInvLevel = value;
		}
	}

	internal virtual ComboBox cboSourceShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboSourceShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboDestinationShop_DropDownClosed;
			KeyEventHandler value3 = cboSourceShop_KeyUp;
			if (_cboSourceShop != null)
			{
				_cboSourceShop.DropDownClosed -= value2;
				_cboSourceShop.KeyUp -= value3;
			}
			_cboSourceShop = value;
			if (_cboSourceShop != null)
			{
				_cboSourceShop.DropDownClosed += value2;
				_cboSourceShop.KeyUp += value3;
			}
		}
	}

	internal virtual Label lblPayment
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblPayment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblPayment = value;
		}
	}

	internal virtual uiListControl lstDestinationShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstDestinationShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstDestinationShops = value;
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

	internal virtual CheckBox chkIncludeSourceQty
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkIncludeSourceQty;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkIncludeSourceQty = value;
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

	internal virtual Button btnStep
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnStep;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnStep_Click;
			if (_btnStep != null)
			{
				_btnStep.Click -= value2;
			}
			_btnStep = value;
			if (_btnStep != null)
			{
				_btnStep.Click += value2;
			}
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
		this.TabSTRInvLevel = new System.Windows.Forms.TabControl();
		this.TabPgSelection = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnStep = new System.Windows.Forms.Button();
		this.chkIncludeSourceQty = new System.Windows.Forms.CheckBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.Label3 = new System.Windows.Forms.Label();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.ctrlProductSelection = new Candela.uiCtrlReportCriteria();
		this.Label2 = new System.Windows.Forms.Label();
		this.cboShopPriority = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.cboSourceShopInvLevel = new System.Windows.Forms.ComboBox();
		this.cboSourceShop = new System.Windows.Forms.ComboBox();
		this.lblPayment = new System.Windows.Forms.Label();
		this.lstDestinationShops = new Candela.uiListControl();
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
		this.TabSTRInvLevel.SuspendLayout();
		this.TabPgSelection.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabSTRInvLevel.Controls.Add(this.TabPgSelection);
		System.Windows.Forms.TabControl tabSTRInvLevel = this.TabSTRInvLevel;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabSTRInvLevel.Location = location;
		System.Windows.Forms.TabControl tabSTRInvLevel2 = this.TabSTRInvLevel;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabSTRInvLevel2.Margin = margin;
		this.TabSTRInvLevel.Name = "TabSTRInvLevel";
		System.Windows.Forms.TabControl tabSTRInvLevel3 = this.TabSTRInvLevel;
		location = new System.Drawing.Point(0, 0);
		tabSTRInvLevel3.Padding = location;
		this.TabSTRInvLevel.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSTRInvLevel4 = this.TabSTRInvLevel;
		System.Drawing.Size size = new System.Drawing.Size(1028, 557);
		tabSTRInvLevel4.Size = size;
		this.TabSTRInvLevel.TabIndex = 4;
		this.TabPgSelection.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgSelection = this.TabPgSelection;
		location = new System.Drawing.Point(4, 22);
		tabPgSelection.Location = location;
		System.Windows.Forms.TabPage tabPgSelection2 = this.TabPgSelection;
		margin = new System.Windows.Forms.Padding(0);
		tabPgSelection2.Margin = margin;
		this.TabPgSelection.Name = "TabPgSelection";
		this.TabPgSelection.RightToLeft = System.Windows.Forms.RightToLeft.No;
		System.Windows.Forms.TabPage tabPgSelection3 = this.TabPgSelection;
		size = new System.Drawing.Size(1020, 531);
		tabPgSelection3.Size = size;
		this.TabPgSelection.TabIndex = 0;
		this.TabPgSelection.Text = "STR by Sales";
		this.TabPgSelection.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(997, 527);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 34;
		this.GroupBox1.TabStop = false;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.btnStep);
		this.Panel2.Controls.Add(this.chkIncludeSourceQty);
		this.Panel2.Controls.Add(this.GroupBox4);
		this.Panel2.Controls.Add(this.GroupBox2);
		this.Panel2.Controls.Add(this.Label2);
		this.Panel2.Controls.Add(this.cboShopPriority);
		this.Panel2.Controls.Add(this.Label1);
		this.Panel2.Controls.Add(this.cboSourceShopInvLevel);
		this.Panel2.Controls.Add(this.cboSourceShop);
		this.Panel2.Controls.Add(this.lblPayment);
		this.Panel2.Controls.Add(this.lstDestinationShops);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(6, 10);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(985, 511);
		panel2.Size = size;
		this.Panel2.TabIndex = 0;
		this.btnStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnStep;
		location = new System.Drawing.Point(779, 463);
		button.Location = location;
		this.btnStep.Name = "btnStep";
		System.Windows.Forms.Button button2 = this.btnStep;
		size = new System.Drawing.Size(201, 43);
		button2.Size = size;
		this.btnStep.TabIndex = 48;
		this.btnStep.Text = "Move to Step 2";
		this.btnStep.UseVisualStyleBackColor = true;
		this.chkIncludeSourceQty.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox checkBox = this.chkIncludeSourceQty;
		location = new System.Drawing.Point(378, 74);
		checkBox.Location = location;
		this.chkIncludeSourceQty.Name = "chkIncludeSourceQty";
		System.Windows.Forms.CheckBox checkBox2 = this.chkIncludeSourceQty;
		size = new System.Drawing.Size(239, 24);
		checkBox2.Size = size;
		this.chkIncludeSourceQty.TabIndex = 14;
		this.chkIncludeSourceQty.Text = "Include Source Order Quantity";
		this.chkIncludeSourceQty.UseVisualStyleBackColor = true;
		this.GroupBox4.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox4.Controls.Add(this.dtpToDate);
		this.GroupBox4.Controls.Add(this.Label3);
		this.GroupBox4.Controls.Add(this.dtpFromDate);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox4;
		location = new System.Drawing.Point(375, 14);
		groupBox3.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox4;
		size = new System.Drawing.Size(325, 43);
		groupBox4.Size = size;
		this.GroupBox4.TabIndex = 47;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Sale Date Range";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(178, 17);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(138, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 2;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(154, 18);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(13, 13);
		label2.Size = size;
		this.Label3.TabIndex = 1;
		this.Label3.Text = "_";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(6, 17);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(138, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 0;
		this.GroupBox2.Controls.Add(this.ctrlProductSelection);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox2;
		location = new System.Drawing.Point(6, 107);
		groupBox5.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox2;
		size = new System.Drawing.Size(767, 399);
		groupBox6.Size = size;
		this.GroupBox2.TabIndex = 15;
		this.GroupBox2.TabStop = false;
		this.ctrlProductSelection.BackColor = System.Drawing.Color.Transparent;
		this.ctrlProductSelection.EnableSizeAndColor = true;
		this.ctrlProductSelection.IsServiceLineItem = false;
		Candela.uiCtrlReportCriteria obj = this.ctrlProductSelection;
		location = new System.Drawing.Point(7, 19);
		obj.Location = location;
		this.ctrlProductSelection.Name = "ctrlProductSelection";
		this.ctrlProductSelection.SelectedProduct = "";
		Candela.uiCtrlReportCriteria obj2 = this.ctrlProductSelection;
		size = new System.Drawing.Size(754, 374);
		obj2.Size = size;
		this.ctrlProductSelection.TabIndex = 1;
		this.ctrlProductSelection.WhereString = " AND tblDefProductPrice.end_date Is Null\r\n";
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(3, 48);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(132, 15);
		label4.Size = size;
		this.Label2.TabIndex = 46;
		this.Label2.Text = "Shop Priority";
		this.cboShopPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboShopPriority.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboShopPriority;
		location = new System.Drawing.Point(192, 42);
		comboBox.Location = location;
		this.cboShopPriority.Name = "cboShopPriority";
		System.Windows.Forms.ComboBox comboBox2 = this.cboShopPriority;
		size = new System.Drawing.Size(149, 21);
		comboBox2.Size = size;
		this.cboShopPriority.TabIndex = 6;
		this.cboShopPriority.Tag = "IsRequired";
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(3, 77);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(168, 15);
		label6.Size = size;
		this.Label1.TabIndex = 44;
		this.Label1.Text = "Source Shop Inv. Level";
		this.cboSourceShopInvLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSourceShopInvLevel.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboSourceShopInvLevel;
		location = new System.Drawing.Point(192, 74);
		comboBox3.Location = location;
		this.cboSourceShopInvLevel.Name = "cboSourceShopInvLevel";
		System.Windows.Forms.ComboBox comboBox4 = this.cboSourceShopInvLevel;
		size = new System.Drawing.Size(149, 21);
		comboBox4.Size = size;
		this.cboSourceShopInvLevel.TabIndex = 7;
		this.cboSourceShopInvLevel.Tag = "IsRequired";
		this.cboSourceShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboSourceShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.cboSourceShop;
		location = new System.Drawing.Point(192, 11);
		comboBox5.Location = location;
		this.cboSourceShop.Name = "cboSourceShop";
		System.Windows.Forms.ComboBox comboBox6 = this.cboSourceShop;
		size = new System.Drawing.Size(149, 21);
		comboBox6.Size = size;
		this.cboSourceShop.TabIndex = 5;
		this.cboSourceShop.Tag = "IsRequired";
		this.lblPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.lblPayment;
		location = new System.Drawing.Point(3, 14);
		label7.Location = location;
		this.lblPayment.Name = "lblPayment";
		System.Windows.Forms.Label label8 = this.lblPayment;
		size = new System.Drawing.Size(132, 15);
		label8.Size = size;
		this.lblPayment.TabIndex = 21;
		this.lblPayment.Text = "Source Shop";
		this.lstDestinationShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstDestinationShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstDestinationShops.BackColor = System.Drawing.Color.Transparent;
		this.lstDestinationShops.disableWhenChecked = false;
		this.lstDestinationShops.FBREnabled = false;
		this.lstDestinationShops.HeadingLabelName = "lblShops";
		this.lstDestinationShops.HeadingText = "Destination Shops";
		Candela.uiListControl obj3 = this.lstDestinationShops;
		location = new System.Drawing.Point(779, 8);
		obj3.Location = location;
		this.lstDestinationShops.Name = "lstDestinationShops";
		this.lstDestinationShops.OnlyActiveShops = false;
		this.lstDestinationShops.OnlyReplicatedShops = false;
		this.lstDestinationShops.ShopOwnerID = null;
		this.lstDestinationShops.ShowAddNewButton = false;
		this.lstDestinationShops.ShowFilterButton = true;
		this.lstDestinationShops.ShowInverse = true;
		this.lstDestinationShops.ShowMagnifierButton = false;
		this.lstDestinationShops.ShowNoCheck = false;
		this.lstDestinationShops.ShowResetAllButton = false;
		this.lstDestinationShops.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstDestinationShops;
		size = new System.Drawing.Size(201, 449);
		obj4.Size = size;
		this.lstDestinationShops.TabIndex = 8;
		this.lstDestinationShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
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
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(0, 556);
		panel3.Location = location;
		System.Windows.Forms.Panel panel4 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel4.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel5 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel5.Size = size;
		this.Panel1.TabIndex = 5;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 8;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 2;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 7;
		this.btnPrevious.TabStop = false;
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
		this.btnDelete.TabIndex = 3;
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
		this.btnNext.TabIndex = 6;
		this.btnNext.TabStop = false;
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
		this.btnUpdate.TabIndex = 4;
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
		this.btnLast.TabIndex = 5;
		this.btnLast.TabStop = false;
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
		this.btnSave.TabIndex = 0;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 1;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1024, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabSTRInvLevel);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmStrBySales";
		this.Text = "STR By Shop Sales";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.TabSTRInvLevel.ResumeLayout(false);
		this.TabPgSelection.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public frmStrBySales()
	{
		base.Activated += frmStrBySales_Activated;
		base.FormClosing += frmStrBySales_FormClosing;
		base.KeyDown += frmStrBySales_KeyDown;
		base.Load += frmStrBySales_Load;
		__ENCAddToList(this);
		dtProductHelp = new DataTable();
		DatalogEntry = false;
		try
		{
			InitializeComponent();
			bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"), out DatalogEntry);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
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
			string text = "";
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, " closing_date is null ");
				cboSourceShop.DataSource = filterDataFromDataTable;
				cboSourceShop.DisplayMember = "Shop";
				cboSourceShop.ValueMember = "Shop ID";
				lstDestinationShops.ListItem.DataSource = null;
				lstDestinationShops.ListItem.DisplayMember = "Shop";
				lstDestinationShops.ListItem.ValueMember = "Shop ID";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				lstDestinationShops.ListItem.DataSource = dataTable;
				lstDestinationShops.ListItem.SelectedIndex = -1;
			}
			else if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, "[Shop ID] = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + " and closing_date is null ");
				cboSourceShop.DataSource = filterDataFromDataTable2;
				cboSourceShop.DisplayMember = "Shop";
				cboSourceShop.ValueMember = "Shop ID";
				lstDestinationShops.ListItem.DataSource = null;
				lstDestinationShops.ListItem.DisplayMember = "Shop";
				lstDestinationShops.ListItem.ValueMember = "Shop ID";
				DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dataTable.Rows.RemoveAt(0);
				}
				lstDestinationShops.ListItem.DataSource = dataTable;
				lstDestinationShops.ListItem.SelectedIndex = -1;
			}
			cboSourceShopInvLevel.Items.Add("Send All");
			cboSourceShopInvLevel.Items.Add("Keep Min");
			cboSourceShopInvLevel.Items.Add("Keep Opt");
			cboSourceShopInvLevel.Items.Add("Keep Max");
			cboSourceShopInvLevel.SelectedIndex = 0;
			STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
			DataTable dataTable2 = new DataTable();
			dataTable2 = sTROneToManyDAL.GetAll();
			DataRow dataRow = dataTable2.NewRow();
			dataRow["template_name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow, 0);
			cboShopPriority.DataSource = dataTable2;
			cboShopPriority.DisplayMember = "template_name";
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
		try
		{
			objModel = new STROneToOne();
			objModel.FromShopID = Conversions.ToInteger(cboSourceShop.SelectedValue);
			objModel.Inc_SourceQty = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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
		try
		{
			if (ctrlProductSelection.lstLineItems.SelectedIDs.Length == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValueRequired"));
				ctrlProductSelection.lstLineItems.ListItem.Focus();
				result = false;
				return result;
			}
			if (cboSourceShop.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceShopValidation"));
				cboSourceShop.Focus();
				result = false;
				return result;
			}
			if (lstDestinationShops.ListItem.SelectedIndex == -1)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDestShopValidation"));
				lstDestinationShops.Focus();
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
		btnFirst.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
		btnLast.Enabled = false;
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnUpdate.Enabled = false;
		btnNew.Enabled = false;
		btnCancel.Enabled = false;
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

	private void frmStrBySales_Activated(object sender, EventArgs e)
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

	private void frmStrBySales_FormClosing(object sender, FormClosingEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmStrBySales_KeyDown(object sender, KeyEventArgs e)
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
					Update();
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
			else
			{
				if (e.Control & (e.KeyCode == Keys.E))
				{
					return;
				}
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "STR by sales");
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
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmStrBySales_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			ctrlProductSelection.ConfigureControl();
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			KeyPreview = true;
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
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ReSetControls();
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
		}
	}

	private void cboDestinationShop_DropDownClosed(object sender, EventArgs e)
	{
		try
		{
			STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
			if (cboShopPriority.SelectedIndex > 0)
			{
				DataTable dataTable = new DataTable();
				dataTable = sTROneToManyDAL.GetShop_ShopPriority(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType, ModUtlVariables.gObjUserInfo.UserID, Conversions.ToInteger(cboSourceShop.SelectedValue), cboShopPriority.Text);
				lstDestinationShops.ListItem.DataSource = dataTable;
				lstDestinationShops.ListItem.DisplayMember = "Shop";
				lstDestinationShops.ListItem.ValueMember = "Shop ID";
			}
			else
			{
				dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtShop.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
				{
					dtShop.Rows.RemoveAt(0);
				}
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboSourceShop.SelectedValue), ")")));
				lstDestinationShops.ListItem.DataSource = filterDataFromDataTable;
				lstDestinationShops.ListItem.DisplayMember = "Shop";
				lstDestinationShops.ListItem.ValueMember = "Shop ID";
			}
			lstDestinationShops.ListItem.SelectedIndex = -1;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboShopPriority_SelectedIndexChanged(object sender, EventArgs e)
	{
		cboDestinationShop_DropDownClosed(RuntimeHelpers.GetObjectValue(sender), e);
	}

	private void btnStep_Click(object sender, EventArgs e)
	{
		if (!IsValidate())
		{
			return;
		}
		Application.DoEvents();
		Application.DoEvents();
		frmPrgBar = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, 10, "Filling Products");
		Application.DoEvents();
		checked
		{
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			Application.DoEvents();
			dtProductHelp = Validate_SelectionCriteria();
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			if (dtProductHelp.Rows.Count <= 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSTRRecNotExisitValidation"));
				frmPrgBar.Close();
				return;
			}
			STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			DataTable dtSrcShop = FillSourceShop();
			DataTable dtDestShop = FillDestinationShops();
			DataTable dataTable = Merge_STRQty(dtSrcShop, dtDestShop);
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmPrgBar.PB.Value = 0;
			frmPrgBar.PB.Maximum = 10;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmPrgBar.lblStatus.Text = "Performing final steps....";
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			Shop shop = new Shop();
			DataRowView dataRowView = (DataRowView)cboSourceShop.SelectedItem;
			shop.ShopID = Conversions.ToInteger(dataRowView["Shop ID"].ToString());
			shop.ShopName = dataRowView["Shop"].ToString();
			shop.ShopCode = dataRowView["Shop Code"].ToString();
			shop.IncludeSourceQty = false;
			shop.STRMode = "OneToMany";
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			MDIParent1 mdiParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mdiParent = (MDIParent1)openForm;
				}
			}
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			foreach (Form openForm2 in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm2.Name, MyProject.Forms.frmSTRBeforeGeneration.Name, TextCompare: false) == 0)
				{
					openForm2.BringToFront();
					return;
				}
			}
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			frmSTRBeforeGeneration frmSTRBeforeGeneration2 = new frmSTRBeforeGeneration(dtProductHelp, dtSourceShop, shop);
			ModUtlGlobalFunctions.ApplyStyleSheet(frmSTRBeforeGeneration2, "frmSTRBeforeGeneration");
			frmSTRBeforeGeneration2.ControlBox = true;
			frmSTRBeforeGeneration2.FormBorderStyle = FormBorderStyle.Sizable;
			frmSTRBeforeGeneration2.MaximizeBox = true;
			frmSTRBeforeGeneration2.WindowState = FormWindowState.Maximized;
			frmSTRBeforeGeneration2.MdiParent = mdiParent;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			frmPrgBar.Dispose();
			frmSTRBeforeGeneration2.Load -= frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load;
			frmSTRBeforeGeneration2.Show();
			Application.DoEvents();
			frmSTRBeforeGeneration2.Load += frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load;
			frmSTRBeforeGeneration2.frmSTRBeforeGeneration_Load(null, null);
		}
	}

	private void cboSourceShop_KeyUp(object sender, KeyEventArgs e)
	{
		STROneToManyDAL sTROneToManyDAL = new STROneToManyDAL();
		if (e.KeyCode != Keys.Down)
		{
			return;
		}
		if (cboShopPriority.SelectedIndex > 0)
		{
			DataTable dataTable = new DataTable();
			dataTable = sTROneToManyDAL.GetShop_ShopPriority(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType, ModUtlVariables.gObjUserInfo.UserID, Conversions.ToInteger(cboSourceShop.SelectedValue), cboShopPriority.Text);
			lstDestinationShops.ListItem.DataSource = dataTable;
			lstDestinationShops.ListItem.DisplayMember = "Shop";
			lstDestinationShops.ListItem.ValueMember = "Shop ID";
		}
		else
		{
			dtShop = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dtShop.Rows[0]["Shop"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dtShop.Rows.RemoveAt(0);
			}
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dtShop, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Closing_Date] is null and [Shop ID] not in (", cboSourceShop.SelectedValue), ")")));
			lstDestinationShops.ListItem.DataSource = filterDataFromDataTable;
			lstDestinationShops.ListItem.DisplayMember = "Shop";
			lstDestinationShops.ListItem.ValueMember = "Shop ID";
		}
		lstDestinationShops.ListItem.SelectedIndex = -1;
	}

	private void FillShopInvLevel()
	{
		DataTable dataTable = new DataTable();
		dataTable.Columns.Add("Shop_ID", typeof(int));
		dataTable.Columns.Add("Shop", typeof(string));
		dataTable.Columns.Add("First", typeof(string));
		dataTable.Columns.Add("Second", typeof(string));
		dataTable.Columns.Add("Third", typeof(string));
		checked
		{
			int num = lstDestinationShops.ListItem.SelectedItems.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataRowView dataRowView = (DataRowView)lstDestinationShops.ListItem.SelectedItems[num2];
				DataRow dataRow = dataTable.NewRow();
				dataRow["Shop_ID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
				dataRow["Shop"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
				dataRow["First"] = "";
				dataRow["Second"] = "";
				dataRow["Third"] = "";
				dataTable.Rows.Add(dataRow);
				num2++;
			}
			UniqueConstraint constraint = new UniqueConstraint("ShopID", dataTable.Columns["Shop_ID"], isPrimaryKey: true);
			dataTable.Constraints.Add(constraint);
		}
	}

	private DataTable Validate_SelectionCriteria()
	{
		string text = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only"), "True", TextCompare: false) != 0) ? "SELECT distinct tblDefProducts.Product_Pic, case when tbldeflineitems.isassortmentenabled=1 then tbldefProducts.Product_code +'-'+ tbldefsizes.field_code +'-'+ tbldefcombinItions.field_code  else tblDefProducts.Product_number end as PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID " : "SELECT distinct tblDefProducts.Product_Pic, tblDefProducts.Product_number PrdCode, tblDefProducts.Item_Name as PrdName, tblProductItem.Product_Item_ID as PrdItemID, tblProductItem.Combinition_ID as ColorID, tblDefSizes.field_code AS SizeCode, tblDefSizes.field_name AS SizeName, tblDefCombinitions.field_code AS ColorCode, tblDefCombinitions.field_name AS ColorName,  tblProductItem.Size_ID as SizeID ");
		text = text + " FROM tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblDefProductPrice ON        tblDefProductPrice.product_item_id = tblProductItem.product_item_id Inner Join  tblSalesLineItems on tblsalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID inner join  tblSales on tblsales.shop_id = tblSalesLineItems.Shop_ID and tblSales.Sale_ID = tblSaleslineItems.Sale_ID inner join tbldeflineitems on tbldeflineitems.line_item_id =tbldefproducts.line_item_id  WHERE 1=1 and   " + ctrlProductSelection.WhereString + " and tblSales.sale_date between '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + " 00:00:00' and '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + " 23:59:59' and tblSales.shop_ID in ( " + lstDestinationShops.SelectedIDs + ")";
		DataTable dataTable = new DALReports().GetDataTable(text);
		DataTable dataTable2 = new DataTable();
		dataTable2.Columns.Add("Sr No", typeof(int));
		dataTable2.Columns["Sr No"].AutoIncrement = true;
		dataTable2.Columns["Sr No"].AutoIncrementSeed = 1L;
		dataTable2.Columns["Sr No"].AutoIncrementStep = 1L;
		dataTable2.Merge(dataTable);
		return dataTable2;
	}

	private DataTable CreateSourceShop()
	{
		DataTable dataTable = new DataTable();
		if (dataTable.Columns.Count <= 0)
		{
			DataColumn column = new DataColumn("ShopID", typeof(int));
			dataTable.Columns.Add(column);
			DataColumn column2 = new DataColumn("ShopCode", typeof(string));
			dataTable.Columns.Add(column2);
			DataColumn column3 = new DataColumn("ShopName", typeof(string));
			dataTable.Columns.Add(column3);
		}
		UniqueConstraint constraint = new UniqueConstraint("ShopCode", dataTable.Columns["ShopCode"], isPrimaryKey: true);
		dataTable.Constraints.Add(constraint);
		foreach (object selectedItem in lstDestinationShops.ListItem.SelectedItems)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(selectedItem);
			DataRow dataRow = dataTable.NewRow();
			DataRowView dataRowView = (DataRowView)objectValue;
			dataRow["ShopID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
			dataRow["ShopName"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
			dataRow["ShopCode"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop Code"]);
			dataTable.Rows.Add(dataRow);
		}
		return dataTable;
	}

	private DataTable Merge_STRQty(DataTable dtSrcShop, DataTable dtDestShop)
	{
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(double);
		if (!dtProductHelp.Columns.Contains("Source Qty"))
		{
			dataColumn.ColumnName = "Source Qty";
			dtProductHelp.Columns.Add(dataColumn);
		}
		dtSourceShop = CreateSourceShop();
		Application.DoEvents();
		frmPrgBar.PB.Value = 0;
		Application.DoEvents();
		frmPrgBar.lblStatus.Text = "Merging STR Qty....";
		Application.DoEvents();
		checked
		{
			frmPrgBar.PB.Maximum = dtSourceShop.Rows.Count + 1;
			Application.DoEvents();
			int num = dtSourceShop.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataColumn dataColumn2 = new DataColumn();
				dataColumn2.DataType = typeof(int);
				DataColumn dataColumn3 = new DataColumn();
				dataColumn3.DataType = typeof(double);
				DataColumn dataColumn4 = new DataColumn();
				dataColumn4.DataType = typeof(double);
				if (!dtProductHelp.Columns.Contains(dtSourceShop.Rows[num2]["ShopCode"].ToString()))
				{
					dataColumn3.ColumnName = dtSourceShop.Rows[num2]["ShopCode"].ToString();
					dtProductHelp.Columns.Add(dataColumn3);
				}
				if (!dtProductHelp.Columns.Contains(dtSourceShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal"))
				{
					dataColumn4.ColumnName = dtSourceShop.Rows[num2]["ShopCode"].ToString() + "-Prev Bal";
					dtProductHelp.Columns.Add(dataColumn4);
				}
				Application.DoEvents();
				frmPrgBar.Value = num2;
				num2++;
			}
			DataColumn dataColumn5 = new DataColumn();
			DataColumn dataColumn6 = new DataColumn();
			dataColumn5.DataType = typeof(double);
			dataColumn6.DataType = typeof(double);
			dataColumn5.ColumnName = "Total Order Qty";
			dataColumn6.ColumnName = "Src.Bal Qty";
			if (!dtProductHelp.Columns.Contains("Total Order Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn5);
			}
			if (!dtProductHelp.Columns.Contains("Src.Bal Qty"))
			{
				dtProductHelp.Columns.Add(dataColumn6);
			}
			STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
			Application.DoEvents();
			frmPrgBar.PB.Maximum += dtProductHelp.Rows.Count + 1;
			Application.DoEvents();
			int num5 = dtProductHelp.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataRow dataRow = dtSrcShop.Rows.Find(RuntimeHelpers.GetObjectValue(dtProductHelp.Rows[num6]["PrdItemID"]));
				if (dataRow != null)
				{
					dtProductHelp.Rows[num6]["Source Qty"] = RuntimeHelpers.GetObjectValue(dataRow["Source Qty"]);
				}
				Application.DoEvents();
				frmPrgBar.PB.Value = num6;
				num6++;
			}
			Application.DoEvents();
			frmPrgBar.PB.Maximum += dtProductHelp.Rows.Count + 1;
			Application.DoEvents();
			int num8 = dtProductHelp.Rows.Count - 1;
			int num9 = 0;
			double num16 = default(double);
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 > num4)
				{
					break;
				}
				double num11 = 0.0;
				int num12 = dtProductHelp.Columns.Count - 3;
				int num13 = 12;
				while (true)
				{
					int num14 = num13;
					num4 = num12;
					if (num14 > num4)
					{
						break;
					}
					DataRow dataRow2 = dtSrcShop.Rows.Find(RuntimeHelpers.GetObjectValue(dtProductHelp.Rows[num9]["PrdItemID"]));
					if (dataRow2 != null)
					{
						DataRow dataRow3 = dtSourceShop.Rows.Find(dtProductHelp.Columns[num13].Caption);
						string[] keys = new string[2]
						{
							Conversions.ToString(dtProductHelp.Rows[num9]["PrdItemID"]),
							Conversions.ToString(dataRow3["ShopID"])
						};
						DataRow dataRow4 = dtDestShop.Rows.Find(keys);
						if (dataRow4 != null && Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow4["IsBlocked"], "")) != 1.0)
						{
							num11 = Conversions.ToDouble(dtProductHelp.Rows[num9]["Source Qty"]);
							double num15 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num9][num13], ""));
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow2["InvLevelQty"], ""))), 0, TextCompare: false))
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreaterEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow2["InvLevelQty"], ""))), Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow4["Sales Qty"], "")), TextCompare: false))
								{
									num16 = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow4["Sales Qty"], ""));
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLessEqual(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow2["InvLevelQty"], ""))), dataRow4["Sales Qty"], TextCompare: false))
								{
									num16 = Conversions.ToDouble(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["Source qty"], Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow2["InvLevelQty"], ""))));
								}
								dtProductHelp.Rows[num9][num13] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dtProductHelp.Rows[num9][num13], "")) + num16;
								dataRow2["Source qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["Source qty"], num16);
							}
						}
						dtProductHelp.Rows[num9][num13 + 1] = Conversion.Val(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(dataRow4["Current Qty"], ""));
					}
					num13 += 2;
				}
				Application.DoEvents();
				frmPrgBar.PB.Value = num9;
				num9++;
			}
			return dtProductHelp;
		}
	}

	private DataTable FillProductsAndShops()
	{
		checked
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstDestinationShops.SelectedIDs, "", TextCompare: false) == 0)
			{
				MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
			}
			else
			{
				string strSql = "SELECT  tblProductItem.Product_Item_ID, tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code AS [Product Code], tblDefProducts.Item_Name as [Product Name],tblDefSizes.Field_Name as Size, tblDefCombinitions.field_name as Color, null as shop_id, '' as Shop, '' as Shop_Code, '' as [First], '' as [Second], '' as [Third]    FROM tblDefCombinitions INNER JOIN tblDefSizes INNER JOIN tblProductItem ON tblDefSizes.size_id = tblProductItem.Size_ID  ON tblDefCombinitions.combinition_id = tblProductItem.Combinition_ID RIGHT OUTER JOIN tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id   INNER JOIN tblDefProductPrice ON        tblDefProductPrice.product_item_id = tblProductItem.product_item_id  WHERE 1= 1 and  " + ctrlProductSelection.WhereString + " ORDER BY tblProductItem.Product_Item_ID,tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefCombinitions.sort_order, tblDefCombinitions.field_code, tblDefSizes.sort_order, tblDefSizes.field_name";
				DataTable dataTable = new DALReports().GetDataTable(strSql);
				if (dataTable.Rows.Count != 0)
				{
					Application.DoEvents();
					DataTable dataTable2 = new DataTable();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, dataTable.Rows.Count, "STR By Sales");
					Application.DoEvents();
					Application.DoEvents();
					dataTable2 = dataTable.Clone();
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
						frmProgressBar_Dynamic2.PB.Value = num2;
						int num5 = lstDestinationShops.ListItem.SelectedItems.Count - 1;
						int num6 = 0;
						while (true)
						{
							int num7 = num6;
							num4 = num5;
							if (num7 > num4)
							{
								break;
							}
							DataRowView dataRowView = (DataRowView)lstDestinationShops.ListItem.SelectedItems[num6];
							DataRow dataRow = dataTable2.NewRow();
							dataRow["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Product_Item_ID"]);
							dataRow["Product Code"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Product Code"]);
							dataRow["Size"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Size"]);
							dataRow["Color"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Color"]);
							dataRow["Shop_ID"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop ID"]);
							dataRow["Shop_Code"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop Code"]);
							dataRow["Shop"] = RuntimeHelpers.GetObjectValue(dataRowView["Shop"]);
							dataRow["Product Name"] = RuntimeHelpers.GetObjectValue(dataTable.Rows[num2]["Product name"]);
							dataTable2.Rows.Add(dataRow);
							num6++;
						}
						num2++;
					}
					string sort = dataTable2.Columns["Product_Item_Id"].ToString();
					dataTable2.DefaultView.Sort = sort;
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.Dispose();
					return dataTable2;
				}
				MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("Record Not Found"));
			}
			DataTable result = default(DataTable);
			return result;
		}
	}

	private DataTable FillSourceShop()
	{
		STROneToOneDAL sTROneToOneDAL = new STROneToOneDAL();
		DataTable dataTable = new DataTable();
		objModel = new STROneToOne();
		Application.DoEvents();
		checked
		{
			frmPrgBar.PB.Value++;
			objModel.FromShopID = Conversions.ToInteger(cboSourceShop.SelectedValue);
			objModel.Inc_SourceQty = Conversions.ToBoolean(Interaction.IIf(chkIncludeSourceQty.Checked, 1, 0));
			Application.DoEvents();
			frmPrgBar.lblStatus.Text = "Getting Product Items....";
			Application.DoEvents();
			frmPrgBar.PB.Value = 0;
			frmPrgBar.PB.Maximum = dtProductHelp.Rows.Count + 1;
			int num = dtProductHelp.Rows.Count - 1;
			int num2 = 0;
			string text = default(string);
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				text = text + "," + dtProductHelp.Rows[num2][4].ToString();
				Application.DoEvents();
				frmPrgBar.PB.Value = num2;
				num2++;
			}
			objModel.Product_Item_IDs = Strings.Mid(text, 2, Strings.Len(text));
			if (cboSourceShopInvLevel.SelectedIndex == 1)
			{
				objModel.InvLevel_ColName = "Min_Level";
			}
			else if (cboSourceShopInvLevel.SelectedIndex == 2)
			{
				objModel.InvLevel_ColName = "Opt_Level";
			}
			else if (cboSourceShopInvLevel.SelectedIndex == 3)
			{
				objModel.InvLevel_ColName = "Max_Level";
			}
			else
			{
				objModel.InvLevel_ColName = "0";
			}
			Application.DoEvents();
			Application.DoEvents();
			frmPrgBar.PB.Maximum = 13;
			frmPrgBar.PB.Value = 1;
			Application.DoEvents();
			Application.DoEvents();
			frmPrgBar.lblStatus.Text = "Getting Stock....";
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			DataTable dataTable2 = new DAL.DALReports().GetDataTable(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("exec sp_stock '" + CBOCollectionDAL.GetServerDateTime().ToString("yyyy-MM-dd"), " 23:59:59', "), cboSourceShop.SelectedValue), " , 'tbldefproductprice.end_date is null'")));
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			DataView defaultView = dataTable2.DefaultView;
			defaultView.RowFilter = "Product_Item_ID in (" + objModel.Product_Item_IDs + ")";
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			dataTable2 = defaultView.ToTable();
			Application.DoEvents();
			frmPrgBar.PB.Value++;
			if (chkIncludeSourceQty.Checked)
			{
				string text2 = "select a.currentqty, a.str_qty, a.invlevelqty, isnull(a.currentqty,0) - isnull(a.str_qty,0) as [Source Qty],  a.product_item_id, a.shop_id from (SELECT     ISNULL(Inv.quantity, 0) AS CurrentQty, STR.STR_Qty, ISNULL(Inv_Level.Inv_LevelQty, 0) AS InvLevelQty, Inv.Product_Item_ID,   " + Conversions.ToString(objModel.FromShopID) + " as shop_id FROM         dbo.tblShopProductInventory Inv left OUTER JOIN  (SELECT     TOP 100 PERCENT dbo.tblStrItems.Product_Item_ID, SUM(dbo.tblStrItems.str_quantity) AS STR_Qty, dbo.tblStrs.dispatch_shop_id  FROM          dbo.tblStrs INNER JOIN dbo.tblStrItems ON dbo.tblStrs.str_id = dbo.tblStrItems.str_id INNER JOIN  dbo.tblProductItem ON dbo.tblStrItems.Product_Item_ID = dbo.tblProductItem.Product_Item_ID LEFT OUTER JOIN  dbo.tblStrItemAdjustment ON dbo.tblStrItems.str_item_id = dbo.tblStrItemAdjustment.str_item_id AND   dbo.tblStrItems.Dispatch_Shop_ID = dbo.tblStrItemAdjustment.Dispatch_Shop_ID AND   dbo.tblStrItems.Receive_Shop_ID = dbo.tblStrItemAdjustment.Receive_Shop_ID ";
				if (DatalogEntry)
				{
					text2 += " AND tblStrItems.Str_ID = tblStrItemAdjustment.Str_ID ";
				}
				text2 = text2 + " WHERE      (dbo.tblStrs.dispatch_status = 'Awaited') AND (dbo.tblStrs.dispatch_shop_id = " + Conversions.ToString(objModel.FromShopID) + ")  GROUP BY dbo.tblStrItems.Product_Item_ID, dbo.tblStrs.dispatch_shop_id) STR ON Inv.Product_Item_ID = STR.Product_Item_ID AND   Inv.shop_id = STR.dispatch_shop_id LEFT OUTER JOIN (SELECT     shop_id, Product_Item_ID, " + objModel.InvLevel_ColName + " AS Inv_LevelQty  FROM          dbo.tblDefProductInvLevelNBlock) Inv_Level ON Inv.shop_id = Inv_Level.shop_id AND Inv.Product_Item_ID = Inv_Level.Product_Item_ID where inv.shop_id = " + Conversions.ToString(objModel.FromShopID) + " and inv.product_item_id in (" + objModel.Product_Item_IDs + "))a  where a.product_item_id in (" + objModel.Product_Item_IDs + ") order by a.product_item_id";
				dataTable = new DAL.DALReports().GetDataTable(text2);
				UniqueConstraint constraint = new UniqueConstraint("SKUID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint);
				Application.DoEvents();
				frmPrgBar.PB.Value = 0;
				frmPrgBar.lblStatus.Text = "Filling Source Shop....";
				Application.DoEvents();
				frmPrgBar.PB.Maximum = dataTable2.Rows.Count;
				foreach (DataRow row in dataTable2.Rows)
				{
					DataRow dataRow2 = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(row["Product_Item_ID"]));
					if (dataRow2 != null)
					{
						dataRow2["currentqty"] = RuntimeHelpers.GetObjectValue(row["closingstock"]);
						dataRow2["Source Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow2["currentqty"], Conversion.Val(dataRow2["str_qty"].ToString()));
						Application.DoEvents();
						frmPrgBar.PB.Value++;
					}
				}
			}
			else
			{
				dataTable = sTROneToOneDAL.GetShopProductQtyCrnt_invLevel(objModel);
				UniqueConstraint constraint2 = new UniqueConstraint("SKUID", dataTable.Columns["Product_Item_ID"], isPrimaryKey: true);
				dataTable.Constraints.Add(constraint2);
				Application.DoEvents();
				frmPrgBar.PB.Value = 0;
				frmPrgBar.lblStatus.Text = "Filling Source Shop....";
				Application.DoEvents();
				frmPrgBar.PB.Maximum = dataTable2.Rows.Count;
				foreach (DataRow row2 in dataTable2.Rows)
				{
					DataRow dataRow4 = dataTable.Rows.Find(RuntimeHelpers.GetObjectValue(row2["Product_Item_ID"]));
					if (dataRow4 != null)
					{
						dataRow4["Source Qty"] = RuntimeHelpers.GetObjectValue(row2["closingstock"]);
						Application.DoEvents();
						frmPrgBar.PB.Value++;
					}
				}
			}
			return dataTable;
		}
	}

	private DataTable FillDestinationShops()
	{
		DataTable dataTable = FillProductsAndShops();
		objModel = new STROneToOne();
		string strSql = "Select Product_Item_ID, sum(CurrentQty) as CurrentQty , Shop_ID from( SELECT     Inv.Product_Item_ID, Inv.shop_id, ISNULL(Inv.quantity, 0)  AS  CurrentQty  FROM tblShopProductInventory AS Inv WHERE     (Inv.shop_id IN (" + lstDestinationShops.SelectedIDs + "))  UNION All SELECT   tblStrItems.Product_Item_ID,   tblStrs.receive_shop_id shop_ID, SUM(tblStrItems.dispatch_quantity) AS  CurrentQty  FROM tblStrs INNER JOIN tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN   tblProductItem AS tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID inner join tbldefProducts on  tbldefProducts.Product_ID = tblProductItem.Product_ID inner join tbldefProductPrice on tbldefProductPrice.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE      (tblStrs.str_status = 'Open') AND (tblStrs.dispatch_status = 'Dispatched') AND (tblStrs.receive_status = 'Awaited') AND  (tblStrs.receive_shop_id IN (" + lstDestinationShops.SelectedIDs + ") and " + ctrlProductSelection.WhereString + ") GROUP BY tblStrs.receive_shop_id, tblStrItems.Product_Item_ID) a  group by product_item_id, shop_id order by product_item_id, shop_id  ";
		DataTable dataTable2 = new DALReports().GetDataTable(strSql);
		DataColumn[] columns = new DataColumn[2]
		{
			dataTable2.Columns["Product_Item_ID"],
			dataTable2.Columns["Shop_ID"]
		};
		dataTable2.Constraints.Add("PK", columns, primaryKey: true);
		strSql = "Select Product_Item_ID, Shop_ID from tblProductsBlocked where Shop_ID in (" + lstDestinationShops.SelectedIDs + ") order by product_item_id, shop_id ";
		DataTable dataTable3 = new DALReports().GetDataTable(strSql);
		DataColumn[] columns2 = new DataColumn[2]
		{
			dataTable3.Columns["Product_Item_ID"],
			dataTable3.Columns["Shop_ID"]
		};
		dataTable3.Constraints.Add("PKBlk", columns2, primaryKey: true);
		strSql = "SELECT     tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id, SUM(tblSalesLineItems.qty) AS Qty  FROM         tblSales INNER JOIN tblSalesLineItems ON tblSales.shop_id = tblSalesLineItems.shop_id AND tblSales.sale_id = tblSalesLineItems.sale_id INNER JOIN  tblProductItem ON tblSalesLineItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN tblDefProductPrice ON tblProductItem.Product_Item_ID = tblDefProductPrice.product_item_id INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id  Where  1= 1 AND tblsales.shop_id IN(" + lstDestinationShops.SelectedIDs + ") And  LEFT(CONVERT(varchar, tblSales.sale_date, 120), 10) <= '" + dtpToDate.Value.Date.ToString("yyyy-MM-dd") + "' And Left(CONVERT(VarChar, tblSales.Sale_date, 120), 10) >= '" + dtpFromDate.Value.Date.ToString("yyyy-MM-dd") + "' and " + ctrlProductSelection.WhereString + " GROUP BY tblSalesLineItems.Product_Item_ID, tblSalesLineItems.shop_id";
		DataTable dataTable4 = new DALReports().GetDataTable(strSql);
		DataColumn[] columns3 = new DataColumn[2]
		{
			dataTable4.Columns["Product_Item_ID"],
			dataTable4.Columns["Shop_ID"]
		};
		dataTable4.Constraints.Add("PKSales", columns3, primaryKey: true);
		DataColumn dataColumn = new DataColumn();
		dataColumn.DataType = typeof(double);
		dataColumn.ColumnName = "Current Qty";
		DataColumn dataColumn2 = new DataColumn();
		dataColumn2.DataType = typeof(short);
		dataColumn2.ColumnName = "IsBlocked";
		DataColumn dataColumn3 = new DataColumn();
		dataColumn3.DataType = typeof(double);
		dataColumn3.ColumnName = "Sales Qty";
		DataColumn dataColumn4 = new DataColumn();
		dataColumn4.DataType = typeof(double);
		dataColumn4.ColumnName = "Str Qty";
		if (!dataTable.Columns.Contains("Current Qty"))
		{
			dataTable.Columns.Add(dataColumn);
		}
		if (!dataTable.Columns.Contains("IsBlocked"))
		{
			dataTable.Columns.Add(dataColumn2);
		}
		if (!dataTable.Columns.Contains("Sales Qty"))
		{
			dataTable.Columns.Add(dataColumn3);
		}
		if (!dataTable.Columns.Contains("Str Qty"))
		{
			dataTable.Columns.Add(dataColumn4);
		}
		Application.DoEvents();
		Application.DoEvents();
		frmPrgBar.PB.Value = 0;
		frmPrgBar.lblStatus.Text = "Filling Destination Shops....";
		Application.DoEvents();
		frmPrgBar.PB.Maximum = dataTable.Rows.Count;
		checked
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
				frmPrgBar.PB.Value = num2;
				string[] keys = new string[2]
				{
					Conversions.ToString(dataTable.Rows[num2]["Product_Item_ID"]),
					Conversions.ToString(dataTable.Rows[num2]["Shop_ID"])
				};
				DataRow dataRow = dataTable2.Rows.Find(keys);
				if (dataRow != null)
				{
					dataTable.Rows[num2]["Current Qty"] = RuntimeHelpers.GetObjectValue(dataRow["CurrentQty"]);
				}
				string[] keys2 = new string[2]
				{
					Conversions.ToString(dataTable.Rows[num2]["Product_Item_ID"]),
					Conversions.ToString(dataTable.Rows[num2]["Shop_ID"])
				};
				DataRow dataRow2 = dataTable3.Rows.Find(keys2);
				if (dataRow2 == null)
				{
					string[] keys3 = new string[2]
					{
						Conversions.ToString(dataTable.Rows[num2]["Product_Item_ID"]),
						Conversions.ToString(dataTable.Rows[num2]["Shop_ID"])
					};
					DataRow dataRow3 = dataTable4.Rows.Find(keys3);
					if (dataRow3 != null)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(dataRow3["qty"], 0, TextCompare: false))
						{
							dataTable.Rows[num2]["Sales Qty"] = 0;
						}
						else
						{
							dataTable.Rows[num2]["Sales Qty"] = RuntimeHelpers.GetObjectValue(dataRow3["qty"]);
						}
					}
				}
				num2++;
			}
			Application.DoEvents();
			Application.DoEvents();
			DataColumn[] columns4 = new DataColumn[2]
			{
				dataTable.Columns["Product_Item_ID"],
				dataTable.Columns["Shop_ID"]
			};
			if (!dataTable.Constraints.Contains("PKShop"))
			{
				dataTable.Constraints.Add("PKShop", columns4, primaryKey: true);
			}
			return dataTable;
		}
	}
}
