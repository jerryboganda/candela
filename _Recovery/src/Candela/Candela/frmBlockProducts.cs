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
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmBlockProducts : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("TabBlockProducts")]
	private TabControl _TabBlockProducts;

	[AccessedThroughProperty("TabPgBlockProducts")]
	private TabPage _TabPgBlockProducts;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnRefresh")]
	private Button _btnRefresh;

	[AccessedThroughProperty("lstCodes")]
	private uiListControl _lstCodes;

	[AccessedThroughProperty("grpProductCode")]
	private GroupBox _grpProductCode;

	[AccessedThroughProperty("lstCombinitions")]
	private uiListControl _lstCombinitions;

	[AccessedThroughProperty("lstSizes")]
	private uiListControl _lstSizes;

	[AccessedThroughProperty("lstShops")]
	private uiListControl _lstShops;

	[AccessedThroughProperty("chkBlock")]
	private CheckBox _chkBlock;

	[AccessedThroughProperty("TabResults")]
	private TabControl _TabResults;

	[AccessedThroughProperty("TabPgProductWise")]
	private TabPage _TabPgProductWise;

	[AccessedThroughProperty("TabPgShopwise")]
	private TabPage _TabPgShopwise;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdShopWise")]
	private GridEX _grdShopWise;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("grdProductWise")]
	private GridEX _grdProductWise;

	[AccessedThroughProperty("lstLineItems")]
	private uiListControl _lstLineItems;

	private NameValueCollection mobjControlList;

	private BlockProducts mobjModel;

	private int intPkId;

	private string strItemsIds;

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

	internal virtual TabControl TabBlockProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabBlockProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabBlockProducts = value;
		}
	}

	internal virtual TabPage TabPgBlockProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBlockProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBlockProducts = value;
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

	internal virtual Button btnRefresh
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRefresh;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRefresh_Click;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click -= value2;
			}
			_btnRefresh = value;
			if (_btnRefresh != null)
			{
				_btnRefresh.Click += value2;
			}
		}
	}

	internal virtual uiListControl lstCodes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCodes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.OnRefreshEventHandler obj = lstCodes_OnRefresh;
			uiListControl.MagnifireEventHandler obj2 = lstCodes_Magnifire;
			if (_lstCodes != null)
			{
				_lstCodes.OnRefresh -= obj;
				_lstCodes.Magnifire -= obj2;
			}
			_lstCodes = value;
			if (_lstCodes != null)
			{
				_lstCodes.OnRefresh += obj;
				_lstCodes.Magnifire += obj2;
			}
		}
	}

	internal virtual GroupBox grpProductCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProductCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProductCode = value;
		}
	}

	internal virtual uiListControl lstCombinitions
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstCombinitions;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstCombinitions = value;
		}
	}

	internal virtual uiListControl lstSizes
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstSizes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstSizes = value;
		}
	}

	internal virtual uiListControl lstShops
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstShops;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstShops = value;
		}
	}

	internal virtual CheckBox chkBlock
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkBlock;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkBlock = value;
		}
	}

	internal virtual TabControl TabResults
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabResults;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabResults_SelectedIndexChanged;
			if (_TabResults != null)
			{
				_TabResults.SelectedIndexChanged -= value2;
			}
			_TabResults = value;
			if (_TabResults != null)
			{
				_TabResults.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgProductWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgProductWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgProductWise = value;
		}
	}

	internal virtual TabPage TabPgShopwise
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgShopwise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgShopwise = value;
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

	internal virtual GridEX grdShopWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdShopWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdShopWise = value;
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
			uiCtrlProductCode.Product obj = UiCtrlProductCode1_GetProduct;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct -= obj;
			}
			_UiCtrlProductCode1 = value;
			if (_UiCtrlProductCode1 != null)
			{
				_UiCtrlProductCode1.GetProduct += obj;
			}
		}
	}

	internal virtual GridEX grdProductWise
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdProductWise;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdProductWise = value;
		}
	}

	internal virtual uiListControl lstLineItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstLineItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.SelectionChange obj = lstLineItems_SelectedIndexChanged;
			uiListControl.SelectionChange obj2 = lstLineItems_SelectedIndexChanged;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned -= obj;
				_lstLineItems.SelectedIndexChaned -= obj2;
			}
			_lstLineItems = value;
			if (_lstLineItems != null)
			{
				_lstLineItems.SelectedIndexChaned += obj;
				_lstLineItems.SelectedIndexChaned += obj2;
			}
		}
	}

	public frmBlockProducts()
	{
		base.FormClosing += frmBlockProducts_FormClosing;
		base.Activated += frmBlockProducts_Activated;
		base.Resize += frmSetProductStatus_Resize;
		base.Load += frmSetProductStatus_Load;
		base.KeyDown += frmSetProductStatus_KeyDown;
		__ENCAddToList(this);
		strItemsIds = string.Empty;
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
		this.btnExit = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.TabBlockProducts = new System.Windows.Forms.TabControl();
		this.TabPgBlockProducts = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnRefresh = new System.Windows.Forms.Button();
		this.chkBlock = new System.Windows.Forms.CheckBox();
		this.grpProductCode = new System.Windows.Forms.GroupBox();
		this.TabResults = new System.Windows.Forms.TabControl();
		this.TabPgProductWise = new System.Windows.Forms.TabPage();
		this.grdProductWise = new Janus.Windows.GridEX.GridEX();
		this.TabPgShopwise = new System.Windows.Forms.TabPage();
		this.grdShopWise = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.lstLineItems = new Candela.uiListControl();
		this.lstCodes = new Candela.uiListControl();
		this.lstShops = new Candela.uiListControl();
		this.lstCombinitions = new Candela.uiListControl();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.lstSizes = new Candela.uiListControl();
		this.Panel1.SuspendLayout();
		this.TabBlockProducts.SuspendLayout();
		this.TabPgBlockProducts.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.grpProductCode.SuspendLayout();
		this.TabResults.SuspendLayout();
		this.TabPgProductWise.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdProductWise).BeginInit();
		this.TabPgShopwise.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdShopWise).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(965, 3);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 3);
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
		location = new System.Drawing.Point(565, 3);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnLast;
		location = new System.Drawing.Point(174, 3);
		button7.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button8 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(403, 3);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 3);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 3);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 3);
		button15.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button16 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnNext;
		location = new System.Drawing.Point(120, 3);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 3);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		this.TabBlockProducts.Controls.Add(this.TabPgBlockProducts);
		System.Windows.Forms.TabControl tabBlockProducts = this.TabBlockProducts;
		location = new System.Drawing.Point(0, 0);
		tabBlockProducts.Location = location;
		System.Windows.Forms.TabControl tabBlockProducts2 = this.TabBlockProducts;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabBlockProducts2.Margin = margin;
		this.TabBlockProducts.Name = "TabBlockProducts";
		System.Windows.Forms.TabControl tabBlockProducts3 = this.TabBlockProducts;
		location = new System.Drawing.Point(0, 0);
		tabBlockProducts3.Padding = location;
		this.TabBlockProducts.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabBlockProducts4 = this.TabBlockProducts;
		size = new System.Drawing.Size(1028, 552);
		tabBlockProducts4.Size = size;
		this.TabBlockProducts.TabIndex = 0;
		this.TabPgBlockProducts.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgBlockProducts = this.TabPgBlockProducts;
		location = new System.Drawing.Point(4, 22);
		tabPgBlockProducts.Location = location;
		this.TabPgBlockProducts.Name = "TabPgBlockProducts";
		System.Windows.Forms.TabPage tabPgBlockProducts2 = this.TabPgBlockProducts;
		margin = new System.Windows.Forms.Padding(3);
		tabPgBlockProducts2.Padding = margin;
		System.Windows.Forms.TabPage tabPgBlockProducts3 = this.TabPgBlockProducts;
		size = new System.Drawing.Size(1020, 526);
		tabPgBlockProducts3.Size = size;
		this.TabPgBlockProducts.TabIndex = 0;
		this.TabPgBlockProducts.Text = "Block Products";
		this.TabPgBlockProducts.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.Controls.Add(this.TabResults);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(997, 516);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.lstLineItems);
		this.Panel2.Controls.Add(this.btnRefresh);
		this.Panel2.Controls.Add(this.chkBlock);
		this.Panel2.Controls.Add(this.lstCodes);
		this.Panel2.Controls.Add(this.lstShops);
		this.Panel2.Controls.Add(this.lstCombinitions);
		this.Panel2.Controls.Add(this.grpProductCode);
		this.Panel2.Controls.Add(this.lstSizes);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(6, 10);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(985, 272);
		panel4.Size = size;
		this.Panel2.TabIndex = 0;
		System.Windows.Forms.Button button21 = this.btnRefresh;
		location = new System.Drawing.Point(328, 239);
		button21.Location = location;
		this.btnRefresh.Name = "btnRefresh";
		System.Windows.Forms.Button button22 = this.btnRefresh;
		size = new System.Drawing.Size(92, 21);
		button22.Size = size;
		this.btnRefresh.TabIndex = 7;
		this.btnRefresh.Tag = "";
		this.btnRefresh.Text = "Refresh";
		this.btnRefresh.UseVisualStyleBackColor = true;
		this.chkBlock.AutoSize = true;
		this.chkBlock.BackColor = System.Drawing.SystemColors.ControlText;
		this.chkBlock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.chkBlock.ForeColor = System.Drawing.Color.Red;
		System.Windows.Forms.CheckBox checkBox = this.chkBlock;
		location = new System.Drawing.Point(426, 240);
		checkBox.Location = location;
		this.chkBlock.Name = "chkBlock";
		System.Windows.Forms.CheckBox checkBox2 = this.chkBlock;
		size = new System.Drawing.Size(122, 17);
		checkBox2.Size = size;
		this.chkBlock.TabIndex = 8;
		this.chkBlock.Text = "Block                ";
		this.chkBlock.UseVisualStyleBackColor = false;
		this.grpProductCode.Controls.Add(this.UiCtrlProductCode1);
		this.grpProductCode.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.grpProductCode;
		location = new System.Drawing.Point(343, 8);
		groupBox3.Location = location;
		this.grpProductCode.Name = "grpProductCode";
		System.Windows.Forms.GroupBox groupBox4 = this.grpProductCode;
		size = new System.Drawing.Size(214, 39);
		groupBox4.Size = size;
		this.grpProductCode.TabIndex = 3;
		this.grpProductCode.TabStop = false;
		this.grpProductCode.Text = "Select Product";
		this.TabResults.Controls.Add(this.TabPgProductWise);
		this.TabResults.Controls.Add(this.TabPgShopwise);
		System.Windows.Forms.TabControl tabResults = this.TabResults;
		location = new System.Drawing.Point(6, 312);
		tabResults.Location = location;
		this.TabResults.Name = "TabResults";
		this.TabResults.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabResults2 = this.TabResults;
		size = new System.Drawing.Size(985, 201);
		tabResults2.Size = size;
		this.TabResults.TabIndex = 2;
		this.TabPgProductWise.Controls.Add(this.grdProductWise);
		System.Windows.Forms.TabPage tabPgProductWise = this.TabPgProductWise;
		location = new System.Drawing.Point(4, 22);
		tabPgProductWise.Location = location;
		this.TabPgProductWise.Name = "TabPgProductWise";
		System.Windows.Forms.TabPage tabPgProductWise2 = this.TabPgProductWise;
		margin = new System.Windows.Forms.Padding(3);
		tabPgProductWise2.Padding = margin;
		System.Windows.Forms.TabPage tabPgProductWise3 = this.TabPgProductWise;
		size = new System.Drawing.Size(977, 175);
		tabPgProductWise3.Size = size;
		this.TabPgProductWise.TabIndex = 0;
		this.TabPgProductWise.Text = "Product Wise";
		this.TabPgProductWise.UseVisualStyleBackColor = true;
		this.grdProductWise.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductWise.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdProductWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdProductWise.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX = this.grdProductWise;
		location = new System.Drawing.Point(4, 5);
		gridEX.Location = location;
		this.grdProductWise.Name = "grdProductWise";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdProductWise;
		size = new System.Drawing.Size(967, 165);
		gridEX2.Size = size;
		this.grdProductWise.TabIndex = 0;
		this.TabPgShopwise.Controls.Add(this.grdShopWise);
		System.Windows.Forms.TabPage tabPgShopwise = this.TabPgShopwise;
		location = new System.Drawing.Point(4, 22);
		tabPgShopwise.Location = location;
		this.TabPgShopwise.Name = "TabPgShopwise";
		System.Windows.Forms.TabPage tabPgShopwise2 = this.TabPgShopwise;
		margin = new System.Windows.Forms.Padding(3);
		tabPgShopwise2.Padding = margin;
		System.Windows.Forms.TabPage tabPgShopwise3 = this.TabPgShopwise;
		size = new System.Drawing.Size(977, 175);
		tabPgShopwise3.Size = size;
		this.TabPgShopwise.TabIndex = 1;
		this.TabPgShopwise.Text = "Shop Wise";
		this.TabPgShopwise.UseVisualStyleBackColor = true;
		this.grdShopWise.ControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShopWise.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdShopWise.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdShopWise.GroupByBoxVisible = false;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdShopWise;
		location = new System.Drawing.Point(5, 6);
		gridEX3.Location = location;
		this.grdShopWise.Name = "grdShopWise";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdShopWise;
		size = new System.Drawing.Size(968, 156);
		gridEX4.Size = size;
		this.grdShopWise.TabIndex = 6;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(6, 284);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = null;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(985, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.UiCtrlGridBar1.TabStop = false;
		this.lstLineItems.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstLineItems.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstLineItems.BackColor = System.Drawing.Color.Transparent;
		this.lstLineItems.disableWhenChecked = false;
		this.lstLineItems.HeadingLabelName = null;
		this.lstLineItems.HeadingText = "Line Items";
		Candela.uiListControl obj = this.lstLineItems;
		location = new System.Drawing.Point(4, 7);
		obj.Location = location;
		this.lstLineItems.Name = "lstLineItems";
		this.lstLineItems.OnlyActiveShops = false;
		this.lstLineItems.ShopOwnerID = null;
		this.lstLineItems.ShowAddNewButton = false;
		this.lstLineItems.ShowFilterButton = false;
		this.lstLineItems.ShowInverse = false;
		this.lstLineItems.ShowMagnifierButton = false;
		this.lstLineItems.ShowNoCheck = false;
		this.lstLineItems.ShowResetAllButton = false;
		this.lstLineItems.ShowSelectall = false;
		Candela.uiListControl obj2 = this.lstLineItems;
		size = new System.Drawing.Size(150, 259);
		obj2.Size = size;
		this.lstLineItems.TabIndex = 9;
		this.lstLineItems.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstCodes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCodes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCodes.BackColor = System.Drawing.Color.Transparent;
		this.lstCodes.disableWhenChecked = false;
		this.lstCodes.HeadingLabelName = "lblCodes";
		this.lstCodes.HeadingText = "Codes";
		Candela.uiListControl obj3 = this.lstCodes;
		location = new System.Drawing.Point(160, 7);
		obj3.Location = location;
		this.lstCodes.Name = "lstCodes";
		this.lstCodes.OnlyActiveShops = false;
		this.lstCodes.ShopOwnerID = null;
		this.lstCodes.ShowAddNewButton = false;
		this.lstCodes.ShowFilterButton = true;
		this.lstCodes.ShowInverse = true;
		this.lstCodes.ShowMagnifierButton = true;
		this.lstCodes.ShowNoCheck = false;
		this.lstCodes.ShowResetAllButton = true;
		this.lstCodes.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstCodes;
		size = new System.Drawing.Size(176, 259);
		obj4.Size = size;
		this.lstCodes.TabIndex = 2;
		this.lstCodes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.lstShops.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstShops.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstShops.BackColor = System.Drawing.Color.Transparent;
		this.lstShops.disableWhenChecked = false;
		this.lstShops.HeadingLabelName = "lblShops";
		this.lstShops.HeadingText = "Shops";
		Candela.uiListControl obj5 = this.lstShops;
		location = new System.Drawing.Point(762, 7);
		obj5.Location = location;
		this.lstShops.Name = "lstShops";
		this.lstShops.OnlyActiveShops = true;
		this.lstShops.ShopOwnerID = null;
		this.lstShops.ShowAddNewButton = false;
		this.lstShops.ShowFilterButton = true;
		this.lstShops.ShowInverse = true;
		this.lstShops.ShowMagnifierButton = true;
		this.lstShops.ShowNoCheck = false;
		this.lstShops.ShowResetAllButton = true;
		this.lstShops.ShowSelectall = true;
		Candela.uiListControl obj6 = this.lstShops;
		size = new System.Drawing.Size(214, 259);
		obj6.Size = size;
		this.lstShops.TabIndex = 6;
		this.lstShops.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ShopSearchHelp;
		this.lstCombinitions.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstCombinitions.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstCombinitions.BackColor = System.Drawing.Color.Transparent;
		this.lstCombinitions.disableWhenChecked = false;
		this.lstCombinitions.HeadingLabelName = "lblCombinations";
		this.lstCombinitions.HeadingText = "Combinations";
		Candela.uiListControl obj7 = this.lstCombinitions;
		location = new System.Drawing.Point(563, 7);
		obj7.Location = location;
		this.lstCombinitions.Name = "lstCombinitions";
		this.lstCombinitions.OnlyActiveShops = false;
		this.lstCombinitions.ShopOwnerID = null;
		this.lstCombinitions.ShowAddNewButton = false;
		this.lstCombinitions.ShowFilterButton = true;
		this.lstCombinitions.ShowInverse = true;
		this.lstCombinitions.ShowMagnifierButton = false;
		this.lstCombinitions.ShowNoCheck = false;
		this.lstCombinitions.ShowResetAllButton = false;
		this.lstCombinitions.ShowSelectall = true;
		Candela.uiListControl obj8 = this.lstCombinitions;
		size = new System.Drawing.Size(193, 259);
		obj8.Size = size;
		this.lstCombinitions.TabIndex = 5;
		this.lstCombinitions.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = false;
		this.UiCtrlProductCode1.BarcodeType = "";
		this.UiCtrlProductCode1.batchNo = "";
		this.UiCtrlProductCode1.ClearAfterSelection = true;
		this.UiCtrlProductCode1.CombinitionCode = "";
		this.UiCtrlProductCode1.CombinitionID = 0;
		this.UiCtrlProductCode1.CombinitionName = "";
		this.UiCtrlProductCode1.CompleteLengthWhenEmpty = true;
		this.UiCtrlProductCode1.ConFactor = 1.0;
		this.UiCtrlProductCode1.CostPrice = 0.0;
		this.UiCtrlProductCode1.CustomerBarCodeEnabled = false;
		this.UiCtrlProductCode1.EditMask = "";
		this.UiCtrlProductCode1.EnableMissedSale = false;
		this.UiCtrlProductCode1.EnableProductCodeSecurity = false;
		this.UiCtrlProductCode1.FilterByLineItemCombo = null;
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = true;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(7, 13);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(201, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 0;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.lstSizes.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstSizes.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstSizes.BackColor = System.Drawing.Color.Transparent;
		this.lstSizes.disableWhenChecked = false;
		this.lstSizes.HeadingLabelName = "lblSizes";
		this.lstSizes.HeadingText = "Sizes";
		Candela.uiListControl obj9 = this.lstSizes;
		location = new System.Drawing.Point(343, 53);
		obj9.Location = location;
		this.lstSizes.Name = "lstSizes";
		this.lstSizes.OnlyActiveShops = false;
		this.lstSizes.ShopOwnerID = null;
		this.lstSizes.ShowAddNewButton = false;
		this.lstSizes.ShowFilterButton = true;
		this.lstSizes.ShowInverse = true;
		this.lstSizes.ShowMagnifierButton = false;
		this.lstSizes.ShowNoCheck = false;
		this.lstSizes.ShowResetAllButton = false;
		this.lstSizes.ShowSelectall = true;
		Candela.uiListControl obj10 = this.lstSizes;
		size = new System.Drawing.Size(205, 177);
		obj10.Size = size;
		this.lstSizes.TabIndex = 4;
		this.lstSizes.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabBlockProducts);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmBlockProducts";
		this.ShowInTaskbar = false;
		this.Text = "Block Products";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabBlockProducts.ResumeLayout(false);
		this.TabPgBlockProducts.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.grpProductCode.ResumeLayout(false);
		this.TabResults.ResumeLayout(false);
		this.TabPgProductWise.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdProductWise).EndInit();
		this.TabPgShopwise.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdShopWise).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdProductWise.TotalRow = InheritableBoolean.False;
			grdShopWise.TotalRow = InheritableBoolean.False;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdProductWise.Name, TextCompare: false) == 0)
			{
				grdProductWise.AllowEdit = InheritableBoolean.False;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdProductWise", grdProductWise);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, grdShopWise.Name, TextCompare: false) == 0)
			{
				grdShopWise.AllowEdit = InheritableBoolean.False;
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdShopWise", grdShopWise);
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
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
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
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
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
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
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
			btnDelete.Enabled = false;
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
		try
		{
			lstShops.ConfigureControl();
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

	public bool FillModels()
	{
		try
		{
			mobjModel = new BlockProducts();
			mobjModel.ItemIds = new List<ProductItem>();
			mobjModel.strCombinations = lstCombinitions.SelectedIDs;
			mobjModel.strLineItems = lstLineItems.SelectedIDs;
			mobjModel.strProducts = lstCodes.SelectedIDs;
			mobjModel.strShops = lstShops.SelectedIDs;
			mobjModel.CommasSeparatedShops = lstShops.SelectedIDs;
			mobjModel.strSizes = lstSizes.SelectedIDs;
			mobjModel.IsBlocked = chkBlock.Checked;
			mobjModel.Shops = new List<Shop>();
			string[] array = lstShops.SelectedIDs.Split(',');
			foreach (string value in array)
			{
				Shop shop = new Shop();
				shop.ShopID = Conversions.ToInteger(value);
				mobjModel.Shops.Add(shop);
			}
			mobjModel.ActivityLog.ShopID = -1;
			mobjModel.ActivityLog.ScreenTitle = TabPgBlockProducts.Text;
			mobjModel.ActivityLog.LogGroup = "Inventory Mgmt";
			mobjModel.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			return true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void GetAllRecords(string Condition = "")
	{
		try
		{
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				lstSizes.SelectAll();
				lstCombinitions.SelectAll();
			}
			string empty = string.Empty;
			if (TabResults.SelectedTab == TabPgProductWise)
			{
				if (lstCodes.ListItem.SelectedItems.Count > 0)
				{
					if (lstSizes.SelectedIDs.Length == 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSizeReqValidation"));
						lstSizes.ListItem.Focus();
						return;
					}
					empty = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("product_code_only").ToUpper(), "FALSE", TextCompare: false) != 0) ? " SELECT tblDefProducts.item_name  as [Product Name], tblDefProducts.Product_number as [Product No.], tblDefSizes.field_code AS [Size] , isnull(tblDefCombinitions.field_code,'') AS Colour, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS Shop" : "SELECT tblDefProducts.item_name  as [Product Name], case when tbldeflineitems.isassortmentenabled=1 then dbo.tblDefProducts.Product_number + '-' + dbo.tblDefSizes.field_code + '-' + dbo.tblDefCombinitions.field_code else tblDefProducts.Product_number end as [Product No.], tblDefSizes.field_code AS [Size] , isnull(tblDefCombinitions.field_code,'') AS Colour, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS Shop");
					empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(empty + " FROM         tblProductsBlocked INNER JOIN ", " tblProductItem ON tblProductsBlocked.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN "), " tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN "), " tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN "), " tblDefShops ON tblProductsBlocked.Shop_ID = tblDefShops.shop_id LEFT OUTER JOIN "), " tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id inner join tbldeflineitems on tbldeflineitems.line_item_id=tbldefproducts.line_item_id"), " WHERE tblProductItem.Product_ID IN ("), lstCodes.SelectedIDs), ")"), " AND tblProductItem.Size_ID IN ("), lstSizes.SelectedIDs), ")"), Interaction.IIf(lstCombinitions.SelectedIDs.Length == 0, "", " AND tblDefCombinitions.Combinition_ID IN (" + lstCombinitions.SelectedIDs + ")")), " ORDER BY tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order, tblDefSizes.field_code,"), " tblDefCombinitions.sort_order , tblDefCombinitions.field_code"));
					grdProductWise.DataSource = new DALReports().GetDataTable(empty);
					grdProductWise.RetrieveStructure();
					ApplyGridSettings(grdProductWise.Name);
					UiCtrlGridBar1.MyGrid = grdProductWise;
				}
			}
			else if (lstShops.ListItem.SelectedItems.Count > 0)
			{
				empty = "SELECT '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name AS Shop, tblDefProducts.item_name AS [Product Name], tblDefProducts.Product_number as [Product No.], tblDefSizes.field_code  as [Size], isnull(tblDefCombinitions.field_code,'') AS Colour  FROM         tblProductsBlocked INNER JOIN tblProductItem ON tblProductsBlocked.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefProducts ON tblProductItem.Product_ID = tblDefProducts.product_id INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id INNER JOIN  tblDefShops ON tblProductsBlocked.Shop_ID = tblDefShops.shop_id LEFT OUTER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE tblProductsBlocked.Shop_ID IN (" + lstShops.SelectedIDs + ") ORDER BY tblDefShops.sort_order, '(' + tblDefShops.shop_code + ')   ' + tblDefShops.shop_name, tblDefProducts.sort_order, tblDefProducts.Product_number, tblDefSizes.sort_order , tblDefSizes.field_code, tblDefCombinitions.sort_order, tblDefCombinitions.field_code";
				grdShopWise.DataSource = new DALReports().GetDataTable(empty);
				grdShopWise.RetrieveStructure();
				ApplyGridSettings(grdShopWise.Name);
				UiCtrlGridBar1.MyGrid = grdShopWise;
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
			if (lstLineItems.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoLineItemsSelected"));
				lstLineItems.Focus();
				return false;
			}
			if (lstCodes.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoProductSelected"));
				lstCodes.ListItem.Focus();
				return false;
			}
			if (lstSizes.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoSizeSelected"));
				lstSizes.ListItem.Focus();
				return false;
			}
			if ((lstCodes.ListItem.SelectedItems.Count > 0 && lstCombinitions.ListItem.SelectedItems.Count == 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSelectProCombination"));
				lstCombinitions.ListItem.Focus();
				return false;
			}
			if (lstShops.ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelectionValidation"));
				lstShops.ListItem.Focus();
				return false;
			}
			if (Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				lstSizes.SelectAll();
				lstCombinitions.SelectAll();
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
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			if (TabResults.SelectedTab == TabPgProductWise)
			{
				UiCtrlGridBar1.MyGrid = grdProductWise;
			}
			else
			{
				UiCtrlGridBar1.MyGrid = grdShopWise;
			}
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
		bool result = default(bool);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes)
				{
					if (!FillModels())
					{
						result = false;
						return result;
					}
					if (new BlockProductsDAL().Add(mobjModel))
					{
						GetAllRecords();
						ReSetControls();
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"), TextCompare: false) != 0)
				{
					throw ex2;
				}
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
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

	private void frmBlockProducts_Activated(object sender, EventArgs e)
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

	private void frmSetProductStatus_Resize(object sender, EventArgs e)
	{
	}

	private void frmSetProductStatus_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			FillAllLists();
			GetAllRecords();
			ReSetControls();
			lstLineItems.DeSelect();
			lstLineItems.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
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
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) != 0)
			{
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmSetProductStatus_KeyDown(object sender, KeyEventArgs e)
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
							Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Block Products");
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

	private void lstLineItems_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			DataTable dataTable3 = null;
			string text = Conversions.ToString(Interaction.IIf(lstLineItems.SelectedIDs.Trim().Length > 0, lstLineItems.SelectedIDs, 0));
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
			dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy();
			dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()]).Copy();
			string expression = "'[' + [" + dataTable.Columns[6].ColumnName + "] + ']  ' +[" + dataTable.Columns[7].ColumnName + "]";
			dataTable.Columns.Add("Expression", typeof(string), expression);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable2.Rows.RemoveAt(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable3.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable3.Rows.RemoveAt(0);
			}
			lstCodes.ListItem.DisplayMember = dataTable.Columns["Expression"].ColumnName;
			lstCodes.ListItem.ValueMember = dataTable.Columns[2].ColumnName;
			lstSizes.ListItem.DisplayMember = dataTable2.Columns[3].ColumnName;
			lstSizes.ListItem.ValueMember = dataTable2.Columns[0].ColumnName;
			lstCombinitions.ListItem.DisplayMember = dataTable3.Columns[2].ColumnName;
			lstCombinitions.ListItem.ValueMember = dataTable3.Columns[0].ColumnName;
			lstCodes.ListItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[line item id] in (" + text + ")");
			lstSizes.ListItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, "[line item id] in (" + text + ")");
			lstCombinitions.ListItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable3, "[line item id] in (" + text + ")");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TabResults_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				GetAllRecords();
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

	private void btnRefresh_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				GetAllRecords();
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

	private void UiCtrlProductCode1_GetProduct(uiCtrlProductCode sender)
	{
		try
		{
			lstCodes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCodes.ListItem.SelectedValue = sender.ProductID;
			lstCodes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			lstSizes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstSizes.ListItem.SelectedValue = sender.SizeID;
			lstSizes.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
			lstCombinitions.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.One;
			lstCombinitions.ListItem.SelectedValue = sender.CombinitionID;
			lstCombinitions.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstCodes_Magnifire(object sender, EventArgs e)
	{
		try
		{
			if (lstLineItems.ListItem.SelectedItems.Count > 0)
			{
				Cursor = Cursors.WaitCursor;
				frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(Conversions.ToString(lstLineItems.ListItem.SelectedValue));
				ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, Conversions.ToString(40));
				Cursor = Cursors.Arrow;
				if (frmAttributeSelectionHelp2.ShowDialog() == DialogResult.OK)
				{
					string strSql = " SELECT DISTINCT '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name as Expression, tblDefProducts.product_id as [Product ID]" + frmAttributeSelectionHelp2.WhereClause + " ORDER BY '('+tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name";
					lstCodes.ListItem.DisplayMember = "";
					lstCodes.ListItem.ValueMember = "";
					lstCodes.ListItem.DataSource = null;
					DataTable dataTable = new DALReports().GetDataTable(strSql);
					lstCodes.ListItem.DisplayMember = "Expression";
					lstCodes.ListItem.ValueMember = "product id";
					lstCodes.ListItem.DataSource = dataTable;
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

	private void lstCodes_OnRefresh(object sender, EventArgs e)
	{
		try
		{
			DataTable dataTable = null;
			string text = Conversions.ToString(Interaction.IIf(lstLineItems.SelectedIDs.Trim().Length > 0, lstLineItems.SelectedIDs, 0));
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
			string expression = "'[' + [" + dataTable.Columns[6].ColumnName + "] + ']  ' +[" + dataTable.Columns[7].ColumnName + "]";
			dataTable.Columns.Add("Expression", typeof(string), expression);
			lstCodes.ListItem.DisplayMember = dataTable.Columns["Expression"].ColumnName;
			lstCodes.ListItem.ValueMember = dataTable.Columns[2].ColumnName;
			lstCodes.ListItem.DataSource = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[line item id] in (" + text + ")");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmBlockProducts_FormClosing(object sender, FormClosingEventArgs e)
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

	private void FillAllLists()
	{
		try
		{
			DataTable dataTable = null;
			DataTable dataTable2 = null;
			DataTable dataTable3 = null;
			DataTable dataTable4 = null;
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetProductList.ToString()]).Copy();
			dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy();
			dataTable4 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()]).Copy();
			string expression = "'[' + [" + dataTable.Columns[6].ColumnName + "] + ']  ' +[" + dataTable.Columns[7].ColumnName + "]";
			dataTable.Columns.Add("Expression", typeof(string), expression);
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable2.Rows[0]["Line Item Name"], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable2.Rows.RemoveAt(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable3.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable3.Rows.RemoveAt(0);
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(dataTable4.Rows[0][2], ModUtlVariables.gstrComboZeroIndexString, TextCompare: false))
			{
				dataTable4.Rows.RemoveAt(0);
			}
			lstCodes.ListItem.DisplayMember = dataTable.Columns["Expression"].ColumnName;
			lstCodes.ListItem.ValueMember = dataTable.Columns[2].ColumnName;
			lstLineItems.ListItem.DisplayMember = dataTable2.Columns["Line Item Name"].ColumnName;
			lstLineItems.ListItem.ValueMember = dataTable2.Columns["Line Item ID"].ColumnName;
			lstSizes.ListItem.DisplayMember = dataTable3.Columns[3].ColumnName;
			lstSizes.ListItem.ValueMember = dataTable3.Columns[0].ColumnName;
			lstCombinitions.ListItem.DisplayMember = dataTable4.Columns[2].ColumnName;
			lstCombinitions.ListItem.ValueMember = dataTable4.Columns[0].ColumnName;
			lstCodes.ListItem.DataSource = dataTable;
			lstLineItems.ListItem.DataSource = dataTable2;
			lstSizes.ListItem.DataSource = dataTable3;
			lstCombinitions.ListItem.DataSource = dataTable4;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstLineItems_SelectedIndexChanged(object sender, IndexEventArgs e)
	{
	}
}
