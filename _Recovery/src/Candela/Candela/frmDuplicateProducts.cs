using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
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

namespace Candela;

[DesignerGenerated]
public class frmDuplicateProducts : Form
{
	private enum EnumDuplicateProducts
	{
		Item_name,
		Product_code,
		Product_id,
		UpdateCode
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnDelete1")]
	private Button _btnDelete1;

	[AccessedThroughProperty("btnEmptyProducts")]
	private Button _btnEmptyProducts;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("RadioButton3")]
	private RadioButton _RadioButton3;

	[AccessedThroughProperty("btnMerge")]
	private Button _btnMerge;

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

	[AccessedThroughProperty("TabArea")]
	private TabControl _TabArea;

	[AccessedThroughProperty("TabPgArea")]
	private TabPage _TabPgArea;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("UiCtrlGridBar3")]
	private uiCtrlGridBar _UiCtrlGridBar3;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdRecords")]
	private GridEX _grdRecords;

	private string con_str;

	private bool DelRight;

	private bool MergeRight;

	private bool EmptyProductRight;

	private bool loaded;

	private ActivityLog log;

	private NameValueCollection mobjControlList;

	internal virtual Button btnDelete1
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDelete1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_btnDelete1 != null)
			{
				_btnDelete1.Click -= value2;
			}
			_btnDelete1 = value;
			if (_btnDelete1 != null)
			{
				_btnDelete1.Click += value2;
			}
		}
	}

	internal virtual Button btnEmptyProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEmptyProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button3_Click;
			if (_btnEmptyProducts != null)
			{
				_btnEmptyProducts.Click -= value2;
			}
			_btnEmptyProducts = value;
			if (_btnEmptyProducts != null)
			{
				_btnEmptyProducts.Click += value2;
			}
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_RadioButton1 != null)
			{
				_RadioButton1.CheckedChanged -= value2;
			}
			_RadioButton1 = value;
			if (_RadioButton1 != null)
			{
				_RadioButton1.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton RadioButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_RadioButton2 != null)
			{
				_RadioButton2.CheckedChanged -= value2;
			}
			_RadioButton2 = value;
			if (_RadioButton2 != null)
			{
				_RadioButton2.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton RadioButton3
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = RadioButton1_CheckedChanged;
			if (_RadioButton3 != null)
			{
				_RadioButton3.CheckedChanged -= value2;
			}
			_RadioButton3 = value;
			if (_RadioButton3 != null)
			{
				_RadioButton3.CheckedChanged += value2;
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
			EventHandler value2 = Button1_Click;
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

	internal virtual TabControl TabArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabArea_SelectedIndexChanged;
			if (_TabArea != null)
			{
				_TabArea.SelectedIndexChanged -= value2;
			}
			_TabArea = value;
			if (_TabArea != null)
			{
				_TabArea.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgArea = value;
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

	internal virtual GridEX GridEX1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEX1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEX1 = value;
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar3
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar3 = value;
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

	internal virtual GridEX grdRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdRecords_LinkClicked;
			UpdatingCellEventHandler value3 = grdRecords_UpdatingCell;
			if (_grdRecords != null)
			{
				_grdRecords.LinkClicked -= value2;
				_grdRecords.UpdatingCell -= value3;
			}
			_grdRecords = value;
			if (_grdRecords != null)
			{
				_grdRecords.LinkClicked += value2;
				_grdRecords.UpdatingCell += value3;
			}
		}
	}

	public frmDuplicateProducts()
	{
		base.KeyDown += frmDuplicateProducts_KeyDown;
		base.Load += Form1_Load;
		__ENCAddToList(this);
		con_str = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
		DelRight = false;
		MergeRight = false;
		EmptyProductRight = false;
		loaded = false;
		log = new ActivityLog();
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
		Janus.Windows.GridEX.GridEXLayout gridEXLayout = new Janus.Windows.GridEX.GridEXLayout();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmDuplicateProducts));
		Janus.Windows.GridEX.GridEXLayout gridEXLayout2 = new Janus.Windows.GridEX.GridEXLayout();
		this.btnDelete1 = new System.Windows.Forms.Button();
		this.btnEmptyProducts = new System.Windows.Forms.Button();
		this.RadioButton1 = new System.Windows.Forms.RadioButton();
		this.RadioButton2 = new System.Windows.Forms.RadioButton();
		this.RadioButton3 = new System.Windows.Forms.RadioButton();
		this.btnMerge = new System.Windows.Forms.Button();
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
		this.TabArea = new System.Windows.Forms.TabControl();
		this.TabPgArea = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar3 = new Candela.uiCtrlGridBar();
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.grdRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Panel1.SuspendLayout();
		this.TabArea.SuspendLayout();
		this.TabPgArea.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdRecords).BeginInit();
		this.SuspendLayout();
		this.btnDelete1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button = this.btnDelete1;
		System.Drawing.Point location = new System.Drawing.Point(749, 0);
		button.Location = location;
		this.btnDelete1.Name = "btnDelete1";
		System.Windows.Forms.Button button2 = this.btnDelete1;
		System.Drawing.Size size = new System.Drawing.Size(101, 47);
		button2.Size = size;
		this.btnDelete1.TabIndex = 2;
		this.btnDelete1.Text = "Delete Selected Products";
		this.btnDelete1.UseVisualStyleBackColor = true;
		this.btnEmptyProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnEmptyProducts;
		location = new System.Drawing.Point(642, 0);
		button3.Location = location;
		this.btnEmptyProducts.Name = "btnEmptyProducts";
		System.Windows.Forms.Button button4 = this.btnEmptyProducts;
		size = new System.Drawing.Size(101, 47);
		button4.Size = size;
		this.btnEmptyProducts.TabIndex = 2;
		this.btnEmptyProducts.Text = "Show Empty Products";
		this.btnEmptyProducts.UseVisualStyleBackColor = true;
		this.RadioButton1.AutoSize = true;
		this.RadioButton1.Checked = true;
		System.Windows.Forms.RadioButton radioButton = this.RadioButton1;
		location = new System.Drawing.Point(6, 19);
		radioButton.Location = location;
		this.RadioButton1.Name = "RadioButton1";
		System.Windows.Forms.RadioButton radioButton2 = this.RadioButton1;
		size = new System.Drawing.Size(36, 17);
		radioButton2.Size = size;
		this.RadioButton1.TabIndex = 3;
		this.RadioButton1.TabStop = true;
		this.RadioButton1.Text = "All";
		this.RadioButton1.UseVisualStyleBackColor = true;
		this.RadioButton2.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.RadioButton2;
		location = new System.Drawing.Point(48, 19);
		radioButton3.Location = location;
		this.RadioButton2.Name = "RadioButton2";
		System.Windows.Forms.RadioButton radioButton4 = this.RadioButton2;
		size = new System.Drawing.Size(104, 17);
		radioButton4.Size = size;
		this.RadioButton2.TabIndex = 3;
		this.RadioButton2.Text = "No Transanction";
		this.RadioButton2.UseVisualStyleBackColor = true;
		this.RadioButton3.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.RadioButton3;
		location = new System.Drawing.Point(158, 19);
		radioButton5.Location = location;
		this.RadioButton3.Name = "RadioButton3";
		System.Windows.Forms.RadioButton radioButton6 = this.RadioButton3;
		size = new System.Drawing.Size(112, 17);
		radioButton6.Size = size;
		this.RadioButton3.TabIndex = 3;
		this.RadioButton3.Text = "With Transanction";
		this.RadioButton3.UseVisualStyleBackColor = true;
		this.btnMerge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnMerge;
		location = new System.Drawing.Point(856, 0);
		button5.Location = location;
		this.btnMerge.Name = "btnMerge";
		System.Windows.Forms.Button button6 = this.btnMerge;
		size = new System.Drawing.Size(101, 47);
		button6.Size = size;
		this.btnMerge.TabIndex = 2;
		this.btnMerge.Text = "Merge Selected Products";
		this.btnMerge.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.btnExit);
		this.Panel1.Controls.Add(this.btnFirst);
		this.Panel1.Controls.Add(this.btnCancel);
		this.Panel1.Controls.Add(this.btnPrevious);
		this.Panel1.Controls.Add(this.btnEmptyProducts);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.btnMerge);
		this.Panel1.Controls.Add(this.btnDelete1);
		this.Panel1.Controls.Add(this.btnNext);
		this.Panel1.Controls.Add(this.btnUpdate);
		this.Panel1.Controls.Add(this.btnLast);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(0, 554);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		System.Windows.Forms.Button button7 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button7.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button8 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button11.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button12 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button13.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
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
		location = new System.Drawing.Point(120, 0);
		button17.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button18 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button19.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button20 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button21.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button22 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button23.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button24 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button25.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button26 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabArea.Controls.Add(this.TabPgArea);
		this.TabArea.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabArea = this.TabArea;
		location = new System.Drawing.Point(0, 0);
		tabArea.Location = location;
		System.Windows.Forms.TabControl tabArea2 = this.TabArea;
		margin = new System.Windows.Forms.Padding(0);
		tabArea2.Margin = margin;
		this.TabArea.Name = "TabArea";
		System.Windows.Forms.TabControl tabArea3 = this.TabArea;
		location = new System.Drawing.Point(0, 0);
		tabArea3.Padding = location;
		this.TabArea.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabArea4 = this.TabArea;
		size = new System.Drawing.Size(1028, 551);
		tabArea4.Size = size;
		this.TabArea.TabIndex = 19;
		this.TabPgArea.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgArea = this.TabPgArea;
		location = new System.Drawing.Point(4, 22);
		tabPgArea.Location = location;
		System.Windows.Forms.TabPage tabPgArea2 = this.TabPgArea;
		margin = new System.Windows.Forms.Padding(0);
		tabPgArea2.Margin = margin;
		this.TabPgArea.Name = "TabPgArea";
		System.Windows.Forms.TabPage tabPgArea3 = this.TabPgArea;
		size = new System.Drawing.Size(1020, 525);
		tabPgArea3.Size = size;
		this.TabPgArea.TabIndex = 0;
		this.TabPgArea.Text = "Duplicate Products";
		this.TabPgArea.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.UiCtrlGridBar3);
		this.GroupBox1.Controls.Add(this.GridEX1);
		this.GroupBox1.Controls.Add(this.RadioButton1);
		this.GroupBox1.Controls.Add(this.RadioButton2);
		this.GroupBox1.Controls.Add(this.RadioButton3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 6);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1014, 516);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar3;
		location = new System.Drawing.Point(276, 19);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar3.MyGrid = this.GridEX1;
		this.UiCtrlGridBar3.Name = "UiCtrlGridBar3";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar3;
		size = new System.Drawing.Size(680, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar3.TabIndex = 6;
		this.UiCtrlGridBar3.TabStop = false;
		this.GridEX1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout.LayoutString = resources.GetString("GridEX1_DesignTimeLayout.LayoutString");
		this.GridEX1.DesignTimeLayout = gridEXLayout;
		this.GridEX1.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.GridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX1;
		location = new System.Drawing.Point(12, 50);
		gridEX.Location = location;
		this.GridEX1.Name = "GridEX1";
		this.GridEX1.RecordNavigator = true;
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX1;
		size = new System.Drawing.Size(1002, 460);
		gridEX2.Size = size;
		this.GridEX1.TabIndex = 4;
		this.TabPage1.Controls.Add(this.grdRecords);
		this.TabPage1.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 525);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 1;
		this.TabPage1.Text = "Exceptions";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.grdRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		gridEXLayout2.LayoutString = resources.GetString("grdRecords_DesignTimeLayout.LayoutString");
		this.grdRecords.DesignTimeLayout = gridEXLayout2;
		this.grdRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdRecords;
		location = new System.Drawing.Point(9, 49);
		gridEX3.Location = location;
		this.grdRecords.Name = "grdRecords";
		this.grdRecords.RecordNavigator = true;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdRecords;
		size = new System.Drawing.Size(1002, 460);
		gridEX4.Size = size;
		this.grdRecords.TabIndex = 8;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(8, 15);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.GridEX1;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1006, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar1.TabIndex = 7;
		this.UiCtrlGridBar1.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1028, 606);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabArea);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmDuplicateProducts";
		this.Text = "Find Duplicate Products";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabArea.ResumeLayout(false);
		this.TabPgArea.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdRecords).EndInit();
		this.ResumeLayout(false);
	}

	private void frmDuplicateProducts_KeyDown(object sender, KeyEventArgs e)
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

	private void Form1_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ResetControls();
			loaded = true;
			LoadDuplicateProducts();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public void ResetControls()
	{
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar3.btnCSV.Enabled = false;
				UiCtrlGridBar3.btnExport.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void LoadDuplicateProducts()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			btnDelete1.Enabled = false;
			if (mobjControlList["btnEmptyProducts"] == null)
			{
				btnEmptyProducts.Enabled = false;
			}
			else
			{
				btnEmptyProducts.Enabled = true;
			}
			btnMerge.Enabled = false;
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			DataTable dataTable = new DataTable();
			string empty = string.Empty;
			if (RadioButton2.Checked)
			{
				empty = "select * from vw_tmpDuplicates where product_item_id not in ( select distinct(product_item_id) from tblproductioninventory where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblsaleslineitems where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblstritems where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblphysicalinventoryitems where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblShopWastage where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblShopWastageDetails where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblshopproductinventory where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates)) ";
				GridEX1.RootTable.Columns["Merge"].Visible = false;
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.SelectCommand.CommandTimeout = 6000;
				dataTable.Clear();
				sqlDataAdapter.Fill(dataTable);
				GridEX1.DataSource = dataTable;
				if (mobjControlList["btnDelete"] != null)
				{
					btnDelete1.Enabled = true;
				}
			}
			else if (RadioButton3.Checked)
			{
				empty = "select *, 'Merge' from vw_tmpDuplicates where product_item_id in ( select distinct(product_item_id) from tblproductioninventory where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblsaleslineitems where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblstritems where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblphysicalinventoryitems where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblshopproductinventory where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblshopWastage where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates) union select (product_item_id) from tblshopWastageDetails where product_item_id in (select distinct(product_item_id) from vw_tmpDuplicates)) ";
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.SelectCommand.CommandTimeout = 6000;
				dataTable.Clear();
				sqlDataAdapter.Fill(dataTable);
				GridEX1.DataSource = dataTable;
				if (mobjControlList["btnMerge"] != null)
				{
					btnMerge.Enabled = true;
					GridEX1.RootTable.Columns["Merge"].Visible = true;
				}
			}
			else
			{
				empty = "select * from vw_tmpDuplicates";
				GridEX1.RootTable.Columns["Merge"].Visible = false;
				sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
				sqlDataAdapter.SelectCommand.CommandTimeout = 6000;
				dataTable.Clear();
				sqlDataAdapter.Fill(dataTable);
				GridEX1.DataSource = dataTable;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		finally
		{
			Cursor = Cursors.Default;
		}
	}

	private void RadioButton1_CheckedChanged(object sender, EventArgs e)
	{
		if (loaded)
		{
			RadioButton radioButton = (RadioButton)sender;
			if (radioButton.Checked)
			{
				LoadDuplicateProducts();
			}
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		if (GridEX1.GetCheckedRows().Length <= 0)
		{
			Interaction.MsgBox("No selected record found", MsgBoxStyle.Information);
		}
		else
		{
			if (Interaction.MsgBox("Are you sure you want to delete ?", MsgBoxStyle.YesNo | MsgBoxStyle.Question) != MsgBoxResult.Yes)
			{
				return;
			}
			SqlCommand sqlCommand = new SqlCommand();
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			SqlTransaction sqlTransaction = default(SqlTransaction);
			try
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Connection = sqlConnection;
				if (sqlConnection.State != ConnectionState.Open)
				{
					sqlConnection.Open();
				}
				GridEXRow[] rows = GridEX1.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (gridEXRow.IsChecked)
					{
						sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblConflictPrevention where product_item_id = ", gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblDefProductPrice where product_item_id = ", gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblDefProductPrice";
						log.SQLType = "Delete";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblDefProductInvLevelNBlock where product_item_id = ", gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblDefProductInvLevelNBlock";
						log.SQLType = "Delete";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblproductitem where product_item_id = ", gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblproductitem";
						log.SQLType = "delete";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlTransaction.Commit();
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
				ProjectData.ClearProjectError();
			}
			finally
			{
				LoadDuplicateProducts();
			}
		}
	}

	private void GridEX1_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		if (GridEX1.RowCount <= 0)
		{
			Interaction.MsgBox("No record found", MsgBoxStyle.Information);
		}
		else
		{
			if (Interaction.MsgBox("Are you sure you want to merge?", MsgBoxStyle.YesNo | MsgBoxStyle.Question) != MsgBoxResult.Yes)
			{
				return;
			}
			SqlCommand sqlCommand = new SqlCommand();
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			SqlTransaction sqlTransaction = default(SqlTransaction);
			try
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Connection = sqlConnection;
				if (sqlConnection.State != ConnectionState.Open)
				{
					sqlConnection.Open();
				}
				sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
				string right = Conversions.ToString(GridEX1.GetRow().Cells[2].Value);
				int num = Conversions.ToInteger(GridEX1.GetRow().Cells[1].Value);
				GridEXRow[] rows = GridEX1.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (gridEXRow.RowType == RowType.Record && Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(gridEXRow.Cells[1].Value, num, TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(gridEXRow.Cells[2].Value, right, TextCompare: false))))
					{
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblproductioninventory set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblproductioninventory";
						log.SQLType = "Update";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblsaleslineitems set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblsaleslineitems";
						log.SQLType = "Update";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblstritems set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblstritems";
						log.SQLType = "Update";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblphysicalinventoryitems set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblphysicalinventoryitems";
						log.SQLType = "Update";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblShopWastage set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblShopWastage";
						log.SQLType = "Update";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblShopWastageDetails set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblShopWastageDetails";
						log.SQLType = "Update";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
						sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblshopproductinventory  where product_item_id=", gridEXRow.Cells[1].Value));
						sqlCommand.ExecuteNonQuery();
						log.TableName = "tblshopproductinventory";
						log.SQLType = "Delete";
						log.ShopID = 0;
						log.SQL = sqlCommand.CommandText;
						UtilityDAL.BuildSQLLog(log, sqlTransaction);
					}
				}
				sqlTransaction.Commit();
				LoadDuplicateProducts();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		ModUtlGlobalFunctions.ApplyStyleSheet(MyProject.Forms.frmEmptyProducts, MyProject.Forms.frmEmptyProducts.ToString());
		MyProject.Forms.frmEmptyProducts.ShowDialog();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		if (GridEX1.GetCheckedRows().Length <= 0)
		{
			Interaction.MsgBox("No selected record found", MsgBoxStyle.Information);
		}
		else
		{
			if (Interaction.MsgBox("Are you sure you want to merge?", MsgBoxStyle.YesNo | MsgBoxStyle.Question) != MsgBoxResult.Yes)
			{
				return;
			}
			SqlCommand sqlCommand = new SqlCommand();
			SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
			SqlTransaction sqlTransaction = default(SqlTransaction);
			try
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Connection = sqlConnection;
				if (sqlConnection.State != ConnectionState.Open)
				{
					sqlConnection.Open();
				}
				sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
				string text = Conversions.ToString(GridEX1.GetRow().Cells[2].Value);
				int num = Conversions.ToInteger(GridEX1.GetRow().Cells[1].Value);
				GridEXRow[] checkedRows = GridEX1.GetCheckedRows();
				foreach (GridEXRow gridEXRow in checkedRows)
				{
					if (!Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(text, gridEXRow.Cells[2].Value, TextCompare: false))))
					{
						continue;
					}
					text = Conversions.ToString(gridEXRow.Cells[2].Value);
					num = Conversions.ToInteger(gridEXRow.Cells[1].Value);
					GridEXRow[] checkedRows2 = GridEX1.GetCheckedRows();
					foreach (GridEXRow gridEXRow2 in checkedRows2)
					{
						if (Conversions.ToBoolean(Microsoft.VisualBasic.CompilerServices.Operators.AndObject(Microsoft.VisualBasic.CompilerServices.Operators.NotObject(Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(gridEXRow2.Cells[1].Value, num, TextCompare: false)), Microsoft.VisualBasic.CompilerServices.Operators.CompareObjectEqual(gridEXRow2.Cells[2].Value, text, TextCompare: false))))
						{
							sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblproductioninventory set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow2.Cells[1].Value));
							sqlCommand.ExecuteNonQuery();
							log.TableName = "tblproductioninventory";
							log.SQLType = "Update";
							log.ShopID = 0;
							log.SQL = sqlCommand.CommandText;
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
							sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblsaleslineitems set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow2.Cells[1].Value));
							sqlCommand.ExecuteNonQuery();
							log.TableName = "tblsaleslineitems";
							log.SQLType = "Update";
							log.ShopID = 0;
							log.SQL = sqlCommand.CommandText;
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
							sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblstritems set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow2.Cells[1].Value));
							sqlCommand.ExecuteNonQuery();
							log.TableName = "tblstritems";
							log.SQLType = "Update";
							log.ShopID = 0;
							log.SQL = sqlCommand.CommandText;
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
							sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblphysicalinventoryitems set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow2.Cells[1].Value));
							sqlCommand.ExecuteNonQuery();
							log.TableName = "tblphysicalinventoryitems";
							log.SQLType = "Update";
							log.ShopID = 0;
							log.SQL = sqlCommand.CommandText;
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
							sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblShopWastage set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow2.Cells[1].Value));
							sqlCommand.ExecuteNonQuery();
							log.TableName = "tblShopWastage";
							log.SQLType = "Update";
							log.ShopID = 0;
							log.SQL = sqlCommand.CommandText;
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
							sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat("update tblShopWastageDetails set product_item_id=" + Conversions.ToString(num), " where product_item_id="), gridEXRow2.Cells[1].Value));
							sqlCommand.ExecuteNonQuery();
							log.TableName = "tblShopWastageDetails";
							log.SQLType = "Update";
							log.ShopID = 0;
							log.SQL = sqlCommand.CommandText;
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
							sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("delete from tblshopproductinventory  where product_item_id=", gridEXRow2.Cells[1].Value));
							sqlCommand.ExecuteNonQuery();
							log.TableName = "tblshopproductinventory";
							log.SQLType = "delete";
							log.ShopID = 0;
							log.SQL = sqlCommand.CommandText;
							UtilityDAL.BuildSQLLog(log, sqlTransaction);
						}
					}
				}
				sqlTransaction.Commit();
				LoadDuplicateProducts();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				sqlTransaction.Rollback();
				Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
				ProjectData.ClearProjectError();
			}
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
			ProjectData.ClearProjectError();
		}
	}

	private void TabArea_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (TabArea.SelectedIndex == 0)
			{
				btnEmptyProducts.Visible = true;
				btnMerge.Visible = true;
				btnDelete1.Visible = true;
				return;
			}
			btnEmptyProducts.Visible = false;
			btnMerge.Visible = false;
			btnDelete1.Visible = false;
			grdRecords.DataSource = GetDuplicateProducts();
			grdRecords.RetrieveStructure();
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

	private DataTable GetDuplicateProducts()
	{
		try
		{
			string empty = string.Empty;
			empty = " select item_name,product_code,product_id, 'Update' as UpdateCode from tbldefproducts where product_code in (select product_code from tbldefproducts group by product_code having count(product_code)>1 ) ";
			return new DAL.DALReports().GetDataTable(empty);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public void ApplyGridSettings()
	{
		try
		{
			grdRecords.RootTable.Columns[2].Visible = false;
			grdRecords.RootTable.Columns[1].EditType = EditType.TextBox;
			grdRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdRecords.RootTable.Columns[3].EditType = EditType.NoEdit;
			grdRecords.RootTable.Columns[3].ColumnType = ColumnType.Link;
			grdRecords.RootTable.Columns[0].Width = 200;
			grdRecords.RootTable.Columns[1].MaxLength = 50;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void grdRecords_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			if (dialogResult != DialogResult.Yes)
			{
				return;
			}
			if (CheckForDuplicateProducts())
			{
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				SqlCommand sqlCommand = new SqlCommand();
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.Connection = sqlConnection;
				if (sqlConnection.State != ConnectionState.Open)
				{
					sqlConnection.Open();
				}
				sqlTransaction = (sqlCommand.Transaction = sqlConnection.BeginTransaction());
				sqlCommand.CommandText = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat("Update tblDefProducts set Product_Code= '" + grdRecords.GetValue(1).ToString().Replace("'", "''"), "' , Product_Number= '"), grdRecords.GetValue(1).ToString().Replace("'", "''")), "' where Product_Id= "), grdRecords.GetValue(2)), ""));
				sqlCommand.ExecuteNonQuery();
				log.TableName = "tblDefProducts";
				log.SQLType = "Update";
				log.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				log.SQL = sqlCommand.CommandText;
				log.Source = "Duplicate Product Utility";
				UtilityDAL.BuildSQLLog(log, sqlTransaction);
				log.SQLType = "UPDATE";
				log.TableName = "tblDefProducts";
				log.SQL = sqlCommand.CommandText;
				log.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				log.Source = "Duplicate Product Utility";
				UtilityDAL.BuildSQLLogForWebstore(log, sqlTransaction);
				if (ModUtlVariables.gblnShowAfterUpdateMessages)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					sqlTransaction.Commit();
					DataTable dataTable = new DataTable();
					dataTable = GetDuplicateProducts();
					if (dataTable.Rows.Count > 0)
					{
						grdRecords.DataSource = GetDuplicateProducts();
						grdRecords.RetrieveStructure();
						ApplyGridSettings();
					}
					else
					{
						grdRecords.DataSource = null;
					}
				}
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrDuplicateProduct"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			throw ex2;
		}
	}

	private bool CheckForDuplicateProducts()
	{
		try
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			DataTable dataTable = new DataTable();
			string empty = string.Empty;
			empty = "select * from tblDefProducts where Product_Code= '" + grdRecords.GetValue(1).ToString() + "'";
			sqlDataAdapter = new SqlDataAdapter(empty, SQLHelper.CON_STR);
			sqlDataAdapter.Fill(dataTable);
			if (dataTable.Rows.Count > 0)
			{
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

	private void grdRecords_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), string.Empty, TextCompare: false) == 0)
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
