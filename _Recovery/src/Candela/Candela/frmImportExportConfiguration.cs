using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmImportExportConfiguration : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TabImportExport")]
	private TabControl _TabImportExport;

	[AccessedThroughProperty("TabPgChangePassword")]
	private TabPage _TabPgChangePassword;

	[AccessedThroughProperty("Export")]
	private GroupBox _Export;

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

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("KitchenItems")]
	private CheckBox _KitchenItems;

	[AccessedThroughProperty("KitchenConfiguration")]
	private CheckBox _KitchenConfiguration;

	[AccessedThroughProperty("TouchGroups")]
	private CheckBox _TouchGroups;

	[AccessedThroughProperty("Tables")]
	private CheckBox _Tables;

	[AccessedThroughProperty("Hall")]
	private CheckBox _Hall;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("TouchGroupProducts")]
	private CheckBox _TouchGroupProducts;

	[AccessedThroughProperty("SelectAll")]
	private CheckBox _SelectAll;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	internal virtual TabControl TabImportExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabImportExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabImportExport = value;
		}
	}

	internal virtual TabPage TabPgChangePassword
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgChangePassword;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgChangePassword = value;
		}
	}

	internal virtual GroupBox Export
	{
		[DebuggerNonUserCode]
		get
		{
			return _Export;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Export = value;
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

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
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

	internal virtual CheckBox KitchenItems
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenItems;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenItems = value;
		}
	}

	internal virtual CheckBox KitchenConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _KitchenConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KitchenConfiguration = value;
		}
	}

	internal virtual CheckBox TouchGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _TouchGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TouchProductGroups_CheckedChanged;
			if (_TouchGroups != null)
			{
				_TouchGroups.CheckedChanged -= value2;
			}
			_TouchGroups = value;
			if (_TouchGroups != null)
			{
				_TouchGroups.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox Tables
	{
		[DebuggerNonUserCode]
		get
		{
			return _Tables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Tables = value;
		}
	}

	internal virtual CheckBox Hall
	{
		[DebuggerNonUserCode]
		get
		{
			return _Hall;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox1_CheckedChanged;
			if (_Hall != null)
			{
				_Hall.CheckedChanged -= value2;
			}
			_Hall = value;
			if (_Hall != null)
			{
				_Hall.CheckedChanged += value2;
			}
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

	internal virtual CheckBox TouchGroupProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _TouchGroupProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = CheckBox1_CheckedChanged_1;
			if (_TouchGroupProducts != null)
			{
				_TouchGroupProducts.CheckedChanged -= value2;
			}
			_TouchGroupProducts = value;
			if (_TouchGroupProducts != null)
			{
				_TouchGroupProducts.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox SelectAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _SelectAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = SelectAll_CheckedChanged;
			if (_SelectAll != null)
			{
				_SelectAll.CheckedChanged -= value2;
			}
			_SelectAll = value;
			if (_SelectAll != null)
			{
				_SelectAll.CheckedChanged += value2;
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

	[DebuggerNonUserCode]
	public frmImportExportConfiguration()
	{
		base.KeyDown += frmDefCity_KeyDown;
		base.Load += frmImportExportConfiguration_Load;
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
		this.TabImportExport = new System.Windows.Forms.TabControl();
		this.TabPgChangePassword = new System.Windows.Forms.TabPage();
		this.Export = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.SelectAll = new System.Windows.Forms.CheckBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Hall = new System.Windows.Forms.CheckBox();
		this.Tables = new System.Windows.Forms.CheckBox();
		this.TouchGroups = new System.Windows.Forms.CheckBox();
		this.TouchGroupProducts = new System.Windows.Forms.CheckBox();
		this.KitchenConfiguration = new System.Windows.Forms.CheckBox();
		this.KitchenItems = new System.Windows.Forms.CheckBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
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
		this.TabImportExport.SuspendLayout();
		this.TabPgChangePassword.SuspendLayout();
		this.Export.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.TabImportExport.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabImportExport.Controls.Add(this.TabPgChangePassword);
		System.Windows.Forms.TabControl tabImportExport = this.TabImportExport;
		System.Drawing.Point location = new System.Drawing.Point(0, 0);
		tabImportExport.Location = location;
		System.Windows.Forms.TabControl tabImportExport2 = this.TabImportExport;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabImportExport2.Margin = margin;
		this.TabImportExport.Name = "TabImportExport";
		System.Windows.Forms.TabControl tabImportExport3 = this.TabImportExport;
		location = new System.Drawing.Point(0, 0);
		tabImportExport3.Padding = location;
		this.TabImportExport.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabImportExport4 = this.TabImportExport;
		System.Drawing.Size size = new System.Drawing.Size(1021, 590);
		tabImportExport4.Size = size;
		this.TabImportExport.TabIndex = 1;
		this.TabPgChangePassword.Controls.Add(this.Export);
		System.Windows.Forms.TabPage tabPgChangePassword = this.TabPgChangePassword;
		location = new System.Drawing.Point(4, 22);
		tabPgChangePassword.Location = location;
		System.Windows.Forms.TabPage tabPgChangePassword2 = this.TabPgChangePassword;
		margin = new System.Windows.Forms.Padding(0);
		tabPgChangePassword2.Margin = margin;
		this.TabPgChangePassword.Name = "TabPgChangePassword";
		System.Windows.Forms.TabPage tabPgChangePassword3 = this.TabPgChangePassword;
		size = new System.Drawing.Size(1013, 564);
		tabPgChangePassword3.Size = size;
		this.TabPgChangePassword.TabIndex = 0;
		this.TabPgChangePassword.Text = "Import/Export";
		this.TabPgChangePassword.UseVisualStyleBackColor = true;
		this.Export.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Export.Controls.Add(this.GroupBox2);
		this.Export.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox export = this.Export;
		location = new System.Drawing.Point(3, 6);
		export.Location = location;
		this.Export.Name = "Export";
		System.Windows.Forms.GroupBox export2 = this.Export;
		size = new System.Drawing.Size(1013, 555);
		export2.Size = size;
		this.Export.TabIndex = 1;
		this.Export.TabStop = false;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.SelectAll);
		this.GroupBox2.Controls.Add(this.GroupBox1);
		this.GroupBox2.Controls.Add(this.Label1);
		this.GroupBox2.Controls.Add(this.Button1);
		this.GroupBox2.Controls.Add(this.Button2);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(11, 24);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(986, 427);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 24;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Import/Export";
		this.SelectAll.AutoSize = true;
		System.Windows.Forms.CheckBox selectAll = this.SelectAll;
		location = new System.Drawing.Point(59, 102);
		selectAll.Location = location;
		this.SelectAll.Name = "SelectAll";
		System.Windows.Forms.CheckBox selectAll2 = this.SelectAll;
		size = new System.Drawing.Size(67, 17);
		selectAll2.Size = size;
		this.SelectAll.TabIndex = 2;
		this.SelectAll.Text = "SelectAll";
		this.SelectAll.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.Hall);
		this.GroupBox1.Controls.Add(this.Tables);
		this.GroupBox1.Controls.Add(this.TouchGroups);
		this.GroupBox1.Controls.Add(this.TouchGroupProducts);
		this.GroupBox1.Controls.Add(this.KitchenConfiguration);
		this.GroupBox1.Controls.Add(this.KitchenItems);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(48, 106);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(385, 224);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 27;
		this.GroupBox1.TabStop = false;
		this.Hall.AutoSize = true;
		System.Windows.Forms.CheckBox hall = this.Hall;
		location = new System.Drawing.Point(10, 32);
		hall.Location = location;
		this.Hall.Name = "Hall";
		System.Windows.Forms.CheckBox hall2 = this.Hall;
		size = new System.Drawing.Size(44, 17);
		hall2.Size = size;
		this.Hall.TabIndex = 3;
		this.Hall.Text = "Hall";
		this.Hall.UseVisualStyleBackColor = true;
		this.Tables.AutoSize = true;
		System.Windows.Forms.CheckBox tables = this.Tables;
		location = new System.Drawing.Point(10, 68);
		tables.Location = location;
		this.Tables.Name = "Tables";
		System.Windows.Forms.CheckBox tables2 = this.Tables;
		size = new System.Drawing.Size(58, 17);
		tables2.Size = size;
		this.Tables.TabIndex = 4;
		this.Tables.Text = "Tables";
		this.Tables.UseVisualStyleBackColor = true;
		this.TouchGroups.AutoSize = true;
		System.Windows.Forms.CheckBox touchGroups = this.TouchGroups;
		location = new System.Drawing.Point(11, 110);
		touchGroups.Location = location;
		this.TouchGroups.Name = "TouchGroups";
		System.Windows.Forms.CheckBox touchGroups2 = this.TouchGroups;
		size = new System.Drawing.Size(94, 17);
		touchGroups2.Size = size;
		this.TouchGroups.TabIndex = 5;
		this.TouchGroups.Text = "Touch Groups";
		this.TouchGroups.UseVisualStyleBackColor = true;
		this.TouchGroupProducts.AutoSize = true;
		System.Windows.Forms.CheckBox touchGroupProducts = this.TouchGroupProducts;
		location = new System.Drawing.Point(187, 32);
		touchGroupProducts.Location = location;
		this.TouchGroupProducts.Name = "TouchGroupProducts";
		System.Windows.Forms.CheckBox touchGroupProducts2 = this.TouchGroupProducts;
		size = new System.Drawing.Size(128, 17);
		touchGroupProducts2.Size = size;
		this.TouchGroupProducts.TabIndex = 6;
		this.TouchGroupProducts.Text = "TouchGroupProducts";
		this.TouchGroupProducts.UseVisualStyleBackColor = true;
		this.KitchenConfiguration.AutoSize = true;
		System.Windows.Forms.CheckBox kitchenConfiguration = this.KitchenConfiguration;
		location = new System.Drawing.Point(188, 68);
		kitchenConfiguration.Location = location;
		this.KitchenConfiguration.Name = "KitchenConfiguration";
		System.Windows.Forms.CheckBox kitchenConfiguration2 = this.KitchenConfiguration;
		size = new System.Drawing.Size(127, 17);
		kitchenConfiguration2.Size = size;
		this.KitchenConfiguration.TabIndex = 6;
		this.KitchenConfiguration.Text = "Kitchen Configuration";
		this.KitchenConfiguration.UseVisualStyleBackColor = true;
		this.KitchenItems.AutoSize = true;
		System.Windows.Forms.CheckBox kitchenItems = this.KitchenItems;
		location = new System.Drawing.Point(189, 110);
		kitchenItems.Location = location;
		this.KitchenItems.Name = "KitchenItems";
		System.Windows.Forms.CheckBox kitchenItems2 = this.KitchenItems;
		size = new System.Drawing.Size(90, 17);
		kitchenItems2.Size = size;
		this.KitchenItems.TabIndex = 7;
		this.KitchenItems.Text = "Kitchen Items";
		this.KitchenItems.UseVisualStyleBackColor = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(94, 30);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(240, 37);
		label2.Size = size;
		this.Label1.TabIndex = 26;
		this.Label1.Text = "Please Select the Options below to Export";
		this.Button1.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(250, 361);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(84, 46);
		button2.Size = size;
		this.Button1.TabIndex = 9;
		this.Button1.Text = "Import";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(71, 361);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(84, 46);
		button4.Size = size;
		this.Button2.TabIndex = 8;
		this.Button2.Text = "Export";
		this.Button2.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(0, 590);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 5;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 9;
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
		size = new System.Drawing.Size(1030, 640);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabImportExport);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.Name = "frmImportExportConfiguration";
		this.Tag = "Import/Export Configuration";
		this.Text = "Import/Export Configuration";
		this.TabImportExport.ResumeLayout(false);
		this.TabPgChangePassword.ResumeLayout(false);
		this.Export.ResumeLayout(false);
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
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

	public void ApplyGridSettings(string Condition = "")
	{
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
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
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.Disabled:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
				break;
			case global::Utility.Utility.EnumDataMode.ReadOnly:
				btnFirst.Enabled = false;
				btnPrevious.Enabled = false;
				btnNext.Enabled = false;
				btnLast.Enabled = false;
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

	private void frmImportExportConfiguration_Load(object sender, EventArgs e)
	{
		try
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgbeforeimport1"), MessageBoxDefaultButton.Button1);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		string text = "";
		DataSet dataSet = new DataSet();
		OpenFileDialog openFileDialog = new OpenFileDialog();
		if (openFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		text = openFileDialog.FileName;
		dataSet.ReadXml(text);
		SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
		sqlConnection.Open();
		SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
		try
		{
			string text2 = "";
			string text3 = "";
			string text4 = "";
			foreach (DataTable table in dataSet.Tables)
			{
				long RecrodAffected;
				if (table.TableName.Contains("dthalls"))
				{
					text4 = "Truncate Table tblTableGroups";
					string commandText = text4;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected));
					text3 = " SET IDENTITY_Insert tblTableGroups ON";
					string commandText2 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected));
					foreach (DataRow row in table.Rows)
					{
						text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into tblTableGroups (GroupId,GroupName,GroupCode,IsActive,SortOrder)  values(", row[0]), ",'"), row[1].ToString()), "' ,'"), row[2].ToString()), "' ,'"), row[3]), "' ,"), row[4]), ")"));
						string commandText3 = text2;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected));
					}
					text3 = " SET IDENTITY_Insert tblTableGroups OFF";
					string commandText4 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected));
				}
				if (table.TableName.Contains("dttables"))
				{
					text4 = "Truncate Table tblTables";
					string commandText5 = text4;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected));
					text3 = " SET IDENTITY_Insert tblTables ON";
					string commandText6 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected));
					foreach (DataRow row2 in table.Rows)
					{
						text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into tblTables (TableId,TableGroupId,TableCode,TableName,IsActive,SortOrder)  values(", row2[0]), ","), row2[1]), " ,'"), row2[2].ToString()), "' ,'"), row2[3].ToString()), "' ,'"), row2[4].ToString()), "' ,"), row2[5]), ")"));
						string commandText7 = text2;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected));
					}
					text3 = " SET IDENTITY_Insert tblTables OFF";
					string commandText8 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected));
				}
				if (table.TableName.Contains("dttouchgroups"))
				{
					text4 = "Truncate Table tblDefTouchGroups";
					string commandText9 = text4;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected));
					text3 = " SET IDENTITY_Insert tblDefTouchGroups ON";
					string commandText10 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected));
					foreach (DataRow row3 in table.Rows)
					{
						text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into tblDefTouchGroups (Touch_Group_ID,Touch_Group_Name,Touch_Group_Order,Touch_Group_Image_Name)  values(", row3[0]), ",'"), row3[1].ToString()), "' ,"), row3[2]), " ,'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3[3])), 0, row3[3].ToString())), "' )"));
						string commandText11 = text2;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected));
					}
					text3 = " SET IDENTITY_Insert tblDefTouchGroups OFF";
					string commandText12 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText12, null, ref RecrodAffected));
				}
				if (table.TableName.Contains("dttouchgroupproduct"))
				{
					text4 = "Truncate Table tblDefTouchGroupProduct";
					string commandText13 = text4;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText13, null, ref RecrodAffected));
					text3 = " SET IDENTITY_Insert tblDefTouchGroupProduct ON";
					string commandText14 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText14, null, ref RecrodAffected));
					foreach (DataRow row4 in table.Rows)
					{
						text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into tblDefTouchGroupProduct (Touch_Product_ID,Touch_Group_ID,TouchProduct_Name,TouchProduct_Item_ID,Touch_Product_order,Touchproduct_image_name)  values(", row4[0]), ","), row4[1]), " ,'"), row4[2].ToString()), "', "), row4[3]), ","), row4[4]), " ,'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row4[5])), 0, row4[5].ToString())), "' )"));
						string commandText15 = text2;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText15, null, ref RecrodAffected));
					}
					text3 = " SET IDENTITY_Insert tblDefTouchGroupProduct OFF";
					string commandText16 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText16, null, ref RecrodAffected));
				}
				if (table.TableName.Contains("dtkitchens"))
				{
					text4 = "Truncate Table tblDefKitchens";
					string commandText17 = text4;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText17, null, ref RecrodAffected));
					text3 = " SET IDENTITY_Insert tblDefKitchens ON";
					string commandText18 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText18, null, ref RecrodAffected));
					foreach (DataRow row5 in table.Rows)
					{
						text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into tblDefKitchens (KitchenId,KitchenCode,KitchenName,IsActive,SortOrder,PrinterName)  values(", row5[0]), ",'"), row5[1].ToString()), "' ,'"), row5[2].ToString()), "' ,'"), row5[3].ToString()), "',"), row5[4]), " ,'"), Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row5[5])), 0, row5[5].ToString())), "' )"));
						string commandText19 = text3;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText19, null, ref RecrodAffected));
						string commandText20 = text2;
						RecrodAffected = 0L;
						Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText20, null, ref RecrodAffected));
					}
					text3 = " SET IDENTITY_Insert tblDefKitchens OFF";
					string commandText21 = text3;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText21, null, ref RecrodAffected));
				}
				if (!table.TableName.Contains("dtkitchenitems"))
				{
					continue;
				}
				text4 = "Truncate Table tblDefKitchenItems";
				string commandText22 = text4;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText22, null, ref RecrodAffected));
				text3 = " SET IDENTITY_Insert tblDefKitchenItems ON";
				string commandText23 = text3;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText23, null, ref RecrodAffected));
				foreach (DataRow row6 in table.Rows)
				{
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into tblDefKitchenItems (KitchenItemId,KitchenId,ItemId,IsActive,SortOrder)  values(", row6[0]), ","), row6[1]), " ,"), row6[2]), " ,'"), row6[3].ToString()), "',"), row6[4]), "  )"));
					string commandText24 = text2;
					RecrodAffected = 0L;
					Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText24, null, ref RecrodAffected));
				}
				text3 = " SET IDENTITY_Insert tblDefKitchenItems OFF";
				string commandText25 = text3;
				RecrodAffected = 0L;
				Convert.ToInt32(SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText25, null, ref RecrodAffected));
			}
			sqlTransaction.Commit();
			if (ModUtlVariables.gblnShowAfterUpdateMessages)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgAfterImport1"));
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			sqlTransaction.Rollback();
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		if ((!Hall.Checked && !Tables.Checked && !TouchGroups.Checked && !TouchGroupProducts.Checked && !KitchenConfiguration.Checked && !KitchenItems.Checked) ? true : false)
		{
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgcheckbox"));
			return;
		}
		DialogResult dialogResult = DialogResult.Yes;
		dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgbeforeexport1"), MessageBoxDefaultButton.Button1);
		if (dialogResult != DialogResult.Yes)
		{
			return;
		}
		string text = "";
		string strSql = "Select * from tblTableGroups";
		DataTable dataTable = new DALReports().GetDataTable(strSql);
		dataTable.TableName = "dthalls";
		string strSql2 = "Select * from tblTables";
		DataTable dataTable2 = new DALReports().GetDataTable(strSql2);
		dataTable2.TableName = "dttables";
		string strSql3 = "Select * from tblDefTouchGroups";
		DataTable dataTable3 = new DALReports().GetDataTable(strSql3);
		dataTable3.TableName = "dttouchgroups";
		string strSql4 = "Select Touch_Product_ID,Touch_Group_ID,TouchProduct_Name,TouchProduct_Item_ID,Touch_Product_order,Touchproduct_image_name from tblDefTouchGroupProduct";
		DataTable dataTable4 = new DALReports().GetDataTable(strSql4);
		dataTable4.TableName = "dttouchgroupproduct";
		string strSql5 = "Select * from tblDefKitchens";
		DataTable dataTable5 = new DALReports().GetDataTable(strSql5);
		dataTable5.TableName = "dtkitchens";
		string strSql6 = "Select * from tblDefKitchenItems";
		DataTable dataTable6 = new DALReports().GetDataTable(strSql6);
		dataTable6.TableName = "dtkitchenitems";
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.ShowNewFolderButton = true;
		if (folderBrowserDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		text = folderBrowserDialog.SelectedPath;
		DataSet dataSet = new DataSet();
		if (Hall.Checked)
		{
			dataSet.Tables.Add(dataTable);
		}
		if (Tables.Checked)
		{
			dataSet.Tables.Add(dataTable2);
		}
		if (TouchGroups.Checked)
		{
			dataSet.Tables.Add(dataTable3);
		}
		if (TouchGroupProducts.Checked)
		{
			dataSet.Tables.Add(dataTable4);
		}
		if (KitchenConfiguration.Checked)
		{
			dataSet.Tables.Add(dataTable5);
		}
		if (KitchenItems.Checked)
		{
			dataSet.Tables.Add(dataTable6);
		}
		foreach (DataTable table in dataSet.Tables)
		{
			if (Operators.CompareString(table.TableName, "dttables", TextCompare: false) == 0)
			{
				foreach (DataRow row in table.Rows)
				{
					row["ParentId"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row["ParentId"])), 0, RuntimeHelpers.GetObjectValue(row["ParentId"])));
				}
			}
			if (Operators.CompareString(table.TableName, "dttouchgroups", TextCompare: false) == 0)
			{
				foreach (DataRow row2 in table.Rows)
				{
					row2["Touch_Group_Image_Name"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row2["Touch_Group_Image_Name"])), string.Empty, RuntimeHelpers.GetObjectValue(row2["Touch_Group_Image_Name"])));
				}
			}
			if (Operators.CompareString(table.TableName, "dttouchgroupproduct", TextCompare: false) != 0)
			{
				continue;
			}
			foreach (DataRow row3 in table.Rows)
			{
				row3["Touchproduct_image_name"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(row3["Touchproduct_image_name"])), string.Empty, RuntimeHelpers.GetObjectValue(row3["Touchproduct_image_name"])));
			}
		}
		if (File.Exists(text + "\\RestaurantConfiguration.xml"))
		{
			switch (ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgfilecheck"), MessageBoxDefaultButton.Button1))
			{
			case DialogResult.Yes:
			{
				string path = text + "\\RestaurantConfiguration.xml";
				FileStream fileStream = new FileStream(path, FileMode.Create);
				XmlTextWriter writer = new XmlTextWriter(fileStream, Encoding.Unicode);
				dataSet.WriteXml(writer);
				fileStream.Close();
				if (ModUtlVariables.gblnShowAfterUpdateMessages)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgafterexport1"));
				}
				break;
			}
			}
		}
		else
		{
			string path2 = text + "\\RestaurantConfiguration.xml";
			FileStream fileStream2 = new FileStream(path2, FileMode.Create);
			XmlTextWriter writer2 = new XmlTextWriter(fileStream2, Encoding.Unicode);
			dataSet.WriteXml(writer2);
			fileStream2.Close();
			if (ModUtlVariables.gblnShowAfterUpdateMessages)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgafterexport1"));
			}
		}
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void CheckBox1_CheckedChanged_1(object sender, EventArgs e)
	{
	}

	private void TouchProductGroups_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void SelectAll_CheckedChanged(object sender, EventArgs e)
	{
		if (SelectAll.Checked)
		{
			Hall.Checked = true;
			Tables.Checked = true;
			TouchGroups.Checked = true;
			TouchGroupProducts.Checked = true;
			KitchenConfiguration.Checked = true;
			KitchenItems.Checked = true;
		}
		else
		{
			Hall.Checked = false;
			Tables.Checked = false;
			TouchGroups.Checked = false;
			TouchGroupProducts.Checked = false;
			KitchenConfiguration.Checked = false;
			KitchenItems.Checked = false;
		}
	}

	private void frmDefCity_KeyDown(object sender, KeyEventArgs e)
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
			else if ((e.Control & (e.KeyCode == Keys.X)) && btnExit.Enabled)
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
