using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Candela.My.Resources;
using DAL;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Model;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmNestedBarcodeLoader : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductCode,
		Barcode,
		Quantity,
		Price,
		Description,
		AlternateBarcodeID
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBoxMain")]
	private GroupBox _GroupBoxMain;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSaveProducts")]
	private Button _btnSaveProducts;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("dtpStartDateAlternateBarcode")]
	private DateTimePicker _dtpStartDateAlternateBarcode;

	[AccessedThroughProperty("btnFileLoadUpdate")]
	private Button _btnFileLoadUpdate;

	[AccessedThroughProperty("btnHelpUpdate")]
	private Button _btnHelpUpdate;

	[AccessedThroughProperty("btnUpdateProduct")]
	private Button _btnUpdateProduct;

	private NameValueCollection mobjControlList;

	private bool blnWithSizeColor;

	private frmProgressBar_Dynamic frmProgBar;

	private List<AlternateBarcode> lstObjAlternateBarcode;

	private string strAlternateBarcodeIds;

	private string strDeletedAlternateBarcodeIds;

	private int mPKId;

	private string Mode;

	internal virtual GroupBox GroupBoxMain
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBoxMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBoxMain = value;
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

	internal virtual Button btnSaveProducts
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnSaveProducts;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnSaveProducts_Click;
			if (_btnSaveProducts != null)
			{
				_btnSaveProducts.Click -= value2;
			}
			_btnSaveProducts = value;
			if (_btnSaveProducts != null)
			{
				_btnSaveProducts.Click += value2;
			}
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

	internal virtual Button btnLoadFile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnLoadFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnLoadFile_Click;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click -= value2;
			}
			_btnLoadFile = value;
			if (_btnLoadFile != null)
			{
				_btnLoadFile.Click += value2;
			}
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

	internal virtual Button btnHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelp_Click;
			if (_btnHelp != null)
			{
				_btnHelp.Click -= value2;
			}
			_btnHelp = value;
			if (_btnHelp != null)
			{
				_btnHelp.Click += value2;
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

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual DateTimePicker dtpStartDateAlternateBarcode
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtpStartDateAlternateBarcode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtpStartDateAlternateBarcode = value;
		}
	}

	internal virtual Button btnFileLoadUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnFileLoadUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnFileLoadUpdate_Click;
			if (_btnFileLoadUpdate != null)
			{
				_btnFileLoadUpdate.Click -= value2;
			}
			_btnFileLoadUpdate = value;
			if (_btnFileLoadUpdate != null)
			{
				_btnFileLoadUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnHelpUpdate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnHelpUpdate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnHelpUpdate_Click;
			if (_btnHelpUpdate != null)
			{
				_btnHelpUpdate.Click -= value2;
			}
			_btnHelpUpdate = value;
			if (_btnHelpUpdate != null)
			{
				_btnHelpUpdate.Click += value2;
			}
		}
	}

	internal virtual Button btnUpdateProduct
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUpdateProduct;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUpdateProduct_Click;
			if (_btnUpdateProduct != null)
			{
				_btnUpdateProduct.Click -= value2;
			}
			_btnUpdateProduct = value;
			if (_btnUpdateProduct != null)
			{
				_btnUpdateProduct.Click += value2;
			}
		}
	}

	public frmNestedBarcodeLoader()
	{
		base.FormClosed += frmNestedBarcodeLoader_FormClosed;
		base.Load += frmNestedBarcodeLoader_Load;
		base.KeyDown += frmNestedBarcodeLoader_KeyDown;
		__ENCAddToList(this);
		blnWithSizeColor = false;
		strAlternateBarcodeIds = "";
		strDeletedAlternateBarcodeIds = "";
		Mode = "New";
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
		this.GroupBoxMain = new System.Windows.Forms.GroupBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Label2 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnHelpUpdate = new System.Windows.Forms.Button();
		this.btnFileLoadUpdate = new System.Windows.Forms.Button();
		this.dtpStartDateAlternateBarcode = new System.Windows.Forms.DateTimePicker();
		this.Label9 = new System.Windows.Forms.Label();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.btnUpdateProduct = new System.Windows.Forms.Button();
		this.btnExit = new System.Windows.Forms.Button();
		this.btnSaveProducts = new System.Windows.Forms.Button();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.GroupBoxMain.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.GroupBox1.SuspendLayout();
		this.Panel3.SuspendLayout();
		this.SuspendLayout();
		this.GroupBoxMain.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBoxMain.Controls.Add(this.GroupBox2);
		this.GroupBoxMain.Controls.Add(this.Label2);
		this.GroupBoxMain.Controls.Add(this.GroupBox1);
		System.Windows.Forms.GroupBox groupBoxMain = this.GroupBoxMain;
		System.Drawing.Point location = new System.Drawing.Point(0, 1);
		groupBoxMain.Location = location;
		this.GroupBoxMain.Name = "GroupBoxMain";
		System.Windows.Forms.GroupBox groupBoxMain2 = this.GroupBoxMain;
		System.Drawing.Size size = new System.Drawing.Size(1029, 535);
		groupBoxMain2.Size = size;
		this.GroupBoxMain.TabIndex = 0;
		this.GroupBoxMain.TabStop = false;
		this.GroupBox2.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(6, 101);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(1017, 429);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 4;
		this.GroupBox2.TabStop = false;
		this.grdAllRecords.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(6, 40);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(1006, 383);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 2;
		this.Label2.AccessibleDescription = "Title";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(6, 8);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(231, 24);
		label2.Size = size;
		this.Label2.TabIndex = 18;
		this.Label2.Tag = "";
		this.Label2.Text = "Nested Barcode Loader";
		this.GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.GroupBox1.Controls.Add(this.btnHelpUpdate);
		this.GroupBox1.Controls.Add(this.btnFileLoadUpdate);
		this.GroupBox1.Controls.Add(this.dtpStartDateAlternateBarcode);
		this.GroupBox1.Controls.Add(this.Label9);
		this.GroupBox1.Controls.Add(this.btnHelp);
		this.GroupBox1.Controls.Add(this.btnLoadFile);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(6, 35);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(1017, 60);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 0;
		this.GroupBox1.TabStop = false;
		this.btnHelpUpdate.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelpUpdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button = this.btnHelpUpdate;
		location = new System.Drawing.Point(743, 19);
		button.Location = location;
		this.btnHelpUpdate.Name = "btnHelpUpdate";
		System.Windows.Forms.Button button2 = this.btnHelpUpdate;
		size = new System.Drawing.Size(27, 23);
		button2.Size = size;
		this.btnHelpUpdate.TabIndex = 8;
		this.btnHelpUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnFileLoadUpdate;
		location = new System.Drawing.Point(584, 19);
		button3.Location = location;
		this.btnFileLoadUpdate.Name = "btnFileLoadUpdate";
		System.Windows.Forms.Button button4 = this.btnFileLoadUpdate;
		size = new System.Drawing.Size(141, 23);
		button4.Size = size;
		this.btnFileLoadUpdate.TabIndex = 7;
		this.btnFileLoadUpdate.Text = "Load File for Update Price";
		this.btnFileLoadUpdate.UseVisualStyleBackColor = true;
		this.dtpStartDateAlternateBarcode.Format = System.Windows.Forms.DateTimePickerFormat.Short;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtpStartDateAlternateBarcode;
		location = new System.Drawing.Point(255, 22);
		dateTimePicker.Location = location;
		this.dtpStartDateAlternateBarcode.Name = "dtpStartDateAlternateBarcode";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtpStartDateAlternateBarcode;
		size = new System.Drawing.Size(122, 20);
		dateTimePicker2.Size = size;
		this.dtpStartDateAlternateBarcode.TabIndex = 6;
		System.Windows.Forms.Label label3 = this.Label9;
		location = new System.Drawing.Point(174, 24);
		label3.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label4 = this.Label9;
		size = new System.Drawing.Size(75, 18);
		label4.Size = size;
		this.Label9.TabIndex = 5;
		this.Label9.Text = "Start Date:";
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button5 = this.btnHelp;
		location = new System.Drawing.Point(116, 19);
		button5.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button6 = this.btnHelp;
		size = new System.Drawing.Size(27, 23);
		button6.Size = size;
		this.btnHelp.TabIndex = 4;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnLoadFile;
		location = new System.Drawing.Point(18, 19);
		button7.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button8 = this.btnLoadFile;
		size = new System.Drawing.Size(80, 23);
		button8.Size = size;
		this.btnLoadFile.TabIndex = 3;
		this.btnLoadFile.Text = "Load File....";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.btnUpdateProduct);
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnSaveProducts);
		this.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel3;
		location = new System.Drawing.Point(0, 539);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		size = new System.Drawing.Size(1030, 60);
		panel2.Size = size;
		this.Panel3.TabIndex = 20;
		System.Windows.Forms.Button button9 = this.btnUpdateProduct;
		location = new System.Drawing.Point(659, 8);
		button9.Location = location;
		this.btnUpdateProduct.Name = "btnUpdateProduct";
		System.Windows.Forms.Button button10 = this.btnUpdateProduct;
		size = new System.Drawing.Size(140, 40);
		button10.Size = size;
		this.btnUpdateProduct.TabIndex = 11;
		this.btnUpdateProduct.Text = "Update Price >>>";
		this.btnUpdateProduct.UseVisualStyleBackColor = true;
		this.btnExit.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button11 = this.btnExit;
		location = new System.Drawing.Point(953, 5);
		button11.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button12 = this.btnExit;
		size = new System.Drawing.Size(48, 47);
		button12.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSaveProducts.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button13 = this.btnSaveProducts;
		location = new System.Drawing.Point(805, 8);
		button13.Location = location;
		this.btnSaveProducts.Name = "btnSaveProducts";
		System.Windows.Forms.Button button14 = this.btnSaveProducts;
		size = new System.Drawing.Size(140, 40);
		button14.Size = size;
		this.btnSaveProducts.TabIndex = 3;
		this.btnSaveProducts.Text = "Save Product >>>";
		this.btnSaveProducts.UseVisualStyleBackColor = true;
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Title = "Select Barcodes File";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1030, 599);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.GroupBoxMain);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmNestedBarcodeLoader";
		this.Text = "Nested Barcode Loader";
		this.GroupBoxMain.ResumeLayout(false);
		this.GroupBoxMain.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.GroupBox1.ResumeLayout(false);
		this.Panel3.ResumeLayout(false);
		this.ResumeLayout(false);
	}

	public void GetTextFileData()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName);
			if (dataSet != null)
			{
				DataTable dataTable = dataSet.Tables["MyDataTable"];
				grdAllRecords.DataSource = dataSet.Tables["MyDataTable"];
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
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
			Cursor = Cursors.Arrow;
		}
	}

	public void proReadExcelFile()
	{
		OleDbConnection oleDbConnection = default(OleDbConnection);
		try
		{
			string empty = string.Empty;
			string empty2 = string.Empty;
			long num = 0L;
			num = 0L;
			Cursor = Cursors.WaitCursor;
			if (Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) != 0)
			{
				OpenFileDialog1.FileName = Strings.Mid(OpenFileDialog1.FileName, 1, checked(Strings.InStr(1, OpenFileDialog1.FileName, ".", CompareMethod.Text) - 1));
			}
			if (!((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Strings.Trim(OpenFileDialog1.FileName), "*", TextCompare: false) == 0)))
			{
				empty2 = OpenFileDialog1.FileName;
				empty = (File.Exists(empty2 + ".xlsx") ? ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 12.0 Xml;HDR=YES;IMEX=1;\"") : ((!((IntPtr.Size == 8) & File.Exists(empty2 + ".xls"))) ? ("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1;\"") : ("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + empty2 + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1;\"")));
				oleDbConnection = new OleDbConnection(empty);
				oleDbConnection.Open();
				DataTable oleDbSchemaTable = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[4] { null, null, null, "TABLE" });
				string text = oleDbSchemaTable.Rows[0]["TABLE_NAME"].ToString();
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter("SELECT DISTINCT *  FROM [" + text + "]", oleDbConnection);
				DataTable dataTable = new DataTable("Product");
				oleDbDataAdapter.Fill(dataTable);
				grdAllRecords.DataSource = dataTable;
				grdAllRecords.RetrieveStructure();
				ApplyGridSettings();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			grdAllRecords.ClearStructure();
			ModUtlGlobalFunctions.EndProgressBar();
			throw ex2;
		}
		finally
		{
			Cursor = Cursors.Default;
			oleDbConnection.Close();
		}
	}

	public bool funIsSpecialcharacter(string strProduct)
	{
		int num = Strings.Len(strProduct);
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 > num4)
			{
				break;
			}
			string left = Strings.Mid(strProduct, num2, 1);
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "!", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "@", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "#", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "$", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "+", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "-", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "%", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "^", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "&", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "*", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "(", TextCompare: false) == 0))
			{
				return true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ":", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ";", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "<", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ",", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ">", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "?", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "/", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "`", TextCompare: false) == 0))
			{
				return true;
			}
			if ((Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "{", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "}", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ")", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "_", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, ".", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "=", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "|", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "[", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "~", TextCompare: false) == 0) | (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(left, "]", TextCompare: false) == 0))
			{
				return true;
			}
			num2 = checked(num2 + 1);
		}
		bool result = default(bool);
		return result;
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.AllowEdit = InheritableBoolean.True;
			ModUtlGlobalFunctions.ApplyGridCaptions(Name, "grdAllRecords", grdAllRecords);
			if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode, "New", TextCompare: false) == 0)
			{
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[1].FormatString = "";
				grdAllRecords.RootTable.Columns[4].FormatString = "";
				grdAllRecords.RootTable.Columns[4].Width = 120;
				grdAllRecords.RootTable.Columns[2].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintQtyRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintQtyRound)));
				grdAllRecords.RootTable.Columns[3].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.EditMode = EditMode.EditOn;
				grdAllRecords.RootTable.Columns[2].Selectable = true;
				grdAllRecords.RootTable.Columns[2].MaxLength = 14;
				grdAllRecords.RootTable.Columns[3].MaxLength = 14;
				grdAllRecords.RootTable.Columns[2].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[3].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[4].TextAlignment = TextAlignment.Far;
				grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
				grdAllRecords.RootTable.Columns[1].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[4].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[2].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[3].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[2].AggregateFunction = AggregateFunction.Sum;
				grdAllRecords.RootTable.Columns[3].AggregateFunction = AggregateFunction.Sum;
			}
			else
			{
				grdAllRecords.RootTable.Columns[0].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[0].FormatString = "";
				grdAllRecords.RootTable.Columns[0].TextAlignment = TextAlignment.Near;
				grdAllRecords.RootTable.Columns[1].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
				grdAllRecords.RootTable.Columns[1].FormatString = Conversions.ToString(Interaction.IIf(global::Utility.Utility.gintAmountRound == 0, "###,###,##0", "###,###,##0." + new string('0', global::Utility.Utility.gintAmountRound)));
				grdAllRecords.RootTable.Columns[1].MaxLength = 14;
				grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			}
			grdAllRecords.TotalRow = InheritableBoolean.False;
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
				btnLoadFile.Enabled = false;
				btnSaveProducts.Enabled = false;
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.New.ToString(), TextCompare: false) == 0)
			{
				if (mobjControlList["btnSave"] == null)
				{
					btnSaveProducts.Enabled = false;
				}
				else
				{
					btnSaveProducts.Enabled = true;
				}
			}
			else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.Edit.ToString(), TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(Mode.ToString(), global::Utility.Utility.EnumDataMode.ReadOnly.ToString(), TextCompare: false) != 0)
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
		try
		{
			lstObjAlternateBarcode = new List<AlternateBarcode>();
			strAlternateBarcodeIds = "";
			GridEXRow[] rows = grdAllRecords.GetRows();
			foreach (GridEXRow gridEXRow in rows)
			{
				if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(gridEXRow.Cells[0].Text.Trim().ToString(), "", TextCompare: false) != 0)
				{
					string strSql = " select product_id from tbldefproducts where Product_code='" + gridEXRow.Cells[0].Text.Trim().ToString() + "' ";
					DALReports dALReports = new DALReports();
					DataRow dataRow = dALReports.ReturnDataRow(strSql);
					if (dataRow != null)
					{
						mPKId = Conversions.ToInteger(dataRow[0]);
					}
					else
					{
						mPKId = 0;
					}
					int num = new ProductDAL().Get_ProductITem(mPKId);
					AlternateBarcode alternateBarcode = new AlternateBarcode();
					alternateBarcode.AlternateBarcodeID = 0;
					strSql = " select Alternatebarcode_ID from tbldefproductAlternatebarcode where Barcode='" + gridEXRow.Cells[1].Value.ToString() + "' and Product_item_id='" + Conversions.ToString(num) + "' ";
					DataRow dataRow2 = dALReports.ReturnDataRow(strSql);
					if (dataRow2 != null)
					{
						alternateBarcode.AlternateBarcodeID = Conversions.ToInteger(dataRow2[0]);
					}
					else
					{
						alternateBarcode.AlternateBarcodeID = 0;
					}
					if (alternateBarcode.AlternateBarcodeID != 0)
					{
						strAlternateBarcodeIds = Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(strAlternateBarcodeIds.ToString(), "", TextCompare: false) == 0, "", strAlternateBarcodeIds + ","), alternateBarcode.AlternateBarcodeID));
					}
					alternateBarcode.ProductItemID = num;
					alternateBarcode.AlternateBarcodeValue = gridEXRow.Cells[1].Value.ToString().Trim().Replace("'", "''");
					alternateBarcode.QTY = Convert.ToDouble(gridEXRow.Cells[2].Value.ToString().Trim().Replace(",", ""));
					alternateBarcode.Unit = gridEXRow.Cells[4].Value.ToString().Trim().Replace("'", "''");
					alternateBarcode.AlternateBarcodePrice = new AlternateBarcodePrice();
					alternateBarcode.AlternateBarcodePrice.Price = Convert.ToDouble(gridEXRow.Cells[3].Value.ToString().Trim().Replace(",", ""));
					alternateBarcode.AlternateBarcodePrice.StartDate = Conversions.ToDate(dtpStartDateAlternateBarcode.Value.ToString("dd-MMM-yyyy"));
					alternateBarcode.AlternateBarcodePrice.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					alternateBarcode.AlternateBarcodePrice.ActivityLog.LogGroup = "Alternate Barcode Price";
					alternateBarcode.AlternateBarcodePrice.ActivityLog.ScreenTitle = Text;
					alternateBarcode.AlternateBarcodePrice.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					alternateBarcode.ActivityLog.UserID = ModUtlVariables.gObjUserInfo.UserID;
					alternateBarcode.ActivityLog.LogGroup = "Alternate Barcode";
					alternateBarcode.ActivityLog.ScreenTitle = Text;
					alternateBarcode.ActivityLog.ShopID = ModUtlVariables.gObjUserInfo.ShopInfo.ShopID;
					lstObjAlternateBarcode.Add(alternateBarcode);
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
			bool result = default(bool);
			try
			{
				if (grdAllRecords.RootTable == null)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadExcelFile"));
					result = false;
					return result;
				}
				if (grdAllRecords.RootTable.Columns.Count != Enum.GetValues(typeof(EnumGrid)).Length - 1)
				{
					ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidNoOfColumns") + "(Nested Alternate Barcode Template Columns: " + Conversions.ToString(grdAllRecords.RootTable.Columns.Count) + ", Excel File Columns: " + Conversions.ToString(Enum.GetValues(typeof(EnumGrid)).Length) + ")");
					result = false;
					return result;
				}
				int num = Conversions.ToInteger(global::Utility.Utility.GetSystemConfigurationValue("product_code_length"));
				bool flag = Conversions.ToBoolean(global::Utility.Utility.GetSystemConfigurationValue("variable_length_code"));
				DataTable dataTable = (DataTable)grdAllRecords.DataSource;
				foreach (DataRow row in dataTable.Rows)
				{
					if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[0].ToString().Trim(), "", TextCompare: false) != 0)
					{
						if (!Versioned.IsNumeric(row[3].ToString()) || (grdAllRecords.GetRow(row).Cells[3].Text.Trim().Contains(" ") ? true : false))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidPrice"));
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 3;
							result = false;
							return result;
						}
						if (!Versioned.IsNumeric(row[2].ToString()) || (grdAllRecords.GetRow(row).Cells[2].Text.Trim().Contains(" ") ? true : false))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidQTY"));
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 2;
							result = false;
							return result;
						}
						if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[3].ToString(), "", TextCompare: false) == 0, 0.0, row[3].ToString()))) <= 0.0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidPrice"));
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 3;
							result = false;
							return result;
						}
						if (Convert.ToDouble(RuntimeHelpers.GetObjectValue(Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row[2].ToString(), "", TextCompare: false) == 0, 0.0, row[2].ToString()))) <= 0.0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidQTY"));
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 2;
							result = false;
							return result;
						}
						if (grdAllRecords.GetRow(row).Cells[0].Text.Trim().ToString().Contains(" "))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgValidateProductCode") + " [ " + grdAllRecords.GetRow(row).Cells[0].Text.Trim() + " ]");
							result = false;
							return result;
						}
						if (grdAllRecords.GetRow(row).Cells[1].Text.Trim().Contains(" "))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgEnterValidBarcode") + " [ " + grdAllRecords.GetRow(row).Cells[1].Text.Trim() + " ]");
							result = false;
							return result;
						}
						if (Strings.Len(row[3].ToString()) >= 15)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgPriceExceeded"));
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 3;
							result = false;
							return result;
						}
						if (Strings.Len(row[2].ToString()) >= 15)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgQuantityExceeded"));
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 2;
							result = false;
							return result;
						}
						if (Strings.Len(row[1].ToString()) >= 90)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Maximum barcode length has been exceeded.");
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 1;
							result = false;
							return result;
						}
						if (Strings.Len(row[4].ToString()) >= 90)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Maximum description length has been exceeded.");
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 4;
							result = false;
							return result;
						}
						string strSql = " select product_id from tbldefproducts where Product_code='" + grdAllRecords.GetRow(row).Cells[0].Text.Trim().ToString() + "' ";
						DALReports dALReports = new DALReports();
						DataRow dataRow2 = dALReports.ReturnDataRow(strSql);
						if (dataRow2 == null)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Product Code = [" + grdAllRecords.GetRow(row).Cells[0].Text.Trim().ToString() + "] doesn't exist.");
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 0;
							result = false;
							return result;
						}
						strSql = "Select * FROM tblProductItem where CustomerSKUCode='" + grdAllRecords.GetRow(row).Cells[1].Text.Trim().ToString() + "' OR CustomerSKUCode2='" + grdAllRecords.GetRow(row).Cells[1].Text.Trim().ToString() + "' or CustomerSKUCode3='" + grdAllRecords.GetRow(row).Cells[1].Text.Trim().ToString() + "' or CustomerSKUCode4='" + grdAllRecords.GetRow(row).Cells[1].Text.Trim().ToString() + "' or CustomerSKUCode5='" + grdAllRecords.GetRow(row).Cells[1].Text.Trim().ToString() + "'";
						DataRow dataRow3 = dALReports.ReturnDataRow(strSql);
						if (dataRow3 != null)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("The Barcode [" + grdAllRecords.GetRow(row).Cells[1].Text.Trim().ToString() + "] already exists as CustomerSKUCode.");
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 1;
							result = false;
							return result;
						}
						strSql = "select tblDefLineitems.IsAssortmentEnabled from tblDefLineitems  inner join  tbldefproducts on tbldefproducts.line_item_id = tblDefLineitems.line_item_id   where tbldefproducts.Product_code='" + grdAllRecords.GetRow(row).Cells[0].Text.Trim().ToString() + "'";
						DataRow dataRow4 = dALReports.ReturnDataRow(strSql);
						if (dataRow4 != null && Convert.ToInt32(RuntimeHelpers.GetObjectValue(dataRow4[0])) == 1)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgNotValidProductCode") + " = [ " + grdAllRecords.GetRow(row).Cells[0].Text.Trim().ToString() + " ].");
							grdAllRecords.MoveToRowIndex(Convert.ToInt32(grdAllRecords.GetRow(row).RowIndex));
							grdAllRecords.Focus();
							grdAllRecords.Col = 0;
							result = false;
							return result;
						}
						if (funIsSpecialcharacter(Strings.Trim(grdAllRecords.GetRow(row).Cells[0].Text.Trim())))
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgSpChrFound") + " [  " + grdAllRecords.GetRow(row).Cells[0].Text.Trim() + " ]");
							result = false;
							return result;
						}
						if (Strings.Len(grdAllRecords.GetRow(row).Cells[0].Text.Trim()) != num && !flag)
						{
							ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidCodeLength") + " [  " + grdAllRecords.GetRow(row).Cells[0].Text.Trim() + " ]");
							result = false;
							return result;
						}
						if (funIsSpecialcharacter(Strings.Trim(grdAllRecords.GetRow(row).Cells[1].Text.Trim())))
						{
							ModUtlGlobalFunctions.ShowValidationMessage("Special character is found in barcode [  " + grdAllRecords.GetRow(row).Cells[1].Text.Trim() + " ]");
							result = false;
							return result;
						}
					}
				}
				object instance = (from i in dataTable.AsEnumerable()
					group i by i[1] into g
					where g.Count() > 1
					select g.Key).ToList();
				if (Microsoft.VisualBasic.CompilerServices.Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(instance, null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					ModUtlGlobalFunctions.ShowValidationMessage("Duplicate Barcode(s) exists in the grid.");
					result = false;
					return result;
				}
				int num2 = dataTable.Rows.Count - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					foreach (DataRow row2 in dataTable.Rows)
					{
						if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(dataTable.Rows[num3][0].ToString().Trim(), "", TextCompare: false) != 0 && Microsoft.VisualBasic.CompilerServices.Operators.CompareString(row2[1].ToString(), dataTable.Rows[num3][0].ToString(), TextCompare: false) == 0)
						{
							ModUtlGlobalFunctions.ShowValidationMessage("The Barcode [" + row2[1].ToString() + "] already exists as Product Code in grid.");
							result = false;
							return result;
						}
					}
					num3++;
				}
				FillModel();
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
	}

	bool IGeneral.IsValidate(global::Utility.Utility.EnumDataMode Mode = global::Utility.Utility.EnumDataMode.Disabled, string Condition = "")
	{
		//ILSpy generated this explicit interface implementation from .override directive in IsValidate
		return this.IsValidate(Mode, Condition);
	}

	public void ReSetControls(string Condition = "")
	{
		dtpStartDateAlternateBarcode.Value = CBOCollectionDAL.GetServerDateTime().Date;
		mPKId = 0;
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
				if (dialogResult == DialogResult.Yes)
				{
					Cursor = Cursors.WaitCursor;
					string text = new ProductDAL().ModifyAlternatebarcodeAndPrice(lstObjAlternateBarcode, strDeletedAlternateBarcodeIds);
					ReSetControls();
					ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
					ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(Microsoft.VisualBasic.CompilerServices.Operators.ConcatenateObject(ModUtlGlobalFunctions.GetMessageString("gMsgRecordSaveConfirm"), Interaction.IIf(Microsoft.VisualBasic.CompilerServices.Operators.CompareString(text.Trim(), "", TextCompare: false) == 0, "", " \r\n" + ModUtlGlobalFunctions.GetMessageString("gMsgRecordCodeAlreadyExists") + "\r\n" + text))));
					Cursor = Cursors.Arrow;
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
		finally
		{
			Cursor = Cursors.Arrow;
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

	private void btnExit_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void btnSaveProducts_Click(object sender, EventArgs e)
	{
		try
		{
			Save();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void btnHelp_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gMsgNestedBarcodeLoaderHelpGeneral"));
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 210), 180);
		Help.ShowPopup(button, caption, location);
	}

	private void btnLoadFile_Click(object sender, EventArgs e)
	{
		Mode = "New";
		OpenFile();
	}

	public void OpenFile()
	{
		OpenFileDialog1.FileName = "";
		OpenFileDialog1.Filter = "Excel Files|*.xls;*.xlsx|Text Files|*.txt";
		try
		{
			ModUtlGlobalFunctions.ShowProgressBar("Loading....");
			if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
			{
				if (OpenFileDialog1.FileName.Contains(".txt"))
				{
					GetTextFileData();
				}
				else
				{
					proReadExcelFile();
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
		finally
		{
			ModUtlGlobalFunctions.EndProgressBar();
		}
	}

	private void frmNestedBarcodeLoader_FormClosed(object sender, FormClosedEventArgs e)
	{
		try
		{
			ModUtlVariables.gblnShowHelp = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmNestedBarcodeLoader_Load(object sender, EventArgs e)
	{
		try
		{
			Icon = Icon.FromHandle(((Bitmap)ModUtlVariables.gobjMyImageListForOperationBar.Images["Candela2"]).GetHicon());
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
			ReSetControls();
			ApplySecurity(global::Utility.Utility.EnumDataMode.New);
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void frmNestedBarcodeLoader_KeyDown(object sender, KeyEventArgs e)
	{
		try
		{
			if (e.Control & (e.KeyCode == Keys.S))
			{
				if (btnSaveProducts.Enabled)
				{
					btnSaveProducts.PerformClick();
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
						Help.ShowHelp(this, Application.StartupPath + "\\Help\\CandelaHelp.chm", HelpNavigator.KeywordIndex, "Nested Barcode Loader");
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
	}

	private void btnFileLoadUpdate_Click(object sender, EventArgs e)
	{
		Mode = "Update";
		OpenFile();
	}

	private void btnUpdateProduct_Click(object sender, EventArgs e)
	{
		try
		{
			UpdatePrice();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
			ProjectData.ClearProjectError();
		}
	}

	private void UpdatePrice()
	{
		try
		{
			if (!Conversions.ToBoolean(ValidateForUpdate()))
			{
				return;
			}
			DialogResult dialogResult = DialogResult.Yes;
			if (ModUtlVariables.gblnShowSaveConfirmationMessages)
			{
				dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgUpdate"), MessageBoxDefaultButton.Button1);
			}
			if (dialogResult == DialogResult.Yes)
			{
				Cursor = Cursors.WaitCursor;
				bool flag = new ProductDAL().UpdateNestedBarcodePrice((DataTable)grdAllRecords.DataSource);
				ReSetControls();
				ApplySecurity(global::Utility.Utility.EnumDataMode.Edit);
				if (flag)
				{
					ModUtlGlobalFunctions.ShowInformationMessage("Prices updated successfully");
				}
				Cursor = Cursors.Arrow;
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
			Cursor = Cursors.Arrow;
		}
	}

	public object ValidateForUpdate()
	{
		object result = default(object);
		try
		{
			if (grdAllRecords.RootTable == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadExcelFile"));
				result = false;
				return result;
			}
			if (grdAllRecords.RootTable.Columns.Count != 2)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgInvalidFileFormat"));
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

	private void btnHelpUpdate_Click(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Following is the sequence of columns for Nested barcode update price file:");
		stringBuilder.AppendLine("  ");
		stringBuilder.AppendLine("1. Nested Code    2. New Nested Price");
		Button button = btnHelpUpdate;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelpUpdate.Location.X + 210), 180);
		Help.ShowPopup(button, caption, location);
	}
}
