using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmBackupAndDeletionUtility : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblToDate")]
	private Label _lblToDate;

	[AccessedThroughProperty("TabBackupAndDeletion")]
	private TabPage _TabBackupAndDeletion;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("DateTimePickerFromDate")]
	private DateTimePicker _DateTimePickerFromDate;

	[AccessedThroughProperty("DateTimePickerToDate")]
	private DateTimePicker _DateTimePickerToDate;

	[AccessedThroughProperty("btnTransferData")]
	private Button _btnTransferData;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbBackupDB")]
	private ComboBox _cmbBackupDB;

	[AccessedThroughProperty("cmbBackupServer")]
	private ComboBox _cmbBackupServer;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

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

	[AccessedThroughProperty("btnConnect")]
	private Button _btnConnect;

	internal virtual Label lblToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblToDate = value;
		}
	}

	internal virtual TabPage TabBackupAndDeletion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabBackupAndDeletion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabBackupAndDeletion = value;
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
			_TabControl1 = value;
		}
	}

	internal virtual DateTimePicker DateTimePickerFromDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePickerFromDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePickerFromDate = value;
		}
	}

	internal virtual DateTimePicker DateTimePickerToDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePickerToDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePickerToDate = value;
		}
	}

	internal virtual Button btnTransferData
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTransferData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTransferData_Click;
			if (_btnTransferData != null)
			{
				_btnTransferData.Click -= value2;
			}
			_btnTransferData = value;
			if (_btnTransferData != null)
			{
				_btnTransferData.Click += value2;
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

	internal virtual ComboBox cmbBackupDB
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBackupDB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBackupDB = value;
		}
	}

	internal virtual ComboBox cmbBackupServer
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBackupServer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbBackupServer_SelectedIndexChanged;
			if (_cmbBackupServer != null)
			{
				_cmbBackupServer.SelectedIndexChanged -= value2;
			}
			_cmbBackupServer = value;
			if (_cmbBackupServer != null)
			{
				_cmbBackupServer.SelectedIndexChanged += value2;
			}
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

	internal virtual Button btnConnect
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnConnect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnConnect_Click;
			if (_btnConnect != null)
			{
				_btnConnect.Click -= value2;
			}
			_btnConnect = value;
			if (_btnConnect != null)
			{
				_btnConnect.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmBackupAndDeletionUtility()
	{
		base.Load += frmBackupAndDeletionUtility_Load;
		base.KeyDown += frmBackupAndDeletionUtility_KeyDown;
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
		this.lblToDate = new System.Windows.Forms.Label();
		this.TabBackupAndDeletion = new System.Windows.Forms.TabPage();
		this.DateTimePickerFromDate = new System.Windows.Forms.DateTimePicker();
		this.DateTimePickerToDate = new System.Windows.Forms.DateTimePicker();
		this.btnTransferData = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbBackupDB = new System.Windows.Forms.ComboBox();
		this.cmbBackupServer = new System.Windows.Forms.ComboBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.TabControl1 = new System.Windows.Forms.TabControl();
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
		this.btnConnect = new System.Windows.Forms.Button();
		this.TabBackupAndDeletion.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.lblToDate.AutoSize = true;
		System.Windows.Forms.Label label = this.lblToDate;
		System.Drawing.Point location = new System.Drawing.Point(28, 18);
		label.Location = location;
		this.lblToDate.Name = "lblToDate";
		System.Windows.Forms.Label label2 = this.lblToDate;
		System.Drawing.Size size = new System.Drawing.Size(46, 13);
		label2.Size = size;
		this.lblToDate.TabIndex = 2;
		this.lblToDate.Text = "To Date";
		this.TabBackupAndDeletion.Controls.Add(this.btnConnect);
		this.TabBackupAndDeletion.Controls.Add(this.DateTimePickerFromDate);
		this.TabBackupAndDeletion.Controls.Add(this.DateTimePickerToDate);
		this.TabBackupAndDeletion.Controls.Add(this.btnTransferData);
		this.TabBackupAndDeletion.Controls.Add(this.Label1);
		this.TabBackupAndDeletion.Controls.Add(this.Label2);
		this.TabBackupAndDeletion.Controls.Add(this.cmbBackupDB);
		this.TabBackupAndDeletion.Controls.Add(this.cmbBackupServer);
		this.TabBackupAndDeletion.Controls.Add(this.Label3);
		this.TabBackupAndDeletion.Controls.Add(this.lblToDate);
		System.Windows.Forms.TabPage tabBackupAndDeletion = this.TabBackupAndDeletion;
		location = new System.Drawing.Point(4, 22);
		tabBackupAndDeletion.Location = location;
		this.TabBackupAndDeletion.Name = "TabBackupAndDeletion";
		System.Windows.Forms.TabPage tabBackupAndDeletion2 = this.TabBackupAndDeletion;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabBackupAndDeletion2.Padding = padding;
		System.Windows.Forms.TabPage tabBackupAndDeletion3 = this.TabBackupAndDeletion;
		size = new System.Drawing.Size(709, 253);
		tabBackupAndDeletion3.Size = size;
		this.TabBackupAndDeletion.TabIndex = 0;
		this.TabBackupAndDeletion.Text = "Backup And Deletion Utility";
		this.TabBackupAndDeletion.UseVisualStyleBackColor = true;
		System.Windows.Forms.DateTimePicker dateTimePickerFromDate = this.DateTimePickerFromDate;
		location = new System.Drawing.Point(118, 53);
		dateTimePickerFromDate.Location = location;
		this.DateTimePickerFromDate.Name = "DateTimePickerFromDate";
		System.Windows.Forms.DateTimePicker dateTimePickerFromDate2 = this.DateTimePickerFromDate;
		size = new System.Drawing.Size(205, 20);
		dateTimePickerFromDate2.Size = size;
		this.DateTimePickerFromDate.TabIndex = 18;
		System.Windows.Forms.DateTimePicker dateTimePickerToDate = this.DateTimePickerToDate;
		location = new System.Drawing.Point(118, 11);
		dateTimePickerToDate.Location = location;
		this.DateTimePickerToDate.Name = "DateTimePickerToDate";
		System.Windows.Forms.DateTimePicker dateTimePickerToDate2 = this.DateTimePickerToDate;
		size = new System.Drawing.Size(205, 20);
		dateTimePickerToDate2.Size = size;
		this.DateTimePickerToDate.TabIndex = 17;
		System.Windows.Forms.Button button = this.btnTransferData;
		location = new System.Drawing.Point(118, 189);
		button.Location = location;
		this.btnTransferData.Name = "btnTransferData";
		System.Windows.Forms.Button button2 = this.btnTransferData;
		size = new System.Drawing.Size(120, 36);
		button2.Size = size;
		this.btnTransferData.TabIndex = 16;
		this.btnTransferData.Text = "Transfer Data";
		this.btnTransferData.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(28, 146);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(62, 13);
		label4.Size = size;
		this.Label1.TabIndex = 15;
		this.Label1.Text = "Backup DB";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(28, 103);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(78, 13);
		label6.Size = size;
		this.Label2.TabIndex = 14;
		this.Label2.Text = "Backup Server";
		this.cmbBackupDB.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbBackupDB;
		location = new System.Drawing.Point(118, 138);
		comboBox.Location = location;
		this.cmbBackupDB.Name = "cmbBackupDB";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbBackupDB;
		size = new System.Drawing.Size(205, 21);
		comboBox2.Size = size;
		this.cmbBackupDB.TabIndex = 13;
		this.cmbBackupServer.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbBackupServer;
		location = new System.Drawing.Point(118, 95);
		comboBox3.Location = location;
		this.cmbBackupServer.Name = "cmbBackupServer";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbBackupServer;
		size = new System.Drawing.Size(205, 21);
		comboBox4.Size = size;
		this.cmbBackupServer.TabIndex = 12;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label3;
		location = new System.Drawing.Point(28, 60);
		label7.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label8 = this.Label3;
		size = new System.Drawing.Size(56, 13);
		label8.Size = size;
		this.Label3.TabIndex = 11;
		this.Label3.Text = "From Date";
		this.TabControl1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabControl1.Controls.Add(this.TabBackupAndDeletion);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(1, 2);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(717, 279);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 11;
		this.Panel1.AllowDrop = true;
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
		location = new System.Drawing.Point(0, 282);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(717, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 27;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(660, 4);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnExit;
		padding = new System.Windows.Forms.Padding(2);
		button4.Margin = padding;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button5 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button5.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button6 = this.btnFirst;
		location = new System.Drawing.Point(2, 3);
		button6.Location = location;
		System.Windows.Forms.Button button7 = this.btnFirst;
		padding = new System.Windows.Forms.Padding(2);
		button7.Margin = padding;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button8 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		System.Windows.Forms.Button button9 = this.btnCancel;
		location = new System.Drawing.Point(585, 4);
		button9.Location = location;
		System.Windows.Forms.Button button10 = this.btnCancel;
		padding = new System.Windows.Forms.Padding(2);
		button10.Margin = padding;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button11 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button11.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button12 = this.btnPrevious;
		location = new System.Drawing.Point(60, 3);
		button12.Location = location;
		System.Windows.Forms.Button button13 = this.btnPrevious;
		padding = new System.Windows.Forms.Padding(2);
		button13.Margin = padding;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button14 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnDelete;
		location = new System.Drawing.Point(529, 4);
		button15.Location = location;
		System.Windows.Forms.Button button16 = this.btnDelete;
		padding = new System.Windows.Forms.Padding(2);
		button16.Margin = padding;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button17 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button17.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button18 = this.btnNext;
		location = new System.Drawing.Point(117, 3);
		button18.Location = location;
		System.Windows.Forms.Button button19 = this.btnNext;
		padding = new System.Windows.Forms.Padding(2);
		button19.Margin = padding;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(473, 4);
		button21.Location = location;
		System.Windows.Forms.Button button22 = this.btnUpdate;
		padding = new System.Windows.Forms.Padding(2);
		button22.Margin = padding;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button23 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button23.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button24 = this.btnLast;
		location = new System.Drawing.Point(175, 2);
		button24.Location = location;
		System.Windows.Forms.Button button25 = this.btnLast;
		padding = new System.Windows.Forms.Padding(2);
		button25.Margin = padding;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button26 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		System.Windows.Forms.Button button27 = this.btnSave;
		location = new System.Drawing.Point(416, 4);
		button27.Location = location;
		System.Windows.Forms.Button button28 = this.btnSave;
		padding = new System.Windows.Forms.Padding(2);
		button28.Margin = padding;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button29 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button29.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		System.Windows.Forms.Button button30 = this.btnNew;
		location = new System.Drawing.Point(360, 4);
		button30.Location = location;
		System.Windows.Forms.Button button31 = this.btnNew;
		padding = new System.Windows.Forms.Padding(2);
		button31.Margin = padding;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button32 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button32.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button33 = this.btnConnect;
		location = new System.Drawing.Point(355, 95);
		button33.Location = location;
		this.btnConnect.Name = "btnConnect";
		System.Windows.Forms.Button button34 = this.btnConnect;
		size = new System.Drawing.Size(146, 21);
		button34.Size = size;
		this.btnConnect.TabIndex = 19;
		this.btnConnect.Text = "Connect To Server";
		this.btnConnect.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(717, 337);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.Name = "frmBackupAndDeletionUtility";
		this.Text = "Backup And Deletion Utility";
		this.TabBackupAndDeletion.ResumeLayout(false);
		this.TabBackupAndDeletion.PerformLayout();
		this.TabControl1.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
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
			btnNew.Enabled = false;
			btnUpdate.Enabled = false;
			btnSave.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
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
		try
		{
			GetNetworkServerList();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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

	private void frmBackupAndDeletionUtility_KeyDown(object sender, KeyEventArgs e)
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

	private void btnTransferData_Click(object sender, EventArgs e)
	{
		try
		{
			if (!funValidatePhysicalAudit())
			{
			}
			string text = Dns.GetHostByName(cmbBackupServer.Text).AddressList[0].ToString();
			string connectionString = Conversions.ToString(GetConnectionString("ConnectedServerMaster"));
			string commandText = "SELECT * FROM sysservers where srvname='" + text + "' AND srvproduct=''";
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(connectionString, CommandType.Text, commandText, null)) == 0)
			{
				commandText = "EXEC sp_addlinkedserver @server=N'" + text + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + cmbBackupServer.Text + "';";
				SQLHelper.ExecuteNonQuery(connectionString, CommandType.Text, commandText, null);
				commandText = "EXEC sp_serveroption @server='" + text + "', @optname='rpc', @optvalue='true'";
				SQLHelper.ExecuteNonQuery(connectionString, CommandType.Text, commandText, null);
				commandText = "EXEC sp_serveroption @server='" + text + "', @optname='rpc out', @optvalue='true'";
				SQLHelper.ExecuteNonQuery(connectionString, CommandType.Text, commandText, null);
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
			string text2 = Dns.GetHostByName(sqlConnectionStringBuilder.DataSource).AddressList[0].ToString();
			string connectionString2 = Conversions.ToString(GetConnectionString("BackupServerMaster"));
			commandText = "SELECT * FROM sysservers where srvname='" + text2 + "' AND srvproduct=''";
			if (Conversions.ToInteger(SQLHelper.ExecuteScaler(connectionString2, CommandType.Text, commandText, null)) == 0)
			{
				commandText = "dbo.sp_addlinkedserver @server=N'" + text2 + "',@srvproduct=N'',@provider=N'SQLNCLI',@datasrc=N'" + sqlConnectionStringBuilder.DataSource + "';";
				SQLHelper.ExecuteNonQuery(connectionString2, CommandType.Text, commandText, null);
				commandText = "dbo.sp_serveroption @server='" + text2 + "', @optname='rpc', @optvalue='true'";
				SQLHelper.ExecuteNonQuery(connectionString2, CommandType.Text, commandText, null);
				commandText = "dbo.sp_serveroption @server='" + text2 + "', @optname='rpc out', @optvalue='true'";
				SQLHelper.ExecuteNonQuery(connectionString2, CommandType.Text, commandText, null);
			}
			TransferData();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void TransferData()
	{
		ModUtlGlobalFunctions.ShowProgressBar("Transferring data...");
		SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
		sqlConnectionStringBuilder.ConnectTimeout = 900000;
		string text = Dns.GetHostByName(sqlConnectionStringBuilder.DataSource).AddressList[0].ToString();
		string text2 = "[" + text + "].[" + sqlConnectionStringBuilder.InitialCatalog + "].dbo.";
		sqlConnectionStringBuilder.DataSource = cmbBackupServer.Text.Trim();
		sqlConnectionStringBuilder.InitialCatalog = cmbBackupDB.Text.Trim();
		SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string strSql = "Select max(check_date) from  tblPhysicalInventoryChecks where status = 'close'  and check_date < = N'" + Conversions.ToString(DateTimePickerToDate.Value) + "' ";
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			DateTime dateTime = Conversions.ToDate(dataTable.Rows[0][0]);
			strSql = "Select isnull(Max(sale_id),0) from tblSales ";
			object objectValue = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null));
			strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(" insert into  tblSales (sale_id,shop_id,member_id,sale_date,credit_card_id,invoice_no,invoice_type,adjustment_amount,GT_amount,Mark_Discount,NT_amount,adjustment_comments,user_id,pos_code,book_no,member_no,sale_ref_no,employee_id,cust_cash,cust_bal,Cust_name,isCreditSale,isMixSale,Cash_amt,Card_amt,vat,PointsEarned,PointsEarnedValue,PointsRedeemed,PointsRedeemedValue,memberShopID,external_ref_id,external_ref_type,Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId,IsMultiplePayments,CreditAmount,OfflineTillSaleID,  CustomerReceipt, CustomerPrevBalance   ,[TableDesc],[TableId],[TableStatus],[SaleReturningNo],[DMNO],[DNO], IsWebSale,CouponNo,Override_UserId, ShowTagPrice,TransactionId,IsManual,Vendor ) select sale_id,shop_id,member_id,sale_date,credit_card_id,invoice_no,invoice_type,adjustment_amount,GT_amount,Mark_Discount,NT_amount,adjustment_comments,user_id,pos_code,book_no,member_no,sale_ref_no,employee_id,cust_cash,cust_bal,Cust_name,isCreditSale,isMixSale,Cash_amt,Card_amt,vat,PointsEarned,PointsEarnedValue,PointsRedeemed,PointsRedeemedValue,memberShopID,external_ref_id,external_ref_type,Exchange_Rate, EmployeeRegNo, EmployeeName, DepartmentName, DepartmentId,IsMultiplePayments,CreditAmount,OfflineTillSaleID, CustomerReceipt, CustomerPrevBalance  ,[TableDesc],[TableId],[TableStatus],SaleReturningNo,DMNO,DNO, IsWebSale,CouponNo,Override_UserId, ShowTagPrice,TransactionId,IsManual,Vendor  from " + text2, "tblSales sale "), " where sale.sale_id > "), objectValue), " and sale.sale_date < '"), dateTime), "' "));
			string commandText = strSql;
			long RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
			strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(" insert into tblSalesLineItems (sale_line_item_id,shop_id,sale_id,Unit_price,discount_ID,product_discount_amount,mem_discount_amount,qty,is_return_item,Product_Item_ID,avg_Cost,product_adj_Discount,product_mkt_Discount,pro_vat,pro_weight,product_batch_no,Taged_Price,additional_tax_percent,additional_tax,Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit,employee_id,VendorId, vat_type,Loyality_CashDiscount,Loyality_EarnedPoints,DiscountCategory,PackSize,Con_Unit, CustomerDiscount, ShopShare,TaxCode,TaxCodeID,BarcodeType,CouponDisc )  select sale_line_item_id,tblDetail.shop_id,tblDetail.sale_id,Unit_price,discount_ID,product_discount_amount,mem_discount_amount,qty,is_return_item,Product_Item_ID,avg_Cost,product_adj_Discount,product_mkt_Discount,pro_vat,pro_weight,product_batch_no,Taged_Price,additional_tax_percent,additional_tax,tblDetail.Exchange_Rate, VatFactor, PriceIncludeVat, DiscountFromTagPrice, VatOnRetailPrice, PriceForDiscount, PriceAfterDiscount, VatChargedPerUnit,tblDetail.employee_id,VendorId, vat_type ,Loyality_CashDiscount,Loyality_EarnedPoints,DiscountCategory,PackSize,Con_Unit, CustomerDiscount, ShopShare,TaxCode,TaxCodeID,BarcodeType,CouponDisc  from " + text2, "tblSalesLineItems tblDetail  "), " inner join "), text2), "tblSales tblMaster ON tblMaster.sale_id = tblDetail.sale_id And tblMaster.shop_id = tblDetail.shop_id  where tblMaster.sale_id > "), objectValue), " and tblMaster.sale_date < '"), dateTime), "' "));
			string commandText2 = strSql;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
			strSql = "Select Isnull(Max(STR_ID),0) from tblSTRrequest ";
			object objectValue2 = RuntimeHelpers.GetObjectValue(SQLHelper.ExecuteScaler(sqlTransaction, CommandType.Text, strSql, null));
			strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("Insert Into tblSTRrequest Select * from " + text2, "tblSTRrequest tblRequest where  tblRequest.STR_ID > "), objectValue2), " and tblRequest.STR_Date <  '"), dateTime), "'  "));
			string commandText3 = strSql;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
			strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(" insert into tblSTRrequestDetail  ([Str_Detailt_ID] ,  [Str_ID] ,  [Str_Shop_ID] ,  [Product_item_ID] ,  [Qty])   Select  [Str_Detailt_ID] ,  [Str_ID] ,  [Str_Shop_ID] ,  [Product_item_ID] ,  [Qty]    from  " + text2, "tblSTRrequestDetail tblDetail inner join "), text2), "tblSTRrequest tblMaster ON tblMaster.STR_ID = tblDetail.Str_ID And tblMaster.Str_shop_ID = tblDetail.Str_Shop_ID where tblMaster.STR_ID > "), objectValue2), " and tblMaster.STR_Date < '"), dateTime), "' "));
			string commandText4 = strSql;
			RecrodAffected = 0L;
			SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
			sqlConnection.Close();
		}
	}

	private void GetNetworkServerList()
	{
		try
		{
			SqlConnection connection = new SqlConnection(SQLHelper.CON_STR);
			string commandText;
			try
			{
				commandText = "sp_configure 'show advanced options', 1";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				commandText = "RECONFIGURE";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				commandText = "sp_configure 'xp_cmdshell', 1";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				commandText = "RECONFIGURE";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				commandText = "sp_configure 'show advanced options', 1";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				commandText = "RECONFIGURE WITH OVERRIDE";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				commandText = "sp_configure 'xp_cmdshell', 1";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				commandText = "RECONFIGURE WITH OVERRIDE";
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, commandText, null);
				ProjectData.ClearProjectError();
			}
			commandText = "SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ListLocalServers]') AND type in (N'P', N'PC')";
			DataTable dataTable = new DAL.DALReports().GetDataTable(commandText);
			if (dataTable == null)
			{
				commandText = "CREATE PROCEDURE dbo.ListLocalServers \n";
				commandText += "AS\n";
				commandText += "BEGIN\n";
				commandText += "    SET NOCOUNT ON\n";
				commandText += "    CREATE TABLE #servers(sname VARCHAR(255))\n";
				commandText += "    INSERT #servers EXEC master..XP_CMDShell 'OSQL -L'\n";
				commandText += "   -- play with ISQL -L too, results differ slightly\n";
				commandText += "    DELETE #servers WHERE sname='Servers:'\n";
				commandText += "    SELECT LTRIM(sname) FROM #servers WHERE sname != 'NULL'\n";
				commandText += "    DROP TABLE #servers\n";
				commandText += "End";
				SqlCommand sqlCommand = new SqlCommand(commandText, connection);
				sqlCommand.ExecuteNonQuery();
			}
			commandText = "Exec ListLocalServers";
			DataTable dataTable2 = new DAL.DALReports().GetDataTable(commandText);
			cmbBackupServer.DisplayMember = "column1";
			cmbBackupServer.ValueMember = "column1";
			cmbBackupServer.DataSource = dataTable2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private bool funWriteToFile(string strData, string strFileName, bool blnOpenFile)
	{
		try
		{
			string text = Application.StartupPath + "\\" + strFileName;
			FileInfo fileInfo = new FileInfo(text);
			if (fileInfo.Exists)
			{
				fileInfo.Delete();
			}
			if (!fileInfo.Exists)
			{
				fileInfo.Create();
			}
			File.WriteAllText(text, strData);
			Process.Start(text);
			bool result = default(bool);
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		finally
		{
			FileInfo fileInfo = null;
		}
	}

	private bool funValidatePhysicalAudit()
	{
		int num = 0;
		bool flag = false;
		string text = string.Empty;
		string text2 = string.Empty;
		string empty = string.Empty;
		bool result;
		try
		{
			empty = string.Empty;
			string text3 = "SELECT shop_id [Shop ID], shop_name [Shop Name] From tblDefShops";
			if (num != 0)
			{
				text3 = text3 + " WHERE shop_id = " + Conversions.ToString(num);
			}
			text3 += " ORDER BY sort_order, shop_name";
			DataTable dataTable = new DALReports().GetDataTable(text3);
			foreach (DataRow row in dataTable.Rows)
			{
				text3 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT pcheck_id  From tblPhysicalInventoryChecks WHERE shop_id = ", row["Shop ID"]), " AND check_date <= '"), Strings.Format(DateTimePickerFromDate.Value, "yyyy-MMM-dd")), "' AND status = 'Close'"));
				DataTable dataTable2 = new DALReports().GetDataTable(text3);
				if (dataTable2.Rows.Count == 0)
				{
					flag = true;
					if (Operators.CompareString(text, string.Empty, TextCompare: false) == 0)
					{
						text = "**********************************************************\r\n";
						text += "Following shops doesn't contains physical audit before given till date and so theire relevant data can't be deleted\r\n";
						text += "**********************************************************\r\n";
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "[", row["Shop Name"]), "]"), "\r\n"));
					}
					else
					{
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + "[", row["Shop Name"]), "]"), "\r\n"));
					}
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text2, row["Shop ID"]), ","));
				}
			}
			if (flag)
			{
				empty = Strings.Left(text2, checked(text2.Length - 1));
				result = false;
				ModUtlGlobalFunctions.ShowErrorMessage(text);
			}
			else
			{
				result = true;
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
			DataTable dataTable = null;
		}
		return result;
	}

	private void frmBackupAndDeletionUtility_Load(object sender, EventArgs e)
	{
		try
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			FillCombos();
			DateTimePickerToDate.Value = DateTime.Now.AddMonths(-1);
			DataTable dataTable = new DAL.DALReports().GetDataTable("Select Top(1) * from tblBackupDetail order by id  desc");
			if (dataTable.Rows.Count < 1)
			{
				DateTimePickerFromDate.Value = Conversions.ToDate(global::Utility.Utility.GetSystemConfigurationValue("BUSINESS_START_DATE"));
			}
			else
			{
				DateTimePickerFromDate.Value = Conversions.ToDate(dataTable.Rows[0][3]);
			}
			DateTimePickerFromDate.Value = DateTime.Now;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void cmbBackupServer_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			cmbBackupDB.DataSource = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private object GetConnectionString(string Condition)
	{
		object result = default(object);
		try
		{
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
			string text = ConfigurationManager.AppSettings.Get("StrUserName");
			string text2 = ConfigurationManager.AppSettings.Get("StrPassword");
			if (!text.Contains("sa"))
			{
				text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
			}
			if (!text2.Contains("lumensoft2003"))
			{
				text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
			}
			string text3 = default(string);
			if (Operators.CompareString(Condition, "BackupServerMaster", TextCompare: false) == 0)
			{
				text3 = "Data Source=" + cmbBackupServer.Text + ";Initial Catalog= master;Persist Security Info=True;User ID=" + text + ";Password=" + text2 + "";
			}
			if (Operators.CompareString(Condition, "ConnectedServerMaster", TextCompare: false) == 0)
			{
				text3 = "Data Source= " + sqlConnectionStringBuilder.DataSource + " ;Initial Catalog= master;Persist Security Info=True;User ID=" + text + ";Password=" + text2 + "";
			}
			result = text3;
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

	private void btnConnect_Click(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading databases...");
			string cON_STR = SQLHelper.CON_STR;
			string text = ConfigurationManager.AppSettings.Get("StrUserName");
			string text2 = ConfigurationManager.AppSettings.Get("StrPassword");
			if (!text.Contains("sa"))
			{
				text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
			}
			if (!text2.Contains("lumensoft2003"))
			{
				text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
			}
			string selectConnectionString = "Data Source=" + cmbBackupServer.Text + ";Initial Catalog= master;Persist Security Info=True;User ID=" + text + ";Password=" + text2 + "";
			string selectCommandText = "select * from sys.databases WHERE name NOT IN ('master', 'tempdb', 'model', 'msdb')";
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectCommandText, selectConnectionString);
			DataTable dataTable = new DataTable();
			sqlDataAdapter.Fill(dataTable);
			cmbBackupDB.DisplayMember = "name";
			cmbBackupDB.ValueMember = "name";
			cmbBackupDB.DataSource = dataTable;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.ToString().Contains("A network-related or instance-specific error occurred while establishing a connection to SQL Server"))
			{
				ModUtlGlobalFunctions.ShowErrorMessage("Selected SQL server is not accessible.");
			}
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}
}
