using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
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
public class frmDefWorkOrderSequenceTemplate : Form, IGeneral
{
	public enum EunmSeqDetail
	{
		DeptId,
		deptName,
		SequenceNo,
		DepartmentType,
		Delete
	}

	public enum EnumSeqMaster
	{
		SeqTempId,
		SeqTempName,
		SeqTempCode,
		Comments,
		Isreadonly,
		EnteredUserId,
		EnteredDate,
		EditedUserId,
		EditedDate
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("btnLast")]
	private Button _btnLast;

	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[AccessedThroughProperty("btnPrevious")]
	private Button _btnPrevious;

	[AccessedThroughProperty("btnFirst")]
	private Button _btnFirst;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("TabPgWorkOrderSequenceTemplate")]
	private TabPage _TabPgWorkOrderSequenceTemplate;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("grdWOTemplate")]
	private GridEX _grdWOTemplate;

	[AccessedThroughProperty("UiCtrlGridBar2")]
	private uiCtrlGridBar _UiCtrlGridBar2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("lblComments")]
	private Label _lblComments;

	[AccessedThroughProperty("lblCode")]
	private Label _lblCode;

	[AccessedThroughProperty("txtComments")]
	private TextBox _txtComments;

	[AccessedThroughProperty("txtCode")]
	private TextBox _txtCode;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("TabWorkOrderSequenceTemplate")]
	private TabControl _TabWorkOrderSequenceTemplate;

	[AccessedThroughProperty("cmbTemplates")]
	private ComboBox _cmbTemplates;

	[AccessedThroughProperty("TabPgRecords")]
	private TabPage _TabPgRecords;

	[AccessedThroughProperty("GroupBox5")]
	private GroupBox _GroupBox5;

	[AccessedThroughProperty("grdWORecords")]
	private GridEX _grdWORecords;

	[AccessedThroughProperty("UiCtrlGridBar4")]
	private uiCtrlGridBar _UiCtrlGridBar4;

	[AccessedThroughProperty("cmbDepartments")]
	private ComboBox _cmbDepartments;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	private NameValueCollection mobjControlList;

	private WorkOrderTemplate mobjModel;

	private WorkOrderTemplateDetail mobjModelDetail;

	private int intPkId;

	private int seq;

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
			EventHandler value2 = btnFirst_Click;
			if (_btnLast != null)
			{
				_btnLast.Click -= value2;
			}
			_btnLast = value;
			if (_btnLast != null)
			{
				_btnLast.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnNext != null)
			{
				_btnNext.Click -= value2;
			}
			_btnNext = value;
			if (_btnNext != null)
			{
				_btnNext.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click -= value2;
			}
			_btnPrevious = value;
			if (_btnPrevious != null)
			{
				_btnPrevious.Click += value2;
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
			EventHandler value2 = btnFirst_Click;
			if (_btnFirst != null)
			{
				_btnFirst.Click -= value2;
			}
			_btnFirst = value;
			if (_btnFirst != null)
			{
				_btnFirst.Click += value2;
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

	internal virtual TabPage TabPgWorkOrderSequenceTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgWorkOrderSequenceTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgWorkOrderSequenceTemplate = value;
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

	internal virtual GridEX grdWOTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWOTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			UpdatingCellEventHandler value2 = grdWOTemplate_UpdatingCell;
			ColumnActionEventHandler value3 = grdWOTemplate_ColumnButtonClick;
			if (_grdWOTemplate != null)
			{
				_grdWOTemplate.UpdatingCell -= value2;
				_grdWOTemplate.ColumnButtonClick -= value3;
			}
			_grdWOTemplate = value;
			if (_grdWOTemplate != null)
			{
				_grdWOTemplate.UpdatingCell += value2;
				_grdWOTemplate.ColumnButtonClick += value3;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar2
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar2 = value;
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

	internal virtual Label lblComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblComments = value;
		}
	}

	internal virtual Label lblCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCode = value;
		}
	}

	internal virtual TextBox txtComments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtComments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtComments = value;
		}
	}

	internal virtual TextBox txtCode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCode = value;
		}
	}

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = txtName_Validating;
			if (_txtName != null)
			{
				_txtName.Validating -= value2;
			}
			_txtName = value;
			if (_txtName != null)
			{
				_txtName.Validating += value2;
			}
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
		}
	}

	internal virtual TabControl TabWorkOrderSequenceTemplate
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabWorkOrderSequenceTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = TabWorkOrderSequenceTemplate_SelectedIndexChanged;
			if (_TabWorkOrderSequenceTemplate != null)
			{
				_TabWorkOrderSequenceTemplate.SelectedIndexChanged -= value2;
			}
			_TabWorkOrderSequenceTemplate = value;
			if (_TabWorkOrderSequenceTemplate != null)
			{
				_TabWorkOrderSequenceTemplate.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual ComboBox cmbTemplates
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTemplates;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbTemplates_SelectedIndexChanged;
			if (_cmbTemplates != null)
			{
				_cmbTemplates.SelectedIndexChanged -= value2;
			}
			_cmbTemplates = value;
			if (_cmbTemplates != null)
			{
				_cmbTemplates.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual TabPage TabPgRecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgRecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgRecords = value;
		}
	}

	internal virtual GroupBox GroupBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox5 = value;
		}
	}

	internal virtual GridEX grdWORecords
	{
		[DebuggerNonUserCode]
		get
		{
			return _grdWORecords;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = grdWORecords_DoubleClick;
			if (_grdWORecords != null)
			{
				_grdWORecords.DoubleClick -= value2;
			}
			_grdWORecords = value;
			if (_grdWORecords != null)
			{
				_grdWORecords.DoubleClick += value2;
			}
		}
	}

	internal virtual uiCtrlGridBar UiCtrlGridBar4
	{
		[DebuggerNonUserCode]
		get
		{
			return _UiCtrlGridBar4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_UiCtrlGridBar4 = value;
		}
	}

	internal virtual ComboBox cmbDepartments
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDepartments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbDepartments_SelectedIndexChanged;
			if (_cmbDepartments != null)
			{
				_cmbDepartments.SelectedIndexChanged -= value2;
			}
			_cmbDepartments = value;
			if (_cmbDepartments != null)
			{
				_cmbDepartments.SelectedIndexChanged += value2;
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

	public frmDefWorkOrderSequenceTemplate()
	{
		base.Load += frmDefWorkOrderSequenceTemplate_Load;
		base.KeyDown += frmDefWorkOrderSequenceTemplate_KeyDown;
		__ENCAddToList(this);
		intPkId = 0;
		seq = 1;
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
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.TabPgWorkOrderSequenceTemplate = new System.Windows.Forms.TabPage();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.grdWOTemplate = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar2 = new Candela.uiCtrlGridBar();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cmbDepartments = new System.Windows.Forms.ComboBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.cmbTemplates = new System.Windows.Forms.ComboBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblComments = new System.Windows.Forms.Label();
		this.lblCode = new System.Windows.Forms.Label();
		this.txtComments = new System.Windows.Forms.TextBox();
		this.txtCode = new System.Windows.Forms.TextBox();
		this.txtName = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.TabWorkOrderSequenceTemplate = new System.Windows.Forms.TabControl();
		this.TabPgRecords = new System.Windows.Forms.TabPage();
		this.GroupBox5 = new System.Windows.Forms.GroupBox();
		this.UiCtrlGridBar4 = new Candela.uiCtrlGridBar();
		this.grdWORecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1.SuspendLayout();
		this.TabPgWorkOrderSequenceTemplate.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWOTemplate).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.TabWorkOrderSequenceTemplate.SuspendLayout();
		this.TabPgRecords.SuspendLayout();
		this.GroupBox5.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdWORecords).BeginInit();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnExit;
		System.Drawing.Point location = new System.Drawing.Point(965, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		System.Drawing.Size size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button3.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button4 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button5.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button6 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button7.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button8 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button9.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button10 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button11.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button12 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button13.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button14 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Button button17 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button17.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button18 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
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
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1030, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 4;
		this.TabPgWorkOrderSequenceTemplate.Controls.Add(this.GroupBox3);
		this.TabPgWorkOrderSequenceTemplate.Controls.Add(this.GroupBox2);
		this.TabPgWorkOrderSequenceTemplate.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgWorkOrderSequenceTemplate = this.TabPgWorkOrderSequenceTemplate;
		location = new System.Drawing.Point(4, 22);
		tabPgWorkOrderSequenceTemplate.Location = location;
		System.Windows.Forms.TabPage tabPgWorkOrderSequenceTemplate2 = this.TabPgWorkOrderSequenceTemplate;
		margin = new System.Windows.Forms.Padding(0);
		tabPgWorkOrderSequenceTemplate2.Margin = margin;
		this.TabPgWorkOrderSequenceTemplate.Name = "TabPgWorkOrderSequenceTemplate";
		System.Windows.Forms.TabPage tabPgWorkOrderSequenceTemplate3 = this.TabPgWorkOrderSequenceTemplate;
		size = new System.Drawing.Size(1020, 530);
		tabPgWorkOrderSequenceTemplate3.Size = size;
		this.TabPgWorkOrderSequenceTemplate.TabIndex = 0;
		this.TabPgWorkOrderSequenceTemplate.Text = "Work Order Sequence Template";
		this.TabPgWorkOrderSequenceTemplate.UseVisualStyleBackColor = true;
		this.GroupBox3.Controls.Add(this.grdWOTemplate);
		this.GroupBox3.Controls.Add(this.UiCtrlGridBar2);
		this.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox3;
		location = new System.Drawing.Point(4, 166);
		groupBox.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox3;
		size = new System.Drawing.Size(1011, 361);
		groupBox2.Size = size;
		this.GroupBox3.TabIndex = 9;
		this.GroupBox3.TabStop = false;
		this.grdWOTemplate.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdWOTemplate.EmptyRows = true;
		this.grdWOTemplate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdWOTemplate.GroupByBoxVisible = false;
		this.grdWOTemplate.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdWOTemplate;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdWOTemplate.Name = "grdWOTemplate";
		this.grdWOTemplate.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdWOTemplate;
		size = new System.Drawing.Size(999, 315);
		gridEX2.Size = size;
		this.grdWOTemplate.TabIndex = 6;
		this.grdWOTemplate.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdWOTemplate.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar2;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar2.MyGrid = this.grdWOTemplate;
		this.UiCtrlGridBar2.Name = "UiCtrlGridBar2";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar2;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar2.TabIndex = 3;
		this.UiCtrlGridBar2.TabStop = false;
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(4, 246);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(1011, 281);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.GroupBox1.Controls.Add(this.cmbDepartments);
		this.GroupBox1.Controls.Add(this.Label2);
		this.GroupBox1.Controls.Add(this.cmbTemplates);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.lblComments);
		this.GroupBox1.Controls.Add(this.lblCode);
		this.GroupBox1.Controls.Add(this.txtComments);
		this.GroupBox1.Controls.Add(this.txtCode);
		this.GroupBox1.Controls.Add(this.txtName);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox1;
		location = new System.Drawing.Point(4, 6);
		groupBox5.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox1;
		size = new System.Drawing.Size(1010, 154);
		groupBox6.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.cmbDepartments.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cmbDepartments;
		location = new System.Drawing.Point(125, 107);
		comboBox.Location = location;
		this.cmbDepartments.Name = "cmbDepartments";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbDepartments;
		size = new System.Drawing.Size(131, 21);
		comboBox2.Size = size;
		this.cmbDepartments.TabIndex = 3;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(31, 110);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(67, 13);
		label2.Size = size;
		this.Label2.TabIndex = 91;
		this.Label2.Text = "Departments";
		this.cmbTemplates.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox3 = this.cmbTemplates;
		location = new System.Drawing.Point(459, 32);
		comboBox3.Location = location;
		this.cmbTemplates.Name = "cmbTemplates";
		System.Windows.Forms.ComboBox comboBox4 = this.cmbTemplates;
		size = new System.Drawing.Size(205, 21);
		comboBox4.Size = size;
		this.cmbTemplates.TabIndex = 4;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label1;
		location = new System.Drawing.Point(348, 36);
		label3.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label4 = this.Label1;
		size = new System.Drawing.Size(95, 13);
		label4.Size = size;
		this.Label1.TabIndex = 91;
		this.Label1.Text = "Existing Templates";
		System.Windows.Forms.Label label5 = this.lblComments;
		location = new System.Drawing.Point(348, 66);
		label5.Location = location;
		this.lblComments.Name = "lblComments";
		System.Windows.Forms.Label label6 = this.lblComments;
		size = new System.Drawing.Size(67, 15);
		label6.Size = size;
		this.lblComments.TabIndex = 92;
		this.lblComments.Text = "Comments";
		System.Windows.Forms.Label label7 = this.lblCode;
		location = new System.Drawing.Point(31, 73);
		label7.Location = location;
		this.lblCode.Name = "lblCode";
		System.Windows.Forms.Label label8 = this.lblCode;
		size = new System.Drawing.Size(88, 15);
		label8.Size = size;
		this.lblCode.TabIndex = 90;
		this.lblCode.Text = "Template Code";
		System.Windows.Forms.TextBox textBox = this.txtComments;
		location = new System.Drawing.Point(459, 59);
		textBox.Location = location;
		this.txtComments.MaxLength = 250;
		this.txtComments.Multiline = true;
		this.txtComments.Name = "txtComments";
		System.Windows.Forms.TextBox textBox2 = this.txtComments;
		size = new System.Drawing.Size(205, 86);
		textBox2.Size = size;
		this.txtComments.TabIndex = 5;
		System.Windows.Forms.TextBox textBox3 = this.txtCode;
		location = new System.Drawing.Point(125, 71);
		textBox3.Location = location;
		this.txtCode.MaxLength = 50;
		this.txtCode.Name = "txtCode";
		System.Windows.Forms.TextBox textBox4 = this.txtCode;
		size = new System.Drawing.Size(131, 20);
		textBox4.Size = size;
		this.txtCode.TabIndex = 2;
		this.txtCode.Tag = "IsRequired";
		System.Windows.Forms.TextBox textBox5 = this.txtName;
		location = new System.Drawing.Point(125, 37);
		textBox5.Location = location;
		this.txtName.MaxLength = 50;
		this.txtName.Name = "txtName";
		System.Windows.Forms.TextBox textBox6 = this.txtName;
		size = new System.Drawing.Size(131, 20);
		textBox6.Size = size;
		this.txtName.TabIndex = 1;
		this.txtName.Tag = "IsRequired";
		System.Windows.Forms.Label label9 = this.lblName;
		location = new System.Drawing.Point(30, 38);
		label9.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label10 = this.lblName;
		size = new System.Drawing.Size(141, 15);
		label10.Size = size;
		this.lblName.TabIndex = 89;
		this.lblName.Text = "Template Name";
		this.TabWorkOrderSequenceTemplate.Controls.Add(this.TabPgWorkOrderSequenceTemplate);
		this.TabWorkOrderSequenceTemplate.Controls.Add(this.TabPgRecords);
		System.Windows.Forms.TabControl tabWorkOrderSequenceTemplate = this.TabWorkOrderSequenceTemplate;
		location = new System.Drawing.Point(0, 0);
		tabWorkOrderSequenceTemplate.Location = location;
		System.Windows.Forms.TabControl tabWorkOrderSequenceTemplate2 = this.TabWorkOrderSequenceTemplate;
		margin = new System.Windows.Forms.Padding(0);
		tabWorkOrderSequenceTemplate2.Margin = margin;
		this.TabWorkOrderSequenceTemplate.Name = "TabWorkOrderSequenceTemplate";
		System.Windows.Forms.TabControl tabWorkOrderSequenceTemplate3 = this.TabWorkOrderSequenceTemplate;
		location = new System.Drawing.Point(0, 0);
		tabWorkOrderSequenceTemplate3.Padding = location;
		this.TabWorkOrderSequenceTemplate.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabWorkOrderSequenceTemplate4 = this.TabWorkOrderSequenceTemplate;
		size = new System.Drawing.Size(1028, 556);
		tabWorkOrderSequenceTemplate4.Size = size;
		this.TabWorkOrderSequenceTemplate.TabIndex = 0;
		this.TabPgRecords.Controls.Add(this.GroupBox5);
		System.Windows.Forms.TabPage tabPgRecords = this.TabPgRecords;
		location = new System.Drawing.Point(4, 22);
		tabPgRecords.Location = location;
		this.TabPgRecords.Name = "TabPgRecords";
		System.Windows.Forms.TabPage tabPgRecords2 = this.TabPgRecords;
		margin = new System.Windows.Forms.Padding(3);
		tabPgRecords2.Padding = margin;
		System.Windows.Forms.TabPage tabPgRecords3 = this.TabPgRecords;
		size = new System.Drawing.Size(1020, 530);
		tabPgRecords3.Size = size;
		this.TabPgRecords.TabIndex = 1;
		this.TabPgRecords.Text = "Records";
		this.TabPgRecords.UseVisualStyleBackColor = true;
		this.GroupBox5.Controls.Add(this.UiCtrlGridBar4);
		this.GroupBox5.Controls.Add(this.grdWORecords);
		this.GroupBox5.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox7 = this.GroupBox5;
		location = new System.Drawing.Point(3, 3);
		groupBox7.Location = location;
		this.GroupBox5.Name = "GroupBox5";
		System.Windows.Forms.GroupBox groupBox8 = this.GroupBox5;
		size = new System.Drawing.Size(1014, 524);
		groupBox8.Size = size;
		this.GroupBox5.TabIndex = 0;
		this.GroupBox5.TabStop = false;
		Candela.uiCtrlGridBar uiCtrlGridBar4 = this.UiCtrlGridBar4;
		location = new System.Drawing.Point(5, 16);
		uiCtrlGridBar4.Location = location;
		this.UiCtrlGridBar4.MyGrid = this.grdWORecords;
		this.UiCtrlGridBar4.Name = "UiCtrlGridBar4";
		Candela.uiCtrlGridBar uiCtrlGridBar5 = this.UiCtrlGridBar4;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar5.Size = size;
		this.UiCtrlGridBar4.TabIndex = 7;
		this.UiCtrlGridBar4.TabStop = false;
		this.grdWORecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdWORecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdWORecords.EmptyRows = true;
		this.grdWORecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.grdWORecords.GroupByBoxVisible = false;
		this.grdWORecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX3 = this.grdWORecords;
		location = new System.Drawing.Point(7, 51);
		gridEX3.Location = location;
		Janus.Windows.GridEX.GridEX gridEX4 = this.grdWORecords;
		margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
		gridEX4.Margin = margin;
		this.grdWORecords.Name = "grdWORecords";
		this.grdWORecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX5 = this.grdWORecords;
		size = new System.Drawing.Size(1001, 473);
		gridEX5.Size = size;
		this.grdWORecords.TabIndex = 6;
		this.grdWORecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdWORecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1020, 694);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabWorkOrderSequenceTemplate);
		this.KeyPreview = true;
		this.Name = "frmDefWorkOrderSequenceTemplate";
		this.Tag = "frmDefWorkOrderSequenceTemplate";
		this.Text = "Work Order Sequence Template";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabPgWorkOrderSequenceTemplate.ResumeLayout(false);
		this.GroupBox3.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdWOTemplate).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.TabWorkOrderSequenceTemplate.ResumeLayout(false);
		this.TabPgRecords.ResumeLayout(false);
		this.GroupBox5.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdWORecords).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		grdWOTemplate.RootTable.Columns[0].FormatString = "";
		grdWOTemplate.RootTable.Columns[0].Visible = false;
		grdWOTemplate.RootTable.Columns[2].Width = 60;
		grdWOTemplate.RootTable.Columns[2].EditType = EditType.TextBox;
		grdWOTemplate.RootTable.Columns[2].FormatString = "";
		grdWOTemplate.RootTable.Columns[2].Selectable = true;
		grdWOTemplate.RootTable.Columns[2].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
		grdWOTemplate.RootTable.Columns[3].Width = 120;
		grdWOTemplate.RootTable.Columns[3].FormatString = "";
		grdWOTemplate.RootTable.Columns[1].Width = 120;
		grdWOTemplate.RootTable.Columns[1].FormatString = "";
		grdWOTemplate.RootTable.Columns[3].EditType = EditType.NoEdit;
		grdWOTemplate.RootTable.Columns[1].EditType = EditType.NoEdit;
		grdWOTemplate.RootTable.Columns["Delete"].ButtonStyle = ButtonStyle.ButtonCell;
		grdWOTemplate.RootTable.Columns["Delete"].ButtonDisplayMode = CellButtonDisplayMode.Always;
		DataView filterDataFromDataTable = global::Utility.Utility.GetFilterDataFromDataTable((DataTable)global::Utility.Utility.gObjMyAppHashTable[global::Utility.Utility.EnumHashTableKeyConstants.GetLanguageBasedControlList.ToString()], "[Control Type] = 'DataDictionary' AND [Control Name] ='btnGridDelete'");
		try
		{
			grdWOTemplate.RootTable.Columns["Delete"].ButtonText = filterDataFromDataTable[0][global::Utility.Utility.gstrSystemLanguage].ToString();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdWOTemplate.Name, grdWOTemplate);
	}

	void IGeneral.ApplyGridSettings(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ApplyGridSettings
		this.ApplyGridSettings(Condition);
	}

	public void ApplyRecordsGridSettings(string Condition = "")
	{
		grdWORecords.RootTable.Columns[0].FormatString = "";
		grdWORecords.RootTable.Columns[0].Visible = false;
		grdWORecords.RootTable.Columns[4].FormatString = "";
		grdWORecords.RootTable.Columns[4].Visible = false;
		grdWORecords.RootTable.Columns[2].Visible = true;
		grdWORecords.RootTable.Columns[2].FormatString = "";
		grdWORecords.RootTable.Columns[1].FormatString = "";
		grdWORecords.RootTable.Columns[2].Width = 120;
		grdWORecords.RootTable.Columns[1].Width = 120;
		grdWORecords.RootTable.Columns[3].FormatString = "";
		grdWORecords.RootTable.Columns[3].Width = 150;
		grdWORecords.RootTable.Columns[5].FormatString = "";
		grdWORecords.RootTable.Columns[5].Visible = true;
		grdWORecords.RootTable.Columns[6].FormatString = "";
		grdWORecords.RootTable.Columns[6].Visible = true;
		grdWORecords.RootTable.Columns[7].FormatString = "";
		grdWORecords.RootTable.Columns[7].Visible = true;
		grdWORecords.RootTable.Columns[8].FormatString = "";
		grdWORecords.RootTable.Columns[8].Visible = true;
		ModUtlGlobalFunctions.ApplyGridCaptions(Name, grdWORecords.Name, grdWORecords);
	}

	public void ApplySecurity(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		try
		{
			txtName.Enabled = true;
			txtCode.Enabled = true;
			txtComments.Enabled = true;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Disabled.ToString(), TextCompare: false) == 0)
			{
				txtName.Text = "";
				txtCode.Text = "";
				txtComments.Text = "";
				txtName.Enabled = false;
				txtCode.Enabled = false;
				txtComments.Enabled = false;
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
				grdWOTemplate.Enabled = false;
				grdWORecords.Enabled = true;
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
				grdWOTemplate.Enabled = true;
				grdWORecords.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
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
				grdWOTemplate.Enabled = true;
				grdWORecords.Enabled = true;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) == 0)
			{
				btnNew.Enabled = true;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(Mode);
				grdWOTemplate.Enabled = false;
				grdWORecords.Enabled = true;
			}
			if (mobjControlList["btnExport"] == null)
			{
				UiCtrlGridBar2.btnExport.Enabled = false;
				UiCtrlGridBar2.btnCSV.Enabled = false;
				UiCtrlGridBar4.btnExport.Enabled = false;
				UiCtrlGridBar4.btnCSV.Enabled = false;
			}
			if (mobjControlList["btnPrint"] == null)
			{
				UiCtrlGridBar2.btnPrint.Enabled = false;
				UiCtrlGridBar4.btnPrint.Enabled = false;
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
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "BackEndDeleteValidation"))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button2);
					if (dialogResult == DialogResult.Yes && new WorkOrderTemplateDAL().Deleted(mobjModel, intPkId))
					{
						int num = grdWORecords.Row;
						GetAllRecords();
						FillCombos();
						grdWORecords_SelectionChanged(null, null);
						if (num > grdWORecords.RowCount - 1)
						{
							num = grdWORecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdWORecords.Row = num;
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
			cmbDepartments.ValueMember = "DeptId";
			cmbDepartments.DisplayMember = "Department Name";
			DataTable all = new DepartmentsDAL().GetAll();
			DataRow dataRow = all.NewRow();
			dataRow[0] = 0;
			dataRow[1] = ModUtlVariables.gstrComboZeroIndexString;
			dataRow[3] = string.Empty;
			all.Rows.InsertAt(dataRow, 0);
			cmbDepartments.DataSource = all;
			cmbDepartments.DropDownStyle = ComboBoxStyle.DropDown;
			cmbDepartments.AutoCompleteSource = AutoCompleteSource.ListItems;
			cmbDepartments.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			DataTable all2 = new WorkOrderTemplateDAL().GetAll();
			DataRow dataRow2 = all2.NewRow();
			dataRow2["SeqTempId"] = 0;
			dataRow2["SeqTempName"] = ModUtlVariables.gstrComboZeroIndexString;
			all2.Rows.InsertAt(dataRow2, 0);
			cmbTemplates.DisplayMember = "SeqTempName";
			cmbTemplates.ValueMember = "SeqTempId";
			cmbTemplates.DataSource = all2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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
				mobjModel = new WorkOrderTemplate();
				WorkOrderTemplate workOrderTemplate = mobjModel;
				workOrderTemplate.SeqTemplateId = intPkId;
				workOrderTemplate.SeqTemplateName = txtName.Text.Trim();
				workOrderTemplate.SeqTemplateCode = txtCode.Text.Trim();
				workOrderTemplate.Comments = txtComments.Text.Trim();
				workOrderTemplate.EnteredUserId = ModUtlVariables.gObjUserInfo.UserID;
				workOrderTemplate.EditedUserId = ModUtlVariables.gObjUserInfo.UserID;
				workOrderTemplate.EnteredDate = DateTime.Now;
				workOrderTemplate.EditedDate = DateTime.Now;
				workOrderTemplate.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				workOrderTemplate.ActivityLog.ScreenTitle = "Work Order Sequence Template";
				workOrderTemplate.ActivityLog.LogGroup = "Production -> Configuration ";
				workOrderTemplate.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
				List<WorkOrderTemplateDetail> list = new List<WorkOrderTemplateDetail>();
				mobjModelDetail = new WorkOrderTemplateDetail();
				DataTable dataTable = (DataTable)grdWOTemplate.DataSource;
				dataTable.AcceptChanges();
				DataView defaultView = dataTable.DefaultView;
				defaultView.Sort = "SequenceNo asc";
				foreach (DataRowView item in defaultView)
				{
					DataRow row = item.Row;
					WorkOrderTemplateDetail workOrderTemplateDetail = mobjModelDetail;
					workOrderTemplateDetail.DeptId = (int)Math.Round(Conversion.Val(row[0].ToString()));
					workOrderTemplateDetail.SequenceNo = (int)Math.Round(Conversion.Val(row[2].ToString()));
					workOrderTemplateDetail.DepartmentType = row[3].ToString();
					workOrderTemplateDetail = null;
					list.Add(mobjModelDetail);
					mobjModelDetail = new WorkOrderTemplateDetail();
				}
				workOrderTemplate.WorkOederTemplateDetail = list;
				workOrderTemplate = null;
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if (ex2.Message.Contains("Unique values"))
				{
					MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("Sequence No is not unique"));
				}
				else
				{
					MessageBox.Show(ex2.ToString());
				}
				ProjectData.ClearProjectError();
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
		try
		{
			DataTable all = new WorkOrderTemplateDAL().GetAll();
			grdWORecords.DataSource = all;
			grdWORecords.RetrieveStructure();
			ApplyRecordsGridSettings();
			if (grdWORecords.RecordCount == 0)
			{
				grdWORecords_DoubleClick(null, null);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.GetAllRecords(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in GetAllRecords
		this.GetAllRecords(Condition);
	}

	public void GetTemplateDetail(string Condition = "")
	{
		try
		{
			if (cmbTemplates.SelectedIndex > 0)
			{
				DataTable allDetail = new WorkOrderTemplateDAL().GetAllDetail();
				DataView dataView = new DataView();
				dataView = global::Utility.Utility.GetFilterDataFromDataTable(allDetail, "[SeqTempId] = " + Conversions.ToString(Conversions.ToInteger(cmbTemplates.SelectedValue)));
				DataTable dataTable = dataView.ToTable("TemplateDetails");
				dataTable.Columns.Remove("SeqTempId");
				grdWOTemplate.DataSource = dataTable;
				grdWOTemplate.RetrieveStructure();
				ApplyGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		checked
		{
			try
			{
				if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
				{
					DataTable dataTable = (DataTable)grdWOTemplate.DataSource;
					int num = 0;
					if (dataTable != null)
					{
						num = dataTable.Rows.Count;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtName.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgNameRequired"));
						txtName.Focus();
						return false;
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtCode.Text.Trim(), string.Empty, TextCompare: false) == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgCodeRequired"));
						txtCode.Focus();
						return false;
					}
					if (num == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("There must be atleast one Department");
						grdWOTemplate.Focus();
						return false;
					}
					FillModel();
					int num2 = 0;
					int sequenceNo = default(int);
					foreach (WorkOrderTemplateDetail item in mobjModel.WorkOederTemplateDetail)
					{
						if ((num2 == 0) & (item.SequenceNo != 1))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Set First Sequence No = 1 ");
							grdWOTemplate.Focus();
							return false;
						}
						int num3 = 0;
						foreach (WorkOrderTemplateDetail item2 in mobjModel.WorkOederTemplateDetail)
						{
							if (num3 != num2 && item.SequenceNo == item2.SequenceNo)
							{
								ModUtlGlobalFunctions.ShowValidationMessage("Cannot Save: Remove Duplicate Sequence No ");
								grdWOTemplate.Focus();
								return false;
							}
							num3++;
						}
						int num4 = sequenceNo;
						sequenceNo = item.SequenceNo;
						if (sequenceNo - num4 != 1)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Incorrect Sequence No values ");
							grdWOTemplate.Focus();
							return false;
						}
						num2++;
					}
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
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		try
		{
			intPkId = 0;
			seq = 1;
			txtName.Text = string.Empty;
			txtName.Tag = null;
			txtCode.Text = string.Empty;
			txtComments.Text = string.Empty;
			cmbDepartments.SelectedValue = 0;
			cmbTemplates.SelectedValue = 0;
			txtName.Focus();
			grdWOTemplate.DataSource = null;
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
	}

	void IGeneral.ReSetControls(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in ReSetControls
		this.ReSetControls(Condition);
	}

	public bool Save(string Condition = "")
	{
		bool result = default(bool);
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new WorkOrderTemplateDAL().Add(mobjModel))
				{
					GetAllRecords();
					ReSetControls();
					FillCombos();
				}
				result = true;
				return result;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (ex2.Message.Contains("IX_tblmmDefSeqTempName"))
			{
				MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"));
				txtName.Focus();
			}
			else if (ex2.Message.Contains("IX_tblmmDefSeqTempCode"))
			{
				MessageBox.Show(ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateCode"));
				txtCode.Focus();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ex2.Message, TextCompare: false) != 0)
				{
					throw ex2;
				}
				txtName.Focus();
			}
			ProjectData.ClearProjectError();
		}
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
				btnFirst.Enabled = true;
				btnPrevious.Enabled = true;
				btnNext.Enabled = true;
				btnLast.Enabled = true;
				break;
			case global::Utility.Utility.EnumDataMode.Disabled:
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

	public bool Update(string Condition = "")
	{
		checked
		{
			try
			{
				if (IsValidate(global::Utility.Utility.EnumDataMode.Edit))
				{
					DialogResult dialogResult = DialogResult.Yes;
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
					if (dialogResult == DialogResult.Yes && new WorkOrderTemplateDAL().Update(mobjModel, intPkId))
					{
						GetAllRecords();
						short num = (short)(grdWORecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdWORecords.GetRow(num2).Cells[0].Value, mobjModel.SeqTemplateId, TextCompare: false))
							{
								grdWORecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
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
	}

	bool IGeneral.Update(string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	private void frmDefWorkOrderSequenceTemplate_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			GetAllRecords();
			ReSetControls();
			ActiveControl = cmbDepartments;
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
				TabWorkOrderSequenceTemplate.SelectedIndex = 0;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnSave.Name, TextCompare: false) == 0)
			{
				Save();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnUpdate.Name, TextCompare: false) == 0)
			{
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdWORecords_DoubleClick(null, null);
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
		finally
		{
			mobjModel = null;
		}
	}

	private void cmbDepartments_SelectedIndexChanged(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (cmbDepartments.SelectedIndex > 0)
				{
					DataTable dataTable = new DataTable();
					if (grdWOTemplate.DataSource != null)
					{
						dataTable = (DataTable)grdWOTemplate.DataSource;
					}
					else
					{
						dataTable.Columns.Add("DeptId");
						dataTable.Columns.Add("DeptName");
						dataTable.Columns.Add("SequenceNO", typeof(int));
						dataTable.Columns.Add("DepartmentType");
						dataTable.Columns.Add("Delete");
					}
					if (dataTable.Rows.Count == 0)
					{
						seq = 1;
					}
					string strSql = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(string.Concat(string.Concat("select DeptId,DeptName As [DeptName],'" + Conversions.ToString(seq), "'   As [SequenceNo], DeptType As [DepartmentType],'Delete' AS [Delete] From tblmmdefDepartment "), "where DeptId = "), cmbDepartments.SelectedValue), ""));
					DataRow dataRow = new DALReports().ReturnDataRow(strSql);
					DataRow[] array = dataTable.Select("DeptId = " + dataRow["DeptId"].ToString());
					if (array.Length <= 0)
					{
						dataTable.ImportRow(dataRow);
						dataTable.AcceptChanges();
						seq++;
						dataTable.DefaultView.Sort = "SequenceNo asc";
						grdWOTemplate.DataSource = dataTable;
						grdWOTemplate.RetrieveStructure();
						ApplyGridSettings();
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

	private void grdWOTemplate_ColumnButtonClick(object sender, ColumnActionEventArgs e)
	{
		try
		{
			grdWOTemplate.AllowDelete = InheritableBoolean.True;
			grdWOTemplate.Delete();
			DataTable dataTable = (DataTable)grdWOTemplate.DataSource;
			dataTable.AcceptChanges();
			FillModel();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefWorkOrderSequenceTemplate_KeyDown(object sender, KeyEventArgs e)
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
			else if (e.Control & (e.KeyCode == Keys.E))
			{
				if (btnCancel.Enabled)
				{
					grdWORecords_DoubleClick(null, null);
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
		finally
		{
		}
	}

	private void grdWORecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataTable)grdWORecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdWORecords.GetRow() == null)
				{
					return;
				}
				if (grdWORecords.GetRow().RowType == RowType.TotalRow)
				{
					grdWORecords.Row = checked(grdWORecords.Row - 1);
				}
				else if (grdWORecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdWORecords.GetValue(0).ToString())));
					txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(1).ToString()), " ", grdWORecords.GetValue(1).ToString()));
					txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(2).ToString()), " ", grdWORecords.GetValue(2).ToString()));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(3).ToString()), " ", grdWORecords.GetValue(3).ToString()));
					string strCondition = Convert.ToString(intPkId);
					DataTable allDetail = new WorkOrderTemplateDAL().GetAllDetail(strCondition);
					grdWOTemplate.DataSource = allDetail;
					grdWOTemplate.RetrieveStructure();
					ApplyGridSettings();
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdWORecords.GetValue(4).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					}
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

	private void grdWORecords_DoubleClick(object sender, EventArgs e)
	{
		try
		{
			TabWorkOrderSequenceTemplate.SelectedIndex = 0;
			if (((DataTable)grdWORecords.DataSource).Rows.Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdWORecords.GetRow() == null)
				{
					return;
				}
				if (grdWORecords.GetRow().RowType == RowType.TotalRow)
				{
					grdWORecords.Row = checked(grdWORecords.Row - 1);
				}
				else if (grdWORecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(0).ToString()), 0, Convert.ToInt32(grdWORecords.GetValue(0).ToString())));
					txtName.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(1).ToString()), " ", grdWORecords.GetValue(1).ToString()));
					txtCode.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(2).ToString()), " ", grdWORecords.GetValue(2).ToString()));
					txtComments.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdWORecords.GetValue(3).ToString()), " ", grdWORecords.GetValue(3).ToString()));
					string strCondition = Convert.ToString(intPkId);
					DataTable allDetail = new WorkOrderTemplateDAL().GetAllDetail(strCondition);
					grdWOTemplate.DataSource = allDetail;
					grdWOTemplate.RetrieveStructure();
					ApplyGridSettings();
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdWORecords.GetValue(4).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.ReadOnly);
					}
					else
					{
						ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					}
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

	private void cmbTemplates_SelectedIndexChanged(object sender, EventArgs e)
	{
		GetTemplateDetail();
		cmbDepartments.Focus();
	}

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdWORecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdWORecords.Row > 0)
					{
						grdWORecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdWORecords.Row >= 0)
					{
						grdWORecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdWORecords.Row = grdWORecords.RowCount - 1;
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

	private void txtName_Validating(object sender, CancelEventArgs e)
	{
		if (txtCode.Text.Trim().Length == 0)
		{
			txtCode.Text = txtName.Text.Trim();
		}
	}

	private void grdWOTemplate_UpdatingCell(object sender, UpdatingCellEventArgs e)
	{
		try
		{
			if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(e.Value.ToString(), " ", TextCompare: false) == 0)
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				e.Cancel = true;
			}
			else if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(e.Value)))
			{
				e.Value = RuntimeHelpers.GetObjectValue(e.InitialValue);
				e.Cancel = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void TabWorkOrderSequenceTemplate_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (TabWorkOrderSequenceTemplate.SelectedIndex == 1)
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
			grdWORecords_SelectionChanged(null, null);
		}
		else if (TabWorkOrderSequenceTemplate.SelectedIndex == 0)
		{
			DataTable dataTable = (DataTable)grdWORecords.DataSource;
			if ((dataTable.Rows.Count == 0) | (intPkId == 0))
			{
				ApplySecurity(global::Utility.Utility.EnumDataMode.New);
			}
		}
	}
}
