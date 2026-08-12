using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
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
public class frmProductsShifting : Form, IGeneral
{
	[CompilerGenerated]
	internal class _Closure_0024__34
	{
		public DataRow _0024VB_0024Local_sourceRow;

		[DebuggerNonUserCode]
		public _Closure_0024__34(_Closure_0024__34 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_sourceRow = other._0024VB_0024Local_sourceRow;
			}
		}

		[DebuggerNonUserCode]
		public _Closure_0024__34()
		{
		}
	}

	[CompilerGenerated]
	internal class _Closure_0024__35
	{
		public DataRow _0024VB_0024Local_sourceRow;

		[DebuggerNonUserCode]
		public _Closure_0024__35(_Closure_0024__35 other)
		{
			if (other != null)
			{
				_0024VB_0024Local_sourceRow = other._0024VB_0024Local_sourceRow;
			}
		}

		[DebuggerNonUserCode]
		public _Closure_0024__35()
		{
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCutPieceDiscount")]
	private TabControl _TabCutPieceDiscount;

	[AccessedThroughProperty("TabPgCutPieceDiscount")]
	private TabPage _TabPgCutPieceDiscount;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("lstTargetProduct")]
	private uiListControl _lstTargetProduct;

	[AccessedThroughProperty("lstProducts")]
	private uiListControl _lstProducts;

	[AccessedThroughProperty("btnSwitchProducts")]
	private Button _btnSwitchProducts;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ddlTargetLineItem")]
	private ComboBox _ddlTargetLineItem;

	[AccessedThroughProperty("lblLineItem")]
	private Label _lblLineItem;

	[AccessedThroughProperty("ddlSourceLineItem")]
	private ComboBox _ddlSourceLineItem;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("lblProduct")]
	private Label _lblProduct;

	[AccessedThroughProperty("UiCtrlProductCode1")]
	private uiCtrlProductCode _UiCtrlProductCode1;

	[AccessedThroughProperty("chkAttribute")]
	private CheckBox _chkAttribute;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("TabDefineSizesColors")]
	private TabPage _TabDefineSizesColors;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("ddlTargetLineItem1")]
	private ComboBox _ddlTargetLineItem1;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("ddlSourceLineItem1")]
	private ComboBox _ddlSourceLineItem1;

	[AccessedThroughProperty("btnSwitchSizeColor")]
	private Button _btnSwitchSizeColor;

	private NameValueCollection mobjControlList;

	private StringBuilder strQry;

	private int intPkId;

	internal virtual TabControl TabCutPieceDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabCutPieceDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabCutPieceDiscount = value;
		}
	}

	internal virtual TabPage TabPgCutPieceDiscount
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgCutPieceDiscount;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgCutPieceDiscount = value;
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

	internal virtual uiListControl lstTargetProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstTargetProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.OnRefreshEventHandler obj = lstTargetProduct_OnRefresh;
			uiListControl.MagnifireEventHandler obj2 = lstTargetProduct_Magnifire;
			if (_lstTargetProduct != null)
			{
				_lstTargetProduct.OnRefresh -= obj;
				_lstTargetProduct.Magnifire -= obj2;
			}
			_lstTargetProduct = value;
			if (_lstTargetProduct != null)
			{
				_lstTargetProduct.OnRefresh += obj;
				_lstTargetProduct.Magnifire += obj2;
			}
		}
	}

	internal virtual uiListControl lstProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			uiListControl.OnRefreshEventHandler obj = lstProducts_OnRefresh;
			uiListControl.MagnifireEventHandler obj2 = lstProducts_Magnifire;
			if (_lstProducts != null)
			{
				_lstProducts.OnRefresh -= obj;
				_lstProducts.Magnifire -= obj2;
			}
			_lstProducts = value;
			if (_lstProducts != null)
			{
				_lstProducts.OnRefresh += obj;
				_lstProducts.Magnifire += obj2;
			}
		}
	}

	internal virtual Button btnSwitchProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSwitchProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSwitchProducts_Click;
			if (_btnSwitchProducts != null)
			{
				_btnSwitchProducts.Click -= value2;
			}
			_btnSwitchProducts = value;
			if (_btnSwitchProducts != null)
			{
				_btnSwitchProducts.Click += value2;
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

	internal virtual ComboBox ddlTargetLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlTargetLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlSourceLineItem_SelectedIndexChanged;
			if (_ddlTargetLineItem != null)
			{
				_ddlTargetLineItem.SelectedIndexChanged -= value2;
			}
			_ddlTargetLineItem = value;
			if (_ddlTargetLineItem != null)
			{
				_ddlTargetLineItem.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblLineItem = value;
		}
	}

	internal virtual ComboBox ddlSourceLineItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSourceLineItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlSourceLineItem_SelectedIndexChanged;
			if (_ddlSourceLineItem != null)
			{
				_ddlSourceLineItem.SelectedIndexChanged -= value2;
			}
			_ddlSourceLineItem = value;
			if (_ddlSourceLineItem != null)
			{
				_ddlSourceLineItem.SelectedIndexChanged += value2;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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

	internal virtual Label lblProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblProduct = value;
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

	internal virtual CheckBox chkAttribute
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkAttribute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkAttribute_CheckedChanged;
			if (_chkAttribute != null)
			{
				_chkAttribute.CheckedChanged -= value2;
			}
			_chkAttribute = value;
			if (_chkAttribute != null)
			{
				_chkAttribute.CheckedChanged += value2;
			}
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

	internal virtual TabPage TabDefineSizesColors
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabDefineSizesColors;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabDefineSizesColors = value;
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

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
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

	internal virtual ComboBox ddlTargetLineItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlTargetLineItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlSourceLineItem1_SelectedIndexChanged;
			if (_ddlTargetLineItem1 != null)
			{
				_ddlTargetLineItem1.SelectedIndexChanged -= value2;
			}
			_ddlTargetLineItem1 = value;
			if (_ddlTargetLineItem1 != null)
			{
				_ddlTargetLineItem1.SelectedIndexChanged += value2;
			}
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

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual ComboBox ddlSourceLineItem1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlSourceLineItem1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlSourceLineItem1_SelectedIndexChanged;
			if (_ddlSourceLineItem1 != null)
			{
				_ddlSourceLineItem1.SelectedIndexChanged -= value2;
			}
			_ddlSourceLineItem1 = value;
			if (_ddlSourceLineItem1 != null)
			{
				_ddlSourceLineItem1.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Button btnSwitchSizeColor
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSwitchSizeColor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSwitchSizeColor_Click;
			if (_btnSwitchSizeColor != null)
			{
				_btnSwitchSizeColor.Click -= value2;
			}
			_btnSwitchSizeColor = value;
			if (_btnSwitchSizeColor != null)
			{
				_btnSwitchSizeColor.Click += value2;
			}
		}
	}

	public frmProductsShifting()
	{
		base.FormClosed += frmProductsShifting_FormClosed;
		base.KeyDown += frmProductsShifting_KeyDown;
		base.Load += frmProductsShifting_Load;
		__ENCAddToList(this);
		intPkId = 0;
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
		this.TabCutPieceDiscount = new System.Windows.Forms.TabControl();
		this.TabPgCutPieceDiscount = new System.Windows.Forms.TabPage();
		this.chkAttribute = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Label1 = new System.Windows.Forms.Label();
		this.ddlTargetLineItem = new System.Windows.Forms.ComboBox();
		this.lstTargetProduct = new Candela.uiListControl();
		this.btnSwitchProducts = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.lblProduct = new System.Windows.Forms.Label();
		this.UiCtrlProductCode1 = new Candela.uiCtrlProductCode();
		this.ddlSourceLineItem = new System.Windows.Forms.ComboBox();
		this.lblLineItem = new System.Windows.Forms.Label();
		this.lstProducts = new Candela.uiListControl();
		this.TabDefineSizesColors = new System.Windows.Forms.TabPage();
		this.btnSwitchSizeColor = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.Label2 = new System.Windows.Forms.Label();
		this.ddlTargetLineItem1 = new System.Windows.Forms.ComboBox();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.Label4 = new System.Windows.Forms.Label();
		this.ddlSourceLineItem1 = new System.Windows.Forms.ComboBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.TabCutPieceDiscount.SuspendLayout();
		this.TabPgCutPieceDiscount.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.TabDefineSizesColors.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.GroupBox4.SuspendLayout();
		this.Panel5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.TabCutPieceDiscount.Controls.Add(this.TabPgCutPieceDiscount);
		this.TabCutPieceDiscount.Controls.Add(this.TabDefineSizesColors);
		this.TabCutPieceDiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tabCutPieceDiscount = this.TabCutPieceDiscount;
		System.Drawing.Point location = new System.Drawing.Point(3, 3);
		tabCutPieceDiscount.Location = location;
		System.Windows.Forms.TabControl tabCutPieceDiscount2 = this.TabCutPieceDiscount;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCutPieceDiscount2.Margin = margin;
		this.TabCutPieceDiscount.Name = "TabCutPieceDiscount";
		System.Windows.Forms.TabControl tabCutPieceDiscount3 = this.TabCutPieceDiscount;
		location = new System.Drawing.Point(0, 0);
		tabCutPieceDiscount3.Padding = location;
		this.TabCutPieceDiscount.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCutPieceDiscount4 = this.TabCutPieceDiscount;
		System.Drawing.Size size = new System.Drawing.Size(1022, 554);
		tabCutPieceDiscount4.Size = size;
		this.TabCutPieceDiscount.TabIndex = 0;
		this.TabPgCutPieceDiscount.Controls.Add(this.chkAttribute);
		this.TabPgCutPieceDiscount.Controls.Add(this.GroupBox1);
		this.TabPgCutPieceDiscount.Controls.Add(this.btnSwitchProducts);
		this.TabPgCutPieceDiscount.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgCutPieceDiscount = this.TabPgCutPieceDiscount;
		location = new System.Drawing.Point(4, 22);
		tabPgCutPieceDiscount.Location = location;
		System.Windows.Forms.TabPage tabPgCutPieceDiscount2 = this.TabPgCutPieceDiscount;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCutPieceDiscount2.Margin = margin;
		this.TabPgCutPieceDiscount.Name = "TabPgCutPieceDiscount";
		System.Windows.Forms.TabPage tabPgCutPieceDiscount3 = this.TabPgCutPieceDiscount;
		size = new System.Drawing.Size(1014, 528);
		tabPgCutPieceDiscount3.Size = size;
		this.TabPgCutPieceDiscount.TabIndex = 0;
		this.TabPgCutPieceDiscount.Text = "Products Shifting";
		this.TabPgCutPieceDiscount.UseVisualStyleBackColor = true;
		this.chkAttribute.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkAttribute;
		location = new System.Drawing.Point(414, 270);
		checkBox.Location = location;
		this.chkAttribute.Name = "chkAttribute";
		System.Windows.Forms.CheckBox checkBox2 = this.chkAttribute;
		size = new System.Drawing.Size(206, 17);
		checkBox2.Size = size;
		this.chkAttribute.TabIndex = 3;
		this.chkAttribute.Text = "Switch Products With Attributes";
		this.chkAttribute.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Panel2);
		this.GroupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(611, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(384, 518);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 2;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Target";
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.Label1);
		this.Panel2.Controls.Add(this.ddlTargetLineItem);
		this.Panel2.Controls.Add(this.lstTargetProduct);
		this.Panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(8, 22);
		panel.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel2 = this.Panel2;
		size = new System.Drawing.Size(370, 492);
		panel2.Size = size;
		this.Panel2.TabIndex = 0;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(9, 19);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(74, 15);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Line Item";
		this.ddlTargetLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlTargetLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlTargetLineItem;
		location = new System.Drawing.Point(85, 13);
		comboBox.Location = location;
		this.ddlTargetLineItem.Name = "ddlTargetLineItem";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlTargetLineItem;
		size = new System.Drawing.Size(239, 21);
		comboBox2.Size = size;
		this.ddlTargetLineItem.TabIndex = 1;
		this.lstTargetProduct.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstTargetProduct.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstTargetProduct.BackColor = System.Drawing.Color.Transparent;
		this.lstTargetProduct.disableWhenChecked = false;
		this.lstTargetProduct.FBREnabled = false;
		this.lstTargetProduct.HeadingLabelName = null;
		this.lstTargetProduct.HeadingText = "Product No";
		Candela.uiListControl obj = this.lstTargetProduct;
		location = new System.Drawing.Point(7, 46);
		obj.Location = location;
		this.lstTargetProduct.Name = "lstTargetProduct";
		this.lstTargetProduct.OnlyActiveShops = false;
		this.lstTargetProduct.OnlyReplicatedShops = false;
		this.lstTargetProduct.ShopOwnerID = null;
		this.lstTargetProduct.ShowAddNewButton = false;
		this.lstTargetProduct.ShowFilterButton = true;
		this.lstTargetProduct.ShowInverse = true;
		this.lstTargetProduct.ShowMagnifierButton = true;
		this.lstTargetProduct.ShowNoCheck = false;
		this.lstTargetProduct.ShowResetAllButton = true;
		this.lstTargetProduct.ShowSelectall = true;
		Candela.uiListControl obj2 = this.lstTargetProduct;
		size = new System.Drawing.Size(348, 440);
		obj2.Size = size;
		this.lstTargetProduct.TabIndex = 2;
		this.lstTargetProduct.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.btnSwitchProducts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnSwitchProducts;
		location = new System.Drawing.Point(433, 297);
		button.Location = location;
		this.btnSwitchProducts.Name = "btnSwitchProducts";
		System.Windows.Forms.Button button2 = this.btnSwitchProducts;
		size = new System.Drawing.Size(148, 30);
		button2.Size = size;
		this.btnSwitchProducts.TabIndex = 1;
		this.btnSwitchProducts.Tag = "HideText";
		this.btnSwitchProducts.Text = "Switch Products >>>";
		this.btnSwitchProducts.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.Panel1);
		this.GroupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(13, 3);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(382, 517);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 0;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Source";
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.lblProduct);
		this.Panel1.Controls.Add(this.UiCtrlProductCode1);
		this.Panel1.Controls.Add(this.lblLineItem);
		this.Panel1.Controls.Add(this.ddlSourceLineItem);
		this.Panel1.Controls.Add(this.lstProducts);
		this.Panel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel3 = this.Panel1;
		location = new System.Drawing.Point(6, 21);
		panel3.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel4 = this.Panel1;
		size = new System.Drawing.Size(370, 491);
		panel4.Size = size;
		this.Panel1.TabIndex = 0;
		this.lblProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblProduct;
		location = new System.Drawing.Point(7, 47);
		label3.Location = location;
		this.lblProduct.Name = "lblProduct";
		System.Windows.Forms.Label label4 = this.lblProduct;
		size = new System.Drawing.Size(93, 15);
		label4.Size = size;
		this.lblProduct.TabIndex = 4;
		this.lblProduct.Text = "Product Code";
		this.UiCtrlProductCode1.AllowHold = false;
		this.UiCtrlProductCode1.AllowiWeightBarCodeScanning = false;
		this.UiCtrlProductCode1.ApplyLineItemFilter = true;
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
		this.UiCtrlProductCode1.FilterByLineItemCombo = this.ddlSourceLineItem;
		this.UiCtrlProductCode1.HSCode = "";
		this.UiCtrlProductCode1.IsLoyaltyClubItem = false;
		this.UiCtrlProductCode1.IsNestedBarcode = false;
		this.UiCtrlProductCode1.IsNewRecord = false;
		this.UiCtrlProductCode1.IsOneLoadLineItem = false;
		this.UiCtrlProductCode1.IsWeightedBarcode = false;
		this.UiCtrlProductCode1.KeepFocus = false;
		this.UiCtrlProductCode1.LastKeyPressed = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.LastSelectedLineItem = null;
		this.UiCtrlProductCode1.LineItemID = 0;
		this.UiCtrlProductCode1.LineItemName = "";
		Candela.uiCtrlProductCode uiCtrlProductCode2 = this.UiCtrlProductCode1;
		location = new System.Drawing.Point(104, 44);
		uiCtrlProductCode2.Location = location;
		this.UiCtrlProductCode1.Name = "UiCtrlProductCode1";
		this.UiCtrlProductCode1.NestedBarcodeID = 0L;
		this.UiCtrlProductCode1.NestedBarcodePackQty = 0.0;
		this.UiCtrlProductCode1.NewMode = false;
		this.UiCtrlProductCode1.NotForDiscount = false;
		this.UiCtrlProductCode1.Price = 0.0;
		this.UiCtrlProductCode1.ProdControl = null;
		this.UiCtrlProductCode1.ProductCode = "";
		this.UiCtrlProductCode1.ProductCombinitionID = 0;
		this.UiCtrlProductCode1.ProductHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAllLineItems = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductHelpKeyWithAttributes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.ProductID = 0;
		this.UiCtrlProductCode1.ProductItemID = 0;
		this.UiCtrlProductCode1.ProductTemplateKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.Remarks = "";
		this.UiCtrlProductCode1.RFIDProduct = false;
		this.UiCtrlProductCode1.RFIDScanned = true;
		this.UiCtrlProductCode1.RFIDWhere = false;
		this.UiCtrlProductCode1.RRP = 0.0;
		this.UiCtrlProductCode1.ScanningMode = Candela.uiCtrlProductCode.BarCodeStyles.StandardBarCode;
		this.UiCtrlProductCode1.SessionQty = 0.0;
		Candela.uiCtrlProductCode uiCtrlProductCode3 = this.UiCtrlProductCode1;
		size = new System.Drawing.Size(196, 20);
		uiCtrlProductCode3.Size = size;
		this.UiCtrlProductCode1.SizeCode = "";
		this.UiCtrlProductCode1.SizeID = 0;
		this.UiCtrlProductCode1.SizeName = "";
		this.UiCtrlProductCode1.SKUHelpKey = System.Windows.Forms.Keys.F1;
		this.UiCtrlProductCode1.SKUHelpKeyWithNestedBarcodes = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUHelpKeyWithPackQty = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKey = System.Windows.Forms.Keys.None;
		this.UiCtrlProductCode1.SKUShopWiseHelpKeyWithQty = System.Windows.Forms.Keys.F6;
		this.UiCtrlProductCode1.Stock = 0.0;
		this.UiCtrlProductCode1.SupplierID = "";
		this.UiCtrlProductCode1.TabIndex = 2;
		this.UiCtrlProductCode1.Tag = "";
		this.UiCtrlProductCode1.Tax_at_Retail_Price = false;
		this.UiCtrlProductCode1.Unit = "";
		this.UiCtrlProductCode1.UsingForSessions = false;
		this.UiCtrlProductCode1.VAT = 0.0;
		this.UiCtrlProductCode1.VatType = "";
		this.UiCtrlProductCode1.VatValue = 0.0;
		this.UiCtrlProductCode1.WhichKeyPressed = System.Windows.Forms.Keys.None;
		this.ddlSourceLineItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlSourceLineItem.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlSourceLineItem;
		location = new System.Drawing.Point(104, 15);
		comboBox3.Location = location;
		this.ddlSourceLineItem.Name = "ddlSourceLineItem";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlSourceLineItem;
		size = new System.Drawing.Size(196, 21);
		comboBox4.Size = size;
		this.ddlSourceLineItem.TabIndex = 1;
		this.lblLineItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.lblLineItem;
		location = new System.Drawing.Point(7, 18);
		label5.Location = location;
		this.lblLineItem.Name = "lblLineItem";
		System.Windows.Forms.Label label6 = this.lblLineItem;
		size = new System.Drawing.Size(93, 15);
		label6.Size = size;
		this.lblLineItem.TabIndex = 0;
		this.lblLineItem.Text = "Line Item";
		this.lstProducts.AddWhichConfiguration = global::Utility.Utility.EnumProjectForms.ForAllForms;
		this.lstProducts.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
		this.lstProducts.BackColor = System.Drawing.Color.Transparent;
		this.lstProducts.disableWhenChecked = false;
		this.lstProducts.FBREnabled = false;
		this.lstProducts.HeadingLabelName = null;
		this.lstProducts.HeadingText = "Product No";
		Candela.uiListControl obj3 = this.lstProducts;
		location = new System.Drawing.Point(7, 70);
		obj3.Location = location;
		this.lstProducts.Name = "lstProducts";
		this.lstProducts.OnlyActiveShops = false;
		this.lstProducts.OnlyReplicatedShops = false;
		this.lstProducts.ShopOwnerID = null;
		this.lstProducts.ShowAddNewButton = false;
		this.lstProducts.ShowFilterButton = true;
		this.lstProducts.ShowInverse = true;
		this.lstProducts.ShowMagnifierButton = true;
		this.lstProducts.ShowNoCheck = false;
		this.lstProducts.ShowResetAllButton = true;
		this.lstProducts.ShowSelectall = true;
		Candela.uiListControl obj4 = this.lstProducts;
		size = new System.Drawing.Size(358, 414);
		obj4.Size = size;
		this.lstProducts.TabIndex = 3;
		this.lstProducts.WhichHelp = Candela.uiListControl.enumWhichHelpForm._ProductSearchHelp;
		this.TabDefineSizesColors.Controls.Add(this.btnSwitchSizeColor);
		this.TabDefineSizesColors.Controls.Add(this.GroupBox3);
		this.TabDefineSizesColors.Controls.Add(this.GroupBox4);
		System.Windows.Forms.TabPage tabDefineSizesColors = this.TabDefineSizesColors;
		location = new System.Drawing.Point(4, 22);
		tabDefineSizesColors.Location = location;
		this.TabDefineSizesColors.Name = "TabDefineSizesColors";
		System.Windows.Forms.TabPage tabDefineSizesColors2 = this.TabDefineSizesColors;
		size = new System.Drawing.Size(1014, 528);
		tabDefineSizesColors2.Size = size;
		this.TabDefineSizesColors.TabIndex = 1;
		this.TabDefineSizesColors.Text = "Define Sizes & Colors";
		this.TabDefineSizesColors.UseVisualStyleBackColor = true;
		this.btnSwitchSizeColor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnSwitchSizeColor;
		location = new System.Drawing.Point(419, 143);
		button3.Location = location;
		this.btnSwitchSizeColor.Name = "btnSwitchSizeColor";
		System.Windows.Forms.Button button4 = this.btnSwitchSizeColor;
		size = new System.Drawing.Size(177, 30);
		button4.Size = size;
		this.btnSwitchSizeColor.TabIndex = 5;
		this.btnSwitchSizeColor.Tag = "HideText";
		this.btnSwitchSizeColor.Text = "Define Sizes/Colors";
		this.btnSwitchSizeColor.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.Panel4);
		this.GroupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(614, 5);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(384, 274);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 4;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Target";
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this.Label2);
		this.Panel4.Controls.Add(this.ddlTargetLineItem1);
		this.Panel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel5 = this.Panel4;
		location = new System.Drawing.Point(8, 22);
		panel5.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel6 = this.Panel4;
		size = new System.Drawing.Size(370, 59);
		panel6.Size = size;
		this.Panel4.TabIndex = 0;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label2;
		location = new System.Drawing.Point(9, 19);
		label7.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label8 = this.Label2;
		size = new System.Drawing.Size(74, 15);
		label8.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Line Item";
		this.ddlTargetLineItem1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlTargetLineItem1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox5 = this.ddlTargetLineItem1;
		location = new System.Drawing.Point(85, 13);
		comboBox5.Location = location;
		this.ddlTargetLineItem1.Name = "ddlTargetLineItem1";
		System.Windows.Forms.ComboBox comboBox6 = this.ddlTargetLineItem1;
		size = new System.Drawing.Size(239, 21);
		comboBox6.Size = size;
		this.ddlTargetLineItem1.TabIndex = 1;
		this.GroupBox4.Controls.Add(this.Panel5);
		this.GroupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox4;
		location = new System.Drawing.Point(16, 5);
		groupBox7.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox4;
		size = new System.Drawing.Size(382, 274);
		groupBox8.Size = size;
		this.GroupBox4.TabIndex = 3;
		this.GroupBox4.TabStop = false;
		this.GroupBox4.Text = "Source";
		this.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel5.Controls.Add(this.Label4);
		this.Panel5.Controls.Add(this.ddlSourceLineItem1);
		this.Panel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel7 = this.Panel5;
		location = new System.Drawing.Point(6, 21);
		panel7.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel8 = this.Panel5;
		size = new System.Drawing.Size(370, 60);
		panel8.Size = size;
		this.Panel5.TabIndex = 0;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label4;
		location = new System.Drawing.Point(7, 18);
		label9.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label10 = this.Label4;
		size = new System.Drawing.Size(93, 15);
		label10.Size = size;
		this.Label4.TabIndex = 0;
		this.Label4.Text = "Line Item";
		this.ddlSourceLineItem1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlSourceLineItem1.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox7 = this.ddlSourceLineItem1;
		location = new System.Drawing.Point(104, 15);
		comboBox7.Location = location;
		this.ddlSourceLineItem1.Name = "ddlSourceLineItem1";
		System.Windows.Forms.ComboBox comboBox8 = this.ddlSourceLineItem1;
		size = new System.Drawing.Size(196, 21);
		comboBox8.Size = size;
		this.ddlSourceLineItem1.TabIndex = 1;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(0, 0);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(400, 376);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel9 = this.Panel3;
		location = new System.Drawing.Point(3, 557);
		panel9.Location = location;
		System.Windows.Forms.Panel panel10 = this.Panel3;
		margin = new System.Windows.Forms.Padding(0);
		panel10.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel11 = this.Panel3;
		size = new System.Drawing.Size(1022, 50);
		panel11.Size = size;
		this.Panel3.TabIndex = 13;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 0;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button7.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button9.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button10 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button11.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button12 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button13.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button14 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button17.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button18 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button19.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button20 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button21.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button22 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 609);
		this.ClientSize = size;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.TabCutPieceDiscount);
		this.KeyPreview = true;
		this.Name = "frmProductsShifting";
		this.Text = "Moving Products b/w lines items";
		this.TabCutPieceDiscount.ResumeLayout(false);
		this.TabPgCutPieceDiscount.ResumeLayout(false);
		this.TabPgCutPieceDiscount.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.TabDefineSizesColors.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.Panel4.ResumeLayout(false);
		this.GroupBox4.ResumeLayout(false);
		this.Panel5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel3.ResumeLayout(false);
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

	public void ApplyGridSettings(string Condition = "")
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
				btnFirst.Enabled = false;
				btnLast.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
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
		try
		{
			chkAttribute.Checked = true;
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Line Item ID"] = 0;
			dataRow["With Size color"] = 0;
			dataRow["Line Item Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[With Size color]<>2");
			ddlSourceLineItem.DisplayMember = "Line Item Name";
			ddlSourceLineItem.ValueMember = "Line Item ID";
			ddlSourceLineItem.DataSource = filterDataFromDataTable;
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[With Size color] = True OR [With Size color] IS NULL");
			ddlSourceLineItem1.DisplayMember = "Line Item Name";
			ddlSourceLineItem1.ValueMember = "Line Item ID";
			ddlSourceLineItem1.DataSource = filterDataFromDataTable2;
			DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[With Size color] = True OR [With Size color] IS NULL");
			ddlTargetLineItem1.DisplayMember = "Line Item Name";
			ddlTargetLineItem1.ValueMember = "Line Item ID";
			ddlTargetLineItem1.DataSource = filterDataFromDataTable3;
			ddlSourceLineItem.SelectedIndex = 0;
			ddlSourceLineItem1.SelectedIndex = 0;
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

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (ddlSourceLineItem.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceLineItms"));
				return false;
			}
			if (ddlTargetLineItem.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTargetLineItms"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlSourceLineItem.SelectedValue, ddlTargetLineItem.SelectedValue, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSameLineItms"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(lstProducts.SelectedIDs, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gmsgSelectForSwitch"));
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

	public bool IsValidateSizeColor()
	{
		try
		{
			if (ddlSourceLineItem1.SelectedIndex == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSourceLineItms"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlTargetLineItem1.SelectedValue, 0, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTargetLineItms"));
				return false;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(ddlSourceLineItem1.SelectedValue, ddlTargetLineItem1.SelectedValue, TextCompare: false))
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSameLineItms"));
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

	public bool ValidateProduct(string SELECTEDLINEITEMS, int SOURCE_LINEITEM, int TARGET_LINEITEM)
	{
		string empty = string.Empty;
		bool result = true;
		bool isFirstStep = true;
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Validating Sizes");
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("field_name", typeof(string));
			DataRow dataRow = dataTable.NewRow();
			dataRow["field_name"] = "Size";
			dataTable.Rows.InsertAt(dataRow, 0);
			empty = "select distinct(tbldefsizes.field_name) AS Sizes, tbldefsizes.field_code AS Size_Code, 'Size Name not found' AS Reason from tbldefsizes INNER JOIN tblproductitem on tbldefsizes.size_id = tblproductitem.Size_ID INNER join tbldefproducts on tbldefproducts.product_id = tblproductitem.Product_ID where tbldefproducts.product_id in ( " + SELECTEDLINEITEMS + ") and  tbldefproducts.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " except  select distinct(tbldefsizes.field_name) AS Sizes, tbldefsizes.field_code AS Size_Code, 'Size Name not found' AS Reason from tbldefsizes INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id = tbldefsizes.line_item_id where tblDefLineItems.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + "";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			ModUtlGlobalFunctions.EndProgressBar();
			if (dataTable.Rows.Count > 1)
			{
				result = false;
				DataTableToString(dataTable, isFirstStep);
				isFirstStep = false;
			}
			DataTable dataTable2 = new DataTable();
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.ShowProgressBar("Validating Colors");
			dataTable2.Columns.Add("field_name", typeof(string));
			dataRow = dataTable2.NewRow();
			dataRow["field_name"] = "Combinations";
			dataTable2.Rows.InsertAt(dataRow, 0);
			empty = "select distinct(tblDefCombinitions.field_name) AS Combinations, tblDefCombinitions.field_code AS Combination_Code, 'Combinition Name not found' AS Reason from tblDefCombinitions INNER JOIN tblproductitem on tblDefCombinitions.Combinition_id = tblproductitem.Combinition_ID INNER join tbldefproducts on tbldefproducts.product_id = tblproductitem.Product_ID where tbldefproducts.product_id in ( " + SELECTEDLINEITEMS + ") and  tbldefproducts.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " except  select distinct(tblDefCombinitions.field_name) AS Combinations, tblDefCombinitions.field_code AS Combination_Code, 'Combinition Name not found' AS Reason from tblDefCombinitions INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id = tblDefCombinitions.line_item_id where tblDefLineItems.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + "";
			sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable2);
			if (dataTable2.Rows.Count > 1)
			{
				result = false;
				DataTableToString(dataTable2, isFirstStep);
				isFirstStep = false;
			}
			ModUtlGlobalFunctions.EndProgressBar();
			if (chkAttribute.Checked)
			{
				ModUtlGlobalFunctions.ShowProgressBar("Validating Category");
				DataTable dataTable3 = new DataTable();
				dataTable3.Columns.Add("field_name", typeof(string));
				dataRow = dataTable3.NewRow();
				dataRow["field_name"] = "Category";
				dataTable3.Rows.InsertAt(dataRow, 0);
				empty = "select distinct(tblDefCategory.field_name) AS Category, tblDefCategory.field_code AS Category_Code, 'Category Name not found' AS Reason from tblDefCategory INNER join tbldefproducts on tbldefproducts.Category_id = tblDefCategory.Category_id where tbldefproducts.product_id in ( " + SELECTEDLINEITEMS + ") and  tbldefproducts.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " except  select distinct(tblDefCategory.field_name) AS Category, tblDefCategory.field_code AS Category_Code, 'Category Name not found' AS Reason from tblDefCategory INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id = tblDefCategory.line_item_id where tblDefLineItems.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + "";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable3);
				if (dataTable3.Rows.Count > 1)
				{
					result = false;
					DataTableToString(dataTable3, isFirstStep);
					isFirstStep = false;
				}
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar("Validating Sub Category");
				DataTable dataTable4 = new DataTable();
				dataTable4.Columns.Add("field_name", typeof(string));
				dataRow = dataTable4.NewRow();
				dataRow["field_name"] = "Sub Category";
				dataTable4.Rows.InsertAt(dataRow, 0);
				empty = "select distinct(tblDefDefects.field_name) AS SubCategory, tblDefDefects.field_code AS Sub_Category_Code, 'Sub Category Name not found' AS Reason  from tblDefDefects INNER join tbldefproducts on tbldefproducts.SubCategory_id = tblDefDefects.Defect_id where tbldefproducts.product_id in ( " + SELECTEDLINEITEMS + ") and  tbldefproducts.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " except  select distinct(tblDefDefects.field_name) AS SubCategory, tblDefDefects.field_code AS Sub_Category_Code, 'Sub Category Name not found' AS Reason from tblDefDefects INNER JOIN tbldefcategory ON tbldefcategory.category_id = tblDefDefects.line_item_id where tbldefcategory.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + "";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable4);
				if (dataTable4.Rows.Count > 1)
				{
					result = false;
					DataTableToString(dataTable4, isFirstStep);
					isFirstStep = false;
				}
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar("Validating Age Group");
				DataTable dataTable5 = new DataTable();
				dataTable5.Columns.Add("field_name", typeof(string));
				dataRow = dataTable5.NewRow();
				dataRow["field_name"] = "Product Variable 1";
				dataTable5.Rows.InsertAt(dataRow, 0);
				empty = "select distinct(tbldefagegroups.field_name) AS Product_Variable_1, tbldefagegroups.field_code AS Age_Group_Code, 'Age Group Name not found' AS Reason from tbldefagegroups INNER join tbldefproducts on tbldefproducts.age_groups_id = tbldefagegroups.age_group_id where tbldefproducts.product_id in ( " + SELECTEDLINEITEMS + ") and  tbldefproducts.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " except  select distinct(tbldefagegroups.field_name) AS Product_Variable_1, tbldefagegroups.field_code AS Age_Group_Code, 'Age Group Name not found' AS Reason from tbldefagegroups INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id = tbldefagegroups.line_item_id where tblDefLineItems.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + "";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable5);
				if (dataTable5.Rows.Count > 1)
				{
					result = false;
					DataTableToString(dataTable5, isFirstStep);
					isFirstStep = false;
				}
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar("Validating Product Group");
				DataTable dataTable6 = new DataTable();
				dataTable6.Columns.Add("field_name", typeof(string));
				dataRow = dataTable6.NewRow();
				dataRow["field_name"] = "Product Variable 2";
				dataTable6.Rows.InsertAt(dataRow, 0);
				empty = "select distinct(tbldefproductgroups.field_name) AS Product_Variable_1, tbldefproductgroups.field_code AS Product_Group_Code, 'Product Group Name not found' AS Reason from tbldefproductgroups INNER join tbldefproducts on tbldefproducts.product_group_id = tbldefproductgroups.product_group_id where tbldefproducts.product_id in ( " + SELECTEDLINEITEMS + ") and  tbldefproducts.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " except select distinct(tbldefproductgroups.field_name) AS Product_Variable_1, tbldefproductgroups.field_code AS Product_Group_Code, 'Product Group Name not found' AS Reason from tbldefproductgroups INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id = tbldefproductgroups.line_item_id where tblDefLineItems.line_item_id  = " + Conversions.ToString(TARGET_LINEITEM) + "";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable6);
				if (dataTable6.Rows.Count > 1)
				{
					result = false;
					DataTableToString(dataTable6, isFirstStep);
					isFirstStep = false;
				}
				ModUtlGlobalFunctions.EndProgressBar();
				ModUtlGlobalFunctions.ShowProgressBar("Validating Packaging Type");
				DataTable dataTable7 = new DataTable();
				dataTable7.Columns.Add("field_name", typeof(string));
				dataRow = dataTable7.NewRow();
				dataRow["field_name"] = "Packaging Type";
				dataTable7.Rows.InsertAt(dataRow, 0);
				empty = "select distinct(tblDefPackagingCodes.field_name) AS Packaging_Type, tblDefPackagingCodes.field_code AS Packaging_Type_Code, 'Packaging Type Code not found' AS Reason from tblDefPackagingCodes INNER join tbldefproducts on tbldefproducts.Packaging_code_id = tblDefPackagingCodes.packaging_code_id  INNER JOIN tblDefLineItems on tbldefproducts.line_item_id = tblDefLineItems.line_item_id  where tbldefproducts.product_id in ( " + SELECTEDLINEITEMS + ") and  tbldefproducts.line_item_id = " + Conversions.ToString(SOURCE_LINEITEM) + " except  select distinct(tblDefPackagingCodes.field_name) AS Packaging_Type_1, tblDefPackagingCodes.field_code AS Packaging_Type_Code, 'Packaging Type Code not found' AS Reason from tblDefPackagingCodes INNER JOIN tblDefLineItems on tblDefLineItems.line_item_id = tblDefPackagingCodes.line_item_id where tblDefLineItems.line_item_id = " + Conversions.ToString(TARGET_LINEITEM) + "";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.Fill(dataTable7);
				if (dataTable7.Rows.Count > 1)
				{
					result = false;
					DataTableToString(dataTable7, isFirstStep);
				}
			}
			ModUtlGlobalFunctions.EndProgressBar();
			ModUtlGlobalFunctions.EndProgressBar();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private string DataTableToString(DataTable dt, bool isFirstStep)
	{
		checked
		{
			try
			{
				string path = "Shifting Product Log File.txt";
				string fullPath = Path.GetFullPath(ModUtlVariables.gstrReportPath + "\\..\\Shifting Product Log File.txt");
				if (isFirstStep)
				{
					if (File.Exists(fullPath))
					{
						File.Delete(fullPath);
					}
					File.Create(fullPath).Dispose();
				}
				string text = dt.Rows[0]["field_name"].ToString();
				dt.Rows.RemoveAt(0);
				dt.Columns.Remove("field_name");
				string text2 = "--- Missing ";
				text2 = text2 + "" + text;
				text2 += " in Destination ---";
				using StreamWriter streamWriter = new StreamWriter(path, append: true);
				int num = 0;
				streamWriter.WriteLine(text2);
				streamWriter.WriteLine();
				foreach (DataColumn column2 in dt.Columns)
				{
					string text3 = column2.ColumnName.PadRight(Conversions.ToInteger(Interaction.IIf(num == 0, 40, RuntimeHelpers.GetObjectValue(Interaction.IIf(num == 1, 40, 40)))));
					streamWriter.Write(text3 + "\t");
					num++;
				}
				streamWriter.WriteLine();
				foreach (DataRow row in dt.Rows)
				{
					int num2 = 0;
					foreach (DataColumn column3 in dt.Columns)
					{
						string value = row[column3].ToString().PadRight(Conversions.ToInteger(Interaction.IIf(num2 == 0, 40, RuntimeHelpers.GetObjectValue(Interaction.IIf(num2 == 1, 40, 40)))));
						streamWriter.Write(value);
						if (num2 < dt.Columns.Count - 1)
						{
							streamWriter.Write(" , \t");
						}
						num2++;
					}
					streamWriter.WriteLine();
				}
				streamWriter.WriteLine();
				streamWriter.WriteLine();
				streamWriter.WriteLine();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ModUtlGlobalFunctions.ShowErrorMessage("Error occurred while writing to file: " + ex2.Message);
				ProjectData.ClearProjectError();
			}
			string result = default(string);
			return result;
		}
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public void SetConfigurationBaseSetting()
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
		finally
		{
		}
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
		try
		{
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
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private string funFilterReserveText(string Txt)
	{
		string result = default(string);
		try
		{
			result = Strings.Replace(Txt, "'", "''", 1, -1, CompareMethod.Text);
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

	private void frmProductsShifting_FormClosed(object sender, FormClosedEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmProductsShifting_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.U))
			{
				btnSwitchProducts_Click(null, null);
			}
			else if (e.Control & (e.KeyCode == Keys.X))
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Product Shifting");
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
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmProductsShifting_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetButtonImages();
			FillCombos();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			if (Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("product_code_only")))
			{
				TabCutPieceDiscount.TabPages.Remove(TabDefineSizesColors);
			}
			else if (!TabCutPieceDiscount.TabPages.Contains(TabDefineSizesColors))
			{
				TabCutPieceDiscount.TabPages.Add(TabDefineSizesColors);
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
		Close();
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
	}

	private void ddlSourceLineItem_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			ComboBox comboBox = (ComboBox)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.Name, "ddlSourceLineItem", TextCompare: false) == 0)
			{
				if (ddlSourceLineItem.SelectedIndex > 0)
				{
					string strSQL = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT DISTINCT '(' + tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name AS Product_number, tblDefProducts.product_id FROM         tblDefProducts INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id Inner JOIN tblProductItem ON tblDefProducts.Product_ID = tblProductItem.Product_ID left outer join tblDefCombinitions on  tbldefCombinitions.combinition_id = tblProductItem.Combinition_ID WHERE (tblDefProducts.status=1 and tblDefLineItems.line_item_id in (", ddlSourceLineItem.SelectedValue), "))"), " ORDER BY Product_number"));
					UiCtrlProductCode1.ApplyLineItemFilter = true;
					UiCtrlProductCode1.FilterByLineItemCombo = ddlSourceLineItem;
					DataTable records = new ShopSalesReportDAL().GetRecords(strSQL);
					lstProducts.ListItem.DataSource = null;
					if (records != null && records.Rows.Count > 0)
					{
						lstProducts.ListItem.DisplayMember = records.Columns["Product_number"].ColumnName;
						lstProducts.ListItem.ValueMember = records.Columns["product_id"].ColumnName;
						lstProducts.ListItem.DataSource = records;
						lstProducts.ListItem.SelectedIndex = -1;
					}
				}
				else
				{
					UiCtrlProductCode1.ApplyLineItemFilter = false;
					lstProducts.ListItem.DataSource = null;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.Name, "ddlTargetLineItem", TextCompare: false) == 0)
			{
				if (ddlTargetLineItem.SelectedIndex >= 0)
				{
					string strSQL2 = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" SELECT DISTINCT '(' + tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name AS Product_number, tblDefProducts.product_id FROM         tblDefProducts INNER JOIN  tblDefLineItems ON tblDefProducts.line_item_id = tblDefLineItems.line_item_id Inner JOIN tblProductItem ON tblDefProducts.Product_ID = tblProductItem.Product_ID left outer join tblDefCombinitions on  tbldefCombinitions.combinition_id = tblProductItem.Combinition_ID WHERE (tblDefProducts.status=1 and tblDefLineItems.line_item_id in (", ddlTargetLineItem.SelectedValue), "))"), " ORDER BY Product_number"));
					DataTable records2 = new ShopSalesReportDAL().GetRecords(strSQL2);
					lstTargetProduct.ListItem.DataSource = null;
					if (records2 != null && records2.Rows.Count > 0)
					{
						lstTargetProduct.ListItem.DisplayMember = records2.Columns["Product_number"].ColumnName;
						lstTargetProduct.ListItem.ValueMember = records2.Columns["product_id"].ColumnName;
						lstTargetProduct.ListItem.DataSource = records2;
						lstTargetProduct.ListItem.SelectedIndex = -1;
					}
				}
				else
				{
					lstTargetProduct.ListItem.DataSource = null;
				}
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.Name, "ddlSourceLineItem", TextCompare: false) != 0)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Line Item ID"] = 0;
			dataRow["With Size color"] = 0;
			dataRow["Line Item Name"] = ModUtlVariables.gstrComboZeroIndexString;
			dataTable.Rows.InsertAt(dataRow, 0);
			string text = ddlSourceLineItem.Text;
			DataView filterDataFromDataTable;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text, "---Select---", TextCompare: false) == 0)
			{
				chkAttribute.Visible = false;
				filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Line Item Name] <> '" + ddlSourceLineItem.Text + "'");
			}
			else
			{
				DataRow[] array = dataTable.Select(" [Line Item Name] = '" + text + "'");
				string value = array[0]["With Size color"].ToString();
				if (Conversions.ToBoolean(value))
				{
					chkAttribute.Visible = true;
					dataTable.Rows[0]["With Size color"] = 1;
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[With Size color]<> 0 and [Line Item Name] <> '" + ddlSourceLineItem.Text + "'");
				}
				else
				{
					chkAttribute.Visible = false;
					filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[With Size color]<> 1 and [Line Item Name] <> '" + ddlSourceLineItem.Text + "'");
				}
			}
			if (filterDataFromDataTable.Count == 0)
			{
				ddlTargetLineItem.DisplayMember = "Line Item Name";
				ddlTargetLineItem.ValueMember = "Line Item ID";
				ddlTargetLineItem.DataSource = filterDataFromDataTable;
				ddlTargetLineItem.SelectedIndex = -1;
			}
			else
			{
				ddlTargetLineItem.DisplayMember = "Line Item Name";
				ddlTargetLineItem.ValueMember = "Line Item ID";
				ddlTargetLineItem.DataSource = filterDataFromDataTable;
				ddlTargetLineItem.SelectedIndex = 0;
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

	private void btnSwitchProducts_Click(object sender, EventArgs e)
	{
		bool isChecked = chkAttribute.Checked;
		try
		{
			if (!IsValidate())
			{
				return;
			}
			string text = ModUtlGlobalFunctions.GetMessageString("gstrMsgSureToSwitch_a") + ddlSourceLineItem.Text;
			text = text + ModUtlGlobalFunctions.GetMessageString("gstrMsgSureToSwitch_b") + ddlTargetLineItem.Text + " ?";
			DialogResult dialogResult = DialogResult.No;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(text, MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			string empty = string.Empty;
			empty = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("Select IsAssortmentEnabled from tblDefLineItems where line_item_id = ", ddlSourceLineItem.SelectedValue));
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			bool flag = (bool)dataTable.Rows[0]["IsAssortmentEnabled"];
			string selectedIDs = lstProducts.SelectedIDs;
			if (flag)
			{
				if (ValidateProduct(selectedIDs, Conversions.ToInteger(ddlSourceLineItem.SelectedValue), Conversions.ToInteger(ddlTargetLineItem.SelectedValue)))
				{
					if (new ProductShiftingDAL().Update(selectedIDs, Conversions.ToInteger(ddlSourceLineItem.SelectedValue), Conversions.ToInteger(ddlTargetLineItem.SelectedValue), flag, isChecked))
					{
						int selectedIndex = ddlSourceLineItem.SelectedIndex;
						int selectedIndex2 = ddlTargetLineItem.SelectedIndex;
						ddlSourceLineItem.SelectedIndex = 0;
						ddlTargetLineItem.SelectedIndex = 0;
						ddlSourceLineItem.SelectedIndex = selectedIndex;
						ddlTargetLineItem.SelectedIndex = selectedIndex2;
						ModUtlGlobalFunctions.ShowInformationMessage("Product(s) shifted successfully.");
					}
				}
				else
				{
					string fullPath = Path.GetFullPath(ModUtlVariables.gstrReportPath + "\\..\\Shifting Product Log File.txt");
					string text2 = "Some products are not moved.\r\n\r\n";
					text2 = text2 + "You can check log file " + fullPath + " in Candela installation folder";
					ModUtlGlobalFunctions.ShowErrorMessage(text2);
				}
			}
			else if (new ProductShiftingDAL().Update(selectedIDs, Conversions.ToInteger(ddlSourceLineItem.SelectedValue), Conversions.ToInteger(ddlTargetLineItem.SelectedValue), flag, isChecked))
			{
				int selectedIndex = ddlSourceLineItem.SelectedIndex;
				int selectedIndex2 = ddlTargetLineItem.SelectedIndex;
				ddlSourceLineItem.SelectedIndex = 0;
				ddlTargetLineItem.SelectedIndex = 0;
				ddlSourceLineItem.SelectedIndex = selectedIndex;
				ddlTargetLineItem.SelectedIndex = selectedIndex2;
				ModUtlGlobalFunctions.ShowInformationMessage("Product(s) shifted successfully.");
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

	private void lstProducts_Magnifire(object sender, EventArgs e)
	{
		try
		{
			if (ddlSourceLineItem.SelectedIndex < 0)
			{
				return;
			}
			frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(Conversions.ToString(ddlSourceLineItem.SelectedValue));
			ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, Conversions.ToString(40));
			if (frmAttributeSelectionHelp2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			strQry = new StringBuilder();
			strQry.AppendLine("SELECT DISTINCT '(' + tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name AS Product_number, tblDefProducts.product_id");
			strQry.AppendLine(" FROM tblDefProducts ");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PriceFrom, string.Empty, TextCompare: false) != 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PriceTo, string.Empty, TextCompare: false) != 0))
			{
				strQry.AppendLine(" Inner join tblDefProductPrice on tbldefProducts.Product_ID = tbldefproductPrice.Product_Item_ID");
			}
			strQry.AppendLine("Where 1 = 1 AND tbldefproducts.line_item_id IN (" + ddlSourceLineItem.SelectedValue.ToString() + ") ");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.CategoryIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.category_ID " + frmAttributeSelectionHelp2.CategoryNotIn + "  (" + frmAttributeSelectionHelp2.CategoryIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.SubCategoryIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND  tblDefProducts.subcategory_id " + frmAttributeSelectionHelp2.SubCategoryNotIn + "  (" + frmAttributeSelectionHelp2.SubCategoryIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar4IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Gender " + frmAttributeSelectionHelp2.ProductVar4NotIn + " (" + frmAttributeSelectionHelp2.ProductVar4IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar3IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.product_life_type " + frmAttributeSelectionHelp2.ProductVar3NotIn + " (" + frmAttributeSelectionHelp2.ProductVar3IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductGroupIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.product_group_id " + frmAttributeSelectionHelp2.ProductGroupNotIn + " (" + frmAttributeSelectionHelp2.ProductGroupIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar1IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.age_groups_id " + frmAttributeSelectionHelp2.ProductVar1NotIn + " (" + frmAttributeSelectionHelp2.ProductVar1IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar5IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Value_Addition_By_ID " + frmAttributeSelectionHelp2.ProductVar5NotIn + " (" + frmAttributeSelectionHelp2.ProductVar5IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar2IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Packaging_code_id " + frmAttributeSelectionHelp2.ProductVar2NotIn + " (" + frmAttributeSelectionHelp2.ProductVar2IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.CalSeasonIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.calendar_season_id " + frmAttributeSelectionHelp2.CalSeasonNotIn + " (" + frmAttributeSelectionHelp2.CalSeasonIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.SupplierIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.supplier_id " + frmAttributeSelectionHelp2.SupplierNotIn + " (" + frmAttributeSelectionHelp2.SupplierIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.DesignIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Basic_designed  " + frmAttributeSelectionHelp2.SelectedDesignNotIn + " (" + frmAttributeSelectionHelp2.DesignIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.AcquireTypeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.acquire_type " + frmAttributeSelectionHelp2.AcquireTypeNotIn + " (" + frmAttributeSelectionHelp2.AcquireTypeIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PurchaseTypeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Purchase_type " + frmAttributeSelectionHelp2.PurchaseTypeNotIn + " (" + frmAttributeSelectionHelp2.PurchaseTypeIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ManufacturerIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Manufacture_type " + frmAttributeSelectionHelp2.ManufacturerNotIn + " (" + frmAttributeSelectionHelp2.ManufacturerIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.CreationDateFrom.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Creation_date >= ' " + frmAttributeSelectionHelp2.CreationDateFrom.Trim() + "'");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(frmAttributeSelectionHelp2.CreationDateTo, null, "Trim", new object[0], null, null, null), string.Empty, TextCompare: false))
			{
				strQry.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" AND tblDefProducts.Creation_date <= ' ", NewLateBinding.LateGet(frmAttributeSelectionHelp2.CreationDateTo, null, "Trim", new object[0], null, null, null)), "'")));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.Pieces.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Number_of_Pieces =  " + frmAttributeSelectionHelp2.Pieces.Trim() + "");
			}
			int num = 0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PriceFrom.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProductPrice.product_price  >=  '" + frmAttributeSelectionHelp2.PriceFrom.Trim() + "'");
				num = 1;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PriceTo.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProductPrice.product_price  <=  '" + frmAttributeSelectionHelp2.PriceTo.Trim() + "'");
				num = 1;
			}
			if (num == 1)
			{
				strQry.AppendLine(" AND tblDefProductPrice.end_date Is Null");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus.Trim(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus, "Activated", TextCompare: false) == 0)
				{
					strQry.AppendLine(" AND tblDefProducts.status  <> 0 ");
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus, "Deactivated", TextCompare: false) == 0)
				{
					strQry.AppendLine(" AND tblDefProducts.status  = 0 ");
				}
			}
			DataTable records = new ShopSalesReportDAL().GetRecords(strQry.ToString());
			lstProducts.ListItem.DataSource = null;
			if (records != null && records.Rows.Count > 0)
			{
				lstProducts.ListItem.DisplayMember = records.Columns["Product_number"].ColumnName;
				lstProducts.ListItem.ValueMember = records.Columns["product_id"].ColumnName;
				lstProducts.ListItem.DataSource = records;
				lstProducts.ListItem.SelectedIndex = -1;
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

	private void lstTargetProduct_Magnifire(object sender, EventArgs e)
	{
		try
		{
			if (ddlTargetLineItem.SelectedIndex < 0)
			{
				return;
			}
			frmAttributeSelectionHelp frmAttributeSelectionHelp2 = new frmAttributeSelectionHelp(Conversions.ToString(ddlTargetLineItem.SelectedValue));
			ModUtlGlobalFunctions.ApplyStyleSheet(frmAttributeSelectionHelp2, Conversions.ToString(40));
			if (frmAttributeSelectionHelp2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			strQry = new StringBuilder();
			strQry.AppendLine("SELECT DISTINCT '(' + tblDefProducts.Product_number + ')   ' + tblDefProducts.item_name AS Product_number, tblDefProducts.product_id");
			strQry.AppendLine(" FROM tblDefProducts ");
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PriceFrom, string.Empty, TextCompare: false) != 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PriceTo, string.Empty, TextCompare: false) != 0))
			{
				strQry.AppendLine(" Inner join tblDefProductPrice on tbldefProducts.Product_ID = tbldefproductPrice.Product_Item_ID");
			}
			strQry.AppendLine("Where 1 = 1 AND tbldefproducts.line_item_id IN (" + ddlTargetLineItem.SelectedValue.ToString() + ")");
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.CategoryIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.category_ID " + frmAttributeSelectionHelp2.CategoryNotIn + "  (" + frmAttributeSelectionHelp2.CategoryIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.SubCategoryIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND  tblDefProducts.subcategory_id " + frmAttributeSelectionHelp2.SubCategoryNotIn + "  (" + frmAttributeSelectionHelp2.SubCategoryIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar4IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Gender " + frmAttributeSelectionHelp2.ProductVar4NotIn + " (" + frmAttributeSelectionHelp2.ProductVar4IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar3IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.product_life_type " + frmAttributeSelectionHelp2.ProductVar3NotIn + " (" + frmAttributeSelectionHelp2.ProductVar3IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductGroupIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.product_group_id " + frmAttributeSelectionHelp2.ProductGroupNotIn + " (" + frmAttributeSelectionHelp2.ProductGroupIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar1IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.age_groups_id " + frmAttributeSelectionHelp2.ProductVar1NotIn + " (" + frmAttributeSelectionHelp2.ProductVar1IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar5IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Value_Addition_By_ID " + frmAttributeSelectionHelp2.ProductVar5NotIn + " (" + frmAttributeSelectionHelp2.ProductVar5IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductVar2IDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Packaging_code_id " + frmAttributeSelectionHelp2.ProductVar2NotIn + " (" + frmAttributeSelectionHelp2.ProductVar2IDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.CalSeasonIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.calendar_season_id " + frmAttributeSelectionHelp2.CalSeasonNotIn + " (" + frmAttributeSelectionHelp2.CalSeasonIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.SupplierIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.supplier_id " + frmAttributeSelectionHelp2.SupplierNotIn + " (" + frmAttributeSelectionHelp2.SupplierIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.DesignIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Basic_designed  " + frmAttributeSelectionHelp2.SelectedDesignNotIn + " (" + frmAttributeSelectionHelp2.DesignIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.AcquireTypeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.acquire_type " + frmAttributeSelectionHelp2.AcquireTypeNotIn + " (" + frmAttributeSelectionHelp2.AcquireTypeIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PurchaseTypeIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Purchase_type " + frmAttributeSelectionHelp2.PurchaseTypeNotIn + " (" + frmAttributeSelectionHelp2.PurchaseTypeIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ManufacturerIDs.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Manufacture_type " + frmAttributeSelectionHelp2.ManufacturerNotIn + " (" + frmAttributeSelectionHelp2.ManufacturerIDs.Trim() + ")");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.CreationDateFrom.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Creation_date >= ' " + frmAttributeSelectionHelp2.CreationDateFrom.Trim() + "'");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(frmAttributeSelectionHelp2.CreationDateTo, null, "Trim", new object[0], null, null, null), string.Empty, TextCompare: false))
			{
				strQry.AppendLine(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(" AND tblDefProducts.Creation_date <= ' ", NewLateBinding.LateGet(frmAttributeSelectionHelp2.CreationDateTo, null, "Trim", new object[0], null, null, null)), "'")));
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.Pieces.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProducts.Number_of_Pieces =  " + frmAttributeSelectionHelp2.Pieces.Trim() + "");
			}
			int num = 0;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PriceFrom.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProductPrice.product_price  >=  '" + frmAttributeSelectionHelp2.PriceFrom.Trim() + "'");
				num = 1;
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.PriceTo.Trim(), string.Empty, TextCompare: false) != 0)
			{
				strQry.AppendLine(" AND tblDefProductPrice.product_price  <=  '" + frmAttributeSelectionHelp2.PriceTo.Trim() + "'");
				num = 1;
			}
			if (num == 1)
			{
				strQry.AppendLine(" AND tblDefProductPrice.end_date Is Null");
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus.Trim(), string.Empty, TextCompare: false) != 0)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus, "Activated", TextCompare: false) == 0)
				{
					strQry.AppendLine(" AND tblDefProducts.status  <> 0 ");
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(frmAttributeSelectionHelp2.ProductStatus, "Deactivated", TextCompare: false) == 0)
				{
					strQry.AppendLine(" AND tblDefProducts.status  = 0 ");
				}
			}
			DataTable records = new ShopSalesReportDAL().GetRecords(strQry.ToString());
			lstTargetProduct.ListItem.DataSource = null;
			if (records != null && records.Rows.Count > 0)
			{
				lstTargetProduct.ListItem.DisplayMember = records.Columns["Product_number"].ColumnName;
				lstTargetProduct.ListItem.ValueMember = records.Columns["product_id"].ColumnName;
				lstTargetProduct.ListItem.DataSource = records;
				lstTargetProduct.ListItem.SelectedIndex = -1;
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

	private void lstProducts_OnRefresh(object sender, EventArgs e)
	{
		try
		{
			ddlSourceLineItem_SelectedIndexChanged(ddlSourceLineItem, new IndexEventArgs(Conversions.ToString(ddlSourceLineItem.SelectedValue)));
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void lstTargetProduct_OnRefresh(object sender, EventArgs e)
	{
		try
		{
			ddlSourceLineItem_SelectedIndexChanged(ddlTargetLineItem, new IndexEventArgs(Conversions.ToString(ddlTargetLineItem.SelectedValue)));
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
		lstProducts.SelectItemsByIDs(UiCtrlProductCode1.ProductID.ToString());
		int lineItemID = UiCtrlProductCode1.LineItemID;
		if (lineItemID != 0)
		{
			ddlSourceLineItem.SelectedValue = lineItemID;
			string productCode = UiCtrlProductCode1.ProductCode;
			string text = UiCtrlProductCode1.Text;
			lstProducts.SelectItemsByIDs(UiCtrlProductCode1.ProductID.ToString());
		}
		else
		{
			ddlSourceLineItem.SelectedIndex = 0;
		}
	}

	private void GroupBox3_Enter(object sender, EventArgs e)
	{
	}

	private void chkAttribute_CheckedChanged(object sender, EventArgs e)
	{
		frmConfirmation frmConfirmation2 = new frmConfirmation();
		if (!chkAttribute.Checked)
		{
			frmConfirmation2.StartPosition = FormStartPosition.CenterParent;
			ModUtlGlobalFunctions.ApplyStyleSheet(frmConfirmation2, frmConfirmation2.Name);
			frmConfirmation2.ShowDialog();
			if (frmConfirmation2.Result)
			{
				frmConfirmation2.Hide();
				chkAttribute.Checked = false;
			}
			else
			{
				chkAttribute.Checked = true;
				frmConfirmation2.Hide();
			}
		}
		else
		{
			frmConfirmation2.Hide();
			chkAttribute.Checked = true;
		}
	}

	private DataTable GetUnmatchedRows(DataView dvSource, DataView dvTarget)
	{
		DataTable dataTable = dvSource.ToTable().Clone();
		DataTable dataTable2 = dvSource.ToTable();
		DataTable source = dvTarget.ToTable();
		IEnumerator enumerator = dataTable2.Rows.GetEnumerator();
		try
		{
			_Closure_0024__34 obj = default(_Closure_0024__34);
			while (enumerator.MoveNext())
			{
				obj = new _Closure_0024__34(obj);
				obj._0024VB_0024Local_sourceRow = (DataRow)enumerator.Current;
				if (!source.AsEnumerable().Any((DataRow x) => Microsoft.VisualBasic.CompilerServices.Operators.CompareString(obj._0024VB_0024Local_sourceRow["Combinition Name"].ToString(), x["Combinition Name"].ToString(), false) == 0))
				{
					dataTable.ImportRow(obj._0024VB_0024Local_sourceRow);
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return dataTable;
	}

	private DataTable GetUnmatchedRowsSize(DataView dvSource, DataView dvTarget)
	{
		DataTable dataTable = dvSource.ToTable().Clone();
		DataTable dataTable2 = dvSource.ToTable();
		DataTable source = dvTarget.ToTable();
		IEnumerator enumerator = dataTable2.Rows.GetEnumerator();
		try
		{
			_Closure_0024__35 obj = default(_Closure_0024__35);
			while (enumerator.MoveNext())
			{
				obj = new _Closure_0024__35(obj);
				obj._0024VB_0024Local_sourceRow = (DataRow)enumerator.Current;
				if (!source.AsEnumerable().Any((DataRow x) => Microsoft.VisualBasic.CompilerServices.Operators.CompareString(obj._0024VB_0024Local_sourceRow["Size Name"].ToString(), x["Size Name"].ToString(), false) == 0))
				{
					dataTable.ImportRow(obj._0024VB_0024Local_sourceRow);
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return dataTable;
	}

	private void btnSwitchSizeColor_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidateSizeColor())
			{
				return;
			}
			string message = "Do you want to define Size and Color of " + ddlSourceLineItem1.Text + " in " + ddlTargetLineItem1.Text + " ?";
			DialogResult dialogResult = DialogResult.No;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(message, MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSizeList.ToString()]).Copy();
			DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item Id] = ", ddlTargetLineItem1.SelectedValue), "")));
			DataView filterDataFromDataTable2 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item Id] = ", ddlSourceLineItem1.SelectedValue), "")));
			List<string> first = (from row in filterDataFromDataTable2.ToTable().AsEnumerable()
				select row["Size Name"].ToString()).ToList();
			List<string> second = (from row in filterDataFromDataTable.ToTable().AsEnumerable()
				select row["Size Name"].ToString()).ToList();
			List<string> source = first.Except(second).ToList();
			source = source.Select([SpecialName] (string text) => "'" + text + "'").ToList();
			if (source.Count > 0)
			{
				DataTable unmatchedRowsSize = GetUnmatchedRowsSize(filterDataFromDataTable2, filterDataFromDataTable);
				SizeDAL sizeDAL = new SizeDAL();
				foreach (DataRow row in unmatchedRowsSize.Rows)
				{
					Model.Size size = new Model.Size();
					Model.Size size2 = size;
					size2.SizeID = intPkId;
					size2.LineItemID = Conversions.ToInteger(ddlTargetLineItem1.SelectedValue);
					size2.SizeName = ((row["Size Name"] != DBNull.Value) ? row["Size Name"].ToString() : string.Empty);
					size2.SizeCode = ((row["Size Code"] != DBNull.Value) ? row["Size Code"].ToString() : string.Empty);
					size2.SortOrder = ((row["Sort Order"] != DBNull.Value) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Sort Order"])) : 0);
					size2.Comments = ((row["Comments"] != DBNull.Value) ? row["Comments"].ToString() : string.Empty);
					size2.IsReadOnly = ((row["Read Only"] != DBNull.Value && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Read Only"].ToString().ToUpper(), "READONLY", TextCompare: false) == 0) ? true : false);
					size2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
					size2.ActivityLog.ShopID = -1;
					size2.ActivityLog.ScreenTitle = "Size Configuration";
					size2.ActivityLog.LogGroup = "Configuration -> Misc";
					size2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					sizeDAL.Add(size);
					size2 = null;
				}
			}
			DataTable dataTable2 = new DataTable();
			dataTable2 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetCombinationList.ToString()]).Copy();
			DataView filterDataFromDataTable3 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item Id] = ", ddlTargetLineItem1.SelectedValue), "")));
			DataView filterDataFromDataTable4 = global::Utility.Utility.GetFilterDataFromDataTable(dataTable2, Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Line Item Id] = ", ddlSourceLineItem1.SelectedValue), "")));
			List<string> first2 = (from row in filterDataFromDataTable4.ToTable().AsEnumerable()
				select row["Combinition Name"].ToString()).ToList();
			List<string> second2 = (from row in filterDataFromDataTable3.ToTable().AsEnumerable()
				select row["Combinition Name"].ToString()).ToList();
			List<string> source2 = first2.Except(second2).ToList();
			source2 = source2.Select([SpecialName] (string color) => "'" + color + "'").ToList();
			if (source2.Count > 0)
			{
				DataTable unmatchedRows = GetUnmatchedRows(filterDataFromDataTable4, filterDataFromDataTable3);
				CombinationDAL combinationDAL = new CombinationDAL();
				foreach (DataRow row2 in unmatchedRows.Rows)
				{
					Combinations combinations = new Combinations();
					Combinations combinations2 = combinations;
					combinations2.CombinationID = intPkId;
					combinations2.LineItemID = Conversions.ToInteger(ddlTargetLineItem1.SelectedValue);
					combinations2.CombinationName = ((row2["Combinition Name"] != DBNull.Value) ? row2["Combinition Name"].ToString() : string.Empty);
					combinations2.CombinationCode = ((row2["Combinition Code"] != DBNull.Value) ? row2["Combinition Code"].ToString() : string.Empty);
					combinations2.SortOrder = ((row2["Sort Order"] != DBNull.Value) ? Convert.ToInt32(RuntimeHelpers.GetObjectValue(row2["Sort Order"])) : 0);
					combinations2.Comments = ((row2["Comments"] != DBNull.Value) ? row2["Comments"].ToString() : string.Empty);
					combinations2.IsReadOnly = ((row2["Read Only"] != DBNull.Value && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2["Read Only"].ToString().ToUpper(), "READONLY", TextCompare: false) == 0) ? true : false);
					combinations2.EnteredBy = ModUtlVariables.gObjUserInfo.UserID;
					combinations2.ActivityLog.ShopID = -1;
					combinations2.ActivityLog.ScreenTitle = "Size Configuration";
					combinations2.ActivityLog.LogGroup = "Configuration -> Misc";
					combinations2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					combinationDAL.Add(combinations);
					combinations2 = null;
				}
			}
			ModUtlGlobalFunctions.AddSizeListToHashTable();
			ModUtlGlobalFunctions.AddCombinitionListToHashTable();
			ModUtlGlobalFunctions.ShowInformationMessage("Sizes/Colors defined successfully.");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ddlSourceLineItem1_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			ComboBox comboBox = (ComboBox)sender;
			DataTable dataTable = new DataTable();
			dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLineItemList.ToString()]).Copy();
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(comboBox.Name, "ddlSourceLineItem1", TextCompare: false) == 0)
			{
				DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "([With Size color] = True OR [With Size color] IS NULL) and [Line Item Name] <> '" + ddlSourceLineItem1.Text + "' and [Line Item ID] <> 0");
				ddlTargetLineItem1.DisplayMember = "Line Item Name";
				ddlTargetLineItem1.ValueMember = "Line Item ID";
				ddlTargetLineItem1.DataSource = filterDataFromDataTable;
				ddlTargetLineItem1.SelectedIndex = 0;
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
