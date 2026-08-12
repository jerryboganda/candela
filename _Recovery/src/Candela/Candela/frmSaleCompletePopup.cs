using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DAL;
using FPAX_TAN2000;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmSaleCompletePopup : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnNewSale")]
	private Button _btnNewSale;

	[AccessedThroughProperty("BtnPrintReceipt")]
	private Button _BtnPrintReceipt;

	[AccessedThroughProperty("BtnGiftReceipt")]
	private Button _BtnGiftReceipt;

	[AccessedThroughProperty("PrintTextControl")]
	private PrintDocument _PrintTextControl;

	[AccessedThroughProperty("LblChange")]
	private Label _LblChange;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	private string strInvoice;

	private int PrintSaleId;

	private string FP_Port;

	private double _TotalAmount;

	private double _PaidAmount;

	private int _SaleID;

	private double _CashPaid;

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

	internal virtual Button btnNewSale
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnNewSale;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button3_Click;
			if (_btnNewSale != null)
			{
				_btnNewSale.Click -= value2;
			}
			_btnNewSale = value;
			if (_btnNewSale != null)
			{
				_btnNewSale.Click += value2;
			}
		}
	}

	internal virtual Button BtnPrintReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnPrintReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = BtnPrintReceipt_Click;
			if (_BtnPrintReceipt != null)
			{
				_BtnPrintReceipt.Click -= value2;
			}
			_BtnPrintReceipt = value;
			if (_BtnPrintReceipt != null)
			{
				_BtnPrintReceipt.Click += value2;
			}
		}
	}

	internal virtual Button BtnGiftReceipt
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnGiftReceipt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BtnGiftReceipt = value;
		}
	}

	internal virtual PrintDocument PrintTextControl
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintTextControl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintTextControl = value;
		}
	}

	internal virtual Label LblChange
	{
		[DebuggerNonUserCode]
		get
		{
			return _LblChange;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LblChange = value;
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

	public double TotalAmount
	{
		get
		{
			return _TotalAmount;
		}
		set
		{
			_TotalAmount = value;
		}
	}

	public double PaidAmount
	{
		get
		{
			return _PaidAmount;
		}
		set
		{
			_PaidAmount = value;
		}
	}

	public int SaleID
	{
		get
		{
			return _SaleID;
		}
		set
		{
			_SaleID = value;
		}
	}

	public double CashPaid
	{
		get
		{
			return _CashPaid;
		}
		set
		{
			_CashPaid = value;
		}
	}

	public frmSaleCompletePopup()
	{
		base.KeyDown += frmSaleCompletePopup_KeyDown;
		base.Load += frmSaleCompletePopup_Load;
		__ENCAddToList(this);
		PrintSaleId = 0;
		FP_Port = string.Empty;
		_TotalAmount = 0.0;
		_PaidAmount = 0.0;
		_SaleID = 0;
		_CashPaid = 0.0;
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
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.Label7 = new System.Windows.Forms.Label();
		this.LblChange = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.btnNewSale = new System.Windows.Forms.Button();
		this.BtnPrintReceipt = new System.Windows.Forms.Button();
		this.BtnGiftReceipt = new System.Windows.Forms.Button();
		this.PrintTextControl = new System.Drawing.Printing.PrintDocument();
		this.Panel1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(11, 8);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(57, 20);
		label2.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Label1";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(11, 41);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(57, 20);
		label4.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Label2";
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.Controls.Add(this.Label7);
		this.Panel1.Controls.Add(this.LblChange);
		this.Panel1.Controls.Add(this.Label4);
		this.Panel1.Controls.Add(this.Label3);
		this.Panel1.Controls.Add(this.Label1);
		this.Panel1.Controls.Add(this.Label2);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(155, 5);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(182, 105);
		panel2.Size = size;
		this.Panel1.TabIndex = 2;
		this.Label7.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label7.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label5 = this.Label7;
		location = new System.Drawing.Point(122, 79);
		label5.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label6 = this.Label7;
		size = new System.Drawing.Size(56, 15);
		label6.Size = size;
		this.Label7.TabIndex = 5;
		this.Label7.Text = "Change";
		this.LblChange.AutoSize = true;
		this.LblChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lblChange = this.LblChange;
		location = new System.Drawing.Point(11, 75);
		lblChange.Location = location;
		this.LblChange.Name = "LblChange";
		System.Windows.Forms.Label lblChange2 = this.LblChange;
		size = new System.Drawing.Size(57, 20);
		lblChange2.Size = size;
		this.LblChange.TabIndex = 4;
		this.LblChange.Text = "Label7";
		this.Label4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label4.AutoSize = true;
		this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label4.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(122, 46);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(36, 15);
		label8.Size = size;
		this.Label4.TabIndex = 3;
		this.Label4.Text = "Paid";
		this.Label3.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label3.ForeColor = System.Drawing.Color.Green;
		System.Windows.Forms.Label label9 = this.Label3;
		location = new System.Drawing.Point(122, 13);
		label9.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label10 = this.Label3;
		size = new System.Drawing.Size(39, 15);
		label10.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Total";
		this.GroupBox1.Controls.Add(this.Label5);
		this.GroupBox1.Controls.Add(this.Label6);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 125);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(452, 56);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 3;
		this.GroupBox1.TabStop = false;
		this.Label5.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label5.ForeColor = System.Drawing.Color.Gray;
		System.Windows.Forms.Label label11 = this.Label5;
		location = new System.Drawing.Point(274, 21);
		label11.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label12 = this.Label5;
		size = new System.Drawing.Size(76, 15);
		label12.Size = size;
		this.Label5.TabIndex = 5;
		this.Label5.Text = "Completed";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.Label6;
		location = new System.Drawing.Point(163, 16);
		label13.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label14 = this.Label6;
		size = new System.Drawing.Size(57, 20);
		label14.Size = size;
		this.Label6.TabIndex = 4;
		this.Label6.Text = "Label6";
		this.GroupBox2.Controls.Add(this.btnNewSale);
		this.GroupBox2.Controls.Add(this.BtnPrintReceipt);
		this.GroupBox2.Controls.Add(this.BtnGiftReceipt);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(3, 174);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(452, 91);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		this.btnNewSale.FlatAppearance.BorderColor = System.Drawing.Color.White;
		this.btnNewSale.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.btnNewSale.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnNewSale.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button button = this.btnNewSale;
		location = new System.Drawing.Point(333, 33);
		button.Location = location;
		this.btnNewSale.Name = "btnNewSale";
		System.Windows.Forms.Button button2 = this.btnNewSale;
		size = new System.Drawing.Size(112, 43);
		button2.Size = size;
		this.btnNewSale.TabIndex = 2;
		this.btnNewSale.Text = "New Sale";
		this.btnNewSale.UseVisualStyleBackColor = true;
		this.BtnPrintReceipt.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
		this.BtnPrintReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.BtnPrintReceipt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnPrintReceipt.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button btnPrintReceipt = this.BtnPrintReceipt;
		location = new System.Drawing.Point(214, 33);
		btnPrintReceipt.Location = location;
		this.BtnPrintReceipt.Name = "BtnPrintReceipt";
		System.Windows.Forms.Button btnPrintReceipt2 = this.BtnPrintReceipt;
		size = new System.Drawing.Size(112, 43);
		btnPrintReceipt2.Size = size;
		this.BtnPrintReceipt.TabIndex = 1;
		this.BtnPrintReceipt.Text = "Print Receipt";
		this.BtnPrintReceipt.UseVisualStyleBackColor = false;
		this.BtnGiftReceipt.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.BtnGiftReceipt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.BtnGiftReceipt.ForeColor = System.Drawing.Color.White;
		System.Windows.Forms.Button btnGiftReceipt = this.BtnGiftReceipt;
		location = new System.Drawing.Point(95, 33);
		btnGiftReceipt.Location = location;
		this.BtnGiftReceipt.Name = "BtnGiftReceipt";
		System.Windows.Forms.Button btnGiftReceipt2 = this.BtnGiftReceipt;
		size = new System.Drawing.Size(112, 43);
		btnGiftReceipt2.Size = size;
		this.BtnGiftReceipt.TabIndex = 0;
		this.BtnGiftReceipt.Text = "Gift Receipt";
		this.BtnGiftReceipt.UseVisualStyleBackColor = true;
		this.BtnGiftReceipt.Visible = false;
		this.PrintTextControl.DocumentName = "Invoice Text Print";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(460, 265);
		this.ClientSize = size;
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.Panel1);
		this.ForeColor = System.Drawing.SystemColors.ControlText;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmSaleCompletePopup";
		this.ShowInTaskbar = false;
		this.Text = "Payment Details";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	private void frmSaleCompletePopup_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.KeyCode == Keys.Escape)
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

	private void frmSaleCompletePopup_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			Graphics graphics = CreateGraphics();
			double num = (double)Width / 2.0 - (double)(graphics.MeasureString(Text.Trim(), Font).Width / 2f);
			double num2 = graphics.MeasureString(" ", Font).Width;
			string text = " ";
			for (double num3 = 0.0; num3 + num2 < num; num3 += num2)
			{
				text += " ";
			}
			LblChange.Text = Strings.Format(PaidAmount - TotalAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			Label1.Text = Strings.Format(TotalAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			Label2.Text = Strings.Format(PaidAmount, Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound))));
			Label6.Text = Conversions.ToString(SaleID);
			btnNewSale.BackColor = Color.FromArgb(26, 188, 156);
			BtnGiftReceipt.BackColor = Color.FromArgb(52, 152, 219);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void Button3_Click(object sender, EventArgs e)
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

	private void BW_Crpt2005_DoWork(object sender, DoWorkEventArgs e)
	{
		ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
		reportViewerFor.PointsLedger = 0m;
		reportViewerFor.InvoiceId = PrintSaleId;
		reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
		reportViewerFor.HideDetail = false;
		reportViewerFor.Mode = 0;
		reportViewerFor.Copies = 1;
		reportViewerFor.Print = true;
		reportViewerFor.Show();
		reportViewerFor.InvoiceType = "";
		reportViewerFor.HideDetail = false;
		reportViewerFor.Dispose();
		PrintSaleId = 0;
	}

	private void TextPrint(object sender, PrintPageEventArgs e)
	{
		e.Graphics.DrawString(strInvoice.ToString(), new Font(new FontFamily("Lucida Console"), 8f, FontStyle.Regular), Brushes.Black, 0f, 0f);
		e.HasMorePages = false;
	}

	public void PrintFiscalInvoice(int Sale_id)
	{
		try
		{
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(FP_Port, string.Empty, TextCompare: false) == 0)
			{
				MessageBox.Show("Please select a valid port for printer");
				return;
			}
			DataTable dataTable = new DataTable("Sales");
			string empty = string.Empty;
			string empty2 = string.Empty;
			string SubTotal = "";
			Guid clsid = new Guid("19114B12-FBF4-42A4-A0A2-8318880416E5");
			FPAX_TAN200 fPAX_TAN = (FPAX_TAN200)Activator.CreateInstance(Marshal.GetTypeFromCLSID(clsid));
			dataTable = new SaleAndReturnDAL().GetSales(Sale_id, ModUtlVariables.gObjUserInfo.ShopInfo.ShopID);
			if (dataTable.Rows.Count > 0)
			{
				int num = 0;
				num = 2000;
				string fP_Port = FP_Port;
				string value = fP_Port.TrimStart('C', 'O', 'M');
				string value2 = "115200";
				int num2 = fPAX_TAN.INIT_MY_FP(Convert.ToInt32(value), Convert.ToInt32(value2), SET_DTR_TO: false, SET_RTS_TO: false, num);
				if (num2 != 0)
				{
					MessageBox.Show("INIT_MY_FP Failed with error code: " + num2);
					return;
				}
				num2 = fPAX_TAN.CONNECT_TO_PRINTER();
				if (num2 != 0)
				{
					MessageBox.Show("CONNECT_TO_PRINTER Failed with error code: " + num2);
					return;
				}
				string PrinterName = "";
				string FwRev_FwDate = "";
				string Chk = "";
				string ConfigSwitches = "";
				string Serial = "";
				num2 = fPAX_TAN.CMD_90_0_0(ref PrinterName, ref FwRev_FwDate, ref Chk, ref ConfigSwitches, ref Serial);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_90_0_0 Failed with error code: " + num2);
					return;
				}
				string RecCnt = "";
				string GlobRecCnt = "";
				num2 = fPAX_TAN.CMD_48_0_0("1", "0000", "1", ref RecCnt, ref GlobRecCnt);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_48_0_0 Failed with error code: " + num2);
				}
				num2 = fPAX_TAN.CMD_54_0_0("Invoice #" + dataTable.Rows[0]["Sale_id"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("Customer:" + dataTable.Rows[0]["member_name"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("Sale Person:" + dataTable.Rows[0]["SalePerson"].ToString());
				num2 = fPAX_TAN.CMD_54_0_0("...............................");
				if (num2 != 0)
				{
					MessageBox.Show("CMD_54_0_0 Failed with error code: " + num2);
				}
				int num3 = 1;
				decimal num4 = 0m;
				decimal num5 = 0m;
				foreach (DataRow row in dataTable.Rows)
				{
					string empty3 = string.Empty;
					empty3 = Conversions.ToString(row["item_name"]);
					if (empty3.Length > 13)
					{
						empty3 = empty3.Substring(0, 14);
					}
					Type typeFromHandle = typeof(Math);
					object[] array = new object[2];
					object[] array2 = array;
					DataRow dataRow2 = row;
					DataRow dataRow3 = dataRow2;
					string columnName = "Taged_price";
					array2[0] = RuntimeHelpers.GetObjectValue(dataRow3[columnName]);
					array[1] = 0;
					object[] array3 = array;
					object[] arguments = array3;
					bool[] array4 = new bool[2] { true, false };
					object obj = NewLateBinding.LateGet(null, typeFromHandle, "Round", arguments, null, null, array4);
					if (array4[0])
					{
						dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array3[0]);
					}
					string text = obj.ToString();
					Type typeFromHandle2 = typeof(Math);
					array3 = new object[2];
					object[] array5 = array3;
					dataRow2 = row;
					DataRow dataRow4 = dataRow2;
					columnName = "qty";
					array5[0] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
					array3[1] = 0;
					array = array3;
					object[] arguments2 = array;
					array4 = new bool[2] { true, false };
					object obj2 = NewLateBinding.LateGet(null, typeFromHandle2, "Round", arguments2, null, null, array4);
					if (array4[0])
					{
						dataRow2[columnName] = RuntimeHelpers.GetObjectValue(array[0]);
					}
					string text2 = obj2.ToString();
					num2 = ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row["Vat_type"].ToString(), "Percentage", TextCompare: false) == 0) ? ((Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["vatfactor"])) == 18.0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "A", text.ToString(), text2.ToString(), " ") : ((Convert.ToDouble(RuntimeHelpers.GetObjectValue(row["vatfactor"])) != 10.0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "C", text.ToString(), text2.ToString(), " ") : fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " "))) : ((Convert.ToInt32(RuntimeHelpers.GetObjectValue(row["Product_discount_amount"])) <= 0) ? fPAX_TAN.CMD_49_0_10(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " ") : fPAX_TAN.CMD_49_0_1(Conversions.ToString(row["Product_code"]), empty3, "B", text.ToString(), text2.ToString(), " ", NewLateBinding.LateGet(null, typeof(Math), "Round", new object[2]
					{
						Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Product_discount_amount"], row["qty"]),
						0
					}, null, null, null).ToString())));
					num4 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(num4, Microsoft.VisualBasic.CompilerServices.Operators.MultiplyObject(row["Taged_Price"], row["qty"])));
					if (num2 != 0)
					{
						MessageBox.Show("CMD_49_0_1 Failed with error code: " + num2);
					}
				}
				num5 = Conversions.ToDecimal(Microsoft.VisualBasic.CompilerServices.Operators.SubtractObject(Microsoft.VisualBasic.CompilerServices.Operators.AddObject(dataTable.Rows[0]["Mark_discount"], dataTable.Rows[0]["mem_discount_amount"]), dataTable.Rows[0]["adjustment_amount"]));
				empty = Math.Round(num4, 0).ToString();
				empty2 = Math.Round(num5, 0).ToString();
				string[] array6 = new string[7];
				num2 = fPAX_TAN.CMD_51_0_2("1", "1", "-" + empty2.ToString(), ref SubTotal, ref array6[0], ref array6[1], ref array6[2], ref array6[3], ref array6[4], ref array6[5]);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_51_0_2 Failed with error code: " + num2);
				}
				int num6 = Convert.ToInt32(SubTotal);
				string PaidCode = "P";
				string Amount_Out = string.Empty;
				string paidMode = string.Empty;
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Cash Sales".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "P";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Credit Sales".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "N";
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[0]["MOP"].ToString().ToUpper(), "Credit Card".ToUpper(), TextCompare: false) == 0)
				{
					paidMode = "D";
				}
				num2 = fPAX_TAN.CMD_53_0_0(paidMode, Math.Round((double)num6 / 100.0, 0).ToString(), ref PaidCode, ref Amount_Out);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_53_0_0 Failed with error code: " + num2);
				}
				string RecCnt2 = "";
				string GlobRecCnt2 = "";
				num2 = fPAX_TAN.CMD_56_0_0(ref RecCnt2, ref GlobRecCnt2);
				if (num2 != 0)
				{
					MessageBox.Show("CMD_56_0_0 Failed with error code: " + num2);
				}
				num2 = fPAX_TAN.CLOSE_CONNECTION();
				if (num2 != 0)
				{
					MessageBox.Show("CLOSE_CONNECTION Failed with error code: " + num2);
				}
				else
				{
					MessageBox.Show("Invoice has been printed successfuly.");
				}
			}
			else
			{
				MessageBox.Show("Invalid invoice number");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void PrintInvoice(int SalesId)
	{
		try
		{
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-08 Small (3 Inch) text Receipt", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "XR-01 Text Receipt for South Africa", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName.ToUpper(), "XR-02 Fiscal Print".ToUpper(), TextCompare: false) == 0))
			{
				try
				{
					string empty = string.Empty;
					SaleAndReturnDAL saleAndReturnDAL = new SaleAndReturnDAL();
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName, "SR-08 Small (3 Inch) text Receipt", TextCompare: false) == 0)
					{
						strInvoice = saleAndReturnDAL.GetOposInvoice(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, 0);
					}
					else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoiceName.ToUpper(), "XR-02 Fiscal Print".ToUpper(), TextCompare: false) == 0)
					{
						PrintFiscalInvoice(SalesId);
					}
					else
					{
						strInvoice = saleAndReturnDAL.GetOposInvoiceforAfrica(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, Conversions.ToString(CashPaid), 0);
					}
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(ModUtlVariables.InvoicePrinter.ToString(), string.Empty, TextCompare: false) != 0)
					{
						PrintTextControl.PrinterSettings.PrinterName = ModUtlVariables.InvoicePrinter;
					}
					PrintTextControl.PrintPage += TextPrint;
					PrintTextControl.Print();
					strInvoice = string.Empty;
					Cursor = Cursors.Default;
					return;
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Exception ex2 = ex;
					ModUtlGlobalFunctions.ShowErrorMessage("An error occured while printing\n" + ex2.Message);
					ProjectData.ClearProjectError();
					return;
				}
			}
			string left = "";
			InvoicePageSettingsDal invoicePageSettingsDal = new InvoicePageSettingsDal();
			DataTable dataTable = invoicePageSettingsDal.GetAll(Environment.MachineName.ToString()).Copy();
			if (dataTable.Rows.Count > 0)
			{
				left = dataTable.Rows[0]["InvoiceType"].ToString();
			}
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnableSQLServer2005Reporting"), "True", TextCompare: false) == 0)
			{
				bool flag = false;
				if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))))
				{
					flag = true;
				}
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "SR-02 SS Receipt", TextCompare: false) == 0)
				{
					new SaleAndReturnDAL().GenerateSSInvoice(ModUtlVariables.gObjUserInfo.ShopInfo.ShopID, SalesId, blnCanPrint: true, blnCanExport: true, 0);
					rptViewer rptViewer2 = new rptViewer();
					rptViewer2.Text = Text;
					rptViewer2.Show();
				}
				else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "SR-02 SS Receipt", TextCompare: false) != 0)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "XR-03 Tax Receipt for Malaysia", TextCompare: false) == 0)
					{
					}
					if (!flag)
					{
						PrintSaleId = SalesId;
						BW_Crpt2005_DoWork(this, null);
					}
					else
					{
						decimal pointsLedger = 0m;
						ReportViewerFor2005 reportViewerFor = new ReportViewerFor2005();
						reportViewerFor.InvoiceId = SalesId;
						reportViewerFor.ShopId = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
						reportViewerFor.HideDetail = false;
						reportViewerFor.PointsLedger = pointsLedger;
						reportViewerFor.Mode = 0;
						reportViewerFor.ShowDialog();
						reportViewerFor.InvoiceType = "";
						reportViewerFor.HideDetail = false;
						reportViewerFor.Dispose();
					}
				}
			}
			else if (Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice")) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"), "", TextCompare: false) == 0), 0, global::Utility.Utility.GetSystemConfigurationValue("EnablePrintPreviewInvoice"))))
			{
				SaleAndReturn saleAndReturn = new SaleAndReturn();
				saleAndReturn.Shop.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
				saleAndReturn.SaleID = SalesId;
				saleAndReturn.NoOfCopies = 1;
				SaleAndReturnDAL.proPrintInvoiceNew(saleAndReturn, blnCanPrint: true, blnCanExport: true);
				rptViewer rptViewer3 = new rptViewer();
				rptViewer3.Text = Text;
				rptViewer3.ShowDialog();
			}
			try
			{
				Application.DoEvents();
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
			ex6 = null;
			ProjectData.ClearProjectError();
		}
	}

	private void BtnPrintReceipt_Click(object sender, EventArgs e)
	{
		PrintInvoice(SaleID);
		Close();
	}
}
