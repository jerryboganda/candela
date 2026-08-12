using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmReindex : Form
{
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

	[AccessedThroughProperty("tabReindex")]
	private TabControl _tabReindex;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("grpSelect")]
	private GroupBox _grpSelect;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("rdoTable")]
	private RadioButton _rdoTable;

	[AccessedThroughProperty("rdoDatabase")]
	private RadioButton _rdoDatabase;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("btnDeleteGroupRights")]
	private Button _btnDeleteGroupRights;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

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

	internal virtual TabControl tabReindex
	{
		[DebuggerNonUserCode]
		get
		{
			return _tabReindex;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_tabReindex = value;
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

	internal virtual GroupBox grpSelect
	{
		[DebuggerNonUserCode]
		get
		{
			return _grpSelect;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_grpSelect = value;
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
			EventHandler value2 = cmdSearch_Click;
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

	internal virtual RadioButton rdoTable
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoTable = value;
		}
	}

	internal virtual RadioButton rdoDatabase
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoDatabase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoDatabase = value;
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

	internal virtual Button btnDeleteGroupRights
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeleteGroupRights;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDeleteGroupRights_Click;
			if (_btnDeleteGroupRights != null)
			{
				_btnDeleteGroupRights.Click -= value2;
			}
			_btnDeleteGroupRights = value;
			if (_btnDeleteGroupRights != null)
			{
				_btnDeleteGroupRights.Click += value2;
			}
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
		}
	}

	[DebuggerNonUserCode]
	public frmReindex()
	{
		base.FormClosing += frmReindex_FormClosing;
		base.KeyDown += frmReindex_KeyDown;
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
		this.tabReindex = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.btnDeleteGroupRights = new System.Windows.Forms.Button();
		this.grpSelect = new System.Windows.Forms.GroupBox();
		this.rdoDatabase = new System.Windows.Forms.RadioButton();
		this.Button1 = new System.Windows.Forms.Button();
		this.rdoTable = new System.Windows.Forms.RadioButton();
		this.Panel1.SuspendLayout();
		this.tabReindex.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.grpSelect.SuspendLayout();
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
		System.Drawing.Point location = new System.Drawing.Point(1, 556);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		System.Drawing.Size size = new System.Drawing.Size(1023, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		this.btnExit.ImageIndex = 5;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 11;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		this.btnFirst.ImageIndex = 6;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button3.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button4 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnFirst.TabIndex = 12;
		this.btnFirst.TabStop = false;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.btnCancel.Enabled = false;
		this.btnCancel.ImageIndex = 2;
		System.Windows.Forms.Button button5 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 10;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		this.btnPrevious.ImageIndex = 10;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 13;
		this.btnPrevious.TabStop = false;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		this.btnDelete.Enabled = false;
		this.btnDelete.ImageIndex = 3;
		System.Windows.Forms.Button button9 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 9;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		this.btnNext.ImageIndex = 9;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button11.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button12 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNext.TabIndex = 14;
		this.btnNext.TabStop = false;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		this.btnUpdate.Enabled = false;
		this.btnUpdate.ImageIndex = 1;
		System.Windows.Forms.Button button13 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 8;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		this.btnLast.ImageIndex = 7;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button15.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button16 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnLast.TabIndex = 15;
		this.btnLast.TabStop = false;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		this.btnSave.Enabled = false;
		this.btnSave.ImageIndex = 0;
		System.Windows.Forms.Button button17 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button17.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button18 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnSave.TabIndex = 7;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		this.btnNew.Enabled = false;
		this.btnNew.ImageIndex = 8;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 6;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.tabReindex.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.tabReindex;
		location = new System.Drawing.Point(0, 1);
		tabControl.Location = location;
		this.tabReindex.Name = "tabReindex";
		this.tabReindex.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.tabReindex;
		size = new System.Drawing.Size(1027, 555);
		tabControl2.Size = size;
		this.tabReindex.TabIndex = 8;
		this.TabPage1.Controls.Add(this.GroupBox1);
		this.TabPage1.Controls.Add(this.grpSelect);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = margin;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1019, 529);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "ReIndex Tables/Database";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.CheckBox1);
		this.GroupBox1.Controls.Add(this.btnDeleteGroupRights);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(247, 7);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(288, 83);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Delete Duplicate Categories";
		this.GroupBox1.Visible = false;
		this.CheckBox1.AutoSize = true;
		this.CheckBox1.Checked = true;
		this.CheckBox1.CheckState = System.Windows.Forms.CheckState.Checked;
		this.CheckBox1.Enabled = false;
		System.Windows.Forms.CheckBox checkBox = this.CheckBox1;
		location = new System.Drawing.Point(5, 19);
		checkBox.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox1;
		size = new System.Drawing.Size(277, 17);
		checkBox2.Size = size;
		this.CheckBox1.TabIndex = 5;
		this.CheckBox1.Text = "Delete Duplicate Categories On Group Rights Screen";
		this.CheckBox1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnDeleteGroupRights;
		location = new System.Drawing.Point(207, 42);
		button21.Location = location;
		this.btnDeleteGroupRights.Name = "btnDeleteGroupRights";
		System.Windows.Forms.Button button22 = this.btnDeleteGroupRights;
		size = new System.Drawing.Size(75, 23);
		button22.Size = size;
		this.btnDeleteGroupRights.TabIndex = 2;
		this.btnDeleteGroupRights.Text = "Delete";
		this.btnDeleteGroupRights.UseVisualStyleBackColor = true;
		this.grpSelect.Controls.Add(this.rdoDatabase);
		this.grpSelect.Controls.Add(this.Button1);
		this.grpSelect.Controls.Add(this.rdoTable);
		System.Windows.Forms.GroupBox groupBox3 = this.grpSelect;
		location = new System.Drawing.Point(9, 7);
		groupBox3.Location = location;
		this.grpSelect.Name = "grpSelect";
		System.Windows.Forms.GroupBox groupBox4 = this.grpSelect;
		size = new System.Drawing.Size(218, 83);
		groupBox4.Size = size;
		this.grpSelect.TabIndex = 0;
		this.grpSelect.TabStop = false;
		this.grpSelect.Text = "Select";
		this.rdoDatabase.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoDatabase;
		location = new System.Drawing.Point(78, 19);
		radioButton.Location = location;
		this.rdoDatabase.Name = "rdoDatabase";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoDatabase;
		size = new System.Drawing.Size(121, 17);
		radioButton2.Size = size;
		this.rdoDatabase.TabIndex = 3;
		this.rdoDatabase.Text = " Complete Database";
		this.rdoDatabase.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button23 = this.Button1;
		location = new System.Drawing.Point(119, 42);
		button23.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button24 = this.Button1;
		size = new System.Drawing.Size(75, 23);
		button24.Size = size;
		this.Button1.TabIndex = 2;
		this.Button1.Text = "ReIndex";
		this.Button1.UseVisualStyleBackColor = true;
		this.rdoTable.AutoSize = true;
		this.rdoTable.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoTable;
		location = new System.Drawing.Point(6, 19);
		radioButton3.Location = location;
		this.rdoTable.Name = "rdoTable";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoTable;
		size = new System.Drawing.Size(57, 17);
		radioButton4.Size = size;
		this.rdoTable.TabIndex = 0;
		this.rdoTable.TabStop = true;
		this.rdoTable.Text = "Tables";
		this.rdoTable.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 733);
		this.ClientSize = size;
		this.Controls.Add(this.tabReindex);
		this.Controls.Add(this.Panel1);
		this.KeyPreview = true;
		this.Name = "frmReindex";
		this.Text = "ReIndex Tables/Database";
		this.Panel1.ResumeLayout(false);
		this.tabReindex.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.grpSelect.ResumeLayout(false);
		this.grpSelect.PerformLayout();
		this.ResumeLayout(false);
	}

	private void cmdSearch_Click(object sender, EventArgs e)
	{
		try
		{
			DAL.DALReports dALReports = new DAL.DALReports();
			if (rdoTable.Checked)
			{
				if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTableReindex"), MessageBoxDefaultButton.Button2) == DialogResult.Yes)
				{
					Cursor = Cursors.WaitCursor;
					ModUtlGlobalFunctions.ShowProgressBar("Reindex Tables", this);
					Application.DoEvents();
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblProductItem, '', 70);");
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblDefProducts, '', 70);");
					Application.DoEvents();
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblDefProductPrice, '', 70);");
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblDefSizes, '', 70);");
					Application.DoEvents();
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblDefCombinitions, '', 70);");
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblProductionInventory, '', 70);");
					Application.DoEvents();
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblShopProductInventory, '', 70);");
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblDefShops, '', 70);");
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblPhysicalInventoryItems, '', 70);");
					Application.DoEvents();
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblPhysicalInventoryChecks, '', 70);");
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblSales, '', 70);");
					Application.DoEvents();
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblSalesLineItems, '', 70);");
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblStrs, '', 70);");
					Application.DoEvents();
					dALReports.ExecuteQuery("DBCC DBREINDEX (tblStrItems,'', 70);");
					ModUtlGlobalFunctions.EndProgressBar(this);
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTableReindexComplete"));
				}
			}
			else if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDBReindex"), MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				Cursor = Cursors.WaitCursor;
				ModUtlGlobalFunctions.ShowProgressBar("Reindex Database", this);
				dALReports.ExecuteQuery("DECLARE @TableName VARCHAR(255) DECLARE @sql NVARCHAR(500) DECLARE @fillfactor INT SET @fillfactor = 80 DECLARE TableCursor CURSOR FOR SELECT name AS TableName FROM sys.tables OPEN TableCursor FETCH NEXT FROM TableCursor INTO @TableName WHILE @@FETCH_STATUS = 0 BEGIN SET @sql = 'ALTER INDEX ALL ON ' + @TableName + ' REBUILD WITH (FILLFACTOR = ' + CONVERT(VARCHAR(3),@fillfactor) + ')' EXEC (@sql) FETCH NEXT FROM TableCursor INTO @TableName END CLOSE TableCursor DEALLOCATE TableCursor ");
				ModUtlGlobalFunctions.EndProgressBar(this);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDBReindexComplete"));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Cursor = Cursors.Default;
			ModUtlGlobalFunctions.EndProgressBar(this);
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar(this);
			Cursor = Cursors.Default;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void frmReindex_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void frmReindex_KeyDown(object sender, KeyEventArgs e)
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Reindex Tables/Database");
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

	private void btnDeleteGroupRights_Click(object sender, EventArgs e)
	{
		try
		{
			DAL.DALReports dALReports = new DAL.DALReports();
			if (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateGroups"), MessageBoxDefaultButton.Button2) == DialogResult.Yes)
			{
				Cursor = Cursors.WaitCursor;
				ModUtlGlobalFunctions.ShowProgressBar("Deleting Group Rights", this);
				Application.DoEvents();
				string strSql = " Declare @Temp_Form_Category varchar(50)  Declare @SortOrder varchar(50)  Declare @Form_Category Varchar(50)  declare @MyCursor CURSOR  set @Temp_Form_Category ='Temp'  Set @MyCursor = CURSOR FAST_FORWARD  For  Select Distinct Form_category,SortOrder from tblsecurityForm  Order By Form_category  Open @MyCursor  Fetch Next from @MyCursor  into @Form_Category,@SortOrder  while @@FETCH_STATUS = 0  Begin  If (@Form_Category <> @Temp_Form_Category )  Begin  if (@SortOrder is not NULL)  Begin  Update tblsecurityForm set SortOrder = @SortOrder where Form_category = @Form_Category  set @Temp_Form_Category = @Form_Category  End  else  Begin  set @Temp_Form_Category ='Temp'  End  End  Fetch Next from @MyCursor  into  @Form_Category,@SortOrder  End  Close @MyCursor  DEALLOCATE @MyCursor ";
				dALReports.ExecuteQuery(strSql);
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgDuplicateGroupsDeleted"));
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
			ModUtlGlobalFunctions.EndProgressBar();
			Cursor = Cursors.Default;
		}
	}
}
