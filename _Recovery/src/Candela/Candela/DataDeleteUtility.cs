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
using Candela.HOWebService;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class DataDeleteUtility : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("dtpDeleteUpTo")]
	private DateTimePicker _dtpDeleteUpTo;

	[AccessedThroughProperty("chkSQL")]
	private CheckBox _chkSQL;

	[AccessedThroughProperty("chkActivity")]
	private CheckBox _chkActivity;

	[AccessedThroughProperty("GroupBox8")]
	private GroupBox _GroupBox8;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ListItem")]
	private ListBox _ListItem;

	[AccessedThroughProperty("btnSelectAll")]
	private Button _btnSelectAll;

	[AccessedThroughProperty("btnInverse")]
	private Button _btnInverse;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnFiles")]
	private Button _btnFiles;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	private NameValueCollection mobjControlList;

	internal virtual Label lblTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTitle = value;
		}
	}

	internal virtual DateTimePicker dtpDeleteUpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpDeleteUpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpDeleteUpTo = value;
		}
	}

	internal virtual CheckBox chkSQL
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSQL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkSQL = value;
		}
	}

	internal virtual CheckBox chkActivity
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkActivity;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkActivity = value;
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
			EventHandler value2 = btnDelete_Click;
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

	internal virtual ListBox ListItem
	{
		[DebuggerNonUserCode]
		get
		{
			return _ListItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ListItem = value;
		}
	}

	internal virtual Button btnSelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSelectAll_Click;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click -= value2;
			}
			_btnSelectAll = value;
			if (_btnSelectAll != null)
			{
				_btnSelectAll.Click += value2;
			}
		}
	}

	internal virtual Button btnInverse
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnInverse;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnInverse_Click;
			if (_btnInverse != null)
			{
				_btnInverse.Click -= value2;
			}
			_btnInverse = value;
			if (_btnInverse != null)
			{
				_btnInverse.Click += value2;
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

	internal virtual Button btnFiles
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFiles_Click;
			if (_btnFiles != null)
			{
				_btnFiles.Click -= value2;
			}
			_btnFiles = value;
			if (_btnFiles != null)
			{
				_btnFiles.Click += value2;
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

	[DebuggerNonUserCode]
	public DataDeleteUtility()
	{
		base.KeyDown += DataDeleteUtility_KeyDown;
		base.Load += DataDeleteUtility_Load;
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
		this.lblTitle = new System.Windows.Forms.Label();
		this.dtpDeleteUpTo = new System.Windows.Forms.DateTimePicker();
		this.chkSQL = new System.Windows.Forms.CheckBox();
		this.chkActivity = new System.Windows.Forms.CheckBox();
		this.GroupBox8 = new System.Windows.Forms.GroupBox();
		this.Label2 = new System.Windows.Forms.Label();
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
		this.Label1 = new System.Windows.Forms.Label();
		this.ListItem = new System.Windows.Forms.ListBox();
		this.btnSelectAll = new System.Windows.Forms.Button();
		this.btnInverse = new System.Windows.Forms.Button();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnFiles = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.GroupBox8.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.SuspendLayout();
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.AutoSize = true;
		this.lblTitle.BackColor = System.Drawing.Color.Transparent;
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(8, 9);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(349, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 11;
		this.lblTitle.Text = "Data Deletion Utility for Data Transfer";
		this.dtpDeleteUpTo.CustomFormat = "dd-MMM-yyyy";
		this.dtpDeleteUpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpDeleteUpTo;
		location = new System.Drawing.Point(115, 29);
		dateTimePicker.Location = location;
		this.dtpDeleteUpTo.Name = "dtpDeleteUpTo";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpDeleteUpTo;
		size = new System.Drawing.Size(108, 20);
		dateTimePicker2.Size = size;
		this.dtpDeleteUpTo.TabIndex = 1;
		this.chkSQL.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkSQL;
		location = new System.Drawing.Point(12, 56);
		checkBox.Location = location;
		this.chkSQL.Name = "chkSQL";
		System.Windows.Forms.CheckBox checkBox2 = this.chkSQL;
		size = new System.Drawing.Size(102, 17);
		checkBox2.Size = size;
		this.chkSQL.TabIndex = 2;
		this.chkSQL.Text = "Delete SQL Log";
		this.chkSQL.UseVisualStyleBackColor = true;
		this.chkActivity.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkActivity;
		location = new System.Drawing.Point(12, 79);
		checkBox3.Location = location;
		this.chkActivity.Name = "chkActivity";
		System.Windows.Forms.CheckBox checkBox4 = this.chkActivity;
		size = new System.Drawing.Size(115, 17);
		checkBox4.Size = size;
		this.chkActivity.TabIndex = 3;
		this.chkActivity.Text = "Delete Activity Log";
		this.chkActivity.UseVisualStyleBackColor = true;
		this.GroupBox8.Controls.Add(this.Label2);
		this.GroupBox8.Controls.Add(this.chkActivity);
		this.GroupBox8.Controls.Add(this.dtpDeleteUpTo);
		this.GroupBox8.Controls.Add(this.chkSQL);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox8;
		location = new System.Drawing.Point(16, 18);
		groupBox.Location = location;
		this.GroupBox8.Name = "GroupBox8";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox8;
		size = new System.Drawing.Size(240, 115);
		groupBox2.Size = size;
		this.GroupBox8.TabIndex = 0;
		this.GroupBox8.TabStop = false;
		this.GroupBox8.Text = "Datalog Deletion Criteria";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(9, 29);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(71, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Delete Up To";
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
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1026, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 9;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(969, 1);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 1);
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
		location = new System.Drawing.Point(565, 1);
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
		location = new System.Drawing.Point(66, 1);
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
		location = new System.Drawing.Point(511, 1);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 10;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 1);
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
		location = new System.Drawing.Point(457, 1);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 1);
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
		location = new System.Drawing.Point(403, 1);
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
		location = new System.Drawing.Point(349, 1);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(20, 20);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(62, 13);
		label6.Size = size;
		this.Label1.TabIndex = 79;
		this.Label1.Text = "Shop Info";
		this.ListItem.FormattingEnabled = true;
		System.Windows.Forms.ListBox listItem = this.ListItem;
		location = new System.Drawing.Point(23, 36);
		listItem.Location = location;
		this.ListItem.Name = "ListItem";
		this.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		System.Windows.Forms.ListBox listItem2 = this.ListItem;
		size = new System.Drawing.Size(178, 290);
		listItem2.Size = size;
		this.ListItem.TabIndex = 5;
		this.btnSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this.btnSelectAll;
		location = new System.Drawing.Point(204, 36);
		button21.Location = location;
		System.Windows.Forms.Button button22 = this.btnSelectAll;
		margin = new System.Windows.Forms.Padding(0);
		button22.Margin = margin;
		this.btnSelectAll.Name = "btnSelectAll";
		System.Windows.Forms.Button button23 = this.btnSelectAll;
		size = new System.Drawing.Size(20, 22);
		button23.Size = size;
		this.btnSelectAll.TabIndex = 6;
		this.btnSelectAll.Tag = "";
		this.btnSelectAll.Text = "A";
		this.btnSelectAll.UseVisualStyleBackColor = true;
		this.btnInverse.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button24 = this.btnInverse;
		location = new System.Drawing.Point(204, 61);
		button24.Location = location;
		System.Windows.Forms.Button button25 = this.btnInverse;
		margin = new System.Windows.Forms.Padding(0);
		button25.Margin = margin;
		this.btnInverse.Name = "btnInverse";
		System.Windows.Forms.Button button26 = this.btnInverse;
		size = new System.Drawing.Size(20, 22);
		button26.Size = size;
		this.btnInverse.TabIndex = 7;
		this.btnInverse.Tag = "";
		this.btnInverse.Text = "I";
		this.btnInverse.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.btnInverse);
		this.GroupBox1.Controls.Add(this.btnSelectAll);
		this.GroupBox1.Controls.Add(this.ListItem);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(277, 18);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(228, 352);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 4;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Delete Files for Selected Shop(s)";
		this.GroupBox1.Visible = false;
		this.btnFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this.btnFiles;
		location = new System.Drawing.Point(349, 376);
		button27.Location = location;
		this.btnFiles.Name = "btnFiles";
		System.Windows.Forms.Button button28 = this.btnFiles;
		size = new System.Drawing.Size(100, 23);
		button28.Size = size;
		this.btnFiles.TabIndex = 8;
		this.btnFiles.Text = "Delete Files";
		this.btnFiles.UseVisualStyleBackColor = true;
		this.btnFiles.Visible = false;
		this.Panel2.BackColor = System.Drawing.SystemColors.ActiveBorder;
		this.Panel2.Controls.Add(this.btnFiles);
		this.Panel2.Controls.Add(this.GroupBox8);
		this.Panel2.Controls.Add(this.GroupBox1);
		System.Windows.Forms.Panel panel4 = this.Panel2;
		location = new System.Drawing.Point(0, 43);
		panel4.Location = location;
		System.Windows.Forms.Panel panel5 = this.Panel2;
		margin = new System.Windows.Forms.Padding(0);
		panel5.Margin = margin;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel6 = this.Panel2;
		size = new System.Drawing.Size(1026, 493);
		panel6.Size = size;
		this.Panel2.TabIndex = 12;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1027, 593);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.Panel2);
		this.KeyPreview = true;
		this.Name = "DataDeleteUtility";
		this.Text = "Data Deletion Utility for Data Transfer";
		this.GroupBox8.ResumeLayout(false);
		this.GroupBox8.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				ModUtlGlobalFunctions.ShowProgressBar("Deleting logs", this);
				DeleteFromDatalog();
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	public object DeleteFromDatalog()
	{
		try
		{
			string text = "";
			long num = 0L;
			if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3"))
			{
				text = "Shop";
				Service service = new Service();
				try
				{
					num = service.GetMaxTransferedID(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					num = 0L;
					ProjectData.ClearProjectError();
				}
			}
			else
			{
				text = "HO";
			}
			string commandText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("exec usp_Dsync_DeleteLogs '" + Strings.Format(dtpDeleteUpTo.Value.Date, "yyyy-MM-dd"), " 23:59:59.999', "), Interaction.IIf(chkSQL.Checked, 1, 0)), ", "), Interaction.IIf(chkActivity.Checked, 1, 0)), ", '"), text), "', "), num));
			SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		object result = default(object);
		return result;
	}

	private void FillShopList()
	{
		try
		{
			string strSql = "select shop_id,shop_code,shop_name from tbldefshops where IsReplecatedShop=1 order by shop_name asc";
			DataTable dataTable = new DataTable();
			dataTable = new DALReports().GetDataTable(strSql);
			ListItem.DataSource = dataTable;
			ListItem.DisplayMember = "shop_name";
			ListItem.ValueMember = "shop_code";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void DataDeleteUtility_KeyDown(object sender, KeyEventArgs e)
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
			else if ((e.Control & (e.KeyCode == Keys.D)) && btnDelete.Enabled)
			{
				btnDelete_Click(this, null);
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

	private void DataDeleteUtility_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			dtpDeleteUpTo.Value = dtpDeleteUpTo.Value.AddMonths(-1);
			btnFiles.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
			if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType == Conversions.ToDouble("3"))
			{
				Button button = btnFiles;
				Point location = new Point(16, 190);
				button.Location = location;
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
			dtpDeleteUpTo.Enabled = false;
			btnCancel.Enabled = false;
			btnFirst.Enabled = false;
			btnLast.Enabled = false;
			btnNext.Enabled = false;
			btnPrevious.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnNew.Enabled = false;
			if (mobjControlList["btnDelete"] == null)
			{
				btnDelete.Enabled = false;
			}
			else
			{
				btnDelete.Enabled = true;
			}
			if (mobjControlList["btnFiles"] == null)
			{
				btnFiles.Enabled = false;
			}
			else
			{
				btnFiles.Enabled = true;
			}
			if (mobjControlList["chkActivity"] == null)
			{
				chkActivity.Enabled = false;
			}
			else
			{
				chkActivity.Enabled = true;
			}
			if (mobjControlList["chkSQL"] == null)
			{
				chkSQL.Enabled = false;
			}
			else
			{
				chkSQL.Enabled = true;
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

	private void btnFiles_Click(object sender, EventArgs e)
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button1);
			if (dialogResult == DialogResult.Yes)
			{
				ModUtlGlobalFunctions.ShowProgressBar("Deleting files", this);
				string text = "";
				string text2 = "";
				DateTime creationDate = Conversions.ToDate(Strings.Format(dtpDeleteUpTo.Value.Date, "yyyy-MM-dd") + " 23:59:59.999");
				if ((double)ModUtlVariables.gObjUserInfo.GroupInfo.GroupType != Conversions.ToDouble("3"))
				{
					foreach (DataRowView selectedItem in ListItem.SelectedItems)
					{
						string text3 = selectedItem["shop_code"].ToString();
						text = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + text3 + "\\Received\\Executed"));
						text2 = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\" + text3 + "\\Sent\\Transferred"));
						DeleteFiles(text, text2, creationDate);
					}
				}
				else
				{
					text = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Received\\Executed"));
					text2 = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\DatalogFiles\\HO\\Sent\\Transferred"));
					DeleteFiles(text, text2, creationDate);
				}
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordDelete"));
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void DeleteFiles(string ExecPath, string TransferPath, DateTime CreationDate)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(ExecPath);
			FileInfo[] files = directoryInfo.GetFiles();
			FileInfo[] array = files;
			foreach (FileInfo fileInfo in array)
			{
				if (DateTime.Compare(fileInfo.CreationTime, CreationDate) <= 0)
				{
					fileInfo.Delete();
				}
			}
			directoryInfo = new DirectoryInfo(TransferPath);
			files = directoryInfo.GetFiles();
			FileInfo[] array2 = files;
			foreach (FileInfo fileInfo2 in array2)
			{
				if (DateTime.Compare(fileInfo2.CreationTime, CreationDate) <= 0)
				{
					fileInfo2.Delete();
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

	private void btnSelectAll_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = ListItem.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						ListItem.SetSelected(num2, value: true);
						num2++;
						continue;
					}
					break;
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

	private void btnInverse_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				int num = ListItem.Items.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						ListItem.SetSelected(num2, value: false);
						num2++;
						continue;
					}
					break;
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
}
