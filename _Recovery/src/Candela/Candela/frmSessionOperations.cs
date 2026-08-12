using System;
using System.Collections.Generic;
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
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSessionOperations : Form, IGeneral
{
	public enum EnumTabPages
	{
		ViewAllSessions,
		MergeSessions,
		OpenMergedSessions
	}

	public enum EnumGridViewSessions
	{
		SesionID,
		ShopID,
		SessionID,
		SessionDate,
		Status
	}

	public enum EnumGridMergeSessions
	{
		SesionID,
		ShopID,
		SessionID,
		SessionDate,
		Check
	}

	public enum EnumGridOpenMergedSessions
	{
		SesionID,
		ShopID,
		SessionID,
		SessionDate,
		Check
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabSessionOperations")]
	private TabControl _TabSessionOperations;

	[AccessedThroughProperty("TabPgViewSessions")]
	private TabPage _TabPgViewSessions;

	[AccessedThroughProperty("TabPgMergeSessions")]
	private TabPage _TabPgMergeSessions;

	[AccessedThroughProperty("TabPgOpenSessions")]
	private TabPage _TabPgOpenSessions;

	[AccessedThroughProperty("grdViewSessions")]
	private GridEX _grdViewSessions;

	[AccessedThroughProperty("chkSelectAllMSessions")]
	private CheckBox _chkSelectAllMSessions;

	[AccessedThroughProperty("grdMergeSessions")]
	private GridEX _grdMergeSessions;

	[AccessedThroughProperty("chkSelectAllOSessions")]
	private CheckBox _chkSelectAllOSessions;

	[AccessedThroughProperty("btnMerge")]
	private Button _btnMerge;

	[AccessedThroughProperty("btnResetPhysical")]
	private Button _btnResetPhysical;

	[AccessedThroughProperty("btnOpen")]
	private Button _btnOpen;

	[AccessedThroughProperty("grdOpenMergedSessions")]
	private GridEX _grdOpenMergedSessions;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("dtAdjustment")]
	private DateTimePicker _dtAdjustment;

	[AccessedThroughProperty("chkAdjustment")]
	private CheckBox _chkAdjustment;

	[AccessedThroughProperty("chkReset")]
	private CheckBox _chkReset;

	private EnumTabPages _SelectedTab;

	private string _UseFor;

	private DataTable _TblQuantity;

	private string _Action;

	private bool _UpdateData;

	private PhysicalInventoryChecks _PhysicalInvChecks;

	private SupplierInvoice _SupplierInvoice;

	private string _STRAction;

	private int shopID;

	private int sessionID;

	public string _SessionIds;

	public string _SessionName;

	internal virtual TabControl TabSessionOperations
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSessionOperations;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabSessionOperations_Selecting;
			if (_TabSessionOperations != null)
			{
				_TabSessionOperations.Selecting -= value2;
			}
			_TabSessionOperations = value;
			if (_TabSessionOperations != null)
			{
				_TabSessionOperations.Selecting += value2;
			}
		}
	}

	internal virtual TabPage TabPgViewSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgViewSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgViewSessions = value;
		}
	}

	internal virtual TabPage TabPgMergeSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgMergeSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgMergeSessions = value;
		}
	}

	internal virtual TabPage TabPgOpenSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgOpenSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgOpenSessions = value;
		}
	}

	internal virtual GridEX grdViewSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdViewSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			RowActionEventHandler value2 = grdViewSessions_RowDoubleClick;
			if (_grdViewSessions != null)
			{
				_grdViewSessions.RowDoubleClick -= value2;
			}
			_grdViewSessions = value;
			if (_grdViewSessions != null)
			{
				_grdViewSessions.RowDoubleClick += value2;
			}
		}
	}

	internal virtual CheckBox chkSelectAllMSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAllMSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAllMSessions_CheckedChanged;
			if (_chkSelectAllMSessions != null)
			{
				_chkSelectAllMSessions.CheckedChanged -= value2;
			}
			_chkSelectAllMSessions = value;
			if (_chkSelectAllMSessions != null)
			{
				_chkSelectAllMSessions.CheckedChanged += value2;
			}
		}
	}

	internal virtual GridEX grdMergeSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdMergeSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdMergeSessions = value;
		}
	}

	internal virtual CheckBox chkSelectAllOSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSelectAllOSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkSelectAllOSessions_CheckedChanged;
			if (_chkSelectAllOSessions != null)
			{
				_chkSelectAllOSessions.CheckedChanged -= value2;
			}
			_chkSelectAllOSessions = value;
			if (_chkSelectAllOSessions != null)
			{
				_chkSelectAllOSessions.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnMerge
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnMerge;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnMerge_Click;
			if (_btnMerge != null)
			{
				_btnMerge.Click -= value2;
			}
			_btnMerge = value;
			if (_btnMerge != null)
			{
				_btnMerge.Click += value2;
			}
		}
	}

	internal virtual Button btnResetPhysical
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnResetPhysical;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_btnResetPhysical = value;
		}
	}

	internal virtual Button btnOpen
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOpen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOpen_Click;
			if (_btnOpen != null)
			{
				_btnOpen.Click -= value2;
			}
			_btnOpen = value;
			if (_btnOpen != null)
			{
				_btnOpen.Click += value2;
			}
		}
	}

	internal virtual GridEX grdOpenMergedSessions
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdOpenMergedSessions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdOpenMergedSessions = value;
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

	internal virtual DateTimePicker dtAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtAdjustment = value;
		}
	}

	internal virtual CheckBox chkAdjustment
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAdjustment;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAdjustment_CheckedChanged;
			if (_chkAdjustment != null)
			{
				_chkAdjustment.CheckedChanged -= value2;
			}
			_chkAdjustment = value;
			if (_chkAdjustment != null)
			{
				_chkAdjustment.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkReset
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkReset;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkReset = value;
		}
	}

	public EnumTabPages SelectedTab
	{
		get
		{
			return _SelectedTab;
		}
		set
		{
			_SelectedTab = value;
		}
	}

	public string UseFor
	{
		get
		{
			return _UseFor;
		}
		set
		{
			_UseFor = value;
		}
	}

	public DataTable TblQuantity
	{
		get
		{
			return _TblQuantity;
		}
		set
		{
			_TblQuantity = value;
		}
	}

	public string Action
	{
		get
		{
			return _Action;
		}
		set
		{
			_Action = value;
		}
	}

	public bool UpdateData
	{
		get
		{
			return _UpdateData;
		}
		set
		{
			_UpdateData = value;
		}
	}

	public PhysicalInventoryChecks PhysicalInvChecks
	{
		get
		{
			return _PhysicalInvChecks;
		}
		set
		{
			_PhysicalInvChecks = value;
		}
	}

	public SupplierInvoice SupplierInvoice
	{
		get
		{
			return _SupplierInvoice;
		}
		set
		{
			_SupplierInvoice = value;
		}
	}

	public string STRAction
	{
		get
		{
			return _STRAction;
		}
		set
		{
			_STRAction = value;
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
		this.TabSessionOperations = new System.Windows.Forms.TabControl();
		this.TabPgViewSessions = new System.Windows.Forms.TabPage();
		this.grdViewSessions = new Janus.Windows.GridEX.GridEX();
		this.TabPgMergeSessions = new System.Windows.Forms.TabPage();
		this.dtAdjustment = new System.Windows.Forms.DateTimePicker();
		this.chkAdjustment = new System.Windows.Forms.CheckBox();
		this.btnMerge = new System.Windows.Forms.Button();
		this.chkSelectAllMSessions = new System.Windows.Forms.CheckBox();
		this.grdMergeSessions = new Janus.Windows.GridEX.GridEX();
		this.TabPgOpenSessions = new System.Windows.Forms.TabPage();
		this.chkReset = new System.Windows.Forms.CheckBox();
		this.grdOpenMergedSessions = new Janus.Windows.GridEX.GridEX();
		this.btnResetPhysical = new System.Windows.Forms.Button();
		this.btnOpen = new System.Windows.Forms.Button();
		this.chkSelectAllOSessions = new System.Windows.Forms.CheckBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.TabSessionOperations.SuspendLayout();
		this.TabPgViewSessions.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdViewSessions).BeginInit();
		this.TabPgMergeSessions.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdMergeSessions).BeginInit();
		this.TabPgOpenSessions.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOpenMergedSessions).BeginInit();
		this.SuspendLayout();
		this.TabSessionOperations.Controls.Add(this.TabPgViewSessions);
		this.TabSessionOperations.Controls.Add(this.TabPgMergeSessions);
		this.TabSessionOperations.Controls.Add(this.TabPgOpenSessions);
		System.Windows.Forms.TabControl tabSessionOperations = this.TabSessionOperations;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabSessionOperations.Location = location;
		this.TabSessionOperations.Name = "TabSessionOperations";
		this.TabSessionOperations.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabSessionOperations2 = this.TabSessionOperations;
		System.Drawing.Size size = new System.Drawing.Size(383, 209);
		tabSessionOperations2.Size = size;
		this.TabSessionOperations.TabIndex = 0;
		this.TabPgViewSessions.Controls.Add(this.grdViewSessions);
		System.Windows.Forms.TabPage tabPgViewSessions = this.TabPgViewSessions;
		location = new System.Drawing.Point(4, 22);
		tabPgViewSessions.Location = location;
		this.TabPgViewSessions.Name = "TabPgViewSessions";
		System.Windows.Forms.TabPage tabPgViewSessions2 = this.TabPgViewSessions;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPgViewSessions2.Padding = padding;
		System.Windows.Forms.TabPage tabPgViewSessions3 = this.TabPgViewSessions;
		size = new System.Drawing.Size(375, 183);
		tabPgViewSessions3.Size = size;
		this.TabPgViewSessions.TabIndex = 0;
		this.TabPgViewSessions.Text = "View Sessions";
		this.TabPgViewSessions.UseVisualStyleBackColor = true;
		this.grdViewSessions.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdViewSessions.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdViewSessions;
		location = new System.Drawing.Point(11, 26);
		gridEX.Location = location;
		this.grdViewSessions.Name = "grdViewSessions";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdViewSessions;
		size = new System.Drawing.Size(358, 149);
		gridEX2.Size = size;
		this.grdViewSessions.TabIndex = 0;
		this.TabPgMergeSessions.Controls.Add(this.dtAdjustment);
		this.TabPgMergeSessions.Controls.Add(this.chkAdjustment);
		this.TabPgMergeSessions.Controls.Add(this.btnMerge);
		this.TabPgMergeSessions.Controls.Add(this.chkSelectAllMSessions);
		this.TabPgMergeSessions.Controls.Add(this.grdMergeSessions);
		System.Windows.Forms.TabPage tabPgMergeSessions = this.TabPgMergeSessions;
		location = new System.Drawing.Point(4, 22);
		tabPgMergeSessions.Location = location;
		this.TabPgMergeSessions.Name = "TabPgMergeSessions";
		System.Windows.Forms.TabPage tabPgMergeSessions2 = this.TabPgMergeSessions;
		padding = new System.Windows.Forms.Padding(3);
		tabPgMergeSessions2.Padding = padding;
		System.Windows.Forms.TabPage tabPgMergeSessions3 = this.TabPgMergeSessions;
		size = new System.Drawing.Size(375, 183);
		tabPgMergeSessions3.Size = size;
		this.TabPgMergeSessions.TabIndex = 1;
		this.TabPgMergeSessions.Text = "Merge Sessions";
		this.TabPgMergeSessions.UseVisualStyleBackColor = true;
		this.dtAdjustment.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
		this.dtAdjustment.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtAdjustment;
		location = new System.Drawing.Point(91, 152);
		dateTimePicker.Location = location;
		this.dtAdjustment.Name = "dtAdjustment";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtAdjustment;
		size = new System.Drawing.Size(174, 20);
		dateTimePicker2.Size = size;
		this.dtAdjustment.TabIndex = 5;
		this.dtAdjustment.Visible = false;
		this.chkAdjustment.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkAdjustment;
		location = new System.Drawing.Point(9, 154);
		checkBox.Location = location;
		this.chkAdjustment.Name = "chkAdjustment";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAdjustment;
		size = new System.Drawing.Size(78, 17);
		checkBox2.Size = size;
		this.chkAdjustment.TabIndex = 4;
		this.chkAdjustment.Text = "Adjustment";
		this.chkAdjustment.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button = this.btnMerge;
		location = new System.Drawing.Point(295, 154);
		button.Location = location;
		this.btnMerge.Name = "btnMerge";
		System.Windows.Forms.Button button2 = this.btnMerge;
		size = new System.Drawing.Size(75, 23);
		button2.Size = size;
		this.btnMerge.TabIndex = 3;
		this.btnMerge.Text = "Merge";
		this.btnMerge.UseVisualStyleBackColor = true;
		this.chkSelectAllMSessions.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkSelectAllMSessions;
		location = new System.Drawing.Point(295, 7);
		checkBox3.Location = location;
		this.chkSelectAllMSessions.Name = "chkSelectAllMSessions";
		System.Windows.Forms.CheckBox checkBox4 = this.chkSelectAllMSessions;
		size = new System.Drawing.Size(70, 17);
		checkBox4.Size = size;
		this.chkSelectAllMSessions.TabIndex = 2;
		this.chkSelectAllMSessions.Text = "Select All";
		this.chkSelectAllMSessions.UseVisualStyleBackColor = true;
		this.grdMergeSessions.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdMergeSessions.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdMergeSessions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdMergeSessions.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdMergeSessions;
		location = new System.Drawing.Point(9, 30);
		gridEX3.Location = location;
		this.grdMergeSessions.Name = "grdMergeSessions";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdMergeSessions;
		size = new System.Drawing.Size(360, 117);
		gridEX4.Size = size;
		this.grdMergeSessions.TabIndex = 1;
		this.TabPgOpenSessions.Controls.Add(this.chkReset);
		this.TabPgOpenSessions.Controls.Add(this.grdOpenMergedSessions);
		this.TabPgOpenSessions.Controls.Add(this.btnResetPhysical);
		this.TabPgOpenSessions.Controls.Add(this.btnOpen);
		this.TabPgOpenSessions.Controls.Add(this.chkSelectAllOSessions);
		System.Windows.Forms.TabPage tabPgOpenSessions = this.TabPgOpenSessions;
		location = new System.Drawing.Point(4, 22);
		tabPgOpenSessions.Location = location;
		this.TabPgOpenSessions.Name = "TabPgOpenSessions";
		System.Windows.Forms.TabPage tabPgOpenSessions2 = this.TabPgOpenSessions;
		padding = new System.Windows.Forms.Padding(3);
		tabPgOpenSessions2.Padding = padding;
		System.Windows.Forms.TabPage tabPgOpenSessions3 = this.TabPgOpenSessions;
		size = new System.Drawing.Size(375, 183);
		tabPgOpenSessions3.Size = size;
		this.TabPgOpenSessions.TabIndex = 2;
		this.TabPgOpenSessions.Text = "Open Merged Sessions";
		this.TabPgOpenSessions.UseVisualStyleBackColor = true;
		this.chkReset.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkReset;
		location = new System.Drawing.Point(11, 158);
		checkBox5.Location = location;
		this.chkReset.Name = "chkReset";
		System.Windows.Forms.CheckBox checkBox6 = this.chkReset;
		size = new System.Drawing.Size(115, 17);
		checkBox6.Size = size;
		this.chkReset.TabIndex = 8;
		this.chkReset.Text = "Reset Physical Qty";
		this.chkReset.UseVisualStyleBackColor = true;
		this.grdOpenMergedSessions.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdOpenMergedSessions.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdOpenMergedSessions.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdOpenMergedSessions.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdOpenMergedSessions;
		location = new System.Drawing.Point(11, 33);
		gridEX5.Location = location;
		this.grdOpenMergedSessions.Name = "grdOpenMergedSessions";
		Janus.Windows.GridEX.GridEX gridEX6 = this.grdOpenMergedSessions;
		size = new System.Drawing.Size(358, 117);
		gridEX6.Size = size;
		this.grdOpenMergedSessions.TabIndex = 7;
		System.Windows.Forms.Button button3 = this.btnResetPhysical;
		location = new System.Drawing.Point(151, 153);
		button3.Location = location;
		this.btnResetPhysical.Name = "btnResetPhysical";
		System.Windows.Forms.Button button4 = this.btnResetPhysical;
		size = new System.Drawing.Size(91, 23);
		button4.Size = size;
		this.btnResetPhysical.TabIndex = 6;
		this.btnResetPhysical.Text = "Reset Physical";
		this.btnResetPhysical.UseVisualStyleBackColor = true;
		this.btnResetPhysical.Visible = false;
		System.Windows.Forms.Button button5 = this.btnOpen;
		location = new System.Drawing.Point(289, 153);
		button5.Location = location;
		this.btnOpen.Name = "btnOpen";
		System.Windows.Forms.Button button6 = this.btnOpen;
		size = new System.Drawing.Size(75, 23);
		button6.Size = size;
		this.btnOpen.TabIndex = 5;
		this.btnOpen.Text = "Open";
		this.btnOpen.UseVisualStyleBackColor = true;
		this.chkSelectAllOSessions.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox7 = this.chkSelectAllOSessions;
		location = new System.Drawing.Point(294, 6);
		checkBox7.Location = location;
		this.chkSelectAllOSessions.Name = "chkSelectAllOSessions";
		System.Windows.Forms.CheckBox checkBox8 = this.chkSelectAllOSessions;
		size = new System.Drawing.Size(70, 17);
		checkBox8.Size = size;
		this.chkSelectAllOSessions.TabIndex = 3;
		this.chkSelectAllOSessions.Text = "Select All";
		this.chkSelectAllOSessions.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(315, 209);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 14;
		this.btnExit.Tag = "HideText";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(386, 261);
		this.ClientSize = size;
		this.Controls.Add(this.btnExit);
		this.Controls.Add(this.TabSessionOperations);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSessionOperations";
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Session Operations";
		this.TabSessionOperations.ResumeLayout(false);
		this.TabPgViewSessions.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdViewSessions).EndInit();
		this.TabPgMergeSessions.ResumeLayout(false);
		this.TabPgMergeSessions.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdMergeSessions).EndInit();
		this.TabPgOpenSessions.ResumeLayout(false);
		this.TabPgOpenSessions.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdOpenMergedSessions).EndInit();
		this.ResumeLayout(false);
	}

	public frmSessionOperations()
	{
		base.KeyDown += frmSessionOperations_KeyDown;
		base.Load += frmSessionOperations_Load;
		__ENCAddToList(this);
		shopID = 0;
		sessionID = 0;
		_SessionIds = string.Empty;
		_SessionName = string.Empty;
		InitializeComponent();
	}

	private void frmSessionOperations_KeyDown(object sender, KeyEventArgs e)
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

	private void frmSessionOperations_Load(object sender, EventArgs e)
	{
		DataTable dataTable = new DataTable("Sessions");
		_Action = "";
		_UpdateData = false;
		try
		{
			DataColumn column = new DataColumn("ProductCode");
			DataColumn column2 = new DataColumn("ProductName");
			DataColumn column3 = new DataColumn("Quantity");
			DataColumn dataColumn = new DataColumn("Cost");
			dataColumn.DataType = typeof(decimal);
			dataColumn.ColumnName = "Cost";
			DataColumn dataColumn2 = new DataColumn();
			dataColumn2.DataType = typeof(decimal);
			dataColumn2.ColumnName = "Product_Item_ID";
			_TblQuantity = new DataTable("TblQuantity");
			_TblQuantity.Columns.Add(column);
			_TblQuantity.Columns.Add(column2);
			_TblQuantity.Columns.Add(column3);
			_TblQuantity.Columns.Add(dataColumn2);
			_TblQuantity.Columns.Add(dataColumn);
			string sTRType = "";
			int fKId = 0;
			if (PhysicalInvChecks != null)
			{
				sTRType = Strings.Right(PhysicalInvChecks.SessionSTR, 1);
				if (PhysicalInvChecks.PCheckID > 0)
				{
					fKId = PhysicalInvChecks.PCheckID;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PhysicalInvChecks.SessionSTR, "", TextCompare: false) != 0)
				{
					fKId = Conversions.ToInteger(Strings.Left(PhysicalInvChecks.SessionSTR, checked(Strings.InStr(PhysicalInvChecks.SessionSTR, "_") - 1)));
				}
			}
			if (SelectedTab == EnumTabPages.ViewAllSessions)
			{
				TabSessionOperations.SelectedIndex = 0;
				TabSessionOperations.TabPages[1].Hide();
				TabSessionOperations.TabPages[2].Hide();
				dataTable = new PhysicalAuditSessionsDAL().ViewSessions(_UseFor, "All", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, sTRType, fKId);
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoSavedSessionExist"));
					Dispose();
					return;
				}
				grdViewSessions.DataSource = dataTable;
				grdViewSessions.RetrieveStructure();
			}
			else if (SelectedTab == EnumTabPages.MergeSessions)
			{
				TabSessionOperations.SelectedIndex = 1;
				TabSessionOperations.TabPages[0].Hide();
				TabSessionOperations.TabPages[2].Hide();
				dataTable = new PhysicalAuditSessionsDAL().ViewSessions(_UseFor, "Open", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, sTRType, fKId);
				grdMergeSessions.DataSource = dataTable;
				grdMergeSessions.RetrieveStructure();
			}
			else if (SelectedTab == EnumTabPages.OpenMergedSessions)
			{
				TabSessionOperations.SelectedIndex = 2;
				TabSessionOperations.TabPages[0].Hide();
				TabSessionOperations.TabPages[1].Hide();
				dataTable = new PhysicalAuditSessionsDAL().ViewSessions(_UseFor, "Merge", ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, sTRType, fKId);
				if (dataTable.Rows.Count == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoMergedSessionExist"));
					Dispose();
					return;
				}
				grdOpenMergedSessions.DataSource = dataTable;
				grdOpenMergedSessions.RetrieveStructure();
			}
			ApplyGridSettings();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) != 0)
			{
				chkAdjustment.Visible = false;
				chkReset.Visible = false;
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

	private void btnMerge_Click(object sender, EventArgs e)
	{
		PhysicalAuditSessionsDAL physicalAuditSessionsDAL = new PhysicalAuditSessionsDAL();
		checked
		{
			try
			{
				bool flag = false;
				string text = string.Empty;
				string text2 = string.Empty;
				GridEXRow[] rows = grdMergeSessions.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (gridEXRow.IsChecked)
					{
						int num = Conversions.ToInteger(gridEXRow.Cells[0].Value);
						text = text + "," + Conversions.ToString(num);
						string text3 = Conversions.ToString(gridEXRow.Cells[2].Value);
						text2 = text2 + "," + text3;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectSession"));
					_UpdateData = false;
					return;
				}
				string[] array = (_SessionIds = text.ToString().Remove(0, 1)).Split(',');
				_SessionName = text2;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text2, string.Empty, TextCompare: false) != 0)
				{
					text2 = text2.ToString().Remove(0, 1);
				}
				string[] array2 = text2.Split(',');
				_TblQuantity.Constraints.Add("PKey", _TblQuantity.Columns["Product_Item_ID"], primaryKey: true);
				object obj = new DataColumn("SessionName", typeof(string));
				DataColumnCollection columns = _TblQuantity.Columns;
				object[] array3 = new object[1] { RuntimeHelpers.GetObjectValue(obj) };
				bool[] array4 = new bool[1] { true };
				NewLateBinding.LateCall(columns, null, "Add", array3, null, null, array4, IgnoreReturn: true);
				if (array4[0])
				{
					obj = RuntimeHelpers.GetObjectValue(array3[0]);
				}
				_TblQuantity.Columns["SessionName"].SetOrdinal(_TblQuantity.Columns.Count - 1);
				ModUtlGlobalFunctions.ShowProgressBar("Merging Session....");
				Application.DoEvents();
				int num2 = array.Length - 1;
				int num3 = 0;
				DataTable dataTable2 = default(DataTable);
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					string empty = string.Empty;
					if (array[num3] != null)
					{
						DataTable dataTable = new DataTable();
						dataTable = physicalAuditSessionsDAL.LoadSessions((int)Convert.ToInt64(array[num3]), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						foreach (DataRow row in dataTable.Rows)
						{
							DataRow dataRow2 = _TblQuantity.NewRow();
							dataRow2[0] = RuntimeHelpers.GetObjectValue(row[0]);
							dataRow2[1] = RuntimeHelpers.GetObjectValue(row[1]);
							if ((chkAdjustment.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0) ? true : false)
							{
								if (dataTable2 == null)
								{
									dataTable2 = new DataTable();
									dataTable2.Columns.Add("Product Name", typeof(string));
									dataTable2.Columns.Add("Product Code", typeof(string));
									dataTable2.Columns.Add("Session Qty", typeof(double));
									dataTable2.Columns.Add("Trans Qty", typeof(double));
									dataTable2.Columns.Add("Net Qty", typeof(double));
									dataTable2.Columns.Add("Sale", typeof(double));
									dataTable2.Columns.Add("Sale Return", typeof(double));
									dataTable2.Columns.Add("Purchase", typeof(double));
									dataTable2.Columns.Add("Purchase Return", typeof(double));
									dataTable2.Columns.Add("Stock In", typeof(double));
									dataTable2.Columns.Add("Stock Out", typeof(double));
									dataTable2.Columns.Add("Product_Item_ID", typeof(int));
								}
								DataRow dataRow3 = dataTable2.NewRow();
								dataRow3["Product Name"] = RuntimeHelpers.GetObjectValue(row[1]);
								long num6 = Conversions.ToLong(row[3]);
								dataRow3["Product Code"] = RuntimeHelpers.GetObjectValue(dataRow2[0]);
								dataRow3["Session Qty"] = RuntimeHelpers.GetObjectValue(row[2]);
								dataRow3["Product_Item_ID"] = RuntimeHelpers.GetObjectValue(row[3]);
								empty = " select isnull(sum(isnull(qty,0)),0) as Sales from tblsales m inner join tblsalesLineITEMS d on m.sale_ID = d.sale_ID and m.Shop_Id = d.Shop_ID   where m.Shop_ID = " + Conversions.ToString(PhysicalInvChecks.ShopID) + " and m.Sale_Date > '" + PhysicalInvChecks.CheckDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  and m.Sale_Date <= '" + dtAdjustment.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and d.Product_Item_ID = " + Conversions.ToString(num6) + " and isnull(d.is_return_Item,0) = 0";
								dataRow3["Sale"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
								empty = " select abs( isnull(sum(isnull(qty,0)),0)) as Sales from tblsales m inner join tblsalesLineITEMS d on m.sale_ID = d.sale_ID and m.Shop_Id = d.Shop_ID   where m.Shop_ID = " + Conversions.ToString(PhysicalInvChecks.ShopID) + " and m.Sale_Date > '" + PhysicalInvChecks.CheckDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "'  and m.Sale_Date <= '" + dtAdjustment.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and d.Product_Item_ID = " + Conversions.ToString(num6) + " and isnull(d.is_return_Item,0) = 1";
								dataRow3["Sale Return"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
								empty = " select isnull(sum(isnull(transfer_quantity,0)),0) from tblSupplierInvoice m inner join tblProductionInventory d on m.Batch_no = d.Batch_no and m.Shop_ID = d.Shop_ID where d.Batch_Type = 'Purchase' and m.Invoice_Date > '" + PhysicalInvChecks.CheckDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and m.Invoice_Date <= '" + dtAdjustment.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + " ' and d.Product_Item_ID = " + Conversions.ToString(num6);
								dataRow3["Purchase"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
								empty = "select abs(isnull(sum(isnull(d.transfer_quantity,0)),0))  from tblSuppPurchaseReturn m inner join tblProductionInventory d on m.Return_Batchno = d.Batch_no and m.Shop_ID = d.Shop_ID  where d.Batch_Type = 'Return' and m.return_date > '" + PhysicalInvChecks.CheckDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and m.return_date <= '" + dtAdjustment.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + " ' and d.Product_Item_Id = " + Conversions.ToString(num6);
								dataRow3["Purchase Return"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
								empty = "select isnull(sum(isnull(Receive_quantity,0)) ,0) from tblstrs m inner join tblstrItems d on m.str_ID = d.str_ID  where m.Receive_Status = 'Received' and  isnull(m.Receive_Time, m.Receive_Date + ' ' + '23:59:59') > '" + PhysicalInvChecks.CheckDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and isnull(m.Receive_Time, m.Receive_Date + ' ' + '23:59:59') <= '" + dtAdjustment.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + " '  and d.Product_Item_ID = " + Conversions.ToString(num6) + " and m.Receive_Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
								dataRow3["Stock In"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
								empty = "select isnull(sum(isnull(Net_Dispatch_qty,0)) ,0) from tblstrs m inner join tblstrItems d on m.str_ID = d.str_ID  where m.Dispatch_Status = 'Dispatched' and  isnull(m.Dispatch_Time, m.Dispatch_Date + ' ' + '23:59:59') > '" + PhysicalInvChecks.CheckDate.ToString("yyyy-MM-dd hh:mm:ss tt") + "' and isnull(m.Dispatch_Time, m.Dispatch_Date + ' ' + '23:59:59') <= '" + dtAdjustment.Value.ToString("yyyy-MM-dd hh:mm:ss tt") + " '  and d.Product_Item_ID = " + Conversions.ToString(num6) + " and m.Dispatch_Shop_ID = " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
								dataRow3["Stock Out"] = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null));
								dataRow3["Net Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow3["Session Qty"], dataRow3["Sale"]), dataRow3["Sale Return"]), dataRow3["Purchase"]), dataRow3["Purchase Return"]), dataRow3["Stock Out"]), dataRow3["Stock In"]);
								dataTable2.Rows.Add(dataRow3);
								dataRow3["Trans Qty"] = Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(dataRow3["Sale"], dataRow3["Sale Return"]), dataRow3["Purchase"]), dataRow3["Purchase Return"]), dataRow3["Stock Out"]), dataRow3["Stock In"]);
								dataRow2[2] = RuntimeHelpers.GetObjectValue(dataRow3["Net Qty"]);
								dataRow2[3] = RuntimeHelpers.GetObjectValue(row[3]);
							}
							else
							{
								dataRow2[2] = RuntimeHelpers.GetObjectValue(row[2]);
								dataRow2[3] = RuntimeHelpers.GetObjectValue(row[3]);
								dataRow2[4] = RuntimeHelpers.GetObjectValue(row[4]);
							}
							if (_TblQuantity.Rows.Find(RuntimeHelpers.GetObjectValue(row[3])) != null)
							{
								foreach (DataRow row2 in _TblQuantity.Rows)
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2[3], row[3], TextCompare: false))
									{
										row2[2] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row2[2], row[2]);
										_TblQuantity.AcceptChanges();
									}
								}
							}
							else
							{
								_TblQuantity.Rows.Add(dataRow2);
								_TblQuantity.AcceptChanges();
							}
							foreach (DataRow row3 in _TblQuantity.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row3[3], row[3], TextCompare: false))
								{
									row3[5] = Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(array2[num3] + "-", row3[5]).ToString().TrimEnd('-');
									_TblQuantity.AcceptChanges();
								}
							}
						}
					}
					num3++;
				}
				_TblQuantity.PrimaryKey = null;
				if ((chkAdjustment.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Physical Audit", TextCompare: false) == 0) ? true : false)
				{
					frmSessionAdjustment frmSessionAdjustment2 = new frmSessionAdjustment();
					ModUtlGlobalFunctions.ApplyStyleSheet(frmSessionAdjustment2, frmSessionAdjustment2.Name);
					frmSessionAdjustment2.grdAdjustment.DataSource = dataTable2;
					frmSessionAdjustment2.grdAdjustment.RetrieveStructure();
					frmSessionAdjustment2.ApplyGridSettings();
					frmSessionAdjustment2.TopLevel = true;
					frmSessionAdjustment2.TopMost = true;
					ModUtlGlobalFunctions.EndProgressBar();
					if (frmSessionAdjustment2.ShowDialog() != DialogResult.OK)
					{
						return;
					}
				}
				if (physicalAuditSessionsDAL.MergeOpenSessions(_SessionIds, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
				{
					_UpdateData = true;
					_Action = "Sessions merged successfully";
					DialogResult = DialogResult.OK;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw new Exception("File Name : frmSessionOperations.vb   Function Name : btnMerge_Click  Exception : " + ex2.Message);
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private void btnOpen_Click(object sender, EventArgs e)
	{
		PhysicalAuditSessionsDAL physicalAuditSessionsDAL = new PhysicalAuditSessionsDAL();
		checked
		{
			try
			{
				bool flag = false;
				_TblQuantity.PrimaryKey = null;
				_TblQuantity.Constraints.Add("PKey", _TblQuantity.Columns["Product_Item_ID"], primaryKey: true);
				object obj = new DataColumn("SessionName", typeof(string));
				DataColumnCollection columns = _TblQuantity.Columns;
				object[] array = new object[1] { RuntimeHelpers.GetObjectValue(obj) };
				bool[] array2 = new bool[1] { true };
				NewLateBinding.LateCall(columns, null, "Add", array, null, null, array2, IgnoreReturn: true);
				if (array2[0])
				{
					obj = RuntimeHelpers.GetObjectValue(array[0]);
				}
				_TblQuantity.Columns["SessionName"].SetOrdinal(_TblQuantity.Columns.Count - 1);
				int num = 0;
				string text = string.Empty;
				GridEXRow[] rows = grdOpenMergedSessions.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (gridEXRow.IsChecked)
					{
						int num2 = Conversions.ToInteger(gridEXRow.Cells[0].Value);
						text = text + "," + Conversions.ToString(num2);
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectSession"));
					_UpdateData = false;
					return;
				}
				string[] array3 = (_SessionIds = text.ToString().Remove(0, 1)).Split(',');
				ModUtlGlobalFunctions.ShowProgressBar("Opening Session....");
				Application.DoEvents();
				int num3 = array3.Length - 1;
				num = 0;
				while (true)
				{
					int num4 = num;
					int num5 = num3;
					if (num4 > num5)
					{
						break;
					}
					DataTable dataTable = new DataTable();
					if (array3[num] != null)
					{
						dataTable = physicalAuditSessionsDAL.LoadSessions((int)Convert.ToInt64(array3[num]), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
						foreach (DataRow row in dataTable.Rows)
						{
							DataRow dataRow2 = _TblQuantity.NewRow();
							dataRow2[0] = RuntimeHelpers.GetObjectValue(row[0]);
							dataRow2[1] = RuntimeHelpers.GetObjectValue(row[1]);
							dataRow2[2] = Conversion.Val(RuntimeHelpers.GetObjectValue(row[2])) * -1.0;
							dataRow2[3] = RuntimeHelpers.GetObjectValue(row[3]);
							if (_TblQuantity.Rows.Find(RuntimeHelpers.GetObjectValue(row[3])) == null)
							{
								_TblQuantity.Rows.Add(dataRow2);
								_TblQuantity.AcceptChanges();
								continue;
							}
							foreach (DataRow row2 in _TblQuantity.Rows)
							{
								if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(row2[3], row[3], TextCompare: false))
								{
									row2[2] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(row2[2], row[2]);
									_TblQuantity.AcceptChanges();
								}
							}
						}
					}
					num++;
				}
				_TblQuantity.PrimaryKey = null;
				if (physicalAuditSessionsDAL.OpenMergedSessions(_SessionIds, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID))
				{
					_Action = "Sessions opened successfully";
					_UpdateData = true;
					DialogResult = DialogResult.OK;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw new Exception("File Name : frmSessionOperations.vb   Function Name : btnOpen_Click  Exception : " + ex2.Message);
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar();
			}
		}
	}

	private void chkSelectAllMSessions_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSelectAllMSessions.Checked)
		{
			grdMergeSessions.CheckAllRecords();
		}
		else
		{
			grdMergeSessions.UnCheckAllRecords();
		}
	}

	private void chkSelectAllOSessions_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSelectAllOSessions.Checked)
		{
			grdOpenMergedSessions.CheckAllRecords();
		}
		else
		{
			grdOpenMergedSessions.UnCheckAllRecords();
		}
	}

	private void grdViewSessions_RowDoubleClick(object sender, RowActionEventArgs e)
	{
		try
		{
			if (e.Row.RowType != RowType.TotalRow)
			{
				DataTable dataTable = new DataTable();
				if (grdViewSessions.GetRow().RowType == RowType.TotalRow)
				{
					grdViewSessions.Row = checked(grdViewSessions.Row - 1);
				}
				if (grdViewSessions.GetRow().RowType != RowType.FilterRow)
				{
					shopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdViewSessions.GetValue(1).ToString()), 0, grdViewSessions.GetValue(1).ToString()));
					sessionID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdViewSessions.GetValue(0).ToString()), 0, grdViewSessions.GetValue(0).ToString()));
					dataTable = new PhysicalAuditSessionsDAL().GetDetailDataSession(sessionID, shopID);
				}
				frmPhysicalAuditSession frmPhysicalAuditSession2 = new frmPhysicalAuditSession();
				frmPhysicalAuditSession2.SavedPhyiscalSessions = dataTable;
				frmPhysicalAuditSession2.PhysicalInvChecks = _PhysicalInvChecks;
				frmPhysicalAuditSession2.SessionName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdViewSessions.GetValue(2).ToString()), "", grdViewSessions.GetValue(2).ToString()));
				frmPhysicalAuditSession2.SessionStatus = Conversions.ToString(grdViewSessions.GetRow().Cells[4].Value);
				frmPhysicalAuditSession2.UseFor = _UseFor;
				frmPhysicalAuditSession2.sessionID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdViewSessions.GetValue(0).ToString()), 0, grdViewSessions.GetValue(0).ToString()));
				frmPhysicalAuditSession2.shopID = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdViewSessions.GetValue(1).ToString()), 0, grdViewSessions.GetValue(1).ToString()));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(_UseFor, "Process STR", TextCompare: false) == 0)
				{
					frmPhysicalAuditSession2.DispatchProducts = dataTable;
				}
				frmPhysicalAuditSession2.SupplierInvoice = _SupplierInvoice;
				ModUtlGlobalFunctions.ApplyStyleSheet(frmPhysicalAuditSession2, frmPhysicalAuditSession2.Name);
				frmPhysicalAuditSession2.ShowInTaskbar = false;
				frmPhysicalAuditSession2.ShowDialog();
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

	private void TabSessionOperations_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if ((_SelectedTab == EnumTabPages.ViewAllSessions) & ((e.TabPageIndex == 1) | (e.TabPageIndex == 2)))
			{
				e.Cancel = true;
			}
			else if ((_SelectedTab == EnumTabPages.MergeSessions) & ((e.TabPageIndex == 2) | (e.TabPageIndex == 0)))
			{
				e.Cancel = true;
			}
			else if ((_SelectedTab == EnumTabPages.OpenMergedSessions) & ((e.TabPageIndex == 0) | (e.TabPageIndex == 1)))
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

	public void ApplyGridSettings(string Condition = "")
	{
		if (SelectedTab == EnumTabPages.ViewAllSessions)
		{
			grdViewSessions.RootTable.Columns[0].Visible = false;
			grdViewSessions.RootTable.Columns[1].Visible = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdViewSessions.Name, grdViewSessions);
		}
		else if (SelectedTab == EnumTabPages.MergeSessions)
		{
			grdMergeSessions.RootTable.Columns[0].Visible = false;
			grdMergeSessions.RootTable.Columns[1].Visible = false;
			grdMergeSessions.RootTable.Columns[4].ActAsSelector = true;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdMergeSessions.Name, grdMergeSessions);
		}
		else if (SelectedTab == EnumTabPages.OpenMergedSessions)
		{
			grdOpenMergedSessions.RootTable.Columns[0].Visible = false;
			grdOpenMergedSessions.RootTable.Columns[1].Visible = false;
			grdOpenMergedSessions.RootTable.Columns[4].ActAsSelector = true;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdOpenMergedSessions.Name, grdOpenMergedSessions);
		}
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkAdjustment_CheckedChanged(object sender, EventArgs e)
	{
		dtAdjustment.Visible = chkAdjustment.Checked;
	}
}
