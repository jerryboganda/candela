using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmWebstoreDeployment : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GridEX1")]
	private GridEX _GridEX1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grpProgress")]
	private GroupBox _grpProgress;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("grdEmail")]
	private GridEX _grdEmail;

	[AccessedThroughProperty("TabWebstore")]
	private TabControl _TabWebstore;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	private string scriptsPath;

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

	internal virtual GroupBox grpProgress
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpProgress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpProgress = value;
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

	internal virtual ProgressBar ProgressBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar1 = value;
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

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual GridEX grdEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			ColumnActionEventHandler value2 = grdEmail_LinkClicked;
			if (_grdEmail != null)
			{
				_grdEmail.LinkClicked -= value2;
			}
			_grdEmail = value;
			if (_grdEmail != null)
			{
				_grdEmail.LinkClicked += value2;
			}
		}
	}

	internal virtual TabControl TabWebstore
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabWebstore;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabWebstore = value;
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

	[DebuggerNonUserCode]
	public frmWebstoreDeployment()
	{
		base.Load += frmWebstoreDeployment_Load;
		base.Resize += frmWebstoreDeployment_Resize;
		base.InputLanguageChanging += frmWebstoreDeployment_InputLanguageChanging;
		base.KeyDown += frmWebstoreDeployment_KeyDown;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmWebstoreDeployment));
		this.GridEX1 = new Janus.Windows.GridEX.GridEX();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.grdEmail = new Janus.Windows.GridEX.GridEX();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Button1 = new System.Windows.Forms.Button();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.grpProgress = new System.Windows.Forms.GroupBox();
		this.ProgressBar1 = new System.Windows.Forms.ProgressBar();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.TabWebstore = new System.Windows.Forms.TabControl();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		((System.ComponentModel.ISupportInitialize)this.GridEX1).BeginInit();
		this.TabPage1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdEmail).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.grpProgress.SuspendLayout();
		this.TabWebstore.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		Janus.Windows.GridEX.GridEX gridEX = this.GridEX1;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		gridEX.Location = location;
		this.GridEX1.Name = "GridEX1";
		Janus.Windows.GridEX.GridEX gridEX2 = this.GridEX1;
		System.Drawing.Size size = new System.Drawing.Size(400, 376);
		gridEX2.Size = size;
		this.GridEX1.TabIndex = 0;
		this.TabPage1.Controls.Add(this.grpProgress);
		this.TabPage1.Controls.Add(this.GroupBox1);
		this.TabPage1.Controls.Add(this.grdEmail);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabPage2.Margin = margin;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 535);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "WebStore Deployment";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.grdEmail.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdEmail.AutomaticSort = false;
		gridEXLayout.LayoutString = resources.GetString("grdEmail_DesignTimeLayout.LayoutString");
		this.grdEmail.DesignTimeLayout = gridEXLayout;
		this.grdEmail.EmptyRows = true;
		this.grdEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdEmail.GroupByBoxVisible = false;
		this.grdEmail.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdEmail;
		location = new System.Drawing.Point(7, 60);
		gridEX3.Location = location;
		this.grdEmail.Name = "grdEmail";
		this.grdEmail.RecordNavigator = true;
		this.grdEmail.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdEmail;
		size = new System.Drawing.Size(1006, 435);
		gridEX4.Size = size;
		this.grdEmail.TabIndex = 12;
		this.grdEmail.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdEmail.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.grdEmail.VisualStyle = Janus.Windows.GridEX.VisualStyle.Office2003;
		this.GroupBox1.Controls.Add(this.TextBox1);
		this.GroupBox1.Controls.Add(this.Button1);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(62, 3);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(297, 51);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 15;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Change Folder";
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(249, 19);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(27, 20);
		button2.Size = size;
		this.Button1.TabIndex = 13;
		this.Button1.Text = "...";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.TextBox1;
		location = new System.Drawing.Point(31, 19);
		textBox.Location = location;
		this.TextBox1.Name = "TextBox1";
		System.Windows.Forms.TextBox textBox2 = this.TextBox1;
		size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.TextBox1.TabIndex = 14;
		this.TextBox1.Tag = "ReadOnly";
		this.grpProgress.Controls.Add(this.Label2);
		this.grpProgress.Controls.Add(this.Label1);
		this.grpProgress.Controls.Add(this.ProgressBar1);
		System.Windows.Forms.GroupBox groupBox3 = this.grpProgress;
		location = new System.Drawing.Point(282, 200);
		groupBox3.Location = location;
		this.grpProgress.Name = "grpProgress";
		System.Windows.Forms.GroupBox groupBox4 = this.grpProgress;
		size = new System.Drawing.Size(308, 72);
		groupBox4.Size = size;
		this.grpProgress.TabIndex = 17;
		this.grpProgress.TabStop = false;
		this.grpProgress.Text = "Updating...";
		this.grpProgress.Visible = false;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar1;
		location = new System.Drawing.Point(38, 19);
		progressBar.Location = location;
		this.ProgressBar1.Name = "ProgressBar1";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar1;
		size = new System.Drawing.Size(251, 23);
		progressBar2.Size = size;
		this.ProgressBar1.TabIndex = 16;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(38, 45);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(0, 13);
		label2.Size = size;
		this.Label1.TabIndex = 17;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(93, 45);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(0, 13);
		label4.Size = size;
		this.Label2.TabIndex = 18;
		this.TabWebstore.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabWebstore = this.TabWebstore;
		location = new System.Drawing.Point(0, 0);
		tabWebstore.Location = location;
		System.Windows.Forms.TabControl tabWebstore2 = this.TabWebstore;
		margin = new System.Windows.Forms.Padding(0);
		tabWebstore2.Margin = margin;
		this.TabWebstore.Name = "TabWebstore";
		System.Windows.Forms.TabControl tabWebstore3 = this.TabWebstore;
		location = new System.Drawing.Point(0, 0);
		tabWebstore3.Padding = location;
		this.TabWebstore.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabWebstore4 = this.TabWebstore;
		size = new System.Drawing.Size(1028, 561);
		tabWebstore4.Size = size;
		this.TabWebstore.TabIndex = 0;
		System.Windows.Forms.Button button3 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button3.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button4 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 4;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button7.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button8 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button9.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button10 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button15 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button15.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button16 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button17.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button18 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button19.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button20 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button21.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button22 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnExit.TabIndex = 5;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 538);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 15;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 746);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabWebstore);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmWebstoreDeployment";
		this.Text = "Webstore Deployment";
		this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
		((System.ComponentModel.ISupportInitialize)this.GridEX1).EndInit();
		this.TabPage1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdEmail).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpProgress.ResumeLayout(false);
		this.grpProgress.PerformLayout();
		this.TabWebstore.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmWebstoreDeployment_InputLanguageChanging(object sender, InputLanguageChangingEventArgs e)
	{
		e.Cancel = true;
	}

	private void frmWebstoreDeployment_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control & (e.KeyCode == Keys.X))
		{
			if (btnExit.Enabled)
			{
				EventArgs e2 = new EventArgs();
				btnExit_Click(btnExit, e2);
			}
		}
		else if ((e.Control & (e.KeyCode == Keys.U)) && btnUpdate.Enabled)
		{
			Update();
		}
	}

	private void frmWebstoreDeployment_Load(object sender, EventArgs e)
	{
		btnFirst.Enabled = false;
		btnPrevious.Enabled = false;
		btnNext.Enabled = false;
		btnLast.Enabled = false;
		btnNew.Enabled = false;
		btnSave.Enabled = false;
		btnDelete.Enabled = false;
		btnCancel.Enabled = false;
		btnUpdate.Visible = true;
		grdEmail.Visible = false;
		btnUpdate.Focus();
		scriptsPath = ModUtlVariables.gstrReportPath.Substring(0, ModUtlVariables.gstrReportPath.LastIndexOf("\\"));
		TextBox1.Text = scriptsPath + "\\webstore Scripts";
	}

	private void frmWebstoreDeployment_Resize(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Maximized;
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.RootFolder = Environment.SpecialFolder.Desktop;
		folderBrowserDialog.ShowNewFolderButton = false;
		DialogResult dialogResult = folderBrowserDialog.ShowDialog();
		if (dialogResult == DialogResult.OK)
		{
			TextBox1.Text = folderBrowserDialog.SelectedPath;
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		Update();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void grdEmail_LinkClicked(object sender, ColumnActionEventArgs e)
	{
		if ((Operators.CompareString(grdEmail.CurrentRow.Cells[2].Text, "Error", TextCompare: false) == 0) | (Operators.CompareString(grdEmail.CurrentRow.Cells[1].Text, "Not Found.", TextCompare: false) == 0))
		{
			ModUtlGlobalFunctions.ShowErrorMessage(grdEmail.CurrentRow.Cells[3].Text);
		}
		else if (!((Operators.CompareString(grdEmail.CurrentRow.Cells[2].Text, "", TextCompare: false) == 0) | (Operators.CompareString(grdEmail.CurrentRow.Cells[1].Text, "", TextCompare: false) == 0)))
		{
			ModUtlGlobalFunctions.ShowInformationMessage(grdEmail.CurrentRow.Cells[3].Text);
		}
	}

	private void Bind()
	{
		try
		{
			DataSet dataSet = new DataSet();
			dataSet.ReadXml(scriptsPath + "\\webstore Scripts\\webstoreDeploymentScriptsList.xml");
			GridEX gridEX = grdEmail;
			gridEX.DataSource = dataSet;
			gridEX.DataMember = "File";
			gridEX = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private bool VarifyFiles()
	{
		try
		{
			grpProgress.Visible = true;
			ProgressBar1.Maximum = grdEmail.GetRows().Length;
			grpProgress.Text = "Checking Files...";
			grpProgress.BringToFront();
			grpProgress.Visible = true;
			string text = "";
			bool result = true;
			GridEXRow[] rows = grdEmail.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				grdEmail.MoveTo(gridEXRow);
				gridEXRow.BeginEdit();
				text = TextBox1.Text.Trim() + "\\" + gridEXRow.Cells[0].Text.Trim();
				if (File.Exists(text))
				{
					gridEXRow.Cells[1].Value = "Varified";
					gridEXRow.Cells[3].Value = "File is available";
				}
				else
				{
					gridEXRow.Cells[1].Value = "Not Found.";
					gridEXRow.Cells[3].Value = "File does not exist in this folder.";
					result = false;
				}
				gridEXRow.EndEdit();
				if (ProgressBar1.Maximum > ProgressBar1.Value)
				{
					ProgressBar1.Value = checked(ProgressBar1.Value + 1);
				}
				Application.DoEvents();
			}
			grpProgress.Visible = false;
			grpProgress.SendToBack();
			ProgressBar1.Value = 0;
			grdEmail.MoveFirst();
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	public bool Update(string Condition = "")
	{
		Bind();
		grdEmail.Visible = true;
		if (VarifyFiles())
		{
			DALReports dALReports = new DALReports();
			ProgressBar1.Maximum = grdEmail.GetRows().Length;
			grpProgress.Text = "Executing Scripts...";
			grpProgress.BringToFront();
			grpProgress.Visible = true;
			Label1.Text = "Executing";
			GridEXRow[] rows = grdEmail.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				string fileName = TextBox1.Text.Trim() + "\\" + gridEXRow.Cells[0].Text.Trim();
				Label2.Text = gridEXRow.Cells[0].Text;
				FileInfo fileInfo = new FileInfo(fileName);
				string strSql = fileInfo.OpenText().ReadToEnd();
				gridEXRow.BeginEdit();
				try
				{
					if (dALReports.ExecuteQuery(strSql))
					{
						gridEXRow.Cells[2].Value = "Complete";
						gridEXRow.Cells[3].Value = "Executed successfully";
					}
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					gridEXRow.Cells[2].Value = "Error";
					gridEXRow.Cells[3].Value = ex2.Message.ToString();
					grdEmail.MoveTo(gridEXRow);
					ModUtlGlobalFunctions.ShowErrorMessage("Click on the error link to view error detail");
					gridEXRow.EndEdit();
					btnUpdate.Enabled = true;
					ProjectData.ClearProjectError();
					break;
				}
				gridEXRow.EndEdit();
				grdEmail.MoveTo(gridEXRow);
				if (ProgressBar1.Maximum > ProgressBar1.Value)
				{
					ProgressBar1.Value = checked(ProgressBar1.Value + 1);
				}
				Application.DoEvents();
			}
			grpProgress.Visible = false;
			grpProgress.SendToBack();
			ProgressBar1.Value = 0;
			Label1.Text = "";
			Label2.Text = "";
			grdEmail.MoveFirst();
			ModUtlGlobalFunctions.ShowInformationMessage("Database updated successfully.");
		}
		else
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Some files not found please make sure the availability.");
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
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
}
