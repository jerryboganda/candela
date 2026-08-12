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
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPromoPoints : Form, IGeneral
{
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

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cboEvent")]
	private ComboBox _cboEvent;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("GroupBox7")]
	private GroupBox _GroupBox7;

	[AccessedThroughProperty("cboHOEvent")]
	private ComboBox _cboHOEvent;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtFlatPointsForHO")]
	private TextBox _txtFlatPointsForHO;

	[AccessedThroughProperty("txtSMS")]
	private TextBox _txtSMS;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	private NameValueCollection mobjControlList;

	private City mobjModel;

	private int intPkId;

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
			EventHandler value2 = btnUpdate_Click;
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

	internal virtual TabControl TabCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCity = value;
		}
	}

	internal virtual TabPage TabPgCity
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCity = value;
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
			UpdatingCellEventHandler value2 = grdAllRecords_UpdatingCell;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.UpdatingCell += value2;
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

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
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

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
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

	internal virtual ComboBox cboEvent
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboEvent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboEvent_SelectedIndexChanged;
			if (_cboEvent != null)
			{
				_cboEvent.SelectedIndexChanged -= value2;
			}
			_cboEvent = value;
			if (_cboEvent != null)
			{
				_cboEvent.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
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

	internal virtual ComboBox cboHOEvent
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboHOEvent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboHOEvent_SelectedIndexChanged;
			if (_cboHOEvent != null)
			{
				_cboHOEvent.SelectedIndexChanged -= value2;
			}
			_cboHOEvent = value;
			if (_cboHOEvent != null)
			{
				_cboHOEvent.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox8 = value;
		}
	}

	internal virtual GroupBox GroupBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox6 = value;
		}
	}

	internal virtual TextBox txtFlatPointsForHO
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtFlatPointsForHO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtFlatPointsForHO_KeyDown;
			if (_txtFlatPointsForHO != null)
			{
				_txtFlatPointsForHO.KeyDown -= value2;
			}
			_txtFlatPointsForHO = value;
			if (_txtFlatPointsForHO != null)
			{
				_txtFlatPointsForHO.KeyDown += value2;
			}
		}
	}

	internal virtual TextBox txtSMS
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSMS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSMS = value;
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
	public frmPromoPoints()
	{
		base.KeyDown += frmPromoPoints_KeyDown;
		base.Load += frmPromoPoints_Load;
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmPromoPoints));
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.Label1 = new System.Windows.Forms.Label();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.cboEvent = new System.Windows.Forms.ComboBox();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.txtSMS = new System.Windows.Forms.TextBox();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtFlatPointsForHO = new System.Windows.Forms.TextBox();
		this.GroupBox7 = new System.Windows.Forms.GroupBox();
		this.cboHOEvent = new System.Windows.Forms.ComboBox();
		this.Panel1.SuspendLayout();
		this.TabCity.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		this.GroupBox8.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox7.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(2, 457);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1019, 47);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(956, 2);
		button.Location = location;
		System.Windows.Forms.Button button2 = this.btnExit;
		margin = new System.Windows.Forms.Padding(2);
		button2.Margin = margin;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button3 = this.btnExit;
		size = new System.Drawing.Size(55, 43);
		button3.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button4 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button4.Location = location;
		System.Windows.Forms.Button button5 = this.btnFirst;
		margin = new System.Windows.Forms.Padding(2);
		button5.Margin = margin;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(56, 41);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button7.Location = location;
		System.Windows.Forms.Button button8 = this.btnCancel;
		margin = new System.Windows.Forms.Padding(2);
		button8.Margin = margin;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button9 = this.btnCancel;
		size = new System.Drawing.Size(55, 40);
		button9.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button10 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button10.Location = location;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		margin = new System.Windows.Forms.Padding(2);
		button11.Margin = margin;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(56, 42);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button13.Location = location;
		System.Windows.Forms.Button button14 = this.btnDelete;
		margin = new System.Windows.Forms.Padding(2);
		button14.Margin = margin;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button15 = this.btnDelete;
		size = new System.Drawing.Size(55, 41);
		button15.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button16 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button16.Location = location;
		System.Windows.Forms.Button button17 = this.btnNext;
		margin = new System.Windows.Forms.Padding(2);
		button17.Margin = margin;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(56, 41);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button19.Location = location;
		System.Windows.Forms.Button button20 = this.btnUpdate;
		margin = new System.Windows.Forms.Padding(2);
		button20.Margin = margin;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button21 = this.btnUpdate;
		size = new System.Drawing.Size(55, 41);
		button21.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button22 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button22.Location = location;
		System.Windows.Forms.Button button23 = this.btnLast;
		margin = new System.Windows.Forms.Padding(2);
		button23.Margin = margin;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(57, 42);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button25.Location = location;
		System.Windows.Forms.Button button26 = this.btnSave;
		margin = new System.Windows.Forms.Padding(2);
		button26.Margin = margin;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button27 = this.btnSave;
		size = new System.Drawing.Size(55, 41);
		button27.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button28 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button28.Location = location;
		System.Windows.Forms.Button button29 = this.btnNew;
		margin = new System.Windows.Forms.Padding(2);
		button29.Margin = margin;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button30 = this.btnNew;
		size = new System.Drawing.Size(55, 41);
		button30.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabCity.Controls.Add(this.TabPgCity);
		this.TabCity.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		location = new System.Drawing.Point(0, 6);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		size = new System.Drawing.Size(1021, 452);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 5;
		this.TabPgCity.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(1013, 426);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "Shop Promo Points Configuration";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.Controls.Add(this.GroupBox1);
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(3, 2);
		groupBox.Location = location;
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(2);
		groupBox2.Margin = margin;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		margin = new System.Windows.Forms.Padding(2);
		groupBox3.Padding = margin;
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1021, 423);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 80);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1006, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 34;
		this.UiCtrlGridBar1.TabStop = false;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(4, 110);
		gridEX.Location = location;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		margin = new System.Windows.Forms.Padding(2);
		gridEX2.Margin = margin;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		size = new System.Drawing.Size(1004, 308);
		gridEX3.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox1.Controls.Add(this.GroupBox4);
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(7, 11);
		groupBox5.Location = location;
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(2);
		groupBox6.Margin = margin;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox1;
		margin = new System.Windows.Forms.Padding(2);
		groupBox7.Padding = margin;
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox1;
		size = new System.Drawing.Size(1000, 69);
		groupBox8.Size = size;
		this.GroupBox1.TabIndex = 5;
		this.GroupBox1.TabStop = false;
		this.GroupBox4.Controls.Add(this.dtpTo);
		this.GroupBox4.Controls.Add(this.Label1);
		this.GroupBox4.Controls.Add(this.dtpFrom);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox4;
		location = new System.Drawing.Point(142, 11);
		groupBox9.Location = location;
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox4;
		margin = new System.Windows.Forms.Padding(2);
		groupBox10.Margin = margin;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox4;
		margin = new System.Windows.Forms.Padding(2);
		groupBox11.Padding = margin;
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox4;
		size = new System.Drawing.Size(247, 49);
		groupBox12.Size = size;
		this.GroupBox4.TabIndex = 33;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Date Range";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpTo;
		location = new System.Drawing.Point(130, 18);
		dateTimePicker.Location = location;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpTo;
		margin = new System.Windows.Forms.Padding(2);
		dateTimePicker2.Margin = margin;
		this.dtpTo.Name = "dtpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTo;
		size = new System.Drawing.Size(114, 20);
		dateTimePicker3.Size = size;
		this.dtpTo.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(115, 17);
		label.Location = location;
		System.Windows.Forms.Label label2 = this.Label1;
		margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
		label2.Margin = margin;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label3 = this.Label1;
		size = new System.Drawing.Size(10, 13);
		label3.Size = size;
		this.Label1.TabIndex = 1;
		this.Label1.Text = "-";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpFrom;
		location = new System.Drawing.Point(5, 17);
		dateTimePicker4.Location = location;
		System.Windows.Forms.DateTimePicker dateTimePicker5 = this.dtpFrom;
		margin = new System.Windows.Forms.Padding(2);
		dateTimePicker5.Margin = margin;
		this.dtpFrom.Name = "dtpFrom";
		System.Windows.Forms.DateTimePicker dateTimePicker6 = this.dtpFrom;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker6.Size = size;
		this.dtpFrom.TabIndex = 0;
		this.GroupBox3.Controls.Add(this.cboEvent);
		System.Windows.Forms.GroupBox groupBox13 = this.GroupBox3;
		location = new System.Drawing.Point(5, 11);
		groupBox13.Location = location;
		System.Windows.Forms.GroupBox groupBox14 = this.GroupBox3;
		margin = new System.Windows.Forms.Padding(2);
		groupBox14.Margin = margin;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox15 = this.GroupBox3;
		margin = new System.Windows.Forms.Padding(2);
		groupBox15.Padding = margin;
		System.Windows.Forms.GroupBox groupBox16 = this.GroupBox3;
		size = new System.Drawing.Size(133, 49);
		groupBox16.Size = size;
		this.GroupBox3.TabIndex = 32;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Event Name";
		this.cboEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboEvent.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboEvent;
		location = new System.Drawing.Point(4, 17);
		comboBox.Location = location;
		System.Windows.Forms.ComboBox comboBox2 = this.cboEvent;
		margin = new System.Windows.Forms.Padding(2);
		comboBox2.Margin = margin;
		this.cboEvent.Name = "cboEvent";
		System.Windows.Forms.ComboBox comboBox3 = this.cboEvent;
		size = new System.Drawing.Size(125, 21);
		comboBox3.Size = size;
		this.cboEvent.TabIndex = 0;
		this.TabPage1.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(2);
		tabPage2.Margin = margin;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1013, 426);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "HO Promo Points Configuration";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.GroupBox8);
		this.GroupBox5.Controls.Add(this.GroupBox6);
		this.GroupBox5.Controls.Add(this.GroupBox7);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox17 = this.GroupBox5;
		location = new System.Drawing.Point(2, 2);
		groupBox17.Location = location;
		System.Windows.Forms.GroupBox groupBox18 = this.GroupBox5;
		margin = new System.Windows.Forms.Padding(2);
		groupBox18.Margin = margin;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox19 = this.GroupBox5;
		margin = new System.Windows.Forms.Padding(2);
		groupBox19.Padding = margin;
		System.Windows.Forms.GroupBox groupBox20 = this.GroupBox5;
		size = new System.Drawing.Size(1006, 423);
		groupBox20.Size = size;
		this.GroupBox5.TabIndex = 6;
		this.GroupBox5.TabStop = false;
		this.GroupBox8.Controls.Add(this.txtSMS);
		System.Windows.Forms.GroupBox groupBox21 = this.GroupBox8;
		location = new System.Drawing.Point(10, 69);
		groupBox21.Location = location;
		System.Windows.Forms.GroupBox groupBox22 = this.GroupBox8;
		margin = new System.Windows.Forms.Padding(2);
		groupBox22.Margin = margin;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox23 = this.GroupBox8;
		margin = new System.Windows.Forms.Padding(2);
		groupBox23.Padding = margin;
		System.Windows.Forms.GroupBox groupBox24 = this.GroupBox8;
		size = new System.Drawing.Size(305, 115);
		groupBox24.Size = size;
		this.GroupBox8.TabIndex = 38;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "SMS Text";
		System.Windows.Forms.TextBox textBox = this.txtSMS;
		location = new System.Drawing.Point(4, 17);
		textBox.Location = location;
		System.Windows.Forms.TextBox textBox2 = this.txtSMS;
		margin = new System.Windows.Forms.Padding(2);
		textBox2.Margin = margin;
		this.txtSMS.MaxLength = 200;
		this.txtSMS.Multiline = true;
		this.txtSMS.Name = "txtSMS";
		System.Windows.Forms.TextBox textBox3 = this.txtSMS;
		size = new System.Drawing.Size(294, 84);
		textBox3.Size = size;
		this.txtSMS.TabIndex = 1;
		this.GroupBox6.Controls.Add(this.txtFlatPointsForHO);
		System.Windows.Forms.GroupBox groupBox25 = this.GroupBox6;
		location = new System.Drawing.Point(142, 11);
		groupBox25.Location = location;
		System.Windows.Forms.GroupBox groupBox26 = this.GroupBox6;
		margin = new System.Windows.Forms.Padding(2);
		groupBox26.Margin = margin;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox27 = this.GroupBox6;
		margin = new System.Windows.Forms.Padding(2);
		groupBox27.Padding = margin;
		System.Windows.Forms.GroupBox groupBox28 = this.GroupBox6;
		size = new System.Drawing.Size(172, 53);
		groupBox28.Size = size;
		this.GroupBox6.TabIndex = 37;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Promo Points";
		System.Windows.Forms.TextBox textBox4 = this.txtFlatPointsForHO;
		location = new System.Drawing.Point(4, 17);
		textBox4.Location = location;
		System.Windows.Forms.TextBox textBox5 = this.txtFlatPointsForHO;
		margin = new System.Windows.Forms.Padding(2);
		textBox5.Margin = margin;
		this.txtFlatPointsForHO.MaxLength = 5;
		this.txtFlatPointsForHO.Name = "txtFlatPointsForHO";
		this.txtFlatPointsForHO.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox6 = this.txtFlatPointsForHO;
		size = new System.Drawing.Size(161, 20);
		textBox6.Size = size;
		this.txtFlatPointsForHO.TabIndex = 0;
		this.GroupBox7.Controls.Add(this.cboHOEvent);
		System.Windows.Forms.GroupBox groupBox29 = this.GroupBox7;
		location = new System.Drawing.Point(5, 11);
		groupBox29.Location = location;
		System.Windows.Forms.GroupBox groupBox30 = this.GroupBox7;
		margin = new System.Windows.Forms.Padding(2);
		groupBox30.Margin = margin;
		this.GroupBox7.Name = "GroupBox7";
		System.Windows.Forms.GroupBox groupBox31 = this.GroupBox7;
		margin = new System.Windows.Forms.Padding(2);
		groupBox31.Padding = margin;
		System.Windows.Forms.GroupBox groupBox32 = this.GroupBox7;
		size = new System.Drawing.Size(133, 53);
		groupBox32.Size = size;
		this.GroupBox7.TabIndex = 32;
		this.GroupBox7.TabStop = false;
		this.GroupBox7.Text = "Event Name";
		this.cboHOEvent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboHOEvent.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox4 = this.cboHOEvent;
		location = new System.Drawing.Point(4, 17);
		comboBox4.Location = location;
		System.Windows.Forms.ComboBox comboBox5 = this.cboHOEvent;
		margin = new System.Windows.Forms.Padding(2);
		comboBox5.Margin = margin;
		this.cboHOEvent.Name = "cboHOEvent";
		System.Windows.Forms.ComboBox comboBox6 = this.cboHOEvent;
		size = new System.Drawing.Size(125, 21);
		comboBox6.Size = size;
		this.cboHOEvent.TabIndex = 0;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.KeyPreview = true;
		this.Name = "frmPromoPoints";
		this.Text = "Promo Points Configuration";
		this.Panel1.ResumeLayout(false);
		this.TabCity.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox4.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox7.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].Width = 300;
			grdAllRecords.RootTable.Columns[2].Caption = "Points%";
			grdAllRecords.RootTable.Columns[2].FormatString = "";
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[2].MaxLength = checked(5 + global::Utility.Utility.gintAmountRound);
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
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
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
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
		try
		{
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(new RewardPromoPointsDAL().GetAllEventsList(), "cboid not in (6,7)");
			DataTable dataTable = filterDataFromDataTable.ToTable();
			DataRow dataRow = dataTable.NewRow();
			dataRow["CboID"] = 0;
			dataRow["ENGL_US"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			cboEvent.DisplayMember = "ENGL_US";
			cboEvent.ValueMember = "CboID";
			cboEvent.DataSource = dataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(new RewardPromoPointsDAL().GetAllEventsList(), "cboID in (6,7)");
			DataTable dataTable2 = filterDataFromDataTable2.ToTable();
			DataRow dataRow2 = dataTable2.NewRow();
			dataRow2["CboID"] = 0;
			dataRow2["ENGL_US"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable2.Rows.InsertAt(dataRow2, 0);
			cboHOEvent.DisplayMember = "ENGL_US";
			cboHOEvent.ValueMember = "CboID";
			cboHOEvent.DataSource = dataTable2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
		try
		{
			DataTable all = new PromoPointsDAL().GetAll(Conversions.ToInteger(cboEvent.SelectedValue));
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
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
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			object[] array = new object[5];
			if (dialogResult == DialogResult.Yes)
			{
				if (TabCity.SelectedIndex == 0)
				{
					array[0] = RuntimeHelpers.GetObjectValue(cboEvent.SelectedValue);
					array[1] = cboEvent.Text;
					if (dtpFrom.Enabled)
					{
						array[2] = dtpFrom.Value;
						array[3] = dtpTo.Value;
					}
					DataTable dataTable = (DataTable)grdAllRecords.DataSource;
					dataTable.AcceptChanges();
					if (new PromoPointsDAL().Update(dataTable, array))
					{
						GetAllRecords();
					}
				}
				else
				{
					array[0] = RuntimeHelpers.GetObjectValue(cboHOEvent.SelectedValue);
					array[1] = cboHOEvent.Text.Replace("'", "''");
					array[2] = "True";
					array[3] = txtFlatPointsForHO.Text;
					array[4] = txtSMS.Text.Replace("'", "''");
					if (Conversions.ToBoolean(new PromoPointsDAL().InsertHOData(array)))
					{
						cboHOEvent_SelectedIndexChanged(null, null);
					}
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmPromoPoints_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					btnUpdate_Click(null, null);
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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

	private void frmPromoPoints_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			FillCombos();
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

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabCity.SelectedIndex == 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboEvent.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidEvent"));
					return;
				}
				if (DateTime.Compare(dtpFrom.Value, dtpTo.Value) > 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidPromoPointsDate"));
					return;
				}
			}
			else
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtFlatPointsForHO.Text.Trim(), string.Empty, TextCompare: false) == 0) | !Versioned.IsNumeric(txtFlatPointsForHO.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgInvalidPromoPointsEnter"));
					txtFlatPointsForHO.Focus();
					return;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(cboHOEvent.SelectedValue, 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidEvent"));
					return;
				}
			}
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (e.Column.Index != 2)
			{
				return;
			}
			if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = 0;
				return;
			}
			Type typeFromHandle = typeof(Math);
			object[] array = new object[2];
			array[0] = RuntimeHelpers.GetObjectValue(e.Value);
			array[1] = global::Utility.Utility.gintAmountRound;
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, true };
			object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", array2, null, null, array3);
			if (array3[0])
			{
				e.Value = RuntimeHelpers.GetObjectValue(array2[0]);
			}
			if (array3[1])
			{
				global::Utility.Utility.gintAmountRound = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
			}
			e.Value = RuntimeHelpers.GetObjectValue(obj);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cboEvent_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			dtpFrom.Value = DateTime.Now;
			dtpTo.Value = DateTime.Now;
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select isnull(isHOpromoPoints,0),validFrom,validTo from tblDefLoyaltyClubPromoPoints where eventID=", cboEvent.SelectedValue), "")));
			if (dataRow != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[1])))
			{
				dtpFrom.Value = Conversions.ToDate(dataRow[1]);
				dtpTo.Value = Conversions.ToDate(dataRow[2]);
			}
			DataTable all = new PromoPointsDAL().GetAll(Conversions.ToInteger(cboEvent.SelectedValue));
			grdAllRecords.DataSource = all;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboEvent.SelectedValue, 6, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(cboEvent.SelectedValue, 7, TextCompare: false))))
			{
				dtpFrom.Enabled = false;
				dtpTo.Enabled = false;
			}
			else
			{
				dtpFrom.Enabled = true;
				dtpTo.Enabled = true;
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

	private void cboHOEvent_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select isnull(HoPromoPoints,0),isnull(SMS,'') from tblDefLoyaltyClubPromoPoints where eventID=", cboHOEvent.SelectedValue), "")));
			if (dataRow != null)
			{
				txtFlatPointsForHO.Text = Conversions.ToString(Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[0])), global::Utility.Utility.gintAmountRound));
				txtSMS.Text = Conversions.ToString(dataRow[1]);
			}
			else
			{
				txtFlatPointsForHO.Text = string.Empty;
				txtSMS.Text = string.Empty;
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

	private void txtFlatPointsForHO_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}
}
