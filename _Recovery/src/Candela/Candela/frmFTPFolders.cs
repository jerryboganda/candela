using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmFTPFolders : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblTitle")]
	private Label _lblTitle;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("prgStatus")]
	private ProgressBar _prgStatus;

	[AccessedThroughProperty("btnCreate")]
	private Button _btnCreate;

	[AccessedThroughProperty("btnInverse")]
	private Button _btnInverse;

	[AccessedThroughProperty("btnSelectAll")]
	private Button _btnSelectAll;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("ListItem")]
	private ListBox _ListItem;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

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

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	private string FTPServer;

	private string FTPUser;

	private string FTPPassword;

	private new string CompanyName;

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

	internal virtual Label lblStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual ProgressBar prgStatus
	{
		[DebuggerNonUserCode]
		get
		{
			return _prgStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_prgStatus = value;
		}
	}

	internal virtual Button btnCreate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCreate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCreate_Click;
			if (_btnCreate != null)
			{
				_btnCreate.Click -= value2;
			}
			_btnCreate = value;
			if (_btnCreate != null)
			{
				_btnCreate.Click += value2;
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

	[DebuggerNonUserCode]
	public frmFTPFolders()
	{
		base.KeyDown += frmFTPFolders_KeyDown;
		base.Load += frmFTPFolders_Load;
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
		this.lblTitle = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.prgStatus = new System.Windows.Forms.ProgressBar();
		this.btnCreate = new System.Windows.Forms.Button();
		this.btnInverse = new System.Windows.Forms.Button();
		this.btnSelectAll = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.ListItem = new System.Windows.Forms.ListBox();
		this.Panel2 = new System.Windows.Forms.Panel();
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
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.Panel2.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.SuspendLayout();
		this.lblTitle.AccessibleDescription = "Title";
		this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.lblTitle;
		System.Drawing.Point location = new System.Drawing.Point(20, 30);
		label.Location = location;
		this.lblTitle.Name = "lblTitle";
		System.Windows.Forms.Label label2 = this.lblTitle;
		System.Drawing.Size size = new System.Drawing.Size(479, 24);
		label2.Size = size;
		this.lblTitle.TabIndex = 52;
		this.lblTitle.Text = "Create FTP Folder Structure";
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblStatus;
		location = new System.Drawing.Point(21, 475);
		label3.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label4 = this.lblStatus;
		size = new System.Drawing.Size(51, 13);
		label4.Size = size;
		this.lblStatus.TabIndex = 55;
		this.lblStatus.Text = "Status :";
		System.Windows.Forms.ProgressBar progressBar = this.prgStatus;
		location = new System.Drawing.Point(24, 422);
		progressBar.Location = location;
		this.prgStatus.Name = "prgStatus";
		System.Windows.Forms.ProgressBar progressBar2 = this.prgStatus;
		size = new System.Drawing.Size(575, 35);
		progressBar2.Size = size;
		this.prgStatus.TabIndex = 53;
		this.btnCreate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnCreate;
		location = new System.Drawing.Point(24, 364);
		button.Location = location;
		this.btnCreate.Name = "btnCreate";
		System.Windows.Forms.Button button2 = this.btnCreate;
		size = new System.Drawing.Size(575, 35);
		button2.Size = size;
		this.btnCreate.TabIndex = 4;
		this.btnCreate.Text = "Create Folder Structure";
		this.btnCreate.UseVisualStyleBackColor = true;
		this.btnInverse.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this.btnInverse;
		location = new System.Drawing.Point(923, 58);
		button3.Location = location;
		System.Windows.Forms.Button button4 = this.btnInverse;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		button4.Margin = margin;
		this.btnInverse.Name = "btnInverse";
		System.Windows.Forms.Button button5 = this.btnInverse;
		size = new System.Drawing.Size(20, 22);
		button5.Size = size;
		this.btnInverse.TabIndex = 3;
		this.btnInverse.Tag = "";
		this.btnInverse.Text = "I";
		this.btnInverse.UseVisualStyleBackColor = true;
		this.btnSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button6 = this.btnSelectAll;
		location = new System.Drawing.Point(923, 33);
		button6.Location = location;
		System.Windows.Forms.Button button7 = this.btnSelectAll;
		margin = new System.Windows.Forms.Padding(0);
		button7.Margin = margin;
		this.btnSelectAll.Name = "btnSelectAll";
		System.Windows.Forms.Button button8 = this.btnSelectAll;
		size = new System.Drawing.Size(20, 22);
		button8.Size = size;
		this.btnSelectAll.TabIndex = 2;
		this.btnSelectAll.Tag = "";
		this.btnSelectAll.Text = "A";
		this.btnSelectAll.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label2;
		location = new System.Drawing.Point(741, 104);
		label5.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label6 = this.Label2;
		size = new System.Drawing.Size(62, 13);
		label6.Size = size;
		this.Label2.TabIndex = 75;
		this.Label2.Text = "Shop Info";
		this.ListItem.FormattingEnabled = true;
		System.Windows.Forms.ListBox listItem = this.ListItem;
		location = new System.Drawing.Point(744, 120);
		listItem.Location = location;
		this.ListItem.Name = "ListItem";
		this.ListItem.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
		System.Windows.Forms.ListBox listItem2 = this.ListItem;
		size = new System.Drawing.Size(178, 290);
		listItem2.Size = size;
		this.ListItem.TabIndex = 1;
		this.Panel2.Controls.Add(this.btnExit);
		this.Panel2.Controls.Add(this.btnFirst);
		this.Panel2.Controls.Add(this.btnCancel);
		this.Panel2.Controls.Add(this.btnPrevious);
		this.Panel2.Controls.Add(this.btnDelete);
		this.Panel2.Controls.Add(this.btnNext);
		this.Panel2.Controls.Add(this.btnUpdate);
		this.Panel2.Controls.Add(this.btnLast);
		this.Panel2.Controls.Add(this.btnSave);
		this.Panel2.Controls.Add(this.btnNew);
		System.Windows.Forms.Panel panel = this.Panel2;
		location = new System.Drawing.Point(5, 532);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel2;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel3 = this.Panel2;
		size = new System.Drawing.Size(1016, 50);
		panel3.Size = size;
		this.Panel2.TabIndex = 78;
		System.Windows.Forms.Button button9 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button9.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button10 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnExit.TabIndex = 1;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button11.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button12 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button17 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button17.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button18 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button19.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button20 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button21.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button22 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button23.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button24 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button24.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button25 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button25.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button26 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button26.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button27 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button27.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button28 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button28.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(2, 505);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1024, 100);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(2, 2);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1024, 79);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 79;
		this.GroupBox2.TabStop = false;
		this.GroupBox3.Controls.Add(this.btnSelectAll);
		this.GroupBox3.Controls.Add(this.btnInverse);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(2, 87);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(1024, 412);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 0;
		this.GroupBox3.TabStop = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 746);
		this.ClientSize = size;
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.ListItem);
		this.Controls.Add(this.lblStatus);
		this.Controls.Add(this.prgStatus);
		this.Controls.Add(this.btnCreate);
		this.Controls.Add(this.lblTitle);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox3);
		this.Name = "frmFTPFolders";
		this.Text = "Create FTP Server Folder Structure";
		this.Panel2.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmFTPFolders_KeyDown(object sender, KeyEventArgs e)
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

	private void frmFTPFolders_Load(object sender, EventArgs e)
	{
		try
		{
			FillShopList();
			DisabledButtons();
			KeyPreview = true;
			btnCreate.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
			lblStatus.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point);
			SetStatus("Ready");
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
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

	private void DisabledButtons()
	{
		btnCancel.Enabled = false;
		btnDelete.Enabled = false;
		btnFirst.Enabled = false;
		btnLast.Enabled = false;
		btnNext.Enabled = false;
		btnPrevious.Enabled = false;
		btnSave.Enabled = false;
		btnUpdate.Enabled = false;
		btnNew.Enabled = false;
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

	private void btnCreate_Click(object sender, EventArgs e)
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			btnCreate.Enabled = false;
			SetStatus("");
			if (!GetFTPValues())
			{
				return;
			}
			string text = "ToSend";
			string text2 = "ToReceive";
			string text3 = "Sent";
			string text4 = "Received";
			if (ListItem.SelectedItems.Count == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgShopSelection_ShopPrice"));
				return;
			}
			foreach (DataRowView selectedItem in ListItem.SelectedItems)
			{
				string text5 = selectedItem["shop_code"].ToString();
				string text6 = selectedItem["shop_name"].ToString();
				Application.DoEvents();
				Application.DoEvents();
				prgStatus.Value = 5;
				SetStatus("Creating " + CompanyName);
				Application.DoEvents();
				Application.DoEvents();
				if (FtpDirectoryExists(CompanyName, FTPServer, FTPUser, FTPPassword))
				{
					ftpCreateDirectory(CompanyName, FTPServer, FTPUser, FTPPassword);
				}
				Application.DoEvents();
				Application.DoEvents();
				prgStatus.Value = 10;
				SetStatus("Creating " + CompanyName + "/" + text5);
				Application.DoEvents();
				Application.DoEvents();
				if (FtpDirectoryExists(CompanyName + "/" + text5, FTPServer, FTPUser, FTPPassword))
				{
					ftpCreateDirectory(CompanyName + "/" + text5, FTPServer, FTPUser, FTPPassword);
				}
				Application.DoEvents();
				Application.DoEvents();
				prgStatus.Value = 20;
				SetStatus("Creating " + CompanyName + "/" + text5 + "/" + text);
				Application.DoEvents();
				Application.DoEvents();
				if (FtpDirectoryExists(CompanyName + "/" + text5 + "/" + text, FTPServer, FTPUser, FTPPassword))
				{
					ftpCreateDirectory(CompanyName + "/" + text5 + "/" + text, FTPServer, FTPUser, FTPPassword);
				}
				Application.DoEvents();
				Application.DoEvents();
				prgStatus.Value = 40;
				SetStatus("Creating " + CompanyName + "/" + text5 + "/" + text2);
				Application.DoEvents();
				Application.DoEvents();
				if (FtpDirectoryExists(CompanyName + "/" + text5 + "/" + text2, FTPServer, FTPUser, FTPPassword))
				{
					ftpCreateDirectory(CompanyName + "/" + text5 + "/" + text2, FTPServer, FTPUser, FTPPassword);
				}
				Application.DoEvents();
				Application.DoEvents();
				prgStatus.Value = 60;
				SetStatus("Creating " + CompanyName + "/" + text5 + "/" + text + "/" + text3);
				Application.DoEvents();
				Application.DoEvents();
				if (FtpDirectoryExists(CompanyName + "/" + text5 + "/" + text + "/" + text3, FTPServer, FTPUser, FTPPassword))
				{
					ftpCreateDirectory(CompanyName + "/" + text5 + "/" + text + "/" + text3, FTPServer, FTPUser, FTPPassword);
				}
				Application.DoEvents();
				Application.DoEvents();
				prgStatus.Value = 80;
				SetStatus("Creating " + CompanyName + "/" + text5 + "/" + text2 + "/" + text4);
				Application.DoEvents();
				Application.DoEvents();
				if (FtpDirectoryExists(CompanyName + "/" + text5 + "/" + text2 + "/" + text4, FTPServer, FTPUser, FTPPassword))
				{
					ftpCreateDirectory(CompanyName + "/" + text5 + "/" + text2 + "/" + text4, FTPServer, FTPUser, FTPPassword);
				}
				Application.DoEvents();
				Application.DoEvents();
				prgStatus.Value = 100;
				SetStatus("Done creating folders for " + text6);
				Application.DoEvents();
				Application.DoEvents();
				Thread.Sleep(200);
			}
			SetStatus("Folders created successfully.");
			ModUtlGlobalFunctions.ShowInformationMessage("Folders created successfully.");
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
			Cursor = Cursors.Default;
			btnCreate.Enabled = true;
		}
	}

	private void SetStatus(string strStatus)
	{
		lblStatus.Refresh();
		lblStatus.Text = "Status : " + strStatus;
	}

	private bool FtpDirectoryExists(string createDir, string ftpHost, string ftpUserName, string ftpPassword)
	{
		FtpWebRequest ftpWebRequest = null;
		Stream stream = null;
		bool result;
		try
		{
			ftpWebRequest = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost + "/" + createDir));
			ftpWebRequest.Method = "PWD";
			ftpWebRequest.UseBinary = true;
			ftpWebRequest.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
			FtpWebResponse ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
			stream = ftpWebResponse.GetResponseStream();
			stream.Close();
			ftpWebResponse.Close();
			result = false;
		}
		catch (WebException ex)
		{
			ProjectData.SetProjectError(ex);
			WebException ex2 = ex;
			FtpWebResponse ftpWebResponse2 = (FtpWebResponse)ex2.Response;
			if (ftpWebResponse2.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
			{
				ftpWebResponse2.Close();
				result = true;
				ProjectData.ClearProjectError();
			}
			else
			{
				ftpWebResponse2.Close();
				result = false;
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	public bool GetFTPValues()
	{
		bool result;
		try
		{
			FTPServer = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPServer"), "f");
			FTPUser = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPUser"), "f");
			FTPPassword = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("FTPPassword"), "f");
			CompanyName = global::Utility.Utility.GetSystemConfigurationValue("FTPCompany");
			if (Operators.CompareString(FTPServer, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFTPServerNotFound"));
				result = false;
			}
			else if (Operators.CompareString(FTPUser, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFTPUserNotFound"));
				result = false;
			}
			else if (Operators.CompareString(FTPPassword, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFTPPasswrdNotFound"));
				result = false;
			}
			else if (Operators.CompareString(CompanyName, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFTPCmpnyNotFound"));
				result = false;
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
			ModUtlGlobalFunctions.ShowErrorMessage("Error while getting ftp values. " + ex2.Message);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void ftpCreateDirectory(string createDir, string ftpHost, string ftpUserName, string ftpPassword)
	{
		FtpWebRequest ftpWebRequest = null;
		Stream stream = null;
		try
		{
			ftpWebRequest = (FtpWebRequest)WebRequest.Create(new Uri("ftp://" + ftpHost + "/" + createDir));
			ftpWebRequest.Method = "MKD";
			ftpWebRequest.UseBinary = true;
			ftpWebRequest.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
			FtpWebResponse ftpWebResponse = (FtpWebResponse)ftpWebRequest.GetResponse();
			stream = ftpWebResponse.GetResponseStream();
			stream.Close();
			ftpWebResponse.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (stream != null)
			{
				stream.Close();
				stream.Dispose();
			}
			MessageBox.Show("Error creating directory at ftp. " + ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
}
