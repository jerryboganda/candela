using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmGiftCardLiabilityReport : Form, IGeneral
{
	public enum EnmGftCardLiability
	{
		CardID,
		CardNo,
		MappedCard,
		TopupAmt,
		ConsumedAmt,
		RemainingBlnc
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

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

	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[AccessedThroughProperty("btnGenerateReport")]
	private Button _btnGenerateReport;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("cboCardType")]
	private ComboBox _cboCardType;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("rdoUnConsumed")]
	private RadioButton _rdoUnConsumed;

	[AccessedThroughProperty("rdoPConsumed")]
	private RadioButton _rdoPConsumed;

	[AccessedThroughProperty("rdoConsumed")]
	private RadioButton _rdoConsumed;

	[AccessedThroughProperty("rdoAll")]
	private RadioButton _rdoAll;

	private NameValueCollection mobjControlList;

	private StringBuilder strQry;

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

	internal virtual Button btnGenerateReport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGenerateReport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGenerateReport_Click;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click -= value2;
			}
			_btnGenerateReport = value;
			if (_btnGenerateReport != null)
			{
				_btnGenerateReport.Click += value2;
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

	internal virtual ComboBox cboCardType
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboCardType;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cboCardType = value;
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
			_grdAllRecords = value;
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

	internal virtual RadioButton rdoUnConsumed
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoUnConsumed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoUnConsumed = value;
		}
	}

	internal virtual RadioButton rdoPConsumed
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoPConsumed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoPConsumed = value;
		}
	}

	internal virtual RadioButton rdoConsumed
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoConsumed;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoConsumed = value;
		}
	}

	internal virtual RadioButton rdoAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _rdoAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_rdoAll = value;
		}
	}

	[DebuggerNonUserCode]
	public frmGiftCardLiabilityReport()
	{
		base.KeyDown += frmGiftCardLiabilityReport_KeyDown;
		base.Load += frmGiftCardLiabilityReport_Load;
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
		this.Panel3 = new System.Windows.Forms.Panel();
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
		this.Panel5 = new System.Windows.Forms.Panel();
		this.btnGenerateReport = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.rdoUnConsumed = new System.Windows.Forms.RadioButton();
		this.rdoPConsumed = new System.Windows.Forms.RadioButton();
		this.rdoConsumed = new System.Windows.Forms.RadioButton();
		this.rdoAll = new System.Windows.Forms.RadioButton();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.cboCardType = new System.Windows.Forms.ComboBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel3.SuspendLayout();
		this.Panel5.SuspendLayout();
		this.Panel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.SuspendLayout();
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnFirst);
		this.Panel3.Controls.Add(this.btnCancel);
		this.Panel3.Controls.Add(this.btnPrevious);
		this.Panel3.Controls.Add(this.btnDelete);
		this.Panel3.Controls.Add(this.btnNext);
		this.Panel3.Controls.Add(this.btnUpdate);
		this.Panel3.Controls.Add(this.btnLast);
		this.Panel3.Controls.Add(this.btnSave);
		this.Panel3.Controls.Add(this.btnNew);
		this.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel3;
		System.Drawing.Point location = new System.Drawing.Point(0, 642);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel3;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel3 = this.Panel3;
		System.Drawing.Size size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel3.TabIndex = 36;
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(980, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 50);
		button2.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnFirst.Enabled = false;
		System.Windows.Forms.Button button3 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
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
		location = new System.Drawing.Point(565, 0);
		button5.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button6 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnPrevious.Enabled = false;
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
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
		location = new System.Drawing.Point(511, 0);
		button9.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button10 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		this.btnNext.Enabled = false;
		System.Windows.Forms.Button button11 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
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
		location = new System.Drawing.Point(457, 0);
		button13.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button14 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.btnLast.Enabled = false;
		System.Windows.Forms.Button button15 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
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
		location = new System.Drawing.Point(403, 0);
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
		location = new System.Drawing.Point(349, 0);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.Panel5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel5.Controls.Add(this.btnGenerateReport);
		this.Panel5.Controls.Add(this.Panel1);
		this.Panel5.Controls.Add(this.Panel2);
		this.Panel5.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel4 = this.Panel5;
		location = new System.Drawing.Point(-1, 2);
		panel4.Location = location;
		this.Panel5.Name = "Panel5";
		System.Windows.Forms.Panel panel5 = this.Panel5;
		size = new System.Drawing.Size(1027, 636);
		panel5.Size = size;
		this.Panel5.TabIndex = 37;
		this.btnGenerateReport.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		System.Windows.Forms.Button button21 = this.btnGenerateReport;
		location = new System.Drawing.Point(5, 585);
		button21.Location = location;
		this.btnGenerateReport.Name = "btnGenerateReport";
		System.Windows.Forms.Button button22 = this.btnGenerateReport;
		size = new System.Drawing.Size(196, 48);
		button22.Size = size;
		this.btnGenerateReport.TabIndex = 10;
		this.btnGenerateReport.Text = "Generate Report >>>>>>";
		this.btnGenerateReport.UseVisualStyleBackColor = true;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.GroupBox1);
		this.Panel1.Controls.Add(this.GroupBox2);
		System.Windows.Forms.Panel panel6 = this.Panel1;
		location = new System.Drawing.Point(5, 36);
		panel6.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel7 = this.Panel1;
		size = new System.Drawing.Size(196, 541);
		panel7.Size = size;
		this.Panel1.TabIndex = 25;
		this.GroupBox1.Controls.Add(this.rdoUnConsumed);
		this.GroupBox1.Controls.Add(this.rdoPConsumed);
		this.GroupBox1.Controls.Add(this.rdoConsumed);
		this.GroupBox1.Controls.Add(this.rdoAll);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(6, 7);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(182, 125);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 7;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Card Status";
		this.rdoUnConsumed.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton = this.rdoUnConsumed;
		location = new System.Drawing.Point(6, 89);
		radioButton.Location = location;
		this.rdoUnConsumed.Name = "rdoUnConsumed";
		System.Windows.Forms.RadioButton radioButton2 = this.rdoUnConsumed;
		size = new System.Drawing.Size(88, 17);
		radioButton2.Size = size;
		this.rdoUnConsumed.TabIndex = 3;
		this.rdoUnConsumed.Text = "Unconsumed";
		this.rdoUnConsumed.UseVisualStyleBackColor = true;
		this.rdoPConsumed.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton3 = this.rdoPConsumed;
		location = new System.Drawing.Point(6, 66);
		radioButton3.Location = location;
		this.rdoPConsumed.Name = "rdoPConsumed";
		System.Windows.Forms.RadioButton radioButton4 = this.rdoPConsumed;
		size = new System.Drawing.Size(114, 17);
		radioButton4.Size = size;
		this.rdoPConsumed.TabIndex = 2;
		this.rdoPConsumed.Text = "Partially Consumed";
		this.rdoPConsumed.UseVisualStyleBackColor = true;
		this.rdoConsumed.AutoSize = true;
		System.Windows.Forms.RadioButton radioButton5 = this.rdoConsumed;
		location = new System.Drawing.Point(6, 43);
		radioButton5.Location = location;
		this.rdoConsumed.Name = "rdoConsumed";
		System.Windows.Forms.RadioButton radioButton6 = this.rdoConsumed;
		size = new System.Drawing.Size(75, 17);
		radioButton6.Size = size;
		this.rdoConsumed.TabIndex = 1;
		this.rdoConsumed.Text = "Consumed";
		this.rdoConsumed.UseVisualStyleBackColor = true;
		this.rdoAll.AutoSize = true;
		this.rdoAll.Checked = true;
		System.Windows.Forms.RadioButton radioButton7 = this.rdoAll;
		location = new System.Drawing.Point(7, 20);
		radioButton7.Location = location;
		this.rdoAll.Name = "rdoAll";
		System.Windows.Forms.RadioButton radioButton8 = this.rdoAll;
		size = new System.Drawing.Size(36, 17);
		radioButton8.Size = size;
		this.rdoAll.TabIndex = 0;
		this.rdoAll.TabStop = true;
		this.rdoAll.Text = "All";
		this.rdoAll.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.cboCardType);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(3, 138);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(185, 55);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 6;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Card Type";
		this.cboCardType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboCardType.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboCardType;
		location = new System.Drawing.Point(5, 20);
		comboBox.Location = location;
		this.cboCardType.Name = "cboCardType";
		System.Windows.Forms.ComboBox comboBox2 = this.cboCardType;
		size = new System.Drawing.Size(172, 21);
		comboBox2.Size = size;
		this.cboCardType.TabIndex = 0;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.grdAllRecords);
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		System.Windows.Forms.Panel panel8 = this.Panel2;
		location = new System.Drawing.Point(207, 36);
		panel8.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel9 = this.Panel2;
		size = new System.Drawing.Size(814, 597);
		panel9.Size = size;
		this.Panel2.TabIndex = 26;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 37);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(805, 555);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 5;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(808, 28);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 4;
		this.UiCtrlGridBar1.TabStop = false;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(3, 9);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(659, 24);
		label2.Size = size;
		this.Label2.TabIndex = 24;
		this.Label2.Text = "A-11 Gift Card Liability Report";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1028, 692);
		this.ClientSize = size;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel5);
		this.KeyPreview = true;
		this.Name = "frmGiftCardLiabilityReport";
		this.Text = "A-11 Gift Card Liability Report";
		this.Panel3.ResumeLayout(false);
		this.Panel5.ResumeLayout(false);
		this.Panel1.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[3].Width = 150;
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[4].Width = 150;
			grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[4].FormatString = "";
			grdAllRecords.RootTable.Columns[4].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[4].AggregateFunction = AggregateFunction.Sum;
			grdAllRecords.RootTable.Columns[5].Width = 150;
			grdAllRecords.RootTable.Columns[5].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[5].FormatString = "";
			grdAllRecords.RootTable.Columns[5].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].TotalFormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
			grdAllRecords.RootTable.Columns[5].AggregateFunction = AggregateFunction.Sum;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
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
			btnNew.Enabled = false;
			btnSave.Enabled = false;
			btnUpdate.Enabled = false;
			btnDelete.Enabled = false;
			btnCancel.Enabled = false;
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
			grdAllRecords.Enabled = true;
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
			DataTable cardType = new GiftCardGenerationDAL().GetCardType();
			DataRow dataRow = cardType.NewRow();
			dataRow["ID"] = 0;
			dataRow["Name"] = ModUtlVariables.gstrComboZeroIndexString;
			cardType.Rows.InsertAt(dataRow, 0);
			cboCardType.DisplayMember = "Name";
			cboCardType.ValueMember = "ID";
			cboCardType.DataSource = cardType;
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

	private void frmGiftCardLiabilityReport_KeyDown(object sender, KeyEventArgs e)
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

	private void frmGiftCardLiabilityReport_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			SetConfigurationBaseSetting();
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnGenerateReport_Click(object sender, EventArgs e)
	{
		try
		{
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

	private void ShowResult()
	{
		try
		{
			strQry = new StringBuilder();
			ModUtlGlobalFunctions.ShowProgressBar("", this);
			Application.DoEvents();
			Cursor = Cursors.WaitCursor;
			Application.DoEvents();
			Application.DoEvents();
			strQry.AppendLine(" SELECT     tbldefCards.id AS CardID, tblDefShops.ShopMembershipCode + '-' + CASE WHEN len(tbldefCards.Card_no) = 1 THEN '00000' + CONVERT(varchar(20),  ");
			strQry.AppendLine(" tbldefCards.Card_no) WHEN Len(tbldefCards.Card_no) = 2 THEN '0000' + CONVERT(varchar(20), tbldefCards.Card_no) WHEN Len(tbldefCards.Card_no)   ");
			strQry.AppendLine(" = 3 THEN '000' + CONVERT(varchar(20), tbldefCards.Card_no) WHEN Len(tbldefCards.Card_no) = 4 THEN '00' + CONVERT(varchar(20), tbldefCards.Card_no)   ");
			strQry.AppendLine(" WHEN Len(tbldefCards.Card_no) = 5 THEN '0' + CONVERT(varchar(20), tbldefCards.Card_no) ELSE CONVERT(varchar(20), tbldefCards.Card_no)   ");
			strQry.AppendLine(" END + '-' + CONVERT(varchar(20), tbldefCardType.code) AS [Card No.], tbldefCards.Alternate_Card_NO as [Alternate Card No.], SUM(tblGiftCardLedger.Top_up_Amt) AS [Top Up Amount], isnull(a.consumed,0) as Consumed,SUM(tblGiftCardLedger.Top_up_Amt)-isnull(a.consumed,0) as Remaining  ");
			strQry.AppendLine(" FROM         tbldefCards INNER JOIN ");
			strQry.AppendLine(" tblDefShops ON tbldefCards.Shop_id = tblDefShops.shop_id INNER JOIN ");
			strQry.AppendLine(" tbldefCardType ON tbldefCards.Card_Type_id = tbldefCardType.id INNER JOIN ");
			strQry.AppendLine(" tblGiftCardLedger ON tbldefCards.id = tblGiftCardLedger.CardId left outer join (select cardid,isnull(sum(Top_up_Amt),0)* -1 as Consumed from tblGiftCardLedger where top_up_amt < 0 group by cardid ) as a on tbldefcards.id=a.cardid ");
			strQry.AppendLine(" WHERE     (tbldefCards.Card_Status = 'Sold') AND (tblGiftCardLedger.Top_up_Amt > 0) ");
			if (Operators.ConditionalCompareObjectGreater(cboCardType.SelectedValue, 0, TextCompare: false))
			{
				strQry.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" and tbldefCards.Card_Type_id=", cboCardType.SelectedValue), " ")));
			}
			strQry.AppendLine(" Group by tbldefCards.id ,tbldefcards.card_NO,tbldefCards.Alternate_Card_NO,tblDefShops.ShopMembershipCode,tbldefCardType.code,a.Consumed ");
			if (rdoConsumed.Checked)
			{
				strQry.AppendLine("  having SUM(tblGiftCardLedger.Top_up_Amt) = isnull(a.consumed,0) ");
			}
			else if (rdoPConsumed.Checked)
			{
				strQry.AppendLine("  having isnull(a.consumed,0) > 0 and SUM(tblGiftCardLedger.Top_up_Amt) > isnull(a.consumed,0) ");
			}
			else if (rdoUnConsumed.Checked)
			{
				strQry.AppendLine("  having isnull(a.consumed,0) = 0  ");
			}
			Application.DoEvents();
			Application.DoEvents();
			DataTable records = new ShopSalesReportDAL().GetRecords(strQry.ToString());
			grdAllRecords.DataSource = null;
			Application.DoEvents();
			Application.DoEvents();
			if (records.Rows.Count > 0)
			{
				grdAllRecords.DataSource = records;
				grdAllRecords.RetrieveStructure(retrieveChildTables: false);
				Application.DoEvents();
				ApplyGridSettings();
				UiCtrlGridBar1.txtGridTitle.Text = "Q-01 Gift Card Liability Report ";
				ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			}
			else
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgRecordNoFoundValidatin"));
			}
			ModUtlGlobalFunctions.EndProgressBar(this);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.EndProgressBar(this);
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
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
}
