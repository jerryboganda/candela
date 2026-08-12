using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Windows.Forms;
using Candela.My;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDataTransferThroughCD : Form, IGeneral
{
	private enum EnumgrdAllRecord
	{
		file_Path,
		file_Name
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

	[AccessedThroughProperty("FolderBrowserDialog1")]
	private FolderBrowserDialog _FolderBrowserDialog1;

	[AccessedThroughProperty("btn_Transfer")]
	private Button _btn_Transfer;

	[AccessedThroughProperty("btn_Execute")]
	private Button _btn_Execute;

	[AccessedThroughProperty("tbpg_Regenerate")]
	private TabPage _tbpg_Regenerate;

	[AccessedThroughProperty("GroupBox6")]
	private GroupBox _GroupBox6;

	[AccessedThroughProperty("txtregeneratetransfer")]
	private TextBox _txtregeneratetransfer;

	[AccessedThroughProperty("btn_Rebrowse")]
	private Button _btn_Rebrowse;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("cboregenerateShop")]
	private ComboBox _cboregenerateShop;

	[AccessedThroughProperty("grdRegenerate")]
	private GridEX _grdRegenerate;

	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[AccessedThroughProperty("btnGeneratelastCD")]
	private Button _btnGeneratelastCD;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtCDno")]
	private TextBox _txtCDno;

	[AccessedThroughProperty("btn_regenerate")]
	private Button _btn_regenerate;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GrdFileRecord")]
	private GridEX _GrdFileRecord;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txt_ICopyFrom")]
	private TextBox _txt_ICopyFrom;

	[AccessedThroughProperty("btn_IBrowse")]
	private Button _btn_IBrowse;

	[AccessedThroughProperty("Data_Transfer_Through_CD")]
	private TabPage _Data_Transfer_Through_CD;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("txtTransferFileLocation")]
	private TextBox _txtTransferFileLocation;

	[AccessedThroughProperty("btn_browse")]
	private Button _btn_browse;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("cboFromShop")]
	private ComboBox _cboFromShop;

	[AccessedThroughProperty("btn_Generate")]
	private Button _btn_Generate;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	private string shopcodeHO;

	private frmSychData tempFrmSychData;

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

	internal virtual FolderBrowserDialog FolderBrowserDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FolderBrowserDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FolderBrowserDialog1 = value;
		}
	}

	internal virtual Button btn_Transfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Transfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Transfer_Click;
			if (_btn_Transfer != null)
			{
				_btn_Transfer.Click -= value2;
			}
			_btn_Transfer = value;
			if (_btn_Transfer != null)
			{
				_btn_Transfer.Click += value2;
			}
		}
	}

	internal virtual Button btn_Execute
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Execute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Execute_Click;
			if (_btn_Execute != null)
			{
				_btn_Execute.Click -= value2;
			}
			_btn_Execute = value;
			if (_btn_Execute != null)
			{
				_btn_Execute.Click += value2;
			}
		}
	}

	internal virtual TabPage tbpg_Regenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _tbpg_Regenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tbpg_Regenerate = value;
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

	internal virtual TextBox txtregeneratetransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtregeneratetransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtregeneratetransfer = value;
		}
	}

	internal virtual Button btn_Rebrowse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Rebrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Rebrowse_Click;
			if (_btn_Rebrowse != null)
			{
				_btn_Rebrowse.Click -= value2;
			}
			_btn_Rebrowse = value;
			if (_btn_Rebrowse != null)
			{
				_btn_Rebrowse.Click += value2;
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

	internal virtual ComboBox cboregenerateShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboregenerateShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboregenerateShop = value;
		}
	}

	internal virtual GridEX grdRegenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdRegenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grdRegenerate = value;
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

	internal virtual Button btnGeneratelastCD
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGeneratelastCD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGeneratelastCD_Click;
			if (_btnGeneratelastCD != null)
			{
				_btnGeneratelastCD.Click -= value2;
			}
			_btnGeneratelastCD = value;
			if (_btnGeneratelastCD != null)
			{
				_btnGeneratelastCD.Click += value2;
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

	internal virtual TextBox txtCDno
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCDno;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtCDno_KeyPress;
			if (_txtCDno != null)
			{
				_txtCDno.KeyPress -= value2;
			}
			_txtCDno = value;
			if (_txtCDno != null)
			{
				_txtCDno.KeyPress += value2;
			}
		}
	}

	internal virtual Button btn_regenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_regenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_regenerate_Click;
			if (_btn_regenerate != null)
			{
				_btn_regenerate.Click -= value2;
			}
			_btn_regenerate = value;
			if (_btn_regenerate != null)
			{
				_btn_regenerate.Click += value2;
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

	internal virtual GridEX GrdFileRecord
	{
		[DebuggerNonUserCode]
		get
		{
			return _GrdFileRecord;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GrdFileRecord = value;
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

	internal virtual TextBox txt_ICopyFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_ICopyFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txt_ICopyFrom = value;
		}
	}

	internal virtual Button btn_IBrowse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_IBrowse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_IBrowse_Click;
			if (_btn_IBrowse != null)
			{
				_btn_IBrowse.Click -= value2;
			}
			_btn_IBrowse = value;
			if (_btn_IBrowse != null)
			{
				_btn_IBrowse.Click += value2;
			}
		}
	}

	internal virtual TabPage Data_Transfer_Through_CD
	{
		[DebuggerNonUserCode]
		get
		{
			return _Data_Transfer_Through_CD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Data_Transfer_Through_CD = value;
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

	internal virtual TextBox txtTransferFileLocation
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTransferFileLocation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTransferFileLocation = value;
		}
	}

	internal virtual Button btn_browse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_browse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_btn_browse != null)
			{
				_btn_browse.Click -= value2;
			}
			_btn_browse = value;
			if (_btn_browse != null)
			{
				_btn_browse.Click += value2;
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

	internal virtual ComboBox cboFromShop
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboFromShop;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboFromShop = value;
		}
	}

	internal virtual Button btn_Generate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btn_Generate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btn_Generate_Click;
			if (_btn_Generate != null)
			{
				_btn_Generate.Click -= value2;
			}
			_btn_Generate = value;
			if (_btn_Generate != null)
			{
				_btn_Generate.Click += value2;
			}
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

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			TabControlCancelEventHandler value2 = TabControl1_Selecting;
			if (_TabControl1 != null)
			{
				_TabControl1.Selecting -= value2;
			}
			_TabControl1 = value;
			if (_TabControl1 != null)
			{
				_TabControl1.Selecting += value2;
			}
		}
	}

	public frmDataTransferThroughCD()
	{
		base.Resize += frmDataTransferThroughCD_Resize;
		base.KeyDown += frmDataTransferThroughCD_KeyDown;
		base.Load += frmDataTransferThroughCD_Load;
		__ENCAddToList(this);
		tempFrmSychData = new frmSychData();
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
		this.btn_Transfer = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btn_Execute = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.FolderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
		this.tbpg_Regenerate = new System.Windows.Forms.TabPage();
		this.GroupBox6 = new System.Windows.Forms.GroupBox();
		this.txtregeneratetransfer = new System.Windows.Forms.TextBox();
		this.btn_Rebrowse = new System.Windows.Forms.Button();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.cboregenerateShop = new System.Windows.Forms.ComboBox();
		this.grdRegenerate = new Janus.Windows.GridEX.GridEX();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.btnGeneratelastCD = new System.Windows.Forms.Button();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtCDno = new System.Windows.Forms.TextBox();
		this.btn_regenerate = new System.Windows.Forms.Button();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GrdFileRecord = new Janus.Windows.GridEX.GridEX();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.txt_ICopyFrom = new System.Windows.Forms.TextBox();
		this.btn_IBrowse = new System.Windows.Forms.Button();
		this.Data_Transfer_Through_CD = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtTransferFileLocation = new System.Windows.Forms.TextBox();
		this.btn_browse = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.cboFromShop = new System.Windows.Forms.ComboBox();
		this.btn_Generate = new System.Windows.Forms.Button();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.Panel1.SuspendLayout();
		this.tbpg_Regenerate.SuspendLayout();
		this.GroupBox6.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdRegenerate).BeginInit();
		this.GroupBox4.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GrdFileRecord).BeginInit();
		this.GroupBox2.SuspendLayout();
		this.Data_Transfer_Through_CD.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabControl1.SuspendLayout();
		this.SuspendLayout();
		this.btn_Transfer.Enabled = false;
		System.Windows.Forms.Button button = this.btn_Transfer;
		System.Drawing.Point location = new System.Drawing.Point(634, 1);
		button.Location = location;
		this.btn_Transfer.Name = "btn_Transfer";
		System.Windows.Forms.Button button2 = this.btn_Transfer;
		System.Drawing.Size size = new System.Drawing.Size(119, 46);
		button2.Size = size;
		this.btn_Transfer.TabIndex = 6;
		this.btn_Transfer.Text = "Transfer";
		this.btn_Transfer.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btn_Execute);
		this.Panel1.Controls.Add(this.btn_Transfer);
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
		location = new System.Drawing.Point(0, 532);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 10;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(969, 1);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btn_Execute.Enabled = false;
		System.Windows.Forms.Button button5 = this.btn_Execute;
		location = new System.Drawing.Point(635, 0);
		button5.Location = location;
		this.btn_Execute.Name = "btn_Execute";
		System.Windows.Forms.Button button6 = this.btn_Execute;
		size = new System.Drawing.Size(119, 46);
		button6.Size = size;
		this.btn_Execute.TabIndex = 6;
		this.btn_Execute.Text = "Execute";
		this.btn_Execute.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnFirst;
		location = new System.Drawing.Point(12, 1);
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
		location = new System.Drawing.Point(565, 1);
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
		location = new System.Drawing.Point(66, 1);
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
		location = new System.Drawing.Point(511, 1);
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
		location = new System.Drawing.Point(120, 1);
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
		location = new System.Drawing.Point(457, 1);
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
		location = new System.Drawing.Point(174, 1);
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
		location = new System.Drawing.Point(403, 1);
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
		location = new System.Drawing.Point(349, 1);
		button23.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button24 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.tbpg_Regenerate.Controls.Add(this.GroupBox6);
		this.tbpg_Regenerate.Controls.Add(this.GroupBox5);
		this.tbpg_Regenerate.Controls.Add(this.grdRegenerate);
		this.tbpg_Regenerate.Controls.Add(this.GroupBox4);
		this.tbpg_Regenerate.Controls.Add(this.GroupBox3);
		System.Windows.Forms.TabPage tabPage = this.tbpg_Regenerate;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.tbpg_Regenerate.Name = "tbpg_Regenerate";
		System.Windows.Forms.TabPage tabPage2 = this.tbpg_Regenerate;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.tbpg_Regenerate;
		size = new System.Drawing.Size(1022, 506);
		tabPage3.Size = size;
		this.tbpg_Regenerate.TabIndex = 3;
		this.tbpg_Regenerate.Text = "Re - Generate file";
		this.tbpg_Regenerate.UseVisualStyleBackColor = true;
		this.GroupBox6.Controls.Add(this.txtregeneratetransfer);
		this.GroupBox6.Controls.Add(this.btn_Rebrowse);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox6;
		location = new System.Drawing.Point(22, 441);
		groupBox.Location = location;
		this.GroupBox6.Name = "GroupBox6";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox6;
		size = new System.Drawing.Size(373, 44);
		groupBox2.Size = size;
		this.GroupBox6.TabIndex = 9;
		this.GroupBox6.TabStop = false;
		this.GroupBox6.Text = "Transfer To";
		System.Windows.Forms.TextBox textBox = this.txtregeneratetransfer;
		location = new System.Drawing.Point(10, 17);
		textBox.Location = location;
		this.txtregeneratetransfer.Name = "txtregeneratetransfer";
		System.Windows.Forms.TextBox textBox2 = this.txtregeneratetransfer;
		size = new System.Drawing.Size(226, 20);
		textBox2.Size = size;
		this.txtregeneratetransfer.TabIndex = 7;
		System.Windows.Forms.Button button25 = this.btn_Rebrowse;
		location = new System.Drawing.Point(242, 15);
		button25.Location = location;
		this.btn_Rebrowse.Name = "btn_Rebrowse";
		System.Windows.Forms.Button button26 = this.btn_Rebrowse;
		size = new System.Drawing.Size(117, 23);
		button26.Size = size;
		this.btn_Rebrowse.TabIndex = 6;
		this.btn_Rebrowse.Text = "Browse";
		this.btn_Rebrowse.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.cboregenerateShop);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox5;
		location = new System.Drawing.Point(12, 17);
		groupBox3.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox5;
		size = new System.Drawing.Size(182, 38);
		groupBox4.Size = size;
		this.GroupBox5.TabIndex = 6;
		this.GroupBox5.TabStop = false;
		this.cboregenerateShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboregenerateShop;
		location = new System.Drawing.Point(10, 9);
		comboBox.Location = location;
		this.cboregenerateShop.Name = "cboregenerateShop";
		System.Windows.Forms.ComboBox comboBox2 = this.cboregenerateShop;
		size = new System.Drawing.Size(163, 21);
		comboBox2.Size = size;
		this.cboregenerateShop.TabIndex = 2;
		this.cboregenerateShop.Tag = "IsRequired";
		this.grdRegenerate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX gridEX = this.grdRegenerate;
		location = new System.Drawing.Point(12, 72);
		gridEX.Location = location;
		this.grdRegenerate.Name = "grdRegenerate";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdRegenerate;
		size = new System.Drawing.Size(999, 363);
		gridEX2.Size = size;
		this.grdRegenerate.TabIndex = 5;
		this.GroupBox4.Controls.Add(this.btnGeneratelastCD);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox4;
		location = new System.Drawing.Point(469, 17);
		groupBox5.Location = location;
		this.GroupBox4.Name = "GroupBox4";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox4;
		size = new System.Drawing.Size(129, 38);
		groupBox6.Size = size;
		this.GroupBox4.TabIndex = 4;
		this.GroupBox4.TabStop = false;
		System.Windows.Forms.Button button27 = this.btnGeneratelastCD;
		location = new System.Drawing.Point(6, 11);
		button27.Location = location;
		this.btnGeneratelastCD.Name = "btnGeneratelastCD";
		System.Windows.Forms.Button button28 = this.btnGeneratelastCD;
		size = new System.Drawing.Size(117, 22);
		button28.Size = size;
		this.btnGeneratelastCD.TabIndex = 3;
		this.btnGeneratelastCD.Text = "Re-generate last CD";
		this.btnGeneratelastCD.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.Label3);
		this.GroupBox3.Controls.Add(this.txtCDno);
		this.GroupBox3.Controls.Add(this.btn_regenerate);
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox3;
		location = new System.Drawing.Point(200, 17);
		groupBox7.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox3;
		size = new System.Drawing.Size(263, 38);
		groupBox8.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label = this.Label3;
		location = new System.Drawing.Point(8, 16);
		label.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label2 = this.Label3;
		size = new System.Drawing.Size(42, 13);
		label2.Size = size;
		this.Label3.TabIndex = 5;
		this.Label3.Text = "CD No:";
		System.Windows.Forms.TextBox textBox3 = this.txtCDno;
		location = new System.Drawing.Point(55, 12);
		textBox3.Location = location;
		this.txtCDno.Name = "txtCDno";
		System.Windows.Forms.TextBox textBox4 = this.txtCDno;
		size = new System.Drawing.Size(100, 20);
		textBox4.Size = size;
		this.txtCDno.TabIndex = 4;
		System.Windows.Forms.Button button29 = this.btn_regenerate;
		location = new System.Drawing.Point(161, 11);
		button29.Location = location;
		this.btn_regenerate.Name = "btn_regenerate";
		System.Windows.Forms.Button button30 = this.btn_regenerate;
		size = new System.Drawing.Size(93, 22);
		button30.Size = size;
		this.btn_regenerate.TabIndex = 3;
		this.btn_regenerate.Text = "Re-generate CD";
		this.btn_regenerate.UseVisualStyleBackColor = true;
		this.TabPage1.Controls.Add(this.GrdFileRecord);
		this.TabPage1.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = margin;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage1;
		size = new System.Drawing.Size(1022, 506);
		tabPage6.Size = size;
		this.TabPage1.TabIndex = 2;
		this.TabPage1.Text = "Import Data";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GrdFileRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX grdFileRecord = this.GrdFileRecord;
		location = new System.Drawing.Point(11, 79);
		grdFileRecord.Location = location;
		this.GrdFileRecord.Name = "GrdFileRecord";
		Janus.Windows.GridEX.GridEX grdFileRecord2 = this.GrdFileRecord;
		size = new System.Drawing.Size(999, 341);
		grdFileRecord2.Size = size;
		this.GrdFileRecord.TabIndex = 10;
		this.GroupBox2.Controls.Add(this.txt_ICopyFrom);
		this.GroupBox2.Controls.Add(this.btn_IBrowse);
		System.Windows.Forms.GroupBox groupBox9 = this.GroupBox2;
		location = new System.Drawing.Point(20, 22);
		groupBox9.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox10 = this.GroupBox2;
		size = new System.Drawing.Size(373, 44);
		groupBox10.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Copy From";
		System.Windows.Forms.TextBox textBox5 = this.txt_ICopyFrom;
		location = new System.Drawing.Point(10, 17);
		textBox5.Location = location;
		this.txt_ICopyFrom.Name = "txt_ICopyFrom";
		System.Windows.Forms.TextBox textBox6 = this.txt_ICopyFrom;
		size = new System.Drawing.Size(226, 20);
		textBox6.Size = size;
		this.txt_ICopyFrom.TabIndex = 7;
		System.Windows.Forms.Button button31 = this.btn_IBrowse;
		location = new System.Drawing.Point(242, 15);
		button31.Location = location;
		this.btn_IBrowse.Name = "btn_IBrowse";
		System.Windows.Forms.Button button32 = this.btn_IBrowse;
		size = new System.Drawing.Size(117, 23);
		button32.Size = size;
		this.btn_IBrowse.TabIndex = 6;
		this.btn_IBrowse.Text = "Browse";
		this.btn_IBrowse.UseVisualStyleBackColor = true;
		this.Data_Transfer_Through_CD.Controls.Add(this.GroupBox1);
		this.Data_Transfer_Through_CD.Controls.Add(this.Label1);
		this.Data_Transfer_Through_CD.Controls.Add(this.cboFromShop);
		this.Data_Transfer_Through_CD.Controls.Add(this.btn_Generate);
		this.Data_Transfer_Through_CD.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.TabPage data_Transfer_Through_CD = this.Data_Transfer_Through_CD;
		location = new System.Drawing.Point(4, 22);
		data_Transfer_Through_CD.Location = location;
		System.Windows.Forms.TabPage data_Transfer_Through_CD2 = this.Data_Transfer_Through_CD;
		margin = new System.Windows.Forms.Padding(0);
		data_Transfer_Through_CD2.Margin = margin;
		this.Data_Transfer_Through_CD.Name = "Data_Transfer_Through_CD";
		System.Windows.Forms.TabPage data_Transfer_Through_CD3 = this.Data_Transfer_Through_CD;
		size = new System.Drawing.Size(1022, 506);
		data_Transfer_Through_CD3.Size = size;
		this.Data_Transfer_Through_CD.TabIndex = 1;
		this.Data_Transfer_Through_CD.Text = "Export Data";
		this.Data_Transfer_Through_CD.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.txtTransferFileLocation);
		this.GroupBox1.Controls.Add(this.btn_browse);
		System.Windows.Forms.GroupBox groupBox11 = this.GroupBox1;
		location = new System.Drawing.Point(20, 450);
		groupBox11.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox12 = this.GroupBox1;
		size = new System.Drawing.Size(373, 44);
		groupBox12.Size = size;
		this.GroupBox1.TabIndex = 8;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Transfer To";
		System.Windows.Forms.TextBox textBox7 = this.txtTransferFileLocation;
		location = new System.Drawing.Point(10, 17);
		textBox7.Location = location;
		this.txtTransferFileLocation.Name = "txtTransferFileLocation";
		System.Windows.Forms.TextBox textBox8 = this.txtTransferFileLocation;
		size = new System.Drawing.Size(226, 20);
		textBox8.Size = size;
		this.txtTransferFileLocation.TabIndex = 7;
		System.Windows.Forms.Button button33 = this.btn_browse;
		location = new System.Drawing.Point(242, 15);
		button33.Location = location;
		this.btn_browse.Name = "btn_browse";
		System.Windows.Forms.Button button34 = this.btn_browse;
		size = new System.Drawing.Size(117, 23);
		button34.Size = size;
		this.btn_browse.TabIndex = 6;
		this.btn_browse.Text = "Browse";
		this.btn_browse.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(17, 34);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(63, 13);
		label4.Size = size;
		this.Label1.TabIndex = 5;
		this.Label1.Text = "Shop Name";
		this.cboFromShop.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cboFromShop;
		location = new System.Drawing.Point(93, 31);
		comboBox3.Location = location;
		this.cboFromShop.Name = "cboFromShop";
		System.Windows.Forms.ComboBox comboBox4 = this.cboFromShop;
		size = new System.Drawing.Size(163, 21);
		comboBox4.Size = size;
		this.cboFromShop.TabIndex = 1;
		this.cboFromShop.Tag = "IsRequired";
		System.Windows.Forms.Button button35 = this.btn_Generate;
		location = new System.Drawing.Point(262, 31);
		button35.Location = location;
		this.btn_Generate.Name = "btn_Generate";
		System.Windows.Forms.Button button36 = this.btn_Generate;
		size = new System.Drawing.Size(117, 23);
		button36.Size = size;
		this.btn_Generate.TabIndex = 3;
		this.btn_Generate.Text = "Generate";
		this.btn_Generate.UseVisualStyleBackColor = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdAllRecords;
		location = new System.Drawing.Point(10, 78);
		gridEX3.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 363);
		gridEX4.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.TabControl1.Controls.Add(this.Data_Transfer_Through_CD);
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.tbpg_Regenerate);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.TabControl1.Name = "TabControl1";
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.TabControl1;
		size = new System.Drawing.Size(1030, 532);
		tabControl4.Size = size;
		this.TabControl1.TabIndex = 0;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 584);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDataTransferThroughCD";
		this.Text = "frmDataTransferThroughCD";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.tbpg_Regenerate.ResumeLayout(false);
		this.GroupBox6.ResumeLayout(false);
		this.GroupBox6.PerformLayout();
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdRegenerate).EndInit();
		this.GroupBox4.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.GrdFileRecord).EndInit();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.Data_Transfer_Through_CD.ResumeLayout(false);
		this.Data_Transfer_Through_CD.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabControl1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			if (Operators.CompareString(Condition, "Regeneratecd", TextCompare: false) == 0)
			{
				grdRegenerate.RootTable.Columns[0].Visible = false;
				grdRegenerate.RootTable.Columns[1].Width = 500;
			}
			else
			{
				grdAllRecords.RootTable.Columns[0].Visible = false;
				grdAllRecords.RootTable.Columns[1].Width = 500;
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

	public void ApplyGridSetting(string Condition = "")
	{
		try
		{
			if (Operators.CompareString(Condition, "Regeneratecd", TextCompare: false) == 0)
			{
				grdRegenerate.RootTable.Columns[0].Visible = false;
				grdRegenerate.RootTable.Columns[1].Width = 500;
			}
			else
			{
				GrdFileRecord.RootTable.Columns[0].Visible = false;
				GrdFileRecord.RootTable.Columns[1].Width = 500;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.New);
			if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnExit.Enabled = true;
				btnUpdate.Enabled = false;
				btnSave.Enabled = false;
				btnCancel.Enabled = false;
				btnDelete.Enabled = false;
				btnFirst.Enabled = false;
				btnLast.Enabled = false;
				btnNew.Enabled = false;
				btnNext.Enabled = false;
				btnPrevious.Enabled = false;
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
			DataTable dataTable = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
			DataRow dataRow = dataTable.NewRow();
			dataRow["Shop ID"] = 0;
			dataRow["Shop"] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow["IsReplecatedShop"] = "True";
			dataTable.Rows.InsertAt(dataRow, 0);
			DataView defaultView = dataTable.DefaultView;
			defaultView.RowFilter = "IsReplecatedShop=True";
			cboFromShop.DataSource = defaultView.ToTable();
			cboFromShop.DisplayMember = "Shop";
			cboFromShop.ValueMember = "Shop ID";
			cboregenerateShop.DataSource = defaultView.ToTable();
			cboregenerateShop.DisplayMember = "Shop";
			cboregenerateShop.ValueMember = "Shop ID";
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
		try
		{
			switch (Condition)
			{
			case null:
			case "":
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3 && cboFromShop.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrSelectShop"));
					cboFromShop.Focus();
					return false;
				}
				if (Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0 && Operators.CompareString(txtTransferFileLocation.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrTransferFileLocation"));
					txtTransferFileLocation.Focus();
					return false;
				}
				break;
			case "RegenerateScreen":
				if (cboregenerateShop.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrSelectShop"));
					cboregenerateShop.Focus();
					return false;
				}
				if (Operators.CompareString(txtCDno.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Cd no is missing");
					txtCDno.Focus();
					return false;
				}
				break;
			case "RegenerateScreenTransfer":
				if (Operators.CompareString(txtCDno.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Cd no is missing");
					txtCDno.Focus();
					return false;
				}
				if (Operators.CompareString(txtregeneratetransfer.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrTransferFileLocation"));
					txtregeneratetransfer.Focus();
					return false;
				}
				break;
			case "RegenerateLastCDTransfer":
				if (cboregenerateShop.SelectedIndex == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrSelectShop"));
					cboregenerateShop.Focus();
					return false;
				}
				break;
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

	public bool IsValidateImport(string Condition = "")
	{
		try
		{
			switch (Condition)
			{
			case null:
			case "":
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
				{
				}
				if (Operators.CompareString(txt_ICopyFrom.Text, "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrCopyFile"));
					txtTransferFileLocation.Focus();
					return false;
				}
				break;
			case "Nofiles":
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
				}
				break;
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
			if (IsValidate())
			{
				ModUtlGlobalFunctions.ShowProgressBar("Saving Data", this);
				Application.DoEvents();
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
				{
					string text;
					if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
					{
						text = "HO";
					}
					else
					{
						text = cboFromShop.Text;
						text = checked(text.Substring(text.IndexOf("[") + 1, text.IndexOf("]") - 1));
					}
					string text2 = ModUtlVariables.gstrReportPath + "\\.." + "" + "\\Datalogfiles\\" + text + "\\Sent";
					foreach (DataRow row in dataTable.Rows)
					{
						string selectedPath = FolderBrowserDialog1.SelectedPath;
						string sourceFileName = Conversions.ToString(row[0]);
						string text3 = Conversions.ToString(row[1]);
						selectedPath = selectedPath + "\\" + text3;
						MyProject.Computer.FileSystem.CopyFile(sourceFileName, selectedPath, overwrite: true);
						selectedPath = "";
						selectedPath = text2 + "\\Transferred\\" + text3;
						MyProject.Computer.FileSystem.MoveFile(sourceFileName, selectedPath, overwrite: true);
						selectedPath = "";
						sourceFileName = "";
					}
					Application.DoEvents();
					Application.DoEvents();
					grdAllRecords.DataSource = null;
					txtTransferFileLocation.Text = "";
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrInformationSaved"));
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Record not found");
					Cursor = Cursors.Default;
					cboFromShop.SelectedIndex = 0;
					txtTransferFileLocation.Text = "";
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Save(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Save
		return this.Save(Condition);
	}

	public bool Execute(string Shop_Code = "")
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Saving Data", this);
			Application.DoEvents();
			DataTable dataTable = (DataTable)GrdFileRecord.DataSource;
			if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
			{
				if (IsValidateImport())
				{
					foreach (DataRow row in dataTable.Rows)
					{
						string text = Conversions.ToString(row[1]);
						string sourceFileName = Conversions.ToString(row[0]);
						string text2 = ModUtlVariables.gstrReportPath + "\\..";
						text2 = text2 + "\\Datalogfiles\\" + Shop_Code + "\\Received";
						string text3 = ModUtlVariables.gstrReportPath + "\\..\\Datalogfiles\\" + Shop_Code + "\\Received";
						text2 = text2 + "\\" + text;
						MyProject.Computer.FileSystem.MoveFile(sourceFileName, text2, overwrite: true);
						DecryptFile(text3 + "\\" + text, "Shop");
						string text4 = text3 + "\\" + text;
						string[] array = text4.Split('_');
						string text5 = array[0];
						text5 += ".Xml";
						string[] array2 = text5.Split('\\');
						DeCompressByte(text3, array2[checked(array2.Length - 1)] + ".Zip");
						File.Delete(text2);
						Application.DoEvents();
					}
					goto IL_0317;
				}
			}
			else if (IsValidateImport("Nofiles"))
			{
				string path = ModUtlVariables.gstrReportPath + "\\.." + "" + "\\Datalogfiles\\" + Shop_Code + "\\Received";
				DataTable dataTable2 = new DataTable();
				dataTable2.Columns.Add("File_Path", typeof(string));
				dataTable2.Columns.Add("file_Name", typeof(string));
				DirectoryInfo directoryInfo = new DirectoryInfo(path);
				FileInfo[] files = directoryInfo.GetFiles();
				FileInfo[] array3 = files;
				foreach (FileInfo fileInfo in array3)
				{
					DataRow dataRow2 = dataTable2.NewRow();
					dataRow2[0] = fileInfo.FullName;
					dataRow2[1] = fileInfo.Name;
					dataTable2.Rows.Add(dataRow2);
				}
				if (!((dataTable2 == null) | (dataTable2.Rows.Count == 0)))
				{
					goto IL_0317;
				}
				ModUtlGlobalFunctions.ShowInformationMessage("Record not found");
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			goto end_IL_0002;
			IL_0317:
			Application.DoEvents();
			Application.DoEvents();
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				string commandText = "EXEC usp_DSync_ExecuteDataAtShop  '" + GetPublisherName() + "',' " + Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..")) + "','False','Y'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			}
			else
			{
				DataTable dataTable3 = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetUserShopList.ToString()]).Copy();
				DataView defaultView = dataTable3.DefaultView;
				defaultView.RowFilter = "[Shop Code]='" + Shop_Code + "'";
				dataTable3 = defaultView.ToTable();
				int num = Conversions.ToInteger(dataTable3.Rows[0][3]);
				string commandText = "EXEC usp_DSync_ExecuteDataAtHO  " + Conversions.ToString(num) + ", " + Shop_Code + ", False,'Y'";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			}
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrexecutedSaved"));
			txt_ICopyFrom.Text = "";
			GrdFileRecord.DataSource = null;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
			}
			end_IL_0002:;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		bool result = default(bool);
		return result;
	}

	public bool Regenerate(string Condition = "")
	{
		checked
		{
			try
			{
				ModUtlGlobalFunctions.ShowProgressBar("Retrieving Data", this);
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				DataTable dataTable = new DataTable();
				string text;
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					text = "HO";
				}
				else
				{
					text = cboregenerateShop.Text;
					text = text.Substring(text.IndexOf("[") + 1, text.IndexOf("]") - 1);
				}
				string commandText = default(string);
				if (Operators.CompareString(Condition, "regenerateCD", TextCompare: false) == 0)
				{
					commandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("select File_No from tbldatalogshopwise where reference = " + txtCDno.Text, " and shopid = "), cboregenerateShop.SelectedValue), " group by File_No"));
				}
				else if (Operators.CompareString(Condition, "regeneratelastCD", TextCompare: false) == 0)
				{
					commandText = Conversions.ToString(Operators.ConcatenateObject("SELECT  isnull(max(convert(int, Reference)),0)  FROM tblDataLogShopWise WHERE ShopId=", cboregenerateShop.SelectedValue));
					int num = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, commandText, null));
					txtCDno.Text = Conversions.ToString(num);
					txtCDno.ReadOnly = true;
					commandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("select File_No from tbldatalogshopwise where reference = " + Conversions.ToString(num), " and shopid = "), cboregenerateShop.SelectedValue), " group by File_No"));
				}
				Application.DoEvents();
				Application.DoEvents();
				SqlDataReader reader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				DataTable dataTable2 = new DataTable();
				dataTable2.Load(reader);
				string text2 = ModUtlVariables.gstrReportPath + "\\..";
				text2 = text2 + "\\Datalogfiles\\" + text + "\\Sent\\Transferred\\";
				double num2 = dataTable2.Rows.Count;
				if (dataTable2.Rows.Count != 0)
				{
					num2--;
					dataTable.Columns.Add("File_Path", typeof(string));
					dataTable.Columns.Add("file_Name", typeof(string));
					foreach (DataRow row in dataTable2.Rows)
					{
						DirectoryInfo directoryInfo = new DirectoryInfo(text2);
						string text3 = dataTable2.Rows[(int)Math.Round(num2)]["File_No"].ToString();
						text3 = text3.Split('-')[0].ToString();
						FileInfo[] files = directoryInfo.GetFiles(text3 + "*");
						FileInfo[] array = files;
						foreach (FileInfo fileInfo in array)
						{
							DataRow dataRow2 = dataTable.NewRow();
							dataRow2[0] = fileInfo.FullName;
							dataRow2[1] = fileInfo.Name;
							dataTable.Rows.Add(dataRow2);
						}
						num2--;
					}
					Application.DoEvents();
					Application.DoEvents();
					grdRegenerate.DataSource = dataTable;
					grdRegenerate.RetrieveStructure();
					ApplyGridSetting("Regeneratecd");
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
				else
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Record not found");
					txtCDno.Focus();
					txtregeneratetransfer.Text = "";
					txtCDno.Text = "";
					grdRegenerate.DataSource = null;
					ModUtlGlobalFunctions.EndProgressBar(this);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			finally
			{
				ModUtlGlobalFunctions.EndProgressBar(this);
			}
			bool result = default(bool);
			return result;
		}
	}

	public bool Regeneratetransfer(string Condition = "")
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Saving Data", this);
			Application.DoEvents();
			DataTable dataTable = (DataTable)grdRegenerate.DataSource;
			if ((dataTable != null && dataTable.Rows.Count > 0) ? true : false)
			{
				string text = cboregenerateShop.Text;
				text = checked(text.Substring(text.IndexOf("[") + 1, text.IndexOf("]") - 1));
				foreach (DataRow row in dataTable.Rows)
				{
					string selectedPath = FolderBrowserDialog1.SelectedPath;
					string sourceFileName = Conversions.ToString(row[0]);
					string text2 = Conversions.ToString(row[1]);
					selectedPath = selectedPath + "\\" + text2;
					MyProject.Computer.FileSystem.CopyFile(sourceFileName, selectedPath, overwrite: true);
				}
				Application.DoEvents();
				Application.DoEvents();
				Application.DoEvents();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrInformationSaved"));
				txtregeneratetransfer.Text = "";
				txtCDno.Text = "";
				grdRegenerate.DataSource = null;
				txtCDno.ReadOnly = false;
				Application.DoEvents();
				Application.DoEvents();
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record not found");
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
				txtregeneratetransfer.Text = "";
				txtCDno.Text = "";
				grdRegenerate.DataSource = null;
				txtCDno.ReadOnly = false;
				cboregenerateShop.Focus();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		bool result = default(bool);
		return result;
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

	private void ShowResult(string Shop_Code = "")
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Retrieving Data", this);
			Application.DoEvents();
			string text = ModUtlVariables.gstrReportPath + "\\..";
			text = text + "\\Datalogfiles\\" + Shop_Code + "\\Sent";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("File_Path", typeof(string));
			dataTable.Columns.Add("file_Name", typeof(string));
			DirectoryInfo directoryInfo = new DirectoryInfo(text);
			FileInfo[] files = directoryInfo.GetFiles();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = fileInfo.FullName;
				dataRow[1] = fileInfo.Name;
				dataTable.Rows.Add(dataRow);
			}
			if ((dataTable == null) | (dataTable.Rows.Count == 0))
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Record not found");
				Cursor = Cursors.Default;
				ModUtlGlobalFunctions.EndProgressBar(this);
				grdAllRecords.DataSource = null;
				txtTransferFileLocation.Text = "";
			}
			else
			{
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				Application.DoEvents();
				Application.DoEvents();
				ApplyGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void ImportShowResult()
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Retrieving Data", this);
			Application.DoEvents();
			string path = FolderBrowserDialog1.SelectedPath + "\\";
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("File_Path", typeof(string));
			dataTable.Columns.Add("file_Name", typeof(string));
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			FileInfo[] files = directoryInfo.GetFiles("*.encrypt");
			Application.DoEvents();
			Application.DoEvents();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				DataRow dataRow = dataTable.NewRow();
				dataRow[0] = fileInfo.FullName;
				dataRow[1] = fileInfo.Name;
				dataTable.Rows.Add(dataRow);
			}
			if (dataTable.Rows.Count == 0)
			{
				Cursor = Cursors.Default;
				GrdFileRecord.DataSource = null;
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowInformationMessage("Please select a valid folder.");
				txt_ICopyFrom.Text = "";
			}
			else
			{
				Application.DoEvents();
				Application.DoEvents();
				GrdFileRecord.DataSource = dataTable;
				GrdFileRecord.RetrieveStructure();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
	}

	private void frmDataTransferThroughCD_KeyDown(object sender, KeyEventArgs e)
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

	private void frmDataTransferThroughCD_Load(object sender, EventArgs e)
	{
		try
		{
			btn_Execute.Visible = false;
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
			{
				FillCombos();
				cboFromShop.Enabled = true;
			}
			else
			{
				cboFromShop.Enabled = false;
			}
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDataTransferThroughCD_Resize(object sender, EventArgs e)
	{
		try
		{
			WindowState = FormWindowState.Maximized;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btn_Generate_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
			{
				int num = 1;
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
				{
					string shop_Code = "HO";
					string commandText = "EXEC usp_Dsync_PrepareDataForHO  " + Conversions.ToString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID) + ", " + ModUtlVariables.gObjUserInfo.ShopInfo.ShopName + ", " + GetPublisherName() + ", " + GetRecordTobesent() + ", " + Conversions.ToString(num);
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					ShowResult(shop_Code);
				}
				else
				{
					string text = cboFromShop.Text;
					text = checked(text.Substring(text.IndexOf("[") + 1, text.IndexOf("]") - 1));
					string commandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("EXEC usp_Dsync_PrepareDataForShop ", cboFromShop.SelectedValue), ", "), text), ", "), GetRecordTobesent()), ", "), num), " ,'Y'"));
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
					ShowResult(text);
				}
				if (grdAllRecords.RowCount != 0)
				{
					btn_Transfer.Enabled = true;
				}
				else
				{
					btn_Transfer.Enabled = false;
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

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			FolderBrowserDialog1.ShowDialog();
			txtTransferFileLocation.Text = FolderBrowserDialog1.SelectedPath;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btn_Transfer_Click(object sender, EventArgs e)
	{
		try
		{
			if (TabControl1.SelectedIndex == 0)
			{
				if (IsValidate())
				{
					Save();
				}
			}
			else if (TabControl1.SelectedIndex == 2 && IsValidate(global::Utility.Utility.EnumDataMode.New, "RegenerateScreenTransfer"))
			{
				Regeneratetransfer();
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

	private string GetPublisherName()
	{
		string result = default(string);
		try
		{
			string commandText = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'PublisherName')";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				result = sqlDataReader["config_value"].ToString().Trim();
			}
			sqlDataReader = null;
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

	private string GetRecordTobesent()
	{
		string result = default(string);
		try
		{
			string commandText = "SELECT config_value From tblRCMSConfiguration WHERE (config_name = 'Total Send Record Per Queue')";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			if (sqlDataReader.HasRows)
			{
				sqlDataReader.Read();
				result = sqlDataReader["config_value"].ToString().Trim();
			}
			sqlDataReader = null;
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

	private void btn_IBrowse_Click(object sender, EventArgs e)
	{
		try
		{
			FolderBrowserDialog1.ShowDialog();
			if (Operators.CompareString(FolderBrowserDialog1.SelectedPath, "", TextCompare: false) != 0)
			{
				txt_ICopyFrom.Text = FolderBrowserDialog1.SelectedPath;
				ImportShowResult();
				if (GrdFileRecord.RowCount != 0)
				{
					ApplyGridSetting();
				}
			}
			if (GrdFileRecord.RowCount > 0)
			{
				btn_Execute.Enabled = true;
			}
			else
			{
				btn_Execute.Enabled = false;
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

	private void TabControl1_Selecting(object sender, TabControlCancelEventArgs e)
	{
		try
		{
			if (e.TabPageIndex == 1)
			{
				btn_Transfer.Visible = false;
				btn_Execute.Visible = true;
				if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != 3)
				{
					FillCombos();
				}
			}
			else if (e.TabPageIndex == 0)
			{
				btn_Transfer.Visible = true;
				btn_Execute.Visible = false;
			}
			else if (e.TabPageIndex == 2)
			{
				btn_Transfer.Visible = true;
				btn_Execute.Visible = false;
				FillCombos();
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

	private void btn_Execute_Click(object sender, EventArgs e)
	{
		try
		{
			if (GrdFileRecord.GetRows().Length != 0)
			{
				if (!IsValidateImport())
				{
					return;
				}
			}
			else if (!IsValidateImport("Nofiles"))
			{
				return;
			}
			if (!IsValidateImport())
			{
				return;
			}
			if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
			{
				if (isValidShopCode())
				{
					string shop_Code = "HO";
					Execute(shop_Code);
				}
			}
			else if (isValidShopCode())
			{
				Execute(shopcodeHO);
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	/// // CR # 3240  Arslan
	private void txtCDno_KeyPress(object sender, KeyPressEventArgs e)
	{
		try
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
			if (e.KeyChar == '\b')
			{
				e.Handled = false;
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

	private void btn_regenerate_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New, "RegenerateScreen"))
			{
				Regenerate("regenerateCD");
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

	private void btn_Rebrowse_Click(object sender, EventArgs e)
	{
		try
		{
			FolderBrowserDialog1.ShowDialog();
			txtregeneratetransfer.Text = FolderBrowserDialog1.SelectedPath;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGeneratelastCD_Click(object sender, EventArgs e)
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New, "RegenerateLastCDTransfer"))
			{
				Regenerate("regeneratelastCD");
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

	public bool isValidShopCode()
	{
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		DataSet dataSet = new DataSet();
		string empty4 = string.Empty;
		empty4 = GrdFileRecord.GetRow(0).Cells[1].Text;
		DataTable dataTable = (DataTable)GrdFileRecord.DataSource;
		bool result = default(bool);
		try
		{
			IEnumerator enumerator = dataTable.Rows.GetEnumerator();
			try
			{
				if (enumerator.MoveNext())
				{
					DataRow dataRow = (DataRow)enumerator.Current;
					empty3 = txt_ICopyFrom.Text;
					empty2 = txt_ICopyFrom.Text;
					DecryptFile(Conversions.ToString(Operators.ConcatenateObject(empty3 + "\\", dataRow["File_name"])), "Shop");
					empty = empty3 + "\\" + empty4;
					string[] array = empty.Split('_');
					empty2 = array[0];
					empty2 += ".Xml";
					string[] array2 = empty2.Split('\\');
					DeCompressByte(empty3, array2[checked(array2.Length - 1)] + ".Zip");
					dataSet.ReadXml(empty2);
					string text = dataSet.Tables[0].Rows[0][0].ToString().Split('-')[1];
					File.Delete(empty2 + ".zip");
					File.Delete(empty2);
					if (ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == 3)
					{
						if (Operators.CompareString(ModUtlVariables.gObjUserInfo.ShopInfo.ShopCode, text, TextCompare: false) == 0)
						{
							result = true;
							return result;
						}
						ModUtlGlobalFunctions.ShowErrorMessage("Shop Code is invalid");
						result = false;
						return result;
					}
					string strSql = "Select shop_code from tbldefshops where shop_name='" + text + "'";
					DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
					string fullPath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, Conversions.ToString(Operators.ConcatenateObject("..\\DatalogFiles\\", dataRow2["Shop_code"]))));
					if (Directory.Exists(fullPath))
					{
						shopcodeHO = Conversions.ToString(dataRow2["Shop_code"]);
						result = true;
						return result;
					}
					ModUtlGlobalFunctions.ShowErrorMessage("Shop Code is invalid");
					result = false;
					return result;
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
		return result;
	}

	public void EncryptOrDecryptFile(string strInputFile, string strOutputFile, byte[] bytKey, byte[] bytIV, string Direction)
	{
		FileStream fileStream = default(FileStream);
		FileStream fileStream2 = default(FileStream);
		try
		{
			fileStream = new FileStream(strInputFile, FileMode.Open, FileAccess.Read);
			fileStream2 = new FileStream(strOutputFile, FileMode.OpenOrCreate, FileAccess.Write);
			fileStream2.SetLength(0L);
			byte[] array = new byte[4097];
			long num = 0L;
			long length = fileStream.Length;
			RijndaelManaged rijndaelManaged = new RijndaelManaged();
			CryptoStream cryptoStream = default(CryptoStream);
			if (Operators.CompareString(Direction, "Encrypt", TextCompare: false) == 0)
			{
				cryptoStream = new CryptoStream(fileStream2, rijndaelManaged.CreateEncryptor(bytKey, bytIV), CryptoStreamMode.Write);
			}
			else if (Operators.CompareString(Direction, "Decrypt", TextCompare: false) == 0)
			{
				cryptoStream = new CryptoStream(fileStream2, rijndaelManaged.CreateDecryptor(bytKey, bytIV), CryptoStreamMode.Write);
			}
			int num2;
			for (; num < length; num = checked(num + num2))
			{
				num2 = fileStream.Read(array, 0, 4096);
				cryptoStream.Write(array, 0, num2);
			}
			cryptoStream.Close();
			fileStream.Close();
			fileStream2.Close();
			if (Operators.CompareString(Direction, "Encrypt", TextCompare: false) == 0)
			{
				FileInfo fileInfo = new FileInfo(strInputFile);
				fileInfo.Delete();
			}
		}
		catch (Exception projectError) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			ProjectData.SetProjectError(projectError);
			return Information.Err().Number == 53;
		}).Invoke())
		{
			MessageBox.Show("Please check to make sure the path and filename are correct and if the file exists.");
			ProjectData.ClearProjectError();
		}
		catch (Exception projectError2)
		{
			ProjectData.SetProjectError(projectError2);
			fileStream.Close();
			fileStream2.Close();
			if (Operators.CompareString(Direction, "Decrypt", TextCompare: false) == 0)
			{
				FileInfo fileInfo2 = new FileInfo(strInputFile + ".encrypt");
				fileInfo2.Delete();
				MessageBox.Show("Please check to make sure that you entered the correct password.");
			}
			else
			{
				FileInfo fileInfo3 = new FileInfo(strInputFile + ".encrypt");
				fileInfo3.Delete();
				MessageBox.Show("This file cannot be encrypted.");
			}
			ProjectData.ClearProjectError();
		}
	}

	public void DecryptFile(string strFiletoDecrypt, string condition = null)
	{
		string strPassword = "lumensoft";
		int num = 0;
		int startIndex = 0;
		List<long> list = new List<long>();
		string text = ((Operators.CompareString(condition, "Shop", TextCompare: false) != 0) ? (strFiletoDecrypt + "\\" + GrdFileRecord.GetRow(0).Cells[1].Text) : strFiletoDecrypt);
		checked
		{
			while (text.ToString().IndexOf('\\', startIndex) != -1)
			{
				num = text.ToString().IndexOf('\\', startIndex);
				startIndex = num + 1;
			}
			string text2 = text.ToString().Substring(0, text.Length - 8);
			string text3 = text.ToString().Substring(0, num + 1);
			text2 = text2.Substring(num + 1);
			text2 = text3 + text2.Replace('_', '.');
			byte[] bytKey = ModUtlGlobalFunctions.CreateKey(strPassword);
			byte[] bytIV = ModUtlGlobalFunctions.CreateIV(strPassword);
			if (Operators.CompareString(condition, "Shop", TextCompare: false) == 0)
			{
				EncryptOrDecryptFile(strFiletoDecrypt, text2, bytKey, bytIV, "Decrypt");
			}
			else
			{
				EncryptOrDecryptFile(strFiletoDecrypt + "\\" + GrdFileRecord.GetRow(0).Cells[1].Text, text2, bytKey, bytIV, "Decrypt");
			}
		}
	}

	public void DeCompressByte(string SrcPath, string fileName)
	{
		byte[] buffer = File.ReadAllBytes(Path.Combine(SrcPath, fileName));
		MemoryStream memoryStream = new MemoryStream(buffer);
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		byte[] array = new byte[4];
		checked
		{
			memoryStream.Position = memoryStream.Length - 5;
			memoryStream.Read(array, 0, 4);
			int num = BitConverter.ToInt32(array, 0);
			memoryStream.Position = 0L;
			byte[] array2 = new byte[num - 1 + 1];
			gZipStream.Read(array2, 0, num);
			string text = fileName.Substring(fileName.ToString().LastIndexOf("\\") + 1);
			text = text.Remove(text.LastIndexOf("."));
			File.WriteAllBytes(Path.Combine(SrcPath, text), array2);
			gZipStream.Dispose();
			memoryStream.Dispose();
		}
	}
}
