using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPrepareDBforSSBServer : Form, IGeneral, IReportsInterface
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnTest")]
	private Button _btnTest;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("btnTransfer")]
	private Button _btnTransfer;

	[AccessedThroughProperty("txtDataBase")]
	private TextBox _txtDataBase;

	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[AccessedThroughProperty("Bar")]
	private ProgressBar _Bar;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbUserType")]
	private ComboBox _cmbUserType;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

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

	[AccessedThroughProperty("chkGL")]
	private CheckBox _chkGL;

	[AccessedThroughProperty("chkDatalog")]
	private CheckBox _chkDatalog;

	[AccessedThroughProperty("chkConfiguration")]
	private CheckBox _chkConfiguration;

	private NameValueCollection mobjControlList;

	private string strSQL;

	internal virtual Button btnTest
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTest;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTest_Click;
			if (_btnTest != null)
			{
				_btnTest.Click -= value2;
			}
			_btnTest = value;
			if (_btnTest != null)
			{
				_btnTest.Click += value2;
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

	internal virtual Button btnTransfer
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnTransfer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnTransfer_Click;
			if (_btnTransfer != null)
			{
				_btnTransfer.Click -= value2;
			}
			_btnTransfer = value;
			if (_btnTransfer != null)
			{
				_btnTransfer.Click += value2;
			}
		}
	}

	internal virtual TextBox txtDataBase
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDataBase;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDataBase = value;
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

	internal virtual ProgressBar Bar
	{
		[DebuggerNonUserCode]
		get
		{
			return _Bar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Bar = value;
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

	internal virtual ComboBox cmbUserType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbUserType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cmbUserType_SelectedIndexChanged;
			if (_cmbUserType != null)
			{
				_cmbUserType.SelectedIndexChanged -= value2;
			}
			_cmbUserType = value;
			if (_cmbUserType != null)
			{
				_cmbUserType.SelectedIndexChanged += value2;
			}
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

	internal virtual CheckBox chkGL
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkGL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkGL = value;
		}
	}

	internal virtual CheckBox chkDatalog
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkDatalog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkDatalog = value;
		}
	}

	internal virtual CheckBox chkConfiguration
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkConfiguration;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chkConfiguration = value;
		}
	}

	public frmPrepareDBforSSBServer()
	{
		base.KeyDown += frmPrepareDBforSSBServer_KeyDown;
		base.Load += frmPrepareDBforSSBServer_Load;
		__ENCAddToList(this);
		strSQL = string.Empty;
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
		this.btnTest = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.btnTransfer = new System.Windows.Forms.Button();
		this.txtDataBase = new System.Windows.Forms.TextBox();
		this.lblStatus = new System.Windows.Forms.Label();
		this.Bar = new System.Windows.Forms.ProgressBar();
		this.Label3 = new System.Windows.Forms.Label();
		this.cmbUserType = new System.Windows.Forms.ComboBox();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.chkDatalog = new System.Windows.Forms.CheckBox();
		this.chkGL = new System.Windows.Forms.CheckBox();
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
		this.chkConfiguration = new System.Windows.Forms.CheckBox();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.btnTest;
		System.Drawing.Point location = new System.Drawing.Point(9, 115);
		button.Location = location;
		this.btnTest.Name = "btnTest";
		System.Windows.Forms.Button button2 = this.btnTest;
		System.Drawing.Size size = new System.Drawing.Size(107, 23);
		button2.Size = size;
		this.btnTest.TabIndex = 10;
		this.btnTest.Text = "Test Connection";
		this.btnTest.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(6, 19);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(109, 13);
		label2.Size = size;
		this.Label2.TabIndex = 7;
		this.Label2.Text = "Destination Database";
		System.Windows.Forms.Button button3 = this.btnTransfer;
		location = new System.Drawing.Point(129, 115);
		button3.Location = location;
		this.btnTransfer.Name = "btnTransfer";
		System.Windows.Forms.Button button4 = this.btnTransfer;
		size = new System.Drawing.Size(101, 23);
		button4.Size = size;
		this.btnTransfer.TabIndex = 9;
		this.btnTransfer.Text = "Transfer Data";
		this.btnTransfer.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtDataBase;
		location = new System.Drawing.Point(9, 36);
		textBox.Location = location;
		this.txtDataBase.Name = "txtDataBase";
		System.Windows.Forms.TextBox textBox2 = this.txtDataBase;
		size = new System.Drawing.Size(221, 20);
		textBox2.Size = size;
		this.txtDataBase.TabIndex = 12;
		this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.lblStatus;
		location = new System.Drawing.Point(6, 170);
		label3.Location = location;
		this.lblStatus.Name = "lblStatus";
		System.Windows.Forms.Label label4 = this.lblStatus;
		size = new System.Drawing.Size(410, 18);
		label4.Size = size;
		this.lblStatus.TabIndex = 14;
		this.lblStatus.Text = "Status :";
		System.Windows.Forms.ProgressBar bar = this.Bar;
		location = new System.Drawing.Point(9, 144);
		bar.Location = location;
		this.Bar.Name = "Bar";
		System.Windows.Forms.ProgressBar bar2 = this.Bar;
		size = new System.Drawing.Size(407, 23);
		bar2.Size = size;
		this.Bar.TabIndex = 13;
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(6, 67);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(148, 13);
		label6.Size = size;
		this.Label3.TabIndex = 15;
		this.Label3.Text = "User Type for Purchase Order";
		this.Label3.Visible = false;
		this.cmbUserType.FormattingEnabled = true;
		this.cmbUserType.Items.AddRange(new object[2] { "HO", "Shop" });
		System.Windows.Forms.ComboBox comboBox = this.cmbUserType;
		location = new System.Drawing.Point(9, 83);
		comboBox.Location = location;
		this.cmbUserType.Name = "cmbUserType";
		System.Windows.Forms.ComboBox comboBox2 = this.cmbUserType;
		size = new System.Drawing.Size(221, 21);
		comboBox2.Size = size;
		this.cmbUserType.TabIndex = 16;
		this.cmbUserType.Visible = false;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(1019, 543);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 31;
		this.TabPage1.Controls.Add(this.chkConfiguration);
		this.TabPage1.Controls.Add(this.chkDatalog);
		this.TabPage1.Controls.Add(this.chkGL);
		this.TabPage1.Controls.Add(this.txtDataBase);
		this.TabPage1.Controls.Add(this.btnTransfer);
		this.TabPage1.Controls.Add(this.cmbUserType);
		this.TabPage1.Controls.Add(this.Label2);
		this.TabPage1.Controls.Add(this.Label3);
		this.TabPage1.Controls.Add(this.btnTest);
		this.TabPage1.Controls.Add(this.lblStatus);
		this.TabPage1.Controls.Add(this.Bar);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1011, 517);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Upgrade to Ultimate Version";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.chkDatalog.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chkDatalog;
		location = new System.Drawing.Point(308, 98);
		checkBox.Location = location;
		this.chkDatalog.Name = "chkDatalog";
		System.Windows.Forms.CheckBox checkBox2 = this.chkDatalog;
		size = new System.Drawing.Size(105, 17);
		checkBox2.Size = size;
		this.chkDatalog.TabIndex = 18;
		this.chkDatalog.Text = "Transfer Datalog";
		this.chkDatalog.UseVisualStyleBackColor = true;
		this.chkGL.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkGL;
		location = new System.Drawing.Point(308, 121);
		checkBox3.Location = location;
		this.chkGL.Name = "chkGL";
		System.Windows.Forms.CheckBox checkBox4 = this.chkGL;
		size = new System.Drawing.Size(108, 17);
		checkBox4.Size = size;
		this.chkGL.TabIndex = 17;
		this.chkGL.Text = "Transfer GL Data";
		this.chkGL.UseVisualStyleBackColor = true;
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
		location = new System.Drawing.Point(4, 549);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		padding = new System.Windows.Forms.Padding(0);
		panel2.Margin = padding;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1015, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 32;
		System.Windows.Forms.Button button5 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button5.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button6 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnExit.TabIndex = 7;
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
		this.chkConfiguration.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox5 = this.chkConfiguration;
		location = new System.Drawing.Point(308, 67);
		checkBox5.Location = location;
		this.chkConfiguration.Name = "chkConfiguration";
		System.Windows.Forms.CheckBox checkBox6 = this.chkConfiguration;
		size = new System.Drawing.Size(112, 17);
		checkBox6.Size = size;
		this.chkConfiguration.TabIndex = 19;
		this.chkConfiguration.Text = "Only Configuration";
		this.chkConfiguration.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1018, 600);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabControl1);
		this.KeyPreview = true;
		this.Name = "frmPrepareDBforSSBServer";
		this.Text = "Upgrade to Ultimate Version";
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void btnTest_Click(object sender, EventArgs e)
	{
		try
		{
			if (Operators.CompareString(txtDataBase.Text, string.Empty, TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Test connection failed.");
				return;
			}
			SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
			sqlConnectionStringBuilder.InitialCatalog = txtDataBase.Text.Trim();
			SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
			sqlConnection.Open();
			ModUtlGlobalFunctions.ShowInformationMessage("Test connection succeeded.");
			sqlConnection.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage("Test connection failed.");
			ProjectData.ClearProjectError();
		}
	}

	private void SetStatusMessage(string MessageContext)
	{
		lblStatus.Text = "Status: " + MessageContext;
	}

	private void frmPrepareDBforSSBServer_KeyDown(object sender, KeyEventArgs e)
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

	private void frmPrepareDBforSSBServer_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			frmPrepareDBforSSBServer objCtrl = new frmPrepareDBforSSBServer();
			ModUtlGlobalFunctions.ApplyStyleSheet(objCtrl, "frmPrepareDBforSSBServer");
			SetButtonImages();
			cmbUserType.SelectedIndex = 0;
			chkConfiguration.Checked = true;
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
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
		try
		{
			string s = global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("integrated_with_gl"), "f");
			CheckBox checkBox = chkGL;
			double result = 0 - (checkBox.Checked ? 1 : 0);
			double.TryParse(s, out result);
			checkBox.Checked = result != 0.0;
			if (chkGL.Checked)
			{
				chkGL.Enabled = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			throw ex2;
		}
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
			btnFirst.Enabled = false;
			btnPrevious.Enabled = false;
			btnNext.Enabled = false;
			btnLast.Enabled = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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

	public string FunAddReportCriteria()
	{
		string result = default(string);
		return result;
	}

	string IReportsInterface.FunAddReportCriteria()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportCriteria
		return this.FunAddReportCriteria();
	}

	public void FunAddReportPramaters()
	{
	}

	void IReportsInterface.FunAddReportPramaters()
	{
		//ILSpy generated this explicit interface implementation from .override directive in FunAddReportPramaters
		this.FunAddReportPramaters();
	}

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	public bool CheckDestinationDB()
	{
		bool result = default(bool);
		try
		{
			strSQL = "select * from master.dbo.sysdatabases where name='" + txtDataBase.Text + "'";
			SqlDataReader sqlDataReader = SQLHelper.ExecuteReader(SQLHelper.CON_STR, CommandType.Text, strSQL, null);
			if (!sqlDataReader.HasRows)
			{
				ModUtlGlobalFunctions.ShowInformationMessage("Please enter the correct destination database name");
				result = false;
				return result;
			}
			result = true;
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

	private void cmbUserType_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	public bool InsertData()
	{
		checked
		{
			try
			{
				if (Operators.CompareString(txtDataBase.Text, string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Please mention the destination database before transferring the data.");
					txtDataBase.Focus();
				}
				else if (CheckDestinationDB())
				{
					SqlConnectionStringBuilder sqlConnectionStringBuilder = new SqlConnectionStringBuilder(SQLHelper.CON_STR);
					string text = sqlConnectionStringBuilder.InitialCatalog + ".dbo.";
					sqlConnectionStringBuilder.InitialCatalog = txtDataBase.Text.Trim();
					SqlConnection sqlConnection = new SqlConnection(sqlConnectionStringBuilder.ToString());
					sqlConnection.Open();
					SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
					try
					{
						DataTable dataTable = ((!chkConfiguration.Checked) ? new DALReports().GetDataTable(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT Table_name FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'  AND TABLE_CATALOG='", text.Split('.').GetValue(0)), "'"))) : new DALReports().GetDataTable("select t.name as Table_name  from sys.tables t left outer join sys.extended_properties p on t.object_id = p.major_id WHERE p.value = 'Conf' and t.type_desc = 'USER_TABLE' order by t.name"));
						Bar.Maximum = dataTable.Rows.Count;
						Bar.Maximum += 10;
						Application.DoEvents();
						SetStatusMessage("Disabling triggers");
						Application.DoEvents();
						strSQL = "exec sp_msforeachtable 'ALTER TABLE ? DISABLE TRIGGER all'";
						string commandText = strSQL;
						long RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText, null, ref RecrodAffected);
						Bar.Value++;
						Application.DoEvents();
						SetStatusMessage("Disabling constraints");
						Application.DoEvents();
						strSQL = "exec sp_MSForEachTable 'ALTER TABLE ? NOCHECK CONSTRAINT all' ";
						string commandText2 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText2, null, ref RecrodAffected);
						Bar.Value++;
						Application.DoEvents();
						SetStatusMessage("Truncating tables");
						Application.DoEvents();
						strSQL = "exec Sp_TruncateAllTables";
						string commandText3 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText3, null, ref RecrodAffected);
						int num = dataTable.Rows.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							Application.DoEvents();
							Bar.Value++;
							Application.DoEvents();
							SetStatusMessage(Conversions.ToString(dataTable.Rows[num2][0]));
							if (!(!chkDatalog.Checked & ((Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "TBLFILENO", TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblSSB_ErrorLog".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDatalogTemp".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDataLogShopWiseTemp".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDataLogTempTemp".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDataLog".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDataLogShopWise".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDataLogExecuted".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDataLogReceivedForExecution".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDataLogReceivedForExecutionStatus".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblDataLogReceivedMaxID".ToUpper(), TextCompare: false) == 0))) && !(!chkGL.Checked & ((Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "TblrptBalanceSheet_Formatted".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLSupplier_Payments".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLSupplier_Payments_Detail".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLDMLLog".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLCustomer_Receipts".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLCustomer_Receipts_Detail".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLActivityLog".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlCOAMain".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlCOAMainSub".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlCOAMainSubSub".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlCOAMainSubSubDetail".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLComputerList".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLConfiguration".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLSecurityControlRight".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLSecurityFormControl".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLSecurityForm".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLSecurityGroup".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLSecurityUser".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGLSecurityUserLocation".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlVoucher".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlVoucherDetail".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlDefFinancialYear".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlDefFinancialYearStatus".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlDefGLCostCenter".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlDefGLNotes".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlDefLocation".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlDefVoucherType".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlVoucherTemp".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "tblGlVoucherTempDetail".ToUpper(), TextCompare: false) == 0) | (Operators.CompareString(dataTable.Rows[num2][0].ToString().ToUpper(), "cboGlVoucherType".ToUpper(), TextCompare: false) == 0))))
							{
								DataRow dataRow = new DALReports().ReturnDataRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("declare @str varchar(2000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT '['+ name + ']' as name FROM sys.columns WHERE object_id = OBJECT_ID('", dataTable.Rows[num2][0]), "') ) a select @str ")));
								DataRow dataRow2 = new DALReports().ReturnDataRow(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * from syscolumns where id = Object_ID('", dataTable.Rows[num2][0]), "') and colstat & 1 = 1")));
								if (dataRow != null)
								{
									StringBuilder stringBuilder = new StringBuilder();
									if (dataRow2 != null)
									{
										stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" set identity_insert ", dataTable.Rows[num2][0]), " on ")));
									}
									stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into ", dataTable.Rows[num2][0]), " ("), dataRow[0]), ") select "), dataRow[0]), " from "), text), " "), dataTable.Rows[num2][0]), " ")));
									if (dataRow2 != null)
									{
										stringBuilder.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" set identity_insert ", dataTable.Rows[num2][0]), " off ")));
									}
									string commandText4 = stringBuilder.ToString();
									RecrodAffected = 0L;
									SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText4, null, ref RecrodAffected);
								}
							}
							num2++;
						}
						Application.DoEvents();
						SetStatusMessage("Enabling triggers");
						Application.DoEvents();
						strSQL = "exec sp_msforeachtable 'ALTER TABLE ? ENABLE TRIGGER all'";
						string commandText5 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText5, null, ref RecrodAffected);
						strSQL = "EXEC sp_MSForEachTable 'ALTER TABLE ? CHECK CONSTRAINT all'";
						string commandText6 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText6, null, ref RecrodAffected);
						strSQL = " IF EXISTS (SELECT * FROM sys.Triggers WHERE name = 'PhysicalAudit_insert') BEGIN  Drop TRIGGER [dbo].[PhysicalAudit_insert]  End ";
						string commandText7 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText7, null, ref RecrodAffected);
						Bar.Value++;
						string systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("WebStore DataLog");
						string systemConfigurationValue2 = global::Utility.Utility.GetSystemConfigurationValue("Candela_Web_Id");
						if ((Operators.CompareString(systemConfigurationValue, "True", TextCompare: false) == 0 && Conversions.ToDouble(systemConfigurationValue2) > 0.0) ? true : false)
						{
							strSQL = " IF EXISTS (SELECT * FROM sys.Triggers WHERE name = 'trg_Insert_in_Webstore') BEGIN  Drop TRIGGER [dbo].[trg_Insert_in_Webstore]  End ";
							string commandText8 = strSQL;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText8, null, ref RecrodAffected);
							strSQL = "CREATE TRIGGER [dbo].[trg_Insert_in_Webstore]  ON  [dbo].[tblShopProductInventory]  For Insert AS  Declare @Webstore_DataLog nvarchar(10)  set @Webstore_DataLog = (Select isnull(Config_value, 'False') from tblRCMSConfiguration where Config_Name = 'Webstore dataLog')  if @Webstore_DataLog = 'True'  Begin  Declare @ClientId numeric(20)  set @ClientId = (Select convert(int, isnull(config_value, 0)) from tblrcmsconfiguration where config_name= 'Candela_Web_Id')  if @ClientId > 0  Begin  Begin Try  Declare @ShopInventoryid numeric(10, 0)  Declare @shop_id numeric(10, 0)  Declare @quantity numeric(12, 4)  Declare @Product_item_ID numeric(10, 0)  Declare @closing_inv numeric(12, 4)  Declare @SqlStatement nvarchar(4000)  Select @ShopInventoryid = Shop_Inventory_id,  @shop_id = shop_id,  @quantity = quantity,  @Product_item_ID = Product_item_ID,  @closing_inv = closing_inv  From inserted  set @SqlStatement = 'insert into tblshopproductinventory(shop_inventory_id, shop_id, product_item_id'  If not @quantity is null  Begin  Set @SqlStatement = @SqlStatement + ', quantity'  End  If not @closing_inv is null  Begin  Set @SqlStatement = @SqlStatement + ', closing_inv'  End  Set @SqlStatement = @SqlStatement + ' , candela_client_id)'  Set @SqlStatement = @SqlStatement +\t'values (' + convert(nvarchar(100),@ShopInventoryid) + ', ' + convert(nvarchar(100),@shop_id) + ', ' + convert(nvarchar(100),@Product_item_ID)  If not @quantity is null Begin  Set @SqlStatement = @SqlStatement + ', ' + convert(nvarchar(100),@quantity)   End  If not @closing_inv is null  Begin  Set @SqlStatement = @SqlStatement + ', ' + convert(nvarchar(100),@closing_inv)  End  Set @SqlStatement = @SqlStatement + ', ' + convert(nvarchar(20),@Clientid) +  ')'  Insert into tblDataLogForWebStore(time_stamp, sql_type, table_name, sql_statement, user_id, Shop_id)  values (getdate(),'insert', 'tblshopproductinventory', @SqlStatement, 0, @shop_id)  End Try  Begin Catch  Declare @Err nvarchar(4000)  set @Err= ERROR_MESSAGE()  Raiserror(@Err,1,1)  End Catch  End  End ";
							string commandText9 = strSQL;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText9, null, ref RecrodAffected);
							strSQL = " IF EXISTS (SELECT * FROM sys.Triggers WHERE name = 'trg_Update_in_Webstore') BEGIN  Drop TRIGGER [dbo].[trg_Update_in_Webstore]  End ";
							string commandText10 = strSQL;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText10, null, ref RecrodAffected);
							strSQL = "CREATE TRIGGER [dbo].[trg_Update_in_Webstore]   ON  [dbo].[tblShopProductInventory]  For Update AS   Declare @Webstore_DataLog nvarchar(10)  set @Webstore_DataLog = (Select isnull(Config_value, 'False') from tblRCMSConfiguration where Config_Name = 'Webstore dataLog')  if @Webstore_DataLog = 'True'  begin  Declare @ClientId numeric(20)  set @ClientId = (Select convert(int, isnull(config_value, 0)) from tblrcmsconfiguration where config_name= 'Candela_Web_Id')  if @ClientId > 0 begin  Begin Try  Declare @ShopInventoryid numeric(10, 0)  Declare @shop_id numeric(10, 0)  Declare @quantity numeric(12, 4)  Declare @Product_item_ID numeric(10, 0)  Declare @closing_inv numeric(12, 4)  Declare @SqlStatement nvarchar(4000)  Select @ShopInventoryid = Shop_Inventory_id,  @shop_id = shop_id,   @quantity = quantity,  @Product_item_ID = Product_item_ID,  @closing_inv = closing_inv  From inserted  set @SqlStatement = 'update tblshopproductinventory set '   if not @closing_inv is null  begin  set @SqlStatement = @SqlStatement + ' closing_inv = ' + convert(nvarchar(50), @closing_inv)  End  if not @quantity is null and not @closing_inv is null  begin  set @SqlStatement = @SqlStatement + ', '  End  if not @quantity is null  begin  set @SqlStatement = @SqlStatement + ' quantity =  '  + convert(nvarchar(50), @quantity)  End  set @SqlStatement = @SqlStatement + ' where product_item_id = ' + convert(nvarchar(50), @Product_item_ID) + ' and shop_id = ' + convert(nvarchar(50), @shop_id) + ' and candela_client_id = ' + convert(nvarchar(20), @Clientid )  if @SqlStatement is not null  begin  Insert into tblDataLogForWebStore(time_stamp, sql_type, table_name, sql_statement, user_id, Shop_id)  values (getdate(),'update', 'tblshopproductinventory', @SqlStatement, 0, @shop_id)\t End  End Try  Begin Catch  Declare @Err nvarchar(4000)  set @Err= ERROR_MESSAGE()  Raiserror(@Err,1,1)  End Catch  End  End ";
							string commandText11 = strSQL;
							RecrodAffected = 0L;
							SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText11, null, ref RecrodAffected);
						}
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblSSB_ErrorLog')   select @myCurrentSeedValue";
						int num5 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblSSB_ErrorLog, reseed, " + Conversions.ToString(num5 + 1) + ")";
						string commandText12 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText12, null, ref RecrodAffected);
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblDatalogTemp')   select @myCurrentSeedValue";
						int num6 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblDatalogTemp, reseed, " + Conversions.ToString(num6 + 1) + ")";
						string commandText13 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText13, null, ref RecrodAffected);
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblDataLogShopWiseTemp')   select @myCurrentSeedValue";
						int num7 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblDataLogShopWiseTemp, reseed, " + Conversions.ToString(num7 + 1) + ")";
						string commandText14 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText14, null, ref RecrodAffected);
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblDataLog')   select @myCurrentSeedValue";
						int num8 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblDataLog, reseed, " + Conversions.ToString(num8 + 1) + ")";
						string commandText15 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText15, null, ref RecrodAffected);
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblDataLogShopWise')   select @myCurrentSeedValue";
						int num9 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblDataLogShopWise, reseed, " + Conversions.ToString(num9 + 1) + ")";
						string commandText16 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText16, null, ref RecrodAffected);
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblDataLogExecuted')   select @myCurrentSeedValue";
						int num10 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblDataLogExecuted, reseed, " + Conversions.ToString(num10 + 1) + ")";
						string commandText17 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText17, null, ref RecrodAffected);
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblDataLogReceivedForExecution')   select @myCurrentSeedValue";
						int num11 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblDataLogReceivedForExecution, reseed, " + Conversions.ToString(num11 + 1) + ")";
						string commandText18 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText18, null, ref RecrodAffected);
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblDataLogReceivedForExecutionStatus')   select @myCurrentSeedValue";
						int num12 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblDataLogReceivedForExecutionStatus, reseed, " + Conversions.ToString(num12 + 1) + ")";
						string commandText19 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText19, null, ref RecrodAffected);
						strSQL = " declare @myCurrentSeedValue int  select @myCurrentSeedValue = IDENT_CURRENT('tblDataLogReceivedMaxID')   select @myCurrentSeedValue";
						int num13 = Conversions.ToInteger(SQLHelper.ExecuteScaler(SQLHelper.CON_STR, CommandType.Text, strSQL, null));
						strSQL = "DBCC CHECKIDENT (tblDataLogReceivedMaxID, reseed, " + Conversions.ToString(num13 + 1) + ")";
						string commandText20 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText20, null, ref RecrodAffected);
						strSQL = " If not Exists(SELECT * FROM tblRCMSConfiguration WHERE config_name='Total Send Record Per Queue' ) ";
						strSQL += " Begin ";
						strSQL += " INSERT INTO [dbo].[tblRCMSConfiguration]([config_no],[config_name],[config_value]) ";
						strSQL += " VALUES (211,'Total Send Record Per Queue','5000') ";
						strSQL += " End ";
						string commandText21 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText21, null, ref RecrodAffected);
						strSQL += " If not Exists(SELECT * FROM tblRCMSConfiguration WHERE config_name='DataLogEntery' ) ";
						strSQL += " Begin ";
						strSQL += " INSERT INTO [dbo].[tblRCMSConfiguration]([config_no],[config_name],[config_value]) ";
						strSQL += " VALUES (209,'DataLogEntery','True') ";
						strSQL += " End ";
						strSQL += " Else ";
						strSQL += " update [tblRCMSConfiguration] set Config_Value = 'True' where Config_name  = 'DataLogEntery' ";
						string commandText22 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText22, null, ref RecrodAffected);
						strSQL = "UPDATE tblMushroomCommon SET replication_status = 1";
						string commandText23 = strSQL;
						RecrodAffected = 0L;
						SQLHelper.ExecuteNonQuery(sqlTransaction, CommandType.Text, commandText23, null, ref RecrodAffected);
						sqlTransaction.Commit();
						SetStatusMessage("Transfer succeeded");
						MessageBox.Show("Configuration has been transferred successfully", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
						sqlConnection.Close();
						Bar.Value = 0;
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
			bool result = default(bool);
			return result;
		}
	}

	private void btnTransfer_Click(object sender, EventArgs e)
	{
		try
		{
			InsertData();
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
