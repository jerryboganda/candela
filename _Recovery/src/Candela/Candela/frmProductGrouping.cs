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
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmProductGrouping : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductItemID,
		ProductCode,
		ProductName,
		CostPrice,
		RetailPrice,
		Delete
	}

	private enum SavedGrid
	{
		GroupName,
		Count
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

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("TabProductGroup")]
	private TabPage _TabProductGroup;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("chkHoldProduct")]
	private CheckBox _chkHoldProduct;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtProduct")]
	private uiCtrlProductCode _txtProduct;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabPriceChange")]
	private TabControl _TabPriceChange;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("ToolTip2")]
	private ToolTip _ToolTip2;

	[AccessedThroughProperty("TabRecord")]
	private TabPage _TabRecord;

	[AccessedThroughProperty("grdSavedRecords")]
	private GridEX _grdSavedRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("lblGroupName")]
	private Label _lblGroupName;

	[AccessedThroughProperty("txtGroupName")]
	private TextBox _txtGroupName;

	private NameValueCollection mobjControlList;

	private List<ProductAssemblyGroup> mobjModel;

	private DataTable dt;

	private string PKGroupName;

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

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual TabPage TabProductGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabProductGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabProductGroup = value;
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

	internal virtual CheckBox chkHoldProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHoldProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHoldProduct_CheckedChanged;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged -= value2;
			}
			_chkHoldProduct = value;
			if (_chkHoldProduct != null)
			{
				_chkHoldProduct.CheckedChanged += value2;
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

	internal virtual uiCtrlProductCode txtProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiCtrlProductCode.Product obj = txtProduct_GetProduct;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct -= obj;
			}
			_txtProduct = value;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct += obj;
			}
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
			KeyEventHandler value2 = grdAllRecords_KeyDown;
			EventHandler value3 = grdAllRecords_GotFocus;
			ColumnActionEventHandler value4 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown -= value2;
				_grdAllRecords.GotFocus -= value3;
				_grdAllRecords.ColumnButtonClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown += value2;
				_grdAllRecords.GotFocus += value3;
				_grdAllRecords.ColumnButtonClick += value4;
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

	internal virtual TabControl TabPriceChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPriceChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabPriceChange_Click;
			if (_TabPriceChange != null)
			{
				_TabPriceChange.Click -= value2;
			}
			_TabPriceChange = value;
			if (_TabPriceChange != null)
			{
				_TabPriceChange.Click += value2;
			}
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual ToolTip ToolTip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolTip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolTip2 = value;
		}
	}

	internal virtual TabPage TabRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabRecord = value;
		}
	}

	internal virtual GridEX grdSavedRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdSavedRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdSavedRecords_DoubleClick;
			if (_grdSavedRecords != null)
			{
				_grdSavedRecords.DoubleClick -= value2;
			}
			_grdSavedRecords = value;
			if (_grdSavedRecords != null)
			{
				_grdSavedRecords.DoubleClick += value2;
			}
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

	internal virtual Label lblGroupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGroupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGroupName = value;
		}
	}

	internal virtual TextBox txtGroupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGroupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGroupName = value;
		}
	}

	public frmProductGrouping()
	{
		base.KeyDown += frmProductGrouping_KeyDown;
		base.Activated += frmProductGrouping_Activated;
		base.FormClosing += frmProductGrouping_FormClosing;
		base.Load += frmProductGrouping_Load;
		__ENCAddToList(this);
		dt = new DataTable();
		PKGroupName = "";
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmProductGrouping));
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
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.TabProductGroup = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.lblGroupName = new System.Windows.Forms.Label();
		this.txtGroupName = new System.Windows.Forms.TextBox();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtProduct = new Candela.uiCtrlProductCode();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabPriceChange = new System.Windows.Forms.TabControl();
		this.TabRecord = new System.Windows.Forms.TabPage();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.grdSavedRecords = new Janus.Windows.GridEX.GridEX();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.ToolTip2 = new System.Windows.Forms.ToolTip(this.components);
		this.Panel1.SuspendLayout();
		this.TabProductGroup.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPriceChange.SuspendLayout();
		this.TabRecord.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdSavedRecords).BeginInit();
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
		this.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 557);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.ToolTip1.SetToolTip(this.btnExit, "Exit");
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
		this.ToolTip1.SetToolTip(this.btnUpdate, "Update");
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
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.TabProductGroup.Controls.Add(this.GroupBox1);
		this.TabProductGroup.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabProductGroup = this.TabProductGroup;
		location = new System.Drawing.Point(4, 22);
		tabProductGroup.Location = location;
		System.Windows.Forms.TabPage tabProductGroup2 = this.TabProductGroup;
		margin = new System.Windows.Forms.Padding(0);
		tabProductGroup2.Margin = margin;
		this.TabProductGroup.Name = "TabProductGroup";
		System.Windows.Forms.TabPage tabProductGroup3 = this.TabProductGroup;
		size = new System.Drawing.Size(1020, 531);
		tabProductGroup3.Size = size;
		this.TabProductGroup.TabIndex = 0;
		this.TabProductGroup.Text = "Product Group";
		this.TabProductGroup.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.lblGroupName);
		this.GroupBox1.Controls.Add(this.txtGroupName);
		this.GroupBox1.Controls.Add(this.chkHoldProduct);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.txtProduct);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(996, 66);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.lblGroupName.AutoSize = true;
		System.Windows.Forms.Label label = this.lblGroupName;
		location = new System.Drawing.Point(21, 16);
		label.Location = location;
		this.lblGroupName.Name = "lblGroupName";
		System.Windows.Forms.Label label2 = this.lblGroupName;
		size = new System.Drawing.Size(67, 13);
		label2.Size = size;
		this.lblGroupName.TabIndex = 10;
		this.lblGroupName.Text = "Group Name";
		System.Windows.Forms.TextBox textBox = this.txtGroupName;
		location = new System.Drawing.Point(90, 13);
		textBox.Location = location;
		this.txtGroupName.MaxLength = 100;
		this.txtGroupName.Name = "txtGroupName";
		System.Windows.Forms.TextBox textBox2 = this.txtGroupName;
		size = new System.Drawing.Size(166, 20);
		textBox2.Size = size;
		this.txtGroupName.TabIndex = 9;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(300, 39);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 11;
		this.chkHoldProduct.Text = "Hold Product Help";
		this.chkHoldProduct.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(21, 39);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(44, 13);
		label4.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Product";
		this.txtProduct.AllowHold = false;
		this.txtProduct.AllowiWeightBarCodeScanning = false;
		this.txtProduct.ApplyLineItemFilter = false;
		this.txtProduct.BarcodeType = "";
		this.txtProduct.batchNo = "";
		this.txtProduct.ClearAfterSelection = true;
		this.txtProduct.CombinitionCode = "";
		this.txtProduct.CombinitionID = 0;
		this.txtProduct.CombinitionName = "";
		this.txtProduct.CompleteLengthWhenEmpty = true;
		this.txtProduct.ConFactor = 1.0;
		this.txtProduct.CostPrice = 0.0;
		this.txtProduct.CustomerBarCodeEnabled = false;
		this.txtProduct.EditMask = "";
		this.txtProduct.EnableMissedSale = false;
		this.txtProduct.EnableProductCodeSecurity = false;
		this.txtProduct.FilterByLineItemCombo = null;
		this.txtProduct.HSCode = "";
		this.txtProduct.IsLoyaltyClubItem = false;
		this.txtProduct.IsNestedBarcode = false;
		this.txtProduct.IsNewRecord = false;
		this.txtProduct.IsOneLoadLineItem = false;
		this.txtProduct.IsWeightedBarcode = false;
		this.txtProduct.KeepFocus = true;
		this.txtProduct.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.txtProduct.LastSelectedLineItem = null;
		this.txtProduct.LineItemID = 0;
		this.txtProduct.LineItemName = "";
		Candela.uiCtrlProductCode obj = this.txtProduct;
		location = new System.Drawing.Point(90, 37);
		obj.Location = location;
		this.txtProduct.Name = "txtProduct";
		this.txtProduct.NestedBarcodeID = 0L;
		this.txtProduct.NestedBarcodePackQty = 0.0;
		this.txtProduct.NewMode = false;
		this.txtProduct.NotForDiscount = false;
		this.txtProduct.Price = 0.0;
		this.txtProduct.ProdControl = null;
		this.txtProduct.ProductCode = "";
		this.txtProduct.ProductCombinitionID = 0;
		this.txtProduct.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.txtProduct.ProductID = 0;
		this.txtProduct.ProductItemID = 0;
		this.txtProduct.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.txtProduct.Remarks = "";
		this.txtProduct.RFIDProduct = false;
		this.txtProduct.RFIDScanned = true;
		this.txtProduct.RFIDWhere = false;
		this.txtProduct.RRP = 0.0;
		this.txtProduct.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.txtProduct.SessionQty = 0.0;
		Candela.uiCtrlProductCode obj2 = this.txtProduct;
		size = new System.Drawing.Size(186, 20);
		obj2.Size = size;
		this.txtProduct.SizeCode = "";
		this.txtProduct.SizeID = 0;
		this.txtProduct.SizeName = "";
		this.txtProduct.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.txtProduct.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.txtProduct.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.txtProduct.Stock = 0.0;
		this.txtProduct.SupplierID = "";
		this.txtProduct.TabIndex = 10;
		this.txtProduct.Tag = "";
		this.txtProduct.Tax_at_Retail_Price = false;
		this.txtProduct.Unit = "";
		this.txtProduct.UsingForSessions = false;
		this.txtProduct.VAT = 0.0;
		this.txtProduct.VatType = "";
		this.txtProduct.VatValue = 0.0;
		this.txtProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(9, 78);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(996, 444);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdAllRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 61);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(987, 377);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 18;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(987, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabPriceChange.Controls.Add(this.TabProductGroup);
		this.TabPriceChange.Controls.Add(this.TabRecord);
		System.Windows.Forms.TabControl tabPriceChange = this.TabPriceChange;
		location = new System.Drawing.Point(0, 0);
		tabPriceChange.Location = location;
		System.Windows.Forms.TabControl tabPriceChange2 = this.TabPriceChange;
		margin = new System.Windows.Forms.Padding(0);
		tabPriceChange2.Margin = margin;
		this.TabPriceChange.Name = "TabPriceChange";
		System.Windows.Forms.TabControl tabPriceChange3 = this.TabPriceChange;
		location = new System.Drawing.Point(0, 0);
		tabPriceChange3.Padding = location;
		this.TabPriceChange.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabPriceChange4 = this.TabPriceChange;
		size = new System.Drawing.Size(1028, 557);
		tabPriceChange4.Size = size;
		this.TabPriceChange.TabIndex = 0;
		this.TabRecord.Controls.Add(this.UiCtrlGridBar2);
		this.TabRecord.Controls.Add(this.grdSavedRecords);
		System.Windows.Forms.TabPage tabRecord = this.TabRecord;
		location = new System.Drawing.Point(4, 22);
		tabRecord.Location = location;
		this.TabRecord.Name = "TabRecord";
		System.Windows.Forms.TabPage tabRecord2 = this.TabRecord;
		size = new System.Drawing.Size(1020, 531);
		tabRecord2.Size = size;
		this.TabRecord.TabIndex = 1;
		this.TabRecord.Text = "Records";
		this.TabRecord.UseVisualStyleBackColor = true;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(11, 5);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdSavedRecords;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar2.TabIndex = 20;
		this.UiCtrlGridBar2.TabStop = false;
		this.grdSavedRecords.AllowDelete = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdSavedRecords.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
		this.grdSavedRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdSavedRecords.GroupByBoxVisible = false;
		this.grdSavedRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdSavedRecords;
		location = new System.Drawing.Point(8, 36);
		gridEX3.Location = location;
		this.grdSavedRecords.Name = "grdSavedRecords";
		this.grdSavedRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdSavedRecords;
		size = new System.Drawing.Size(1003, 486);
		gridEX4.Size = size;
		this.grdSavedRecords.TabIndex = 19;
		this.grdSavedRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabPriceChange);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmProductGrouping";
		this.Tag = "frmProductGrouping";
		this.Text = "Product Group";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabProductGroup.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPriceChange.ResumeLayout(false);
		this.TabRecord.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdSavedRecords).EndInit();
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
		try
		{
			DataTable all = new ProductGroupingDal().GetAll();
			grdSavedRecords.DataSource = all;
			grdSavedRecords.RetrieveStructure();
			ApplyDetailGridSetting();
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

	private void ApplyDetailGridSetting()
	{
		try
		{
			grdSavedRecords.RootTable.Columns[0].Width = 250;
			grdSavedRecords.RootTable.Columns[1].Width = 250;
			grdSavedRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
			grdSavedRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSavedRecords", grdSavedRecords);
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
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = string.Empty;
			grdAllRecords.RootTable.Columns[3].Visible = false;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[2].Width = 250;
			grdAllRecords.RootTable.Columns[1].Width = 250;
			grdAllRecords.RootTable.Columns[5].Width = 117;
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Caption, "SPCommission", TextCompare: false) != 0)
				{
					column.EditType = EditType.NoEdit;
				}
			}
			grdAllRecords.RootTable.Columns[5].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[5].Selectable = true;
			grdAllRecords.RootTable.Columns[5].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[5].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[5].ButtonDisplayMode = CellButtonDisplayMode.Always;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			grdAllRecords.AutomaticSort = true;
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
		try
		{
			switch (mode)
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
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		txtGroupName.Text = "";
		txtGroupName.Focus();
		dt = null;
		grdAllRecords.DataSource = null;
		grdAllRecords.DataSource = dt;
		grdAllRecords.RetrieveStructure();
		ApplySecurity(global::Utility.Utility.EnumDataMode.New);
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				txtGroupName.Focus();
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtGroupName.Text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Group Name is required.");
				txtGroupName.Focus();
				return false;
			}
			string text = txtGroupName.Text;
			int i = 0;
			for (int length = text.Length; i < length; i = checked(i + 1))
			{
				char c = text[i];
				if (!char.IsLetterOrDigit(c) & !char.IsControl(c) & !char.IsWhiteSpace(c))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Special characters are not allowed in group name.");
					txtGroupName.Text = string.Empty;
					txtGroupName.Focus();
					return false;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) != 0)
			{
				if (Mode == global::Utility.Utility.EnumDataMode.New)
				{
					if (new ProductGroupingDal().CheckUniqueGroupName(txtGroupName.Text))
					{
						ModUtlGlobalFunctions.ShowErrorMessage("Group Name is already exits.");
						txtGroupName.Focus();
						return false;
					}
				}
				else if (((Mode == global::Utility.Utility.EnumDataMode.Edit) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(PKGroupName, txtGroupName.Text, TextCompare: false) != 0)) && new ProductGroupingDal().CheckUniqueGroupName(txtGroupName.Text))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Group Name is already exits.");
					txtGroupName.Focus();
					return false;
				}
			}
			if (grdAllRecords.RowCount > 0)
			{
				FillModel();
				return true;
			}
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmptyGrd"));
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new List<ProductAssemblyGroup>();
			grdAllRecords.Update();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			if (dataTable == null)
			{
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				ProductAssemblyGroup productAssemblyGroup = new ProductAssemblyGroup();
				ProductAssemblyGroup productAssemblyGroup2 = productAssemblyGroup;
				productAssemblyGroup.productItemID = Conversions.ToInteger(row[0]);
				productAssemblyGroup.GroupName = txtGroupName.Text;
				mobjModel.Add(productAssemblyGroup);
				productAssemblyGroup2 = null;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.FillModel(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillModel
		this.FillModel(Condition);
	}

	public bool Save(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					Application.DoEvents();
					if (new ProductGroupingDal().Add(mobjModel))
					{
						StringBuilder stringBuilder = new StringBuilder();
						grdAllRecords.UpdateData();
						dt = null;
						grdSavedRecords.SelectionChanged -= grdSavedRecords_SelectionChanged;
						GetAllRecords();
						grdSavedRecords.SelectionChanged += grdSavedRecords_SelectionChanged;
						ReSetControls();
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"));
						}
					}
				}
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

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				if (dialogResult == DialogResult.Yes)
				{
					Application.DoEvents();
					if (new ProductGroupingDal().Update(mobjModel, PKGroupName))
					{
						StringBuilder stringBuilder = new StringBuilder();
						grdAllRecords.UpdateData();
						dt = null;
						grdAllRecords.DataSource = null;
						grdAllRecords.DataSource = dt;
						grdAllRecords.RetrieveStructure();
						if (ModUtlVariables.gblnShowAfterUpdateMessages)
						{
							ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
						}
						GetAllRecords();
					}
				}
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
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public bool Delete(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Disabled, "BackEndDeleteValidation"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
				if (dialogResult == DialogResult.Yes && new ProductGroupingDal().Deleted(PKGroupName))
				{
					grdAllRecords.UpdateData();
					dt = null;
					txtGroupName.Text = "";
					grdAllRecords.DataSource = null;
					grdAllRecords.DataSource = dt;
					grdAllRecords.RetrieveStructure();
					GetAllRecords();
				}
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

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void frmProductGrouping_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmProductGrouping_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			grdAllRecords.AutomaticSort = false;
			bool result = false;
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("is_auto_hold_product"), out result);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			chkHoldProduct.Checked = result;
			Label1.Text = "Product";
			GetAllRecords();
			TabPriceChange.SelectTab(0);
			txtGroupName.Focus();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdSavedRecords_DoubleClick(null, null);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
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
			mobjModel = null;
			txtGroupName.Focus();
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdSavedRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdSavedRecords.Row > 0)
					{
						grdSavedRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdSavedRecords.Row >= 0)
					{
						grdSavedRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdSavedRecords.Row = grdSavedRecords.RowCount - 1;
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

	private void frmProductGrouping_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdSavedRecords_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
			{
				if (btnExit.Enabled)
				{
					Close();
				}
			}
			else if ((e.KeyCode == Keys.H && e.Control) ? true : false)
			{
				try
				{
					ModUtlVariables.gblnShowHelp = false;
					if (File.Exists(Application.StartupPath + "\\Help\\CandelaHelp.chm"))
					{
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Set Sales Person Commission");
						ModUtlVariables.gblnShowHelp = true;
					}
					else
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgHelpFileMissing"));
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
			if (e.KeyCode == Keys.F9)
			{
				grdAllRecords.Focus();
				grdAllRecords.MoveLast();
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

	private void txtProduct_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			grdAllRecords.UpdateData();
			dt = (DataTable)grdAllRecords.DataSource;
			if (dt != null && dt.Constraints.Count == 0)
			{
				UniqueConstraint constraint = new UniqueConstraint("ItemID", dt.Columns[0], isPrimaryKey: true);
				dt.Constraints.Add(constraint);
			}
			if (dt == null)
			{
				dt = new DataTable();
			}
			if (dt.Columns.Count <= 0)
			{
				DataColumn column = new DataColumn("product_Item_id", typeof(int));
				dt.Columns.Add(column);
				DataColumn column2 = new DataColumn("ProductCode", typeof(string));
				dt.Columns.Add(column2);
				DataColumn column3 = new DataColumn("ProductName", typeof(string));
				dt.Columns.Add(column3);
				DataColumn column4 = new DataColumn("CostPrice", typeof(double));
				dt.Columns.Add(column4);
				DataColumn column5 = new DataColumn("RetailPrice", typeof(double));
				dt.Columns.Add(column5);
				DataColumn column6 = new DataColumn("Delete", typeof(string));
				dt.Columns.Add(column6);
			}
			DataRow[] array = dt.Select("Product_Item_ID=" + Conversions.ToString(sender.ProductItemID));
			if (array.Length > 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgProductisAlreadyLoaded"));
				return;
			}
			try
			{
				StringBuilder stringBuilder = new StringBuilder();
				Cursor = Cursors.WaitCursor;
				stringBuilder.AppendLine(" SELECT tblDefProductPrice.product_Item_id, ");
				stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS [ProductCode] ", " CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code End AS [ProductCode]"), " ,")));
				stringBuilder.AppendLine(" tblDefProducts.item_name as [ProductName], Isnull(tblProductItem.Avg_Cost_Price,0) as [CostPrice],tblDefProductPrice.product_price as RetailPrice");
				stringBuilder.AppendLine(" FROM tblDefProductPrice INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
				stringBuilder.AppendLine(" inner join tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID ");
				stringBuilder.AppendLine(" Where tbldefProductPrice.end_date is null ");
				stringBuilder.AppendLine(" AND tblProductItem.Product_Item_ID = " + Conversions.ToString(sender.ProductItemID) + " ");
				DataTable records = new ShopSalesReportDAL().GetRecords(stringBuilder.ToString());
				DataRow dataRow = default(DataRow);
				if (dt != null)
				{
					dataRow = dt.NewRow();
					dataRow[0] = records.Rows[0][0].ToString();
					dataRow[1] = records.Rows[0][1].ToString();
					dataRow[2] = records.Rows[0][2].ToString();
					dataRow[3] = records.Rows[0][3].ToString();
					dataRow[4] = records.Rows[0][4].ToString();
				}
				dt.Rows.Add(dataRow);
				grdAllRecords.DataSource = dt;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
				Cursor = Cursors.Default;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (ex2.Message.Contains("Column 'product_Item_id' is constrained to be unique"))
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgProductisAlreadyLoaded"));
				}
				throw ex2;
			}
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdAllRecords.AllowDelete = InheritableBoolean.True;
			grdAllRecords.Delete();
			grdAllRecords.Update();
			grdAllRecords.Refetch();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void chkHoldProduct_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			txtProduct.AllowHold = chkHoldProduct.Checked;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdAllRecords_GotFocus(object sender, EventArgs e)
	{
		grdAllRecords.MoveFirst();
	}

	private void grdAllRecords_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.F9)
			{
				txtProduct.txtProductCode.Focus();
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

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgProductCommissionLoader"));
	}

	private void grdSavedRecords_DoubleClick(object sender, EventArgs e)
	{
		uiCtrlProductCode uiCtrlProductCode2 = new uiCtrlProductCode();
		try
		{
			if (((DataTable)grdSavedRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdSavedRecords.GetRow() != null)
			{
				if (grdSavedRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdSavedRecords.Row = checked(grdSavedRecords.Row - 1);
				}
				else if (grdSavedRecords.GetRow().RowType != RowType.FilterRow)
				{
					string groupName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdSavedRecords.GetValue(0).ToString()), " ", grdSavedRecords.GetValue(0).ToString()));
					FectchProductDetail(groupName);
					TabPriceChange.SelectedIndex = 0;
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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

	private void grdSavedRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdSavedRecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else if (grdSavedRecords.GetRow() != null)
			{
				if (grdSavedRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdSavedRecords.Row = checked(grdSavedRecords.Row - 1);
				}
				else if (grdSavedRecords.GetRow().RowType != RowType.FilterRow)
				{
					string groupName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdSavedRecords.GetValue(0).ToString()), " ", grdSavedRecords.GetValue(0).ToString()));
					FectchProductDetail(groupName);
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

	private void frmProductGrouping_Activated(object sender, EventArgs e)
	{
		grdSavedRecords.SelectionChanged += grdSavedRecords_SelectionChanged;
	}

	private void FectchProductDetail(string GroupName = "")
	{
		try
		{
			PKGroupName = GroupName;
			txtGroupName.Text = GroupName;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(" SELECT tblDefProductPrice.product_Item_id, ");
			stringBuilder.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")), "  tblDefProducts.Product_number  AS [ProductCode] ", " CASE WHEN IsNull(IsAssortmentEnabled, 0) = 0 THEN  tblDefProducts.Product_number  ELSE tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code End AS [ProductCode]"), " ,")));
			stringBuilder.AppendLine(" tblDefProducts.item_name as [ProductName], Isnull(tblProductItem.Avg_Cost_Price,0) as [CostPrice],tblDefProductPrice.product_price as RetailPrice,'Delete' as [Delete] ");
			stringBuilder.AppendLine(" FROM tblDefProductPrice INNER JOIN ");
			stringBuilder.AppendLine(" tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN ");
			stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
			stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
			stringBuilder.AppendLine(" inner join tblDefLineItems ON tblDefLineItems.Line_Item_ID = tblDefProducts.Line_Item_ID ");
			stringBuilder.AppendLine(" inner join tblProductGroups GP on GP.ProductItemId = tblDefProductPrice.product_Item_id ");
			stringBuilder.AppendLine(" Where tbldefProductPrice.end_date is null ");
			stringBuilder.AppendLine(" AND GP.GroupName = '" + txtGroupName.Text + "' ");
			DataTable dataTable = new DALReports().GetDataTable(stringBuilder.ToString());
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			if (TabPriceChange.SelectedIndex == 0)
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			}
			txtGroupName.Focus();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabPriceChange_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabPriceChange.SelectedIndex == 1)
			{
				if (TabPriceChange.SelectedIndex == 1)
				{
					ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
				}
				grdSavedRecords.SelectionChanged -= grdSavedRecords_SelectionChanged;
				GetAllRecords();
				grdSavedRecords.SelectionChanged += grdSavedRecords_SelectionChanged;
			}
			else if (grdSavedRecords.RecordCount > 0)
			{
				if (grdSavedRecords.GetRow().RowType != RowType.FilterRow)
				{
					grdSavedRecords_DoubleClick(null, null);
				}
				else
				{
					ReSetControls();
				}
			}
			else
			{
				ReSetControls();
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

	private void txtProduct_Load(object sender, EventArgs e)
	{
	}
}
