using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Model;

namespace Candela;

[DesignerGenerated]
public class frmAddDisplayGroup : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("SortOrder_Panel")]
	private Panel _SortOrder_Panel;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txt_SortOrder")]
	private TextBox _txt_SortOrder;

	[AccessedThroughProperty("GroupName_panel")]
	private Panel _GroupName_panel;

	[AccessedThroughProperty("txt_displaygroupname")]
	private TextBox _txt_displaygroupname;

	[AccessedThroughProperty("lblDisplayGroupName")]
	private Label _lblDisplayGroupName;

	[AccessedThroughProperty("Btn_Close")]
	private Button _Btn_Close;

	[AccessedThroughProperty("Btn_AddDisplayGroup")]
	private Button _Btn_AddDisplayGroup;

	[AccessedThroughProperty("Btn_Update")]
	private Button _Btn_Update;

	[AccessedThroughProperty("panel_parentofsubgroup")]
	private Panel _panel_parentofsubgroup;

	[AccessedThroughProperty("lblparentofsubgroup")]
	private Label _lblparentofsubgroup;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("lblSize")]
	private Label _lblSize;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("ColorDialog1")]
	private ColorDialog _ColorDialog1;

	[AccessedThroughProperty("browseImage")]
	private OpenFileDialog _browseImage;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("btnDeletePict")]
	private LinkLabel _btnDeletePict;

	[AccessedThroughProperty("btnProductPicture")]
	private Button _btnProductPicture;

	[AccessedThroughProperty("pbProductImage")]
	private PictureBox _pbProductImage;

	private bool IsForProductImgLoad;

	private string strImageFileName;

	private bool CheckDelePic;

	internal virtual Panel SortOrder_Panel
	{
		[DebuggerNonUserCode]
		get
		{
			return _SortOrder_Panel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_SortOrder_Panel = value;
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

	internal virtual TextBox txt_SortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_SortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txt_SortOrder_KeyPress;
			if (_txt_SortOrder != null)
			{
				_txt_SortOrder.KeyPress -= value2;
			}
			_txt_SortOrder = value;
			if (_txt_SortOrder != null)
			{
				_txt_SortOrder.KeyPress += value2;
			}
		}
	}

	internal virtual Panel GroupName_panel
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupName_panel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupName_panel = value;
		}
	}

	internal virtual TextBox txt_displaygroupname
	{
		[DebuggerNonUserCode]
		get
		{
			return _txt_displaygroupname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txt_displaygroupname = value;
		}
	}

	internal virtual Label lblDisplayGroupName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDisplayGroupName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDisplayGroupName = value;
		}
	}

	internal virtual Button Btn_Close
	{
		[DebuggerNonUserCode]
		get
		{
			return _Btn_Close;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Btn_Close_Click;
			if (_Btn_Close != null)
			{
				_Btn_Close.Click -= value2;
			}
			_Btn_Close = value;
			if (_Btn_Close != null)
			{
				_Btn_Close.Click += value2;
			}
		}
	}

	internal virtual Button Btn_AddDisplayGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _Btn_AddDisplayGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Btn_AddDisplayGroup_Click;
			if (_Btn_AddDisplayGroup != null)
			{
				_Btn_AddDisplayGroup.Click -= value2;
			}
			_Btn_AddDisplayGroup = value;
			if (_Btn_AddDisplayGroup != null)
			{
				_Btn_AddDisplayGroup.Click += value2;
			}
		}
	}

	internal virtual Button Btn_Update
	{
		[DebuggerNonUserCode]
		get
		{
			return _Btn_Update;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Btn_AddDisplayGroup_Click;
			if (_Btn_Update != null)
			{
				_Btn_Update.Click -= value2;
			}
			_Btn_Update = value;
			if (_Btn_Update != null)
			{
				_Btn_Update.Click += value2;
			}
		}
	}

	internal virtual Panel panel_parentofsubgroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _panel_parentofsubgroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_panel_parentofsubgroup = value;
		}
	}

	internal virtual Label lblparentofsubgroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblparentofsubgroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblparentofsubgroup = value;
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

	internal virtual Label lblSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSize = value;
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

	internal virtual ColorDialog ColorDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ColorDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ColorDialog1 = value;
		}
	}

	internal virtual OpenFileDialog browseImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _browseImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = browseImage_FileOk;
			if (_browseImage != null)
			{
				_browseImage.FileOk -= value2;
			}
			_browseImage = value;
			if (_browseImage != null)
			{
				_browseImage.FileOk += value2;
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

	internal virtual LinkLabel btnDeletePict
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDeletePict;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			LinkLabelLinkClickedEventHandler value2 = btnDeletePict_LinkClicked;
			if (_btnDeletePict != null)
			{
				_btnDeletePict.LinkClicked -= value2;
			}
			_btnDeletePict = value;
			if (_btnDeletePict != null)
			{
				_btnDeletePict.LinkClicked += value2;
			}
		}
	}

	internal virtual Button btnProductPicture
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductPicture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductPicture_Click;
			if (_btnProductPicture != null)
			{
				_btnProductPicture.Click -= value2;
			}
			_btnProductPicture = value;
			if (_btnProductPicture != null)
			{
				_btnProductPicture.Click += value2;
			}
		}
	}

	internal virtual PictureBox pbProductImage
	{
		[DebuggerNonUserCode]
		get
		{
			return _pbProductImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = pbProductImage_MouseHover;
			if (_pbProductImage != null)
			{
				_pbProductImage.MouseHover -= value2;
			}
			_pbProductImage = value;
			if (_pbProductImage != null)
			{
				_pbProductImage.MouseHover += value2;
			}
		}
	}

	public string DisplayGroupName
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public int SortOrder
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string GroupColor
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string GroupPic
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string propductimage
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public bool IsEditMode
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public bool IsSubGroupEditMode
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public bool imagedelete
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string SourceButton
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public string groupname
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public int DisplayGroupId
	{
		[DebuggerNonUserCode]
		get;
		[DebuggerNonUserCode]
		set;
	}

	public frmAddDisplayGroup()
	{
		base.KeyDown += Form1_KeyDown;
		base.Load += frmAddDisplayGroup_Load;
		__ENCAddToList(this);
		string text = "";
		propductimage = text;
		bool isEditMode = false;
		IsEditMode = isEditMode;
		isEditMode = false;
		IsSubGroupEditMode = isEditMode;
		isEditMode = false;
		imagedelete = isEditMode;
		text = "";
		groupname = text;
		IsForProductImgLoad = false;
		strImageFileName = "";
		CheckDelePic = false;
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
		this.SortOrder_Panel = new System.Windows.Forms.Panel();
		this.txt_SortOrder = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupName_panel = new System.Windows.Forms.Panel();
		this.txt_displaygroupname = new System.Windows.Forms.TextBox();
		this.lblDisplayGroupName = new System.Windows.Forms.Label();
		this.Btn_Close = new System.Windows.Forms.Button();
		this.Btn_AddDisplayGroup = new System.Windows.Forms.Button();
		this.Btn_Update = new System.Windows.Forms.Button();
		this.panel_parentofsubgroup = new System.Windows.Forms.Panel();
		this.lblparentofsubgroup = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.lblSize = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnDeletePict = new System.Windows.Forms.LinkLabel();
		this.btnProductPicture = new System.Windows.Forms.Button();
		this.pbProductImage = new System.Windows.Forms.PictureBox();
		this.browseImage = new System.Windows.Forms.OpenFileDialog();
		this.ColorDialog1 = new System.Windows.Forms.ColorDialog();
		this.SortOrder_Panel.SuspendLayout();
		this.GroupName_panel.SuspendLayout();
		this.panel_parentofsubgroup.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.pbProductImage).BeginInit();
		this.SuspendLayout();
		this.SortOrder_Panel.BackColor = System.Drawing.Color.Transparent;
		this.SortOrder_Panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.SortOrder_Panel.Controls.Add(this.txt_SortOrder);
		this.SortOrder_Panel.Controls.Add(this.Label2);
		System.Windows.Forms.Panel sortOrder_Panel = this.SortOrder_Panel;
		System.Drawing.Point location = new System.Drawing.Point(117, 309);
		sortOrder_Panel.Location = location;
		this.SortOrder_Panel.Name = "SortOrder_Panel";
		System.Windows.Forms.Panel sortOrder_Panel2 = this.SortOrder_Panel;
		System.Drawing.Size size = new System.Drawing.Size(395, 50);
		sortOrder_Panel2.Size = size;
		this.SortOrder_Panel.TabIndex = 2;
		this.txt_SortOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.TextBox textBox = this.txt_SortOrder;
		location = new System.Drawing.Point(173, 17);
		textBox.Location = location;
		this.txt_SortOrder.MaxLength = 5;
		this.txt_SortOrder.Name = "txt_SortOrder";
		System.Windows.Forms.TextBox textBox2 = this.txt_SortOrder;
		size = new System.Drawing.Size(129, 20);
		textBox2.Size = size;
		this.txt_SortOrder.TabIndex = 0;
		this.txt_SortOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.Label2.ForeColor = System.Drawing.Color.DarkSlateGray;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(15, 18);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(86, 19);
		label2.Size = size;
		this.Label2.TabIndex = 0;
		this.Label2.Text = "Sort Order:";
		this.GroupName_panel.BackColor = System.Drawing.Color.Transparent;
		this.GroupName_panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.GroupName_panel.Controls.Add(this.txt_displaygroupname);
		this.GroupName_panel.Controls.Add(this.lblDisplayGroupName);
		System.Windows.Forms.Panel groupName_panel = this.GroupName_panel;
		location = new System.Drawing.Point(117, 250);
		groupName_panel.Location = location;
		this.GroupName_panel.Name = "GroupName_panel";
		System.Windows.Forms.Panel groupName_panel2 = this.GroupName_panel;
		size = new System.Drawing.Size(395, 50);
		groupName_panel2.Size = size;
		this.GroupName_panel.TabIndex = 1;
		this.txt_displaygroupname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.TextBox textBox3 = this.txt_displaygroupname;
		location = new System.Drawing.Point(173, 17);
		textBox3.Location = location;
		this.txt_displaygroupname.MaxLength = 30;
		this.txt_displaygroupname.Name = "txt_displaygroupname";
		System.Windows.Forms.TextBox textBox4 = this.txt_displaygroupname;
		size = new System.Drawing.Size(129, 20);
		textBox4.Size = size;
		this.txt_displaygroupname.TabIndex = 1;
		this.lblDisplayGroupName.AutoSize = true;
		this.lblDisplayGroupName.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblDisplayGroupName.ForeColor = System.Drawing.Color.DarkSlateGray;
		System.Windows.Forms.Label label3 = this.lblDisplayGroupName;
		location = new System.Drawing.Point(15, 18);
		label3.Location = location;
		this.lblDisplayGroupName.Name = "lblDisplayGroupName";
		System.Windows.Forms.Label label4 = this.lblDisplayGroupName;
		size = new System.Drawing.Size(152, 19);
		label4.Size = size;
		this.lblDisplayGroupName.TabIndex = 1;
		this.lblDisplayGroupName.Text = "Display Group Name:";
		this.Btn_Close.BackColor = System.Drawing.Color.LightGray;
		this.Btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Btn_Close.ForeColor = System.Drawing.Color.DarkSlateGray;
		System.Windows.Forms.Button btn_Close = this.Btn_Close;
		location = new System.Drawing.Point(410, 375);
		btn_Close.Location = location;
		this.Btn_Close.Name = "Btn_Close";
		System.Windows.Forms.Button btn_Close2 = this.Btn_Close;
		size = new System.Drawing.Size(106, 32);
		btn_Close2.Size = size;
		this.Btn_Close.TabIndex = 3;
		this.Btn_Close.Text = "Close";
		this.Btn_Close.UseVisualStyleBackColor = false;
		this.Btn_AddDisplayGroup.BackColor = System.Drawing.SystemColors.MenuHighlight;
		this.Btn_AddDisplayGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Btn_AddDisplayGroup.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button btn_AddDisplayGroup = this.Btn_AddDisplayGroup;
		location = new System.Drawing.Point(533, 375);
		btn_AddDisplayGroup.Location = location;
		this.Btn_AddDisplayGroup.Name = "Btn_AddDisplayGroup";
		System.Windows.Forms.Button btn_AddDisplayGroup2 = this.Btn_AddDisplayGroup;
		size = new System.Drawing.Size(106, 32);
		btn_AddDisplayGroup2.Size = size;
		this.Btn_AddDisplayGroup.TabIndex = 7;
		this.Btn_AddDisplayGroup.Text = "Add Display Group";
		this.Btn_AddDisplayGroup.UseVisualStyleBackColor = false;
		this.Btn_Update.BackColor = System.Drawing.SystemColors.MenuHighlight;
		this.Btn_Update.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.Btn_Update.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button btn_Update = this.Btn_Update;
		location = new System.Drawing.Point(533, 375);
		btn_Update.Location = location;
		this.Btn_Update.Name = "Btn_Update";
		System.Windows.Forms.Button btn_Update2 = this.Btn_Update;
		size = new System.Drawing.Size(106, 32);
		btn_Update2.Size = size;
		this.Btn_Update.TabIndex = 4;
		this.Btn_Update.Text = "Update";
		this.Btn_Update.UseVisualStyleBackColor = false;
		this.Btn_Update.Visible = false;
		this.panel_parentofsubgroup.BackColor = System.Drawing.Color.Transparent;
		this.panel_parentofsubgroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel_parentofsubgroup.Controls.Add(this.lblparentofsubgroup);
		System.Windows.Forms.Panel panel = this.panel_parentofsubgroup;
		location = new System.Drawing.Point(117, 191);
		panel.Location = location;
		this.panel_parentofsubgroup.Name = "panel_parentofsubgroup";
		System.Windows.Forms.Panel panel2 = this.panel_parentofsubgroup;
		size = new System.Drawing.Size(395, 50);
		panel2.Size = size;
		this.panel_parentofsubgroup.TabIndex = 5;
		this.lblparentofsubgroup.AutoSize = true;
		this.lblparentofsubgroup.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
		this.lblparentofsubgroup.ForeColor = System.Drawing.Color.DarkSlateGray;
		System.Windows.Forms.Label label5 = this.lblparentofsubgroup;
		location = new System.Drawing.Point(68, 15);
		label5.Location = location;
		this.lblparentofsubgroup.Name = "lblparentofsubgroup";
		System.Windows.Forms.Label label6 = this.lblparentofsubgroup;
		size = new System.Drawing.Size(99, 19);
		label6.Size = size;
		this.lblparentofsubgroup.TabIndex = 0;
		this.lblparentofsubgroup.Text = "Group Name:";
		this.GroupBox2.Controls.Add(this.lblSize);
		this.GroupBox2.Controls.Add(this.Button1);
		this.GroupBox2.Controls.Add(this.Panel2);
		this.GroupBox2.Controls.Add(this.btnDeletePict);
		this.GroupBox2.Controls.Add(this.btnProductPicture);
		this.GroupBox2.Controls.Add(this.pbProductImage);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(168, 13);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(288, 172);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 61;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Group Customization";
		this.lblSize.AutoSize = true;
		this.lblSize.BackColor = System.Drawing.Color.SlateGray;
		this.lblSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.2f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSize.ForeColor = System.Drawing.SystemColors.ControlLightLight;
		System.Windows.Forms.Label label7 = this.lblSize;
		location = new System.Drawing.Point(150, 104);
		label7.Location = location;
		this.lblSize.Name = "lblSize";
		System.Windows.Forms.Label label8 = this.lblSize;
		size = new System.Drawing.Size(89, 12);
		label8.Size = size;
		this.lblSize.TabIndex = 59;
		this.lblSize.Text = "Size must be 46 x 47";
		System.Windows.Forms.Button button = this.Button1;
		location = new System.Drawing.Point(14, 125);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		size = new System.Drawing.Size(124, 38);
		button2.Size = size;
		this.Button1.TabIndex = 5;
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(14, 19);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(120, 100);
		panel4.Size = size;
		this.Panel2.TabIndex = 3;
		this.btnDeletePict.AutoSize = true;
		this.btnDeletePict.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnDeletePict.LinkColor = System.Drawing.Color.Red;
		System.Windows.Forms.LinkLabel linkLabel = this.btnDeletePict;
		location = new System.Drawing.Point(250, 26);
		linkLabel.Location = location;
		this.btnDeletePict.Name = "btnDeletePict";
		System.Windows.Forms.LinkLabel linkLabel2 = this.btnDeletePict;
		size = new System.Drawing.Size(19, 13);
		linkLabel2.Size = size;
		this.btnDeletePict.TabIndex = 1;
		this.btnDeletePict.TabStop = true;
		this.btnDeletePict.Text = "    ";
		this.btnDeletePict.Visible = false;
		this.btnDeletePict.VisitedLinkColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button3 = this.btnProductPicture;
		location = new System.Drawing.Point(149, 125);
		button3.Location = location;
		this.btnProductPicture.Name = "btnProductPicture";
		System.Windows.Forms.Button button4 = this.btnProductPicture;
		size = new System.Drawing.Size(124, 38);
		button4.Size = size;
		this.btnProductPicture.TabIndex = 0;
		this.btnProductPicture.UseVisualStyleBackColor = true;
		this.pbProductImage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
		System.Windows.Forms.PictureBox pictureBox = this.pbProductImage;
		location = new System.Drawing.Point(149, 20);
		pictureBox.Location = location;
		this.pbProductImage.Name = "pbProductImage";
		System.Windows.Forms.PictureBox pictureBox2 = this.pbProductImage;
		size = new System.Drawing.Size(124, 99);
		pictureBox2.Size = size;
		this.pbProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.pbProductImage.TabIndex = 30;
		this.pbProductImage.TabStop = false;
		this.browseImage.FileName = "OpenFileDialog1";
		this.browseImage.Filter = "BMP Files|*.bmp|GIF Files|*.gif|JPEG Files|*.jpg";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.AliceBlue;
		size = new System.Drawing.Size(645, 411);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.panel_parentofsubgroup);
		this.Controls.Add(this.Btn_Update);
		this.Controls.Add(this.Btn_AddDisplayGroup);
		this.Controls.Add(this.Btn_Close);
		this.Controls.Add(this.GroupName_panel);
		this.Controls.Add(this.SortOrder_Panel);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.Name = "frmAddDisplayGroup";
		this.ShowInTaskbar = false;
		this.Text = "4";
		this.SortOrder_Panel.ResumeLayout(false);
		this.SortOrder_Panel.PerformLayout();
		this.GroupName_panel.ResumeLayout(false);
		this.GroupName_panel.PerformLayout();
		this.panel_parentofsubgroup.ResumeLayout(false);
		this.panel_parentofsubgroup.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.pbProductImage).EndInit();
		this.ResumeLayout(false);
	}

	private void txt_SortOrder_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) ? true : false)
		{
			e.Handled = true;
		}
	}

	private void Form1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmAddDisplayGroup_Load(object sender, EventArgs e)
	{
		try
		{
			StartPosition = FormStartPosition.CenterScreen;
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			KeyPreview = true;
			MaximizeBox = false;
			MinimizeBox = false;
			if (IsEditMode)
			{
				Text = "Edit Display Group";
				Btn_AddDisplayGroup.Visible = false;
				Btn_Update.Visible = true;
				Btn_AddDisplayGroup.Visible = false;
				panel_parentofsubgroup.Visible = false;
				GroupBox2.Visible = true;
				btnDeletePict.Image = Image.FromFile(Application.StartupPath + "\\Images\\delete_icon.png");
				btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
				Button1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_color.png");
				btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
				btnProductPicture.BackgroundImageLayout = ImageLayout.Stretch;
				Button1.BackgroundImageLayout = ImageLayout.Stretch;
				StartPosition = FormStartPosition.Manual;
				Point location = new Point(400, 150);
				Location = location;
				BackColor = Color.FromArgb(168, 226, 238);
			}
			else if (IsSubGroupEditMode)
			{
				Text = "Edit Display Sub Group";
				Btn_AddDisplayGroup.Visible = false;
				Btn_Update.Visible = true;
				Btn_AddDisplayGroup.Visible = false;
				panel_parentofsubgroup.Visible = false;
				GroupBox2.Visible = true;
				lblDisplayGroupName.Text = "Sub Group Name: ";
				btnDeletePict.Image = Image.FromFile(Application.StartupPath + "\\Images\\delete_icon.png");
				btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
				Button1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_color.png");
				btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
				btnProductPicture.BackgroundImageLayout = ImageLayout.Stretch;
				Button1.BackgroundImageLayout = ImageLayout.Stretch;
				StartPosition = FormStartPosition.Manual;
				Point location = new Point(400, 150);
				Location = location;
				BackColor = Color.FromArgb(168, 226, 238);
				GroupBox2.Text = "Sub Group Customization";
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SourceButton, "Add Sub Group", TextCompare: false) == 0)
			{
				Text = "Add Sub Group";
				Btn_Update.Visible = false;
				Btn_AddDisplayGroup.Visible = true;
				panel_parentofsubgroup.Visible = true;
				Btn_AddDisplayGroup.Text = "Add Sub Group";
				lblDisplayGroupName.Text = "Sub Group Name: ";
				lblparentofsubgroup.Text = "Display Group: " + groupname;
				lblparentofsubgroup.TextAlign = ContentAlignment.MiddleCenter;
				GroupBox2.Visible = true;
				Panel2.BackColor = Color.FromArgb(36, 99, 163);
				btnDeletePict.Image = Image.FromFile(Application.StartupPath + "\\Images\\delete_icon.png");
				btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
				Button1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_color.png");
				btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
				pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
				btnProductPicture.BackgroundImageLayout = ImageLayout.Stretch;
				Button1.BackgroundImageLayout = ImageLayout.Stretch;
				StartPosition = FormStartPosition.Manual;
				Point location = new Point(400, 150);
				Location = location;
				BackColor = Color.FromArgb(168, 226, 238);
				GroupBox2.Text = "Sub Group Customization";
			}
			else
			{
				Text = "Add Display Group";
				Btn_Update.Visible = false;
				Btn_AddDisplayGroup.Visible = true;
				panel_parentofsubgroup.Visible = false;
				GroupBox2.Visible = true;
				Panel2.BackColor = Color.FromArgb(36, 99, 163);
				BackColor = Color.FromArgb(168, 226, 238);
				btnDeletePict.Image = Image.FromFile(Application.StartupPath + "\\Images\\delete_icon.png");
				btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
				Button1.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_color.png");
				btnProductPicture.BackgroundImage = Image.FromFile(Application.StartupPath + "\\Images\\select_image.png");
				pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
				btnProductPicture.BackgroundImageLayout = ImageLayout.Stretch;
				Button1.BackgroundImageLayout = ImageLayout.Stretch;
				StartPosition = FormStartPosition.Manual;
				Point location = new Point(400, 150);
				Location = location;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Error loading form: " + ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
	}

	public void SetDisplayGroupDetails(string displayGroupName, int sortOrder, string panelcolor, string productpic)
	{
		txt_displaygroupname.Text = displayGroupName;
		txt_SortOrder.Text = sortOrder.ToString();
		groupname = displayGroupName;
		if (!string.IsNullOrWhiteSpace(panelcolor))
		{
			Panel2.BackColor = ColorTranslator.FromHtml(panelcolor);
		}
		else
		{
			Panel2.BackColor = Color.FromArgb(36, 99, 163);
		}
		propductimage = productpic;
		if (!string.IsNullOrWhiteSpace(productpic))
		{
			pbProductImage.ImageLocation = Path.Combine(Application.StartupPath, "images\\Groups", productpic);
		}
		else
		{
			pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
		}
	}

	public void SetDisplaySubGroupDetails(string displaySubGroupName, int sortOrder, string panelcolor, string productpic)
	{
		txt_displaygroupname.Text = displaySubGroupName;
		txt_SortOrder.Text = sortOrder.ToString();
		groupname = displaySubGroupName;
		if (!string.IsNullOrWhiteSpace(panelcolor))
		{
			Panel2.BackColor = ColorTranslator.FromHtml(panelcolor);
		}
		else
		{
			Panel2.BackColor = Color.FromArgb(36, 99, 163);
		}
		propductimage = productpic;
		if (!string.IsNullOrWhiteSpace(productpic))
		{
			pbProductImage.ImageLocation = Path.Combine(Application.StartupPath, "images\\Groups", productpic);
		}
		else
		{
			pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
		}
	}

	private bool IsDisplayGroupNameUnique(string displayGroupName)
	{
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		return touchScreenDAL.IsDisplayGroupNameUnique(displayGroupName, IsEditMode, groupname);
	}

	private bool IsDisplaySubGroupNameUnique(string displaySubGroupName)
	{
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		return touchScreenDAL.IsDisplaySubGroupNameUnique(displaySubGroupName, IsSubGroupEditMode, groupname);
	}

	private void Btn_AddDisplayGroup_Click(object sender, EventArgs e)
	{
		string text = txt_displaygroupname.Text.Trim();
		string text2 = txt_SortOrder.Text.Trim();
		string imageLocation = pbProductImage.ImageLocation;
		string color = "#" + Panel2.BackColor.R.ToString("X2") + Panel2.BackColor.G.ToString("X2") + Panel2.BackColor.B.ToString("X2");
		if (string.IsNullOrEmpty(text))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Display Group Name cannot be empty.");
			return;
		}
		if (IsEditMode && !IsDisplayGroupNameUnique(text))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Display Group Name must be unique.");
			return;
		}
		if (IsSubGroupEditMode && !IsDisplaySubGroupNameUnique(text))
		{
			ModUtlGlobalFunctions.ShowInformationMessage("Display Sub-Group Name must be unique.");
			return;
		}
		int result = 0;
		if (!string.IsNullOrEmpty(text2))
		{
			int.TryParse(text2, out result);
		}
		try
		{
			CallInsertDisplayGroup(text, result, color);
			if (IsEditMode)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Display group updated successfully.");
				Close();
			}
			else if (IsSubGroupEditMode)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Display sub group updated successfully.");
				Close();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SourceButton, "Add Sub Group", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Display Sub group added successfully.");
				Close();
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Display group added successfully.");
				Close();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage("Error adding display group");
			ProjectData.ClearProjectError();
		}
	}

	private void CallInsertDisplayGroup(string displayGroupName, int sortOrder, string color)
	{
		TouchScreenDAL touchScreenDAL = new TouchScreenDAL();
		TouchScreen touchScreen = new TouchScreen();
		if (IsEditMode)
		{
			touchScreen.TouchGroupID = TouchScreenDAL.GetGroupIdByDisplayGroupName(groupname).Value;
			touchScreen.TouchGroupName = displayGroupName;
			touchScreen.TouchGroup_Orders = sortOrder;
			if (!Directory.Exists(Application.StartupPath + "\\images\\Groups"))
			{
				Directory.CreateDirectory(Application.StartupPath + "\\images\\Groups");
			}
			string text = "";
			if (imagedelete)
			{
				touchScreen.ProductPic = "";
			}
			else if (strImageFileName.Trim().Length > 0)
			{
				text = displayGroupName + Path.GetExtension(strImageFileName);
				CreateImageThumbnail(strImageFileName, Application.StartupPath + "\\images\\Groups\\" + text);
				touchScreen.ProductPic = text;
			}
			else
			{
				touchScreen.ProductPic = propductimage;
			}
			touchScreen.SColor = color;
			touchScreenDAL.Update(touchScreen);
		}
		else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(SourceButton, "Add Sub Group", TextCompare: false) == 0)
		{
			int? groupIdByDisplayGroupName = TouchScreenDAL.GetGroupIdByDisplayGroupName(groupname);
			if (!Directory.Exists(Application.StartupPath + "\\images\\Groups"))
			{
				Directory.CreateDirectory(Application.StartupPath + "\\images\\Groups");
			}
			string text2 = "";
			if (strImageFileName.Trim().Length > 0)
			{
				text2 = displayGroupName + Path.GetExtension(strImageFileName);
				CreateImageThumbnail(strImageFileName, Application.StartupPath + "\\images\\Groups\\" + text2);
			}
			touchScreen.Touch_Group_ID = groupIdByDisplayGroupName.Value;
			touchScreen.TouchSubGroupName = displayGroupName;
			touchScreen.TouchSubGroup_Orders = sortOrder;
			touchScreen.SubProductPic = text2;
			touchScreen.SColorSub = color;
			touchScreenDAL.AddSub(touchScreen);
		}
		else if (IsSubGroupEditMode)
		{
			touchScreen.TouchSubGroupID = TouchScreenDAL.GetSubGroupIdByDisplayGroupName(groupname).Value;
			touchScreen.TouchSubGroupName = displayGroupName;
			touchScreen.TouchSubGroup_Orders = sortOrder;
			if (!Directory.Exists(Application.StartupPath + "\\images\\Groups"))
			{
				Directory.CreateDirectory(Application.StartupPath + "\\images\\Groups");
			}
			string text3 = "";
			if (imagedelete)
			{
				touchScreen.SubProductPic = "";
			}
			else if (strImageFileName.Trim().Length > 0)
			{
				text3 = displayGroupName + Path.GetExtension(strImageFileName);
				CreateImageThumbnail(strImageFileName, Application.StartupPath + "\\images\\Groups\\" + text3);
				touchScreen.SubProductPic = text3;
			}
			else
			{
				touchScreen.SubProductPic = propductimage;
			}
			touchScreen.SColorSub = color;
			touchScreenDAL.UpdateSub(touchScreen);
		}
		else
		{
			if (!Directory.Exists(Application.StartupPath + "\\images\\Groups"))
			{
				Directory.CreateDirectory(Application.StartupPath + "\\images\\Groups");
			}
			string text4 = "";
			if (strImageFileName.Trim().Length > 0)
			{
				text4 = displayGroupName + Path.GetExtension(strImageFileName);
				CreateImageThumbnail(strImageFileName, Application.StartupPath + "\\images\\Groups\\" + text4);
			}
			touchScreen.TouchGroupName = displayGroupName;
			touchScreen.TouchGroup_Orders = sortOrder;
			touchScreen.ProductPic = text4;
			touchScreen.SColor = color;
			touchScreenDAL.Add(touchScreen);
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		try
		{
			if (ColorDialog1.ShowDialog() != DialogResult.Cancel)
			{
				Panel2.BackColor = ColorDialog1.Color;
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

	private void btnProductPicture_Click(object sender, EventArgs e)
	{
		IsForProductImgLoad = true;
		browseImage.ShowDialog();
	}

	private void browseImage_FileOk(object sender, CancelEventArgs e)
	{
		try
		{
			strImageFileName = browseImage.FileName;
			Image image = Image.FromFile(browseImage.FileName);
			pbProductImage.ImageLocation = strImageFileName;
			btnDeletePict.Visible = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidImgFile"));
			ProjectData.ClearProjectError();
		}
	}

	public void CreateImageThumbnail(string ImagePath, string newPath)
	{
		try
		{
			Bitmap bitmap = new Bitmap(ImagePath);
			int num = bitmap.Width;
			int num2 = bitmap.Height;
			string text = txt_displaygroupname.Text + Path.GetExtension(strImageFileName);
			pbProductImage.Image.Save(Application.StartupPath + "\\images\\Groups\\" + text, ImageFormat.Jpeg);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void pbProductImage_MouseHover(object sender, EventArgs e)
	{
		btnDeletePict.Visible = true;
	}

	private void btnDeletePict_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
	{
		try
		{
			CheckDelePic = true;
			browseImage.FileName = "";
			pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
			strImageFileName = "";
			imagedelete = true;
		}
		catch (FileNotFoundException ex)
		{
			ProjectData.SetProjectError(ex);
			FileNotFoundException ex2 = ex;
			pbProductImage.ImageLocation = Application.StartupPath + "\\Images\\noImageAvailable.jpg";
			strImageFileName = "";
			imagedelete = true;
			ProjectData.ClearProjectError();
		}
	}

	private void Btn_Close_Click(object sender, EventArgs e)
	{
		Close();
	}
}
