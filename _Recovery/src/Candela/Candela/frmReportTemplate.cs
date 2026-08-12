using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmReportTemplate : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("lblReportReference")]
	private Label _lblReportReference;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtTemplateName")]
	private TextBox _txtTemplateName;

	[AccessedThroughProperty("rdbDefaultYes")]
	private RadioButton _rdbDefaultYes;

	[AccessedThroughProperty("rdbDefaultNo")]
	private RadioButton _rdbDefaultNo;

	[AccessedThroughProperty("rdbFromDateRelative")]
	private RadioButton _rdbFromDateRelative;

	[AccessedThroughProperty("rdbFromDateFixed")]
	private RadioButton _rdbFromDateFixed;

	[AccessedThroughProperty("lblFrom")]
	private Label _lblFrom;

	[AccessedThroughProperty("dtpFrom")]
	private DateTimePicker _dtpFrom;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("txtDaysFrom")]
	private TextBox _txtDaysFrom;

	[AccessedThroughProperty("txtDaysTo")]
	private TextBox _txtDaysTo;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("dtpTo")]
	private DateTimePicker _dtpTo;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("rdbToDateRelative")]
	private RadioButton _rdbToDateRelative;

	[AccessedThroughProperty("rdbToDateFixed")]
	private RadioButton _rdbToDateFixed;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("txtReportTitle")]
	private TextBox _txtReportTitle;

	[AccessedThroughProperty("rdbReportTypeAdvance")]
	private RadioButton _rdbReportTypeAdvance;

	[AccessedThroughProperty("rdbReportTypeBasic")]
	private RadioButton _rdbReportTypeBasic;

	[AccessedThroughProperty("txtQuery")]
	private TextBox _txtQuery;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("btnNew")]
	private Button _btnNew;

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("txtCodeTo")]
	private TextBox _txtCodeTo;

	[AccessedThroughProperty("txtCodeFrom")]
	private TextBox _txtCodeFrom;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	private uiCtrlReportTemplate _Control;

	private ReportTemplate objModel;

	internal virtual Label lblReportReference
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblReportReference;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblReportReference = value;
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

	internal virtual TextBox txtTemplateName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTemplateName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = txtTemplateName_Leave;
			if (_txtTemplateName != null)
			{
				_txtTemplateName.Leave -= value2;
			}
			_txtTemplateName = value;
			if (_txtTemplateName != null)
			{
				_txtTemplateName.Leave += value2;
			}
		}
	}

	internal virtual RadioButton rdbDefaultYes
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbDefaultYes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbDefaultYes = value;
		}
	}

	internal virtual RadioButton rdbDefaultNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbDefaultNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbDefaultNo = value;
		}
	}

	internal virtual RadioButton rdbFromDateRelative
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbFromDateRelative;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbFromDateFixed_CheckedChanged;
			if (_rdbFromDateRelative != null)
			{
				_rdbFromDateRelative.CheckedChanged -= value2;
			}
			_rdbFromDateRelative = value;
			if (_rdbFromDateRelative != null)
			{
				_rdbFromDateRelative.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdbFromDateFixed
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbFromDateFixed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbFromDateFixed_CheckedChanged;
			if (_rdbFromDateFixed != null)
			{
				_rdbFromDateFixed.CheckedChanged -= value2;
			}
			_rdbFromDateFixed = value;
			if (_rdbFromDateFixed != null)
			{
				_rdbFromDateFixed.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblFrom = value;
		}
	}

	internal virtual DateTimePicker dtpFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpFrom = value;
		}
	}

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual TextBox txtDaysFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDaysFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDaysFrom = value;
		}
	}

	internal virtual TextBox txtDaysTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDaysTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDaysTo = value;
		}
	}

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual DateTimePicker dtpTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpTo = value;
		}
	}

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual RadioButton rdbToDateRelative
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbToDateRelative;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbToDateFixed_CheckedChanged;
			if (_rdbToDateRelative != null)
			{
				_rdbToDateRelative.CheckedChanged -= value2;
			}
			_rdbToDateRelative = value;
			if (_rdbToDateRelative != null)
			{
				_rdbToDateRelative.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton rdbToDateFixed
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbToDateFixed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = rdbToDateFixed_CheckedChanged;
			if (_rdbToDateFixed != null)
			{
				_rdbToDateFixed.CheckedChanged -= value2;
			}
			_rdbToDateFixed = value;
			if (_rdbToDateFixed != null)
			{
				_rdbToDateFixed.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual TextBox txtReportTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtReportTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtReportTitle = value;
		}
	}

	internal virtual RadioButton rdbReportTypeAdvance
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbReportTypeAdvance;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbReportTypeAdvance = value;
		}
	}

	internal virtual RadioButton rdbReportTypeBasic
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdbReportTypeBasic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdbReportTypeBasic = value;
		}
	}

	internal virtual TextBox txtQuery
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtQuery;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtQuery = value;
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
			EventHandler value2 = btnNew_Click;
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

	internal virtual Panel Panel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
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

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual TextBox txtCodeTo
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCodeTo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCodeTo = value;
		}
	}

	internal virtual TextBox txtCodeFrom
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtCodeFrom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtCodeFrom = value;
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

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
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

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	public uiCtrlReportTemplate Control
	{
		set
		{
			_Control = value;
		}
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
		this.lblReportReference = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtTemplateName = new System.Windows.Forms.TextBox();
		this.rdbDefaultYes = new System.Windows.Forms.RadioButton();
		this.rdbDefaultNo = new System.Windows.Forms.RadioButton();
		this.rdbFromDateRelative = new System.Windows.Forms.RadioButton();
		this.rdbFromDateFixed = new System.Windows.Forms.RadioButton();
		this.lblFrom = new System.Windows.Forms.Label();
		this.dtpFrom = new System.Windows.Forms.DateTimePicker();
		this.Label6 = new System.Windows.Forms.Label();
		this.txtDaysFrom = new System.Windows.Forms.TextBox();
		this.txtDaysTo = new System.Windows.Forms.TextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.dtpTo = new System.Windows.Forms.DateTimePicker();
		this.Label8 = new System.Windows.Forms.Label();
		this.rdbToDateRelative = new System.Windows.Forms.RadioButton();
		this.rdbToDateFixed = new System.Windows.Forms.RadioButton();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.txtReportTitle = new System.Windows.Forms.TextBox();
		this.rdbReportTypeAdvance = new System.Windows.Forms.RadioButton();
		this.rdbReportTypeBasic = new System.Windows.Forms.RadioButton();
		this.txtQuery = new System.Windows.Forms.TextBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnDelete = new System.Windows.Forms.Button();
		this.txtCodeTo = new System.Windows.Forms.TextBox();
		this.txtCodeFrom = new System.Windows.Forms.TextBox();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.btnSave = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Panel1.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.Panel2.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.lblReportReference.AutoSize = true;
		this.lblReportReference.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.lblReportReference;
		System.Drawing.Point location = new System.Drawing.Point(12, 11);
		label.Location = location;
		this.lblReportReference.Name = "lblReportReference";
		System.Windows.Forms.Label label2 = this.lblReportReference;
		System.Drawing.Size size = new System.Drawing.Size(95, 13);
		label2.Size = size;
		this.lblReportReference.TabIndex = 0;
		this.lblReportReference.Text = "Report Refenence";
		this.lblReportReference.Visible = false;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(12, 33);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(82, 13);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Template Name";
		System.Windows.Forms.TextBox textBox = this.txtTemplateName;
		location = new System.Drawing.Point(109, 30);
		textBox.Location = location;
		this.txtTemplateName.Name = "txtTemplateName";
		System.Windows.Forms.TextBox textBox2 = this.txtTemplateName;
		size = new System.Drawing.Size(379, 20);
		textBox2.Size = size;
		this.txtTemplateName.TabIndex = 2;
		this.rdbDefaultYes.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdbDefaultYes;
		location = new System.Drawing.Point(58, 4);
		radioButton.Location = location;
		this.rdbDefaultYes.Name = "rdbDefaultYes";
		System.Windows.Forms.RadioButton radioButton2 = this.rdbDefaultYes;
		size = new System.Drawing.Size(43, 17);
		radioButton2.Size = size;
		this.rdbDefaultYes.TabIndex = 4;
		this.rdbDefaultYes.Text = "Yes";
		this.rdbDefaultYes.UseVisualStyleBackColor = true;
		this.rdbDefaultNo.AutoSize = true;
		this.rdbDefaultNo.Checked = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdbDefaultNo;
		location = new System.Drawing.Point(13, 4);
		radioButton3.Location = location;
		this.rdbDefaultNo.Name = "rdbDefaultNo";
		System.Windows.Forms.RadioButton radioButton4 = this.rdbDefaultNo;
		size = new System.Drawing.Size(39, 17);
		radioButton4.Size = size;
		this.rdbDefaultNo.TabIndex = 5;
		this.rdbDefaultNo.TabStop = true;
		this.rdbDefaultNo.Text = "No";
		this.rdbDefaultNo.UseVisualStyleBackColor = true;
		this.rdbFromDateRelative.AutoSize = true;
		this.rdbFromDateRelative.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton radioButton5 = this.rdbFromDateRelative;
		location = new System.Drawing.Point(69, 4);
		radioButton5.Location = location;
		this.rdbFromDateRelative.Name = "rdbFromDateRelative";
		System.Windows.Forms.RadioButton radioButton6 = this.rdbFromDateRelative;
		size = new System.Drawing.Size(64, 17);
		radioButton6.Size = size;
		this.rdbFromDateRelative.TabIndex = 8;
		this.rdbFromDateRelative.Text = "Relative";
		this.rdbFromDateRelative.UseVisualStyleBackColor = false;
		this.rdbFromDateFixed.AutoSize = true;
		this.rdbFromDateFixed.BackColor = System.Drawing.Color.Transparent;
		this.rdbFromDateFixed.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdbFromDateFixed;
		location = new System.Drawing.Point(13, 4);
		radioButton7.Location = location;
		this.rdbFromDateFixed.Name = "rdbFromDateFixed";
		System.Windows.Forms.RadioButton radioButton8 = this.rdbFromDateFixed;
		size = new System.Drawing.Size(50, 17);
		radioButton8.Size = size;
		this.rdbFromDateFixed.TabIndex = 7;
		this.rdbFromDateFixed.TabStop = true;
		this.rdbFromDateFixed.Text = "Fixed";
		this.rdbFromDateFixed.UseVisualStyleBackColor = false;
		this.lblFrom.AutoSize = true;
		this.lblFrom.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.lblFrom;
		location = new System.Drawing.Point(106, 118);
		label5.Location = location;
		this.lblFrom.Name = "lblFrom";
		System.Windows.Forms.Label label6 = this.lblFrom;
		size = new System.Drawing.Size(56, 13);
		label6.Size = size;
		this.lblFrom.TabIndex = 9;
		this.lblFrom.Text = "From Date";
		this.dtpFrom.CustomFormat = "dd/MM/yyyy";
		this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpFrom;
		location = new System.Drawing.Point(168, 115);
		dateTimePicker.Location = location;
		this.dtpFrom.Name = "dtpFrom";
		this.dtpFrom.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpFrom;
		size = new System.Drawing.Size(131, 20);
		dateTimePicker2.Size = size;
		this.dtpFrom.TabIndex = 10;
		this.Label6.AutoSize = true;
		this.Label6.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(305, 118);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(65, 13);
		label8.Size = size;
		this.Label6.TabIndex = 11;
		this.Label6.Text = "No. Of Days";
		System.Windows.Forms.TextBox textBox3 = this.txtDaysFrom;
		location = new System.Drawing.Point(397, 118);
		textBox3.Location = location;
		this.txtDaysFrom.Name = "txtDaysFrom";
		System.Windows.Forms.TextBox textBox4 = this.txtDaysFrom;
		size = new System.Drawing.Size(91, 20);
		textBox4.Size = size;
		this.txtDaysFrom.TabIndex = 12;
		System.Windows.Forms.TextBox textBox5 = this.txtDaysTo;
		location = new System.Drawing.Point(397, 170);
		textBox5.Location = location;
		this.txtDaysTo.Name = "txtDaysTo";
		System.Windows.Forms.TextBox textBox6 = this.txtDaysTo;
		size = new System.Drawing.Size(91, 20);
		textBox6.Size = size;
		this.txtDaysTo.TabIndex = 19;
		this.Label7.AutoSize = true;
		this.Label7.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(305, 173);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(65, 13);
		label10.Size = size;
		this.Label7.TabIndex = 18;
		this.Label7.Text = "No. Of Days";
		this.dtpTo.CustomFormat = "dd/MM/yyyy";
		this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker3 = this.dtpTo;
		location = new System.Drawing.Point(168, 170);
		dateTimePicker3.Location = location;
		this.dtpTo.Name = "dtpTo";
		this.dtpTo.ShowCheckBox = true;
		System.Windows.Forms.DateTimePicker dateTimePicker4 = this.dtpTo;
		size = new System.Drawing.Size(131, 20);
		dateTimePicker4.Size = size;
		this.dtpTo.TabIndex = 17;
		this.Label8.AutoSize = true;
		this.Label8.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label11 = this.Label8;
		location = new System.Drawing.Point(106, 173);
		label11.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label12 = this.Label8;
		size = new System.Drawing.Size(46, 13);
		label12.Size = size;
		this.Label8.TabIndex = 16;
		this.Label8.Text = "To Date";
		this.rdbToDateRelative.AutoSize = true;
		this.rdbToDateRelative.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton radioButton9 = this.rdbToDateRelative;
		location = new System.Drawing.Point(67, 6);
		radioButton9.Location = location;
		this.rdbToDateRelative.Name = "rdbToDateRelative";
		System.Windows.Forms.RadioButton radioButton10 = this.rdbToDateRelative;
		size = new System.Drawing.Size(64, 17);
		radioButton10.Size = size;
		this.rdbToDateRelative.TabIndex = 15;
		this.rdbToDateRelative.Text = "Relative";
		this.rdbToDateRelative.UseVisualStyleBackColor = false;
		this.rdbToDateFixed.AutoSize = true;
		this.rdbToDateFixed.BackColor = System.Drawing.Color.Transparent;
		this.rdbToDateFixed.Checked = true;
		System.Windows.Forms.RadioButton radioButton11 = this.rdbToDateFixed;
		location = new System.Drawing.Point(8, 6);
		radioButton11.Location = location;
		this.rdbToDateFixed.Name = "rdbToDateFixed";
		System.Windows.Forms.RadioButton radioButton12 = this.rdbToDateFixed;
		size = new System.Drawing.Size(50, 17);
		radioButton12.Size = size;
		this.rdbToDateFixed.TabIndex = 14;
		this.rdbToDateFixed.TabStop = true;
		this.rdbToDateFixed.Text = "Fixed";
		this.rdbToDateFixed.UseVisualStyleBackColor = false;
		this.Label10.AutoSize = true;
		this.Label10.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label13 = this.Label10;
		location = new System.Drawing.Point(8, 196);
		label13.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label14 = this.Label10;
		size = new System.Drawing.Size(98, 13);
		label14.Size = size;
		this.Label10.TabIndex = 20;
		this.Label10.Text = "From Product Code";
		this.Label11.AutoSize = true;
		this.Label11.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label15 = this.Label11;
		location = new System.Drawing.Point(255, 197);
		label15.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label16 = this.Label11;
		size = new System.Drawing.Size(88, 13);
		label16.Size = size;
		this.Label11.TabIndex = 22;
		this.Label11.Text = "To Product Code";
		System.Windows.Forms.TextBox textBox7 = this.txtReportTitle;
		location = new System.Drawing.Point(114, 227);
		textBox7.Location = location;
		this.txtReportTitle.Name = "txtReportTitle";
		System.Windows.Forms.TextBox textBox8 = this.txtReportTitle;
		size = new System.Drawing.Size(374, 20);
		textBox8.Size = size;
		this.txtReportTitle.TabIndex = 25;
		this.rdbReportTypeAdvance.AutoSize = true;
		this.rdbReportTypeAdvance.BackColor = System.Drawing.Color.Transparent;
		this.rdbReportTypeAdvance.Enabled = false;
		System.Windows.Forms.RadioButton radioButton13 = this.rdbReportTypeAdvance;
		location = new System.Drawing.Point(67, 2);
		radioButton13.Location = location;
		this.rdbReportTypeAdvance.Name = "rdbReportTypeAdvance";
		System.Windows.Forms.RadioButton radioButton14 = this.rdbReportTypeAdvance;
		size = new System.Drawing.Size(68, 17);
		radioButton14.Size = size;
		this.rdbReportTypeAdvance.TabIndex = 28;
		this.rdbReportTypeAdvance.Text = "Advance";
		this.rdbReportTypeAdvance.UseVisualStyleBackColor = false;
		this.rdbReportTypeBasic.AutoSize = true;
		this.rdbReportTypeBasic.BackColor = System.Drawing.Color.Transparent;
		this.rdbReportTypeBasic.Enabled = false;
		System.Windows.Forms.RadioButton radioButton15 = this.rdbReportTypeBasic;
		location = new System.Drawing.Point(3, 2);
		radioButton15.Location = location;
		this.rdbReportTypeBasic.Name = "rdbReportTypeBasic";
		System.Windows.Forms.RadioButton radioButton16 = this.rdbReportTypeBasic;
		size = new System.Drawing.Size(51, 17);
		radioButton16.Size = size;
		this.rdbReportTypeBasic.TabIndex = 27;
		this.rdbReportTypeBasic.Text = "Basic";
		this.rdbReportTypeBasic.UseVisualStyleBackColor = false;
		System.Windows.Forms.TextBox textBox9 = this.txtQuery;
		location = new System.Drawing.Point(106, 274);
		textBox9.Location = location;
		this.txtQuery.Multiline = true;
		this.txtQuery.Name = "txtQuery";
		this.txtQuery.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.txtQuery;
		size = new System.Drawing.Size(374, 84);
		textBox10.Size = size;
		this.txtQuery.TabIndex = 30;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.Label4);
		this.Panel1.Controls.Add(this.Label3);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.Label15);
		this.Panel1.Controls.Add(this.Label5);
		this.Panel1.Controls.Add(this.Label12);
		this.Panel1.Controls.Add(this.txtQuery);
		this.Panel1.Controls.Add(this.Label10);
		this.Panel1.Controls.Add(this.btnDelete);
		this.Panel1.Controls.Add(this.txtCodeTo);
		this.Panel1.Controls.Add(this.txtCodeFrom);
		this.Panel1.Controls.Add(this.Panel5);
		this.Panel1.Controls.Add(this.Panel4);
		this.Panel1.Controls.Add(this.btnSave);
		this.Panel1.Controls.Add(this.Label11);
		this.Panel1.Controls.Add(this.btnNew);
		this.Panel1.Controls.Add(this.Panel2);
		this.Panel1.Controls.Add(this.Panel3);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(-5, 7);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(507, 423);
		panel2.Size = size;
		this.Panel1.TabIndex = 31;
		System.Windows.Forms.Button button = this.btnDelete;
		location = new System.Drawing.Point(427, 361);
		button.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button2 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnDelete.TabIndex = 34;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox11 = this.txtCodeTo;
		location = new System.Drawing.Point(347, 193);
		textBox11.Location = location;
		this.txtCodeTo.Name = "txtCodeTo";
		this.txtCodeTo.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.txtCodeTo;
		size = new System.Drawing.Size(137, 20);
		textBox12.Size = size;
		this.txtCodeTo.TabIndex = 33;
		System.Windows.Forms.TextBox textBox13 = this.txtCodeFrom;
		location = new System.Drawing.Point(110, 193);
		textBox13.Location = location;
		this.txtCodeFrom.Name = "txtCodeFrom";
		this.txtCodeFrom.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.txtCodeFrom;
		size = new System.Drawing.Size(139, 20);
		textBox14.Size = size;
		this.txtCodeFrom.TabIndex = 32;
		this.Panel5.Controls.Add(this.rdbReportTypeAdvance);
		this.Panel5.Controls.Add(this.rdbReportTypeBasic);
		this.Panel5.Enabled = false;
		System.Windows.Forms.Panel panel3 = this.Panel5;
		location = new System.Drawing.Point(108, 245);
		panel3.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel4 = this.Panel5;
		size = new System.Drawing.Size(190, 22);
		panel4.Size = size;
		this.Panel5.TabIndex = 12;
		this.Panel4.Controls.Add(this.rdbToDateRelative);
		this.Panel4.Controls.Add(this.rdbToDateFixed);
		System.Windows.Forms.Panel panel5 = this.Panel4;
		location = new System.Drawing.Point(106, 128);
		panel5.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel6 = this.Panel4;
		size = new System.Drawing.Size(150, 28);
		panel6.Size = size;
		this.Panel4.TabIndex = 11;
		System.Windows.Forms.Button button3 = this.btnSave;
		location = new System.Drawing.Point(373, 361);
		button3.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button4 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnSave.TabIndex = 8;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnNew;
		location = new System.Drawing.Point(319, 361);
		button5.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button6 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnNew.TabIndex = 7;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel2.BackColor = System.Drawing.Color.Transparent;
		this.Panel2.Controls.Add(this.rdbDefaultNo);
		this.Panel2.Controls.Add(this.rdbDefaultYes);
		System.Windows.Forms.Panel panel7 = this.Panel2;
		location = new System.Drawing.Point(106, 46);
		panel7.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel8 = this.Panel2;
		size = new System.Drawing.Size(164, 25);
		panel8.Size = size;
		this.Panel2.TabIndex = 9;
		this.Panel3.Controls.Add(this.rdbFromDateFixed);
		this.Panel3.Controls.Add(this.rdbFromDateRelative);
		System.Windows.Forms.Panel panel9 = this.Panel3;
		location = new System.Drawing.Point(106, 77);
		panel9.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel10 = this.Panel3;
		size = new System.Drawing.Size(168, 24);
		panel10.Size = size;
		this.Panel3.TabIndex = 10;
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label12;
		location = new System.Drawing.Point(19, 222);
		label17.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label18 = this.Label12;
		size = new System.Drawing.Size(62, 13);
		label18.Size = size;
		this.Label12.TabIndex = 35;
		this.Label12.Text = "Report Title";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label19 = this.Label5;
		location = new System.Drawing.Point(19, 249);
		label19.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label20 = this.Label5;
		size = new System.Drawing.Size(66, 13);
		label20.Size = size;
		this.Label5.TabIndex = 36;
		this.Label5.Text = "Report Type";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label15;
		location = new System.Drawing.Point(20, 277);
		label21.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label22 = this.Label15;
		size = new System.Drawing.Size(35, 13);
		label22.Size = size;
		this.Label15.TabIndex = 37;
		this.Label15.Text = "Query";
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label23 = this.Label1;
		location = new System.Drawing.Point(16, 52);
		label23.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label24 = this.Label1;
		size = new System.Drawing.Size(90, 13);
		label24.Size = size;
		this.Label1.TabIndex = 32;
		this.Label1.Text = "Defalult Template";
		this.Label3.AutoSize = true;
		this.Label3.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label25 = this.Label3;
		location = new System.Drawing.Point(17, 83);
		label25.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label26 = this.Label3;
		size = new System.Drawing.Size(83, 13);
		label26.Size = size;
		this.Label3.TabIndex = 32;
		this.Label3.Text = "From Date Type";
		this.Label4.AutoSize = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label27 = this.Label4;
		location = new System.Drawing.Point(17, 136);
		label27.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label28 = this.Label4;
		size = new System.Drawing.Size(73, 13);
		label28.Size = size;
		this.Label4.TabIndex = 32;
		this.Label4.Text = "To Date Type";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(500, 424);
		this.ClientSize = size;
		this.Controls.Add(this.txtReportTitle);
		this.Controls.Add(this.txtDaysTo);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.dtpTo);
		this.Controls.Add(this.Label8);
		this.Controls.Add(this.txtDaysFrom);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.dtpFrom);
		this.Controls.Add(this.lblFrom);
		this.Controls.Add(this.txtTemplateName);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.lblReportReference);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.Name = "frmReportTemplate";
		this.ShowInTaskbar = false;
		this.Text = "Manage Template";
		this.TopMost = true;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.Panel5.ResumeLayout(false);
		this.Panel5.PerformLayout();
		this.Panel4.ResumeLayout(false);
		this.Panel4.PerformLayout();
		this.Panel2.ResumeLayout(false);
		this.Panel2.PerformLayout();
		this.Panel3.ResumeLayout(false);
		this.Panel3.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.Edit, "Delete"))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgDelete"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new ReportTemplateDAL().Delete(objModel))
				{
					DialogResult = DialogResult.OK;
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
		try
		{
			objModel = new ReportTemplate();
			ReportTemplate reportTemplate = objModel;
			reportTemplate.TemplateID = Conversions.ToInteger(_Control.cmbTemplate.SelectedValue);
			reportTemplate.DefaultFlag = Conversions.ToByte(Interaction.IIf(rdbDefaultNo.Checked, 0, 1));
			DateTime? dateTime = default(DateTime?);
			if (rdbFromDateFixed.Checked)
			{
				reportTemplate.DateTypeRangeFlagFrom = 0;
				ReportTemplate reportTemplate2 = reportTemplate;
				object obj = Interaction.IIf(dtpFrom.Checked, dtpFrom.Value, null);
				reportTemplate2.FromDate = ((obj != null) ? ((DateTime?)obj) : dateTime);
			}
			else
			{
				reportTemplate.DateTypeRangeFlagFrom = 1;
				reportTemplate.RelativeDaysFrom = Conversion.Val(txtDaysFrom.Text);
				reportTemplate.FromDate = CBOCollectionDAL.GetServerDateTime().AddDays(reportTemplate.RelativeDaysFrom);
			}
			if (rdbToDateFixed.Checked)
			{
				reportTemplate.DateTypeRangeFlagTo = 0;
				ReportTemplate reportTemplate3 = reportTemplate;
				object obj2 = Interaction.IIf(dtpTo.Checked, dtpTo.Value, null);
				reportTemplate3.ToDate = ((obj2 != null) ? ((DateTime?)obj2) : dateTime);
			}
			else
			{
				reportTemplate.DateTypeRangeFlagTo = 1;
				reportTemplate.RelativeDaysTo = Conversion.Val(txtDaysTo.Text);
				reportTemplate.ToDate = CBOCollectionDAL.GetServerDateTime().AddDays(reportTemplate.RelativeDaysTo);
			}
			reportTemplate.ReportReference = _Control.ReportReference;
			reportTemplate.TemplateName = txtTemplateName.Text.Trim();
			reportTemplate.ReportTitle = txtReportTitle.Text.Trim();
			if (_Control.ShopList != null)
			{
				reportTemplate.ShopIDs = _Control.ShopList.SelectedIDs;
			}
			if (_Control.SalePersonList != null)
			{
				reportTemplate.SalePersonIDs = _Control.SalePersonList.SelectedIDs;
			}
			if (_Control.Control != null)
			{
				reportTemplate.BasicAdvanceQueryTypeFlag = checked((byte)_Control.Control.tbProductAttributes.SelectedIndex);
				reportTemplate.AdvanceQuery = _Control.Control.WhereString;
				reportTemplate.AdvanceComments = _Control.Control.txtComments.Text;
				reportTemplate.LineItemIDs = _Control.Control.lstLineItems.SelectedIDs;
				reportTemplate.CategoryIDs = _Control.Control.lstCategory.SelectedIDs;
				reportTemplate.GroupIDs = _Control.Control.lstProductGroup.SelectedIDs;
				reportTemplate.ProductBaseAttribute1 = _Control.Control.lstProductVar4.SelectedIDs;
				reportTemplate.ProductBaseAttribute2 = _Control.Control.lstProductVar1.SelectedIDs;
				reportTemplate.FromProductCode = _Control.Control.txtProductFrom.txtProductCode.Text;
				reportTemplate.ToProductCode = _Control.Control.txtProductTo.txtProductCode.Text;
			}
			reportTemplate.HashTable = _Control.HashTable;
			reportTemplate = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		checked
		{
			try
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "Delete", TextCompare: false) == 0)
				{
					if (_Control.TemplateID == 0)
					{
						ModUtlGlobalFunctions.ShowValidationMessage("Please select template to delete");
						txtTemplateName.Focus();
						return false;
					}
					FillModel();
					return true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtTemplateName.Text), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgTemplateNameValidation"));
					txtTemplateName.Focus();
					return false;
				}
				if (rdbFromDateRelative.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDaysFrom.Text.Trim(), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterRelativeDays"));
					txtDaysFrom.Focus();
					return false;
				}
				if (rdbToDateRelative.Checked && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtDaysTo.Text.Trim(), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterRelativeDays"));
					txtDaysTo.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtReportTitle.Text), "", TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterReportTitle"));
					return false;
				}
				if ((rdbFromDateFixed.Checked & rdbToDateFixed.Checked) && (dtpFrom.Checked & dtpTo.Checked) && DateTime.Compare(dtpFrom.Value.Date, dtpTo.Value.Date) > 0)
				{
					ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
					dtpTo.Focus();
					return false;
				}
				if ((rdbFromDateRelative.Checked && rdbToDateRelative.Checked) ? true : false)
				{
					int num = (int)Math.Round(Conversion.Val(txtDaysFrom.Text));
					int num2 = (int)Math.Round(Conversion.Val(txtDaysTo.Text));
					DateTime dateTime = CBOCollectionDAL.GetServerDateTime().AddDays(num);
					DateTime dateTime2 = CBOCollectionDAL.GetServerDateTime().AddDays(num2);
					if (DateTime.Compare(dateTime.Date, dateTime2.Date) > 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
						txtDaysTo.Focus();
						return false;
					}
				}
				else if ((!rdbFromDateRelative.Checked && rdbToDateRelative.Checked) ? true : false)
				{
					int num3 = (int)Math.Round(Conversion.Val(txtDaysTo.Text));
					DateTime dateTime3 = CBOCollectionDAL.GetServerDateTime().AddDays(num3);
					if (DateTime.Compare(dtpFrom.Value.Date, dateTime3.Date) > 0)
					{
						ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgFrmDtMustLesThnToDt"));
						dtpTo.Focus();
						return false;
					}
				}
				else if ((rdbFromDateRelative.Checked && !rdbToDateRelative.Checked) ? true : false)
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Enter Relative \"To Date Type\"");
					return false;
				}
				ReportTemplateDAL reportTemplateDAL = new ReportTemplateDAL();
				reportTemplateDAL.IsValidateForSave(_Control.TemplateID, _Control.ReportReference, txtTemplateName.Text.Trim(), Conversions.ToBoolean(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnSave.ImageKey, "Save", TextCompare: false) == 0, true, false)));
				FillModel();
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
		txtTemplateName.Text = "";
		rdbDefaultNo.Checked = true;
		rdbFromDateFixed.Checked = true;
		txtDaysFrom.Text = "";
		rdbToDateFixed.Checked = true;
		txtDaysTo.Text = "";
		txtCodeFrom.Text = "";
		txtCodeTo.Text = "";
		txtReportTitle.Text = "";
		_Control.TemplateID = 0;
		btnSave.ImageKey = "save_up";
		btnSave.Name = "btnSave";
		txtTemplateName.Focus();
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
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new ReportTemplateDAL().Add(objModel))
				{
					DialogResult = DialogResult.OK;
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

	public void SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
	}

	void IGeneral.SetNavigationButtons(global::Utility.Utility.EnumDataMode Mode, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetNavigationButtons
		this.SetNavigationButtons(Mode, Condition);
	}

	public bool Update(string Condition = "")
	{
		try
		{
			if (IsValidate())
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new ReportTemplateDAL().Update(objModel))
				{
					DialogResult = DialogResult.OK;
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
		//ILSpy generated this explicit interface implementation from .override directive in Update
		return this.Update(Condition);
	}

	public frmReportTemplate()
	{
		base.KeyDown += frmReportTemplate_KeyDown;
		base.Load += frmReportTemplate_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	private void frmReportTemplate_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
			{
				DialogResult = DialogResult.Cancel;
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

	private void frmReportTemplate_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			SetButtonImages();
			txtTemplateName.Text = _Control.TemplateName;
			txtReportTitle.Text = _Control.ReportHeader;
			if (_Control.Control != null)
			{
				txtCodeFrom.Text = _Control.Control.txtProductFrom.ProductCode;
				txtCodeTo.Text = _Control.Control.txtProductTo.ProductCode;
				if (_Control.Control.tbProductAttributes.SelectedIndex == 0)
				{
					rdbReportTypeBasic.Checked = true;
					txtQuery.Text = string.Empty;
					txtQuery.Enabled = false;
				}
				else
				{
					rdbReportTypeAdvance.Checked = true;
					txtQuery.Text = _Control.Control.txtComments.Text;
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtQuery.Text, "", TextCompare: false) == 0)
					{
						txtQuery.Text = _Control.Control.SelectedProduct;
						_Control.Control.txtComments.Text = txtQuery.Text;
					}
				}
			}
			lblReportReference.Text = "Report Reference # = " + _Control.ReportReference;
			if (_Control.TemplateID != 0)
			{
				DataTable templateByID = new ReportTemplateDAL().GetTemplateByID(_Control.TemplateID);
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(templateByID.Rows[0][0], 0, TextCompare: false))
				{
					rdbFromDateFixed.Checked = true;
					rdbFromDateFixed_CheckedChanged(null, null);
					if (_Control.StartDateTimePicker != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(templateByID.Rows[0][2])))
					{
						dtpFrom.Value = Conversions.ToDate(templateByID.Rows[0][2]);
					}
				}
				else
				{
					rdbFromDateRelative.Checked = true;
					rdbFromDateFixed_CheckedChanged(null, null);
					txtDaysFrom.Text = Conversions.ToString(templateByID.Rows[0][1]);
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(templateByID.Rows[0][3], 0, TextCompare: false))
				{
					rdbToDateFixed.Checked = true;
					rdbToDateFixed_CheckedChanged(null, null);
					if (_Control.EndDateTimePicker != null && !Information.IsDBNull(RuntimeHelpers.GetObjectValue(templateByID.Rows[0][5])))
					{
						dtpTo.Value = Conversions.ToDate(templateByID.Rows[0][5]);
					}
				}
				else
				{
					rdbToDateRelative.Checked = true;
					rdbToDateFixed_CheckedChanged(null, null);
					txtDaysTo.Text = Conversions.ToString(Interaction.IIf(Conversion.Val(templateByID.Rows[0][4].ToString()) == 0.0, 0, RuntimeHelpers.GetObjectValue(templateByID.Rows[0][4])));
				}
				txtReportTitle.Text = Conversions.ToString(templateByID.Rows[0][6]);
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(templateByID.Rows[0][7], true, TextCompare: false))
				{
					rdbDefaultYes.Checked = true;
				}
				btnSave.Name = "btnUpdate";
				btnSave.ImageKey = "edit_up";
				btnDelete.Enabled = true;
			}
			else
			{
				txtTemplateName.Text = "";
				btnSave.Name = "btnSave";
				btnSave.ImageKey = "save_up";
				btnDelete.Enabled = false;
			}
			if (_Control.StartDateTimePicker != null)
			{
				dtpFrom.Value = _Control.StartDateTimePicker.Value;
			}
			else
			{
				dtpFrom.Checked = false;
				txtDaysFrom.Enabled = false;
			}
			if (_Control.EndDateTimePicker != null)
			{
				dtpTo.Value = _Control.EndDateTimePicker.Value;
				return;
			}
			dtpTo.Checked = false;
			txtDaysTo.Enabled = false;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void rdbFromDateFixed_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdbFromDateFixed.Checked)
			{
				dtpFrom.Enabled = true;
				txtDaysFrom.Enabled = false;
			}
			else
			{
				dtpFrom.Enabled = false;
				txtDaysFrom.Enabled = true;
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

	private void rdbToDateFixed_CheckedChanged(object sender, EventArgs e)
	{
		try
		{
			if (rdbToDateFixed.Checked)
			{
				dtpTo.Enabled = true;
				txtDaysTo.Enabled = false;
			}
			else
			{
				dtpTo.Enabled = false;
				txtDaysTo.Enabled = true;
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

	private void btnNew_Click(object sender, EventArgs e)
	{
		try
		{
			ReSetControls();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void txtTemplateName_Leave(object sender, EventArgs e)
	{
		if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtTemplateName.Text.Trim(), "", TextCompare: false) != 0) & (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(txtReportTitle.Text), "", TextCompare: false) == 0))
		{
			txtReportTitle.Text = txtTemplateName.Text;
		}
	}

	private void btnSave_Click(object sender, EventArgs e)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(btnSave.ImageKey, "save_down", TextCompare: false) == 0)
			{
				Save();
			}
			else
			{
				Update();
			}
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			if (ex2.Number == 8152)
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLimitExceedvalidation"));
			}
			else
			{
				ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			}
			ProjectData.ClearProjectError();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnDelete_Click(object sender, EventArgs e)
	{
		try
		{
			Delete();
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
