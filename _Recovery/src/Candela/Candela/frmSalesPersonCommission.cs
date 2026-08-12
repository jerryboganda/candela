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
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSalesPersonCommission : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductItemID,
		ProductCode,
		ProductName,
		CostPrice,
		SPCommission,
		CommissionType,
		Delete
	}

	private enum SavedGrid
	{
		ItemID,
		Code,
		Name,
		Cost,
		Commission,
		Type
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

	[AccessedThroughProperty("TabSPCommission")]
	private TabPage _TabSPCommission;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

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

	[AccessedThroughProperty("lblSalesPersonCommission")]
	private Label _lblSalesPersonCommission;

	[AccessedThroughProperty("txtSalesPersonCommission")]
	private TextBox _txtSalesPersonCommission;

	[AccessedThroughProperty("RadioSPPercentage")]
	private RadioButton _RadioSPPercentage;

	[AccessedThroughProperty("RadioSPValue")]
	private RadioButton _RadioSPValue;

	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[AccessedThroughProperty("ToolTip2")]
	private ToolTip _ToolTip2;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grdSavedRecords")]
	private GridEX _grdSavedRecords;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	private NameValueCollection mobjControlList;

	private List<SetSPCommission> mobjModel;

	private DataTable dt;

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

	internal virtual TabPage TabSPCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabSPCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabSPCommission = value;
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

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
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
			EventHandler value2 = txtProduct_Load;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct -= obj;
				_txtProduct.Load -= value2;
			}
			_txtProduct = value;
			if (_txtProduct != null)
			{
				_txtProduct.GetProduct += obj;
				_txtProduct.Load += value2;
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
			ColumnActionEventHandler value3 = grdAllRecords_ColumnButtonClick;
			EventHandler value4 = grdAllRecords_GotFocus;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown -= value2;
				_grdAllRecords.ColumnButtonClick -= value3;
				_grdAllRecords.GotFocus -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.KeyDown += value2;
				_grdAllRecords.ColumnButtonClick += value3;
				_grdAllRecords.GotFocus += value4;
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
			_TabPriceChange = value;
		}
	}

	internal virtual Label lblSalesPersonCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSalesPersonCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSalesPersonCommission = value;
		}
	}

	internal virtual TextBox txtSalesPersonCommission
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSalesPersonCommission;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtSalesPersonCommission_TextChanged;
			if (_txtSalesPersonCommission != null)
			{
				_txtSalesPersonCommission.TextChanged -= value2;
			}
			_txtSalesPersonCommission = value;
			if (_txtSalesPersonCommission != null)
			{
				_txtSalesPersonCommission.TextChanged += value2;
			}
		}
	}

	internal virtual RadioButton RadioSPPercentage
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioSPPercentage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioSPPercentage = value;
		}
	}

	internal virtual RadioButton RadioSPValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioSPValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioSPValue = value;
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

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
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

	public frmSalesPersonCommission()
	{
		base.FormClosing += frmSalesPersonCommission_FormClosing;
		base.Load += frmSalesPersonCommission_Load;
		base.Activated += frmSalesPersonCommission_Activated;
		base.Resize += frmSalesPersonCommission_Resize;
		base.KeyDown += frmDefCity_KeyDown;
		__ENCAddToList(this);
		dt = new DataTable();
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmSalesPersonCommission));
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
		this.TabSPCommission = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnHelp = new System.Windows.Forms.Button();
		this.RadioSPPercentage = new System.Windows.Forms.RadioButton();
		this.RadioSPValue = new System.Windows.Forms.RadioButton();
		this.lblSalesPersonCommission = new System.Windows.Forms.Label();
		this.txtSalesPersonCommission = new System.Windows.Forms.TextBox();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.chkHoldProduct = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabPriceChange = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.grdSavedRecords = new Janus.Windows.GridEX.GridEX();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.ToolTip2 = new System.Windows.Forms.ToolTip(this.components);
		this.txtProduct = new Candela.uiCtrlProductCode();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.TabSPCommission.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabPriceChange.SuspendLayout();
		this.TabPage1.SuspendLayout();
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
		System.Windows.Forms.Panel panel = this.Panel1;
		System.Drawing.Point location = new System.Drawing.Point(0, 556);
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
		this.TabSPCommission.Controls.Add(this.GroupBox1);
		this.TabSPCommission.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabSPCommission = this.TabSPCommission;
		location = new System.Drawing.Point(4, 22);
		tabSPCommission.Location = location;
		System.Windows.Forms.TabPage tabSPCommission2 = this.TabSPCommission;
		margin = new System.Windows.Forms.Padding(0);
		tabSPCommission2.Margin = margin;
		this.TabSPCommission.Name = "TabSPCommission";
		System.Windows.Forms.TabPage tabSPCommission3 = this.TabSPCommission;
		size = new System.Drawing.Size(1020, 531);
		tabSPCommission3.Size = size;
		this.TabSPCommission.TabIndex = 0;
		this.TabSPCommission.Text = "Set SalesPerson Commission";
		this.TabSPCommission.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.RadioSPPercentage);
		this.GroupBox1.Controls.Add(this.RadioSPValue);
		this.GroupBox1.Controls.Add(this.lblSalesPersonCommission);
		this.GroupBox1.Controls.Add(this.txtSalesPersonCommission);
		this.GroupBox1.Controls.Add(this.btnLoadFile);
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
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button21 = this.btnHelp;
		location = new System.Drawing.Point(945, 34);
		button21.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button22 = this.btnHelp;
		size = new System.Drawing.Size(22, 23);
		button22.Size = size;
		this.btnHelp.TabIndex = 41;
		this.btnHelp.UseVisualStyleBackColor = true;
		this.RadioSPPercentage.AutoSize = true;
		System.Windows.Forms.RadioButton radioSPPercentage = this.RadioSPPercentage;
		location = new System.Drawing.Point(706, 40);
		radioSPPercentage.Location = location;
		this.RadioSPPercentage.Name = "RadioSPPercentage";
		System.Windows.Forms.RadioButton radioSPPercentage2 = this.RadioSPPercentage;
		size = new System.Drawing.Size(80, 17);
		radioSPPercentage2.Size = size;
		this.RadioSPPercentage.TabIndex = 10;
		this.RadioSPPercentage.Text = "Percentage";
		this.RadioSPPercentage.UseVisualStyleBackColor = true;
		this.RadioSPValue.AutoSize = true;
		this.RadioSPValue.Checked = true;
		System.Windows.Forms.RadioButton radioSPValue = this.RadioSPValue;
		location = new System.Drawing.Point(648, 40);
		radioSPValue.Location = location;
		this.RadioSPValue.Name = "RadioSPValue";
		System.Windows.Forms.RadioButton radioSPValue2 = this.RadioSPValue;
		size = new System.Drawing.Size(52, 17);
		radioSPValue2.Size = size;
		this.RadioSPValue.TabIndex = 9;
		this.RadioSPValue.TabStop = true;
		this.RadioSPValue.Text = "Value";
		this.RadioSPValue.UseVisualStyleBackColor = true;
		this.lblSalesPersonCommission.AutoSize = true;
		System.Windows.Forms.Label label = this.lblSalesPersonCommission;
		location = new System.Drawing.Point(407, 40);
		label.Location = location;
		this.lblSalesPersonCommission.Name = "lblSalesPersonCommission";
		System.Windows.Forms.Label label2 = this.lblSalesPersonCommission;
		size = new System.Drawing.Size(123, 13);
		label2.Size = size;
		this.lblSalesPersonCommission.TabIndex = 8;
		this.lblSalesPersonCommission.Text = "Salesperson Commission";
		System.Windows.Forms.TextBox textBox = this.txtSalesPersonCommission;
		location = new System.Drawing.Point(540, 37);
		textBox.Location = location;
		this.txtSalesPersonCommission.MaxLength = 12;
		this.txtSalesPersonCommission.Name = "txtSalesPersonCommission";
		System.Windows.Forms.TextBox textBox2 = this.txtSalesPersonCommission;
		size = new System.Drawing.Size(102, 20);
		textBox2.Size = size;
		this.txtSalesPersonCommission.TabIndex = 7;
		System.Windows.Forms.Button button23 = this.btnLoadFile;
		location = new System.Drawing.Point(840, 35);
		button23.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button24 = this.btnLoadFile;
		size = new System.Drawing.Size(99, 23);
		button24.Size = size;
		this.btnLoadFile.TabIndex = 5;
		this.btnLoadFile.Text = "Load File";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.chkHoldProduct.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkHoldProduct;
		location = new System.Drawing.Point(277, 39);
		checkBox.Location = location;
		this.chkHoldProduct.Name = "chkHoldProduct";
		System.Windows.Forms.CheckBox checkBox2 = this.chkHoldProduct;
		size = new System.Drawing.Size(113, 17);
		checkBox2.Size = size;
		this.chkHoldProduct.TabIndex = 6;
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
		this.TabPriceChange.Controls.Add(this.TabSPCommission);
		this.TabPriceChange.Controls.Add(this.TabPage1);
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
		this.TabPage1.Controls.Add(this.UiCtrlGridBar2);
		this.TabPage1.Controls.Add(this.grdSavedRecords);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		size = new System.Drawing.Size(1020, 531);
		tabPage2.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Records";
		this.TabPage1.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(85, 37);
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
		this.txtProduct.TabIndex = 3;
		this.txtProduct.Tag = "";
		this.txtProduct.Tax_at_Retail_Price = false;
		this.txtProduct.Unit = "";
		this.txtProduct.UsingForSessions = false;
		this.txtProduct.VAT = 0.0;
		this.txtProduct.VatType = "";
		this.txtProduct.VatValue = 0.0;
		this.txtProduct.WhichKeyPressed = System.Windows.Forms.Keys.None;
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
		this.Name = "frmSalesPersonCommission";
		this.Tag = "frmSalesPersonCommission";
		this.Text = "Set SalesPerson Commission";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabSPCommission.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabPriceChange.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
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
		string strSql = "SELECT tblproductItem.product_item_id, case when tbldeflineitems.isassortmentenabled=1 then  tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code  else  tblDefProducts.Product_number end AS [ProductCode],tblDefProducts.item_name as [Product Name], Isnull(tblProductItem.Avg_Cost_Price,0) as [Cost Price],  tblProductItem.SPCommission [Commission], tblProductItem.SPCommissionType [Type]  FROM tblProductItem   INNER JOIN   tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN   tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN   tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id   inner join tblDefLineItems on tbldefproducts.line_item_id = tblDefLineItems.line_item_id  Where isnull(tblProductItem.SPCommission,0) > 0 ";
		DataTable dataTable = new DALReports().GetDataTable(strSql);
		grdSavedRecords.DataSource = dataTable;
		grdSavedRecords.RetrieveStructure();
		ApplyDetailGridSetting();
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	private void ApplyDetailGridSetting()
	{
		grdSavedRecords.RootTable.Columns[0].Visible = false;
		grdSavedRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdSavedRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
		grdSavedRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
		if (!ModUtlVariables.gObjUserInfo.IsCostUser)
		{
			grdSavedRecords.RootTable.Columns[3].Visible = false;
		}
		else
		{
			grdSavedRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
		}
		grdSavedRecords.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdSavedRecords.RootTable.Columns[2].EditType = EditType.NoEdit;
		grdSavedRecords.RootTable.Columns[2].Width = 250;
		grdSavedRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
		grdSavedRecords.RootTable.Columns[4].EditType = EditType.NoEdit;
		grdSavedRecords.RootTable.Columns[1].FilterEditType = FilterEditType.TextBox;
		grdSavedRecords.RootTable.Columns[2].FilterEditType = FilterEditType.TextBox;
		grdSavedRecords.RootTable.Columns[4].FilterEditType = FilterEditType.TextBox;
		grdSavedRecords.RootTable.Columns[3].FilterEditType = FilterEditType.TextBox;
		grdSavedRecords.RootTable.Columns[5].FormatString = "";
		grdSavedRecords.RootTable.Columns[5].FilterEditType = FilterEditType.DropDownList;
		grdSavedRecords.RootTable.Columns[5].EditType = EditType.NoEdit;
		grdSavedRecords.RootTable.Columns[5].HasValueList = true;
		grdSavedRecords.RootTable.Columns[5].ValueList.PopulateValueList(new string[2] { "Value", "Percentage" });
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdSavedRecords", grdSavedRecords);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[0].FormatString = string.Empty;
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[2].Width = 250;
			grdAllRecords.RootTable.Columns[1].Width = 250;
			grdAllRecords.RootTable.Columns[3].Width = 150;
			grdAllRecords.RootTable.Columns[6].Width = 117;
			if (!ModUtlVariables.gObjUserInfo.IsCostUser)
			{
				grdAllRecords.RootTable.Columns[3].Visible = false;
			}
			else
			{
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			}
			foreach (GridEXColumn column in grdAllRecords.RootTable.Columns)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(column.Caption, "SPCommission", TextCompare: false) != 0)
				{
					column.EditType = EditType.NoEdit;
				}
			}
			grdAllRecords.RootTable.Columns[6].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[6].Selectable = true;
			grdAllRecords.RootTable.Columns[6].ButtonText = "Delete";
			grdAllRecords.RootTable.Columns[6].ButtonStyle = ButtonStyle.ButtonCell;
			grdAllRecords.RootTable.Columns[6].ButtonDisplayMode = CellButtonDisplayMode.Always;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FilterEditType = FilterEditType.DropDownList;
			grdAllRecords.RootTable.Columns[5].EditType = EditType.DropDownList;
			grdAllRecords.RootTable.Columns[5].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[5].HasValueList = true;
			grdAllRecords.RootTable.Columns[5].ValueList.PopulateValueList(new string[2] { "Value", "Percentage" });
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Near;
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
			case global::Utility.Utility.EnumDataMode.Edit:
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

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
				{
					btnNew.Enabled = false;
					btnSave.Enabled = false;
					btnUpdate.Enabled = false;
					btnDelete.Enabled = false;
					btnCancel.Enabled = false;
					SetNavigationButtons(Mode);
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) != 0)
				{
				}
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
			if (Mode == global::Utility.Utility.EnumDataMode.Edit)
			{
				if (grdAllRecords.RowCount > 0)
				{
					FillModel();
					return true;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmptyGrd"));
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void FillModel(string Condition = "")
	{
		try
		{
			mobjModel = new List<SetSPCommission>();
			grdAllRecords.Update();
			DataTable dataTable = (DataTable)grdAllRecords.DataSource;
			dataTable.AcceptChanges();
			if (dataTable == null)
			{
				return;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				SetSPCommission setSPCommission = new SetSPCommission();
				SetSPCommission setSPCommission2 = setSPCommission;
				setSPCommission.SPCommissionType = Conversions.ToString(row[5]);
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(row[4])))
				{
					setSPCommission.SPCommissionAmount = Conversions.ToDouble(row[4]);
				}
				else
				{
					setSPCommission.SPCommissionAmount = 0.0;
				}
				setSPCommission.ProductItemID = Conversions.ToInteger(row[0]);
				setSPCommission.ProductItemPrice = Conversions.ToDouble(row[3]);
				mobjModel.Add(setSPCommission);
				setSPCommission2 = null;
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
					if (new SetSPCommissionDAL().Update(mobjModel))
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
						txtSalesPersonCommission.Text = "";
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Delete(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Delete
		return this.Delete(Condition);
	}

	private void frmSalesPersonCommission_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmSalesPersonCommission_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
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
			lblSalesPersonCommission.Text = "Salesperson Commission";
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			GetAllRecords();
			TabPriceChange.SelectTab(0);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmSalesPersonCommission_Activated(object sender, EventArgs e)
	{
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
			mobjModel = null;
		}
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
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
			else if (e.Control & (e.KeyCode == Keys.U))
			{
				if (btnUpdate.Enabled)
				{
					Update();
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

	private void frmSalesPersonCommission_Resize(object sender, EventArgs e)
	{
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
				DataColumn column5 = new DataColumn("SPCommission", typeof(double));
				dt.Columns.Add(column5);
				DataColumn column6 = new DataColumn("CommissionType", typeof(string));
				dt.Columns.Add(column6);
				DataColumn column7 = new DataColumn("Delete", typeof(string));
				dt.Columns.Add(column7);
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
				stringBuilder.AppendLine("CASE WHEN tblDefLineItems.isassortmentenabled = 1 THEN tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_number END AS [ProductCode],");
				stringBuilder.AppendLine(" tblDefProducts.item_name as [ProductName], Isnull(tblProductItem.Avg_Cost_Price,0) as [CostPrice],tblProductItem.SPCommission,tblProductItem.SPCommissionType");
				stringBuilder.AppendLine(" FROM tblDefProductPrice INNER JOIN ");
				stringBuilder.AppendLine(" tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
				stringBuilder.AppendLine(" INNER JOIN tblDefLineItems on tbldefproducts.line_item_id = tblDefLineItems.line_item_id   ");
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
					if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(records.Rows[0][4].ToString(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(records.Rows[0][4].ToString(), "0.0000", TextCompare: false) == 0))
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSalesPersonCommission.Text, "", TextCompare: false) == 0)
						{
							dataRow[4] = 0;
						}
						else
						{
							dataRow[4] = txtSalesPersonCommission.Text;
						}
						if (RadioSPValue.Checked)
						{
							dataRow[5] = "Value";
						}
						else
						{
							dataRow[5] = "Percentage";
						}
					}
					else
					{
						dataRow[4] = records.Rows[0][4].ToString();
						dataRow[5] = records.Rows[0][5].ToString();
					}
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

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		checked
		{
			frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
			try
			{
				OpenFileDialog1.Filter = "Text files (*.txt)|*.txt|All files|*.*";
				if (OpenFileDialog1.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				if (grdAllRecords.RecordCount > 0)
				{
					DialogResult dialogResult = DialogResult.No;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMessageDeleteProducts"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.No)
					{
						return;
					}
				}
				string[] array = File.ReadAllLines(OpenFileDialog1.FileName);
				if (array.Length == 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEmptyLoaderFile"));
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.AppendLine(" SELECT tblDefProductPrice.product_Item_id, ");
				stringBuilder2.AppendLine("CASE WHEN tblDefLineItems.isassortmentenabled = 1 THEN tblDefProducts.Product_number + '-' + tblDefSizes.field_code + '-' + tblDefCombinitions.field_code ELSE tblDefProducts.Product_number END AS [ProductCode],");
				stringBuilder2.AppendLine(" tblDefProducts.item_name as [ProductName], Isnull(tblProductItem.Avg_Cost_Price,0) as [CostPrice],tblProductItem.SPCommission As [SPCommission],tblProductItem.SPCommissionType As [CommissionType],'0' As[ Delete]");
				stringBuilder2.AppendLine(" FROM tblDefProductPrice INNER JOIN ");
				stringBuilder2.AppendLine(" tblProductItem ON tblDefProductPrice.product_item_id = tblProductItem.Product_Item_ID INNER JOIN ");
				stringBuilder2.AppendLine(" tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN ");
				stringBuilder2.AppendLine(" tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN ");
				stringBuilder2.AppendLine(" tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id ");
				stringBuilder2.AppendLine(" INNER JOIN tblDefLineItems on tbldefproducts.line_item_id = tblDefLineItems.line_item_id   ");
				stringBuilder2.AppendLine(" Where tbldefProductPrice.end_date is null ");
				DataTable dataTable = new DAL.DALReports().GetDataTable(stringBuilder2.ToString());
				DataTable dataTable2 = dataTable.Clone();
				frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(Name, array.Length - 1, "Loading Products....");
				frmProgressBar_Dynamic2.PB.Maximum = array.Length;
				if (array[0].Contains(","))
				{
					int num = array.Length - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						Application.DoEvents();
						frmProgressBar_Dynamic2.PB.Value++;
						frmProgressBar_Dynamic2.lblStatus.Text = "Loading Products " + Conversions.ToString(num2) + " of " + Conversions.ToString(array.Length) + "...";
						Application.DoEvents();
						string text = array[num2].ToString();
						if (text.Contains(","))
						{
							if (text.Length > 0)
							{
								DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[ProductCode] = '" + Strings.Replace(text.Split(',')[0].ToString(), "'", "''") + "'  ", "[ProductCode]");
								if (filterDataFromDataTable.Count > 0)
								{
									filterDataFromDataTable[0][4] = Convert.ToDecimal(text.Split(',')[1]);
									if (RadioSPValue.Checked)
									{
										filterDataFromDataTable[0][5] = "Value";
									}
									else
									{
										filterDataFromDataTable[0][5] = "Percentage";
									}
									if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(filterDataFromDataTable[0][4].ToString(), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(filterDataFromDataTable[0][4].ToString(), "0.0000", TextCompare: false) == 0))
									{
										if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtSalesPersonCommission.Text, "", TextCompare: false) == 0)
										{
											filterDataFromDataTable[0][4] = 0;
										}
										else
										{
											filterDataFromDataTable[0][4] = txtSalesPersonCommission.Text;
										}
										if (RadioSPValue.Checked)
										{
											filterDataFromDataTable[0][5] = "Value";
										}
										else
										{
											filterDataFromDataTable[0][5] = "Percentage";
										}
									}
									DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("product_Item_id = ", filterDataFromDataTable[0][0])), "product_Item_id");
									if (filterDataFromDataTable2.Count == 0)
									{
										dataTable2.ImportRow(filterDataFromDataTable[0].Row);
									}
								}
								else
								{
									stringBuilder.AppendLine(text.ToString());
								}
							}
						}
						else
						{
							ModUtlGlobalFunctions.ShowErrorMessage("Invalid Product Code at " + Application.StartupPath + "\\Products_Not_Defined_Product Sales Person Commission.txt");
						}
						num2++;
					}
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(stringBuilder.ToString(), "", TextCompare: false) != 0)
				{
					StreamWriter streamWriter;
					if (!File.Exists(Application.StartupPath + "\\Products_Not_Defined_Product Sales Person Commission.txt"))
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Products_Not_Defined_Product Sales Person Commission.txt");
					}
					else
					{
						streamWriter = new StreamWriter(Application.StartupPath + "\\Products_Not_Defined_Product Sales Person Commission.txt");
						streamWriter.Write("");
					}
					streamWriter.Write(stringBuilder.ToString());
					streamWriter.Flush();
					streamWriter.Close();
					ModUtlGlobalFunctions.ShowErrorMessage("Invalid Product Code at " + Application.StartupPath + "\\Products_Not_Defined_Product Sales Person Commission.txt");
				}
				dt = dataTable2;
				grdAllRecords.DataSource = dt;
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
			finally
			{
				if (frmProgressBar_Dynamic2 != null)
				{
					frmProgressBar_Dynamic2.Close();
					frmProgressBar_Dynamic2.Dispose();
				}
			}
		}
	}

	private void txtSalesPersonCommission_TextChanged(object sender, EventArgs e)
	{
		if (!Versioned.IsNumeric(txtSalesPersonCommission.Text.Trim()))
		{
			txtSalesPersonCommission.Text = "";
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgProductCommissionLoader"));
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	private void txtProduct_Load(object sender, EventArgs e)
	{
	}

	private void grdSavedRecords_DoubleClick(object sender, EventArgs e)
	{
		uiCtrlProductCode uiCtrlProductCode2 = new uiCtrlProductCode();
		try
		{
			if (grdSavedRecords.RowCount > 0 && grdSavedRecords.GetRow().RowType != RowType.FilterRow)
			{
				uiCtrlProductCode2.ProductItemID = Conversions.ToInteger(grdSavedRecords.GetValue(0).ToString());
				TabPriceChange.SelectedIndex = 0;
				txtProduct_GetProduct(uiCtrlProductCode2);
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
