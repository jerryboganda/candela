using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmToolbarCustomization : Form, IGeneral
{
	private enum EnumGrid
	{
		colBID,
		colStatus,
		colModuleName,
		colScreenName,
		colCaption,
		colToolTip,
		colSortOrder,
		colPkId,
		colFromName,
		colImage,
		colDelete,
		Location
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("TabToolbar")]
	private TabControl _TabToolbar;

	[AccessedThroughProperty("TabPgBar")]
	private TabPage _TabPgBar;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ddlGroups")]
	private ComboBox _ddlGroups;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("Pic0")]
	private PictureBox _Pic0;

	[AccessedThroughProperty("Pic13")]
	private PictureBox _Pic13;

	[AccessedThroughProperty("Pic12")]
	private PictureBox _Pic12;

	[AccessedThroughProperty("Pic11")]
	private PictureBox _Pic11;

	[AccessedThroughProperty("Pic10")]
	private PictureBox _Pic10;

	[AccessedThroughProperty("Pic9")]
	private PictureBox _Pic9;

	[AccessedThroughProperty("Pic8")]
	private PictureBox _Pic8;

	[AccessedThroughProperty("Pic7")]
	private PictureBox _Pic7;

	[AccessedThroughProperty("Pic6")]
	private PictureBox _Pic6;

	[AccessedThroughProperty("Pic5")]
	private PictureBox _Pic5;

	[AccessedThroughProperty("Pic4")]
	private PictureBox _Pic4;

	[AccessedThroughProperty("Pic3")]
	private PictureBox _Pic3;

	[AccessedThroughProperty("Pic2")]
	private PictureBox _Pic2;

	[AccessedThroughProperty("Pic1")]
	private PictureBox _Pic1;

	[AccessedThroughProperty("Pic14")]
	private PictureBox _Pic14;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("ddlDestinationGroup")]
	private ComboBox _ddlDestinationGroup;

	[AccessedThroughProperty("btnCopy")]
	private Button _btnCopy;

	private NameValueCollection mobjControlList;

	private List<ToolBarCustomization> mobjModels;

	private int intSavedRecords;

	private bool IsBind;

	private DataTable dtDestination;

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
			EventHandler value2 = btnSave_Click;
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
			EventHandler value2 = btnSave_Click;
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
			EventHandler value2 = btnSave_Click;
			if (_btnSave != null)
			{
				_btnSave.Click -= value2;
			}
			_btnSave = value;
			if (_btnSave != null)
			{
				_btnSave.Click += value2;
			}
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
			EventHandler value2 = btnSave_Click;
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
			EventHandler value2 = btnSave_Click;
			if (_btnCancel != null)
			{
				_btnCancel.Click -= value2;
			}
			_btnCancel = value;
			if (_btnCancel != null)
			{
				_btnCancel.Click += value2;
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
			EventHandler value2 = btnSave_Click;
			if (_btnNew != null)
			{
				_btnNew.Click -= value2;
			}
			_btnNew = value;
			if (_btnNew != null)
			{
				_btnNew.Click += value2;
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
			DropDownHideEventHandler value2 = grdAllRecords_DropDownHide;
			ColumnActionEventHandler value3 = grdAllRecords_DropDown;
			ColumnActionEventHandler value4 = grdAllRecords_ColumnButtonClick;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DropDownHide -= value2;
				_grdAllRecords.DropDown -= value3;
				_grdAllRecords.ColumnButtonClick -= value4;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.DropDownHide += value2;
				_grdAllRecords.DropDown += value3;
				_grdAllRecords.ColumnButtonClick += value4;
			}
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

	internal virtual TabControl TabToolbar
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabToolbar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabToolbar = value;
		}
	}

	internal virtual TabPage TabPgBar
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgBar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgBar = value;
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

	internal virtual ComboBox ddlGroups
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlGroups;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = ddlGroups_SelectedIndexChanged;
			if (_ddlGroups != null)
			{
				_ddlGroups.SelectedIndexChanged -= value2;
			}
			_ddlGroups = value;
			if (_ddlGroups != null)
			{
				_ddlGroups.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	internal virtual PictureBox Pic0
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic0 = value;
		}
	}

	internal virtual PictureBox Pic13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic13 = value;
		}
	}

	internal virtual PictureBox Pic12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic12 = value;
		}
	}

	internal virtual PictureBox Pic11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic11 = value;
		}
	}

	internal virtual PictureBox Pic10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic10 = value;
		}
	}

	internal virtual PictureBox Pic9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic9 = value;
		}
	}

	internal virtual PictureBox Pic8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic8 = value;
		}
	}

	internal virtual PictureBox Pic7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic7 = value;
		}
	}

	internal virtual PictureBox Pic6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic6 = value;
		}
	}

	internal virtual PictureBox Pic5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic5 = value;
		}
	}

	internal virtual PictureBox Pic4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic4 = value;
		}
	}

	internal virtual PictureBox Pic3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic3 = value;
		}
	}

	internal virtual PictureBox Pic2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic2 = value;
		}
	}

	internal virtual PictureBox Pic1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic1 = value;
		}
	}

	internal virtual PictureBox Pic14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Pic14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Pic14 = value;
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

	internal virtual ComboBox ddlDestinationGroup
	{
		[DebuggerNonUserCode]
		get
		{
			return _ddlDestinationGroup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ddlDestinationGroup = value;
		}
	}

	internal virtual Button btnCopy
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCopy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCopy_Click;
			if (_btnCopy != null)
			{
				_btnCopy.Click -= value2;
			}
			_btnCopy = value;
			if (_btnCopy != null)
			{
				_btnCopy.Click += value2;
			}
		}
	}

	public frmToolbarCustomization()
	{
		base.Resize += frmDefCity_Resize;
		base.KeyDown += frmDefCity_KeyDown;
		base.Activated += frmToolbarCustomization_Activated;
		base.Load += frmToolbarCustomization_Load;
		__ENCAddToList(this);
		intSavedRecords = 0;
		IsBind = false;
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.frmToolbarCustomization));
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Pic14 = new System.Windows.Forms.PictureBox();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabToolbar = new System.Windows.Forms.TabControl();
		this.TabPgBar = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnCopy = new System.Windows.Forms.Button();
		this.ddlDestinationGroup = new System.Windows.Forms.ComboBox();
		this.Pic13 = new System.Windows.Forms.PictureBox();
		this.Pic12 = new System.Windows.Forms.PictureBox();
		this.Pic11 = new System.Windows.Forms.PictureBox();
		this.Pic10 = new System.Windows.Forms.PictureBox();
		this.Pic9 = new System.Windows.Forms.PictureBox();
		this.Pic8 = new System.Windows.Forms.PictureBox();
		this.Pic7 = new System.Windows.Forms.PictureBox();
		this.Pic6 = new System.Windows.Forms.PictureBox();
		this.Pic5 = new System.Windows.Forms.PictureBox();
		this.Pic4 = new System.Windows.Forms.PictureBox();
		this.Pic3 = new System.Windows.Forms.PictureBox();
		this.Pic2 = new System.Windows.Forms.PictureBox();
		this.Pic1 = new System.Windows.Forms.PictureBox();
		this.Pic0 = new System.Windows.Forms.PictureBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.ddlGroups = new System.Windows.Forms.ComboBox();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel1.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Pic14).BeginInit();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabToolbar.SuspendLayout();
		this.TabPgBar.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.Pic13).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic12).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic11).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic10).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic9).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic8).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic7).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic6).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic5).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic4).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic3).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic2).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic1).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.Pic0).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnDelete;
		System.Drawing.Point location = new System.Drawing.Point(511, 3);
		button.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button2 = this.btnDelete;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(457, 3);
		button3.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button4 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnSave;
		location = new System.Drawing.Point(403, 3);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 3);
		button7.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button8 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnFirst;
		location = new System.Drawing.Point(12, 3);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.Pic14);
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
		location = new System.Drawing.Point(0, 556);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(1028, 50);
		panel2.Size = size;
		this.Panel1.TabIndex = 1;
		System.Windows.Forms.PictureBox pic = this.Pic14;
		location = new System.Drawing.Point(675, 1);
		pic.Location = location;
		this.Pic14.Name = "Pic14";
		System.Windows.Forms.PictureBox pic2 = this.Pic14;
		size = new System.Drawing.Size(48, 48);
		pic2.Size = size;
		this.Pic14.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic14.TabIndex = 16;
		this.Pic14.TabStop = false;
		this.Pic14.Visible = false;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(965, 3);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnCancel;
		location = new System.Drawing.Point(565, 3);
		button13.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button14 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnNext;
		location = new System.Drawing.Point(120, 3);
		button15.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button16 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 3);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnNew;
		location = new System.Drawing.Point(349, 3);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(6, 56);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 469);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 1;
		this.GroupBox2.TabStop = false;
		gridEXLayout.LayoutString = resources.GetString("grdAllRecords_DesignTimeLayout.LayoutString");
		this.grdAllRecords.DesignTimeLayout = gridEXLayout;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EnterKeyBehavior = Janus.Windows.GridEX.EnterKeyBehavior.NextCell;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1003, 427);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 1;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1001, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 0;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabToolbar.Controls.Add(this.TabPgBar);
		System.Windows.Forms.TabControl tabToolbar = this.TabToolbar;
		location = new System.Drawing.Point(0, 0);
		tabToolbar.Location = location;
		System.Windows.Forms.TabControl tabToolbar2 = this.TabToolbar;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		tabToolbar2.Margin = margin;
		this.TabToolbar.Name = "TabToolbar";
		System.Windows.Forms.TabControl tabToolbar3 = this.TabToolbar;
		location = new System.Drawing.Point(0, 0);
		tabToolbar3.Padding = location;
		this.TabToolbar.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabToolbar4 = this.TabToolbar;
		size = new System.Drawing.Size(1028, 554);
		tabToolbar4.Size = size;
		this.TabToolbar.TabIndex = 0;
		this.TabPgBar.Controls.Add(this.GroupBox3);
		this.TabPgBar.Controls.Add(this.Pic13);
		this.TabPgBar.Controls.Add(this.Pic12);
		this.TabPgBar.Controls.Add(this.Pic11);
		this.TabPgBar.Controls.Add(this.Pic10);
		this.TabPgBar.Controls.Add(this.Pic9);
		this.TabPgBar.Controls.Add(this.Pic8);
		this.TabPgBar.Controls.Add(this.Pic7);
		this.TabPgBar.Controls.Add(this.Pic6);
		this.TabPgBar.Controls.Add(this.Pic5);
		this.TabPgBar.Controls.Add(this.Pic4);
		this.TabPgBar.Controls.Add(this.Pic3);
		this.TabPgBar.Controls.Add(this.Pic2);
		this.TabPgBar.Controls.Add(this.Pic1);
		this.TabPgBar.Controls.Add(this.Pic0);
		this.TabPgBar.Controls.Add(this.GroupBox1);
		this.TabPgBar.Controls.Add(this.GroupBox2);
		System.Windows.Forms.TabPage tabPgBar = this.TabPgBar;
		location = new System.Drawing.Point(4, 22);
		tabPgBar.Location = location;
		this.TabPgBar.Name = "TabPgBar";
		System.Windows.Forms.TabPage tabPgBar2 = this.TabPgBar;
		margin = new System.Windows.Forms.Padding(3);
		tabPgBar2.Padding = margin;
		System.Windows.Forms.TabPage tabPgBar3 = this.TabPgBar;
		size = new System.Drawing.Size(1020, 528);
		tabPgBar3.Size = size;
		this.TabPgBar.TabIndex = 0;
		this.TabPgBar.Text = "Toolbar Customization";
		this.TabPgBar.UseVisualStyleBackColor = true;
		this.GroupBox3.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox3.Controls.Add(this.btnCopy);
		this.GroupBox3.Controls.Add(this.ddlDestinationGroup);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox3;
		location = new System.Drawing.Point(285, 7);
		groupBox3.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox3;
		size = new System.Drawing.Size(343, 44);
		groupBox4.Size = size;
		this.GroupBox3.TabIndex = 1;
		this.GroupBox3.TabStop = false;
		this.GroupBox3.Text = "Copy settings to another group";
		System.Windows.Forms.Button button21 = this.btnCopy;
		location = new System.Drawing.Point(259, 15);
		button21.Location = location;
		this.btnCopy.Name = "btnCopy";
		System.Windows.Forms.Button button22 = this.btnCopy;
		size = new System.Drawing.Size(75, 23);
		button22.Size = size;
		this.btnCopy.TabIndex = 1;
		this.btnCopy.Text = "Copy";
		this.btnCopy.UseVisualStyleBackColor = true;
		this.ddlDestinationGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlDestinationGroup.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.ddlDestinationGroup;
		location = new System.Drawing.Point(7, 17);
		comboBox.Location = location;
		this.ddlDestinationGroup.Name = "ddlDestinationGroup";
		System.Windows.Forms.ComboBox comboBox2 = this.ddlDestinationGroup;
		size = new System.Drawing.Size(246, 21);
		comboBox2.Size = size;
		this.ddlDestinationGroup.TabIndex = 0;
		System.Windows.Forms.PictureBox pic3 = this.Pic13;
		location = new System.Drawing.Point(970, 7);
		pic3.Location = location;
		this.Pic13.Name = "Pic13";
		System.Windows.Forms.PictureBox pic4 = this.Pic13;
		size = new System.Drawing.Size(48, 48);
		pic4.Size = size;
		this.Pic13.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic13.TabIndex = 15;
		this.Pic13.TabStop = false;
		this.Pic13.Visible = false;
		System.Windows.Forms.PictureBox pic5 = this.Pic12;
		location = new System.Drawing.Point(919, 6);
		pic5.Location = location;
		this.Pic12.Name = "Pic12";
		System.Windows.Forms.PictureBox pic6 = this.Pic12;
		size = new System.Drawing.Size(48, 48);
		pic6.Size = size;
		this.Pic12.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic12.TabIndex = 14;
		this.Pic12.TabStop = false;
		this.Pic12.Visible = false;
		System.Windows.Forms.PictureBox pic7 = this.Pic11;
		location = new System.Drawing.Point(866, 6);
		pic7.Location = location;
		this.Pic11.Name = "Pic11";
		System.Windows.Forms.PictureBox pic8 = this.Pic11;
		size = new System.Drawing.Size(48, 48);
		pic8.Size = size;
		this.Pic11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic11.TabIndex = 13;
		this.Pic11.TabStop = false;
		this.Pic11.Visible = false;
		System.Windows.Forms.PictureBox pic9 = this.Pic10;
		location = new System.Drawing.Point(812, 6);
		pic9.Location = location;
		this.Pic10.Name = "Pic10";
		System.Windows.Forms.PictureBox pic10 = this.Pic10;
		size = new System.Drawing.Size(48, 48);
		pic10.Size = size;
		this.Pic10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic10.TabIndex = 12;
		this.Pic10.TabStop = false;
		this.Pic10.Visible = false;
		System.Windows.Forms.PictureBox pic11 = this.Pic9;
		location = new System.Drawing.Point(760, 6);
		pic11.Location = location;
		this.Pic9.Name = "Pic9";
		System.Windows.Forms.PictureBox pic12 = this.Pic9;
		size = new System.Drawing.Size(48, 48);
		pic12.Size = size;
		this.Pic9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic9.TabIndex = 11;
		this.Pic9.TabStop = false;
		this.Pic9.Visible = false;
		System.Windows.Forms.PictureBox pic13 = this.Pic8;
		location = new System.Drawing.Point(706, 7);
		pic13.Location = location;
		this.Pic8.Name = "Pic8";
		System.Windows.Forms.PictureBox pic14 = this.Pic8;
		size = new System.Drawing.Size(48, 48);
		pic14.Size = size;
		this.Pic8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic8.TabIndex = 10;
		this.Pic8.TabStop = false;
		this.Pic8.Visible = false;
		System.Windows.Forms.PictureBox pic15 = this.Pic7;
		location = new System.Drawing.Point(652, 6);
		pic15.Location = location;
		this.Pic7.Name = "Pic7";
		System.Windows.Forms.PictureBox pic16 = this.Pic7;
		size = new System.Drawing.Size(48, 48);
		pic16.Size = size;
		this.Pic7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic7.TabIndex = 9;
		this.Pic7.TabStop = false;
		this.Pic7.Visible = false;
		System.Windows.Forms.PictureBox pic17 = this.Pic6;
		location = new System.Drawing.Point(598, 6);
		pic17.Location = location;
		this.Pic6.Name = "Pic6";
		System.Windows.Forms.PictureBox pic18 = this.Pic6;
		size = new System.Drawing.Size(48, 48);
		pic18.Size = size;
		this.Pic6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic6.TabIndex = 8;
		this.Pic6.TabStop = false;
		this.Pic6.Visible = false;
		System.Windows.Forms.PictureBox pic19 = this.Pic5;
		location = new System.Drawing.Point(544, 6);
		pic19.Location = location;
		this.Pic5.Name = "Pic5";
		System.Windows.Forms.PictureBox pic20 = this.Pic5;
		size = new System.Drawing.Size(48, 48);
		pic20.Size = size;
		this.Pic5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic5.TabIndex = 7;
		this.Pic5.TabStop = false;
		this.Pic5.Visible = false;
		System.Windows.Forms.PictureBox pic21 = this.Pic4;
		location = new System.Drawing.Point(490, 6);
		pic21.Location = location;
		this.Pic4.Name = "Pic4";
		System.Windows.Forms.PictureBox pic22 = this.Pic4;
		size = new System.Drawing.Size(48, 48);
		pic22.Size = size;
		this.Pic4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic4.TabIndex = 6;
		this.Pic4.TabStop = false;
		this.Pic4.Visible = false;
		System.Windows.Forms.PictureBox pic23 = this.Pic3;
		location = new System.Drawing.Point(438, 6);
		pic23.Location = location;
		this.Pic3.Name = "Pic3";
		System.Windows.Forms.PictureBox pic24 = this.Pic3;
		size = new System.Drawing.Size(48, 48);
		pic24.Size = size;
		this.Pic3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic3.TabIndex = 5;
		this.Pic3.TabStop = false;
		this.Pic3.Visible = false;
		System.Windows.Forms.PictureBox pic25 = this.Pic2;
		location = new System.Drawing.Point(386, 6);
		pic25.Location = location;
		this.Pic2.Name = "Pic2";
		System.Windows.Forms.PictureBox pic26 = this.Pic2;
		size = new System.Drawing.Size(48, 48);
		pic26.Size = size;
		this.Pic2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic2.TabIndex = 4;
		this.Pic2.TabStop = false;
		this.Pic2.Visible = false;
		System.Windows.Forms.PictureBox pic27 = this.Pic1;
		location = new System.Drawing.Point(334, 7);
		pic27.Location = location;
		this.Pic1.Name = "Pic1";
		System.Windows.Forms.PictureBox pic28 = this.Pic1;
		size = new System.Drawing.Size(48, 48);
		pic28.Size = size;
		this.Pic1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic1.TabIndex = 3;
		this.Pic1.TabStop = false;
		this.Pic1.Visible = false;
		System.Windows.Forms.PictureBox pic29 = this.Pic0;
		location = new System.Drawing.Point(282, 7);
		pic29.Location = location;
		this.Pic0.Name = "Pic0";
		System.Windows.Forms.PictureBox pic30 = this.Pic0;
		size = new System.Drawing.Size(48, 48);
		pic30.Size = size;
		this.Pic0.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
		this.Pic0.TabIndex = 2;
		this.Pic0.TabStop = false;
		this.Pic0.Visible = false;
		this.GroupBox1.BackColor = System.Drawing.SystemColors.Control;
		this.GroupBox1.Controls.Add(this.ddlGroups);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(6, 7);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(270, 44);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "User Groups";
		this.ddlGroups.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ddlGroups.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.ddlGroups;
		location = new System.Drawing.Point(7, 17);
		comboBox3.Location = location;
		this.ddlGroups.Name = "ddlGroups";
		System.Windows.Forms.ComboBox comboBox4 = this.ddlGroups;
		size = new System.Drawing.Size(257, 21);
		comboBox4.Size = size;
		this.ddlGroups.TabIndex = 0;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Jpg Files|*.jpg";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabToolbar);
		this.KeyPreview = true;
		this.Name = "frmToolbarCustomization";
		this.Text = "Toolbar Customization";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.Pic14).EndInit();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabToolbar.ResumeLayout(false);
		this.TabPgBar.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.Pic13).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic12).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic11).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic10).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic9).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic8).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic7).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic6).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic5).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic4).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic3).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic2).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic1).EndInit();
		((System.ComponentModel.ISupportInitialize)this.Pic0).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[10].Width = 50;
			grdAllRecords.RootTable.Columns[1].CheckBoxTriState = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.RootTable.Columns[6].Visible = false;
			grdAllRecords.AutomaticSort = false;
			grdAllRecords.AllowColumnDrag = false;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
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

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Edit);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				if (mobjControlList["btnSave"] == null)
				{
					btnSave.Enabled = false;
				}
				else
				{
					btnSave.Enabled = true;
				}
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = true;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				if (mobjControlList["btnUpdate"] == null)
				{
					btnUpdate.Enabled = false;
				}
				else
				{
					btnUpdate.Enabled = true;
				}
				if (mobjControlList["btnDelete"] == null)
				{
					btnDelete.Enabled = false;
				}
				else
				{
					btnDelete.Enabled = true;
				}
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdAllRecords.Enabled = true;
				grdAllRecords.Focus();
			}
			if (mobjControlList["btnCSV"] == null)
			{
			}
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if (ddlGroups.SelectedIndex <= 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgUserGroupValidation"));
				ddlGroups.Focus();
				return false;
			}
			if (grdAllRecords.RecordCount == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataToSave"));
				return false;
			}
			bool flag = false;
			GridEXRow[] rows = grdAllRecords.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[1].Text, "True", TextCompare: false) == 0)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNoDataToSave"));
				return false;
			}
			GridEXRow[] rows2 = grdAllRecords.GetRows();
			foreach (GridEXRow gridEXRow2 in rows2)
			{
				if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow2.Cells[2].Text, string.Empty, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow2.Cells[3].Text, string.Empty, TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow2.Cells[5].Text, string.Empty, TextCompare: false) == 0) ? true : false)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgToolTipValidation"));
					grdAllRecords.Focus();
					grdAllRecords.Row = gridEXRow2.RowIndex;
					grdAllRecords.Col = 5;
					return false;
				}
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Copy", TextCompare: false) == 0 && ddlDestinationGroup.SelectedIndex <= 0) ? true : false)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgUserDestinationValidation"));
				ddlDestinationGroup.Focus();
				return false;
			}
			FillModel(Condition);
			if (mobjModels.Count == 0)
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

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public bool Delete(string Condition = "")
	{
		try
		{
			DialogResult dialogResult = DialogResult.Yes;
			dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
			if (dialogResult == DialogResult.Yes && new ToolBarCustomizationDAL().Delete(Conversions.ToInteger(ddlGroups.SelectedValue), ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, Text, ModUtlVariables.gObjUserInfo.UserID))
			{
				ShowResult();
				ModUtlGlobalFunctions.AddCustomToolBarListToHashTable();
				ReSetControls();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			bool flag = false;
			try
			{
				flag = Convert.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("DataLogEntery"));
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			if (flag)
			{
				ddlGroups.ValueMember = "Group ID";
				ddlGroups.DisplayMember = "Group Name";
				DataTable dataTable = new DataTable();
				DataView dataView = new DataView();
				string text = Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
				dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString()];
				dataView = ((Conversions.ToDouble(text) != 3.0) ? global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Group Type ID] <> " + Conversions.ToString(3) + "  or  [Group ID] =  " + Conversions.ToString(0) + " ") : global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Group Type ID] = " + text + "  or  [Group ID] =  " + Conversions.ToString(0) + " "));
				ddlGroups.DataSource = dataView.ToTable();
				ddlDestinationGroup.ValueMember = "Group ID";
				ddlDestinationGroup.DisplayMember = "Group Name";
				text = Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupType);
				dataTable = (DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString()];
				dataView = ((Conversions.ToDouble(text) != 3.0) ? global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Group Type ID] <> " + Conversions.ToString(3) + "  or  [Group ID] =  " + Conversions.ToString(0) + " ") : global::Utility.Utility.GetFilterDataFromDataTable(dataTable, "[Group Type ID] = " + text + "  or  [Group ID] =  " + Conversions.ToString(0) + " "));
				ddlDestinationGroup.DataSource = dataView.ToTable();
				dtDestination = dataView.ToTable();
			}
			else
			{
				ddlGroups.ValueMember = "Group ID";
				ddlGroups.DisplayMember = "Group Name";
				ddlGroups.DataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString()]).Copy();
				ddlDestinationGroup.ValueMember = "Group ID";
				ddlDestinationGroup.DisplayMember = "Group Name";
				ddlDestinationGroup.DataSource = ((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetSecurityGroupList.ToString()]).Copy();
			}
			string strSql = "select distinct FORM_CATEGORY  as Name FROM   tblSecurityForm WHERE FORM_CATEGORY <> '' and IsInUse is not null ";
			DataTable dataTable2 = new DALReports().GetDataTable(strSql);
			grdAllRecords.RootTable.Columns[2].ValueList.PopulateValueList(dataTable2.DefaultView, "Name", "Name");
			strSql = "SELECT  tblSecurityForm.FORM_NAME_New as ID, tblSecurityForm.FORM_LABEL as Name FROM tblSecurityForm WHERE  1=1 and IsInUse = 'True' and Form_Name_New is not null";
			strSql += " and FORM_NAME_New not in  ('frmDefShopPrices') ";
			strSql += " ORDER BY tblSecurityForm.FORM_LABEL";
			dataTable2 = new DALReports().GetDataTable(strSql);
			grdAllRecords.RootTable.Columns[3].ValueList.PopulateValueList(dataTable2.DefaultView, "ID", "Name");
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
		}
	}

	void IGeneral.FillCombos(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in FillCombos
		this.FillCombos(Condition);
	}

	public void FillModel(string Condition = "")
	{
		checked
		{
			try
			{
				mobjModels = new List<ToolBarCustomization>();
				GridEXRow[] rows = grdAllRecords.GetRows();
				foreach (GridEXRow gridEXRow in rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[2].Text, string.Empty, TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[3].Text, string.Empty, TextCompare: false) == 0 || Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[5].Text, string.Empty, TextCompare: false) == 0 || 1 == 0)
					{
						continue;
					}
					ToolBarCustomization toolBarCustomization = new ToolBarCustomization();
					ToolBarCustomization toolBarCustomization2 = toolBarCustomization;
					toolBarCustomization2.Group = new SecurityGroup();
					toolBarCustomization2.Group.GroupID = Conversions.ToInteger(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Copy", TextCompare: false) != 0, RuntimeHelpers.GetObjectValue(ddlGroups.SelectedValue), RuntimeHelpers.GetObjectValue(ddlDestinationGroup.SelectedValue)));
					toolBarCustomization2.ButtonIndex = gridEXRow.RowIndex + 1;
					toolBarCustomization2.Caption = gridEXRow.Cells[4].Text;
					toolBarCustomization2.ToolTip = gridEXRow.Cells[5].Text;
					toolBarCustomization2.LinkScreenName = gridEXRow.Cells[8].Text;
					try
					{
						if (gridEXRow.Cells[9].Value != null)
						{
							MemoryStream memoryStream = new MemoryStream();
							Image image = ((PictureBox)Controls.Find("Pic" + Conversions.ToString(gridEXRow.RowIndex), searchAllChildren: true)[0]).Image;
							image.Save(memoryStream, ImageFormat.Jpeg);
							toolBarCustomization2.Image = memoryStream.ToArray();
						}
						else
						{
							toolBarCustomization2.Image = null;
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						toolBarCustomization2.Image = null;
						ProjectData.ClearProjectError();
					}
					toolBarCustomization2.Width = 0.0;
					toolBarCustomization2.Height = 0.0;
					toolBarCustomization2.Status = Conversions.ToBoolean(gridEXRow.Cells[1].Value);
					toolBarCustomization2.SortOrder = (int)Math.Round(Conversion.Val(gridEXRow.Cells[6].Text));
					toolBarCustomization2.ActivityLog = new ActivityLog();
					toolBarCustomization2.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					toolBarCustomization2.ActivityLog.ScreenTitle = TabPgBar.Text;
					toolBarCustomization2.ActivityLog.LogGroup = "Utilities";
					toolBarCustomization2.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					mobjModels.Add(toolBarCustomization);
					toolBarCustomization2 = null;
				}
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				throw ex4;
			}
		}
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

	public void ReSetControls(string Condition = "")
	{
		ddlGroups.Focus();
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
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new ToolBarCustomizationDAL().Add(mobjModels))
				{
					ShowResult();
					ModUtlGlobalFunctions.AddCustomToolBarListToHashTable();
					ReSetControls();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		try
		{
			switch (mode)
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
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(mode, Condition);
	}

	public bool Update1(string Condition = "")
	{
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new ToolBarCustomizationDAL().Add(mobjModels))
				{
					ShowResult();
					ReSetControls();
					ModUtlGlobalFunctions.AddCustomToolBarListToHashTable();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					if (ModUtlVariables.gblnShowAfterUpdateMessages)
					{
						ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterUpdate"));
					}
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
		bool result = default(bool);
		return result;
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update1
		return this.Update1(Condition);
	}

	private void frmToolbarCustomization_Activated(object sender, EventArgs e)
	{
		try
		{
			ModUtlGlobalFunctions.SetShopComboOnMDI();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmToolbarCustomization_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			GetAllRecords();
			FillCombos();
			ReSetControls();
			if (Directory.Exists(Application.ExecutablePath + "\\..\\Toolbar Icons"))
			{
				OpenFileDialog1.InitialDirectory = Application.ExecutablePath + "\\..\\Toolbar Icons";
			}
			else
			{
				Directory.CreateDirectory(Application.ExecutablePath + "\\..\\Toolbar Icons");
				OpenFileDialog1.InitialDirectory = Application.ExecutablePath + "\\..\\Toolbar Icons";
			}
			OpenFileDialog1.FileName = string.Empty;
			OpenFileDialog1.Multiselect = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void ddlGroups_SelectedIndexChanged(object sender, EventArgs e)
	{
		try
		{
			if (ddlGroups.SelectedIndex > 0)
			{
				DataView defaultView = dtDestination.DefaultView;
				defaultView.RowFilter = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject("[Group ID] <> ", ddlGroups.SelectedValue), ""));
				DataTable dataSource = defaultView.ToTable();
				ddlDestinationGroup.DataSource = dataSource;
			}
			ShowResult();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefCity_Resize(object sender, EventArgs e)
	{
	}

	private void ShowResult()
	{
		try
		{
			IsBind = true;
			string empty = string.Empty;
			if (ddlGroups.SelectedIndex >= 0)
			{
				DataTable allRecords = new ToolBarCustomizationDAL().GetAllRecords(Conversions.ToInteger(ddlGroups.SelectedValue));
				if (allRecords.Rows.Count != 0)
				{
					intSavedRecords = allRecords.Rows.Count;
					grdAllRecords.DataSource = LoadEmptyRows(allRecords);
					ImageAsign();
					ApplyGridSettings();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				}
				else
				{
					allRecords = new ToolBarCustomizationDAL().GetAllRecords(0);
					intSavedRecords = 0;
					grdAllRecords.DataSource = LoadEmptyRows(allRecords);
					ApplyGridSettings();
					ApplySecurity(global::Utility.Utility.EnumDataMode.New);
				}
			}
			else
			{
				intSavedRecords = 0;
				grdAllRecords.DataSource = null;
				ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			}
			IsBind = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private DataTable LoadEmptyRows(DataTable dt)
	{
		try
		{
			while (dt.Rows.Count < 15)
			{
				DataRow dataRow = dt.NewRow();
				dataRow[1] = false;
				dt.Rows.Add(dataRow);
			}
			return dt;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	private void ImageAsign()
	{
		checked
		{
			try
			{
				DataTable dataTable = new DataTable();
				dataTable = (DataTable)grdAllRecords.DataSource;
				if (!IsBind)
				{
					return;
				}
				int num = dataTable.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (dataTable.Rows[num2]["Image"] != DBNull.Value)
						{
							PictureBox pictureBox = (PictureBox)Controls.Find("Pic" + Conversions.ToString(num2), searchAllChildren: true)[0];
							MemoryStream stream = new MemoryStream((byte[])dataTable.Rows[num2]["Image"]);
							pictureBox.Image = Image.FromStream(stream);
						}
						else
						{
							PictureBox pictureBox2 = (PictureBox)Controls.Find("Pic" + Conversions.ToString(num2), searchAllChildren: true)[0];
							pictureBox2.Image = null;
						}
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
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void grdAllRecords_DropDown(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 3)
			{
				string text = "SELECT  tblSecurityForm.FORM_NAME_NEW as ID, tblSecurityForm.FORM_LABEL as Name FROM tblSecurityForm WHERE  form_Category like '" + e.Column.GridEX.GetValue(2).ToString() + "' and IsInUse = 'True' and Form_Name_New is not null";
				text += " and FORM_NAME_New not in ('frmDefShopPrices') ";
				text += " ORDER BY tblSecurityForm.FORM_LABEL";
				DataTable dataTable = new DALReports().GetDataTable(text);
				grdAllRecords.RootTable.Columns[3].ValueList.PopulateValueList(dataTable.DefaultView, "ID", "Name");
			}
			else if (e.Column.Index == 2)
			{
				e.Column.GridEX.GetRow().Cells[3].Text = string.Empty;
				e.Column.GridEX.GetRow().Cells[3].Value = null;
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

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			Button button = (Button)sender;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNew.Name, TextCompare: false) == 0)
			{
				ReSetControls();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update1();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				ShowResult();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnExit.Name, TextCompare: false) == 0)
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
					Update1();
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					ShowResult();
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

	private void grdAllRecords_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			if (e.Column.Index == 10)
			{
				grdAllRecords.AllowDelete = InheritableBoolean.True;
				grdAllRecords.Delete();
				grdAllRecords.AllowDelete = InheritableBoolean.False;
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				dataTable.AcceptChanges();
				LoadEmptyRows(dataTable);
				grdAllRecords.Refetch();
				IsBind = true;
				ImageAsign();
				IsBind = false;
			}
			else
			{
				if (e.Column.Index != 9)
				{
					return;
				}
				OpenFileDialog1.Filter = "JPEG (*.jpg;*.jpeg)|*.jpg;*jpeg|PNG (*.Png)|*.Png|Bitmap (*.bmp)|*.bmp|Gif (*.gif)|*.gif".ToUpper();
				if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
				{
					try
					{
						e.Column.GridEX.SetValue(e.Column.Index, Image.FromFile(OpenFileDialog1.FileName));
						PictureBox pictureBox = (PictureBox)Controls.Find("Pic" + Conversions.ToString(grdAllRecords.Row), searchAllChildren: true)[0];
						pictureBox.Image = Image.FromFile(OpenFileDialog1.FileName);
						return;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidFile"));
						ProjectData.ClearProjectError();
						return;
					}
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

	private void grdAllRecords_DropDownHide(object sender, DropDownHideEventArgs e)
	{
		try
		{
			if (e.Column.Index == 3 && e.ValueSelected)
			{
				grdAllRecords.GetRow().Cells[8].Value = RuntimeHelpers.GetObjectValue(grdAllRecords.GetValue(e.Column));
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

	private void btnCopy_Click(object sender, EventArgs e)
	{
		try
		{
			if (!IsValidate(global::Utility.Utility.EnumDataMode.New, "Copy"))
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage("Do you want to copy?", MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes && new ToolBarCustomizationDAL().Add(mobjModels))
			{
				ShowResult();
				ReSetControls();
				ModUtlGlobalFunctions.AddCustomToolBarListToHashTable();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				if (ModUtlVariables.gblnShowAfterUpdateMessages)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Copied successfully");
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}
}
