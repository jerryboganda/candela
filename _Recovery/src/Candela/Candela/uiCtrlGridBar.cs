using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Candela.My;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.Export;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class uiCtrlGridBar : UserControl
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("btnApplyGridFormatting")]
	private Button _btnApplyGridFormatting;

	[AccessedThroughProperty("btnAdjust")]
	private Button _btnAdjust;

	[AccessedThroughProperty("btnPrint")]
	private Button _btnPrint;

	[AccessedThroughProperty("btnExport")]
	private Button _btnExport;

	[AccessedThroughProperty("lblGridTitle")]
	private Label _lblGridTitle;

	[AccessedThroughProperty("txtGridTitle")]
	private TextBox _txtGridTitle;

	[AccessedThroughProperty("PrintPreviewDialog1")]
	private PrintPreviewDialog _PrintPreviewDialog1;

	[AccessedThroughProperty("GridEXPrintDocument1")]
	private GridEXPrintDocument _GridEXPrintDocument1;

	[AccessedThroughProperty("ImageList1")]
	private ImageList _ImageList1;

	[AccessedThroughProperty("PageSetupDialog1")]
	private PageSetupDialog _PageSetupDialog1;

	[AccessedThroughProperty("chkCollapsExpand")]
	private CheckBox _chkCollapsExpand;

	[AccessedThroughProperty("chkHideZero")]
	private CheckBox _chkHideZero;

	[AccessedThroughProperty("btnEmail")]
	private Button _btnEmail;

	[AccessedThroughProperty("btnCSV")]
	private Button _btnCSV;

	[AccessedThroughProperty("ProgressBar1")]
	private ProgressBar _ProgressBar1;

	[AccessedThroughProperty("btnSaveLayout")]
	private Button _btnSaveLayout;

	[AccessedThroughProperty("GridEXExporter1")]
	private GridEXExporter _GridEXExporter1;

	[AccessedThroughProperty("btnGridReSize")]
	private Button _btnGridReSize;

	[AccessedThroughProperty("PrintDialog1")]
	private PrintDialog _PrintDialog1;

	private DataTable dtReport;

	private Control ParentControl;

	private Control GridParentControl;

	private bool isForm;

	private int gridHight;

	private int gridWidth;

	private int gridXPosition;

	private int gridYPosition;

	private int controlHight;

	private int controlWidht;

	private int controlXPosition;

	private int controlYPosition;

	private Control parentControlOfGRID;

	private int prdControlHight;

	private int prdControlWidht;

	private int prdControlXPosition;

	private int prdControlYPosition;

	private Control parentControlPrd;

	private uiCtrlProductCode ctlPrd;

	private Control AllparentControl;

	public bool _AutoAdjust;

	private int[] AryColWidth;

	private GridEX _MyGrid;

	internal virtual Button btnApplyGridFormatting
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnApplyGridFormatting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnDecreaseFont_Click;
			if (_btnApplyGridFormatting != null)
			{
				_btnApplyGridFormatting.Click -= value2;
			}
			_btnApplyGridFormatting = value;
			if (_btnApplyGridFormatting != null)
			{
				_btnApplyGridFormatting.Click += value2;
			}
		}
	}

	internal virtual Button btnAdjust
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnAdjust;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnAdjust_Click;
			if (_btnAdjust != null)
			{
				_btnAdjust.Click -= value2;
			}
			_btnAdjust = value;
			if (_btnAdjust != null)
			{
				_btnAdjust.Click += value2;
			}
		}
	}

	internal virtual Button btnPrint
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnPrint;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnPrint_Click;
			if (_btnPrint != null)
			{
				_btnPrint.Click -= value2;
			}
			_btnPrint = value;
			if (_btnPrint != null)
			{
				_btnPrint.Click += value2;
			}
		}
	}

	internal virtual Button btnExport
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExport_Click;
			if (_btnExport != null)
			{
				_btnExport.Click -= value2;
			}
			_btnExport = value;
			if (_btnExport != null)
			{
				_btnExport.Click += value2;
			}
		}
	}

	internal virtual Label lblGridTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblGridTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblGridTitle = value;
		}
	}

	internal virtual TextBox txtGridTitle
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGridTitle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGridTitle = value;
		}
	}

	internal virtual PrintPreviewDialog PrintPreviewDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintPreviewDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintPreviewDialog1 = value;
		}
	}

	internal virtual GridEXPrintDocument GridEXPrintDocument1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEXPrintDocument1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			PrintPageEventHandler value2 = PrintPage;
			if (_GridEXPrintDocument1 != null)
			{
				_GridEXPrintDocument1.PrintPage -= value2;
			}
			_GridEXPrintDocument1 = value;
			if (_GridEXPrintDocument1 != null)
			{
				_GridEXPrintDocument1.PrintPage += value2;
			}
		}
	}

	internal virtual ImageList ImageList1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ImageList1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ImageList1 = value;
		}
	}

	internal virtual PageSetupDialog PageSetupDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PageSetupDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PageSetupDialog1 = value;
		}
	}

	internal virtual CheckBox chkCollapsExpand
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkCollapsExpand;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkCollapsExpand_CheckedChanged;
			if (_chkCollapsExpand != null)
			{
				_chkCollapsExpand.CheckedChanged -= value2;
			}
			_chkCollapsExpand = value;
			if (_chkCollapsExpand != null)
			{
				_chkCollapsExpand.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkHideZero
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkHideZero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = chkHideZero_CheckedChanged;
			if (_chkHideZero != null)
			{
				_chkHideZero.CheckedChanged -= value2;
			}
			_chkHideZero = value;
			if (_chkHideZero != null)
			{
				_chkHideZero.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnEmail
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnEmail_Click;
			if (_btnEmail != null)
			{
				_btnEmail.Click -= value2;
			}
			_btnEmail = value;
			if (_btnEmail != null)
			{
				_btnEmail.Click += value2;
			}
		}
	}

	internal virtual Button btnCSV
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCSV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCSV_Click;
			if (_btnCSV != null)
			{
				_btnCSV.Click -= value2;
			}
			_btnCSV = value;
			if (_btnCSV != null)
			{
				_btnCSV.Click += value2;
			}
		}
	}

	internal virtual ProgressBar ProgressBar1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ProgressBar1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ProgressBar1 = value;
		}
	}

	public virtual Button btnSaveLayout
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveLayout;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveLayout_Click;
			if (_btnSaveLayout != null)
			{
				_btnSaveLayout.Click -= value2;
			}
			_btnSaveLayout = value;
			if (_btnSaveLayout != null)
			{
				_btnSaveLayout.Click += value2;
			}
		}
	}

	internal virtual GridEXExporter GridEXExporter1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GridEXExporter1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GridEXExporter1 = value;
		}
	}

	public virtual Button btnGridReSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnGridReSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnGridReSize_Click;
			if (_btnGridReSize != null)
			{
				_btnGridReSize.Click -= value2;
			}
			_btnGridReSize = value;
			if (_btnGridReSize != null)
			{
				_btnGridReSize.Click += value2;
			}
		}
	}

	internal virtual PrintDialog PrintDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintDialog1 = value;
		}
	}

	public GridEX MyGrid
	{
		get
		{
			return _MyGrid;
		}
		set
		{
			_MyGrid = value;
			GridEXPrintDocument1.GridEX = value;
		}
	}

	public uiCtrlGridBar()
	{
		__ENCAddToList(this);
		isForm = false;
		gridHight = 0;
		gridWidth = 0;
		gridXPosition = 0;
		gridYPosition = 0;
		controlHight = 0;
		controlWidht = 0;
		controlXPosition = 0;
		controlYPosition = 0;
		prdControlHight = 0;
		prdControlWidht = 0;
		prdControlXPosition = 0;
		prdControlYPosition = 0;
		_AutoAdjust = false;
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
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Candela.uiCtrlGridBar));
		this.btnPrint = new System.Windows.Forms.Button();
		this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
		this.btnExport = new System.Windows.Forms.Button();
		this.lblGridTitle = new System.Windows.Forms.Label();
		this.btnAdjust = new System.Windows.Forms.Button();
		this.btnApplyGridFormatting = new System.Windows.Forms.Button();
		this.txtGridTitle = new System.Windows.Forms.TextBox();
		this.PrintPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
		this.GridEXPrintDocument1 = new Janus.Windows.GridEX.GridEXPrintDocument();
		this.PageSetupDialog1 = new System.Windows.Forms.PageSetupDialog();
		this.chkCollapsExpand = new System.Windows.Forms.CheckBox();
		this.chkHideZero = new System.Windows.Forms.CheckBox();
		this.btnEmail = new System.Windows.Forms.Button();
		this.btnCSV = new System.Windows.Forms.Button();
		this.ProgressBar1 = new System.Windows.Forms.ProgressBar();
		this.btnSaveLayout = new System.Windows.Forms.Button();
		this.GridEXExporter1 = new Janus.Windows.GridEX.Export.GridEXExporter(this.components);
		this.btnGridReSize = new System.Windows.Forms.Button();
		this.PrintDialog1 = new System.Windows.Forms.PrintDialog();
		this.SuspendLayout();
		this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnPrint.ImageIndex = 2;
		this.btnPrint.ImageList = this.ImageList1;
		System.Windows.Forms.Button button = this.btnPrint;
		System.Drawing.Point location = new System.Drawing.Point(518, 0);
		button.Location = location;
		this.btnPrint.Name = "btnPrint";
		System.Windows.Forms.Button button2 = this.btnPrint;
		System.Drawing.Size size = new System.Drawing.Size(26, 26);
		button2.Size = size;
		this.btnPrint.TabIndex = 8;
		this.btnPrint.Tag = "HideText";
		this.btnPrint.Text = " ";
		this.btnPrint.UseVisualStyleBackColor = true;
		this.ImageList1.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ImageList1.ImageStream");
		this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
		this.ImageList1.Images.SetKeyName(0, "Adjust.ico");
		this.ImageList1.Images.SetKeyName(1, "Excel.ico");
		this.ImageList1.Images.SetKeyName(2, "print.ico");
		this.ImageList1.Images.SetKeyName(3, "Email App Icon.ico");
		this.ImageList1.Images.SetKeyName(4, "Workbook-Auto Format.png");
		this.ImageList1.Images.SetKeyName(5, "grd_exp_bw.jpg");
		this.ImageList1.Images.SetKeyName(6, "grd_min_bw.jpg");
		this.btnExport.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnExport.ForeColor = System.Drawing.SystemColors.ActiveCaption;
		this.btnExport.ImageIndex = 1;
		this.btnExport.ImageList = this.ImageList1;
		System.Windows.Forms.Button button3 = this.btnExport;
		location = new System.Drawing.Point(492, 0);
		button3.Location = location;
		this.btnExport.Name = "btnExport";
		System.Windows.Forms.Button button4 = this.btnExport;
		size = new System.Drawing.Size(26, 26);
		button4.Size = size;
		this.btnExport.TabIndex = 7;
		this.btnExport.Tag = "HideText";
		this.btnExport.Text = " ";
		this.btnExport.UseVisualStyleBackColor = true;
		this.lblGridTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.lblGridTitle.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.lblGridTitle;
		location = new System.Drawing.Point(114, 5);
		label.Location = location;
		this.lblGridTitle.Name = "lblGridTitle";
		System.Windows.Forms.Label label2 = this.lblGridTitle;
		size = new System.Drawing.Size(39, 18);
		label2.Size = size;
		this.lblGridTitle.TabIndex = 5;
		this.lblGridTitle.Text = "Label1";
		this.btnAdjust.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.btnAdjust.ImageIndex = 0;
		this.btnAdjust.ImageList = this.ImageList1;
		System.Windows.Forms.Button button5 = this.btnAdjust;
		location = new System.Drawing.Point(28, 0);
		button5.Location = location;
		this.btnAdjust.Name = "btnAdjust";
		System.Windows.Forms.Button button6 = this.btnAdjust;
		size = new System.Drawing.Size(26, 25);
		button6.Size = size;
		this.btnAdjust.TabIndex = 4;
		this.btnAdjust.Tag = "HideText";
		this.btnAdjust.Text = " ";
		this.btnAdjust.UseVisualStyleBackColor = true;
		this.btnApplyGridFormatting.Anchor = System.Windows.Forms.AnchorStyles.Left;
		this.btnApplyGridFormatting.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnApplyGridFormatting.ImageList = this.ImageList1;
		System.Windows.Forms.Button button7 = this.btnApplyGridFormatting;
		location = new System.Drawing.Point(3, 0);
		button7.Location = location;
		this.btnApplyGridFormatting.Name = "btnApplyGridFormatting";
		System.Windows.Forms.Button button8 = this.btnApplyGridFormatting;
		size = new System.Drawing.Size(26, 25);
		button8.Size = size;
		this.btnApplyGridFormatting.TabIndex = 1;
		this.btnApplyGridFormatting.Tag = "HideText";
		this.btnApplyGridFormatting.Text = " F";
		this.btnApplyGridFormatting.UseVisualStyleBackColor = true;
		this.txtGridTitle.Anchor = System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.TextBox textBox = this.txtGridTitle;
		location = new System.Drawing.Point(157, 3);
		textBox.Location = location;
		this.txtGridTitle.MaxLength = 100;
		this.txtGridTitle.Name = "txtGridTitle";
		System.Windows.Forms.TextBox textBox2 = this.txtGridTitle;
		size = new System.Drawing.Size(227, 20);
		textBox2.Size = size;
		this.txtGridTitle.TabIndex = 9;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialog = this.PrintPreviewDialog1;
		size = new System.Drawing.Size(0, 0);
		printPreviewDialog.AutoScrollMargin = size;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialog2 = this.PrintPreviewDialog1;
		size = new System.Drawing.Size(0, 0);
		printPreviewDialog2.AutoScrollMinSize = size;
		System.Windows.Forms.PrintPreviewDialog printPreviewDialog3 = this.PrintPreviewDialog1;
		size = new System.Drawing.Size(400, 300);
		printPreviewDialog3.ClientSize = size;
		this.PrintPreviewDialog1.Document = this.GridEXPrintDocument1;
		this.PrintPreviewDialog1.Enabled = true;
		this.PrintPreviewDialog1.Icon = (System.Drawing.Icon)resources.GetObject("PrintPreviewDialog1.Icon");
		this.PrintPreviewDialog1.Name = "PrintPreviewDialog1";
		this.PrintPreviewDialog1.ShowIcon = false;
		this.PrintPreviewDialog1.Visible = false;
		this.GridEXPrintDocument1.ExpandFarColumn = false;
		this.GridEXPrintDocument1.PageHeaderFormatStyle.FontBold = Janus.Windows.GridEX.TriState.True;
		this.GridEXPrintDocument1.PageHeaderFormatStyle.FontUnderline = Janus.Windows.GridEX.TriState.True;
		this.GridEXPrintDocument1.PrintHierarchical = true;
		this.PageSetupDialog1.Document = this.GridEXPrintDocument1;
		this.chkCollapsExpand.Checked = true;
		this.chkCollapsExpand.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox checkBox = this.chkCollapsExpand;
		location = new System.Drawing.Point(57, 5);
		checkBox.Location = location;
		this.chkCollapsExpand.Name = "chkCollapsExpand";
		System.Windows.Forms.CheckBox checkBox2 = this.chkCollapsExpand;
		size = new System.Drawing.Size(59, 17);
		checkBox2.Size = size;
		this.chkCollapsExpand.TabIndex = 10;
		this.chkCollapsExpand.Text = "Exp";
		this.chkCollapsExpand.UseVisualStyleBackColor = true;
		System.Windows.Forms.CheckBox checkBox3 = this.chkHideZero;
		location = new System.Drawing.Point(95, 3);
		checkBox3.Location = location;
		this.chkHideZero.Name = "chkHideZero";
		System.Windows.Forms.CheckBox checkBox4 = this.chkHideZero;
		size = new System.Drawing.Size(21, 19);
		checkBox4.Size = size;
		this.chkHideZero.TabIndex = 11;
		this.chkHideZero.UseVisualStyleBackColor = true;
		this.chkHideZero.Visible = false;
		this.btnEmail.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnEmail.ImageIndex = 3;
		this.btnEmail.ImageList = this.ImageList1;
		System.Windows.Forms.Button button9 = this.btnEmail;
		location = new System.Drawing.Point(440, 0);
		button9.Location = location;
		this.btnEmail.Name = "btnEmail";
		System.Windows.Forms.Button button10 = this.btnEmail;
		size = new System.Drawing.Size(26, 26);
		button10.Size = size;
		this.btnEmail.TabIndex = 12;
		this.btnEmail.Tag = "HideText";
		this.btnEmail.Text = " ";
		this.btnEmail.UseVisualStyleBackColor = true;
		this.btnCSV.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnCSV.ImageIndex = 4;
		this.btnCSV.ImageList = this.ImageList1;
		System.Windows.Forms.Button button11 = this.btnCSV;
		location = new System.Drawing.Point(466, 0);
		button11.Location = location;
		this.btnCSV.Name = "btnCSV";
		System.Windows.Forms.Button button12 = this.btnCSV;
		size = new System.Drawing.Size(26, 26);
		button12.Size = size;
		this.btnCSV.TabIndex = 12;
		this.btnCSV.Tag = "HideText";
		this.btnCSV.Text = " ";
		this.btnCSV.UseVisualStyleBackColor = true;
		this.ProgressBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.ProgressBar progressBar = this.ProgressBar1;
		location = new System.Drawing.Point(157, 2);
		progressBar.Location = location;
		this.ProgressBar1.Name = "ProgressBar1";
		System.Windows.Forms.ProgressBar progressBar2 = this.ProgressBar1;
		size = new System.Drawing.Size(230, 23);
		progressBar2.Size = size;
		this.ProgressBar1.Step = 50;
		this.ProgressBar1.TabIndex = 13;
		this.ProgressBar1.Visible = false;
		this.btnSaveLayout.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnSaveLayout.BackColor = System.Drawing.Color.Transparent;
		this.btnSaveLayout.Image = (System.Drawing.Image)resources.GetObject("btnSaveLayout.Image");
		System.Windows.Forms.Button button13 = this.btnSaveLayout;
		location = new System.Drawing.Point(389, 0);
		button13.Location = location;
		this.btnSaveLayout.Name = "btnSaveLayout";
		System.Windows.Forms.Button button14 = this.btnSaveLayout;
		size = new System.Drawing.Size(26, 26);
		button14.Size = size;
		this.btnSaveLayout.TabIndex = 14;
		this.btnSaveLayout.Tag = "HideText";
		this.btnSaveLayout.Text = " ";
		this.btnSaveLayout.UseVisualStyleBackColor = false;
		this.GridEXExporter1.IncludeChildTables = true;
		this.btnGridReSize.Anchor = System.Windows.Forms.AnchorStyles.Right;
		this.btnGridReSize.BackColor = System.Drawing.Color.Transparent;
		this.btnGridReSize.Enabled = false;
		this.btnGridReSize.ImageIndex = 5;
		this.btnGridReSize.ImageList = this.ImageList1;
		System.Windows.Forms.Button button15 = this.btnGridReSize;
		location = new System.Drawing.Point(415, 0);
		button15.Location = location;
		this.btnGridReSize.Name = "btnGridReSize";
		System.Windows.Forms.Button button16 = this.btnGridReSize;
		size = new System.Drawing.Size(26, 26);
		button16.Size = size;
		this.btnGridReSize.TabIndex = 15;
		this.btnGridReSize.Tag = "HideText";
		this.btnGridReSize.Text = " ";
		this.btnGridReSize.UseVisualStyleBackColor = false;
		this.PrintDialog1.AllowSomePages = true;
		this.PrintDialog1.Document = this.GridEXPrintDocument1;
		this.PrintDialog1.UseEXDialog = true;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		this.Controls.Add(this.btnGridReSize);
		this.Controls.Add(this.btnSaveLayout);
		this.Controls.Add(this.ProgressBar1);
		this.Controls.Add(this.btnCSV);
		this.Controls.Add(this.btnEmail);
		this.Controls.Add(this.chkHideZero);
		this.Controls.Add(this.chkCollapsExpand);
		this.Controls.Add(this.txtGridTitle);
		this.Controls.Add(this.btnExport);
		this.Controls.Add(this.btnPrint);
		this.Controls.Add(this.lblGridTitle);
		this.Controls.Add(this.btnApplyGridFormatting);
		this.Controls.Add(this.btnAdjust);
		this.Name = "uiCtrlGridBar";
		size = new System.Drawing.Size(547, 25);
		this.Size = size;
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private object ExcelExport(GridEX MyDataGrid, int Flag)
	{
		checked
		{
			if (MyDataGrid.RootTable != null && MyDataGrid.RootTable.Columns.Count != 0)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Excel.Application"));
				if (objectValue == null)
				{
					Interaction.MsgBox("It appears that Excel is not installed on this machine. This operation requires MS Excel to be installed on this machine.", MsgBoxStyle.Critical);
					return null;
				}
				object obj = objectValue;
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Workbooks", new object[0], null, null, null), null, "Add", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSet(obj, null, "SheetsInNewWorkbook", new object[1] { 1 }, null, null);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Worksheets", new object[1] { 1 }, null, null, null), null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.No)
				{
					int num = 1;
					double num2 = 1.0;
					foreach (GridEXColumn column in MyDataGrid.RootTable.Columns)
					{
						if (column.Visible)
						{
							object instance = obj;
							object[] array = new object[2] { 1, num };
							object[] arguments = array;
							bool[] array2 = new bool[2] { false, true };
							object instance2 = NewLateBinding.LateGet(instance, null, "Cells", arguments, null, null, array2);
							if (array2[1])
							{
								num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
							}
							NewLateBinding.LateSetComplex(instance2, null, "Value", new object[1] { column.Caption }, null, null, OptimisticSet: false, RValueBase: true);
							object instance3 = obj;
							array = new object[2] { 1, num };
							object[] arguments2 = array;
							array2 = new bool[2] { false, true };
							object instance4 = NewLateBinding.LateGet(instance3, null, "Cells", arguments2, null, null, array2);
							if (array2[1])
							{
								num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
							}
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "Font", new object[0], null, null, null), null, "bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
							num++;
						}
					}
					int num3 = MyDataGrid.RootTable.ChildTables.Count - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						num = 1;
						num2++;
						int num7 = MyDataGrid.RootTable.ChildTables[num4].Columns.Count - 1;
						int num8 = 0;
						while (true)
						{
							int num9 = num8;
							num6 = num7;
							if (num9 > num6)
							{
								break;
							}
							if (MyDataGrid.RootTable.ChildTables[num4].Columns[num8].Visible)
							{
								object instance5 = obj;
								object[] array = new object[2] { num2, num };
								object[] arguments3 = array;
								bool[] array2 = new bool[2] { true, true };
								object instance6 = NewLateBinding.LateGet(instance5, null, "Cells", arguments3, null, null, array2);
								if (array2[0])
								{
									num2 = (double)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(double));
								}
								if (array2[1])
								{
									num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
								}
								NewLateBinding.LateSetComplex(instance6, null, "value", new object[1] { MyDataGrid.RootTable.ChildTables[num4].Columns[num8].Caption }, null, null, OptimisticSet: false, RValueBase: true);
								object instance7 = obj;
								array = new object[2] { num2, num };
								object[] arguments4 = array;
								array2 = new bool[2] { true, true };
								object instance8 = NewLateBinding.LateGet(instance7, null, "Cells", arguments4, null, null, array2);
								if (array2[0])
								{
									num2 = (double)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(double));
								}
								if (array2[1])
								{
									num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
								}
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance8, null, "Font", new object[0], null, null, null), null, "bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								num++;
							}
							num8++;
						}
						num4++;
					}
					num = (int)Math.Round(num2 + 1.0);
					int num10 = 1;
					int num11 = 1;
					frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
					if (Flag == 1)
					{
						GetParent(Parent);
						frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(ParentControl.Name, MyGrid.RowCount, "Exporting data into Excel");
						ParentControl.Enabled = false;
					}
					int num12 = MyDataGrid.RowCount - 1;
					int num13 = 0;
					while (true)
					{
						int num14 = num13;
						int num6 = num12;
						if (num14 > num6)
						{
							break;
						}
						if (Flag == 1)
						{
							frmProgressBar_Dynamic2.PB.Value = num13;
						}
						int num15 = 1;
						int num16 = MyDataGrid.RootTable.Columns.Count - 1;
						int num17 = 0;
						while (true)
						{
							int num18 = num17;
							num6 = num16;
							if (num18 > num6)
							{
								break;
							}
							if (MyDataGrid.RootTable.Columns[num17].Visible & !MyDataGrid.RootTable.Columns[num17].IsGrouped)
							{
								Application.DoEvents();
								object instance9 = obj;
								object[] array = new object[2] { num, num15 };
								object[] arguments5 = array;
								bool[] array2 = new bool[2] { true, true };
								object instance10 = NewLateBinding.LateGet(instance9, null, "Cells", arguments5, null, null, array2);
								if (array2[0])
								{
									num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
								}
								if (array2[1])
								{
									num15 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
								}
								NewLateBinding.LateSetComplex(instance10, null, "Value", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf((object)MyDataGrid.RootTable.Columns[num17].Type == typeof(string), "'" + MyDataGrid.GetRow(num13).Cells[num17].Text, MyDataGrid.GetRow(num13).Cells[num17].Text)) }, null, null, OptimisticSet: false, RValueBase: true);
								if (MyDataGrid.GetRow(num13).RowType == RowType.GroupHeader)
								{
									object instance11 = obj;
									array = new object[2] { num, num10 };
									object[] arguments6 = array;
									array2 = new bool[2] { true, true };
									object instance12 = NewLateBinding.LateGet(instance11, null, "Cells", arguments6, null, null, array2);
									if (array2[0])
									{
										num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
									}
									if (array2[1])
									{
										num10 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
									}
									NewLateBinding.LateSetComplex(instance12, null, "Value", new object[1] { Operators.ConcatenateObject(MyDataGrid.RootTable.Groups[num10 - 1].GroupPrefix + " ", MyDataGrid.GetRow(num13).GroupValue) }, null, null, OptimisticSet: false, RValueBase: true);
									object instance13 = obj;
									array = new object[2] { num, num10 };
									object[] arguments7 = array;
									array2 = new bool[2] { true, true };
									object instance14 = NewLateBinding.LateGet(instance13, null, "Cells", arguments7, null, null, array2);
									if (array2[0])
									{
										num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
									}
									if (array2[1])
									{
										num10 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
									}
									NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance14, null, "Font", new object[0], null, null, null), null, "bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
									num10 = ((num10 >= MyDataGrid.RootTable.Groups.Count) ? 1 : (num10 + 1));
									break;
								}
								num15++;
							}
							num17++;
						}
						int num19 = MyDataGrid.RootTable.ChildTables.Count - 1;
						int num20 = 0;
						while (true)
						{
							int num21 = num20;
							num6 = num19;
							if (num21 > num6)
							{
								break;
							}
							GridEXRow[] childRows = MyDataGrid.GetRow(num13).GetChildRows();
							foreach (GridEXRow gridEXRow in childRows)
							{
								num15 = 1;
								num++;
								num13++;
								int num22 = MyDataGrid.RootTable.ChildTables[num20].Columns.Count - 1;
								int num23 = 0;
								while (true)
								{
									int num24 = num23;
									num6 = num22;
									if (num24 > num6)
									{
										break;
									}
									if (MyDataGrid.RootTable.ChildTables[num20].Columns[num23].Visible & !MyDataGrid.RootTable.ChildTables[num20].Columns[num23].IsGrouped)
									{
										object instance15 = obj;
										object[] array = new object[2] { num, num15 };
										object[] arguments8 = array;
										bool[] array2 = new bool[2] { true, true };
										object instance16 = NewLateBinding.LateGet(instance15, null, "Cells", arguments8, null, null, array2);
										if (array2[0])
										{
											num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
										}
										if (array2[1])
										{
											num15 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
										}
										NewLateBinding.LateSetComplex(instance16, null, "Value", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf(MyDataGrid.RootTable.ChildTables[num20].Columns[num23].ColumnType == ColumnType.Text, "'" + gridEXRow.Cells[num23].Text, gridEXRow.Cells[num23].Text)) }, null, null, OptimisticSet: false, RValueBase: true);
										if (gridEXRow.RowType == RowType.GroupHeader)
										{
											object instance17 = obj;
											array = new object[2] { num, num11 };
											object[] arguments9 = array;
											array2 = new bool[2] { true, true };
											object instance18 = NewLateBinding.LateGet(instance17, null, "Cells", arguments9, null, null, array2);
											if (array2[0])
											{
												num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
											}
											if (array2[1])
											{
												num11 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
											}
											NewLateBinding.LateSetComplex(instance18, null, "Value", new object[1] { gridEXRow.GroupCaption }, null, null, OptimisticSet: false, RValueBase: true);
											object instance19 = obj;
											array = new object[2] { num, num11 };
											object[] arguments10 = array;
											array2 = new bool[2] { true, true };
											object instance20 = NewLateBinding.LateGet(instance19, null, "Cells", arguments10, null, null, array2);
											if (array2[0])
											{
												num = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
											}
											if (array2[1])
											{
												num11 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
											}
											NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance20, null, "Font", new object[0], null, null, null), null, "bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
											num11 = ((num11 >= MyDataGrid.RootTable.ChildTables[num20].Groups.Count) ? 1 : (num11 + 1));
											break;
										}
										num15++;
									}
									num23++;
								}
							}
							num20++;
						}
						num++;
						num13++;
					}
					if (Flag == 1)
					{
						frmProgressBar_Dynamic2.Dispose();
					}
				}
				else if (ModUtlVariables.gEnumIsRightToLeft == RightToLeft.Yes)
				{
					int num25 = 0;
					foreach (GridEXColumn column2 in MyDataGrid.RootTable.Columns)
					{
						if (column2.Visible)
						{
							num25++;
						}
					}
					int num26 = num25;
					foreach (GridEXColumn column3 in MyDataGrid.RootTable.Columns)
					{
						if (column3.Visible)
						{
							object instance21 = obj;
							object[] array = new object[2] { 1, num26 };
							object[] arguments11 = array;
							bool[] array2 = new bool[2] { false, true };
							object instance22 = NewLateBinding.LateGet(instance21, null, "Cells", arguments11, null, null, array2);
							if (array2[1])
							{
								num26 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
							}
							NewLateBinding.LateSetComplex(instance22, null, "Value", new object[1] { column3.Caption }, null, null, OptimisticSet: false, RValueBase: true);
							object instance23 = obj;
							array = new object[2] { 1, num26 };
							object[] arguments12 = array;
							array2 = new bool[2] { false, true };
							object instance24 = NewLateBinding.LateGet(instance23, null, "Cells", arguments12, null, null, array2);
							if (array2[1])
							{
								num26 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
							}
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance24, null, "Font", new object[0], null, null, null), null, "bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
							num26--;
						}
					}
					num26 = 2;
					GridEXRow[] rows = MyDataGrid.GetRows();
					foreach (GridEXRow gridEXRow2 in rows)
					{
						int num27 = num25;
						foreach (GridEXCell item in (IEnumerable)gridEXRow2.Cells)
						{
							if (item.Column.Visible)
							{
								object instance25 = obj;
								object[] array = new object[2] { num26, num27 };
								object[] arguments13 = array;
								bool[] array2 = new bool[2] { true, true };
								object instance26 = NewLateBinding.LateGet(instance25, null, "Cells", arguments13, null, null, array2);
								if (array2[0])
								{
									num26 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
								}
								if (array2[1])
								{
									num27 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
								}
								NewLateBinding.LateSetComplex(instance26, null, "Value", new object[1] { RuntimeHelpers.GetObjectValue(Interaction.IIf((object)item.Column.Type == typeof(string), "'" + item.Text, item.Text)) }, null, null, OptimisticSet: false, RValueBase: true);
								num27--;
							}
						}
						num26++;
					}
				}
				NewLateBinding.LateCall(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Worksheets", new object[1] { 1 }, null, null, null), null, "Range", new object[2] { "A1", "Z1" }, null, null, null), null, "EntireColumn", new object[0], null, null, null), null, "AutoFit", new object[0], null, null, null, IgnoreReturn: true);
				obj = null;
				return objectValue;
			}
			object result = default(object);
			return result;
		}
	}

	private bool ExportToExcel(DataTable dt, string FileName)
	{
		bool result;
		try
		{
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnCSV_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (_MyGrid.RowCount <= 0)
				{
					Interaction.MsgBox("No data to export", MsgBoxStyle.Critical);
					return;
				}
				frmCustomizeExportToCSV frmCustomizeExportToCSV2 = new frmCustomizeExportToCSV(_MyGrid);
				frmCustomizeExportToCSV2.ShowDialog();
				if (!frmCustomizeExportToCSV2.IsExport)
				{
					return;
				}
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.AddExtension = true;
				saveFileDialog.DefaultExt = ".CSV";
				saveFileDialog.Filter = "CSV Files|*.CSV";
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				string fileName = saveFileDialog.FileName;
				if (fileName.Length <= 0)
				{
					return;
				}
				StringBuilder stringBuilder = new StringBuilder();
				StreamWriter streamWriter;
				if (!File.Exists(fileName))
				{
					streamWriter = new StreamWriter(fileName);
				}
				else
				{
					File.Delete(fileName);
					streamWriter = new StreamWriter(fileName);
				}
				StringBuilder stringBuilder2 = stringBuilder;
				object obj = "";
				int num = _MyGrid.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (_MyGrid.RootTable.Columns[num2].Visible && ((Operators.CompareString(frmCustomizeExportToCSV2.SelectedColumns.ToString(), "", TextCompare: false) != 0 && frmCustomizeExportToCSV2.SelectedColumns.ToString().Contains(_MyGrid.RootTable.Columns[num2].Caption)) ? true : false))
					{
						obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, _MyGrid.RootTable.Columns[num2].Caption.Replace(",", "").ToString().Replace("\r\n", " ")), ", ");
					}
					num2++;
				}
				stringBuilder2.AppendLine(Conversions.ToString(obj));
				obj = ", ";
				int num5 = _MyGrid.RootTable.ChildTables.Count - 1;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					int num4 = num5;
					if (num7 > num4)
					{
						break;
					}
					int num8 = _MyGrid.RootTable.ChildTables[num6].Columns.Count - 1;
					int num9 = 0;
					while (true)
					{
						int num10 = num9;
						num4 = num8;
						if (num10 > num4)
						{
							break;
						}
						if (_MyGrid.RootTable.ChildTables[num6].Columns[num9].Visible)
						{
							obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, Strings.Replace(_MyGrid.RootTable.ChildTables[num6].Columns[num9].Caption, ",", "")), ", ");
						}
						num9++;
					}
					stringBuilder2.AppendLine(Conversions.ToString(obj));
					num6++;
				}
				int num11 = _MyGrid.RowCount - 1;
				int num12 = 0;
				while (true)
				{
					int num13 = num12;
					int num4 = num11;
					if (num13 > num4)
					{
						break;
					}
					obj = "";
					int num14 = _MyGrid.RootTable.Columns.Count - 1;
					int num15 = 0;
					while (true)
					{
						int num16 = num15;
						num4 = num14;
						if (num16 > num4)
						{
							break;
						}
						if (_MyGrid.RootTable.Columns[num15].Visible && ((Operators.CompareString(frmCustomizeExportToCSV2.SelectedColumns.ToString(), "", TextCompare: false) != 0 && frmCustomizeExportToCSV2.SelectedColumns.ToString().Contains(_MyGrid.RootTable.Columns[num15].Caption)) ? true : false))
						{
							obj = Operators.ConcatenateObject(Operators.ConcatenateObject(obj, Strings.Replace(_MyGrid.GetRow(num12).Cells[num15].Text, ",", "")), ", ");
						}
						num15++;
					}
					stringBuilder2.AppendLine(Conversions.ToString(obj));
					int num17 = _MyGrid.RootTable.ChildTables.Count - 1;
					int num18 = 0;
					while (true)
					{
						int num19 = num18;
						num4 = num17;
						if (num19 > num4)
						{
							break;
						}
						GridEXRow[] childRows = _MyGrid.GetRow(num12).GetChildRows();
						foreach (GridEXRow gridEXRow in childRows)
						{
							string text = ", ";
							int num20 = _MyGrid.RootTable.ChildTables[num18].Columns.Count - 1;
							int num21 = 0;
							while (true)
							{
								int num22 = num21;
								num4 = num20;
								if (num22 > num4)
								{
									break;
								}
								if (_MyGrid.RootTable.ChildTables[num18].Columns[num21].Visible)
								{
									text = text + Strings.Replace(gridEXRow.Cells[num21].Text, ",", "") + ", ";
								}
								num21++;
							}
							stringBuilder2.AppendLine(text);
						}
						num18++;
					}
					num12++;
				}
				stringBuilder2 = null;
				streamWriter.Write(stringBuilder.ToString());
				streamWriter.AutoFlush = true;
				streamWriter.Close();
				stringBuilder = null;
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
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

	private void btnExport_Click(object sender, EventArgs e)
	{
		if (_MyGrid.RowCount <= 0)
		{
			Interaction.MsgBox("No data to export", MsgBoxStyle.Critical);
			return;
		}
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.AddExtension = true;
		saveFileDialog.DefaultExt = ".xls";
		saveFileDialog.Filter = "Excel Files|*.xls";
		if (saveFileDialog.ShowDialog() != DialogResult.OK)
		{
			return;
		}
		Application.DoEvents();
		Application.DoEvents();
		string fileName = saveFileDialog.FileName;
		if (fileName.Length <= 0)
		{
			return;
		}
		if ((_MyGrid.RootTable.Groups.Count > 0) | (_MyGrid.RootTable.ChildTables.Count > 0))
		{
			GridExportSettings gridExportSettings = new GridExportSettings();
			gridExportSettings.GridProperty.SelectedObject = GridEXExporter1;
			gridExportSettings.ShowDialog();
		}
		FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.ReadWrite);
		try
		{
			Cursor = Cursors.WaitCursor;
			GridEXExporter1.GridEX = _MyGrid;
			GridEXExporter1.Export(fileStream);
			ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgAfterExport"));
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
			GridEXExporter1.Dispose();
			fileStream.Flush();
			fileStream.Close();
			Cursor = Cursors.Default;
		}
	}

	private void btnPrint_Click(object sender, EventArgs e)
	{
		try
		{
			if (_MyGrid.RowCount <= 0)
			{
				Interaction.MsgBox("No data to print", MsgBoxStyle.Critical);
			}
			else if (PageSetupDialog1.ShowDialog() == DialogResult.OK)
			{
				GridEXPrintDocument1.HeaderDistance = checked(PageSetupDialog1.PageSettings.Margins.Top - 5);
				GridEXPrintDocument1.PageHeaderCenter = txtGridTitle.Text;
				if (Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("PrinterFriendlyGrid").ToUpper(), "TRUE", TextCompare: false) == 0)
				{
					GridEXPrintDocument1.PrintCellBackground = false;
				}
				GridEXPrintDocument1.PrintCollapsedRows = false;
				GridEXPrintDocument1.GridEX.RowHeaders = InheritableBoolean.False;
				PrintDialog1.PrinterSettings.MinimumPage = 0;
				PrintDialog1.PrinterSettings.MaximumPage = 9999;
				if (PrintDialog1.ShowDialog() == DialogResult.OK && !Information.IsNothing(PrintPreviewDialog1.Document))
				{
					PrintPreviewDialog1.ShowDialog();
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

	private void btnDecreaseFont_Click(object sender, EventArgs e)
	{
		frmFormatGridControl frmFormatGridControl2 = new frmFormatGridControl(_MyGrid, _MyGrid.Parent.Name);
		frmFormatGridControl2.ShowDialog();
	}

	private void btnIncreaseFont_Click(object sender, EventArgs e)
	{
		if (!(_MyGrid.Font.Size > 12f))
		{
			Font font = new Font(_MyGrid.Font.FontFamily, _MyGrid.Font.Size + 1f, _MyGrid.Font.Style);
			_MyGrid.Font = font;
		}
	}

	private void btnBold_Click(object sender, EventArgs e)
	{
		Font font = ((!_MyGrid.Font.Bold) ? new Font(_MyGrid.Font.FontFamily, _MyGrid.Font.Size, FontStyle.Bold) : new Font(_MyGrid.Font.FontFamily, _MyGrid.Font.Size, FontStyle.Regular));
		_MyGrid.Font = font;
		font = null;
	}

	public void btnAdjust_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				if (_MyGrid.RootTable == null || _MyGrid.RootTable.Columns.Count == 0)
				{
					return;
				}
				ModUtlGlobalFunctions.ShowProgressBar("Resizing Columns...", ParentForm);
				Application.DoEvents();
				int num = _MyGrid.RootTable.Columns.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					if (_MyGrid.RootTable.Columns[num2].ColumnType != ColumnType.BoundImage)
					{
						_MyGrid.RootTable.Columns[num2].AutoSize();
					}
					num2++;
				}
				ModUtlGlobalFunctions.EndProgressBar(ParentForm);
				Application.DoEvents();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw new Exception(ex2.Message);
			}
		}
	}

	private void chkCollapsExpand_CheckedChanged(object sender, EventArgs e)
	{
		if (((_MyGrid != null && _MyGrid.RootTable != null) ? true : false) && _MyGrid.RootTable.Groups.Count > 0)
		{
			if (!chkCollapsExpand.Checked)
			{
				_MyGrid.CollapseGroups();
			}
			else
			{
				_MyGrid.ExpandGroups();
			}
		}
	}

	private void chkHideZero_CheckedChanged(object sender, EventArgs e)
	{
		if (_MyGrid.RowCount <= 0)
		{
			return;
		}
		string[] array = default(string[]);
		if (Strings.Len(ModUtlVariables.gstrSelectedAttribute) > 0)
		{
			array = ModUtlVariables.gstrSelectedAttribute.Split(',');
		}
		int num;
		if (array == null)
		{
			num = 0;
		}
		else
		{
			array = ModUtlVariables.gstrSelectedAttribute.Split(',');
			num = array.Length;
		}
		checked
		{
			if (chkHideZero.Checked)
			{
				string text = "";
				int num2 = _MyGrid.RootTable.Columns.Count - (3 + num);
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 <= num5)
					{
						if (!((Operators.CompareString(_MyGrid.RootTable.Columns[num3].Type.ToString(), "System.String", TextCompare: false) == 0) | (Operators.CompareString(_MyGrid.RootTable.Columns[num3].Type.ToString(), "System.DateTime", TextCompare: false) == 0)) && Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(_MyGrid.GetTotalRow().Cells[num3].Value, 0, TextCompare: false), _MyGrid.RootTable.Columns[num3].Visible)))
						{
							_MyGrid.RootTable.Columns[num3].Visible = false;
							_MyGrid.RootTable.Columns[num3].Tag = "H";
						}
						num3++;
						continue;
					}
					break;
				}
				return;
			}
			int num6 = _MyGrid.RootTable.Columns.Count - (3 + num);
			int num7 = 0;
			while (true)
			{
				int num8 = num7;
				int num5 = num6;
				if (num8 <= num5)
				{
					if (!((Operators.CompareString(_MyGrid.RootTable.Columns[num7].Type.ToString(), "System.String", TextCompare: false) == 0) | (Operators.CompareString(_MyGrid.RootTable.Columns[num7].Type.ToString(), "System.DateTime", TextCompare: false) == 0)) && Operators.ConditionalCompareObjectEqual(_MyGrid.RootTable.Columns[num7].Tag, "H", TextCompare: false))
					{
						_MyGrid.RootTable.Columns[num7].Visible = true;
					}
					num7++;
					continue;
				}
				break;
			}
		}
	}

	private void btnEmail_Click(object sender, EventArgs e)
	{
		frmProgressBar_Dynamic frmProgressBar_Dynamic2 = default(frmProgressBar_Dynamic);
		try
		{
			frmProgressBar_Dynamic2 = (frmProgressBar_Dynamic)global::Utility.Utility.ShowProgressBar_Dynamic(ParentForm.Name, 100, "Preparing records");
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 10;
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 20;
			if (_MyGrid.RowCount <= 0)
			{
				frmProgressBar_Dynamic2.Dispose();
				Interaction.MsgBox("No data to export", MsgBoxStyle.Critical);
				return;
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 30;
			string empty = string.Empty;
			object systemConfigurationValue = global::Utility.Utility.GetSystemConfigurationValue("ReportExportPathforEmail");
			empty = ((!Operators.ConditionalCompareObjectEqual(systemConfigurationValue, "", TextCompare: false)) ? Conversions.ToString(Operators.AddObject(Operators.AddObject("", systemConfigurationValue), "Report.xls")) : "C:\\Report.xls");
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 40;
			object objectValue = RuntimeHelpers.GetObjectValue(ExcelExport(_MyGrid, 0));
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 50;
			if (!Information.IsNothing(RuntimeHelpers.GetObjectValue(objectValue)))
			{
				try
				{
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 70;
					if (File.Exists(empty))
					{
						File.Delete(empty);
					}
					object instance = NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Workbooks", new object[0], null, null, null), null, "Item", new object[1] { 1 }, null, null, null);
					object[] array = new object[2] { true, empty };
					bool[] array2 = new bool[2] { false, true };
					NewLateBinding.LateCall(instance, null, "Close", array, null, null, array2, IgnoreReturn: true);
					if (array2[1])
					{
						empty = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(string));
					}
					NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
					Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(objectValue));
					objectValue = null;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.PB.Value = 100;
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					Application.DoEvents();
					frmProgressBar_Dynamic2.Dispose();
					MyProject.Forms.frmSendEmail.ShowDialog();
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ex2 = null;
					ProjectData.ClearProjectError();
				}
			}
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			Application.DoEvents();
			frmProgressBar_Dynamic2.PB.Value = 100;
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
			frmProgressBar_Dynamic2.Dispose();
		}
	}

	private string GetTemplateControl()
	{
		string result = default(string);
		foreach (Control control3 in ParentControl.Controls)
		{
			if (!(control3 is uiCtrlReportTemplate))
			{
				continue;
			}
			foreach (Control control4 in control3.Controls)
			{
				if (control4 is ComboBox)
				{
					result = Conversions.ToString(((ComboBox)control4).SelectedValue);
					return result;
				}
			}
		}
		return result;
	}

	private void GetParent(Control c)
	{
		try
		{
			if (c is Form)
			{
				ParentControl = c;
			}
			else
			{
				GetParent(c.Parent);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void GridGetParent(Control c)
	{
		try
		{
			if (!(c is Form))
			{
				GridParentControl = c;
			}
			else
			{
				GetParent(c.Parent);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void btnSaveLayout_Click(object sender, EventArgs e)
	{
		GetParent(Parent);
		frmGridTemplateSettings frmGridTemplateSettings2 = new frmGridTemplateSettings(_MyGrid, ParentControl.Name.ToString());
		frmGridTemplateSettings2.ShowDialog();
	}

	private void btnGridReSize_Click(object sender, EventArgs e)
	{
		try
		{
			if (btnGridReSize.FlatStyle == FlatStyle.Standard)
			{
				gridHight = MyGrid.Height;
				gridWidth = MyGrid.Width;
				gridXPosition = MyGrid.Location.X;
				gridYPosition = MyGrid.Location.Y;
				controlHight = Height;
				controlWidht = Width;
				controlXPosition = Location.X;
				controlYPosition = Location.Y;
				parentControlOfGRID = Parent;
				btnGridReSize.FlatStyle = FlatStyle.Flat;
				GetFormasParent(Parent);
				isForm = false;
				AllparentControl = MyGrid.Parent;
				GetProductControl(MyGrid.Parent);
				BringToFront();
				Point location;
				if (Operators.CompareString(MyGrid.Parent.Name, "frmSTRProcess", TextCompare: false) != 0)
				{
					Width = 550;
					location = new Point(400, 24);
					Location = location;
					uiCtrlProductCode obj = ctlPrd;
					location = new Point(250, 26);
					obj.Location = location;
					ctlPrd.BringToFront();
					ctlPrd.Width = 140;
				}
				GridEX myGrid = MyGrid;
				location = new Point(10, 50);
				myGrid.Location = location;
				int num = MyGrid.Parent.Width;
				int num2 = MyGrid.Parent.Height;
				GridEX myGrid2 = MyGrid;
				Size size = checked(new Size(num - 30, num2 - 150));
				myGrid2.Size = size;
				MyGrid.AutoSizeColumns();
				MyGrid.BringToFront();
				btnGridReSize.ImageIndex = 6;
				btnGridReSize.ImageList = ImageList1;
			}
			else
			{
				MyGrid.Height = gridHight;
				MyGrid.Width = gridWidth;
				GridEX myGrid3 = MyGrid;
				Point location = new Point(gridXPosition, gridYPosition);
				myGrid3.Location = location;
				MyGrid.Parent = parentControlOfGRID;
				MyGrid.SendToBack();
				Height = controlHight;
				Width = controlWidht;
				location = new Point(controlXPosition, controlYPosition);
				Location = location;
				Parent = parentControlOfGRID;
				SendToBack();
				ctlPrd.Height = prdControlHight;
				ctlPrd.Width = prdControlWidht;
				uiCtrlProductCode obj2 = ctlPrd;
				location = new Point(prdControlXPosition, prdControlYPosition);
				obj2.Location = location;
				ctlPrd.Parent = parentControlPrd;
				ctlPrd.BringToFront();
				btnGridReSize.ImageIndex = 5;
				btnGridReSize.ImageList = ImageList1;
				btnGridReSize.FlatStyle = FlatStyle.Standard;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void GetFormasParent(Control crtl)
	{
		try
		{
			while (!isForm)
			{
				if (!(crtl.Parent is Form))
				{
					GetFormasParent(crtl.Parent);
					continue;
				}
				Parent = crtl.Parent;
				MyGrid.Parent = crtl.Parent;
				isForm = true;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void GetProductControl(Control crtl)
	{
		try
		{
			foreach (Control control in crtl.Controls)
			{
				if ((control.HasChildren && !(control is uiCtrlReportCriteria)) ? true : false)
				{
					if (control is uiCtrlProductCode)
					{
						ctlPrd = (uiCtrlProductCode)control;
						prdControlHight = ctlPrd.Height;
						prdControlWidht = ctlPrd.Width;
						prdControlXPosition = ctlPrd.Location.X;
						prdControlYPosition = ctlPrd.Location.Y;
						parentControlPrd = new Control();
						parentControlPrd = control.Parent;
						ctlPrd.Parent = AllparentControl;
						break;
					}
					GetProductControl(control);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	/// <summary>
	///  CR # 5816 Add Page Number in page footer
	///  </summary>
	/// <param name="sender"></param>
	/// <param name="e"></param>
	/// <remarks></remarks>
	private void PrintPage(object sender, PrintPageEventArgs e)
	{
		GridEXPrintDocument1.PageFooterCenter = "Page " + Conversions.ToString(GridEXPrintDocument1.Page) + " of " + Conversions.ToString(GridEXPrintDocument1.TotalPages);
	}
}
