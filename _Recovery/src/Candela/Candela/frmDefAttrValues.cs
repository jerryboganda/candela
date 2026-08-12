using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.My;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmDefAttrValues : Form, IGeneral
{
	private enum EnumGridAttrValue
	{
		AttributeID,
		AttributeValueID,
		AttributeValue,
		SortOrder,
		ISReadOnly
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("txtSortOrder")]
	private TextBox _txtSortOrder;

	[AccessedThroughProperty("btnDelete")]
	private Button _btnDelete;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("btnSave")]
	private Button _btnSave;

	[AccessedThroughProperty("lblSortOrder")]
	private Label _lblSortOrder;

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

	[AccessedThroughProperty("TabAttrValues")]
	private TabControl _TabAttrValues;

	[AccessedThroughProperty("TabPgArea")]
	private TabPage _TabPgArea;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("cboAttrValues")]
	private ComboBox _cboAttrValues;

	[AccessedThroughProperty("lblCities")]
	private Label _lblCities;

	[AccessedThroughProperty("txtAttrValue")]
	private TextBox _txtAttrValue;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("ToolStrip2")]
	private ToolStrip _ToolStrip2;

	[AccessedThroughProperty("ToolStripSplitButton1")]
	private ToolStripSplitButton _ToolStripSplitButton1;

	[AccessedThroughProperty("btnDefineCaptionforAttributes")]
	private ToolStripMenuItem _btnDefineCaptionforAttributes;

	[AccessedThroughProperty("btnProductDefinition")]
	private ToolStripMenuItem _btnProductDefinition;

	[AccessedThroughProperty("btnUpdateProductAttributes")]
	private ToolStripMenuItem _btnUpdateProductAttributes;

	[AccessedThroughProperty("btnBarcodeLabelDesigner")]
	private ToolStripMenuItem _btnBarcodeLabelDesigner;

	[AccessedThroughProperty("btnItemBarcodePrinting")]
	private ToolStripMenuItem _btnItemBarcodePrinting;

	private NameValueCollection mobjControlList;

	private AttrValues mobjModel;

	private int intPkId;

	internal virtual TextBox txtSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyPressEventHandler value2 = txtSortOrder_KeyPress;
			if (_txtSortOrder != null)
			{
				_txtSortOrder.KeyPress -= value2;
			}
			_txtSortOrder = value;
			if (_txtSortOrder != null)
			{
				_txtSortOrder.KeyPress += value2;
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

	internal virtual Label lblSortOrder
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblSortOrder;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblSortOrder = value;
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
			EventHandler value2 = grdAllRecords_SelectionChanged;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged -= value2;
			}
			_grdAllRecords = value;
			if (_grdAllRecords != null)
			{
				_grdAllRecords.SelectionChanged += value2;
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

	internal virtual TabControl TabAttrValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabAttrValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabAttrValues = value;
		}
	}

	internal virtual TabPage TabPgArea
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPgArea;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPgArea = value;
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

	internal virtual ComboBox cboAttrValues
	{
		[DebuggerNonUserCode]
		get
		{
			return _cboAttrValues;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = cboCities_SelectedIndexChanged;
			if (_cboAttrValues != null)
			{
				_cboAttrValues.SelectedIndexChanged -= value2;
			}
			_cboAttrValues = value;
			if (_cboAttrValues != null)
			{
				_cboAttrValues.SelectedIndexChanged += value2;
			}
		}
	}

	internal virtual Label lblCities
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblCities;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblCities = value;
		}
	}

	internal virtual TextBox txtAttrValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtAttrValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtAttrValue = value;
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

	internal virtual ToolStrip ToolStrip2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStrip2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStrip2 = value;
		}
	}

	internal virtual ToolStripSplitButton ToolStripSplitButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ToolStripSplitButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ToolStripSplitButton1 = value;
		}
	}

	internal virtual ToolStripMenuItem btnDefineCaptionforAttributes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnDefineCaptionforAttributes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDefineCaptionforAttributes_Click;
			if (_btnDefineCaptionforAttributes != null)
			{
				_btnDefineCaptionforAttributes.Click -= value2;
			}
			_btnDefineCaptionforAttributes = value;
			if (_btnDefineCaptionforAttributes != null)
			{
				_btnDefineCaptionforAttributes.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnProductDefinition
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnProductDefinition;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnProductDefinition_Click;
			if (_btnProductDefinition != null)
			{
				_btnProductDefinition.Click -= value2;
			}
			_btnProductDefinition = value;
			if (_btnProductDefinition != null)
			{
				_btnProductDefinition.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnUpdateProductAttributes
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateProductAttributes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateProductAttributes_Click;
			if (_btnUpdateProductAttributes != null)
			{
				_btnUpdateProductAttributes.Click -= value2;
			}
			_btnUpdateProductAttributes = value;
			if (_btnUpdateProductAttributes != null)
			{
				_btnUpdateProductAttributes.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnBarcodeLabelDesigner
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnBarcodeLabelDesigner;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnBarcodeLabelDesigner_Click;
			if (_btnBarcodeLabelDesigner != null)
			{
				_btnBarcodeLabelDesigner.Click -= value2;
			}
			_btnBarcodeLabelDesigner = value;
			if (_btnBarcodeLabelDesigner != null)
			{
				_btnBarcodeLabelDesigner.Click += value2;
			}
		}
	}

	internal virtual ToolStripMenuItem btnItemBarcodePrinting
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnItemBarcodePrinting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnItemBarcodePrinting_Click;
			if (_btnItemBarcodePrinting != null)
			{
				_btnItemBarcodePrinting.Click -= value2;
			}
			_btnItemBarcodePrinting = value;
			if (_btnItemBarcodePrinting != null)
			{
				_btnItemBarcodePrinting.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmDefAttrValues()
	{
		base.Activated += frmDefAttrValues_Activated;
		base.Load += frmDefAttrValues_Load;
		base.KeyDown += frmDefAttrValues_KeyDown;
		base.FormClosing += frmDefAttrValues_FormClosing;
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
		this.txtSortOrder = new System.Windows.Forms.TextBox();
		this.btnDelete = new System.Windows.Forms.Button();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.btnSave = new System.Windows.Forms.Button();
		this.lblSortOrder = new System.Windows.Forms.Label();
		this.btnPrevious = new System.Windows.Forms.Button();
		this.btnFirst = new System.Windows.Forms.Button();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnCancel = new System.Windows.Forms.Button();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnLast = new System.Windows.Forms.Button();
		this.btnNew = new System.Windows.Forms.Button();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.TabAttrValues = new System.Windows.Forms.TabControl();
		this.TabPgArea = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.cboAttrValues = new System.Windows.Forms.ComboBox();
		this.lblCities = new System.Windows.Forms.Label();
		this.txtAttrValue = new System.Windows.Forms.TextBox();
		this.lblName = new System.Windows.Forms.Label();
		this.ToolStrip2 = new System.Windows.Forms.ToolStrip();
		this.btnDefineCaptionforAttributes = new System.Windows.Forms.ToolStripMenuItem();
		this.btnProductDefinition = new System.Windows.Forms.ToolStripMenuItem();
		this.btnUpdateProductAttributes = new System.Windows.Forms.ToolStripMenuItem();
		this.btnBarcodeLabelDesigner = new System.Windows.Forms.ToolStripMenuItem();
		this.btnItemBarcodePrinting = new System.Windows.Forms.ToolStripMenuItem();
		this.ToolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
		this.Panel1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.TabAttrValues.SuspendLayout();
		this.TabPgArea.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.ToolStrip2.SuspendLayout();
		this.SuspendLayout();
		System.Windows.Forms.TextBox textBox = this.txtSortOrder;
		System.Drawing.Point location = new System.Drawing.Point(114, 76);
		textBox.Location = location;
		this.txtSortOrder.MaxLength = 5;
		this.txtSortOrder.Name = "txtSortOrder";
		System.Windows.Forms.TextBox textBox2 = this.txtSortOrder;
		System.Drawing.Size size = new System.Drawing.Size(212, 20);
		textBox2.Size = size;
		this.txtSortOrder.TabIndex = 4;
		this.txtSortOrder.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		System.Windows.Forms.Button button = this.btnDelete;
		location = new System.Drawing.Point(509, 4);
		button.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button2 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnUpdate;
		location = new System.Drawing.Point(455, 4);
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
		location = new System.Drawing.Point(401, 4);
		button5.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button6 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Label label = this.lblSortOrder;
		location = new System.Drawing.Point(8, 79);
		label.Location = location;
		this.lblSortOrder.Name = "lblSortOrder";
		System.Windows.Forms.Label label2 = this.lblSortOrder;
		size = new System.Drawing.Size(100, 15);
		label2.Size = size;
		this.lblSortOrder.TabIndex = 7;
		this.lblSortOrder.Text = "Sort Order:";
		System.Windows.Forms.Button button7 = this.btnPrevious;
		location = new System.Drawing.Point(64, 4);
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
		location = new System.Drawing.Point(10, 4);
		button9.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button10 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		this.Panel1.Controls.Add(this.ToolStrip2);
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
		location = new System.Drawing.Point(0, 640);
		panel.Location = location;
		System.Windows.Forms.Panel panel2 = this.Panel1;
		System.Windows.Forms.Padding margin = new System.Windows.Forms.Padding(0);
		panel2.Margin = margin;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel3 = this.Panel1;
		size = new System.Drawing.Size(1119, 55);
		panel3.Size = size;
		this.Panel1.TabIndex = 6;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(1054, 4);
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
		location = new System.Drawing.Point(563, 4);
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
		location = new System.Drawing.Point(118, 4);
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
		location = new System.Drawing.Point(172, 4);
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
		location = new System.Drawing.Point(347, 4);
		button19.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button20 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		this.GroupBox2.Controls.Add(this.UiCtrlGridBar1);
		this.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(9, 127);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1090, 483);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 9;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.EditorsControlStyle.ButtonAppearance = Janus.Windows.GridEX.ButtonAppearance.Regular;
		this.grdAllRecords.EmptyRows = true;
		this.grdAllRecords.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.grdAllRecords.GroupByBoxVisible = false;
		this.grdAllRecords.HideSelection = Janus.Windows.GridEX.HideSelection.Highlight;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		this.grdAllRecords.RowHeaders = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1080, 437);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 4;
		this.grdAllRecords.TabKeyBehavior = Janus.Windows.GridEX.TabKeyBehavior.ControlNavigation;
		this.grdAllRecords.Tag = "NotSearchScreen";
		this.grdAllRecords.TotalRow = Janus.Windows.GridEX.InheritableBoolean.True;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(4, 10);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(1081, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 6;
		this.UiCtrlGridBar1.TabStop = false;
		this.TabAttrValues.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.TabAttrValues.Controls.Add(this.TabPgArea);
		System.Windows.Forms.TabControl tabAttrValues = this.TabAttrValues;
		location = new System.Drawing.Point(1, 1);
		tabAttrValues.Location = location;
		System.Windows.Forms.TabControl tabAttrValues2 = this.TabAttrValues;
		margin = new System.Windows.Forms.Padding(0);
		tabAttrValues2.Margin = margin;
		this.TabAttrValues.Name = "TabAttrValues";
		System.Windows.Forms.TabControl tabAttrValues3 = this.TabAttrValues;
		location = new System.Drawing.Point(0, 0);
		tabAttrValues3.Padding = location;
		this.TabAttrValues.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabAttrValues4 = this.TabAttrValues;
		size = new System.Drawing.Size(1108, 639);
		tabAttrValues4.Size = size;
		this.TabAttrValues.TabIndex = 5;
		this.TabPgArea.Controls.Add(this.GroupBox2);
		this.TabPgArea.Controls.Add(this.GroupBox1);
		System.Windows.Forms.TabPage tabPgArea = this.TabPgArea;
		location = new System.Drawing.Point(4, 22);
		tabPgArea.Location = location;
		System.Windows.Forms.TabPage tabPgArea2 = this.TabPgArea;
		margin = new System.Windows.Forms.Padding(0);
		tabPgArea2.Margin = margin;
		this.TabPgArea.Name = "TabPgArea";
		System.Windows.Forms.TabPage tabPgArea3 = this.TabPgArea;
		size = new System.Drawing.Size(1100, 613);
		tabPgArea3.Size = size;
		this.TabPgArea.TabIndex = 0;
		this.TabPgArea.Text = "Attribute Values";
		this.TabPgArea.UseVisualStyleBackColor = true;
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.cboAttrValues);
		this.GroupBox1.Controls.Add(this.lblCities);
		this.GroupBox1.Controls.Add(this.lblSortOrder);
		this.GroupBox1.Controls.Add(this.txtSortOrder);
		this.GroupBox1.Controls.Add(this.txtAttrValue);
		this.GroupBox1.Controls.Add(this.lblName);
		this.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System;
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(9, 6);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1076, 115);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 1;
		this.GroupBox1.TabStop = false;
		this.cboAttrValues.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cboAttrValues.FormattingEnabled = true;
		System.Windows.Forms.ComboBox comboBox = this.cboAttrValues;
		location = new System.Drawing.Point(114, 18);
		comboBox.Location = location;
		this.cboAttrValues.Name = "cboAttrValues";
		System.Windows.Forms.ComboBox comboBox2 = this.cboAttrValues;
		size = new System.Drawing.Size(212, 21);
		comboBox2.Size = size;
		this.cboAttrValues.TabIndex = 1;
		System.Windows.Forms.Label label3 = this.lblCities;
		location = new System.Drawing.Point(8, 21);
		label3.Location = location;
		this.lblCities.Name = "lblCities";
		System.Windows.Forms.Label label4 = this.lblCities;
		size = new System.Drawing.Size(100, 15);
		label4.Size = size;
		this.lblCities.TabIndex = 9;
		this.lblCities.Text = "Select Attribute:";
		System.Windows.Forms.TextBox textBox3 = this.txtAttrValue;
		location = new System.Drawing.Point(114, 47);
		textBox3.Location = location;
		this.txtAttrValue.MaxLength = 50;
		this.txtAttrValue.Name = "txtAttrValue";
		System.Windows.Forms.TextBox textBox4 = this.txtAttrValue;
		size = new System.Drawing.Size(212, 20);
		textBox4.Size = size;
		this.txtAttrValue.TabIndex = 2;
		this.txtAttrValue.Tag = "IsRequired";
		System.Windows.Forms.Label label5 = this.lblName;
		location = new System.Drawing.Point(8, 50);
		label5.Location = location;
		this.lblName.Name = "lblName";
		System.Windows.Forms.Label label6 = this.lblName;
		size = new System.Drawing.Size(100, 15);
		label6.Size = size;
		this.lblName.TabIndex = 0;
		this.lblName.Text = "Attribute Value:";
		this.ToolStrip2.BackColor = System.Drawing.Color.FromArgb(201, 222, 250);
		this.ToolStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStrip2.Dock = System.Windows.Forms.DockStyle.None;
		this.ToolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
		this.ToolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[1] { this.ToolStripSplitButton1 });
		System.Windows.Forms.ToolStrip toolStrip = this.ToolStrip2;
		location = new System.Drawing.Point(687, 8);
		toolStrip.Location = location;
		this.ToolStrip2.Name = "ToolStrip2";
		System.Windows.Forms.ToolStrip toolStrip2 = this.ToolStrip2;
		size = new System.Drawing.Size(61, 39);
		toolStrip2.Size = size;
		this.ToolStrip2.TabIndex = 56;
		this.ToolStrip2.Text = "ToolStrip2";
		this.btnDefineCaptionforAttributes.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnDefineCaptionforAttributes.Name = "btnDefineCaptionforAttributes";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem = this.btnDefineCaptionforAttributes;
		size = new System.Drawing.Size(229, 22);
		toolStripMenuItem.Size = size;
		this.btnDefineCaptionforAttributes.Text = " Define Caption for Attributes";
		this.btnProductDefinition.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnProductDefinition.Name = "btnProductDefinition";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem2 = this.btnProductDefinition;
		size = new System.Drawing.Size(229, 22);
		toolStripMenuItem2.Size = size;
		this.btnProductDefinition.Text = "Product Definition";
		this.btnUpdateProductAttributes.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnUpdateProductAttributes.Name = "btnUpdateProductAttributes";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3 = this.btnUpdateProductAttributes;
		size = new System.Drawing.Size(229, 22);
		toolStripMenuItem3.Size = size;
		this.btnUpdateProductAttributes.Text = "Update Product Attributes";
		this.btnBarcodeLabelDesigner.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnBarcodeLabelDesigner.Name = "btnBarcodeLabelDesigner";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem4 = this.btnBarcodeLabelDesigner;
		size = new System.Drawing.Size(229, 22);
		toolStripMenuItem4.Size = size;
		this.btnBarcodeLabelDesigner.Text = "Barcode Label Designer";
		this.btnItemBarcodePrinting.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.btnItemBarcodePrinting.Name = "btnItemBarcodePrinting";
		System.Windows.Forms.ToolStripMenuItem toolStripMenuItem5 = this.btnItemBarcodePrinting;
		size = new System.Drawing.Size(229, 22);
		toolStripMenuItem5.Size = size;
		this.btnItemBarcodePrinting.Text = "Item Barcode Printing";
		this.ToolStripSplitButton1.AutoSize = false;
		this.ToolStripSplitButton1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
		this.ToolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
		this.ToolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this.btnDefineCaptionforAttributes, this.btnProductDefinition, this.btnUpdateProductAttributes, this.btnBarcodeLabelDesigner, this.btnItemBarcodePrinting });
		this.ToolStripSplitButton1.Image = Candela.My.Resources.Resources.RelatedMenu;
		this.ToolStripSplitButton1.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
		this.ToolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Red;
		this.ToolStripSplitButton1.Name = "ToolStripSplitButton1";
		System.Windows.Forms.ToolStripSplitButton toolStripSplitButton = this.ToolStripSplitButton1;
		size = new System.Drawing.Size(58, 36);
		toolStripSplitButton.Size = size;
		this.ToolStripSplitButton1.Text = "ToolStripSplitButton1";
		this.ToolStripSplitButton1.ToolTipText = "Related Operations";
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1119, 695);
		this.ClientSize = size;
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.TabAttrValues);
		this.KeyPreview = true;
		this.Name = "frmDefAttrValues";
		this.Text = "Define Attribute Values";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.TabAttrValues.ResumeLayout(false);
		this.TabPgArea.ResumeLayout(false);
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ToolStrip2.ResumeLayout(false);
		this.ToolStrip2.PerformLayout();
		this.ResumeLayout(false);
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			int num = Screen.PrimaryScreen.WorkingArea.Width;
			grdAllRecords.Width = num;
			int num2 = checked((int)Math.Round((double)num / 2.08));
			grdAllRecords.RootTable.Columns[3].Width = num2;
			grdAllRecords.RootTable.Columns[2].Width = num2;
			grdAllRecords.ScrollBars = Janus.Windows.GridEX.ScrollBars.None;
			grdAllRecords.RootTable.Columns[3].FormatString = "";
			grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[0].Visible = false;
			grdAllRecords.RootTable.Columns[1].Visible = false;
			grdAllRecords.RootTable.Columns[4].Visible = false;
			grdAllRecords.TotalRowFormatStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.TotalRow = InheritableBoolean.False;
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
				txtAttrValue.Text = "";
				txtSortOrder.Text = "";
				btnNew.Enabled = false;
				btnSave.Enabled = false;
				btnUpdate.Enabled = false;
				btnDelete.Enabled = false;
				btnCancel.Enabled = false;
				SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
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
				grdAllRecords.Enabled = false;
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
				grdAllRecords.Enabled = true;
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
					if (dialogResult == DialogResult.Yes && new AttrValuesDAL().Deleted(mobjModel))
					{
						int num = grdAllRecords.Row;
						GetAllRecords();
						grdAllRecords_SelectionChanged(null, null);
						if (num > grdAllRecords.RowCount - 1)
						{
							num = grdAllRecords.RowCount - 1;
						}
						if (num >= 0)
						{
							grdAllRecords.Row = num;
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
			DataTable forCombo = new AttrValuesDAL().GetForCombo();
			DataRow dataRow = forCombo.NewRow();
			dataRow["Attribute ID"] = 0;
			dataRow["Attribute Name"] = ModUtlVariables.gstrComboZeroIndexString;
			forCombo.Rows.InsertAt(dataRow, 0);
			cboAttrValues.DisplayMember = "Attribute Name";
			cboAttrValues.ValueMember = "Attribute ID";
			cboAttrValues.DataSource = forCombo;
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
		try
		{
			mobjModel = new AttrValues();
			AttrValues attrValues = mobjModel;
			attrValues.AttributeID = Conversions.ToInteger(cboAttrValues.SelectedValue);
			attrValues.AttributeValueID = intPkId;
			attrValues.AttributeValue = txtAttrValue.Text.Trim();
			attrValues.SortOrder = Conversions.ToInteger(txtSortOrder.Text.Trim());
			attrValues.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
			attrValues.ActivityLog.ScreenTitle = "Attribute Values Configuration";
			attrValues.ActivityLog.LogGroup = "Configuration -> Misc";
			attrValues.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
			attrValues = null;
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
		try
		{
			DataTable all = new AttrValuesDAL().GetAll();
			DataView dataView = new DataView();
			dataView = global::Utility.Utility.GetFilterDataFromDataTable(all, "[Attribute ID] = " + Conversions.ToString(Conversions.ToInteger(cboAttrValues.SelectedValue)));
			grdAllRecords.DataSource = dataView;
			grdAllRecords.RetrieveStructure();
			ApplyGridSettings();
			ModUtlGlobalFunctions.AddAreaListToHashTable();
			if (grdAllRecords.RecordCount == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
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

	public bool IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		try
		{
			if ((Mode == global::Utility.Utility.EnumDataMode.New) | (Mode == global::Utility.Utility.EnumDataMode.Edit))
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(txtAttrValue.Text.Trim(), string.Empty, TextCompare: false) == 0)
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Attribute Value is required.");
					txtAttrValue.Focus();
					return false;
				}
				if (!Versioned.IsNumeric(txtSortOrder.Text))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Only numerical value is allowed in Sort order.");
					txtSortOrder.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "", TextCompare: false) == 0 && AttrValuesDAL.GetAttrVaueCount(Conversions.ToInteger(cboAttrValues.SelectedValue), txtAttrValue.Text.Trim(), Conversions.ToString((int)Mode), Conversions.ToString(intPkId)))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Attribute value cannot be duplicate.");
					txtAttrValue.Focus();
					return false;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Condition, "BackEndDeleteValidation", TextCompare: false) == 0 && AttrValuesDAL.GetAttrVaueCountForDelete(Conversions.ToInteger(cboAttrValues.SelectedValue), Conversions.ToString(intPkId)))
				{
					ModUtlGlobalFunctions.ShowErrorMessage("Dependent record exists (tblProductAttribute).");
					txtAttrValue.Focus();
					return false;
				}
			}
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
			txtAttrValue.Text = string.Empty;
			txtAttrValue.Tag = null;
			txtSortOrder.Text = Conversions.ToString(0);
			txtAttrValue.Focus();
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
		try
		{
			if (IsValidate(global::Utility.Utility.EnumDataMode.New))
			{
				DialogResult dialogResult = DialogResult.Yes;
				if (ModUtlVariables.gblnShowSaveConfirmationMessages)
				{
					dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
				}
				if (dialogResult == DialogResult.Yes && new AttrValuesDAL().Add(mobjModel))
				{
					GetAllRecords();
					ReSetControls();
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ModUtlGlobalFunctions.GetMessageString("gstrMsgDuplicateName"), TextCompare: false) == 0)
			{
				MessageBox.Show(ex2.Message);
				txtAttrValue.Focus();
			}
			else
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ex2.Message, ex2.Message, TextCompare: false) != 0)
				{
					throw ex2;
				}
				txtAttrValue.Focus();
			}
			ProjectData.ClearProjectError();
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
					if (dialogResult == DialogResult.Yes && new AttrValuesDAL().Update(mobjModel))
					{
						GetAllRecords();
						short num = (short)(grdAllRecords.RowCount - 1);
						short num2 = 0;
						while (true)
						{
							short num3 = num2;
							short num4 = num;
							if (num3 > num4)
							{
								break;
							}
							if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(grdAllRecords.GetRow(num2).Cells[0].Value, mobjModel.AttributeID, TextCompare: false))
							{
								grdAllRecords.Row = num2;
								break;
							}
							num2 = (short)unchecked(num2 + 1);
						}
						grdAllRecords_SelectionChanged(null, null);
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

	private void frmDefAttrValues_Activated(object sender, EventArgs e)
	{
		grdAllRecords.SelectionChanged += grdAllRecords_SelectionChanged;
	}

	private void frmDefAttrValues_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			FillCombos();
			cboAttrValues.Focus();
			ActiveControl = cboAttrValues;
			int num = Screen.PrimaryScreen.WorkingArea.Width;
			grdAllRecords.Width = num;
			int num2 = checked((int)Math.Round((double)num / 2.0));
			grdAllRecords.RootTable.Columns[3].Width = num2;
			grdAllRecords.RootTable.Columns[2].Width = num2;
			grdAllRecords.ScrollBars = Janus.Windows.GridEX.ScrollBars.None;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmDefAttrValues_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			cboAttrValues.Enabled = false;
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
					grdAllRecords_SelectionChanged(null, null);
				}
			}
			else if (e.Control & (e.KeyCode == Keys.X))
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Area");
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
		finally
		{
			cboAttrValues.Enabled = true;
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
				Update();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnDelete.Name, TextCompare: false) == 0)
			{
				Delete();
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnCancel.Name, TextCompare: false) == 0)
			{
				grdAllRecords_SelectionChanged(null, null);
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

	private void btnFirst_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				Button button = (Button)sender;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnFirst.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = 0;
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnPrevious.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row > 0)
					{
						grdAllRecords.Row -= 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnNext.Name, TextCompare: false) == 0)
				{
					if (grdAllRecords.Row >= 0)
					{
						grdAllRecords.Row += 1;
					}
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(button.Name, btnLast.Name, TextCompare: false) == 0)
				{
					grdAllRecords.Row = grdAllRecords.RowCount - 1;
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

	private void grdAllRecords_SelectionChanged(object sender, EventArgs e)
	{
		try
		{
			if (((DataView)grdAllRecords.DataSource).Count == 0)
			{
				ReSetControls();
			}
			else
			{
				if (grdAllRecords.GetRow() == null)
				{
					return;
				}
				if (grdAllRecords.GetRow().RowType == RowType.TotalRow)
				{
					grdAllRecords.Row = checked(grdAllRecords.Row - 1);
				}
				else if (grdAllRecords.GetRow().RowType != RowType.FilterRow)
				{
					intPkId = Conversions.ToInteger(grdAllRecords.GetValue(1));
					txtAttrValue.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(2).ToString()), " ", grdAllRecords.GetValue(2).ToString()));
					txtSortOrder.Text = Conversions.ToString(Interaction.IIf(Information.IsDBNull(grdAllRecords.GetValue(3).ToString()), 0, Convert.ToInt32(Conversion.Val(grdAllRecords.GetValue(3).ToString()))));
					if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectEqual(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.UCase("" + grdAllRecords.GetValue(4).ToString()), "READONLY", TextCompare: false) == 0, true, false), true, TextCompare: false))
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

	private void cboCities_SelectedIndexChanged(object sender, EventArgs e)
	{
		GetAllRecords();
		if (cboAttrValues.SelectedIndex == 0)
		{
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
		}
		else
		{
			ReSetControls();
		}
		cboAttrValues.Focus();
	}

	private void frmDefAttrValues_FormClosing(object sender, FormClosingEventArgs e)
	{
		ModUtlVariables.gblnShowHelp = false;
	}

	private void txtSortOrder_KeyPress(object sender, KeyPressEventArgs e)
	{
		if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) ? true : false)
		{
			e.Handled = true;
		}
	}

	private void btnItemBarcodePrinting_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmProductBarcodes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnBarcodeLabelDesigner_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmBarcodePrintTemplate);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnUpdateProductAttributes_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmUpdateProductAttributes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnProductDefinition_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefProduct);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}

	private void btnDefineCaptionforAttributes_Click(object sender, EventArgs e)
	{
		try
		{
			MDIParent1 mDIParent = default(MDIParent1);
			foreach (Form openForm in Application.OpenForms)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(openForm.Name, MyProject.Forms.MDIParent1.Name, TextCompare: false) == 0)
				{
					mDIParent = (MDIParent1)openForm;
				}
			}
			mDIParent.ShowForm(MyProject.Forms.frmDefAdditionalAttributes);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowInformationMessage(ex2.Message.ToString());
			ProjectData.ClearProjectError();
		}
	}
}
