using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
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
public class frmTempPO : Form, IGeneral
{
	private enum EnumAllRecords
	{
		ProductName,
		ProductCode,
		MOQ,
		ReqQty,
		POQty,
		Rate,
		Sampling,
		Scheme,
		FOC,
		Supplier,
		Template,
		ProductItemId,
		RegionID,
		POSupplierID,
		MinQty,
		MaxQty,
		POIntransitQty
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabTempPO")]
	private TabControl _TabTempPO;

	[AccessedThroughProperty("TabPgTempPO")]
	private TabPage _TabPgTempPO;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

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

	public List<string> _CR_Shop_IDs;

	public int _TempPO_ShopID;

	public double _Rate;

	public int _SupplierID;

	public bool _chkRaisePO;

	public double _MinQty;

	public double _MaxQty;

	public double _POQty;

	public double _Sampling;

	public double _Scheme;

	public double _FOC;

	private NameValueCollection mobjControlList;

	private DataTable Products;

	[AccessedThroughProperty("frmprcsreq")]
	private frmConsolidate _frmprcsreq;

	internal virtual TabControl TabTempPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabTempPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabTempPO = value;
		}
	}

	internal virtual TabPage TabPgTempPO
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgTempPO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgTempPO = value;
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
			ColumnActionEventHandler value2 = grdAllRecords_ColumnButtonClick;
			UpdatingCellEventHandler value3 = grdAllRecords_UpdatingCell;
			ColumnActionEventHandler value4 = grdAllRecords_CellValueChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick -= value2;
				_grdAllRecords.UpdatingCell -= value3;
				_grdAllRecords.CellValueChanged -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.ColumnButtonClick += value2;
				_grdAllRecords.UpdatingCell += value3;
				_grdAllRecords.CellValueChanged += value4;
			}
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
			_btnNew = value;
		}
	}

	public List<string> CR_Shop_IDs
	{
		get
		{
			return _CR_Shop_IDs;
		}
		set
		{
			_CR_Shop_IDs = value;
		}
	}

	public int TempPO_ShopID
	{
		get
		{
			return _TempPO_ShopID;
		}
		set
		{
			_TempPO_ShopID = value;
		}
	}

	public double Rate
	{
		get
		{
			return _Rate;
		}
		set
		{
			_Rate = value;
		}
	}

	public int SupplierID
	{
		get
		{
			return _SupplierID;
		}
		set
		{
			_SupplierID = value;
		}
	}

	public bool chkRaisePO
	{
		get
		{
			return _chkRaisePO;
		}
		set
		{
			_chkRaisePO = value;
		}
	}

	public double MinQty
	{
		get
		{
			return _MinQty;
		}
		set
		{
			_MinQty = value;
		}
	}

	public double MaxQty
	{
		get
		{
			return _MaxQty;
		}
		set
		{
			_MaxQty = value;
		}
	}

	public double POQty
	{
		get
		{
			return _POQty;
		}
		set
		{
			_POQty = value;
		}
	}

	public double Sampling
	{
		get
		{
			return _Sampling;
		}
		set
		{
			_Sampling = value;
		}
	}

	public double Scheme
	{
		get
		{
			return _Scheme;
		}
		set
		{
			_Scheme = value;
		}
	}

	public double FOC
	{
		get
		{
			return _FOC;
		}
		set
		{
			_FOC = value;
		}
	}

	private frmConsolidate frmprcsreq
	{
		[DebuggerNonUserCode]
		get
		{
			return _frmprcsreq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_frmprcsreq = value;
		}
	}

	public frmTempPO()
	{
		base.KeyDown += frmTempPO_KeyDown;
		base.Load += frmTempPO_Load;
		__ENCAddToList(this);
		_CR_Shop_IDs = new List<string>();
		_TempPO_ShopID = 0;
		_Rate = 0.0;
		_SupplierID = 0;
		_chkRaisePO = false;
		_MinQty = 0.0;
		_MaxQty = 0.0;
		_POQty = 0.0;
		_Sampling = 0.0;
		_Scheme = 0.0;
		_FOC = 0.0;
		Products = new DataTable();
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
		this.TabTempPO = new System.Windows.Forms.TabControl();
		this.TabPgTempPO = new System.Windows.Forms.TabPage();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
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
		this.TabTempPO.SuspendLayout();
		this.TabPgTempPO.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabTempPO.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabTempPO.Controls.Add(this.TabPgTempPO);
		System.Windows.Forms.TabControl tabTempPO = this.TabTempPO;
		System.Drawing.Point location = new System.Drawing.Point(0, 4);
		tabTempPO.Location = location;
		System.Windows.Forms.TabControl tabTempPO2 = this.TabTempPO;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabTempPO2.Margin = margin;
		this.TabTempPO.Name = "TabTempPO";
		System.Windows.Forms.TabControl tabTempPO3 = this.TabTempPO;
		location = new System.Drawing.Point(0, 0);
		tabTempPO3.Padding = location;
		this.TabTempPO.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabTempPO4 = this.TabTempPO;
		System.Drawing.Size size = new System.Drawing.Size(834, 525);
		tabTempPO4.Size = size;
		this.TabTempPO.TabIndex = 6;
		this.TabPgTempPO.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgTempPO = this.TabPgTempPO;
		location = new System.Drawing.Point(4, 22);
		tabPgTempPO.Location = location;
		System.Windows.Forms.TabPage tabPgTempPO2 = this.TabPgTempPO;
		margin = new System.Windows.Forms.Padding(0);
		tabPgTempPO2.Margin = margin;
		this.TabPgTempPO.Name = "TabPgTempPO";
		System.Windows.Forms.TabPage tabPgTempPO3 = this.TabPgTempPO;
		size = new System.Drawing.Size(826, 499);
		tabPgTempPO3.Size = size;
		this.TabPgTempPO.TabIndex = 0;
		this.TabPgTempPO.Text = "Temp PO";
		this.TabPgTempPO.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 7);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(817, 495);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.ColumnAutoResize = true;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(805, 456);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(804, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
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
		location = new System.Drawing.Point(0, 512);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(834, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(775, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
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
		this.btnCancel.Enabled = false;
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
		this.btnPrevious.Enabled = false;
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
		this.btnDelete.Enabled = false;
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
		this.btnNext.Enabled = false;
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
		this.btnUpdate.Enabled = false;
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
		this.btnLast.Enabled = false;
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
		this.btnNew.Enabled = false;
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
		this.AllowDrop = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoScroll = true;
		size = new System.Drawing.Size(834, 562);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabTempPO);
		this.KeyPreview = true;
		size = new System.Drawing.Size(850, 600);
		this.MaximumSize = size;
		size = new System.Drawing.Size(764, 600);
		this.MinimumSize = size;
		this.Name = "frmTempPO";
		this.ShowInTaskbar = false;
		this.Text = "Temp PO";
		this.TabTempPO.ResumeLayout(false);
		this.TabPgTempPO.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Width = 190;
			grdAllRecords.RootTable.Columns[1].Width = 160;
			grdAllRecords.RootTable.Columns[10].Width = 75;
			grdAllRecords.RootTable.Columns[5].Width = 100;
			grdAllRecords.RootTable.Columns[3].Width = 75;
			grdAllRecords.RootTable.Columns[4].Width = 75;
			grdAllRecords.RootTable.Columns[5].Width = 80;
			grdAllRecords.RootTable.Columns[4].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[3].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[14].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[14].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[15].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[15].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[9].EditType = EditType.DropDownList;
			grdAllRecords.RootTable.Columns[9].FilterEditType = FilterEditType.DropDownList;
			grdAllRecords.RootTable.Columns[9].HasValueList = true;
			grdAllRecords.RootTable.Columns[9].ValueList.PopulateValueList(((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSupplierList.ToString()]).Copy().DefaultView, "Supplier ID", "Supplier Name");
			grdAllRecords.RootTable.Columns[9].DataMember = "Supplier_Id";
			grdAllRecords.RootTable.Columns[9].Key = "Supplier_Id";
			grdAllRecords.RootTable.Columns[9].Caption = "Supplier";
			grdAllRecords.RootTable.Columns[9].EditType = EditType.DropDownList;
			grdAllRecords.RootTable.Columns[10].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[10].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[10].ButtonText = "Template";
			grdAllRecords.RootTable.Columns[10].TextAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[10].HeaderAlignment = TextAlignment.Center;
			grdAllRecords.RootTable.Columns[11].Visible = false;
			grdAllRecords.RootTable.Columns[12].Visible = false;
			grdAllRecords.RootTable.Columns[13].Visible = false;
			grdAllRecords.RootTable.Columns[13].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[11].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[12].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[14].Visible = false;
			grdAllRecords.RootTable.Columns[15].Visible = false;
			grdAllRecords.RootTable.Columns[6].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[6].Width = 80;
			grdAllRecords.RootTable.Columns[6].MaxLength = 8;
			grdAllRecords.RootTable.Columns[6].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[6].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[7].Width = 80;
			grdAllRecords.RootTable.Columns[7].MaxLength = 8;
			grdAllRecords.RootTable.Columns[7].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[7].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[8].Width = 80;
			grdAllRecords.RootTable.Columns[8].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[8].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[8].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[16].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[16].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[16].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[16].Position = 9;
			grdAllRecords.RootTable.Columns[16].Caption = "PO Intransit";
			grdAllRecords.RootTable.Columns[2].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
			grdAllRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar1.btnExport.Enabled = false;
				UiCtrlGridBar1.btnCSV.Enabled = false;
			}
			else
			{
				UiCtrlGridBar1.btnExport.Enabled = true;
				UiCtrlGridBar1.btnCSV.Enabled = true;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar1.btnPrint.Enabled = false;
			}
			else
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
			string empty = string.Empty;
			if (Products.Rows.Count > 0)
			{
				Products.Clear();
			}
			foreach (string cR_Shop_ID in CR_Shop_IDs)
			{
				string[] array = cR_Shop_ID.Split(',');
				empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Sub_Supplier").ToUpper(), "TRUE", TextCompare: false) != 0) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("  Select Product.[Product Name], Product.[Product Code], Sum(Product.[PO Qty]) as [Required Qty], Sum(Product.[PO Qty]) as [PO Qty] , Product.Rate, 0 as Sampling, 0 as Scheme, 0 as FOC, Product.Supplier_Id, Product.Template, Product.product_item_id, Product.[Region ID], 0 as PO_Supplier, 0 as MinQty , 0 as MaxQty,CONVERT( NUMERIC(20,", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [PO Intransit Qty], Product.[MOQ] from "), " (Select distinct tblDefProducts.item_name AS [Product Name],  case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ISNULL(tblRequisitionRequestDetail.approved_qty, 0)  "), " - ISNULL(tblRequisitionRequestDetail.STR_qty, 0) AS [PO Qty], 0.0 AS Rate, ISNULL(tbldefproducts.supplier_id, 0) AS Supplier_Id, "), " '' AS Template , tblRequisitionRequestDetail.product_item_id, tblDefShops.shop_type as [Region ID],CONVERT( NUMERIC(20,"), Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [PO Intransit Qty], tblMOQ.MOQ as [MOQ]  FROM         tblCRequisition INNER JOIN "), " tblRequisitionRequest ON tblRequisitionRequest.Consolidate_id = tblCRequisition.CR_id AND tblRequisitionRequest.shop_id = tblCRequisition.Shop_id INNER JOIN "), " tblRequisitionRequestDetail ON tblRequisitionRequestDetail.ro_id = tblRequisitionRequest.ro_id AND tblRequisitionRequestDetail.shop_id = tblRequisitionRequest.shop_id INNER JOIN "), " tblProductItem ON tblProductItem.Product_Item_ID = tblRequisitionRequestDetail.product_item_id INNER JOIN "), " tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID  Inner join tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id LEFT OUTER JOIN "), " tblDefShops ON tblDefShops.shop_id = tblCRequisition.Shop_id LEFT OUTER JOIN "), " tblRegionWiseDefltSupp ON tblRegionWiseDefltSupp.RegionID = tblDefShops.shop_type AND tblRegionWiseDefltSupp.PrdItemID = tblRequisitionRequestDetail.product_item_id LEFT OUTER JOIN tblMOQ on tblMOQ.ProductItemId = tblProductItem.Product_Item_ID "), " where (tblCRequisition.CR_id ="), array[0]), ") AND (tblCRequisition.Shop_id ="), array[1]), ")) as Product "), " GROUP BY  Product.product_item_id,Product.[Product Name],  Product.[Product Code], Product.Rate, Product.Supplier_Id, Product.Template, Product.[Region ID], Product.[MOQ] ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("  Select Product.[Product Name], Product.[Product Code], Sum(Product.[PO Qty]) as [Required Qty], Sum(Product.[PO Qty]) as [PO Qty] , Product.Rate, 0 as Sampling, 0 as Scheme, 0 as FOC, Product.Supplier_Id, Product.Template, Product.product_item_id, Product.[Region ID], 0 as PO_Supplier, 0 as MinQty , 0 as MaxQty,CONVERT( NUMERIC(20,", Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, 1, global::Utility.Utility.gintQtyRound)), "),0) As [PO Intransit Qty], Product.[MOQ] from "), " (Select distinct tblDefProducts.item_name AS [Product Name],  case when tbldeflineitems.isassortmentenabled =1 then  dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end AS [Product Code], ISNULL(tblRequisitionRequestDetail.approved_qty, 0)  "), " - ISNULL(tblRequisitionRequestDetail.STR_qty, 0) AS [PO Qty], 0.0 AS Rate, ISNULL(tblRegionWiseDefltSupp.SupplierID, 0) AS Supplier_Id, "), " '' AS Template , tblRequisitionRequestDetail.product_item_id, tblDefShops.shop_type as [Region ID], tblMOQ.MOQ as [MOQ]  FROM         tblCRequisition INNER JOIN "), " tblRequisitionRequest ON tblRequisitionRequest.Consolidate_id = tblCRequisition.CR_id AND tblRequisitionRequest.shop_id = tblCRequisition.Shop_id INNER JOIN "), " tblRequisitionRequestDetail ON tblRequisitionRequestDetail.ro_id = tblRequisitionRequest.ro_id AND tblRequisitionRequestDetail.shop_id = tblRequisitionRequest.shop_id INNER JOIN "), " tblProductItem ON tblProductItem.Product_Item_ID = tblRequisitionRequestDetail.product_item_id INNER JOIN "), " tblDefProducts ON tblDefProducts.product_id = tblProductItem.Product_ID  Inner join tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id LEFT OUTER JOIN "), " tblDefShops ON tblDefShops.shop_id = tblCRequisition.Shop_id LEFT OUTER JOIN "), " tblRegionWiseDefltSupp ON tblRegionWiseDefltSupp.RegionID = tblDefShops.shop_type AND tblRegionWiseDefltSupp.PrdItemID = tblRequisitionRequestDetail.product_item_id LEFT OUTER JOIN tblMOQ on tblMOQ.ProductItemId = tblProductItem.Product_Item_ID "), " where (tblCRequisition.CR_id ="), array[0]), ") AND (tblCRequisition.Shop_id ="), array[1]), ")) as Product "), " GROUP BY  Product.product_item_id,Product.[Product Name],  Product.[Product Code], Product.Rate, Product.Supplier_Id, Product.Template, Product.[Region ID], Product.[MOQ] ")));
				DataTable dataTable = new DALReports().GetDataTable(empty);
				dataTable.Columns["MOQ"].SetOrdinal(checked(dataTable.Columns.IndexOf("Product Code") + 1));
				dataTable.AcceptChanges();
				if (Products.Rows.Count == 0)
				{
					Products = dataTable.Clone();
				}
				foreach (DataRow row in dataTable.Rows)
				{
					DataRow[] array2 = Products.Select("[Product Code]='" + row[1].ToString() + "'");
					if (array2.Length > 0)
					{
						array2[0][4] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(array2[0][4], row[4]);
						array2[0][3] = RuntimeHelpers.GetObjectValue(array2[0][4]);
						Products.AcceptChanges();
					}
					else
					{
						Products.ImportRow(row);
					}
				}
			}
			foreach (DataRow row2 in Products.Rows)
			{
				double num = 1.0;
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT case when (isnull(Pur_Con_Factor,1) = 0 ) then 1 else  isnull(Pur_Con_Factor,1) end  as ConFactor  FROM tbldefProducts inner join tblProductItem  on             tbldefProducts.Product_id = tblProductItem.Product_id          where(Product_Item_ID = ", row2[11]), ")"));
				DataRow dataRow3 = new DAL.DALReports().ReturnDataRow(empty);
				if (dataRow3 != null)
				{
					num = Conversions.ToDouble(dataRow3[0]);
				}
				DataRow dataRow4 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select top 1 DiscountPrice, Startdate, isnull(Sampling,0) as Sampling, isnull(Scheme,0) as Scheme from tblDetailTemplate inner join tblTemplate on tblTemplate.Id = tblDetailTemplate.P_Id  where tblDetailTemplate.ProductItemId =", row2["Product_Item_ID"]), " AND tblTemplate.SupplierId="), row2["Supplier_Id"]), " AND  StartDate <= GetDate() AND ("), NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row2["PO Qty"], num) }, null, null, null)), ">=  MinQuantity AND "), NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row2["PO Qty"], num) }, null, null, null)), "<= MaxQuantity) order by Startdate desc")));
				double num2 = 0.0;
				if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(row2["Supplier_Id"], 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(row2[9], 0, TextCompare: false), dataRow4 == null))))
				{
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     Gross_Unit_Price FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM tblProductionInventory AS tblProductionInventory_1     WHERE  (Product_Item_ID = ", row2[11]), ") and Batch_type = 'Purchase') and Shop_ID ="), TempPO_ShopID), " ) "), " and (Product_Item_ID = "), row2[11]), ") and Shop_ID = "), TempPO_ShopID));
					num2 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)))) ? Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)) : 0.0);
					if (num2 == 0.0)
					{
						num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = ", row2[11]), ")  ORDER BY po_detail_id DESC")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = ", row2[11]), ") AND (Shop_id = "), TempPO_ShopID), ")  ORDER BY po_detail_id DESC")), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
						if (num2 == 0.0)
						{
							num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = ", row2[11]), ")  ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency), " else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), "  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = "), row2[11]), ")  ")), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
						}
					}
					row2[5] = num2;
				}
				else
				{
					row2["Rate"] = RuntimeHelpers.GetObjectValue(dataRow4["DiscountPrice"]);
					row2["Sampling"] = RuntimeHelpers.GetObjectValue(dataRow4["Sampling"]);
					row2["Scheme"] = RuntimeHelpers.GetObjectValue(dataRow4["Scheme"]);
					row2["FOC"] = Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataRow4["Sampling"], dataRow4["Scheme"]);
				}
				row2["PO Qty"] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(row2["PO Qty"], num) }, null, null, null));
				row2["Required Qty"] = RuntimeHelpers.GetObjectValue(row2["PO Qty"]);
				DataRow dataRow5 = new DAL.DALReports().ReturnDataRow(" Select shop_type as [Region] from tblDefShops where Shop_id=" + Conversions.ToString(TempPO_ShopID));
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Sub_Supplier").ToUpper(), "TRUE", TextCompare: false) == 0 && dataRow5 != null)
				{
					DataRow dataRow6 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select isnull(SupplierID,0)  as SupplierID from tblRegionWiseDefltSupp where RegionID=", dataRow5["Region"]), " AND PrdItemId="), row2[11])));
					if (dataRow6 != null)
					{
						row2["Supplier_Id"] = RuntimeHelpers.GetObjectValue(dataRow6["SupplierID"]);
					}
				}
				PurchaseOrderDAL purchaseOrderDAL = new PurchaseOrderDAL();
				double num3 = Conversions.ToDouble(purchaseOrderDAL.GetInTransitQty(Conversions.ToInteger(row2["product_item_id"]), TempPO_ShopID));
				row2["PO Intransit Qty"] = num3;
			}
			grdAllRecords.DataSource = Products;
			if (Products != null)
			{
				Products.Columns[8].Expression = "([Scheme]+[Sampling])";
			}
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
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
			DataRow[] array = ((DataTable)grdAllRecords.DataSource).Select("Supplier_Id=0");
			if (array.Length > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please select supplier of product: " + array[0][1].ToString());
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
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		bool result = default(bool);
		try
		{
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			string[] columns = new string[1] { "Supplier_Id" };
			DataTable distinctSuppliers = GetDistinctSuppliers((DataTable)grdAllRecords.DataSource, columns);
			foreach (DataRow row in distinctSuppliers.Rows)
			{
				DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select isnull(Is_Sub_Supp,0) as Is_Sub_Supp,isnull(main_supp,0) as main_supp,isnull(Cmb_Po_To_Main,0) as Cmb_Po_To_Main,isnull(Credit_limit,0) as Credit_limit, isnull(MOA,0) as MOA from tblDefSuppliers where supplier_id=", row[0])));
				DataRow[] array = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Supplier_Id=", row[0])));
				DataTable dataTable2 = array.CopyToDataTable();
				if (dataRow2 == null)
				{
					continue;
				}
				if (Convert.ToBoolean(dataRow2["Is_Sub_Supp"].ToString()) & Convert.ToBoolean(dataRow2["Cmb_Po_To_Main"].ToString()))
				{
					DataRow[] array2 = array;
					foreach (DataRow dataRow3 in array2)
					{
						dataRow3[13] = RuntimeHelpers.GetObjectValue(dataRow2["main_supp"]);
					}
				}
				else
				{
					DataRow[] array3 = array;
					foreach (DataRow dataRow4 in array3)
					{
						dataRow4[13] = RuntimeHelpers.GetObjectValue(row[0]);
					}
				}
			}
			string[] columns2 = new string[1] { "PO_Supplier" };
			DataTable distinctSuppliers2 = GetDistinctSuppliers((DataTable)grdAllRecords.DataSource, columns2);
			bool flag = false;
			foreach (DataRow row2 in distinctSuppliers2.Rows)
			{
				DataTable dataTable3 = new DataTable();
				string text = string.Empty;
				DataRow[] array4 = dataTable.Select(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("PO_Supplier=", row2["PO_Supplier"]), "  ")));
				DataRow dataRow6 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select isnull(Credit_limit,0) as Credit_limit, isnull(MOA,0) as MOA,field_name as [SupplierName] from tblDefSuppliers where supplier_id=", row2["PO_Supplier"])));
				if (!((dataRow6 != null) & (array4.Length > 0)))
				{
					goto IL_046d;
				}
				DataTable dataTable4 = array4.CopyToDataTable();
				dataTable4.Columns.Add("NetAmount", typeof(decimal));
				dataTable4.Columns["NetAmount"].Expression = "isnull([PO Qty],0) * isnull([Rate],0)";
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("Enable_Sub_Supplier").ToUpper(), "TRUE", TextCompare: false) != 0)
				{
					DataView defaultView = dataTable4.DefaultView;
					dataTable3 = defaultView.ToTable();
					goto IL_046d;
				}
				if (Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow6["MOA"])) != 0)
				{
					DataView defaultView2 = dataTable4.DefaultView;
					defaultView2.RowFilter = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Sum(NetAmount)>=", dataRow6["MOA"]));
					dataTable3 = defaultView2.ToTable();
					if (dataTable3.Rows.Count > 0)
					{
						goto IL_046d;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgValidateSupplierMOA"), dataRow6["SupplierName"])));
				}
				else
				{
					if (Convert.ToInt64(RuntimeHelpers.GetObjectValue(dataRow6["Credit_limit"])) == 0)
					{
						DataView defaultView3 = dataTable4.DefaultView;
						dataTable3 = defaultView3.ToTable();
						goto IL_046d;
					}
					DataView defaultView4 = dataTable4.DefaultView;
					defaultView4.RowFilter = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Sum(NetAmount)<=", dataRow6["Credit_limit"]));
					dataTable3 = defaultView4.ToTable();
					if (dataTable3.Rows.Count > 0)
					{
						goto IL_046d;
					}
					ModUtlGlobalFunctions.ShowValidationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgValidateSupplierCredit"), dataRow6["SupplierName"])));
				}
				goto end_IL_001b;
				IL_046d:
				foreach (DataRow row3 in dataTable3.Rows)
				{
					DataRow dataRow8 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" Select isnull(MOQ,0) as MOQ from tblMOQ where supplierid=", row2["PO_Supplier"]), "AND productitemid="), row3[11])));
					if (dataRow8 != null && Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectGreaterEqual(row3[4], dataRow8["MOQ"], TextCompare: false))))
					{
						text = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3[1], ","));
					}
					DialogResult dialogResult = DialogResult.No;
					if ((!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row3[14], 0, TextCompare: false) || !Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(row3[15], 0, TextCompare: false)) && 0 == 0)
					{
						goto IL_0620;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3[4], row3[14], TextCompare: false))
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3[1], " "), ModUtlGlobalFunctions.GetMessageString("gstrLessPOQtyFromMinQty"))), MessageBoxDefaultButton.Button1);
						if (dialogResult != DialogResult.No)
						{
							goto IL_0620;
						}
					}
					else
					{
						if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row3[4], row3[15], TextCompare: false))
						{
							goto IL_0620;
						}
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3[1], " "), ModUtlGlobalFunctions.GetMessageString("gstrGreaterPOQtyFromMaxQty"))), MessageBoxDefaultButton.Button1);
						if (dialogResult != DialogResult.No)
						{
							goto IL_0620;
						}
					}
					goto end_IL_001b;
					IL_0620:
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectLess(row3[4], row3[3], TextCompare: false))
					{
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3[1], " "), ModUtlGlobalFunctions.GetMessageString("gstrLessPOQtyFromReqQty"))), MessageBoxDefaultButton.Button1);
						if (dialogResult != DialogResult.No)
						{
							continue;
						}
					}
					else
					{
						if (!Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(row3[4], row3[3], TextCompare: false))
						{
							continue;
						}
						dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(row3[1], " "), ModUtlGlobalFunctions.GetMessageString("gstrGreaterPOQtyFromReqQty"))), MessageBoxDefaultButton.Button1);
						if (dialogResult != DialogResult.No)
						{
							continue;
						}
					}
					goto end_IL_001b;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
				{
					if (dataTable3.Rows.Count <= 0)
					{
						continue;
					}
					DataRow[] array5 = dataTable3.Select("[PO Qty] <> 0");
					if (!((array4.Length > 0) & (array5.Length > 0)))
					{
						continue;
					}
					flag = true;
					int num = 0;
					int num2 = 0;
					num = checked((int)Math.Round(PurchaseOrderDAL.GetTempPONo("HO", sqlTransaction, (short)TempPO_ShopID)));
					string commandText = "Select isnull(Max(po_id) ,0) + 1 as MaxID from  tblTempPurchaseOrders  where Shop_ID = " + Conversions.ToString(TempPO_ShopID) + " and UserType = 'HO' ";
					num2 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
					commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Insert into tblTempPurchaseOrders    (po_id,po_no, po_date, supplier_id, shop_id,UserType) Values(" + Conversions.ToString(num2), ","), Conversions.ToString(num)), ", GetDate() , "), row2["PO_Supplier"]), ","), TempPO_ShopID), ",'HO')"), " Select Ident_Current('tblTempPurchaseOrders')"));
					string commandText2 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
					foreach (string cR_Shop_ID in CR_Shop_IDs)
					{
						string[] array6 = cR_Shop_ID.Split(',');
						ProcessReqDAL processReqDAL = new ProcessReqDAL();
						processReqDAL.AddTempPOID(Conversions.ToInteger(array6[0]), TempPO_ShopID, num2, sqlTransaction);
					}
					DataRow[] array7 = array4;
					foreach (DataRow dataRow9 in array7)
					{
						commandText = "Select isnull(Max( po_detail_id) ,0) + 1 as MaxID from  tblTempPurchaseOrderDetail  where Shop_ID = " + Conversions.ToString(TempPO_ShopID) + " and UserType = 'HO'";
						int num3 = Conversions.ToInteger(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null));
						commandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("insert into tblTempPurchaseOrderDetail (po_detail_id,po_id,product_item_id,po_qty,Product_Unit_Price,shop_id,UserType,Product_Sampling,Product_Scheme)  values(" + Conversions.ToString(num3), ", "), Conversions.ToString(num2)), ","), dataRow9[11]), ", "), dataRow9[4]), " , "), dataRow9[5]), ","), TempPO_ShopID), ",'HO', "), dataRow9[6]), ","), dataRow9[7]), ")"), " Select Ident_Current('tblTempPurchaseOrderDetail')"));
						SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, commandText, null);
					}
					continue;
				}
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgMOQValidationMsg") + " " + text.TrimEnd(','));
				goto end_IL_001b;
			}
			if (chkRaisePO & flag)
			{
				foreach (string cR_Shop_ID2 in CR_Shop_IDs)
				{
					string[] array8 = cR_Shop_ID2.Split(',');
					string commandText = " Update tblRequisitionRequest set rq_status = 'Close' where Consolidate_Id=" + array8[0] + " AND shop_id=" + array8[1] + " ";
					string commandText3 = commandText;
					long RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
					ActivityLog activityLog = new ActivityLog();
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblRequisitionRequest";
					activityLog.SQL = commandText;
					activityLog.ShopID = Conversions.ToInteger(array8[1]);
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
					commandText = " Update tblCRequisition set CStatus = 'Close' where CR_Id=" + array8[0] + " AND shop_id=" + array8[1] + " ";
					string commandText4 = commandText;
					RecrodAffected = 0L;
					SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
					activityLog = new ActivityLog();
					activityLog.SQLType = "Update";
					activityLog.TableName = "tblCRequisition";
					activityLog.SQL = commandText;
					activityLog.ShopID = Conversions.ToInteger(array8[1]);
					UtilityDAL.BuildSQLLog(activityLog, sqlTransaction);
				}
			}
			if (ModUtlVariables.gblnShowAfterUpdateMessages & flag)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTempPOSave"));
				Close();
			}
			sqlTransaction.Commit();
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.frmConsolidate.Name, TextCompare: false) == 0)
				{
					frmprcsreq = (frmConsolidate)openForm;
					break;
				}
			}
			frmprcsreq.ConsolidatedReq();
			result = true;
			return result;
			end_IL_001b:;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			throw ex4;
		}
		finally
		{
			sqlConnection.Close();
		}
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

	private void frmTempPO_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if ((e.Control & (e.KeyCode == Keys.S)) && btnSave.Enabled && IsValidate())
			{
				Save();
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

	private void frmTempPO_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			GetAllRecords();
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls("frmProcessRequisitionReq");
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			MinQty = 0.0;
			MaxQty = 0.0;
			if (e.Column.Index != 10)
			{
				return;
			}
			MyProject.Forms.frmProductTemplates.StartPosition = FormStartPosition.CenterParent;
			MyProject.Forms.frmProductTemplates.WindowState = FormWindowState.Normal;
			MyProject.Forms.frmProductTemplates.RegionID = Conversions.ToInteger(grdAllRecords.GetRow().Cells[12].Value);
			MyProject.Forms.frmProductTemplates.ProductItemId = Conversions.ToInteger(grdAllRecords.GetRow().Cells[11].Value);
			MyProject.Forms.frmProductTemplates.POQty = Conversions.ToDouble(grdAllRecords.GetRow().Cells[3].Value);
			ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmProductTemplates, MyProject.Forms.frmProductTemplates.Name);
			MyProject.Forms.frmProductTemplates.ShowDialog();
			if (SupplierID != 0)
			{
				grdAllRecords.GetRow().Cells[9].Value = SupplierID;
				grdAllRecords.GetRow().Cells[5].Value = Rate;
				if (POQty != 0.0)
				{
					grdAllRecords.GetRow().Cells[4].Value = POQty;
				}
				grdAllRecords.GetRow().Cells[14].Value = MinQty;
				grdAllRecords.GetRow().Cells[15].Value = MaxQty;
				grdAllRecords.GetRow().Cells[6].Value = Sampling;
				grdAllRecords.GetRow().Cells[7].Value = Scheme;
				grdAllRecords.GetRow().Cells[8].Value = FOC;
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
			if (IsValidate())
			{
				Save();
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

	public DataTable GetDistinctSuppliers(DataTable dt, string[] columns)
	{
		try
		{
			DataTable dataTable = new DataTable();
			return dt.DefaultView.ToTable(distinct: true, columns);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_CellValueChanged(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Column.Key, "Supplier_Id", TextCompare: false) != 0)
			{
				return;
			}
			string empty = string.Empty;
			double num = 1.0;
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT case when (isnull(Pur_Con_Factor,1) = 0 ) then 1 else  isnull(Pur_Con_Factor,1) end  as ConFactor  FROM tbldefProducts inner join tblProductItem  on             tbldefProducts.Product_id = tblProductItem.Product_id          where(Product_Item_ID = ", grdAllRecords.GetValue(11)), ")"));
			DataRow dataRow = new DAL.DALReports().ReturnDataRow(empty);
			if (dataRow != null)
			{
				num = Conversions.ToDouble(dataRow[0]);
			}
			DataRow dataRow2 = new DAL.DALReports().ReturnDataRow(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("select top 1 DiscountPrice,MinQuantity,MaxQuantity,Startdate from tblDetailTemplate inner join tblTemplate on tblTemplate.Id = tblDetailTemplate.P_Id  where tblDetailTemplate.ProductItemId =", grdAllRecords.GetValue(11)), " AND tblTemplate.SupplierId="), grdAllRecords.GetValue(9)), " AND  StartDate <= GetDate() AND ("), NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdAllRecords.GetValue(4), num) }, null, null, null)), ">=  MinQuantity AND "), NewLateBinding.LateGet(null, typeof(Math), "Ceiling", new object[1] { Microsoft.VisualBasic.CompilerServices.Operators.DivideObject(grdAllRecords.GetValue(4), num) }, null, null, null)), "<= MaxQuantity) order by Startdate desc")));
			double num2 = 0.0;
			if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.OrObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(grdAllRecords.GetValue(9), 0, TextCompare: false), Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectNotEqual(grdAllRecords.GetValue(9), 0, TextCompare: false), dataRow2 == null))))
			{
				empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     Gross_Unit_Price FROM  tblProductionInventory  WHERE     (transaction_date =  (SELECT     MAX(transaction_date)  FROM tblProductionInventory AS tblProductionInventory_1     WHERE  (Product_Item_ID = ", grdAllRecords.GetValue(11)), ") and Batch_type = 'Purchase') and Shop_ID ="), TempPO_ShopID), " ) "), " and (Product_Item_ID = "), grdAllRecords.GetValue(11)), ") and Shop_ID = "), TempPO_ShopID));
				num2 = ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)))) ? Conversions.ToDouble(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, empty, null)) : 0.0);
				if (num2 == 0.0)
				{
					num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = ", grdAllRecords.GetValue(11)), ")  ORDER BY po_detail_id DESC")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT     TOP 1 isnull(Product_Unit_Price, 0) AS Product_Unit_Price   FROM         tblPurchaseOrderDetail WHERE     (Product_Item_ID = ", grdAllRecords.GetValue(11)), ") AND (Shop_id = "), TempPO_ShopID), ")  ORDER BY po_detail_id DESC")), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
					if (num2 == 0.0)
					{
						num2 = Conversions.ToDouble(SQLHelper.ExecuteScaler(commandText: (!global::Utility.Utility.gblnMultiCurrencyON) ? Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = ", grdAllRecords.GetValue(11)), ")  ")) : Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("SELECT    case when( Pur_Con_factor is null or Pur_Con_Factor = 0 ) then   isNull(Avg_Cost_Price, 0) * " + Conversions.ToString(global::Utility.Utility.gBaseCurrency), " else  isNull(Avg_Cost_Price, 0) * Pur_Con_Factor * "), Conversions.ToString(global::Utility.Utility.gBaseCurrency)), "  end  As Avg_Cost_Price   FROM         tblProductItem inner Join tbldefproducts on tbldefproducts.Product_ID = tblProductItem.Product_ID WHERE     (Product_Item_ID = "), grdAllRecords.GetValue(11)), ")  ")), connectionString: SQLHelper.CON_STR, commandType: CommandType.Text, commandParameters: null));
					}
				}
				grdAllRecords.GetRow().Cells[5].Value = num2;
				grdAllRecords.GetRow().Cells[14].Value = 0;
				grdAllRecords.GetRow().Cells[15].Value = 0;
			}
			else
			{
				grdAllRecords.GetRow().Cells[5].Value = RuntimeHelpers.GetObjectValue(dataRow2["DiscountPrice"]);
				grdAllRecords.GetRow().Cells[14].Value = RuntimeHelpers.GetObjectValue(dataRow2["MinQuantity"]);
				grdAllRecords.GetRow().Cells[15].Value = RuntimeHelpers.GetObjectValue(dataRow2["MaxQuantity"]);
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

	private void grdAllRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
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
