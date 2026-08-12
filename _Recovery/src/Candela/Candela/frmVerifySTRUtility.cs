using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmVerifySTRUtility : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabCity")]
	private TabControl _TabCity;

	[AccessedThroughProperty("TabPgCity")]
	private TabPage _TabPgCity;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("btnVerifySTR")]
	private Button _btnVerifySTR;

	[AccessedThroughProperty("txtSTRNumber")]
	private TextBox _txtSTRNumber;

	[AccessedThroughProperty("lblSTRNumber")]
	private Label _lblSTRNumber;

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

	private NameValueCollection mobjControlList;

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

	internal virtual Button btnVerifySTR
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnVerifySTR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnVerifySTR_Click;
			if (_btnVerifySTR != null)
			{
				_btnVerifySTR.Click -= value2;
			}
			_btnVerifySTR = value;
			if (_btnVerifySTR != null)
			{
				_btnVerifySTR.Click += value2;
			}
		}
	}

	internal virtual TextBox txtSTRNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSTRNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = txtSTRNumber_KeyDown;
			if (_txtSTRNumber != null)
			{
				_txtSTRNumber.KeyDown -= value2;
			}
			_txtSTRNumber = value;
			if (_txtSTRNumber != null)
			{
				_txtSTRNumber.KeyDown += value2;
			}
		}
	}

	internal virtual Label lblSTRNumber
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSTRNumber;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSTRNumber = value;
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

	[DebuggerNonUserCode]
	public frmVerifySTRUtility()
	{
		base.KeyDown += frmVerifySTRUtility_KeyDown;
		base.Load += frmVerifySTRUtility_Load;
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
		this.TabCity = new System.Windows.Forms.TabControl();
		this.TabPgCity = new System.Windows.Forms.TabPage();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnVerifySTR = new System.Windows.Forms.Button();
		this.txtSTRNumber = new System.Windows.Forms.TextBox();
		this.lblSTRNumber = new System.Windows.Forms.Label();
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
		this.TabCity.SuspendLayout();
		this.TabPgCity.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabCity.Controls.Add(this.TabPgCity);
		System.Windows.Forms.TabControl tabCity = this.TabCity;
		System.Drawing.Point location = new System.Drawing.Point(2, 1);
		tabCity.Location = location;
		System.Windows.Forms.TabControl tabCity2 = this.TabCity;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabCity2.Margin = margin;
		this.TabCity.Name = "TabCity";
		System.Windows.Forms.TabControl tabCity3 = this.TabCity;
		location = new System.Drawing.Point(0, 0);
		tabCity3.Padding = location;
		this.TabCity.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabCity4 = this.TabCity;
		System.Drawing.Size size = new System.Drawing.Size(1028, 556);
		tabCity4.Size = size;
		this.TabCity.TabIndex = 1;
		this.TabPgCity.Controls.Add(this.grdAllRecords);
		this.TabPgCity.Controls.Add(this.GroupBox2);
		this.TabPgCity.Controls.Add(this.UiCtrlGridBar1);
		this.TabPgCity.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgCity = this.TabPgCity;
		location = new System.Drawing.Point(4, 22);
		tabPgCity.Location = location;
		System.Windows.Forms.TabPage tabPgCity2 = this.TabPgCity;
		margin = new System.Windows.Forms.Padding(0);
		tabPgCity2.Margin = margin;
		this.TabPgCity.Name = "TabPgCity";
		System.Windows.Forms.TabPage tabPgCity3 = this.TabPgCity;
		size = new System.Drawing.Size(1020, 530);
		tabPgCity3.Size = size;
		this.TabPgCity.TabIndex = 0;
		this.TabPgCity.Text = "STR Verify Utility";
		this.TabPgCity.UseVisualStyleBackColor = true;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(5, 104);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(999, 415);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(4, 243);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 281);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(3, 68);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 3;
		this.UiCtrlGridBar1.TabStop = false;
		this.GroupBox1.Controls.Add(this.GroupBox3);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 63);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox3.Controls.Add(this.btnVerifySTR);
		this.GroupBox3.Controls.Add(this.txtSTRNumber);
		this.GroupBox3.Controls.Add(this.lblSTRNumber);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(8, 2);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(412, 54);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 3;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "STR Number ";
		System.Windows.Forms.Button button = this.btnVerifySTR;
		location = new System.Drawing.Point(307, 17);
		button.Location = location;
		this.btnVerifySTR.Name = "btnVerifySTR";
		System.Windows.Forms.Button button2 = this.btnVerifySTR;
		size = new System.Drawing.Size(96, 23);
		button2.Size = size;
		this.btnVerifySTR.TabIndex = 5;
		this.btnVerifySTR.Text = "Verify STR Data";
		this.btnVerifySTR.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtSTRNumber;
		location = new System.Drawing.Point(86, 20);
		textBox.Location = location;
		this.txtSTRNumber.MaxLength = 50;
		this.txtSTRNumber.Name = "txtSTRNumber";
		this.txtSTRNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
		System.Windows.Forms.TextBox textBox2 = this.txtSTRNumber;
		size = new System.Drawing.Size(208, 20);
		textBox2.Size = size;
		this.txtSTRNumber.TabIndex = 4;
		this.txtSTRNumber.Tag = "IsRequired";
		System.Windows.Forms.Label label = this.lblSTRNumber;
		location = new System.Drawing.Point(5, 22);
		label.Location = location;
		this.lblSTRNumber.Name = "lblSTRNumber";
		System.Windows.Forms.Label label2 = this.lblSTRNumber;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblSTRNumber.TabIndex = 3;
		this.lblSTRNumber.Text = "STR Number";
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
		location = new System.Drawing.Point(2, 557);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1024, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 609);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabCity);
		this.Name = "frmVerifySTRUtility";
		this.Text = "STR Verify Utility";
		this.TabCity.ResumeLayout(false);
		this.TabPgCity.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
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

	private void frmVerifySTRUtility_KeyDown(object sender, KeyEventArgs e)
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
			throw ex2;
		}
	}

	private void frmVerifySTRUtility_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			KeyPreview = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void btnVerifySTR_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtSTRNumber.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Value Required");
				txtSTRNumber.Focus();
				return;
			}
			if (!Versioned.IsNumeric(txtSTRNumber.Text))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Numeric Value Required");
				txtSTRNumber.Text = string.Empty;
				txtSTRNumber.Focus();
				return;
			}
			DataTable dataTable = new DataTable("VerifySTR");
			DataColumn dataColumn = new DataColumn("STR Info");
			dataColumn.DataType = Type.GetType("System.String");
			DataColumn dataColumn2 = new DataColumn("STR Status");
			dataColumn2.DataType = Type.GetType("System.String");
			dataTable.Columns.Add(dataColumn);
			dataTable.Columns.Add(dataColumn2);
			string strSql = "select * from tblstrs where str_number=" + txtSTRNumber.Text + "";
			DataRow dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow2 = dataTable.NewRow();
			if (dataRow != null)
			{
				strSql = "select * from tblstrMaster where str_master_id=(select str_master_id from tblstrs where str_number=" + txtSTRNumber.Text + ")";
				dataRow = new DALReports().ReturnDataRow(strSql);
				if (dataRow != null)
				{
					dataRow2["STR Info"] = "STR Master info";
					dataRow2["STR Status"] = "OK";
				}
				else
				{
					dataRow2["STR Info"] = "STR Master info";
					dataRow2["STR Status"] = "Not exist";
				}
			}
			else
			{
				dataRow2["STR Info"] = "STR Master info";
				dataRow2["STR Status"] = "Not exist";
			}
			dataTable.Rows.Add(dataRow2);
			strSql = "SELECT     tblStrItems.str_item_id, tblStrItems.str_id, tblStrItems.carton_no, tblStrItems.str_quantity, tblStrItems.dispatch_quantity, tblStrItems.receive_quantity,  tblStrItems.Product_Item_ID, tblStrItems.Dispatch_Shop_ID, tblStrItems.Receive_Shop_ID, tblStrItems.product_price, tblStrItems.cost_price,  tblStrItems.Net_Dispatch_qty, tblStrItems.SourceShop_Exch_Rate, tblStrItems.DestinationShop_Exch_Rate  FROM         tblStrItems INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id  WHERE     (tblStrItems.str_id =  (SELECT     str_id  FROM          tblStrs AS tblStrs_1  WHERE      (str_number = " + txtSTRNumber.Text + "))) ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow3 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow3["STR Info"] = "STR Detail info";
				dataRow3["STR Status"] = "Ok";
			}
			else
			{
				dataRow3["STR Info"] = "STR Detail info";
				dataRow3["STR Status"] = "Not exist";
			}
			dataTable.Rows.Add(dataRow3);
			strSql = "SELECT     count(*) contSTRItem  FROM         tblStrItems INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id  WHERE     (tblStrItems.str_id =  (SELECT     str_id  FROM          tblStrs AS tblStrs_1  WHERE      (str_number = " + txtSTRNumber.Text + "))) ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow4 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow4["STR Info"] = "STR items count";
				dataRow4["STR Status"] = RuntimeHelpers.GetObjectValue(dataRow["contSTRItem"]);
			}
			else
			{
				dataRow4["STR Info"] = "STR items count";
				dataRow4["STR Status"] = "Not exist";
			}
			dataTable.Rows.Add(dataRow4);
			strSql = "SELECT     COUNT(*) AS CountOfSTR  FROM         tblStrItems INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID  WHERE     (tblStrItems.str_id =  (SELECT     str_id  FROM          tblStrs AS tblStrs_1  WHERE      (str_number = " + txtSTRNumber.Text + "))) ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			int num = Conversions.ToInteger(dataRow["CountOfSTR"]);
			DataRow dataRow5 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow5["STR Info"] = "Product Item Count";
				dataRow5["STR Status"] = RuntimeHelpers.GetObjectValue(dataRow["CountOfSTR"]);
			}
			else
			{
				dataRow5["STR Info"] = "Product Item Count";
				dataRow5["STR Status"] = "Not exist";
			}
			dataTable.Rows.Add(dataRow5);
			strSql = "SELECT     count(*) as Cont  FROM         tblStrs INNER JOIN  tblStrItems ON tblStrs.str_id = tblStrItems.str_id INNER JOIN  tblDefProductPrice ON tblStrItems.Product_Item_ID = tblDefProductPrice.product_item_id  where end_date is NULL and tblstrs.str_number= " + txtSTRNumber.Text + " ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow6 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow6["STR Info"] = "Product Item Price info";
				dataRow6["STR Status"] = RuntimeHelpers.GetObjectValue(dataRow["Cont"]);
			}
			else
			{
				dataRow6["STR Info"] = "Product Item Price info";
				dataRow6["STR Status"] = "Not exist";
			}
			dataTable.Rows.Add(dataRow6);
			strSql = "SELECT     COUNT(*) AS contSize  FROM         tblStrItems INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefSizes ON tblProductItem.Size_ID = tblDefSizes.size_id  WHERE     (tblStrItems.str_id =  (SELECT     str_id  FROM          tblStrs AS tblStrs_1  WHERE      (str_number = " + txtSTRNumber.Text + "))) ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow7 = dataTable.NewRow();
			if (Operators.ConditionalCompareObjectEqual(dataRow["contSize"], num, TextCompare: false))
			{
				dataRow7["STR Info"] = "Size Master Table Info";
				dataRow7["STR Status"] = "OK";
			}
			else
			{
				dataRow7["STR Info"] = "Size Master Table Info";
				dataRow7["STR Status"] = "Not exist";
			}
			dataTable.Rows.Add(dataRow7);
			strSql = " SELECT count(*) as contSize  FROM         tblStrItems INNER JOIN  tblStrs ON tblStrItems.str_id = tblStrs.str_id INNER JOIN  tblProductItem ON tblStrItems.Product_Item_ID = tblProductItem.Product_Item_ID INNER JOIN  tblDefCombinitions ON tblProductItem.Combinition_id = tblDefCombinitions.combinition_id  WHERE     (tblStrItems.str_id =  (SELECT     str_id  FROM          tblStrs AS tblStrs_1  WHERE      (str_number = " + txtSTRNumber.Text + "))) ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow8 = dataTable.NewRow();
			if (Operators.ConditionalCompareObjectEqual(dataRow["contSize"], num, TextCompare: false))
			{
				dataRow8["STR Info"] = "Color Master table Info";
				dataRow8["STR Status"] = "OK";
			}
			else
			{
				dataRow8["STR Info"] = "Color Master table Info";
				dataRow8["STR Status"] = "Not exist";
			}
			dataTable.Rows.Add(dataRow8);
			strSql = " select str_Status from tblstrs where str_number=" + txtSTRNumber.Text + " ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow9 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow9["STR Info"] = "STR Status";
				dataRow9["STR Status"] = RuntimeHelpers.GetObjectValue(dataRow["str_Status"]);
			}
			else
			{
				dataRow9["STR Info"] = "STR Status";
				dataRow9["STR Status"] = "Not exist";
			}
			dataTable.Rows.Add(dataRow9);
			strSql = "select shop_name from tbldefshops where shop_id=(select dispatch_shop_id from tblstrs where str_number= " + txtSTRNumber.Text + ") ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow10 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow10["STR Info"] = "Dispatch Shop Name";
				dataRow10["STR Status"] = RuntimeHelpers.GetObjectValue(dataRow["shop_name"]);
			}
			else
			{
				dataRow10["STR Info"] = "Dispatch Shop Name";
				dataRow10["STR Status"] = "Shop does not exist";
			}
			dataTable.Rows.Add(dataRow10);
			strSql = "select shop_name from tbldefshops where shop_id=(select receive_shop_id from tblstrs where str_number=" + txtSTRNumber.Text + ") ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow11 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow11["STR Info"] = "Receive shop name";
				dataRow11["STR Status"] = RuntimeHelpers.GetObjectValue(dataRow["shop_name"]);
			}
			else
			{
				dataRow11["STR Info"] = "Receive shop name";
				dataRow11["STR Status"] = "Shop does not exist";
			}
			dataTable.Rows.Add(dataRow11);
			strSql = " select case when isreplecatedshop=0 then 'Off' else 'On' end as Status from tbldefshops where shop_id=(select dispatch_shop_id from tblstrs where str_number=" + txtSTRNumber.Text + ") ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow12 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow12["STR Info"] = "Dispatch Shop Replication Status";
				dataRow12["STR Status"] = RuntimeHelpers.GetObjectValue(dataRow["Status"]);
			}
			else
			{
				dataRow12["STR Info"] = "Dispatch Shop Replication Status";
				dataRow12["STR Status"] = "Shop does not exist";
			}
			dataTable.Rows.Add(dataRow12);
			strSql = "select case when isreplecatedshop=0 then 'Off' else 'On' end as status from tbldefshops where shop_id=(select receive_shop_id from tblstrs where str_number=" + txtSTRNumber.Text + ") ";
			dataRow = new DALReports().ReturnDataRow(strSql);
			DataRow dataRow13 = dataTable.NewRow();
			if (dataRow != null)
			{
				dataRow13["STR Info"] = "Receive Shop Replication Status";
				dataRow13["STR Status"] = RuntimeHelpers.GetObjectValue(dataRow["status"]);
			}
			else
			{
				dataRow13["STR Info"] = "Receive Shop Replication Status";
				dataRow13["STR Status"] = "Shop does not exist";
			}
			dataTable.Rows.Add(dataRow13);
			grdAllRecords.DataSource = dataTable;
			grdAllRecords.RetrieveStructure();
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

	private void txtSTRNumber_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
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
