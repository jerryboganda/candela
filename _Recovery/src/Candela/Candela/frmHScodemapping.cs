using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
public class frmHScodemapping : Form, IGeneral
{
	private enum EnumGrid
	{
		ProductCode,
		HSCode
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("btnExit")]
	private Button _btnExit;

	[AccessedThroughProperty("btnSaveProducts")]
	private Button _btnSaveProducts;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("UiCtrlGridBar1")]
	private uiCtrlGridBar _UiCtrlGridBar1;

	[AccessedThroughProperty("grdAllRecords")]
	private GridEX _grdAllRecords;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("btnHelp")]
	private Button _btnHelp;

	[AccessedThroughProperty("btnLoadFile")]
	private Button _btnLoadFile;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private NameValueCollection mobjControlList;

	private ActivityLog _ActivityLog;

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
			EventHandler value2 = Button1_Click_1;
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

	public ActivityLog ActivityLog
	{
		get
		{
			return _ActivityLog;
		}
		set
		{
			_ActivityLog = value;
		}
	}

	[DebuggerNonUserCode]
	public frmHScodemapping()
	{
		base.KeyDown += frmHScodemapping_KeyDown;
		base.Load += frmHScodemapping_Load;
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
		this.btnSaveProducts = new System.Windows.Forms.Button();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.UiCtrlGridBar1 = new Candela.uiCtrlGridBar();
		this.grdAllRecords = new Janus.Windows.GridEX.GridEX();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.btnHelp = new System.Windows.Forms.Button();
		this.btnLoadFile = new System.Windows.Forms.Button();
		this.Label2 = new System.Windows.Forms.Label();
		this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
		this.Panel3.SuspendLayout();
		this.Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).BeginInit();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.btnExit);
		this.Panel3.Controls.Add(this.btnSaveProducts);
		this.Panel3.Dock = System.Windows.Forms.DockStyle.Bottom;
		System.Windows.Forms.Panel panel = this.Panel3;
		System.Drawing.Point location = new System.Drawing.Point(0, 593);
		panel.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel2 = this.Panel3;
		System.Drawing.Size size = new System.Drawing.Size(1018, 44);
		panel2.Size = size;
		this.Panel3.TabIndex = 22;
		this.btnExit.Dock = System.Windows.Forms.DockStyle.Right;
		System.Windows.Forms.Button button = this.btnExit;
		location = new System.Drawing.Point(968, 0);
		button.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button2 = this.btnExit;
		size = new System.Drawing.Size(48, 42);
		button2.Size = size;
		this.btnExit.TabIndex = 10;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		this.btnSaveProducts.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnSaveProducts;
		location = new System.Drawing.Point(821, 1);
		button3.Location = location;
		this.btnSaveProducts.Name = "btnSaveProducts";
		System.Windows.Forms.Button button4 = this.btnSaveProducts;
		size = new System.Drawing.Size(140, 40);
		button4.Size = size;
		this.btnSaveProducts.TabIndex = 3;
		this.btnSaveProducts.Text = "Save Product >>>";
		this.btnSaveProducts.UseVisualStyleBackColor = true;
		this.Panel2.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel2.Controls.Add(this.UiCtrlGridBar1);
		this.Panel2.Controls.Add(this.grdAllRecords);
		System.Windows.Forms.Panel panel3 = this.Panel2;
		location = new System.Drawing.Point(4, 80);
		panel3.Location = location;
		this.Panel2.Name = "Panel2";
		System.Windows.Forms.Panel panel4 = this.Panel2;
		size = new System.Drawing.Size(1008, 509);
		panel4.Size = size;
		this.Panel2.TabIndex = 23;
		this.UiCtrlGridBar1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		Candela.uiCtrlGridBar uiCtrlGridBar2 = this.UiCtrlGridBar1;
		location = new System.Drawing.Point(5, 3);
		uiCtrlGridBar2.Location = location;
		this.UiCtrlGridBar1.MyGrid = this.grdAllRecords;
		this.UiCtrlGridBar1.Name = "UiCtrlGridBar1";
		Candela.uiCtrlGridBar uiCtrlGridBar3 = this.UiCtrlGridBar1;
		size = new System.Drawing.Size(998, 25);
		uiCtrlGridBar3.Size = size;
		this.UiCtrlGridBar1.TabIndex = 1;
		this.grdAllRecords.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.grdAllRecords.HideColumnsWhenGrouped = Janus.Windows.GridEX.InheritableBoolean.True;
		Janus.Windows.GridEX.GridEX gridEX = this.grdAllRecords;
		location = new System.Drawing.Point(3, 34);
		gridEX.Location = location;
		this.grdAllRecords.Name = "grdAllRecords";
		Janus.Windows.GridEX.GridEX gridEX2 = this.grdAllRecords;
		size = new System.Drawing.Size(996, 470);
		gridEX2.Size = size;
		this.grdAllRecords.TabIndex = 0;
		this.Panel1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel1.Controls.Add(this.btnHelp);
		this.Panel1.Controls.Add(this.btnLoadFile);
		System.Windows.Forms.Panel panel5 = this.Panel1;
		location = new System.Drawing.Point(4, 32);
		panel5.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel6 = this.Panel1;
		size = new System.Drawing.Size(1008, 42);
		panel6.Size = size;
		this.Panel1.TabIndex = 21;
		this.btnHelp.BackgroundImage = Candela.My.Resources.Resources.Help;
		this.btnHelp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		System.Windows.Forms.Button button5 = this.btnHelp;
		location = new System.Drawing.Point(179, 7);
		button5.Location = location;
		this.btnHelp.Name = "btnHelp";
		System.Windows.Forms.Button button6 = this.btnHelp;
		size = new System.Drawing.Size(29, 26);
		button6.Size = size;
		this.btnHelp.TabIndex = 3;
		this.btnHelp.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnLoadFile;
		location = new System.Drawing.Point(7, 7);
		button7.Location = location;
		this.btnLoadFile.Name = "btnLoadFile";
		System.Windows.Forms.Button button8 = this.btnLoadFile;
		size = new System.Drawing.Size(168, 27);
		button8.Size = size;
		this.btnLoadFile.TabIndex = 2;
		this.btnLoadFile.Text = "Load File....";
		this.btnLoadFile.UseVisualStyleBackColor = true;
		this.Label2.AccessibleDescription = "Title";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label = this.Label2;
		location = new System.Drawing.Point(0, 5);
		label.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label2 = this.Label2;
		size = new System.Drawing.Size(218, 24);
		label2.Size = size;
		this.Label2.TabIndex = 20;
		this.Label2.Tag = "";
		this.Label2.Text = "Map Product HS Code";
		this.OpenFileDialog1.FileName = "OpenFileDialog1";
		this.OpenFileDialog1.Filter = "Excel Files|*.xls|(*.xlsx)|*.xlsx";
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(1018, 637);
		this.ClientSize = size;
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.Panel2);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.Label2);
		this.KeyPreview = true;
		this.Name = "frmHScodemapping";
		this.Text = "Map HS Product Code";
		this.Panel3.ResumeLayout(false);
		this.Panel2.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.grdAllRecords).EndInit();
		this.Panel1.ResumeLayout(false);
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void btnSaveProducts_Click(object sender, EventArgs e)
	{
		Save();
	}

	public void ApplyGridSettings(string Condition = "")
	{
		try
		{
			grdAllRecords.RootTable.Columns[0].Width = 500;
			grdAllRecords.RootTable.Columns[1].Width = 200;
			grdAllRecords.RootTable.Columns[1].CellStyle.BackColor = ModUtlVariables.gobjRequiredFieldtBKColor;
			grdAllRecords.RootTable.Columns[0].EditType = EditType.NoEdit;
			grdAllRecords.RootTable.Columns[1].MaxLength = 8;
			grdAllRecords.RootTable.Columns[1].TextAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[1].HeaderAlignment = TextAlignment.Far;
			grdAllRecords.RootTable.Columns[0].FilterEditType = FilterEditType.TextBox;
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
		try
		{
			if (grdAllRecords.RootTable == null)
			{
				ModUtlGlobalFunctions.ShowInformationMessage(ModUtlGlobalFunctions.GetMessageString("gMsgLoadExcelFileForHSCode"));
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
		checked
		{
			try
			{
				grdAllRecords.Update();
				grdAllRecords.UpdateData();
				ToolStripProgressBar mdiProgressBar = ((MDIParent1)MdiParent).mdiProgressBar;
				SqlConnection sqlConnection = new SqlConnection(SQLHelper.CON_STR);
				sqlConnection.Open();
				SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
				StringBuilder stringBuilder = new StringBuilder();
				DataRow dataRow = null;
				try
				{
					Cursor = Cursors.WaitCursor;
					if (IsValidate(global::Utility.Utility.EnumDataMode.New))
					{
						DialogResult dialogResult = DialogResult.Yes;
						if (ModUtlVariables.gblnShowSaveConfirmationMessages)
						{
							dialogResult = ModUtlGlobalFunctions.ShowConfirmationMessage(ModUtlGlobalFunctions.GetMessageString("gstrMsgSave"), MessageBoxDefaultButton.Button1);
						}
						if (dialogResult == DialogResult.Yes)
						{
							ActivityLog activityLog = new ActivityLog();
							grdAllRecords.RootTable.Groups.Clear();
							mdiProgressBar.Minimum = 0;
							mdiProgressBar.Maximum = grdAllRecords.RecordCount + 1;
							DataTable dataTable = (DataTable)grdAllRecords.DataSource;
							string empty = string.Empty;
							int num = 0;
							int num2 = grdAllRecords.RecordCount - 1;
							int num3 = 0;
							while (true)
							{
								int num4 = num3;
								int num5 = num2;
								if (num4 > num5)
								{
									break;
								}
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								Application.DoEvents();
								mdiProgressBar.Increment(1);
								if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num3).Cells[0].Text.Trim(), string.Empty, TextCompare: false) == 0)
								{
									num++;
									stringBuilder.Append(num3 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num3).Cells[0].Text + "   Product Code not Given");
									stringBuilder.AppendLine();
								}
								else if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num3).Cells[1].Text.Trim(), string.Empty, TextCompare: false) == 0)
								{
									num++;
									stringBuilder.Append(num3 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num3).Cells[0].Text + "   HS Code not Given");
									stringBuilder.AppendLine();
								}
								else if (grdAllRecords.GetRow(num3).Cells[1].Text.Contains("."))
								{
									num++;
									stringBuilder.Append(num3 + 2);
									stringBuilder.Append("\t");
									stringBuilder.Append("\t");
									stringBuilder.Append(grdAllRecords.GetRow(num3).Cells[0].Text + "   HS Code can not be alphanumeric.");
									stringBuilder.AppendLine();
								}
								else
								{
									if (Microsoft.VisualBasic.CompilerServices.Operators.CompareString(grdAllRecords.GetRow(num3).Cells[0].Text.Trim(), string.Empty, TextCompare: false) != 0)
									{
										empty = "select product_id from tbldefproducts where product_code='" + grdAllRecords.GetRow(num3).Cells[0].Text.Trim().Replace("'", "''") + "' ";
										dataRow = ReturnDataRow(empty, sqlTransaction);
										if (dataRow == null)
										{
											num++;
											stringBuilder.Append(num3 + 2);
											stringBuilder.Append("\t");
											stringBuilder.Append("\t");
											stringBuilder.Append(grdAllRecords.GetRow(num3).Cells[0].Text + "    not defined");
											stringBuilder.AppendLine();
											goto IL_05ce;
										}
									}
									using (SqlCommand sqlCommand = new SqlCommand("update tbldefproducts set HSCode='" + grdAllRecords.GetRow(num3).Cells[1].Text.Trim().Replace("'", "''") + "' where product_code='" + grdAllRecords.GetRow(num3).Cells[0].Text.Trim() + "'", sqlConnection))
									{
										SqlCommand sqlCommand2 = sqlCommand;
										sqlCommand2.Connection = sqlConnection;
										sqlCommand2.CommandType = CommandType.Text;
										sqlCommand2.Transaction = sqlTransaction;
										sqlCommand2.ExecuteNonQuery();
										sqlCommand2 = null;
									}
									empty = "update tbldefproducts set HSCode='" + grdAllRecords.GetRow(num3).Cells[1].Text.Trim().Replace("'", "''") + "' where product_code='" + grdAllRecords.GetRow(num3).Cells[0].Text.Trim() + "'";
									ActivityLog = new ActivityLog();
									ActivityLog.SQLType = "UPDATE";
									ActivityLog.TableName = "tbldefproducts";
									ActivityLog.SQL = empty;
									ActivityLog.ShopID = -1;
									UtilityDAL.BuildSQLLog(ActivityLog, sqlTransaction);
								}
								goto IL_05ce;
								IL_05ce:
								num3++;
							}
							mdiProgressBar.Value = 0;
							sqlTransaction.Commit();
							ModUtlGlobalFunctions.ShowInformationMessage("Loader file processed successfully");
							StreamWriter streamWriter = new StreamWriter(ModUtlVariables.gstrReportPath + "/../HS Code Log File.txt");
							try
							{
								string fullPath = Path.GetFullPath(ModUtlVariables.gstrReportPath + "\\..\\HS Code Log File.txt");
								string gstrReportPath = ModUtlVariables.gstrReportPath;
								string[] array = gstrReportPath.Split('\\');
								streamWriter.Write(stringBuilder.ToString());
								streamWriter.Flush();
								streamWriter.Close();
								if (num > 0)
								{
									ModUtlGlobalFunctions.ShowInformationMessage(Conversions.ToString(num) + " products are not updated.\r\nYou can check log file " + fullPath + " in Candela installation folder.");
								}
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								streamWriter.Close();
								ProjectData.ClearProjectError();
							}
							Cursor = Cursors.Default;
						}
					}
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
				ProjectData.ClearProjectError();
			}
			bool result = default(bool);
			return result;
		}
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

	private void btnLoadFile_Click(object sender, EventArgs e)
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

	private void Button1_Click_1(object sender, EventArgs e)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(ModUtlGlobalFunctions.GetMessageString("gmsgfileseqforHSCode"));
		Button button = btnHelp;
		string caption = stringBuilder.ToString();
		Point location = new Point(checked(btnHelp.Location.X + 150), 175);
		Help.ShowPopup(button, caption, location);
	}

	public DataRow ReturnDataRow(string strSql, SqlTransaction trans = null)
	{
		SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
		DataSet dataSet = new DataSet();
		SqlConnection connection = trans.Connection;
		SqlCommand sqlCommand = new SqlCommand(strSql);
		try
		{
			sqlCommand.Connection = connection;
			sqlCommand.CommandType = CommandType.Text;
			sqlCommand.CommandText = strSql;
			sqlCommand.Transaction = trans;
			sqlDataAdapter.SelectCommand = sqlCommand;
			sqlDataAdapter.Fill(dataSet);
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				return dataSet.Tables[0].Rows[0];
			}
			return null;
		}
		catch (SqlException ex)
		{
			ProjectData.SetProjectError(ex);
			SqlException ex2 = ex;
			throw ex2;
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			throw ex4;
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

	private void frmHScodemapping_KeyDown(object sender, KeyEventArgs e)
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

	private void frmHScodemapping_Load(object sender, EventArgs e)
	{
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(Name);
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

	public void GetTextFileData()
	{
		try
		{
			Cursor = Cursors.WaitCursor;
			DataSet dataSet = global::Utility.Utility.ReadTextFile(OpenFileDialog1.FileName, IsHeaderRequired: true);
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
}
