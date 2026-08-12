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
public class frmRestaurantOrderTracking : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("TabpgDeliveryMan")]
	private TabPage _TabpgDeliveryMan;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("lblFromDate")]
	private Label _lblFromDate;

	[AccessedThroughProperty("TabRestaurantOrderTracking")]
	private TabControl _TabRestaurantOrderTracking;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("dtpFromDate")]
	private DateTimePicker _dtpFromDate;

	[AccessedThroughProperty("dtpToDate")]
	private DateTimePicker _dtpToDate;

	[AccessedThroughProperty("lblOrderNo")]
	private Label _lblOrderNo;

	[AccessedThroughProperty("txtOrderNo")]
	private TextBox _txtOrderNo;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("lblShop")]
	private Label _lblShop;

	[AccessedThroughProperty("ddlShop")]
	private ComboBox _ddlShop;

	private NameValueCollection mobjControlList;

	private DataTable dtRecords;

	private bool ShopIdFilter;

	private int ShopId;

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
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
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

	internal virtual TabPage TabpgDeliveryMan
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabpgDeliveryMan;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabpgDeliveryMan = value;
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

	internal virtual Label lblFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFromDate = value;
		}
	}

	internal virtual TabControl TabRestaurantOrderTracking
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabRestaurantOrderTracking;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabRestaurantOrderTracking = value;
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

	internal virtual Label lblToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToDate = value;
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

	internal virtual Label lblOrderNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblOrderNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblOrderNo = value;
		}
	}

	internal virtual TextBox txtOrderNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtOrderNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtOrderNo = value;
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

	internal virtual Label lblShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblShop = value;
		}
	}

	internal virtual ComboBox ddlShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlShop_SelectedIndexChanged;
			if (_ddlShop != null)
			{
				_ddlShop.SelectedIndexChanged -= value2;
			}
			_ddlShop = value;
			if (_ddlShop != null)
			{
				_ddlShop.SelectedIndexChanged += value2;
			}
		}
	}

	public frmRestaurantOrderTracking()
	{
		base.Load += frmRestaurantOrderTracking_Load;
		base.KeyDown += frmDefDeliveryMan_KeyDown;
		base.Leave += frmDefDeliveryMan_Leave;
		__ENCAddToList(this);
		ShopIdFilter = false;
		ShopId = 0;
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
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.TabpgDeliveryMan = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblShop = new System.Windows.Forms.Label();
		this.ddlShop = new System.Windows.Forms.ComboBox();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.lblOrderNo = new System.Windows.Forms.Label();
		this.txtOrderNo = new System.Windows.Forms.TextBox();
		this.dtpToDate = new System.Windows.Forms.DateTimePicker();
		this.dtpFromDate = new System.Windows.Forms.DateTimePicker();
		this.lblToDate = new System.Windows.Forms.Label();
		this.lblFromDate = new System.Windows.Forms.Label();
		this.TabRestaurantOrderTracking = new System.Windows.Forms.TabControl();
		this.Panel1.SuspendLayout();
		this.TabpgDeliveryMan.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabRestaurantOrderTracking.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnDelete;
		System.Drawing.Point location = new System.Drawing.Point(511, 0);
		button.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button2 = this.btnDelete;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnDelete.TabIndex = 14;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnDelete.Visible = false;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnUpdate.TabIndex = 13;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnUpdate.Visible = false;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 12;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnSave.Visible = false;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 16;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 15;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Visible = false;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 10;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 11;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 12;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 691);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1020, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 13;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 10;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.btnNew.Visible = false;
		this.TabpgDeliveryMan.Controls.Add(this.GroupBox2);
		this.TabpgDeliveryMan.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabpgDeliveryMan = this.TabpgDeliveryMan;
		location = new System.Drawing.Point(4, 22);
		tabpgDeliveryMan.Location = location;
		System.Windows.Forms.TabPage tabpgDeliveryMan2 = this.TabpgDeliveryMan;
		margin = new System.Windows.Forms.Padding(0);
		tabpgDeliveryMan2.Margin = margin;
		this.TabpgDeliveryMan.Name = "TabpgDeliveryMan";
		System.Windows.Forms.TabPage tabpgDeliveryMan3 = this.TabpgDeliveryMan;
		size = new System.Drawing.Size(1012, 715);
		tabpgDeliveryMan3.Size = size;
		this.TabpgDeliveryMan.TabIndex = 0;
		this.TabpgDeliveryMan.Text = "Restaurant Order Tracking";
		this.TabpgDeliveryMan.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 110);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(988, 605);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(978, 513);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TabStop = false;
		this.GroupBox1.Controls.Add(this.lblShop);
		this.GroupBox1.Controls.Add(this.ddlShop);
		this.GroupBox1.Controls.Add(this.btnGenerateReport);
		this.GroupBox1.Controls.Add(this.lblOrderNo);
		this.GroupBox1.Controls.Add(this.txtOrderNo);
		this.GroupBox1.Controls.Add(this.dtpToDate);
		this.GroupBox1.Controls.Add(this.dtpFromDate);
		this.GroupBox1.Controls.Add(this.lblToDate);
		this.GroupBox1.Controls.Add(this.lblFromDate);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(996, 98);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.Label label = this.lblShop;
		location = new System.Drawing.Point(308, 15);
		label.Location = location;
		this.lblShop.Name = "lblShop";
		System.Windows.Forms.Label label2 = this.lblShop;
		size = new System.Drawing.Size(95, 18);
		label2.Size = size;
		this.lblShop.TabIndex = 37;
		this.lblShop.Text = "Select Shop";
		this.ddlShop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlShop;
		location = new System.Drawing.Point(409, 13);
		comboBox.Location = location;
		this.ddlShop.Name = "ddlShop";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlShop;
		size = new System.Drawing.Size(210, 21);
		comboBox2.Size = size;
		this.ddlShop.TabIndex = 8;
		this.btnGenerateReport.DialogResult = System.Windows.Forms.DialogResult.Cancel;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(690, 59);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(126, 31);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 9;
		this.btnGenerateReport.Text = "Generate Report";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label3 = this.lblOrderNo;
		location = new System.Drawing.Point(26, 68);
		label3.Location = location;
		this.lblOrderNo.Name = "lblOrderNo";
		System.Windows.Forms.Label label4 = this.lblOrderNo;
		size = new System.Drawing.Size(95, 15);
		label4.Size = size;
		this.lblOrderNo.TabIndex = 8;
		this.lblOrderNo.Text = "Order No";
		System.Windows.Forms.TextBox textBox = this.txtOrderNo;
		location = new System.Drawing.Point(139, 68);
		textBox.Location = location;
		this.txtOrderNo.MaxLength = 50;
		this.txtOrderNo.Name = "txtOrderNo";
		System.Windows.Forms.TextBox textBox2 = this.txtOrderNo;
		size = new System.Drawing.Size(107, 20);
		textBox2.Size = size;
		this.txtOrderNo.TabIndex = 7;
		this.txtOrderNo.Tag = "";
		this.dtpToDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpToDate;
		location = new System.Drawing.Point(139, 41);
		dateTimePicker.Location = location;
		this.dtpToDate.Name = "dtpToDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpToDate;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker2.Size = size;
		this.dtpToDate.TabIndex = 6;
		this.dtpFromDate.CustomFormat = "dd/MMM/yyyy";
		this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpFromDate;
		location = new System.Drawing.Point(139, 13);
		dateTimePicker3.Location = location;
		this.dtpFromDate.Name = "dtpFromDate";
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFromDate;
		size = new System.Drawing.Size(107, 20);
		dateTimePicker4.Size = size;
		this.dtpFromDate.TabIndex = 5;
		System.Windows.Forms.Label label5 = this.lblToDate;
		location = new System.Drawing.Point(26, 41);
		label5.Location = location;
		this.lblToDate.Name = "lblToDate";
		System.Windows.Forms.Label label6 = this.lblToDate;
		size = new System.Drawing.Size(95, 15);
		label6.Size = size;
		this.lblToDate.TabIndex = 4;
		this.lblToDate.Text = "To Date";
		System.Windows.Forms.Label label7 = this.lblFromDate;
		location = new System.Drawing.Point(26, 15);
		label7.Location = location;
		this.lblFromDate.Name = "lblFromDate";
		System.Windows.Forms.Label label8 = this.lblFromDate;
		size = new System.Drawing.Size(95, 18);
		label8.Size = size;
		this.lblFromDate.TabIndex = 2;
		this.lblFromDate.Text = "From Date";
		this.TabRestaurantOrderTracking.Controls.Add(this.TabpgDeliveryMan);
		this.TabRestaurantOrderTracking.Dock = System.Windows.Forms.DockStyle.Fill;
		System.Windows.Forms.TabControl tabRestaurantOrderTracking = this.TabRestaurantOrderTracking;
		location = new System.Drawing.Point(0, 0);
		tabRestaurantOrderTracking.Location = location;
		System.Windows.Forms.TabControl tabRestaurantOrderTracking2 = this.TabRestaurantOrderTracking;
		margin = new System.Windows.Forms.Padding(0);
		tabRestaurantOrderTracking2.Margin = margin;
		this.TabRestaurantOrderTracking.Name = "TabRestaurantOrderTracking";
		System.Windows.Forms.TabControl tabRestaurantOrderTracking3 = this.TabRestaurantOrderTracking;
		location = new System.Drawing.Point(0, 0);
		tabRestaurantOrderTracking3.Padding = location;
		this.TabRestaurantOrderTracking.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabRestaurantOrderTracking4 = this.TabRestaurantOrderTracking;
		size = new System.Drawing.Size(1020, 741);
		tabRestaurantOrderTracking4.Size = size;
		this.TabRestaurantOrderTracking.TabIndex = 0;
		this.TabRestaurantOrderTracking.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 741);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabRestaurantOrderTracking);
		this.KeyPreview = true;
		this.Name = "frmRestaurantOrderTracking";
		this.Text = "Restaurant Order Tracking";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabpgDeliveryMan.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabRestaurantOrderTracking.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmRestaurantOrderTracking_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			LoadShopControl();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ApplyGridSettings()
	{
		try
		{
			grdAllRecords.RootTable.Columns["Order No"].Width = 100;
			grdAllRecords.RootTable.Columns["Status"].Width = 60;
			grdAllRecords.RootTable.Columns["Mode"].Width = 80;
			grdAllRecords.RootTable.Columns["Time"].Width = 160;
			grdAllRecords.RootTable.Columns["Time"].Caption = "Date and Time";
			grdAllRecords.RootTable.Columns["Invoice #"].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns["Invoice #"].Width = 60;
			grdAllRecords.TotalRow = InheritableBoolean.False;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void SetNavigationButtons(bool Flag = false)
	{
		try
		{
			if (Flag)
			{
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
			}
			else
			{
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void frmDefDeliveryMan_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
			{
				Close();
			}
			if (e.KeyCode == Keys.Return && txtOrderNo.Focus())
			{
				btnGenerateReport_Click(null, null);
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

	private void frmDefDeliveryMan_Leave(object sender, EventArgs e)
	{
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void GetRecords()
	{
		try
		{
			string text = "  select KOT_Number as 'Order No' , t2.Status, t1.Mode, FORMAT(t2.Time, 'dd/MMM/yyyy   hh:mm:ss tt') AS 'Time'  ,IIF(t2.Status = 'Final', t2.Sale_id, null) AS 'Invoice #'  from tblSalesRestaurant t1  inner join tblSalesRestaurantDetail t2 on t2.sale_id = t1.sale_id and t2.shop_id = t1.shop_id  where t2.Time between '" + dtpFromDate.Value.Date.ToString() + "' and '" + dtpToDate.Value.Date.AddDays(1.0).ToString() + "' ";
			if (Operators.CompareString(txtOrderNo.Text, "", TextCompare: false) != 0)
			{
				text = text + " and KOT_Number like '" + txtOrderNo.Text + "%' ";
			}
			if (ShopIdFilter)
			{
				text = text + " and t1.shop_id = " + ShopId + " ";
			}
			text += " order by KOT_Number asc, t2.Time Asc ";
			dtRecords = new DALReports().GetDataTable(text);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
			GetRecords();
			if (dtRecords != null)
			{
				grdAllRecords.DataSource = dtRecords;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				if (dtRecords.Rows.Count >= 1)
				{
					SetNavigationButtons(Flag: true);
					return;
				}
				SetNavigationButtons();
				ModUtlGlobalFunctions.ShowInformationMessage("No Record Found");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void LoadShopControl()
	{
		try
		{
			if ((ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 1) | (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 2))
			{
				DataTable shops = new DeliveryManDAL().GetShops();
				DataRow dataRow = shops.NewRow();
				dataRow["ShopID"] = 0;
				dataRow["ShopName"] = ModUtlVariables.gstrComboZeroIndexString;
				shops.Rows.InsertAt(dataRow, 0);
				ddlShop.DisplayMember = "ShopName";
				ddlShop.ValueMember = "ShopID";
				ddlShop.DataSource = shops;
			}
			else
			{
				ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				ShopIdFilter = true;
				lblShop.Visible = false;
				ddlShop.Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ddlShop_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (Operators.ConditionalCompareObjectNotEqual(ddlShop.SelectedValue, 0, TextCompare: false))
			{
				ShopId = Conversions.ToInteger(ddlShop.SelectedValue);
				ShopIdFilter = true;
			}
			else
			{
				ShopIdFilter = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
