using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmPracticeSystem : Form, IGeneral
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("dtDate")]
	private DateTimePicker _dtDate;

	[AccessedThroughProperty("btnRegenerate")]
	private Button _btnRegenerate;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("lblDescription")]
	private Label _lblDescription;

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

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	private bool IsLoyaltyClubON;

	private frmDualProgressBar frmPrgBar;

	private StringBuilder strSQL;

	private SqlConnection con;

	private SqlConnection DestinationConnection;

	private SqlConnectionStringBuilder bilder;

	internal virtual DateTimePicker dtDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _dtDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_dtDate = value;
		}
	}

	internal virtual Button btnRegenerate
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnRegenerate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnRegenerate_Click;
			if (_btnRegenerate != null)
			{
				_btnRegenerate.Click -= value2;
			}
			_btnRegenerate = value;
			if (_btnRegenerate != null)
			{
				_btnRegenerate.Click += value2;
			}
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

	internal virtual Label lblDescription
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblDescription;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblDescription = value;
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

	public frmPracticeSystem()
	{
		base.KeyDown += frmPracticeSystem_KeyDown;
		base.Load += frmPracticeSystem_Load;
		__ENCAddToList(this);
		IsLoyaltyClubON = false;
		strSQL = new StringBuilder();
		bilder = new SqlConnectionStringBuilder();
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
		this.dtDate = new System.Windows.Forms.DateTimePicker();
		this.btnRegenerate = new System.Windows.Forms.Button();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblDescription = new System.Windows.Forms.Label();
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
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.Panel1.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.SuspendLayout();
		this.dtDate.CustomFormat = "dd/MMM/yyyy";
		this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
		System.Windows.Forms.DateTimePicker dateTimePicker = this.dtDate;
		System.Drawing.Point location = new System.Drawing.Point(41, 25);
		dateTimePicker.Location = location;
		this.dtDate.Name = "dtDate";
		System.Windows.Forms.DateTimePicker dateTimePicker2 = this.dtDate;
		System.Drawing.Size size = new System.Drawing.Size(133, 20);
		dateTimePicker2.Size = size;
		this.dtDate.TabIndex = 0;
		System.Windows.Forms.Button button = this.btnRegenerate;
		location = new System.Drawing.Point(41, 51);
		button.Location = location;
		this.btnRegenerate.Name = "btnRegenerate";
		System.Windows.Forms.Button button2 = this.btnRegenerate;
		size = new System.Drawing.Size(133, 43);
		button2.Size = size;
		this.btnRegenerate.TabIndex = 1;
		this.btnRegenerate.Text = "Configure Training Mode";
		this.btnRegenerate.UseVisualStyleBackColor = true;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(5, 32);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(30, 13);
		label2.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Text = "Date";
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.Label2.ForeColor = System.Drawing.SystemColors.Desktop;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(5, 13);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(276, 24);
		label4.Size = size;
		this.Label2.TabIndex = 4;
		this.Label2.Text = "Training Mode Configuration";
		this.lblDescription.AutoSize = true;
		System.Windows.Forms.Label label5 = this.lblDescription;
		location = new System.Drawing.Point(192, 25);
		label5.Location = location;
		this.lblDescription.Name = "lblDescription";
		System.Windows.Forms.Label label6 = this.lblDescription;
		size = new System.Drawing.Size(313, 13);
		label6.Size = size;
		this.lblDescription.TabIndex = 5;
		this.lblDescription.Text = "Candela Training Mode will be configured from the selected date.";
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
		size = new System.Drawing.Size(1028, 50);
		panel3.Size = size;
		this.Panel1.TabIndex = 7;
		System.Windows.Forms.Button button3 = this.btnExit;
		location = new System.Drawing.Point(965, 0);
		button3.Location = location;
		this.btnExit.Name = "btnExit";
		System.Windows.Forms.Button button4 = this.btnExit;
		size = new System.Drawing.Size(48, 48);
		button4.Size = size;
		this.btnExit.TabIndex = 9;
		this.btnExit.Tag = "HideText";
		this.btnExit.Text = " ";
		this.btnExit.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.btnFirst;
		location = new System.Drawing.Point(12, 0);
		button5.Location = location;
		this.btnFirst.Name = "btnFirst";
		System.Windows.Forms.Button button6 = this.btnFirst;
		size = new System.Drawing.Size(48, 48);
		button6.Size = size;
		this.btnFirst.TabIndex = 0;
		this.btnFirst.Tag = "HideText";
		this.btnFirst.Text = " ";
		this.btnFirst.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button7 = this.btnCancel;
		location = new System.Drawing.Point(565, 0);
		button7.Location = location;
		this.btnCancel.Name = "btnCancel";
		System.Windows.Forms.Button button8 = this.btnCancel;
		size = new System.Drawing.Size(48, 48);
		button8.Size = size;
		this.btnCancel.TabIndex = 8;
		this.btnCancel.Tag = "HideText";
		this.btnCancel.Text = " ";
		this.btnCancel.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.btnPrevious;
		location = new System.Drawing.Point(66, 0);
		button9.Location = location;
		this.btnPrevious.Name = "btnPrevious";
		System.Windows.Forms.Button button10 = this.btnPrevious;
		size = new System.Drawing.Size(48, 48);
		button10.Size = size;
		this.btnPrevious.TabIndex = 1;
		this.btnPrevious.Tag = "HideText";
		this.btnPrevious.Text = " ";
		this.btnPrevious.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button11 = this.btnDelete;
		location = new System.Drawing.Point(511, 0);
		button11.Location = location;
		this.btnDelete.Name = "btnDelete";
		System.Windows.Forms.Button button12 = this.btnDelete;
		size = new System.Drawing.Size(48, 48);
		button12.Size = size;
		this.btnDelete.TabIndex = 7;
		this.btnDelete.Tag = "HideText";
		this.btnDelete.Text = " ";
		this.btnDelete.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button13 = this.btnNext;
		location = new System.Drawing.Point(120, 0);
		button13.Location = location;
		this.btnNext.Name = "btnNext";
		System.Windows.Forms.Button button14 = this.btnNext;
		size = new System.Drawing.Size(48, 48);
		button14.Size = size;
		this.btnNext.TabIndex = 2;
		this.btnNext.Tag = "HideText";
		this.btnNext.Text = " ";
		this.btnNext.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button15 = this.btnUpdate;
		location = new System.Drawing.Point(457, 0);
		button15.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button16 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button16.Size = size;
		this.btnUpdate.TabIndex = 6;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.Text = " ";
		this.btnUpdate.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button17 = this.btnLast;
		location = new System.Drawing.Point(174, 0);
		button17.Location = location;
		this.btnLast.Name = "btnLast";
		System.Windows.Forms.Button button18 = this.btnLast;
		size = new System.Drawing.Size(48, 48);
		button18.Size = size;
		this.btnLast.TabIndex = 3;
		this.btnLast.Tag = "HideText";
		this.btnLast.Text = " ";
		this.btnLast.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button19 = this.btnSave;
		location = new System.Drawing.Point(403, 0);
		button19.Location = location;
		this.btnSave.Name = "btnSave";
		System.Windows.Forms.Button button20 = this.btnSave;
		size = new System.Drawing.Size(48, 48);
		button20.Size = size;
		this.btnSave.TabIndex = 5;
		this.btnSave.Tag = "HideText";
		this.btnSave.Text = " ";
		this.btnSave.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button21 = this.btnNew;
		location = new System.Drawing.Point(349, 0);
		button21.Location = location;
		this.btnNew.Name = "btnNew";
		System.Windows.Forms.Button button22 = this.btnNew;
		size = new System.Drawing.Size(48, 48);
		button22.Size = size;
		this.btnNew.TabIndex = 4;
		this.btnNew.Tag = "HideText";
		this.btnNew.Text = " ";
		this.btnNew.UseVisualStyleBackColor = true;
		this.TabControl1.Controls.Add(this.TabPage1);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		margin = new System.Windows.Forms.Padding(0);
		tabControl2.Margin = margin;
		this.TabControl1.Name = "TabControl1";
		System.Windows.Forms.TabControl tabControl3 = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl3.Padding = location;
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl4 = this.TabControl1;
		size = new System.Drawing.Size(1028, 553);
		tabControl4.Size = size;
		this.TabControl1.TabIndex = 8;
		this.TabPage1.Controls.Add(this.GroupBox1);
		this.TabPage1.Controls.Add(this.Label2);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		margin = new System.Windows.Forms.Padding(0);
		tabPage2.Margin = margin;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(1020, 527);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Training Mode Configuration";
		this.TabPage1.UseVisualStyleBackColor = true;
		this.GroupBox1.Controls.Add(this.lblDescription);
		this.GroupBox1.Controls.Add(this.Label1);
		this.GroupBox1.Controls.Add(this.dtDate);
		this.GroupBox1.Controls.Add(this.btnRegenerate);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(3, 43);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(1011, 113);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 6;
		this.GroupBox1.TabStop = false;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
		size = new System.Drawing.Size(1030, 607);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.TabControl1);
		this.Controls.Add(this.Panel1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmPracticeSystem";
		this.Text = "Configure Candela Training Mode";
		this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
		this.Panel1.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.ResumeLayout(false);
	}

	private void CreateTrainingFolder(string Sourcepath, string DestPath)
	{
		try
		{
			if (!Directory.Exists(DestPath))
			{
				Directory.CreateDirectory(DestPath);
			}
			string[] files = Directory.GetFiles(Sourcepath);
			foreach (string text in files)
			{
				string text2 = Path.Combine(DestPath, Path.GetFileName(text));
				File.Copy(text, text2, overwrite: true);
				File.SetAttributes(text2, FileAttributes.Normal);
			}
			string[] directories = Directory.GetDirectories(Sourcepath);
			foreach (string text3 in directories)
			{
				if ((!text3.EndsWith("Candela RMS Training", StringComparison.InvariantCultureIgnoreCase) && !text3.EndsWith("Release", StringComparison.InvariantCultureIgnoreCase) && !text3.EndsWith("Release Notes", StringComparison.InvariantCultureIgnoreCase) && !text3.EndsWith("Datalogfiles", StringComparison.InvariantCultureIgnoreCase) && !text3.EndsWith("LangScript", StringComparison.InvariantCultureIgnoreCase) && !text3.EndsWith("SyncToy", StringComparison.InvariantCultureIgnoreCase) && !text3.EndsWith("CandelaObjects", StringComparison.InvariantCultureIgnoreCase) && !text3.EndsWith("Databases", StringComparison.InvariantCultureIgnoreCase)) ? true : false)
				{
					string destPath = Path.Combine(DestPath, Path.GetFileName(text3));
					CreateTrainingFolder(text3, destPath);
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

	private void btnLogin_Click(object sender, EventArgs e)
	{
		try
		{
			if (!btnRegenerate.Enabled)
			{
				btnRegenerate_Click(RuntimeHelpers.GetObjectValue(sender), e);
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

	private void frmPracticeSystem_KeyDown(object sender, KeyEventArgs e)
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

	private void frmPracticeSystem_Load(object sender, EventArgs e)
	{
		try
		{
			try
			{
				bool.TryParse(global::Utility.Utility.GetSystemConfigurationValue("MemberClubPointSystemAvailable"), out IsLoyaltyClubON);
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				ProjectData.ClearProjectError();
			}
			Label2.Font = new Font("Microsoft Sans Serif", 14f, FontStyle.Bold);
			ApplySecurity(global::Utility.Utility.EnumDataMode.Disabled);
			SetNavigationButtons(global::Utility.Utility.EnumDataMode.Disabled);
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
			ProjectData.ClearProjectError();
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

	private void btnRegenerate_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string fullPath = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\"));
				string fullPath2 = Path.GetFullPath(Path.Combine(ModUtlVariables.gstrReportPath, "..\\Candela RMS Training"));
				DialogResult dialogResult = DialogResult.Yes;
				DialogResult dialogResult2;
				do
				{
					dialogResult2 = DialogResult.OK;
					try
					{
						Process processById = Process.GetProcessById(((MDIParent1)MdiParent).ProcessID);
						if (Operators.CompareString(processById.ProcessName, "Candela", TextCompare: false) == 0)
						{
							dialogResult2 = MessageBox.Show("Training Mode is already running, Close it to Configure", "Candela", MessageBoxButtons.RetryCancel, MessageBoxIcon.Question);
							if (dialogResult2 == DialogResult.Cancel)
							{
								return;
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
				while (dialogResult2 == DialogResult.Retry);
				if (ModUtlGlobalFunctions.ShowConfirmationMessage("All the transactional data will be transfered to Candela Training Mode\r\nAre you sure you want to configure?", MessageBoxDefaultButton.Button1) == DialogResult.Yes)
				{
					frmPrgBar = (frmDualProgressBar)global::Utility.Utility.ShowDualProgressBar_Dynamic(Name, 2, "Initializing....");
					frmPrgBar.PBMain.Maximum = 21;
					Application.DoEvents();
					frmPrgBar.PB.Maximum = GetTotalTablesCount();
					CreateDB();
					CreateDBSchema();
					Application.DoEvents();
					frmPrgBar.lblMain.Text = "Transfering Configuration Tables";
					TransferConfigurationTablesData();
					AddGLConfigTableData();
					TransferModuleWiseData();
					CopyStoredProcedure();
					CopyViews();
					CopyFunctions();
					Application.DoEvents();
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblMain.Text = "Copying Candela";
					CreateTrainingFolder(fullPath, fullPath2);
					Application.DoEvents();
					Application.DoEvents();
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblMain.Text = "Changing Connection Information";
					ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
					exeConfigurationFileMap.ExeConfigFilename = fullPath2 + "\\Candela.exe.config";
					Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
					SqlConnectionStringBuilder sqlConnectionStringBuilder;
					try
					{
						sqlConnectionStringBuilder = new SqlConnectionStringBuilder(global::Utility.Utility.SymmetricEncryption.Decrypt(configuration.ConnectionStrings.ConnectionStrings["CON_STR"].ConnectionString, "f"));
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						sqlConnectionStringBuilder = new SqlConnectionStringBuilder(configuration.ConnectionStrings.ConnectionStrings["CON_STR"].ConnectionString);
						ProjectData.ClearProjectError();
					}
					Application.DoEvents();
					Application.DoEvents();
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblMain.Text = "Preparing Configurations";
					sqlConnectionStringBuilder.InitialCatalog = "CandelaTrainingMode";
					configuration.ConnectionStrings.ConnectionStrings["CON_STR"].ConnectionString = global::Utility.Utility.SymmetricEncryption.Encrypt(sqlConnectionStringBuilder.ToString(), "f");
					configuration.AppSettings.Settings.Remove("StrDBName");
					configuration.AppSettings.Settings.Add("StrDBName", "CandelaTrainingMode");
					Application.DoEvents();
					Application.DoEvents();
					frmPrgBar.PBMain.Value++;
					frmPrgBar.lblMain.Text = "Saving Configurations";
					configuration.Save(ConfigurationSaveMode.Full);
					frmPrgBar.Dispose();
					ModUtlGlobalFunctions.ShowInformationMessage("Training mode configured successfully");
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public int GetTotalTablesCount()
	{
		int result = default(int);
		try
		{
			DataRow dataRow = new DALReports().ReturnDataRow("select count(name) from sys.objects where Type in ('U')");
			if (dataRow != null)
			{
				result = Conversions.ToInteger(dataRow[0]);
				return result;
			}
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

	private void CreateDB()
	{
		checked
		{
			try
			{
				strSQL.AppendLine(" IF  EXISTS ( ");
				strSQL.AppendLine("             Select name ");
				strSQL.AppendLine(" FROM sys.databases ");
				strSQL.AppendLine(" WHERE Name = N'CandelaTrainingMode' ");
				strSQL.AppendLine(" ) ");
				strSQL.AppendLine(" Begin ");
				strSQL.AppendLine(" DECLARE @DatabaseName nvarchar(50) ");
				strSQL.AppendLine(" SET @DatabaseName = 'CandelaTrainingMode' ");
				strSQL.AppendLine(" DECLARE @SQL varchar(max) ");
				strSQL.AppendLine(" SET @SQL = '' ");
				strSQL.AppendLine(" SELECT @SQL = @SQL + 'Kill ' + Convert(varchar, SPId) + ';' ");
				strSQL.AppendLine(" FROM MASTER..SysProcesses ");
				strSQL.AppendLine(" WHERE DBId = DB_ID(@DatabaseName) AND SPId <> @@SPId ");
				strSQL.AppendLine(" EXEC(@SQL) ");
				strSQL.AppendLine(" DROP DATABASE CandelaTrainingMode ");
				strSQL.AppendLine(" END ");
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				frmPrgBar.lblStatus.Text = "Creating database\"CandelaTrainingMode\"";
				strSQL = new StringBuilder();
				strSQL.AppendLine("CREATE DATABASE CandelaTrainingMode");
				SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
				Application.DoEvents();
				frmPrgBar.PB.Value++;
				frmPrgBar.PBMain.Value++;
				con = new SqlConnection(SQLHelper.CON_STR);
				bilder.DataSource = con.DataSource;
				bilder.InitialCatalog = "CandelaTrainingMode";
				string text = ConfigurationManager.AppSettings["StrUserName"];
				string text2 = ConfigurationManager.AppSettings["StrPassword"];
				if (!text.Contains("sa"))
				{
					text = global::Utility.Utility.SymmetricEncryption.Decrypt(text, "f");
				}
				if (!text2.Contains("lumensoft"))
				{
					text2 = global::Utility.Utility.SymmetricEncryption.Decrypt(text2, "f");
				}
				bilder.UserID = text;
				bilder.Password = text2;
				DestinationConnection = new SqlConnection(bilder.ToString());
				DestinationConnection.Open();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
		}
	}

	private void CreateDBSchema()
	{
		checked
		{
			try
			{
				frmPrgBar.PBMain.Maximum += 50;
				frmPrgBar.PB.Maximum += 100;
				DataTable dataTable = new DALReports().GetDataTable("select name from sys.objects where Type in ('U')");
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
					frmPrgBar.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("Creating ", dataTable.Rows[num2][0]), ""));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("select * into CandelaTrainingMode.dbo.", dataTable.Rows[num2][0]), " from "), dataTable.Rows[num2][0]), " where 1=2 ")), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
					num2++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblGLVoucher";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "ALTER TABLE CandelaTrainingMode.dbo.tblGLVoucher ADD CONSTRAINT DF_Temp_Voucher_ID DEFAULT 0 FOR Temp_voucher_id ", null);
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
					ProjectData.ClearProjectError();
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblGLVoucher";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "ALTER TABLE CandelaTrainingMode.dbo.tblGLVoucher ADD CONSTRAINT DF_Shop_ID DEFAULT 0 FOR Shop_id ", null);
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
					ProjectData.ClearProjectError();
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblGLVoucherDetail";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "ALTER TABLE CandelaTrainingMode.dbo.tblGLVoucherDetail ADD CONSTRAINT DF_Detail_Shop_ID DEFAULT 0 FOR Shop_id ", null);
				}
				catch (Exception ex7)
				{
					ProjectData.SetProjectError(ex7);
					Exception ex8 = ex7;
					ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				throw ex10;
			}
		}
	}

	private void TransferConfigurationTablesData()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value = 0;
				frmPrgBar.lblMain.Text = "Copying tblDefDiscountShops";
				frmPrgBar.lblStatus.Text = "Copying tblDefDiscountShops";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				frmPrgBar.lblStatus.Text = "Copying tblDefDiscountShops";
				DataRow dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDiscountShops') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefDiscountShops on insert into CandelaTrainingMode.dbo.tblDefDiscountShops (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDiscountShops set identity_insert CandelaTrainingMode.dbo.tblDefDiscountShops off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tbldefTaxCodes";
				frmPrgBar.lblStatus.Text = "Copying tbldefTaxCodes";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefTaxCodes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefTaxCodes on insert into CandelaTrainingMode.dbo.tbldefTaxCodes (", dataRow[0]), ") select "), dataRow[0]), " from tbldefTaxCodes set identity_insert CandelaTrainingMode.dbo.tbldefTaxCodes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tbldefGroupPolicy";
				frmPrgBar.lblStatus.Text = "Copying tbldefGroupPolicy";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefGroupPolicy') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefGroupPolicy on insert into CandelaTrainingMode.dbo.tbldefGroupPolicy (", dataRow[0]), ") select "), dataRow[0]), " from tbldefGroupPolicy set identity_insert CandelaTrainingMode.dbo.tbldefGroupPolicy off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tbldefGroupPolicyDetail";
				frmPrgBar.lblStatus.Text = "Copying tbldefGroupPolicyDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefGroupPolicyDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefGroupPolicyDetail on insert into CandelaTrainingMode.dbo.tbldefGroupPolicyDetail (", dataRow[0]), ") select "), dataRow[0]), " from tbldefGroupPolicyDetail set identity_insert CandelaTrainingMode.dbo.tbldefGroupPolicyDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefBirthdayPolicy";
				frmPrgBar.lblStatus.Text = "Copying tblDefBirthdayPolicy";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefBirthdayPolicy') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefBirthdayPolicy on insert into CandelaTrainingMode.dbo.tblDefBirthdayPolicy (", dataRow[0]), ") select "), dataRow[0]), " from tblDefBirthdayPolicy set identity_insert CandelaTrainingMode.dbo.tblDefBirthdayPolicy off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefDiscountCustomerType";
				frmPrgBar.lblStatus.Text = "Copying tblDefDiscountCustomerType";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDiscountCustomerType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefDiscountCustomerType on insert into CandelaTrainingMode.dbo.tblDefDiscountCustomerType (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDiscountCustomerType set identity_insert CandelaTrainingMode.dbo.tblDefDiscountCustomerType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmembercomplaintstatus";
				frmPrgBar.lblStatus.Text = "Copying tblmembercomplaintstatus";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmembercomplaintstatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmembercomplaintstatus on insert into CandelaTrainingMode.dbo.tblmembercomplaintstatus (", dataRow[0]), ") select "), dataRow[0]), " from tblmembercomplaintstatus set identity_insert CandelaTrainingMode.dbo.tblmembercomplaintstatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						ModUtlGlobalFunctions.ShowErrorMessage(ex14.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblMemberCardStatus";
				frmPrgBar.lblStatus.Text = "Copying tblMemberCardStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberCardStatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblMemberCardStatus on insert into CandelaTrainingMode.dbo.tblMemberCardStatus (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberCardStatus set identity_insert CandelaTrainingMode.dbo.tblMemberCardStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						ModUtlGlobalFunctions.ShowErrorMessage(ex16.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefLoyaltyClubPromoPoints";
				frmPrgBar.lblStatus.Text = "Copying tblDefLoyaltyClubPromoPoints";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefLoyaltyClubPromoPoints') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefLoyaltyClubPromoPoints on insert into CandelaTrainingMode.dbo.tblDefLoyaltyClubPromoPoints (", dataRow[0]), ") select "), dataRow[0]), " from tblDefLoyaltyClubPromoPoints set identity_insert CandelaTrainingMode.dbo.tblDefLoyaltyClubPromoPoints off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						ModUtlGlobalFunctions.ShowErrorMessage(ex18.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefLoyaltyClubThershold";
				frmPrgBar.lblStatus.Text = "Copying tblDefLoyaltyClubThershold";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefLoyaltyClubThershold') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefLoyaltyClubThershold on insert into CandelaTrainingMode.dbo.tblDefLoyaltyClubThershold (", dataRow[0]), ") select "), dataRow[0]), " from tblDefLoyaltyClubThershold set identity_insert CandelaTrainingMode.dbo.tblDefLoyaltyClubThershold off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						ModUtlGlobalFunctions.ShowErrorMessage(ex20.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMemberTransType";
				frmPrgBar.lblStatus.Text = "Copying tblMemberTransType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberTransType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblMemberTransType on insert into CandelaTrainingMode.dbo.tblMemberTransType (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberTransType set identity_insert CandelaTrainingMode.dbo.tblMemberTransType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex21)
					{
						ProjectData.SetProjectError(ex21);
						Exception ex22 = ex21;
						ModUtlGlobalFunctions.ShowErrorMessage(ex22.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblShopServerInfo";
				frmPrgBar.lblStatus.Text = "Copying tblShopServerInfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopServerInfo') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblShopServerInfo on insert into CandelaTrainingMode.dbo.tblShopServerInfo (", dataRow[0]), ") select "), dataRow[0]), " from tblShopServerInfo set identity_insert CandelaTrainingMode.dbo.tblShopServerInfo off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex23)
					{
						ProjectData.SetProjectError(ex23);
						Exception ex24 = ex23;
						ModUtlGlobalFunctions.ShowErrorMessage(ex24.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblofflinePOSinfo";
				frmPrgBar.lblStatus.Text = "Copying tblofflinePOSinfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblofflinePOSinfo') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblofflinePOSinfo (", dataRow[0]), ") select "), dataRow[0]), " from tblofflinePOSinfo ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex25)
					{
						ProjectData.SetProjectError(ex25);
						Exception ex26 = ex25;
						ModUtlGlobalFunctions.ShowErrorMessage(ex26.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblTemplateProductBarcode";
				frmPrgBar.lblStatus.Text = "Copying tblTemplateProductBarcode";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTemplateProductBarcode') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblTemplateProductBarcode on insert into CandelaTrainingMode.dbo.tblTemplateProductBarcode (", dataRow[0]), ") select "), dataRow[0]), " from tblTemplateProductBarcode set identity_insert CandelaTrainingMode.dbo.tblTemplateProductBarcode off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex27)
					{
						ProjectData.SetProjectError(ex27);
						Exception ex28 = ex27;
						ModUtlGlobalFunctions.ShowErrorMessage(ex28.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblComputerList";
				frmPrgBar.lblStatus.Text = "Copying tblComputerList";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblComputerList') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblComputerList on insert into CandelaTrainingMode.dbo.tblComputerList (", dataRow[0]), ") select "), dataRow[0]), " from tblComputerList set identity_insert CandelaTrainingMode.dbo.tblComputerList off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex29)
					{
						ProjectData.SetProjectError(ex29);
						Exception ex30 = ex29;
						ModUtlGlobalFunctions.ShowErrorMessage(ex30.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCustomToolbar";
				frmPrgBar.lblStatus.Text = "Copying tblCustomToolbar";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCustomToolbar') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCustomToolbar on insert into CandelaTrainingMode.dbo.tblCustomToolbar (", dataRow[0]), ") select "), dataRow[0]), " from tblCustomToolbar set identity_insert CandelaTrainingMode.dbo.tblCustomToolbar off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex31)
					{
						ProjectData.SetProjectError(ex31);
						Exception ex32 = ex31;
						ModUtlGlobalFunctions.ShowErrorMessage(ex32.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboTableCollection";
				frmPrgBar.lblStatus.Text = "Copying cboTableCollection";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboTableCollection') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboTableCollection on insert into CandelaTrainingMode.dbo.cboTableCollection (", dataRow[0]), ") select "), dataRow[0]), " from cboTableCollection set identity_insert CandelaTrainingMode.dbo.cboTableCollection off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex33)
					{
						ProjectData.SetProjectError(ex33);
						Exception ex34 = ex33;
						ModUtlGlobalFunctions.ShowErrorMessage(ex34.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboMembershipStatus";
				frmPrgBar.lblStatus.Text = "Copying cboMembershipStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboMembershipStatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboMembershipStatus on insert into CandelaTrainingMode.dbo.cboMembershipStatus (", dataRow[0]), ") select "), dataRow[0]), " from cboMembershipStatus set identity_insert CandelaTrainingMode.dbo.cboMembershipStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex35)
					{
						ProjectData.SetProjectError(ex35);
						Exception ex36 = ex35;
						ModUtlGlobalFunctions.ShowErrorMessage(ex36.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductAcquireType";
				frmPrgBar.lblStatus.Text = "Copying cboProductAcquireType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductAcquireType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboProductAcquireType on insert into CandelaTrainingMode.dbo.cboProductAcquireType (", dataRow[0]), ") select "), dataRow[0]), " from cboProductAcquireType set identity_insert CandelaTrainingMode.dbo.cboProductAcquireType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex37)
					{
						ProjectData.SetProjectError(ex37);
						Exception ex38 = ex37;
						ModUtlGlobalFunctions.ShowErrorMessage(ex38.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductGender";
				frmPrgBar.lblStatus.Text = "Copying cboProductGender";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductGender') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboProductGender on insert into CandelaTrainingMode.dbo.cboProductGender (", dataRow[0]), ") select "), dataRow[0]), " from cboProductGender set identity_insert CandelaTrainingMode.dbo.cboProductGender off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex39)
					{
						ProjectData.SetProjectError(ex39);
						Exception ex40 = ex39;
						ModUtlGlobalFunctions.ShowErrorMessage(ex40.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductLifeType";
				frmPrgBar.lblStatus.Text = "Copying cboProductLifeType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductLifeType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboProductLifeType on insert into CandelaTrainingMode.dbo.cboProductLifeType (", dataRow[0]), ") select "), dataRow[0]), " from cboProductLifeType set identity_insert CandelaTrainingMode.dbo.cboProductLifeType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex41)
					{
						ProjectData.SetProjectError(ex41);
						Exception ex42 = ex41;
						ModUtlGlobalFunctions.ShowErrorMessage(ex42.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductManufacturedBy";
				frmPrgBar.lblStatus.Text = "Copying cboProductManufacturedBy";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductManufacturedBy') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboProductManufacturedBy on insert into CandelaTrainingMode.dbo.cboProductManufacturedBy (", dataRow[0]), ") select "), dataRow[0]), " from cboProductManufacturedBy set identity_insert CandelaTrainingMode.dbo.cboProductManufacturedBy off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex43)
					{
						ProjectData.SetProjectError(ex43);
						Exception ex44 = ex43;
						ModUtlGlobalFunctions.ShowErrorMessage(ex44.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboProductPurchaseType";
				frmPrgBar.lblStatus.Text = "Copying cboProductPurchaseType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboProductPurchaseType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboProductPurchaseType on insert into CandelaTrainingMode.dbo.cboProductPurchaseType (", dataRow[0]), ") select "), dataRow[0]), " from cboProductPurchaseType set identity_insert CandelaTrainingMode.dbo.cboProductPurchaseType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex45)
					{
						ProjectData.SetProjectError(ex45);
						Exception ex46 = ex45;
						ModUtlGlobalFunctions.ShowErrorMessage(ex46.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboSTRMode";
				frmPrgBar.lblStatus.Text = "Copying cboSTRMode";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboSTRMode') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboSTRMode on insert into CandelaTrainingMode.dbo.cboSTRMode (", dataRow[0]), ") select "), dataRow[0]), " from cboSTRMode set identity_insert CandelaTrainingMode.dbo.cboSTRMode off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex47)
					{
						ProjectData.SetProjectError(ex47);
						Exception ex48 = ex47;
						ModUtlGlobalFunctions.ShowErrorMessage(ex48.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboSTRStatus";
				frmPrgBar.lblStatus.Text = "Copying cboSTRStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboSTRStatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboSTRStatus on insert into CandelaTrainingMode.dbo.cboSTRStatus (", dataRow[0]), ") select "), dataRow[0]), " from cboSTRStatus set identity_insert CandelaTrainingMode.dbo.cboSTRStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex49)
					{
						ProjectData.SetProjectError(ex49);
						Exception ex50 = ex49;
						ModUtlGlobalFunctions.ShowErrorMessage(ex50.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboShopPriority";
				frmPrgBar.lblStatus.Text = "Copying cboShopPriority";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboShopPriority') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboShopPriority on insert into CandelaTrainingMode.dbo.cboShopPriority (", dataRow[0]), ") select "), dataRow[0]), " from cboShopPriority set identity_insert CandelaTrainingMode.dbo.cboShopPriority off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex51)
					{
						ProjectData.SetProjectError(ex51);
						Exception ex52 = ex51;
						ModUtlGlobalFunctions.ShowErrorMessage(ex52.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboShopType";
				frmPrgBar.lblStatus.Text = "Copying cboShopType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboShopType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboShopType on insert into CandelaTrainingMode.dbo.cboShopType (", dataRow[0]), ") select "), dataRow[0]), " from cboShopType set identity_insert CandelaTrainingMode.dbo.cboShopType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex53)
					{
						ProjectData.SetProjectError(ex53);
						Exception ex54 = ex53;
						ModUtlGlobalFunctions.ShowErrorMessage(ex54.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblReportTemplateMain";
				frmPrgBar.lblStatus.Text = "Copying tblReportTemplateMain";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblReportTemplateMain') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblReportTemplateMain on insert into CandelaTrainingMode.dbo.tblReportTemplateMain (", dataRow[0]), ") select "), dataRow[0]), " from tblReportTemplateMain set identity_insert CandelaTrainingMode.dbo.tblReportTemplateMain off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex55)
					{
						ProjectData.SetProjectError(ex55);
						Exception ex56 = ex55;
						ModUtlGlobalFunctions.ShowErrorMessage(ex56.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblReportTemplateDetail";
				frmPrgBar.lblStatus.Text = "Copying tblReportTemplateDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblReportTemplateDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblReportTemplateDetail on insert into CandelaTrainingMode.dbo.tblReportTemplateDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblReportTemplateDetail set identity_insert CandelaTrainingMode.dbo.tblReportTemplateDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex57)
					{
						ProjectData.SetProjectError(ex57);
						Exception ex58 = ex57;
						ModUtlGlobalFunctions.ShowErrorMessage(ex58.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblDefTemplate";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTemplate on insert into CandelaTrainingMode.dbo.tblDefTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTemplate set identity_insert CandelaTrainingMode.dbo.tblDefTemplate off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex59)
					{
						ProjectData.SetProjectError(ex59);
						Exception ex60 = ex59;
						ModUtlGlobalFunctions.ShowErrorMessage(ex60.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblReportsSchedule";
				frmPrgBar.lblStatus.Text = "Copying tblReportsSchedule";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblReportsSchedule') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblReportsSchedule on insert into CandelaTrainingMode.dbo.tblReportsSchedule (", dataRow[0]), ") select "), dataRow[0]), " from tblReportsSchedule set identity_insert CandelaTrainingMode.dbo.tblReportsSchedule off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex61)
					{
						ProjectData.SetProjectError(ex61);
						Exception ex62 = ex61;
						ModUtlGlobalFunctions.ShowErrorMessage(ex62.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductPriceShopBased";
				frmPrgBar.lblStatus.Text = "Copying tblDefProductPriceShopBased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductPriceShopBased') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProductPriceShopBased on insert into CandelaTrainingMode.dbo.tblDefProductPriceShopBased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductPriceShopBased set identity_insert CandelaTrainingMode.dbo.tblDefProductPriceShopBased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex63)
					{
						ProjectData.SetProjectError(ex63);
						Exception ex64 = ex63;
						ModUtlGlobalFunctions.ShowErrorMessage(ex64.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductPriceCustomerBased";
				frmPrgBar.lblStatus.Text = "Copying tblDefProductPriceCustomerBased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductPriceCustomerBased') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProductPriceCustomerBased on insert into CandelaTrainingMode.dbo.tblDefProductPriceCustomerBased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductPriceCustomerBased set identity_insert CandelaTrainingMode.dbo.tblDefProductPriceCustomerBased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex65)
					{
						ProjectData.SetProjectError(ex65);
						Exception ex66 = ex65;
						ModUtlGlobalFunctions.ShowErrorMessage(ex66.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductAssembly";
				frmPrgBar.lblStatus.Text = "Copying tblDefProductAssembly";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductAssembly') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProductAssembly on insert into CandelaTrainingMode.dbo.tblDefProductAssembly (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductAssembly set identity_insert CandelaTrainingMode.dbo.tblDefProductAssembly off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex67)
					{
						ProjectData.SetProjectError(ex67);
						Exception ex68 = ex67;
						ModUtlGlobalFunctions.ShowErrorMessage(ex68.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboBudgetPeriod";
				frmPrgBar.lblStatus.Text = "Copying cboBudgetPeriod";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboBudgetPeriod') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboBudgetPeriod on insert into CandelaTrainingMode.dbo.cboBudgetPeriod (", dataRow[0]), ") select "), dataRow[0]), " from cboBudgetPeriod set identity_insert CandelaTrainingMode.dbo.cboBudgetPeriod off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex69)
					{
						ProjectData.SetProjectError(ex69);
						Exception ex70 = ex69;
						ModUtlGlobalFunctions.ShowErrorMessage(ex70.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboDeliveryMedia";
				frmPrgBar.lblStatus.Text = "Copying cboDeliveryMedia";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDeliveryMedia') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboDeliveryMedia on insert into CandelaTrainingMode.dbo.cboDeliveryMedia (", dataRow[0]), ") select "), dataRow[0]), " from cboDeliveryMedia set identity_insert CandelaTrainingMode.dbo.cboDeliveryMedia off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex71)
					{
						ProjectData.SetProjectError(ex71);
						Exception ex72 = ex71;
						ModUtlGlobalFunctions.ShowErrorMessage(ex72.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboDiscountChargedTo";
				frmPrgBar.lblStatus.Text = "Copying cboDiscountChargedTo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDiscountChargedTo') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboDiscountChargedTo on insert into CandelaTrainingMode.dbo.cboDiscountChargedTo (", dataRow[0]), ") select "), dataRow[0]), " from cboDiscountChargedTo set identity_insert CandelaTrainingMode.dbo.cboDiscountChargedTo off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex73)
					{
						ProjectData.SetProjectError(ex73);
						Exception ex74 = ex73;
						ModUtlGlobalFunctions.ShowErrorMessage(ex74.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboDiscountDuration";
				frmPrgBar.lblStatus.Text = "Copying cboDiscountDuration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDiscountDuration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboDiscountDuration on insert into CandelaTrainingMode.dbo.cboDiscountDuration (", dataRow[0]), ") select "), dataRow[0]), " from cboDiscountDuration set identity_insert CandelaTrainingMode.dbo.cboDiscountDuration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex75)
					{
						ProjectData.SetProjectError(ex75);
						Exception ex76 = ex75;
						ModUtlGlobalFunctions.ShowErrorMessage(ex76.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboDispatchStatus";
				frmPrgBar.lblStatus.Text = "Copying cboDispatchStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDispatchStatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboDispatchStatus on insert into CandelaTrainingMode.dbo.cboDispatchStatus (", dataRow[0]), ") select "), dataRow[0]), " from cboDispatchStatus set identity_insert CandelaTrainingMode.dbo.cboDispatchStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex77)
					{
						ProjectData.SetProjectError(ex77);
						Exception ex78 = ex77;
						ModUtlGlobalFunctions.ShowErrorMessage(ex78.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRCMSConfiguration";
				frmPrgBar.lblStatus.Text = "Copying tblRCMSConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRCMSConfiguration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblRCMSConfiguration on insert into CandelaTrainingMode.dbo.tblRCMSConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblRCMSConfiguration set identity_insert CandelaTrainingMode.dbo.tblRCMSConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex79)
					{
						ProjectData.SetProjectError(ex79);
						Exception ex80 = ex79;
						ModUtlGlobalFunctions.ShowErrorMessage(ex80.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Updating RCMSConfiguration";
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "update CandelaTrainingMode.dbo.tblRcmsConfiguration set CandelaTrainingMode.dbo.tblRcmsConfiguration.config_value = 'false' where CandelaTrainingMode.dbo.tblRcmsConfiguration.config_name = 'sql_log_entry'", null);
				}
				catch (Exception ex81)
				{
					ProjectData.SetProjectError(ex81);
					Exception ex82 = ex81;
					ModUtlGlobalFunctions.ShowErrorMessage(ex82.Message);
					ProjectData.ClearProjectError();
				}
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "update CandelaTrainingMode.dbo.tblRcmsConfiguration set CandelaTrainingMode.dbo.tblRcmsConfiguration.config_value = '48A8190520F687F34AF9B03B66366C8B' where CandelaTrainingMode.dbo.tblRcmsConfiguration.config_name = 'EnableFBRIntegration'", null);
				}
				catch (Exception ex83)
				{
					ProjectData.SetProjectError(ex83);
					Exception ex84 = ex83;
					ModUtlGlobalFunctions.ShowErrorMessage(ex84.Message);
					ProjectData.ClearProjectError();
				}
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, "update CandelaTrainingMode.dbo.tblRcmsConfiguration set CandelaTrainingMode.dbo.tblRcmsConfiguration.config_value = 'false' where CandelaTrainingMode.dbo.tblRcmsConfiguration.config_name = 'WebStore DataLog'", null);
				}
				catch (Exception ex85)
				{
					ProjectData.SetProjectError(ex85);
					Exception ex86 = ex85;
					ModUtlGlobalFunctions.ShowErrorMessage(ex86.Message);
					ProjectData.ClearProjectError();
				}
				frmPrgBar.PB.Value++;
				frmPrgBar.lblMain.Text = "Copying tblwebstoresale";
				frmPrgBar.lblStatus.Text = "Copying tblwebstoresale";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblwebstoresale') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblwebstoresale on insert into CandelaTrainingMode.dbo.tblwebstoresale (", dataRow[0]), ") select "), dataRow[0]), " from tblwebstoresale set identity_insert CandelaTrainingMode.dbo.tblwebstoresale off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex87)
					{
						ProjectData.SetProjectError(ex87);
						Exception ex88 = ex87;
						ModUtlGlobalFunctions.ShowErrorMessage(ex88.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblConfigCreditCardMachine";
				frmPrgBar.lblStatus.Text = "Copying tblConfigCreditCardMachine";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblConfigCreditCardMachine') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblConfigCreditCardMachine (", dataRow[0]), ") select "), dataRow[0]), " from tblConfigCreditCardMachine ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex89)
					{
						ProjectData.SetProjectError(ex89);
						Exception ex90 = ex89;
						ModUtlGlobalFunctions.ShowErrorMessage(ex90.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefAccountHeads";
				frmPrgBar.lblStatus.Text = "Copying tblDefAccountHeads";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefAccountHeads') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefAccountHeads on insert into CandelaTrainingMode.dbo.tblDefAccountHeads (", dataRow[0]), ") select "), dataRow[0]), " from tblDefAccountHeads set identity_insert CandelaTrainingMode.dbo.tblDefAccountHeads off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex91)
					{
						ProjectData.SetProjectError(ex91);
						Exception ex92 = ex91;
						ModUtlGlobalFunctions.ShowErrorMessage(ex92.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefAgeGroups";
				frmPrgBar.lblStatus.Text = "Copying tblDefAgeGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefAgeGroups') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefAgeGroups on insert into CandelaTrainingMode.dbo.tblDefAgeGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblDefAgeGroups set identity_insert CandelaTrainingMode.dbo.tblDefAgeGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex93)
					{
						ProjectData.SetProjectError(ex93);
						Exception ex94 = ex93;
						ModUtlGlobalFunctions.ShowErrorMessage(ex94.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCalendarSeasons";
				frmPrgBar.lblStatus.Text = "Copying tblDefCalendarSeasons";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCalendarSeasons') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefCalendarSeasons on insert into CandelaTrainingMode.dbo.tblDefCalendarSeasons (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCalendarSeasons set identity_insert CandelaTrainingMode.dbo.tblDefCalendarSeasons off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex95)
					{
						ProjectData.SetProjectError(ex95);
						Exception ex96 = ex95;
						ModUtlGlobalFunctions.ShowErrorMessage(ex96.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCategory";
				frmPrgBar.lblStatus.Text = "Copying tblDefCategory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCategory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefCategory on insert into CandelaTrainingMode.dbo.tblDefCategory (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCategory set identity_insert CandelaTrainingMode.dbo.tblDefCategory off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex97)
					{
						ProjectData.SetProjectError(ex97);
						Exception ex98 = ex97;
						ModUtlGlobalFunctions.ShowErrorMessage(ex98.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefScreenCustomization";
				frmPrgBar.lblStatus.Text = "Copying tblDefScreenCustomization";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefScreenCustomization') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefScreenCustomization on insert into CandelaTrainingMode.dbo.tblDefScreenCustomization (", dataRow[0]), ") select "), dataRow[0]), " from tblDefScreenCustomization set identity_insert CandelaTrainingMode.dbo.tblDefScreenCustomization off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex99)
					{
						ProjectData.SetProjectError(ex99);
						Exception ex100 = ex99;
						ModUtlGlobalFunctions.ShowErrorMessage(ex100.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCities";
				frmPrgBar.lblStatus.Text = "Copying tblDefCities";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCities') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefCities on insert into CandelaTrainingMode.dbo.tblDefCities (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCities set identity_insert CandelaTrainingMode.dbo.tblDefCities off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex101)
					{
						ProjectData.SetProjectError(ex101);
						Exception ex102 = ex101;
						ModUtlGlobalFunctions.ShowErrorMessage(ex102.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefCustomerOrderCustomFields";
				frmPrgBar.lblStatus.Text = "Copying tbldefCustomerOrderCustomFields";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefCustomerOrderCustomFields') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefCustomerOrderCustomFields on insert into CandelaTrainingMode.dbo.tbldefCustomerOrderCustomFields (", dataRow[0]), ") select "), dataRow[0]), " from tbldefCustomerOrderCustomFields set identity_insert CandelaTrainingMode.dbo.tbldefCustomerOrderCustomFields off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex103)
					{
						ProjectData.SetProjectError(ex103);
						Exception ex104 = ex103;
						ModUtlGlobalFunctions.ShowErrorMessage(ex104.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblsalesSyncStatus";
				frmPrgBar.lblStatus.Text = "Copying tblsalesSyncStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsalesSyncStatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblsalesSyncStatus on insert into CandelaTrainingMode.dbo.tblsalesSyncStatus (", dataRow[0]), ") select "), dataRow[0]), " from tblsalesSyncStatus set identity_insert CandelaTrainingMode.dbo.tblsalesSyncStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex105)
					{
						ProjectData.SetProjectError(ex105);
						Exception ex106 = ex105;
						ModUtlGlobalFunctions.ShowErrorMessage(ex106.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblFBRsales";
				frmPrgBar.lblStatus.Text = "Copying tblFBRsales";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(max) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblFBRsales') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblFBRsales on insert into CandelaTrainingMode.dbo.tblFBRsales (", dataRow[0]), ") select "), dataRow[0]), " from tblFBRsales set identity_insert CandelaTrainingMode.dbo.tblFBRsales off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex107)
					{
						ProjectData.SetProjectError(ex107);
						Exception ex108 = ex107;
						ModUtlGlobalFunctions.ShowErrorMessage(ex108.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblFBRSalesLineitems";
				frmPrgBar.lblStatus.Text = "Copying tblFBRSalesLineitems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(max) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblFBRSalesLineitems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblFBRSalesLineitems (", dataRow[0]), ") select "), dataRow[0]), " from tblFBRSalesLineitems")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex109)
					{
						ProjectData.SetProjectError(ex109);
						Exception ex110 = ex109;
						ModUtlGlobalFunctions.ShowErrorMessage(ex110.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCityAreas";
				frmPrgBar.lblStatus.Text = "Copying tblDefCityAreas";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCityAreas') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefCityAreas on insert into CandelaTrainingMode.dbo.tblDefCityAreas (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCityAreas set identity_insert CandelaTrainingMode.dbo.tblDefCityAreas off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex111)
					{
						ProjectData.SetProjectError(ex111);
						Exception ex112 = ex111;
						ModUtlGlobalFunctions.ShowErrorMessage(ex112.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCombinitions";
				frmPrgBar.lblStatus.Text = "Copying tblDefCombinitions";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCombinitions') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefCombinitions on insert into CandelaTrainingMode.dbo.tblDefCombinitions (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCombinitions set identity_insert CandelaTrainingMode.dbo.tblDefCombinitions off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex113)
					{
						ProjectData.SetProjectError(ex113);
						Exception ex114 = ex113;
						ModUtlGlobalFunctions.ShowErrorMessage(ex114.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCreditCards";
				frmPrgBar.lblStatus.Text = "Copying tblDefCreditCards";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCreditCards') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefCreditCards on insert into CandelaTrainingMode.dbo.tblDefCreditCards (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCreditCards set identity_insert CandelaTrainingMode.dbo.tblDefCreditCards off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex115)
					{
						ProjectData.SetProjectError(ex115);
						Exception ex116 = ex115;
						ModUtlGlobalFunctions.ShowErrorMessage(ex116.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefDefects";
				frmPrgBar.lblStatus.Text = "Copying tblDefDefects";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDefects') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefDefects on insert into CandelaTrainingMode.dbo.tblDefDefects (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDefects set identity_insert CandelaTrainingMode.dbo.tblDefDefects off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex117)
					{
						ProjectData.SetProjectError(ex117);
						Exception ex118 = ex117;
						ModUtlGlobalFunctions.ShowErrorMessage(ex118.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefEmployeeType";
				frmPrgBar.lblStatus.Text = "Copying tblDefEmployeeType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefEmployeeType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefEmployeeType on insert into CandelaTrainingMode.dbo.tblDefEmployeeType (", dataRow[0]), ") select "), dataRow[0]), " from tblDefEmployeeType set identity_insert CandelaTrainingMode.dbo.tblDefEmployeeType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex119)
					{
						ProjectData.SetProjectError(ex119);
						Exception ex120 = ex119;
						ModUtlGlobalFunctions.ShowErrorMessage(ex120.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefLineItems";
				frmPrgBar.lblStatus.Text = "Copying tblDefLineItems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefLineItems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefLineItems on insert into CandelaTrainingMode.dbo.tblDefLineItems (", dataRow[0]), ") select "), dataRow[0]), " from tblDefLineItems set identity_insert CandelaTrainingMode.dbo.tblDefLineItems off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex121)
					{
						ProjectData.SetProjectError(ex121);
						Exception ex122 = ex121;
						ModUtlGlobalFunctions.ShowErrorMessage(ex122.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefLocations";
				frmPrgBar.lblStatus.Text = "Copying tblDefLocations";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefLocations') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefLocations on insert into CandelaTrainingMode.dbo.tblDefLocations (", dataRow[0]), ") select "), dataRow[0]), " from tblDefLocations set identity_insert CandelaTrainingMode.dbo.tblDefLocations off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex123)
					{
						ProjectData.SetProjectError(ex123);
						Exception ex124 = ex123;
						ModUtlGlobalFunctions.ShowErrorMessage(ex124.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefMembershipGroups";
				frmPrgBar.lblStatus.Text = "Copying tblDefMembershipGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefMembershipGroups') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefMembershipGroups on insert into CandelaTrainingMode.dbo.tblDefMembershipGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblDefMembershipGroups set identity_insert CandelaTrainingMode.dbo.tblDefMembershipGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex125)
					{
						ProjectData.SetProjectError(ex125);
						Exception ex126 = ex125;
						ModUtlGlobalFunctions.ShowErrorMessage(ex126.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefMemberTypes";
				frmPrgBar.lblStatus.Text = "Copying tblDefMemberTypes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefMemberTypes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefMemberTypes on insert into CandelaTrainingMode.dbo.tblDefMemberTypes (", dataRow[0]), ") select "), dataRow[0]), " from tblDefMemberTypes set identity_insert CandelaTrainingMode.dbo.tblDefMemberTypes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex127)
					{
						ProjectData.SetProjectError(ex127);
						Exception ex128 = ex127;
						ModUtlGlobalFunctions.ShowErrorMessage(ex128.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefOrderAttributes";
				frmPrgBar.lblStatus.Text = "Copying tblDefOrderAttributes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefOrderAttributes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefOrderAttributes on insert into CandelaTrainingMode.dbo.tblDefOrderAttributes (", dataRow[0]), ") select "), dataRow[0]), " from tblDefOrderAttributes set identity_insert CandelaTrainingMode.dbo.tblDefOrderAttributes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex129)
					{
						ProjectData.SetProjectError(ex129);
						Exception ex130 = ex129;
						ModUtlGlobalFunctions.ShowErrorMessage(ex130.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefPackagingCodes";
				frmPrgBar.lblStatus.Text = "Copying tblDefPackagingCodes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefPackagingCodes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefPackagingCodes on insert into CandelaTrainingMode.dbo.tblDefPackagingCodes (", dataRow[0]), ") select "), dataRow[0]), " from tblDefPackagingCodes set identity_insert CandelaTrainingMode.dbo.tblDefPackagingCodes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex131)
					{
						ProjectData.SetProjectError(ex131);
						Exception ex132 = ex131;
						ModUtlGlobalFunctions.ShowErrorMessage(ex132.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProdInvTemplateDetails";
				frmPrgBar.lblStatus.Text = "Copying tblDefProdInvTemplateDetails";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProdInvTemplateDetails') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProdInvTemplateDetails on insert into CandelaTrainingMode.dbo.tblDefProdInvTemplateDetails (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProdInvTemplateDetails set identity_insert CandelaTrainingMode.dbo.tblDefProdInvTemplateDetails off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex133)
					{
						ProjectData.SetProjectError(ex133);
						Exception ex134 = ex133;
						ModUtlGlobalFunctions.ShowErrorMessage(ex134.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductGroups";
				frmPrgBar.lblStatus.Text = "Copying tblDefProductGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductGroups') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProductGroups on insert into CandelaTrainingMode.dbo.tblDefProductGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductGroups set identity_insert CandelaTrainingMode.dbo.tblDefProductGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex135)
					{
						ProjectData.SetProjectError(ex135);
						Exception ex136 = ex135;
						ModUtlGlobalFunctions.ShowErrorMessage(ex136.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductInvLevelNBlock";
				frmPrgBar.lblStatus.Text = "Copying tblDefProductInvLevelNBlock";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductInvLevelNBlock') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProductInvLevelNBlock on insert into CandelaTrainingMode.dbo.tblDefProductInvLevelNBlock (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductInvLevelNBlock set identity_insert CandelaTrainingMode.dbo.tblDefProductInvLevelNBlock off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex137)
					{
						ProjectData.SetProjectError(ex137);
						Exception ex138 = ex137;
						ModUtlGlobalFunctions.ShowErrorMessage(ex138.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductsDefaultValues";
				frmPrgBar.lblStatus.Text = "Copying tblDefProductsDefaultValues";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductsDefaultValues') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProductsDefaultValues on insert into CandelaTrainingMode.dbo.tblDefProductsDefaultValues (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductsDefaultValues set identity_insert CandelaTrainingMode.dbo.tblDefProductsDefaultValues off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex139)
					{
						ProjectData.SetProjectError(ex139);
						Exception ex140 = ex139;
						ModUtlGlobalFunctions.ShowErrorMessage(ex140.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefProductValueAdditionBy";
				frmPrgBar.lblStatus.Text = "Copying tblDefProductValueAdditionBy";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductValueAdditionBy') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProductValueAdditionBy on insert into CandelaTrainingMode.dbo.tblDefProductValueAdditionBy (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductValueAdditionBy set identity_insert CandelaTrainingMode.dbo.tblDefProductValueAdditionBy off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex141)
					{
						ProjectData.SetProjectError(ex141);
						Exception ex142 = ex141;
						ModUtlGlobalFunctions.ShowErrorMessage(ex142.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefSeasons";
				frmPrgBar.lblStatus.Text = "Copying tblDefSeasons";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefSeasons') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefSeasons on insert into CandelaTrainingMode.dbo.tblDefSeasons (", dataRow[0]), ") select "), dataRow[0]), " from tblDefSeasons set identity_insert CandelaTrainingMode.dbo.tblDefSeasons off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex143)
					{
						ProjectData.SetProjectError(ex143);
						Exception ex144 = ex143;
						ModUtlGlobalFunctions.ShowErrorMessage(ex144.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopCommissionSharing";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopCommissionSharing";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopCommissionSharing') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopCommissionSharing on insert into CandelaTrainingMode.dbo.tblDefShopCommissionSharing (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopCommissionSharing set identity_insert CandelaTrainingMode.dbo.tblDefShopCommissionSharing off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex145)
					{
						ProjectData.SetProjectError(ex145);
						Exception ex146 = ex145;
						ModUtlGlobalFunctions.ShowErrorMessage(ex146.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopCreditCards";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopCreditCards";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopCreditCards') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopCreditCards on insert into CandelaTrainingMode.dbo.tblDefShopCreditCards (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopCreditCards set identity_insert CandelaTrainingMode.dbo.tblDefShopCreditCards off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex147)
					{
						ProjectData.SetProjectError(ex147);
						Exception ex148 = ex147;
						ModUtlGlobalFunctions.ShowErrorMessage(ex148.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopEmployees";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopEmployees";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopEmployees') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopEmployees on insert into CandelaTrainingMode.dbo.tblDefShopEmployees (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopEmployees set identity_insert CandelaTrainingMode.dbo.tblDefShopEmployees off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex149)
					{
						ProjectData.SetProjectError(ex149);
						Exception ex150 = ex149;
						ModUtlGlobalFunctions.ShowErrorMessage(ex150.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblEmployeeLicenseInfo";
				frmPrgBar.lblStatus.Text = "Copying tblEmployeeLicenseInfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblEmployeeLicenseInfo') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblEmployeeLicenseInfo on insert into CandelaTrainingMode.dbo.tblEmployeeLicenseInfo (", dataRow[0]), ") select "), dataRow[0]), " from tblEmployeeLicenseInfo set identity_insert CandelaTrainingMode.dbo.tblEmployeeLicenseInfo off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex151)
					{
						ProjectData.SetProjectError(ex151);
						Exception ex152 = ex151;
						ModUtlGlobalFunctions.ShowErrorMessage(ex152.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopExpenseSharing";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopExpenseSharing";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopExpenseSharing') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopExpenseSharing on insert into CandelaTrainingMode.dbo.tblDefShopExpenseSharing (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopExpenseSharing set identity_insert CandelaTrainingMode.dbo.tblDefShopExpenseSharing off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex153)
					{
						ProjectData.SetProjectError(ex153);
						Exception ex154 = ex153;
						ModUtlGlobalFunctions.ShowErrorMessage(ex154.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopGroups";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopGroups') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopGroups on insert into CandelaTrainingMode.dbo.tblDefShopGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopGroups set identity_insert CandelaTrainingMode.dbo.tblDefShopGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex155)
					{
						ProjectData.SetProjectError(ex155);
						Exception ex156 = ex155;
						ModUtlGlobalFunctions.ShowErrorMessage(ex156.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopPriorityTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopPriorityTemplate";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopPriorityTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopPriorityTemplate on insert into CandelaTrainingMode.dbo.tblDefShopPriorityTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopPriorityTemplate set identity_insert CandelaTrainingMode.dbo.tblDefShopPriorityTemplate off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex157)
					{
						ProjectData.SetProjectError(ex157);
						Exception ex158 = ex157;
						ModUtlGlobalFunctions.ShowErrorMessage(ex158.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopProductLocations";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopProductLocations";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopProductLocations') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopProductLocations on insert into CandelaTrainingMode.dbo.tblDefShopProductLocations (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopProductLocations set identity_insert CandelaTrainingMode.dbo.tblDefShopProductLocations off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex159)
					{
						ProjectData.SetProjectError(ex159);
						Exception ex160 = ex159;
						ModUtlGlobalFunctions.ShowErrorMessage(ex160.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShops";
				frmPrgBar.lblStatus.Text = "Copying tblDefShops";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShops') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShops on insert into CandelaTrainingMode.dbo.tblDefShops (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShops set identity_insert CandelaTrainingMode.dbo.tblDefShops off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex161)
					{
						ProjectData.SetProjectError(ex161);
						Exception ex162 = ex161;
						ModUtlGlobalFunctions.ShowErrorMessage(ex162.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PB.Maximum++;
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine("Update CandelaTrainingMode.dbo.tbldefshops set IsReplecatedShop = 0  ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex163)
					{
						ProjectData.SetProjectError(ex163);
						Exception ex164 = ex163;
						ModUtlGlobalFunctions.ShowErrorMessage(ex164.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopSeasons";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopSeasons";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopSeasons') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopSeasons on insert into CandelaTrainingMode.dbo.tblDefShopSeasons (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopSeasons set identity_insert CandelaTrainingMode.dbo.tblDefShopSeasons off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex165)
					{
						ProjectData.SetProjectError(ex165);
						Exception ex166 = ex165;
						ModUtlGlobalFunctions.ShowErrorMessage(ex166.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefSizes";
				frmPrgBar.lblStatus.Text = "Copying tblDefSizes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefSizes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefSizes on insert into CandelaTrainingMode.dbo.tblDefSizes (", dataRow[0]), ") select "), dataRow[0]), " from tblDefSizes set identity_insert CandelaTrainingMode.dbo.tblDefSizes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex167)
					{
						ProjectData.SetProjectError(ex167);
						Exception ex168 = ex167;
						ModUtlGlobalFunctions.ShowErrorMessage(ex168.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefSuppliers";
				frmPrgBar.lblStatus.Text = "Copying tblDefSuppliers";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefSuppliers') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefSuppliers on insert into CandelaTrainingMode.dbo.tblDefSuppliers (", dataRow[0]), ") select "), dataRow[0]), " from tblDefSuppliers set identity_insert CandelaTrainingMode.dbo.tblDefSuppliers off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex169)
					{
						ProjectData.SetProjectError(ex169);
						Exception ex170 = ex169;
						ModUtlGlobalFunctions.ShowErrorMessage(ex170.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSuppPaymentType";
				frmPrgBar.lblStatus.Text = "Copying tblSuppPaymentType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSuppPaymentType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSuppPaymentType on insert into CandelaTrainingMode.dbo.tblSuppPaymentType (", dataRow[0]), ") select "), dataRow[0]), " from tblSuppPaymentType set identity_insert CandelaTrainingMode.dbo.tblSuppPaymentType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex171)
					{
						ProjectData.SetProjectError(ex171);
						Exception ex172 = ex171;
						ModUtlGlobalFunctions.ShowErrorMessage(ex172.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefWastages";
				frmPrgBar.lblStatus.Text = "Copying tblDefWastages";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefWastages') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefWastages on insert into CandelaTrainingMode.dbo.tblDefWastages (", dataRow[0]), ") select "), dataRow[0]), " from tblDefWastages set identity_insert CandelaTrainingMode.dbo.tblDefWastages off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex173)
					{
						ProjectData.SetProjectError(ex173);
						Exception ex174 = ex173;
						ModUtlGlobalFunctions.ShowErrorMessage(ex174.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblLanguageBasedControls";
				frmPrgBar.lblStatus.Text = "Copying tblLanguageBasedControls";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblLanguageBasedControls') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblLanguageBasedControls on insert into CandelaTrainingMode.dbo.tblLanguageBasedControls (", dataRow[0]), ") select "), dataRow[0]), " from tblLanguageBasedControls set identity_insert CandelaTrainingMode.dbo.tblLanguageBasedControls off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex175)
					{
						ProjectData.SetProjectError(ex175);
						Exception ex176 = ex175;
						ModUtlGlobalFunctions.ShowErrorMessage(ex176.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMemberInfo";
				frmPrgBar.lblStatus.Text = "Copying tblMemberInfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberInfo') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblMemberInfo (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberInfo ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex177)
					{
						ProjectData.SetProjectError(ex177);
						Exception ex178 = ex177;
						ModUtlGlobalFunctions.ShowErrorMessage(ex178.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMushroomCommon";
				frmPrgBar.lblStatus.Text = "Copying tblMushroomCommon";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMushroomCommon') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblMushroomCommon on insert into CandelaTrainingMode.dbo.tblMushroomCommon (", dataRow[0]), ") select "), dataRow[0]), " from tblMushroomCommon set identity_insert CandelaTrainingMode.dbo.tblMushroomCommon off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
						strSQL = new StringBuilder();
						strSQL.AppendLine("set identity_insert CandelaTrainingMode.dbo.tblMushroomCommon on update CandelaTrainingMode.dbo.tblMushroomCommon set replication_status=0 where 1=1 set identity_insert CandelaTrainingMode.dbo.tblMushroomCommon off");
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex179)
					{
						ProjectData.SetProjectError(ex179);
						Exception ex180 = ex179;
						ModUtlGlobalFunctions.ShowErrorMessage(ex180.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblPaymentType";
				frmPrgBar.lblStatus.Text = "Copying tblPaymentType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPaymentType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblPaymentType on insert into CandelaTrainingMode.dbo.tblPaymentType (", dataRow[0]), ") select "), dataRow[0]), " from tblPaymentType set identity_insert CandelaTrainingMode.dbo.tblPaymentType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex181)
					{
						ProjectData.SetProjectError(ex181);
						Exception ex182 = ex181;
						ModUtlGlobalFunctions.ShowErrorMessage(ex182.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblProductSeasonFitness";
				frmPrgBar.lblStatus.Text = "Copying tblProductSeasonFitness";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductSeasonFitness') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblProductSeasonFitness on insert into CandelaTrainingMode.dbo.tblProductSeasonFitness (", dataRow[0]), ") select "), dataRow[0]), " from tblProductSeasonFitness set identity_insert CandelaTrainingMode.dbo.tblProductSeasonFitness off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex183)
					{
						ProjectData.SetProjectError(ex183);
						Exception ex184 = ex183;
						ModUtlGlobalFunctions.ShowErrorMessage(ex184.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityGroupShops";
				frmPrgBar.lblStatus.Text = "Copying tblSecurityGroupShops";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityGroupShops') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSecurityGroupShops on insert into CandelaTrainingMode.dbo.tblSecurityGroupShops (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityGroupShops set identity_insert CandelaTrainingMode.dbo.tblSecurityGroupShops off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex185)
					{
						ProjectData.SetProjectError(ex185);
						Exception ex186 = ex185;
						ModUtlGlobalFunctions.ShowErrorMessage(ex186.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityGroupLineItems";
				frmPrgBar.lblStatus.Text = "Copying tblSecurityGroupLineItems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityGroupLineItems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSecurityGroupLineItems on insert into CandelaTrainingMode.dbo.tblSecurityGroupLineItems (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityGroupLineItems set identity_insert CandelaTrainingMode.dbo.tblSecurityGroupLineItems off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex187)
					{
						ProjectData.SetProjectError(ex187);
						Exception ex188 = ex187;
						ModUtlGlobalFunctions.ShowErrorMessage(ex188.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityGroupLineItems";
				frmPrgBar.lblStatus.Text = "Copying tblSecurityGroupLineItems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityGroupLineItems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSecurityGroupLineItems on insert into CandelaTrainingMode.dbo.tblSecurityGroupLineItems (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityGroupLineItems set identity_insert CandelaTrainingMode.dbo.tblSecurityGroupLineItems off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex189)
					{
						ProjectData.SetProjectError(ex189);
						Exception ex190 = ex189;
						ModUtlGlobalFunctions.ShowErrorMessage(ex190.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityForm";
				frmPrgBar.lblStatus.Text = "Copying tblSecurityForm";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityForm') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSecurityForm on insert into CandelaTrainingMode.dbo.tblSecurityForm (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityForm set identity_insert CandelaTrainingMode.dbo.tblSecurityForm off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex191)
					{
						ProjectData.SetProjectError(ex191);
						Exception ex192 = ex191;
						ModUtlGlobalFunctions.ShowErrorMessage(ex192.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityFormControl";
				frmPrgBar.lblStatus.Text = "Copying tblSecurityFormControl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityFormControl') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSecurityFormControl on insert into CandelaTrainingMode.dbo.tblSecurityFormControl (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityFormControl set identity_insert CandelaTrainingMode.dbo.tblSecurityFormControl off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex193)
					{
						ProjectData.SetProjectError(ex193);
						Exception ex194 = ex193;
						ModUtlGlobalFunctions.ShowErrorMessage(ex194.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityGroup";
				frmPrgBar.lblStatus.Text = "Copying tblSecurityGroup";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityGroup') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSecurityGroup on insert into CandelaTrainingMode.dbo.tblSecurityGroup (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityGroup set identity_insert CandelaTrainingMode.dbo.tblSecurityGroup off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex195)
					{
						ProjectData.SetProjectError(ex195);
						Exception ex196 = ex195;
						ModUtlGlobalFunctions.ShowErrorMessage(ex196.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying TblSecurityUser";
				frmPrgBar.lblStatus.Text = "Copying TblSecurityUser";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.TblSecurityUser') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.TblSecurityUser on insert into CandelaTrainingMode.dbo.TblSecurityUser (", dataRow[0]), ") select "), dataRow[0]), " from TblSecurityUser set identity_insert CandelaTrainingMode.dbo.TblSecurityUser off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex197)
					{
						ProjectData.SetProjectError(ex197);
						Exception ex198 = ex197;
						ModUtlGlobalFunctions.ShowErrorMessage(ex198.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSecurityControlRight";
				frmPrgBar.lblStatus.Text = "Copying tblSecurityControlRight";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSecurityControlRight') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSecurityControlRight on insert into CandelaTrainingMode.dbo.tblSecurityControlRight (", dataRow[0]), ") select "), dataRow[0]), " from tblSecurityControlRight set identity_insert CandelaTrainingMode.dbo.tblSecurityControlRight off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex199)
					{
						ProjectData.SetProjectError(ex199);
						Exception ex200 = ex199;
						ModUtlGlobalFunctions.ShowErrorMessage(ex200.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblShopConfiguration";
				frmPrgBar.lblStatus.Text = "Copying tblShopConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopConfiguration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblShopConfiguration on insert into CandelaTrainingMode.dbo.tblShopConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblShopConfiguration set identity_insert CandelaTrainingMode.dbo.tblShopConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex201)
					{
						ProjectData.SetProjectError(ex201);
						Exception ex202 = ex201;
						ModUtlGlobalFunctions.ShowErrorMessage(ex202.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSupplierPayments";
				frmPrgBar.lblStatus.Text = "Copying tblSupplierPayments";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSupplierPayments') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSupplierPayments on insert into CandelaTrainingMode.dbo.tblSupplierPayments (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierPayments set identity_insert CandelaTrainingMode.dbo.tblSupplierPayments off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex203)
					{
						ProjectData.SetProjectError(ex203);
						Exception ex204 = ex203;
						ModUtlGlobalFunctions.ShowErrorMessage(ex204.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSerializedInventory";
				frmPrgBar.lblStatus.Text = "Copying tblSerializedInventory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSerializedInventory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSerializedInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblSerializedInventory ")));
					strSQL.AppendLine(" where BatchNo in  (Select batch_no from CandelaTrainingMode.dbo.tblsupplierinvoice) And ShopID in (Select shop_id from CandelaTrainingMode.dbo.tblsupplierinvoice)");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex205)
					{
						ProjectData.SetProjectError(ex205);
						Exception ex206 = ex205;
						ModUtlGlobalFunctions.ShowErrorMessage(ex206.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblmemberclosing";
				frmPrgBar.lblStatus.Text = "Copying tblmemberclosing";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmemberclosing') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblmemberclosing (", dataRow[0]), ") select "), dataRow[0]), " from tblmemberclosing ")));
					strSQL.AppendLine(" where closing_date >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex207)
					{
						ProjectData.SetProjectError(ex207);
						Exception ex208 = ex207;
						ModUtlGlobalFunctions.ShowErrorMessage(ex208.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMemberReceipts";
				frmPrgBar.lblStatus.Text = "Copying tblMemberReceipts";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberReceipts') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblMemberReceipts (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberReceipts ")));
					strSQL.AppendLine(" where transaction_date >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex209)
					{
						ProjectData.SetProjectError(ex209);
						Exception ex210 = ex209;
						ModUtlGlobalFunctions.ShowErrorMessage(ex210.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopArea";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopArea";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopArea') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopArea on insert into CandelaTrainingMode.dbo.tblDefShopArea (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopArea set identity_insert CandelaTrainingMode.dbo.tblDefShopArea off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex211)
					{
						ProjectData.SetProjectError(ex211);
						Exception ex212 = ex211;
						ModUtlGlobalFunctions.ShowErrorMessage(ex212.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSMSConfiguration";
				frmPrgBar.lblStatus.Text = "Copying tblSMSConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSMSConfiguration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSMSConfiguration on insert into CandelaTrainingMode.dbo.tblSMSConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblSMSConfiguration set identity_insert CandelaTrainingMode.dbo.tblSMSConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex213)
					{
						ProjectData.SetProjectError(ex213);
						Exception ex214 = ex213;
						ModUtlGlobalFunctions.ShowErrorMessage(ex214.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopDepartment";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopDepartment";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopDepartment') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopDepartment on insert into CandelaTrainingMode.dbo.tblDefShopDepartment (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopDepartment set identity_insert CandelaTrainingMode.dbo.tblDefShopDepartment off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex215)
					{
						ProjectData.SetProjectError(ex215);
						Exception ex216 = ex215;
						ModUtlGlobalFunctions.ShowErrorMessage(ex216.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblAllowShopstoSearchProducts";
				frmPrgBar.lblStatus.Text = "Copying tblAllowShopstoSearchProducts";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblAllowShopstoSearchProducts') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblAllowShopstoSearchProducts on insert into CandelaTrainingMode.dbo.tblAllowShopstoSearchProducts (", dataRow[0]), ") select "), dataRow[0]), " from tblAllowShopstoSearchProducts set identity_insert CandelaTrainingMode.dbo.tblAllowShopstoSearchProducts off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex217)
					{
						ProjectData.SetProjectError(ex217);
						Exception ex218 = ex217;
						ModUtlGlobalFunctions.ShowErrorMessage(ex218.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblListOfReplicatedTables";
				frmPrgBar.lblStatus.Text = "Copying tblListOfReplicatedTables";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblListOfReplicatedTables') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblListOfReplicatedTables on insert into CandelaTrainingMode.dbo.tblListOfReplicatedTables (", dataRow[0]), ") select "), dataRow[0]), " from tblListOfReplicatedTables where 1=2 set identity_insert CandelaTrainingMode.dbo.tblListOfReplicatedTables off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex219)
					{
						ProjectData.SetProjectError(ex219);
						Exception ex220 = ex219;
						ModUtlGlobalFunctions.ShowErrorMessage(ex220.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefProductAlternateBarcode";
				frmPrgBar.lblStatus.Text = "Copying tbldefProductAlternateBarcode";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefProductAlternateBarcode') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefProductAlternateBarcode on insert into CandelaTrainingMode.dbo.tbldefProductAlternateBarcode (", dataRow[0]), ") select "), dataRow[0]), " from tbldefProductAlternateBarcode set identity_insert CandelaTrainingMode.dbo.tbldefProductAlternateBarcode off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex221)
					{
						ProjectData.SetProjectError(ex221);
						Exception ex222 = ex221;
						ModUtlGlobalFunctions.ShowErrorMessage(ex222.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblLineItemShopBasedInventoryConfiguration";
				frmPrgBar.lblStatus.Text = "Copying tblLineItemShopBasedInventoryConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblLineItemShopBasedInventoryConfiguration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblLineItemShopBasedInventoryConfiguration on insert into CandelaTrainingMode.dbo.tblLineItemShopBasedInventoryConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblLineItemShopBasedInventoryConfiguration set identity_insert CandelaTrainingMode.dbo.tblLineItemShopBasedInventoryConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex223)
					{
						ProjectData.SetProjectError(ex223);
						Exception ex224 = ex223;
						ModUtlGlobalFunctions.ShowErrorMessage(ex224.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblNeoDynamicBCTemplates";
				frmPrgBar.lblStatus.Text = "Copying tblNeoDynamicBCTemplates";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblNeoDynamicBCTemplates') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblNeoDynamicBCTemplates on insert into CandelaTrainingMode.dbo.tblNeoDynamicBCTemplates (", dataRow[0]), ") select "), dataRow[0]), " from tblNeoDynamicBCTemplates set identity_insert CandelaTrainingMode.dbo.tblNeoDynamicBCTemplates off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex225)
					{
						ProjectData.SetProjectError(ex225);
						Exception ex226 = ex225;
						ModUtlGlobalFunctions.ShowErrorMessage(ex226.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefProductAlternateBarcodePrice";
				frmPrgBar.lblStatus.Text = "Copying tbldefProductAlternateBarcodePrice";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefProductAlternateBarcodePrice') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefProductAlternateBarcodePrice on insert into CandelaTrainingMode.dbo.tbldefProductAlternateBarcodePrice (", dataRow[0]), ") select "), dataRow[0]), " from tbldefProductAlternateBarcodePrice set identity_insert CandelaTrainingMode.dbo.tbldefProductAlternateBarcodePrice off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex227)
					{
						ProjectData.SetProjectError(ex227);
						Exception ex228 = ex227;
						ModUtlGlobalFunctions.ShowErrorMessage(ex228.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblShopVoucherGeneration";
				frmPrgBar.lblStatus.Text = "Copying tblShopVoucherGeneration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopVoucherGeneration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" set identity_insert CandelaTrainingMode.dbo.tblShopVoucherGeneration on insert into CandelaTrainingMode.dbo.tblShopVoucherGeneration (", dataRow[0]), ") select "), dataRow[0]), " from tblShopVoucherGeneration ")));
					strSQL.AppendLine("  where 1=1 and  convert(datetime, convert(varchar , left(Voucher_Date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblShopVoucherGeneration off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex229)
					{
						ProjectData.SetProjectError(ex229);
						Exception ex230 = ex229;
						ModUtlGlobalFunctions.ShowErrorMessage(ex230.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblpurchasevoucherposted";
				frmPrgBar.lblStatus.Text = "Copying tblpurchasevoucherposted";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblpurchasevoucherposted') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblpurchasevoucherposted on insert into CandelaTrainingMode.dbo.tblpurchasevoucherposted (", dataRow[0]), ") select "), dataRow[0]), " from tblpurchasevoucherposted  ")));
					strSQL.AppendLine("  where 1=1 and  convert(datetime, convert(varchar , left(Voucher_Date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblpurchasevoucherposted off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex231)
					{
						ProjectData.SetProjectError(ex231);
						Exception ex232 = ex231;
						ModUtlGlobalFunctions.ShowErrorMessage(ex232.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblAccountShopBAB";
				frmPrgBar.lblStatus.Text = "Copying tblAccountShopBAB";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblAccountShopBAB') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblAccountShopBAB on  insert into CandelaTrainingMode.dbo.tblAccountShopBAB (", dataRow[0]), ") select "), dataRow[0]), " from tblAccountShopBAB set identity_insert CandelaTrainingMode.dbo.tblAccountShopBAB off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex233)
					{
						ProjectData.SetProjectError(ex233);
						Exception ex234 = ex233;
						ModUtlGlobalFunctions.ShowErrorMessage(ex234.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefCurrency";
				frmPrgBar.lblStatus.Text = "Copying tblDefCurrency";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCurrency') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefCurrency on  insert into CandelaTrainingMode.dbo.tblDefCurrency (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCurrency set identity_insert CandelaTrainingMode.dbo.tblDefCurrency off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex235)
					{
						ProjectData.SetProjectError(ex235);
						Exception ex236 = ex235;
						ModUtlGlobalFunctions.ShowErrorMessage(ex236.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblCurrencyRates";
				frmPrgBar.lblStatus.Text = "Copying tblCurrencyRates";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCurrencyRates') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCurrencyRates on  insert into CandelaTrainingMode.dbo.tblCurrencyRates (", dataRow[0]), ") select "), dataRow[0]), " from tblCurrencyRates set identity_insert CandelaTrainingMode.dbo.tblCurrencyRates off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex237)
					{
						ProjectData.SetProjectError(ex237);
						Exception ex238 = ex237;
						ModUtlGlobalFunctions.ShowErrorMessage(ex238.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblListofConfigurationTables";
				frmPrgBar.lblStatus.Text = "Copying tblListofConfigurationTables";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblListofConfigurationTables') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblListofConfigurationTables on  insert into CandelaTrainingMode.dbo.tblListofConfigurationTables (", dataRow[0]), ") select "), dataRow[0]), " from tblListofConfigurationTables where 1=1 set identity_insert CandelaTrainingMode.dbo.tblListofConfigurationTables off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex239)
					{
						ProjectData.SetProjectError(ex239);
						Exception ex240 = ex239;
						ModUtlGlobalFunctions.ShowErrorMessage(ex240.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblCustomerEmployee";
				frmPrgBar.lblStatus.Text = "Copying tblCustomerEmployee";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCustomerEmployee') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCustomerEmployee on  insert into CandelaTrainingMode.dbo.tblCustomerEmployee (", dataRow[0]), ") select "), dataRow[0]), " from tblCustomerEmployee  set identity_insert CandelaTrainingMode.dbo.tblCustomerEmployee off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex241)
					{
						ProjectData.SetProjectError(ex241);
						Exception ex242 = ex241;
						ModUtlGlobalFunctions.ShowErrorMessage(ex242.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblTables";
				frmPrgBar.lblStatus.Text = "Copying tblTables";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTables') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblTables  on  insert into CandelaTrainingMode.dbo.tblTables  (", dataRow[0]), ") select "), dataRow[0]), " from tblTables   set identity_insert CandelaTrainingMode.dbo.tblTables  off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex243)
					{
						ProjectData.SetProjectError(ex243);
						Exception ex244 = ex243;
						ModUtlGlobalFunctions.ShowErrorMessage(ex244.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblTableGroups";
				frmPrgBar.lblStatus.Text = "Copying tblTableGroups";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTableGroups') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblTableGroups  on  insert into CandelaTrainingMode.dbo.tblTableGroups  (", dataRow[0]), ") select "), dataRow[0]), " from tblTableGroups   set identity_insert CandelaTrainingMode.dbo.tblTableGroups  off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex245)
					{
						ProjectData.SetProjectError(ex245);
						Exception ex246 = ex245;
						ModUtlGlobalFunctions.ShowErrorMessage(ex246.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefKitchens";
				frmPrgBar.lblStatus.Text = "Copying tblDefKitchens";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefKitchens') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefKitchens  on  insert into CandelaTrainingMode.dbo.tblDefKitchens   (", dataRow[0]), ") select "), dataRow[0]), " from tblDefKitchens    set identity_insert CandelaTrainingMode.dbo.tblDefKitchens   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex247)
					{
						ProjectData.SetProjectError(ex247);
						Exception ex248 = ex247;
						ModUtlGlobalFunctions.ShowErrorMessage(ex248.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefKitchenItems";
				frmPrgBar.lblStatus.Text = "Copying tblDefKitchenItems";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefKitchenItems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefKitchenItems  on  insert into CandelaTrainingMode.dbo.tblDefKitchenItems   (", dataRow[0]), ") select "), dataRow[0]), " from tblDefKitchenItems    set identity_insert CandelaTrainingMode.dbo.tblDefKitchenItems   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex249)
					{
						ProjectData.SetProjectError(ex249);
						Exception ex250 = ex249;
						ModUtlGlobalFunctions.ShowErrorMessage(ex250.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblTableReserved";
				frmPrgBar.lblStatus.Text = "Copying tblTableReserved";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTableReserved') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblTableReserved  on  insert into CandelaTrainingMode.dbo.tblTableReserved   (", dataRow[0]), ") select "), dataRow[0]), " from tblTableReserved    set identity_insert CandelaTrainingMode.dbo.tblTableReserved   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex251)
					{
						ProjectData.SetProjectError(ex251);
						Exception ex252 = ex251;
						ModUtlGlobalFunctions.ShowErrorMessage(ex252.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblTableReservedDetail";
				frmPrgBar.lblStatus.Text = "Copying tblTableReservedDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTableReservedDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblTableReservedDetail  on  insert into CandelaTrainingMode.dbo.tblTableReservedDetail   (", dataRow[0]), ") select "), dataRow[0]), " from tblTableReservedDetail    set identity_insert CandelaTrainingMode.dbo.tblTableReservedDetail   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex253)
					{
						ProjectData.SetProjectError(ex253);
						Exception ex254 = ex253;
						ModUtlGlobalFunctions.ShowErrorMessage(ex254.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefStrTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblDefStrTemplate";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefStrTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefStrTemplate  on  insert into CandelaTrainingMode.dbo.tblDefStrTemplate   (", dataRow[0]), ") select "), dataRow[0]), " from tblDefStrTemplate    set identity_insert CandelaTrainingMode.dbo.tblDefStrTemplate   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex255)
					{
						ProjectData.SetProjectError(ex255);
						Exception ex256 = ex255;
						ModUtlGlobalFunctions.ShowErrorMessage(ex256.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefStrTemplateDetails";
				frmPrgBar.lblStatus.Text = "Copying tblDefStrTemplateDetails";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefStrTemplateDetails') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefStrTemplateDetails  on  insert into CandelaTrainingMode.dbo.tblDefStrTemplateDetails   (", dataRow[0]), ") select "), dataRow[0]), " from tblDefStrTemplateDetails    set identity_insert CandelaTrainingMode.dbo.tblDefStrTemplateDetails   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex257)
					{
						ProjectData.SetProjectError(ex257);
						Exception ex258 = ex257;
						ModUtlGlobalFunctions.ShowErrorMessage(ex258.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefTouchGroups";
				frmPrgBar.lblStatus.Text = "Copying tblDefTouchGroups";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTouchGroups') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTouchGroups  on  insert into CandelaTrainingMode.dbo.tblDefTouchGroups   (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTouchGroups    set identity_insert CandelaTrainingMode.dbo.tblDefTouchGroups   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex259)
					{
						ProjectData.SetProjectError(ex259);
						Exception ex260 = ex259;
						ModUtlGlobalFunctions.ShowErrorMessage(ex260.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefTouchGroupProduct";
				frmPrgBar.lblStatus.Text = "Copying tblDefTouchGroupProduct";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTouchGroupProduct') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTouchGroupProduct  on  insert into CandelaTrainingMode.dbo.tblDefTouchGroupProduct   (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTouchGroupProduct    set identity_insert CandelaTrainingMode.dbo.tblDefTouchGroupProduct   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex261)
					{
						ProjectData.SetProjectError(ex261);
						Exception ex262 = ex261;
						ModUtlGlobalFunctions.ShowErrorMessage(ex262.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblActivityLog";
				frmPrgBar.lblStatus.Text = "Copying tblActivityLog";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblActivityLog') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblActivityLog  on  insert into CandelaTrainingMode.dbo.tblActivityLog   (", dataRow[0]), ") select "), dataRow[0]), " from tblActivityLog  where 1=2  set identity_insert CandelaTrainingMode.dbo.tblActivityLog   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex263)
					{
						ProjectData.SetProjectError(ex263);
						Exception ex264 = ex263;
						ModUtlGlobalFunctions.ShowErrorMessage(ex264.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDashBoardConfiguration";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDashBoardConfiguration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDashBoardConfiguration  on  insert into CandelaTrainingMode.dbo.tblDashBoardConfiguration   (", dataRow[0]), ") select "), dataRow[0]), " from tblDashBoardConfiguration   set identity_insert CandelaTrainingMode.dbo.tblDashBoardConfiguration   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex265)
					{
						ProjectData.SetProjectError(ex265);
						Exception ex266 = ex265;
						ModUtlGlobalFunctions.ShowErrorMessage(ex266.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblTempSelection";
				frmPrgBar.lblStatus.Text = "Copying tblTempSelection";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTempSelection') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblTempSelection (", dataRow[0]), ") select "), dataRow[0]), " from tblTempSelection ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex267)
					{
						ProjectData.SetProjectError(ex267);
						Exception ex268 = ex267;
						ModUtlGlobalFunctions.ShowErrorMessage(ex268.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblshopmessages";
				frmPrgBar.lblStatus.Text = "Copying tblshopmessages";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblshopmessages') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblshopmessages (", dataRow[0]), ") select "), dataRow[0]), " from tblshopmessages ")));
					strSQL.AppendLine(" where message_date >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex269)
					{
						ProjectData.SetProjectError(ex269);
						Exception ex270 = ex269;
						ModUtlGlobalFunctions.ShowErrorMessage(ex270.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefShopCommissionSharingAttrbased";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopCommissionSharingAttrbased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefShopCommissionSharingAttrbased') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefShopCommissionSharingAttrbased on insert into CandelaTrainingMode.dbo.tblDefShopCommissionSharingAttrbased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopCommissionSharingAttrbased set identity_insert CandelaTrainingMode.dbo.tblDefShopCommissionSharingAttrbased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex271)
					{
						ProjectData.SetProjectError(ex271);
						Exception ex272 = ex271;
						ModUtlGlobalFunctions.ShowErrorMessage(ex272.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefCustomerPatients";
				frmPrgBar.lblStatus.Text = "Copying tbldefCustomerPatients";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefCustomerPatients') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefCustomerPatients on insert into CandelaTrainingMode.dbo.tbldefCustomerPatients (", dataRow[0]), ") select "), dataRow[0]), " from tbldefCustomerPatients set identity_insert CandelaTrainingMode.dbo.tbldefCustomerPatients off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex273)
					{
						ProjectData.SetProjectError(ex273);
						Exception ex274 = ex273;
						ModUtlGlobalFunctions.ShowErrorMessage(ex274.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboReceiveStatus";
				frmPrgBar.lblStatus.Text = "Copying cboReceiveStatus";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboReceiveStatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboReceiveStatus  on  insert into CandelaTrainingMode.dbo.cboReceiveStatus   (", dataRow[0]), ") select "), dataRow[0]), " from cboReceiveStatus   set identity_insert CandelaTrainingMode.dbo.cboReceiveStatus   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex275)
					{
						ProjectData.SetProjectError(ex275);
						Exception ex276 = ex275;
						ModUtlGlobalFunctions.ShowErrorMessage(ex276.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying cboDiscountTypes";
				frmPrgBar.lblStatus.Text = "Copying cboDiscountTypes";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboDiscountTypes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboDiscountTypes  on  insert into CandelaTrainingMode.dbo.cboDiscountTypes   (", dataRow[0]), ") select "), dataRow[0]), " from cboDiscountTypes   set identity_insert CandelaTrainingMode.dbo.cboDiscountTypes   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex277)
					{
						ProjectData.SetProjectError(ex277);
						Exception ex278 = ex277;
						ModUtlGlobalFunctions.ShowErrorMessage(ex278.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSupplierAccounts (supplier payments data)";
				frmPrgBar.lblStatus.Text = "Copying tblSupplierAccounts";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSupplierAccounts') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSupplierAccounts (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierAccounts ")));
					strSQL.AppendLine(" where tranaction_date >= '" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex279)
					{
						ProjectData.SetProjectError(ex279);
						Exception ex280 = ex279;
						ModUtlGlobalFunctions.ShowErrorMessage(ex280.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblmmConfiguration";
				frmPrgBar.lblStatus.Text = "Copying tblmmConfiguration";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmConfiguration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmConfiguration  on  insert into CandelaTrainingMode.dbo.tblmmConfiguration   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmConfiguration   set identity_insert CandelaTrainingMode.dbo.tblmmConfiguration   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex281)
					{
						ProjectData.SetProjectError(ex281);
						Exception ex282 = ex281;
						ModUtlGlobalFunctions.ShowErrorMessage(ex282.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmCostSheet";
				frmPrgBar.lblStatus.Text = "Copying tblmmCostSheet";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmCostSheet') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmCostSheet  on  insert into CandelaTrainingMode.dbo.tblmmCostSheet   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmCostSheet   set identity_insert CandelaTrainingMode.dbo.tblmmCostSheet   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex283)
					{
						ProjectData.SetProjectError(ex283);
						Exception ex284 = ex283;
						ModUtlGlobalFunctions.ShowErrorMessage(ex284.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefCodeTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefCodeTemplate";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefCodeTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefCodeTemplate  on  insert into CandelaTrainingMode.dbo.tblmmDefCodeTemplate   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefCodeTemplate   set identity_insert CandelaTrainingMode.dbo.tblmmDefCodeTemplate   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex285)
					{
						ProjectData.SetProjectError(ex285);
						Exception ex286 = ex285;
						ModUtlGlobalFunctions.ShowErrorMessage(ex286.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefDepartment";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefDepartment";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefDepartment') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefDepartment  on  insert into CandelaTrainingMode.dbo.tblmmDefDepartment   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefDepartment   set identity_insert CandelaTrainingMode.dbo.tblmmDefDepartment   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex287)
					{
						ProjectData.SetProjectError(ex287);
						Exception ex288 = ex287;
						ModUtlGlobalFunctions.ShowErrorMessage(ex288.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefDepartmentJobs";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefDepartmentJobs";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefDepartmentJobs') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefDepartmentJobs  on  insert into CandelaTrainingMode.dbo.tblmmDefDepartmentJobs   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefDepartmentJobs   set identity_insert CandelaTrainingMode.dbo.tblmmDefDepartmentJobs   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex289)
					{
						ProjectData.SetProjectError(ex289);
						Exception ex290 = ex289;
						ModUtlGlobalFunctions.ShowErrorMessage(ex290.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefDepartmentUser";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefDepartmentUser";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefDepartmentUser') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefDepartmentUser  on  insert into CandelaTrainingMode.dbo.tblmmDefDepartmentUser   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefDepartmentUser   set identity_insert CandelaTrainingMode.dbo.tblmmDefDepartmentUser   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex291)
					{
						ProjectData.SetProjectError(ex291);
						Exception ex292 = ex291;
						ModUtlGlobalFunctions.ShowErrorMessage(ex292.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefJobTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefJobTemplate";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefJobTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefJobTemplate  on  insert into CandelaTrainingMode.dbo.tblmmDefJobTemplate   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefJobTemplate   set identity_insert CandelaTrainingMode.dbo.tblmmDefJobTemplate   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex293)
					{
						ProjectData.SetProjectError(ex293);
						Exception ex294 = ex293;
						ModUtlGlobalFunctions.ShowErrorMessage(ex294.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefJobTemplateDetail";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefJobTemplateDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefJobTemplateDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefJobTemplateDetail  on  insert into CandelaTrainingMode.dbo.tblmmDefJobTemplateDetail   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefJobTemplateDetail   set identity_insert CandelaTrainingMode.dbo.tblmmDefJobTemplateDetail   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex295)
					{
						ProjectData.SetProjectError(ex295);
						Exception ex296 = ex295;
						ModUtlGlobalFunctions.ShowErrorMessage(ex296.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefOperators";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefOperators";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefOperators') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefOperators  on  insert into CandelaTrainingMode.dbo.tblmmDefOperators   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefOperators   set identity_insert CandelaTrainingMode.dbo.tblmmDefOperators   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex297)
					{
						ProjectData.SetProjectError(ex297);
						Exception ex298 = ex297;
						ModUtlGlobalFunctions.ShowErrorMessage(ex298.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefProductionLine";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefProductionLine";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefProductionLine') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefProductionLine  on  insert into CandelaTrainingMode.dbo.tblmmDefProductionLine   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefProductionLine   set identity_insert CandelaTrainingMode.dbo.tblmmDefProductionLine   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex299)
					{
						ProjectData.SetProjectError(ex299);
						Exception ex300 = ex299;
						ModUtlGlobalFunctions.ShowErrorMessage(ex300.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefSeqTemplateDetail";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefSeqTemplateDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefSeqTemplateDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefSeqTemplateDetail  on  insert into CandelaTrainingMode.dbo.tblmmDefSeqTemplateDetail   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefSeqTemplateDetail   set identity_insert CandelaTrainingMode.dbo.tblmmDefSeqTemplateDetail   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex301)
					{
						ProjectData.SetProjectError(ex301);
						Exception ex302 = ex301;
						ModUtlGlobalFunctions.ShowErrorMessage(ex302.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefSeqTemplateMaster";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefSeqTemplateMaster";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefSeqTemplateMaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefSeqTemplateMaster  on  insert into CandelaTrainingMode.dbo.tblmmDefSeqTemplateMaster   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefSeqTemplateMaster   set identity_insert CandelaTrainingMode.dbo.tblmmDefSeqTemplateMaster   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex303)
					{
						ProjectData.SetProjectError(ex303);
						Exception ex304 = ex303;
						ModUtlGlobalFunctions.ShowErrorMessage(ex304.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefUserDeptRights";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefUserDeptRights";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefUserDeptRights') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefUserDeptRights  on  insert into CandelaTrainingMode.dbo.tblmmDefUserDeptRights   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefUserDeptRights   set identity_insert CandelaTrainingMode.dbo.tblmmDefUserDeptRights   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex305)
					{
						ProjectData.SetProjectError(ex305);
						Exception ex306 = ex305;
						ModUtlGlobalFunctions.ShowErrorMessage(ex306.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefUserDeptRightsDetail";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefUserDeptRightsDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefUserDeptRightsDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblmmDefUserDeptRightsDetail   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefUserDeptRightsDetail   ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex307)
					{
						ProjectData.SetProjectError(ex307);
						Exception ex308 = ex307;
						ModUtlGlobalFunctions.ShowErrorMessage(ex308.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmDefWastageType";
				frmPrgBar.lblStatus.Text = "Copying tblmmDefWastageType";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmDefWastageType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmDefWastageType  on  insert into CandelaTrainingMode.dbo.tblmmDefWastageType   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmDefWastageType   set identity_insert CandelaTrainingMode.dbo.tblmmDefWastageType   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex309)
					{
						ProjectData.SetProjectError(ex309);
						Exception ex310 = ex309;
						ModUtlGlobalFunctions.ShowErrorMessage(ex310.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmMaterialCost";
				frmPrgBar.lblStatus.Text = "Copying tblmmMaterialCost";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmMaterialCost') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmMaterialCost  on  insert into CandelaTrainingMode.dbo.tblmmMaterialCost   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmMaterialCost   set identity_insert CandelaTrainingMode.dbo.tblmmMaterialCost   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex311)
					{
						ProjectData.SetProjectError(ex311);
						Exception ex312 = ex311;
						ModUtlGlobalFunctions.ShowErrorMessage(ex312.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblmmOperationCost";
				frmPrgBar.lblStatus.Text = "Copying tblmmOperationCost";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmmOperationCost') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmOperationCost  on  insert into CandelaTrainingMode.dbo.tblmmOperationCost   (", dataRow[0]), ") select "), dataRow[0]), " from tblmmOperationCost   set identity_insert CandelaTrainingMode.dbo.tblmmOperationCost   off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex313)
					{
						ProjectData.SetProjectError(ex313);
						Exception ex314 = ex313;
						ModUtlGlobalFunctions.ShowErrorMessage(ex314.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefDoctors";
				frmPrgBar.lblStatus.Text = "Copying tblDefDoctors";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDoctors') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefDoctors on insert into CandelaTrainingMode.dbo.tblDefDoctors (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDoctors set identity_insert CandelaTrainingMode.dbo.tblDefDoctors off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex315)
					{
						ProjectData.SetProjectError(ex315);
						Exception ex316 = ex315;
						ModUtlGlobalFunctions.ShowErrorMessage(ex316.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblDefDeliveryMan";
				frmPrgBar.lblStatus.Text = "Copying tblDefDeliveryMan";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDeliveryMan') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefDeliveryMan on insert into CandelaTrainingMode.dbo.tblDefDeliveryMan (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDeliveryMan set identity_insert CandelaTrainingMode.dbo.tblDefDeliveryMan off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex317)
					{
						ProjectData.SetProjectError(ex317);
						Exception ex318 = ex317;
						ModUtlGlobalFunctions.ShowErrorMessage(ex318.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblHomeDeliveryMaster";
				frmPrgBar.lblStatus.Text = "Copying tblHomeDeliveryMaster";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblHomeDeliveryMaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblHomeDeliveryMaster on insert into CandelaTrainingMode.dbo.tblHomeDeliveryMaster (", dataRow[0]), ") select "), dataRow[0]), " from tblHomeDeliveryMaster set identity_insert CandelaTrainingMode.dbo.tblHomeDeliveryMaster off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex319)
					{
						ProjectData.SetProjectError(ex319);
						Exception ex320 = ex319;
						ModUtlGlobalFunctions.ShowErrorMessage(ex320.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblHomeDeliveryDetail";
				frmPrgBar.lblStatus.Text = "Copying tblHomeDeliveryDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblHomeDeliveryDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblHomeDeliveryDetail on insert into CandelaTrainingMode.dbo.tblHomeDeliveryDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblHomeDeliveryDetail set identity_insert CandelaTrainingMode.dbo.tblHomeDeliveryDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex321)
					{
						ProjectData.SetProjectError(ex321);
						Exception ex322 = ex321;
						ModUtlGlobalFunctions.ShowErrorMessage(ex322.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblRegularCustomers";
				frmPrgBar.lblStatus.Text = "Copying tblRegularCustomers";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRegularCustomers') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblRegularCustomers on insert into CandelaTrainingMode.dbo.tblRegularCustomers (", dataRow[0]), ") select "), dataRow[0]), " from tblRegularCustomers set identity_insert CandelaTrainingMode.dbo.tblRegularCustomers off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex323)
					{
						ProjectData.SetProjectError(ex323);
						Exception ex324 = ex323;
						ModUtlGlobalFunctions.ShowErrorMessage(ex324.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCouponMaster";
				frmPrgBar.lblStatus.Text = "Copying tblCouponMaster";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCouponMaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCouponMaster on insert into CandelaTrainingMode.dbo.tblCouponMaster (", dataRow[0]), ") select "), dataRow[0]), " from tblCouponMaster set identity_insert CandelaTrainingMode.dbo.tblCouponMaster off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex325)
					{
						ProjectData.SetProjectError(ex325);
						Exception ex326 = ex325;
						ModUtlGlobalFunctions.ShowErrorMessage(ex326.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCouponLineItemDtl";
				frmPrgBar.lblStatus.Text = "Copying tblCouponLineItemDtl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCouponLineItemDtl') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCouponLineItemDtl on insert into CandelaTrainingMode.dbo.tblCouponLineItemDtl (", dataRow[0]), ") select "), dataRow[0]), " from tblCouponLineItemDtl set identity_insert CandelaTrainingMode.dbo.tblCouponLineItemDtl off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex327)
					{
						ProjectData.SetProjectError(ex327);
						Exception ex328 = ex327;
						ModUtlGlobalFunctions.ShowErrorMessage(ex328.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCouponDtl";
				frmPrgBar.lblStatus.Text = "Copying tblCouponDtl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCouponDtl') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCouponDtl on insert into CandelaTrainingMode.dbo.tblCouponDtl (", dataRow[0]), ") select "), dataRow[0]), " from tblCouponDtl set identity_insert CandelaTrainingMode.dbo.tblCouponDtl off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex329)
					{
						ProjectData.SetProjectError(ex329);
						Exception ex330 = ex329;
						ModUtlGlobalFunctions.ShowErrorMessage(ex330.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblregionwiseDefltSupp";
				frmPrgBar.lblStatus.Text = "Copying tblregionwiseDefltSupp";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblregionwiseDefltSupp') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblregionwiseDefltSupp on insert into CandelaTrainingMode.dbo.tblregionwiseDefltSupp (", dataRow[0]), ") select "), dataRow[0]), " from tblregionwiseDefltSupp set identity_insert CandelaTrainingMode.dbo.tblregionwiseDefltSupp off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex331)
					{
						ProjectData.SetProjectError(ex331);
						Exception ex332 = ex331;
						ModUtlGlobalFunctions.ShowErrorMessage(ex332.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMOQ";
				frmPrgBar.lblStatus.Text = "Copying tblMOQ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMOQ') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblMOQ   (", dataRow[0]), ") select "), dataRow[0]), " from tblMOQ   ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex333)
					{
						ProjectData.SetProjectError(ex333);
						Exception ex334 = ex333;
						ModUtlGlobalFunctions.ShowErrorMessage(ex334.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblPersonInCharge";
				frmPrgBar.lblStatus.Text = "Copying tblPersonInCharge";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPersonInCharge') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblPersonInCharge on insert into CandelaTrainingMode.dbo.tblPersonInCharge (", dataRow[0]), ") select "), dataRow[0]), " from tblPersonInCharge set identity_insert CandelaTrainingMode.dbo.tblPersonInCharge off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex335)
					{
						ProjectData.SetProjectError(ex335);
						Exception ex336 = ex335;
						ModUtlGlobalFunctions.ShowErrorMessage(ex336.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblBlockPrdctsForSale";
				frmPrgBar.lblStatus.Text = "Copying tblBlockPrdctsForSale";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblBlockPrdctsForSale') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblBlockPrdctsForSale on insert into CandelaTrainingMode.dbo.tblBlockPrdctsForSale (", dataRow[0]), ") select "), dataRow[0]), " from tblBlockPrdctsForSale set identity_insert CandelaTrainingMode.dbo.tblBlockPrdctsForSale off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex337)
					{
						ProjectData.SetProjectError(ex337);
						Exception ex338 = ex337;
						ModUtlGlobalFunctions.ShowErrorMessage(ex338.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRequisitionRequestDetail";
				frmPrgBar.lblStatus.Text = "Copying tblRequisitionRequestDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRequisitionRequestDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblRequisitionRequestDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblRequisitionRequestDetail")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex339)
					{
						ProjectData.SetProjectError(ex339);
						Exception ex340 = ex339;
						ModUtlGlobalFunctions.ShowErrorMessage(ex340.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRequisitionRequest";
				frmPrgBar.lblStatus.Text = "Copying tblRequisitionRequest";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRequisitionRequest') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblRequisitionRequest (", dataRow[0]), ") select "), dataRow[0]), " from tblRequisitionRequest")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex341)
					{
						ProjectData.SetProjectError(ex341);
						Exception ex342 = ex341;
						ModUtlGlobalFunctions.ShowErrorMessage(ex342.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblTemplate";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblTemplate on insert into CandelaTrainingMode.dbo.tblTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblTemplate set identity_insert CandelaTrainingMode.dbo.tblTemplate off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex343)
					{
						ProjectData.SetProjectError(ex343);
						Exception ex344 = ex343;
						ModUtlGlobalFunctions.ShowErrorMessage(ex344.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblOrderDay";
				frmPrgBar.lblStatus.Text = "Copying tblOrderDay";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblOrderDay') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblOrderDay on insert into CandelaTrainingMode.dbo.tblOrderDay (", dataRow[0]), ") select "), dataRow[0]), " from tblOrderDay set identity_insert CandelaTrainingMode.dbo.tblOrderDay off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex345)
					{
						ProjectData.SetProjectError(ex345);
						Exception ex346 = ex345;
						ModUtlGlobalFunctions.ShowErrorMessage(ex346.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDetailTemplate";
				frmPrgBar.lblStatus.Text = "Copying tblDetailTemplate";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDetailTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDetailTemplate on insert into CandelaTrainingMode.dbo.tblDetailTemplate (", dataRow[0]), ") select "), dataRow[0]), " from tblDetailTemplate set identity_insert CandelaTrainingMode.dbo.tblDetailTemplate off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex347)
					{
						ProjectData.SetProjectError(ex347);
						Exception ex348 = ex347;
						ModUtlGlobalFunctions.ShowErrorMessage(ex348.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalesAssembly";
				frmPrgBar.lblStatus.Text = "Copying tblSalesAssembly";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesAssembly') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalesAssembly on insert into CandelaTrainingMode.dbo.tblSalesAssembly (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesAssembly set identity_insert CandelaTrainingMode.dbo.tblSalesAssembly off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex349)
					{
						ProjectData.SetProjectError(ex349);
						Exception ex350 = ex349;
						ModUtlGlobalFunctions.ShowErrorMessage(ex350.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalesAdvanceOrdersAssembly";
				frmPrgBar.lblStatus.Text = "Copying tblSalesAdvanceOrdersAssembly";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesAdvanceOrdersAssembly') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalesAdvanceOrdersAssembly on insert into CandelaTrainingMode.dbo.tblSalesAdvanceOrdersAssembly (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesAdvanceOrdersAssembly set identity_insert CandelaTrainingMode.dbo.tblSalesAdvanceOrdersAssembly off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex351)
					{
						ProjectData.SetProjectError(ex351);
						Exception ex352 = ex351;
						ModUtlGlobalFunctions.ShowErrorMessage(ex352.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalespersonCommission";
				frmPrgBar.lblStatus.Text = "Copying tblSalespersonCommission";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalespersonCommission') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalespersonCommission on insert into CandelaTrainingMode.dbo.tblSalespersonCommission (", dataRow[0]), ") select "), dataRow[0]), " from tblSalespersonCommission set identity_insert CandelaTrainingMode.dbo.tblSalespersonCommission off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex353)
					{
						ProjectData.SetProjectError(ex353);
						Exception ex354 = ex353;
						ModUtlGlobalFunctions.ShowErrorMessage(ex354.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMissedSale";
				frmPrgBar.lblStatus.Text = "Copying tblMissedSale";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMissedSale') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblMissedSale (", dataRow[0]), ") select "), dataRow[0]), " from tblMissedSale")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex355)
					{
						ProjectData.SetProjectError(ex355);
						Exception ex356 = ex355;
						ModUtlGlobalFunctions.ShowErrorMessage(ex356.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblTalkTimePin";
				frmPrgBar.lblStatus.Text = "Copying tblTalkTimePin";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTalkTimePin') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblTalkTimePin on insert into CandelaTrainingMode.dbo.tblTalkTimePin (", dataRow[0]), ") select "), dataRow[0]), " from tblTalkTimePin set identity_insert CandelaTrainingMode.dbo.tblTalkTimePin off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex357)
					{
						ProjectData.SetProjectError(ex357);
						Exception ex358 = ex357;
						ModUtlGlobalFunctions.ShowErrorMessage(ex358.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefNestedProductPriceShopBased";
				frmPrgBar.lblStatus.Text = "Copying tblDefNestedProductPriceShopBased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefNestedProductPriceShopBased') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefNestedProductPriceShopBased on insert into CandelaTrainingMode.dbo.tblDefNestedProductPriceShopBased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefNestedProductPriceShopBased set identity_insert CandelaTrainingMode.dbo.tblDefNestedProductPriceShopBased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex359)
					{
						ProjectData.SetProjectError(ex359);
						Exception ex360 = ex359;
						ModUtlGlobalFunctions.ShowErrorMessage(ex360.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefcardtype";
				frmPrgBar.lblStatus.Text = "Copying tbldefcardtype";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefcardtype') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefcardtype on insert into CandelaTrainingMode.dbo.tbldefcardtype (", dataRow[0]), ") select "), dataRow[0]), " from tbldefcardtype set identity_insert CandelaTrainingMode.dbo.tbldefcardtype off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex361)
					{
						ProjectData.SetProjectError(ex361);
						Exception ex362 = ex361;
						ModUtlGlobalFunctions.ShowErrorMessage(ex362.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGiftCardRegions";
				frmPrgBar.lblStatus.Text = "Copying tblGiftCardRegions";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGiftCardRegions') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGiftCardRegions on insert into CandelaTrainingMode.dbo.tblGiftCardRegions (", dataRow[0]), ") select "), dataRow[0]), " from tblGiftCardRegions set identity_insert CandelaTrainingMode.dbo.tblGiftCardRegions off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex363)
					{
						ProjectData.SetProjectError(ex363);
						Exception ex364 = ex363;
						ModUtlGlobalFunctions.ShowErrorMessage(ex364.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefCards";
				frmPrgBar.lblStatus.Text = "Copying tbldefCards";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefCards') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefCards on insert into CandelaTrainingMode.dbo.tbldefCards (", dataRow[0]), ") select "), dataRow[0]), " from tbldefCards set identity_insert CandelaTrainingMode.dbo.tbldefCards off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex365)
					{
						ProjectData.SetProjectError(ex365);
						Exception ex366 = ex365;
						ModUtlGlobalFunctions.ShowErrorMessage(ex366.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGiftCardLedger";
				frmPrgBar.lblStatus.Text = "Copying tblGiftCardLedger";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGiftCardLedger') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblGiftCardLedger (", dataRow[0]), ") select "), dataRow[0]), " from tblGiftCardLedger ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex367)
					{
						ProjectData.SetProjectError(ex367);
						Exception ex368 = ex367;
						ModUtlGlobalFunctions.ShowErrorMessage(ex368.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGiftCardTender";
				frmPrgBar.lblStatus.Text = "Copying tblGiftCardTender";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGiftCardTender') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblGiftCardTender (", dataRow[0]), ") select "), dataRow[0]), " from tblGiftCardTender ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex369)
					{
						ProjectData.SetProjectError(ex369);
						Exception ex370 = ex369;
						ModUtlGlobalFunctions.ShowErrorMessage(ex370.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefNestedProductPriceCustomerBased";
				frmPrgBar.lblStatus.Text = "Copying tblDefNestedProductPriceCustomerBased";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefNestedProductPriceCustomerBased') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefNestedProductPriceCustomerBased on insert into CandelaTrainingMode.dbo.tblDefNestedProductPriceCustomerBased (", dataRow[0]), ") select "), dataRow[0]), " from tblDefNestedProductPriceCustomerBased set identity_insert CandelaTrainingMode.dbo.tblDefNestedProductPriceCustomerBased off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex371)
					{
						ProjectData.SetProjectError(ex371);
						Exception ex372 = ex371;
						ModUtlGlobalFunctions.ShowErrorMessage(ex372.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying TblDefReturnReasons";
				frmPrgBar.lblStatus.Text = "Copying TblDefReturnReasons";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.TblDefReturnReasons') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.TblDefReturnReasons on insert into CandelaTrainingMode.dbo.TblDefReturnReasons (", dataRow[0]), ") select "), dataRow[0]), " from TblDefReturnReasons set identity_insert CandelaTrainingMode.dbo.TblDefReturnReasons off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex373)
					{
						ProjectData.SetProjectError(ex373);
						Exception ex374 = ex373;
						ModUtlGlobalFunctions.ShowErrorMessage(ex374.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCashTenders";
				frmPrgBar.lblStatus.Text = "Copying tblCashTenders";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCashTenders') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCashTenders on insert into CandelaTrainingMode.dbo.tblCashTenders (", dataRow[0]), ") select "), dataRow[0]), " from tblCashTenders set identity_insert CandelaTrainingMode.dbo.tblCashTenders off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex375)
					{
						ProjectData.SetProjectError(ex375);
						Exception ex376 = ex375;
						ModUtlGlobalFunctions.ShowErrorMessage(ex376.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblPromotionProducts ";
				frmPrgBar.lblStatus.Text = "Copying tblPromotionProducts ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPromotionProducts ') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblPromotionProducts on insert into CandelaTrainingMode.dbo.tblPromotionProducts (", dataRow[0]), ") select "), dataRow[0]), " from tblPromotionProducts set identity_insert CandelaTrainingMode.dbo.tblPromotionProducts off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex377)
					{
						ProjectData.SetProjectError(ex377);
						Exception ex378 = ex377;
						ModUtlGlobalFunctions.ShowErrorMessage(ex378.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSaleRFID";
				frmPrgBar.lblStatus.Text = "Copying tblSaleRFID";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSaleRFID') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSaleRFID on insert into CandelaTrainingMode.dbo.tblSaleRFID (", dataRow[0]), ") select "), dataRow[0]), " from tblSaleRFID where SaleID in (select Sale_id from CandelaTrainingMode.dbo.tblsales) And ShopID in (select Shop_id from CandelaTrainingMode.dbo.tblsales) set identity_insert CandelaTrainingMode.dbo.tblSaleRFID off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex379)
					{
						ProjectData.SetProjectError(ex379);
						Exception ex380 = ex379;
						ModUtlGlobalFunctions.ShowErrorMessage(ex380.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourCompanies ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourCompanies') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTourCompanies on insert into CandelaTrainingMode.dbo.tblDefTourCompanies (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourCompanies set identity_insert CandelaTrainingMode.dbo.tblDefTourCompanies off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex381)
					{
						ProjectData.SetProjectError(ex381);
						Exception ex382 = ex381;
						ModUtlGlobalFunctions.ShowErrorMessage(ex382.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourLeaders ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourLeaders') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTourLeaders on insert into CandelaTrainingMode.dbo.tblDefTourLeaders (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourLeaders set identity_insert CandelaTrainingMode.dbo.tblDefTourLeaders off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex383)
					{
						ProjectData.SetProjectError(ex383);
						Exception ex384 = ex383;
						ModUtlGlobalFunctions.ShowErrorMessage(ex384.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourGuides ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourGuides') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTourGuides on insert into CandelaTrainingMode.dbo.tblDefTourGuides (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourGuides set identity_insert CandelaTrainingMode.dbo.tblDefTourGuides off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex385)
					{
						ProjectData.SetProjectError(ex385);
						Exception ex386 = ex385;
						ModUtlGlobalFunctions.ShowErrorMessage(ex386.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourBusDrivers ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourBusDrivers') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTourBusDrivers on insert into CandelaTrainingMode.dbo.tblDefTourBusDrivers (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourBusDrivers set identity_insert CandelaTrainingMode.dbo.tblDefTourBusDrivers off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex387)
					{
						ProjectData.SetProjectError(ex387);
						Exception ex388 = ex387;
						ModUtlGlobalFunctions.ShowErrorMessage(ex388.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbldefRegisterTransports ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefRegisterTransports') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefRegisterTransports on insert into CandelaTrainingMode.dbo.tbldefRegisterTransports (", dataRow[0]), ") select "), dataRow[0]), " from tbldefRegisterTransports set identity_insert CandelaTrainingMode.dbo.tbldefRegisterTransports off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex389)
					{
						ProjectData.SetProjectError(ex389);
						Exception ex390 = ex389;
						ModUtlGlobalFunctions.ShowErrorMessage(ex390.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblLogisticPartner ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblLogisticPartner') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblLogisticPartner on insert into CandelaTrainingMode.dbo.tblLogisticPartner (", dataRow[0]), ") select "), dataRow[0]), " from tblLogisticPartner set identity_insert CandelaTrainingMode.dbo.tblLogisticPartner off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex391)
					{
						ProjectData.SetProjectError(ex391);
						Exception ex392 = ex391;
						ModUtlGlobalFunctions.ShowErrorMessage(ex392.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefTourCommissions ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTourCommissions') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTourCommissions on insert into CandelaTrainingMode.dbo.tblDefTourCommissions (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTourCommissions set identity_insert CandelaTrainingMode.dbo.tblDefTourCommissions off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex393)
					{
						ProjectData.SetProjectError(ex393);
						Exception ex394 = ex393;
						ModUtlGlobalFunctions.ShowErrorMessage(ex394.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRackAllocation ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRackAllocation') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblRackAllocation (", dataRow[0]), ") select "), dataRow[0]), " from tblRackAllocation")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex395)
					{
						ProjectData.SetProjectError(ex395);
						Exception ex396 = ex395;
						ModUtlGlobalFunctions.ShowErrorMessage(ex396.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefRacks";
				frmPrgBar.lblStatus.Text = "Copying tblDefRacks";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefRacks') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefRacks on insert into CandelaTrainingMode.dbo.tblDefRacks (", dataRow[0]), ") select "), dataRow[0]), " from tblDefRacks set identity_insert CandelaTrainingMode.dbo.tblDefRacks off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex397)
					{
						ProjectData.SetProjectError(ex397);
						Exception ex398 = ex397;
						ModUtlGlobalFunctions.ShowErrorMessage(ex398.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying adjustmentmaster";
				frmPrgBar.lblStatus.Text = "Copying adjustmentmaster";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.adjustmentmaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.adjustmentmaster on insert into CandelaTrainingMode.dbo.adjustmentmaster (", dataRow[0]), ") select "), dataRow[0]), " from adjustmentmaster set identity_insert CandelaTrainingMode.dbo.adjustmentmaster off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex399)
					{
						ProjectData.SetProjectError(ex399);
						Exception ex400 = ex399;
						ModUtlGlobalFunctions.ShowErrorMessage(ex400.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying adjustmentdetail";
				frmPrgBar.lblStatus.Text = "Copying adjustmentdetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.adjustmentdetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.adjustmentdetail on insert into CandelaTrainingMode.dbo.adjustmentdetail (", dataRow[0]), ") select "), dataRow[0]), " from adjustmentdetail set identity_insert CandelaTrainingMode.dbo.adjustmentdetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex401)
					{
						ProjectData.SetProjectError(ex401);
						Exception ex402 = ex401;
						ModUtlGlobalFunctions.ShowErrorMessage(ex402.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalesDeletedLog";
				frmPrgBar.lblStatus.Text = "Copying tblSalesDeletedLog";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesDeletedLog') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalesDeletedLog on insert into CandelaTrainingMode.dbo.tblSalesDeletedLog (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesDeletedLog set identity_insert CandelaTrainingMode.dbo.tblSalesDeletedLog off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex403)
					{
						ProjectData.SetProjectError(ex403);
						Exception ex404 = ex403;
						ModUtlGlobalFunctions.ShowErrorMessage(ex404.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblVendorCost ";
				frmPrgBar.lblStatus.Text = "Copying tblVendorCost ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblVendorCost ') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblVendorCost on insert into CandelaTrainingMode.dbo.tblVendorCost (", dataRow[0]), ") select "), dataRow[0]), " from tblVendorCost set identity_insert CandelaTrainingMode.dbo.tblVendorCost off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex405)
					{
						ProjectData.SetProjectError(ex405);
						Exception ex406 = ex405;
						ModUtlGlobalFunctions.ShowErrorMessage(ex406.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefAdjustmentReason";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefAdjustmentReason') ) a select @str ");
				if (dataRow != null)
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefAdjustmentReason on insert into CandelaTrainingMode.dbo.tblDefAdjustmentReason (", dataRow[0]), ") select "), dataRow[0]), " from tblDefAdjustmentReason set identity_insert CandelaTrainingMode.dbo.tblDefAdjustmentReason off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex407)
					{
						ProjectData.SetProjectError(ex407);
						Exception ex408 = ex407;
						ModUtlGlobalFunctions.ShowErrorMessage(ex408.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefCustomerFeedback";
				frmPrgBar.lblStatus.Text = "Copying tblDefCustomerFeedback";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefCustomerFeedback') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefCustomerFeedback on insert into CandelaTrainingMode.dbo.tblDefCustomerFeedback (", dataRow[0]), ") select "), dataRow[0]), " from tblDefCustomerFeedback set identity_insert CandelaTrainingMode.dbo.tblDefCustomerFeedback off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex409)
					{
						ProjectData.SetProjectError(ex409);
						Exception ex410 = ex409;
						ModUtlGlobalFunctions.ShowErrorMessage(ex410.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefOrderType";
				frmPrgBar.lblStatus.Text = "Copying tblDefOrderType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefOrderType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefOrderType on insert into CandelaTrainingMode.dbo.tblDefOrderType (", dataRow[0]), ") select "), dataRow[0]), " from tblDefOrderType set identity_insert CandelaTrainingMode.dbo.tblDefOrderType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex411)
					{
						ProjectData.SetProjectError(ex411);
						Exception ex412 = ex411;
						ModUtlGlobalFunctions.ShowErrorMessage(ex412.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblDefBuyingpurpose";
				frmPrgBar.lblStatus.Text = "Copying tblDefBuyingpurpose";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefBuyingpurpose') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefBuyingpurpose on insert into CandelaTrainingMode.dbo.tblDefBuyingpurpose (", dataRow[0]), ") select "), dataRow[0]), " from tblDefBuyingpurpose set identity_insert CandelaTrainingMode.dbo.tblDefBuyingpurpose off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex413)
					{
						ProjectData.SetProjectError(ex413);
						Exception ex414 = ex413;
						ModUtlGlobalFunctions.ShowErrorMessage(ex414.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalespersonCommissionSlab";
				frmPrgBar.lblStatus.Text = "Copying tblSalespersonCommissionSlab";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalespersonCommissionSlab') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalespersonCommissionSlab on insert into CandelaTrainingMode.dbo.tblSalespersonCommissionSlab (", dataRow[0]), ") select "), dataRow[0]), " from tblSalespersonCommissionSlab set identity_insert CandelaTrainingMode.dbo.tblSalespersonCommissionSlab off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex415)
					{
						ProjectData.SetProjectError(ex415);
						Exception ex416 = ex415;
						ModUtlGlobalFunctions.ShowErrorMessage(ex416.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblsalespersoncommissionslabdetail";
				frmPrgBar.lblStatus.Text = "Copying tblsalespersoncommissionslabdetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsalespersoncommissionslabdetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblsalespersoncommissionslabdetail on insert into CandelaTrainingMode.dbo.tblsalespersoncommissionslabdetail (", dataRow[0]), ") select "), dataRow[0]), " from tblsalespersoncommissionslabdetail set identity_insert CandelaTrainingMode.dbo.tblsalespersoncommissionslabdetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex417)
					{
						ProjectData.SetProjectError(ex417);
						Exception ex418 = ex417;
						ModUtlGlobalFunctions.ShowErrorMessage(ex418.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblLicense";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblmultirowdata') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmultirowdata on insert into CandelaTrainingMode.dbo.tblmultirowdata (", dataRow[0]), ") select "), dataRow[0]), " from tblmultirowdata set identity_insert CandelaTrainingMode.dbo.tblmultirowdata off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex419)
					{
						ProjectData.SetProjectError(ex419);
						Exception ex420 = ex419;
						ModUtlGlobalFunctions.ShowErrorMessage(ex420.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblMRPO";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMRPO') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblMRPO (", dataRow[0]), ") select "), dataRow[0]), " from tblMRPO ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex421)
					{
						ProjectData.SetProjectError(ex421);
						Exception ex422 = ex421;
						ModUtlGlobalFunctions.ShowErrorMessage(ex422.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRPO";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRPO') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblRPO (", dataRow[0]), ") select "), dataRow[0]), " from tblRPO ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex423)
					{
						ProjectData.SetProjectError(ex423);
						Exception ex424 = ex423;
						ModUtlGlobalFunctions.ShowErrorMessage(ex424.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRPODetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRPODetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblRPODetail (", dataRow[0]), ") select "), dataRow[0]), " from tblRPODetail ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex425)
					{
						ProjectData.SetProjectError(ex425);
						Exception ex426 = ex425;
						ModUtlGlobalFunctions.ShowErrorMessage(ex426.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblProductGroups";
				frmPrgBar.lblStatus.Text = "Copying tblProductGroups";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductGroups') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblProductGroups on insert into CandelaTrainingMode.dbo.tblProductGroups (", dataRow[0]), ") select "), dataRow[0]), " from tblProductGroups set identity_insert CandelaTrainingMode.dbo.tblProductGroups off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex427)
					{
						ProjectData.SetProjectError(ex427);
						Exception ex428 = ex427;
						ModUtlGlobalFunctions.ShowErrorMessage(ex428.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
			}
			catch (Exception ex429)
			{
				ProjectData.SetProjectError(ex429);
				Exception ex430 = ex429;
				throw ex430;
			}
		}
	}

	private void AddGLConfigTableData()
	{
		checked
		{
			try
			{
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityControlRight";
				frmPrgBar.PB.Maximum++;
				DataRow dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityControlRight') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLSecurityControlRight on insert into CandelaTrainingMode.dbo.tblGLSecurityControlRight (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityControlRight set identity_insert CandelaTrainingMode.dbo.tblGLSecurityControlRight off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityFormControl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityFormControl') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLSecurityFormControl on insert into CandelaTrainingMode.dbo.tblGLSecurityFormControl (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityFormControl set identity_insert CandelaTrainingMode.dbo.tblGLSecurityFormControl off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLConfiguration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLConfiguration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLConfiguration on insert into CandelaTrainingMode.dbo.tblGLConfiguration (", dataRow[0]), ") select "), dataRow[0]), " from tblGLConfiguration set identity_insert CandelaTrainingMode.dbo.tblGLConfiguration off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblCashBankClosing";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCashBankClosing') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCashBankClosing on insert into CandelaTrainingMode.dbo.tblCashBankClosing (", dataRow[0]), ") select "), dataRow[0]), " from tblCashBankClosing set identity_insert CandelaTrainingMode.dbo.tblCashBankClosing off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying cboGlVoucherType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.cboGlVoucherType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.cboGlVoucherType on insert into CandelaTrainingMode.dbo.cboGlVoucherType (", dataRow[0]), ") select "), dataRow[0]), " from cboGlVoucherType set identity_insert CandelaTrainingMode.dbo.cboGlVoucherType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlCOAMain";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlCOAMain') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlCOAMain on insert into CandelaTrainingMode.dbo.tblGlCOAMain (", dataRow[0]), ") select "), dataRow[0]), " from tblGlCOAMain set identity_insert CandelaTrainingMode.dbo.tblGlCOAMain off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlCOAMainSub";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlCOAMainSub') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlCOAMainSub on insert into CandelaTrainingMode.dbo.tblGlCOAMainSub (", dataRow[0]), ") select "), dataRow[0]), " from tblGlCOAMainSub set identity_insert CandelaTrainingMode.dbo.tblGlCOAMainSub off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						ModUtlGlobalFunctions.ShowErrorMessage(ex14.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlCOAMainSubSub";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlCOAMainSubSub') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlCOAMainSubSub on insert into CandelaTrainingMode.dbo.tblGlCOAMainSubSub (", dataRow[0]), ") select "), dataRow[0]), " from tblGlCOAMainSubSub set identity_insert CandelaTrainingMode.dbo.tblGlCOAMainSubSub off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						ModUtlGlobalFunctions.ShowErrorMessage(ex16.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlCOAMainSubSubDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlCOAMainSubSubDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlCOAMainSubSubDetail on insert into CandelaTrainingMode.dbo.tblGlCOAMainSubSubDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblGlCOAMainSubSubDetail set identity_insert CandelaTrainingMode.dbo.tblGlCOAMainSubSubDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						ModUtlGlobalFunctions.ShowErrorMessage(ex18.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefFinancialYear";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefFinancialYear') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlDefFinancialYear on insert into CandelaTrainingMode.dbo.tblGlDefFinancialYear (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefFinancialYear set identity_insert CandelaTrainingMode.dbo.tblGlDefFinancialYear off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						ModUtlGlobalFunctions.ShowErrorMessage(ex20.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefFinancialYearStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefFinancialYearStatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlDefFinancialYearStatus on insert into CandelaTrainingMode.dbo.tblGlDefFinancialYearStatus (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefFinancialYearStatus set identity_insert CandelaTrainingMode.dbo.tblGlDefFinancialYearStatus off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex21)
					{
						ProjectData.SetProjectError(ex21);
						Exception ex22 = ex21;
						ModUtlGlobalFunctions.ShowErrorMessage(ex22.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefGLCostCenter";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefGLCostCenter') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlDefGLCostCenter on insert into CandelaTrainingMode.dbo.tblGlDefGLCostCenter (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefGLCostCenter set identity_insert CandelaTrainingMode.dbo.tblGlDefGLCostCenter off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex23)
					{
						ProjectData.SetProjectError(ex23);
						Exception ex24 = ex23;
						ModUtlGlobalFunctions.ShowErrorMessage(ex24.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefGLNotes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefGLNotes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlDefGLNotes on insert into CandelaTrainingMode.dbo.tblGlDefGLNotes (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefGLNotes set identity_insert CandelaTrainingMode.dbo.tblGlDefGLNotes off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex25)
					{
						ProjectData.SetProjectError(ex25);
						Exception ex26 = ex25;
						ModUtlGlobalFunctions.ShowErrorMessage(ex26.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefLocation";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefLocation') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlDefLocation on insert into CandelaTrainingMode.dbo.tblGlDefLocation (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefLocation set identity_insert CandelaTrainingMode.dbo.tblGlDefLocation off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex27)
					{
						ProjectData.SetProjectError(ex27);
						Exception ex28 = ex27;
						ModUtlGlobalFunctions.ShowErrorMessage(ex28.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlDefVoucherType";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlDefVoucherType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlDefVoucherType on insert into CandelaTrainingMode.dbo.tblGlDefVoucherType (", dataRow[0]), ") select "), dataRow[0]), " from tblGlDefVoucherType set identity_insert CandelaTrainingMode.dbo.tblGlDefVoucherType off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex29)
					{
						ProjectData.SetProjectError(ex29);
						Exception ex30 = ex29;
						ModUtlGlobalFunctions.ShowErrorMessage(ex30.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityForm";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityForm') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLSecurityForm on insert into CandelaTrainingMode.dbo.tblGLSecurityForm (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityForm set identity_insert CandelaTrainingMode.dbo.tblGLSecurityForm off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex31)
					{
						ProjectData.SetProjectError(ex31);
						Exception ex32 = ex31;
						ModUtlGlobalFunctions.ShowErrorMessage(ex32.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityGroup";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityGroup') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLSecurityGroup on insert into CandelaTrainingMode.dbo.tblGLSecurityGroup (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityGroup set identity_insert CandelaTrainingMode.dbo.tblGLSecurityGroup off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex33)
					{
						ProjectData.SetProjectError(ex33);
						Exception ex34 = ex33;
						ModUtlGlobalFunctions.ShowErrorMessage(ex34.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityUser";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityUser') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLSecurityUser on insert into CandelaTrainingMode.dbo.tblGLSecurityUser (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityUser set identity_insert CandelaTrainingMode.dbo.tblGLSecurityUser off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex35)
					{
						ProjectData.SetProjectError(ex35);
						Exception ex36 = ex35;
						ModUtlGlobalFunctions.ShowErrorMessage(ex36.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSecurityUserLocation";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSecurityUserLocation') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLSecurityUserLocation on insert into CandelaTrainingMode.dbo.tblGLSecurityUserLocation (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSecurityUserLocation set identity_insert CandelaTrainingMode.dbo.tblGLSecurityUserLocation off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex37)
					{
						ProjectData.SetProjectError(ex37);
						Exception ex38 = ex37;
						ModUtlGlobalFunctions.ShowErrorMessage(ex38.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSupplierClosingBalance";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSupplierClosingBalance') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSupplierClosingBalance on insert into CandelaTrainingMode.dbo.tblSupplierClosingBalance (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierClosingBalance ")));
					strSQL.AppendLine(" where closing_date >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblSupplierClosingBalance off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex39)
					{
						ProjectData.SetProjectError(ex39);
						Exception ex40 = ex39;
						ModUtlGlobalFunctions.ShowErrorMessage(ex40.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLCustomer_Receipts";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLCustomer_Receipts') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLCustomer_Receipts on insert into CandelaTrainingMode.dbo.tblGLCustomer_Receipts (", dataRow[0]), ") select "), dataRow[0]), " from tblGLCustomer_Receipts ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGLCustomer_Receipts off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex41)
					{
						ProjectData.SetProjectError(ex41);
						Exception ex42 = ex41;
						ModUtlGlobalFunctions.ShowErrorMessage(ex42.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLCustomer_Receipts_Detail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLCustomer_Receipts_Detail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLCustomer_Receipts_Detail on insert into CandelaTrainingMode.dbo.tblGLCustomer_Receipts_Detail (", dataRow[0]), ") select "), dataRow[0]), " from tblGLCustomer_Receipts_Detail ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGLCustomer_Receipts_Detail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex43)
					{
						ProjectData.SetProjectError(ex43);
						Exception ex44 = ex43;
						ModUtlGlobalFunctions.ShowErrorMessage(ex44.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLComputerList";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLComputerList') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLComputerList on insert into CandelaTrainingMode.dbo.tblGLComputerList (", dataRow[0]), ") select "), dataRow[0]), " from tblGLComputerList ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGLComputerList off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex45)
					{
						ProjectData.SetProjectError(ex45);
						Exception ex46 = ex45;
						ModUtlGlobalFunctions.ShowErrorMessage(ex46.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLActivityLog";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLActivityLog') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLActivityLog on insert into CandelaTrainingMode.dbo.tblGLActivityLog (", dataRow[0]), ") select "), dataRow[0]), " from tblGLActivityLog ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGLActivityLog off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex47)
					{
						ProjectData.SetProjectError(ex47);
						Exception ex48 = ex47;
						ModUtlGlobalFunctions.ShowErrorMessage(ex48.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlVoucherDetailHistory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlVoucherDetailHistory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlVoucherDetailHistory on insert into CandelaTrainingMode.dbo.tblGlVoucherDetailHistory (", dataRow[0]), ") select "), dataRow[0]), " from tblGlVoucherDetailHistory ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGlVoucherDetailHistory off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex49)
					{
						ProjectData.SetProjectError(ex49);
						Exception ex50 = ex49;
						ModUtlGlobalFunctions.ShowErrorMessage(ex50.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLVoucherHistory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLVoucherHistory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLVoucherHistory on insert into CandelaTrainingMode.dbo.tblGLVoucherHistory (", dataRow[0]), ") select "), dataRow[0]), " from tblGLVoucherHistory ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGLVoucherHistory off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex51)
					{
						ProjectData.SetProjectError(ex51);
						Exception ex52 = ex51;
						ModUtlGlobalFunctions.ShowErrorMessage(ex52.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLDMLLog";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLDMLLog') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLDMLLog on insert into CandelaTrainingMode.dbo.tblGLDMLLog (", dataRow[0]), ") select "), dataRow[0]), " from tblGLDMLLog ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGLDMLLog off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex53)
					{
						ProjectData.SetProjectError(ex53);
						Exception ex54 = ex53;
						ModUtlGlobalFunctions.ShowErrorMessage(ex54.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSupplier_Payments";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSupplier_Payments') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLSupplier_Payments on insert into CandelaTrainingMode.dbo.tblGLSupplier_Payments (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSupplier_Payments ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGLSupplier_Payments off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex55)
					{
						ProjectData.SetProjectError(ex55);
						Exception ex56 = ex55;
						ModUtlGlobalFunctions.ShowErrorMessage(ex56.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGLSupplier_Payments_Detail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGLSupplier_Payments_Detail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGLSupplier_Payments_Detail on insert into CandelaTrainingMode.dbo.tblGLSupplier_Payments_Detail (", dataRow[0]), ") select "), dataRow[0]), " from tblGLSupplier_Payments_Detail ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGLSupplier_Payments_Detail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex57)
					{
						ProjectData.SetProjectError(ex57);
						Exception ex58 = ex57;
						ModUtlGlobalFunctions.ShowErrorMessage(ex58.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlVoucherTemp";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlVoucherTemp') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlVoucherTemp on insert into CandelaTrainingMode.dbo.tblGlVoucherTemp (", dataRow[0]), ") select "), dataRow[0]), " from tblGlVoucherTemp ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGlVoucherTemp off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex59)
					{
						ProjectData.SetProjectError(ex59);
						Exception ex60 = ex59;
						ModUtlGlobalFunctions.ShowErrorMessage(ex60.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblGlVoucherTempDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGlVoucherTempDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGlVoucherTempDetail on insert into CandelaTrainingMode.dbo.tblGlVoucherTempDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblGlVoucherTempDetail ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblGlVoucherTempDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex61)
					{
						ProjectData.SetProjectError(ex61);
						Exception ex62 = ex61;
						ModUtlGlobalFunctions.ShowErrorMessage(ex62.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tmpTblGLAccountsOpening";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tmpTblGLAccountsOpening') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tmpTblGLAccountsOpening on insert into CandelaTrainingMode.dbo.tmpTblGLAccountsOpening (", dataRow[0]), ") select "), dataRow[0]), " from tmpTblGLAccountsOpening ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tmpTblGLAccountsOpening off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex63)
					{
						ProjectData.SetProjectError(ex63);
						Exception ex64 = ex63;
						ModUtlGlobalFunctions.ShowErrorMessage(ex64.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRptGlCashFlow";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRptGlCashFlow') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblRptGlCashFlow (", dataRow[0]), ") select "), dataRow[0]), " from tblRptGlCashFlow ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex65)
					{
						ProjectData.SetProjectError(ex65);
						Exception ex66 = ex65;
						ModUtlGlobalFunctions.ShowErrorMessage(ex66.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblRptGlCashFlowStander";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblRptGlCashFlowStander') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblRptGlCashFlowStander (", dataRow[0]), ") select "), dataRow[0]), " from tblRptGlCashFlowStander ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex67)
					{
						ProjectData.SetProjectError(ex67);
						Exception ex68 = ex67;
						ModUtlGlobalFunctions.ShowErrorMessage(ex68.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying TblrptGlTrailBalance";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.TblrptGlTrailBalance') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.TblrptGlTrailBalance (", dataRow[0]), ") select "), dataRow[0]), " from TblrptGlTrailBalance ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex69)
					{
						ProjectData.SetProjectError(ex69);
						Exception ex70 = ex69;
						ModUtlGlobalFunctions.ShowErrorMessage(ex70.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblrptGLBSNotes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblrptGLBSNotes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblrptGLBSNotes (", dataRow[0]), ") select "), dataRow[0]), " from tblrptGLBSNotes ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex71)
					{
						ProjectData.SetProjectError(ex71);
						Exception ex72 = ex71;
						ModUtlGlobalFunctions.ShowErrorMessage(ex72.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblrptGLPLNotes";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblrptGLPLNotes') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblrptGLPLNotes (", dataRow[0]), ") select "), dataRow[0]), " from tblrptGLPLNotes ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex73)
					{
						ProjectData.SetProjectError(ex73);
						Exception ex74 = ex73;
						ModUtlGlobalFunctions.ShowErrorMessage(ex74.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblrptGLPLNotesDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblrptGLPLNotesDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblrptGLPLNotesDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblrptGLPLNotesDetail ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex75)
					{
						ProjectData.SetProjectError(ex75);
						Exception ex76 = ex75;
						ModUtlGlobalFunctions.ShowErrorMessage(ex76.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblrptGlVoucher";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblrptGlVoucher') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblrptGlVoucher (", dataRow[0]), ") select "), dataRow[0]), " from tblrptGlVoucher ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex77)
					{
						ProjectData.SetProjectError(ex77);
						Exception ex78 = ex77;
						ModUtlGlobalFunctions.ShowErrorMessage(ex78.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
			}
			catch (Exception ex79)
			{
				ProjectData.SetProjectError(ex79);
				Exception ex80 = ex79;
				throw ex80;
			}
		}
	}

	public object TransferModuleWiseData()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value = 0;
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying Products";
				frmPrgBar.PB.Maximum++;
				DataRow dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProducts') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProducts on insert into CandelaTrainingMode.dbo.tblDefProducts (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProducts  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblDefProducts off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ModUtlGlobalFunctions.ShowErrorMessage(ex2.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblProductItem";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductItem') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblProductItem on insert into CandelaTrainingMode.dbo.tblProductItem (", dataRow[0]), ") select "), dataRow[0]), " from tblProductItem ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblProductItem off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDefProductPrice";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefProductPrice') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefProductPrice on insert into CandelaTrainingMode.dbo.tblDefProductPrice (", dataRow[0]), ") select "), dataRow[0]), " from tblDefProductPrice set identity_insert CandelaTrainingMode.dbo.tblDefProductPrice off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblShopProductInventory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopProductInventory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblShopProductInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblShopProductInventory   ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ModUtlGlobalFunctions.ShowErrorMessage(ex8.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblProductioninventoryhistory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductioninventoryhistory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblProductioninventoryhistory (", dataRow[0]), ") select "), dataRow[0]), " from tblProductioninventoryhistory   ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ModUtlGlobalFunctions.ShowErrorMessage(ex10.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblConflictPrevention";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblConflictPrevention') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblConflictPrevention on insert into CandelaTrainingMode.dbo.tblConflictPrevention (", dataRow[0]), ") select "), dataRow[0]), " from tblConflictPrevention set identity_insert CandelaTrainingMode.dbo.tblConflictPrevention off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex11)
					{
						ProjectData.SetProjectError(ex11);
						Exception ex12 = ex11;
						ModUtlGlobalFunctions.ShowErrorMessage(ex12.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Sales";
				frmPrgBar.lblStatus.Text = "Copying tblsales";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsales') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblsales (", dataRow[0]), ") select "), dataRow[0]), " from tblsales  where 1 = 1  ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex13)
					{
						ProjectData.SetProjectError(ex13);
						Exception ex14 = ex13;
						ModUtlGlobalFunctions.ShowErrorMessage(ex14.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblsaleslineitems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesLineItems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSalesLineItems (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItems where sale_id in (select Sale_id from CandelaTrainingMode.dbo.tblsales) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex15)
					{
						ProjectData.SetProjectError(ex15);
						Exception ex16 = ex15;
						ModUtlGlobalFunctions.ShowErrorMessage(ex16.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesCashTenders";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesCashTenders') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSalesCashTenders (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesCashTenders where SaleId in (select Sale_id from CandelaTrainingMode.dbo.tblsales)  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex17)
					{
						ProjectData.SetProjectError(ex17);
						Exception ex18 = ex17;
						ModUtlGlobalFunctions.ShowErrorMessage(ex18.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesNPTill";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesNPTill') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalesNPTill on insert into CandelaTrainingMode.dbo.tblSalesNPTill (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesNPTill where 1=1  ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblSalesNPTill off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex19)
					{
						ProjectData.SetProjectError(ex19);
						Exception ex20 = ex19;
						ModUtlGlobalFunctions.ShowErrorMessage(ex20.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Setting Up Constraints tblSalesNPTill";
				strSQL = new StringBuilder();
				strSQL.AppendLine("Use CandelaTrainingMode;if not exists(SELECT * FROM syscolumns WHERE id = object_id('tblSalesNPTill') AND NAME = 'isScanned' AND cdefault > 0) ALTER TABLE [dbo].[tblSalesNPTill] ADD  DEFAULT((0)) FOR [IsScanned]");
				try
				{
					SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
				}
				catch (Exception ex21)
				{
					ProjectData.SetProjectError(ex21);
					Exception ex22 = ex21;
					ModUtlGlobalFunctions.ShowErrorMessage(ex22.Message);
					ProjectData.ClearProjectError();
				}
				frmPrgBar.PB.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesLineItemsNPTill";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesLineItemsNPTill') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalesLineItemsNPTill on insert into CandelaTrainingMode.dbo.tblSalesLineItemsNPTill (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItemsNPTill where sale_id in (select Sale_id from CandelaTrainingMode.dbo.tblSalesNPTill) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblSalesLineItemsNPTill off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex23)
					{
						ProjectData.SetProjectError(ex23);
						Exception ex24 = ex23;
						ModUtlGlobalFunctions.ShowErrorMessage(ex24.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesHistory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesHistory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalesHistory on insert into CandelaTrainingMode.dbo.tblSalesHistory (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesHistory  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblSalesHistory off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex25)
					{
						ProjectData.SetProjectError(ex25);
						Exception ex26 = ex25;
						ModUtlGlobalFunctions.ShowErrorMessage(ex26.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesHolding";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesHolding') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine("set identity_insert CandelaTrainingMode.dbo.tblSalesHolding on ");
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSalesHolding (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesHolding  ")));
					strSQL.AppendLine("set identity_insert CandelaTrainingMode.dbo.tblSalesHolding off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex27)
					{
						ProjectData.SetProjectError(ex27);
						Exception ex28 = ex27;
						ModUtlGlobalFunctions.ShowErrorMessage(ex28.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSaleslineitemsHistory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSaleslineitemsHistory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSaleslineitemsHistory (", dataRow[0]), ") select "), dataRow[0]), " from tblSaleslineitemsHistory  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex29)
					{
						ProjectData.SetProjectError(ex29);
						Exception ex30 = ex29;
						ModUtlGlobalFunctions.ShowErrorMessage(ex30.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblOfflineTillSessions";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblOfflineTillSessions') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblOfflineTillSessions on insert into CandelaTrainingMode.dbo.tblOfflineTillSessions (", dataRow[0]), ") select "), dataRow[0]), " from tblOfflineTillSessions  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblOfflineTillSessions off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex31)
					{
						ProjectData.SetProjectError(ex31);
						Exception ex32 = ex31;
						ModUtlGlobalFunctions.ShowErrorMessage(ex32.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesLineItemsHolding";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesLineItemsHolding') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalesLineItemsHolding on insert into CandelaTrainingMode.dbo.tblSalesLineItemsHolding (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItemsHolding  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblSalesLineItemsHolding off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex33)
					{
						ProjectData.SetProjectError(ex33);
						Exception ex34 = ex33;
						ModUtlGlobalFunctions.ShowErrorMessage(ex34.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesStatus";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesStatus') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSalesStatus on insert into CandelaTrainingMode.dbo.tblSalesStatus (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesStatus  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblSalesStatus off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex35)
					{
						ProjectData.SetProjectError(ex35);
						Exception ex36 = ex35;
						ModUtlGlobalFunctions.ShowErrorMessage(ex36.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesReport";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesReport') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblSalesReport (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesReport  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex37)
					{
						ProjectData.SetProjectError(ex37);
						Exception ex38 = ex37;
						ModUtlGlobalFunctions.ShowErrorMessage(ex38.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSaleOrderCustomFieldsDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSaleOrderCustomFieldsDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSaleOrderCustomFieldsDetail on insert into CandelaTrainingMode.dbo.tblSaleOrderCustomFieldsDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblSaleOrderCustomFieldsDetail set identity_insert CandelaTrainingMode.dbo.tblSaleOrderCustomFieldsDetail off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex39)
					{
						ProjectData.SetProjectError(ex39);
						Exception ex40 = ex39;
						ModUtlGlobalFunctions.ShowErrorMessage(ex40.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalesAdvanceOrders";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(4000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesAdvanceOrders') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSalesAdvanceOrders (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesAdvanceOrders ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex41)
					{
						ProjectData.SetProjectError(ex41);
						Exception ex42 = ex41;
						ModUtlGlobalFunctions.ShowErrorMessage(ex42.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblSalesLineItemsAdvanceOrders";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesLineItemsAdvanceOrders') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSalesLineItemsAdvanceOrders (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItemsAdvanceOrders ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex43)
					{
						ProjectData.SetProjectError(ex43);
						Exception ex44 = ex43;
						ModUtlGlobalFunctions.ShowErrorMessage(ex44.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblTempSalesTrendAnalysis";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTempSalesTrendAnalysis') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblTempSalesTrendAnalysis (", dataRow[0]), ") select "), dataRow[0]), " from tblTempSalesTrendAnalysis ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex45)
					{
						ProjectData.SetProjectError(ex45);
						Exception ex46 = ex45;
						ModUtlGlobalFunctions.ShowErrorMessage(ex46.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tbltmpPosReport";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbltmpPosReport') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tbltmpPosReport (", dataRow[0]), ") select "), dataRow[0]), " from tbltmpPosReport ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex47)
					{
						ProjectData.SetProjectError(ex47);
						Exception ex48 = ex47;
						ModUtlGlobalFunctions.ShowErrorMessage(ex48.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying tblSalesRestaurant";
				frmPrgBar.lblStatus.Text = "Copying tblSalesRestaurant";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesRestaurant') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSalesRestaurant (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesRestaurant  where 1 = 1  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex49)
					{
						ProjectData.SetProjectError(ex49);
						Exception ex50 = ex49;
						ModUtlGlobalFunctions.ShowErrorMessage(ex50.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Sales";
				frmPrgBar.lblStatus.Text = "Copying tblsalestemp";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(4000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsalestemp') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblsalestemp (", dataRow[0]), ") select "), dataRow[0]), " from tblsalestemp  where 1 = 1  ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(sale_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex51)
					{
						ProjectData.SetProjectError(ex51);
						Exception ex52 = ex51;
						ModUtlGlobalFunctions.ShowErrorMessage(ex52.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSalesLineItemsTemp";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalesLineItemsTemp') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSalesLineItemsTemp (", dataRow[0]), ") select "), dataRow[0]), " from tblSalesLineItemsTemp where sale_id in (select Sale_id from CandelaTrainingMode.dbo.tblsalestemp) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex53)
					{
						ProjectData.SetProjectError(ex53);
						Exception ex54 = ex53;
						ModUtlGlobalFunctions.ShowErrorMessage(ex54.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblsupplierinvoice";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsupplierinvoice') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblsupplierinvoice (", dataRow[0]), ") select "), dataRow[0]), " from tblsupplierinvoice  where 1 = 1  ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(invoice_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex55)
					{
						ProjectData.SetProjectError(ex55);
						Exception ex56 = ex55;
						ModUtlGlobalFunctions.ShowErrorMessage(ex56.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSupplierInvoiceHistory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSupplierInvoiceHistory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSupplierInvoiceHistory on insert into CandelaTrainingMode.dbo.tblSupplierInvoiceHistory (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierInvoiceHistory set identity_insert CandelaTrainingMode.dbo.tblSupplierInvoiceHistory off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex57)
					{
						ProjectData.SetProjectError(ex57);
						Exception ex58 = ex57;
						ModUtlGlobalFunctions.ShowErrorMessage(ex58.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblSerializedInventory\"\"";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSerializedInventory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSerializedInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblSerializedInventory  where ")));
					strSQL.AppendLine(" BatchNo in (select batch_no from CandelaTrainingMode.dbo.tblsupplierinvoice) and ShopID in (select shop_id from CandelaTrainingMode.dbo.tblsupplierinvoice)");
					strSQL.AppendLine("  ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex59)
					{
						ProjectData.SetProjectError(ex59);
						Exception ex60 = ex59;
						ModUtlGlobalFunctions.ShowErrorMessage(ex60.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Purchase Return";
				frmPrgBar.lblStatus.Text = "Copying tblProductionInventory";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductionInventory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblProductionInventory (", dataRow[0]), ") select "), dataRow[0]), " from tblProductionInventory ")));
					strSQL.AppendLine(" where transaction_date >='" + dtDate.Value.ToString("yyyy-MM-dd") + "' ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex61)
					{
						ProjectData.SetProjectError(ex61);
						Exception ex62 = ex61;
						ModUtlGlobalFunctions.ShowErrorMessage(ex62.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblGRNPosting";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblGRNPosting') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblGRNPosting ON  insert into CandelaTrainingMode.dbo.tblGRNPosting (", dataRow[0]), ") select "), dataRow[0]), " from tblGRNPosting set identity_insert CandelaTrainingMode.dbo.tblGRNPosting Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex63)
					{
						ProjectData.SetProjectError(ex63);
						Exception ex64 = ex63;
						ModUtlGlobalFunctions.ShowErrorMessage(ex64.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Purchase Return";
				frmPrgBar.lblStatus.Text = "Copying tblsuppPurchaseReturn";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblsuppPurchaseReturn') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblsuppPurchaseReturn (", dataRow[0]), ") select "), dataRow[0]), " from tblsuppPurchaseReturn where 1=1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(return_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex65)
					{
						ProjectData.SetProjectError(ex65);
						Exception ex66 = ex65;
						ModUtlGlobalFunctions.ShowErrorMessage(ex66.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Purchase Order";
				frmPrgBar.lblStatus.Text = "Copying tblPurchaseOrders";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPurchaseOrders') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPurchaseOrders (", dataRow[0]), ") select "), dataRow[0]), " from tblPurchaseOrders  where 1 = 1  ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(po_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex67)
					{
						ProjectData.SetProjectError(ex67);
						Exception ex68 = ex67;
						ModUtlGlobalFunctions.ShowErrorMessage(ex68.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblPurchaseOrderDetail";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPurchaseOrderDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPurchaseOrderDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblPurchaseOrderDetail  where ")));
					strSQL.AppendLine(" po_id in (select po_id from CandelaTrainingMode.dbo.tblPurchaseOrders) ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex69)
					{
						ProjectData.SetProjectError(ex69);
						Exception ex70 = ex69;
						ModUtlGlobalFunctions.ShowErrorMessage(ex70.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblPOBudgetLimit";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPOBudgetLimit') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" set identity_insert CandelaTrainingMode.dbo.tblPOBudgetLimit on insert into CandelaTrainingMode.dbo.tblPOBudgetLimit (", dataRow[0]), ") select "), dataRow[0]), " from tblPOBudgetLimit set identity_insert CandelaTrainingMode.dbo.tblPOBudgetLimit off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex71)
					{
						ProjectData.SetProjectError(ex71);
						Exception ex72 = ex71;
						ModUtlGlobalFunctions.ShowErrorMessage(ex72.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblTempPO";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTempPO') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblTempPO (", dataRow[0]), ") select "), dataRow[0]), " from tblTempPO  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex73)
					{
						ProjectData.SetProjectError(ex73);
						Exception ex74 = ex73;
						ModUtlGlobalFunctions.ShowErrorMessage(ex74.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblTempPoPic";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTempPoPic') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblTempPoPic (", dataRow[0]), ") select "), dataRow[0]), " from tblTempPoPic  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex75)
					{
						ProjectData.SetProjectError(ex75);
						Exception ex76 = ex75;
						ModUtlGlobalFunctions.ShowErrorMessage(ex76.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblTempPurchase";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTempPurchase') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblTempPurchase (", dataRow[0]), ") select "), dataRow[0]), " from tblTempPurchase ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex77)
					{
						ProjectData.SetProjectError(ex77);
						Exception ex78 = ex77;
						ModUtlGlobalFunctions.ShowErrorMessage(ex78.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblProductsBlockedforPO";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblProductsBlockedforPO') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblProductsBlockedforPO ON  insert into CandelaTrainingMode.dbo.tblProductsBlockedforPO (", dataRow[0]), ") select "), dataRow[0]), " from tblProductsBlockedforPO set identity_insert CandelaTrainingMode.dbo.tblProductsBlockedforPO Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex79)
					{
						ProjectData.SetProjectError(ex79);
						Exception ex80 = ex79;
						ModUtlGlobalFunctions.ShowErrorMessage(ex80.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Physical Audit";
				frmPrgBar.lblStatus.Text = "Copying tblPhysicalInventoryChecks";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPhysicalInventoryChecks') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPhysicalInventoryChecks (", dataRow[0]), ") select "), dataRow[0]), " from tblPhysicalInventoryChecks where 1 = 1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(check_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex81)
					{
						ProjectData.SetProjectError(ex81);
						Exception ex82 = ex81;
						ModUtlGlobalFunctions.ShowErrorMessage(ex82.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Physical Audit";
				frmPrgBar.lblStatus.Text = "Copying tblPhysicalInventoryItems";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblPhysicalInventoryItems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPhysicalInventoryItems (", dataRow[0]), ") select "), dataRow[0]), " from tblPhysicalInventoryItems where pcheck_id in (select pcheck_id from CandelaTrainingMode.dbo.tblPhysicalInventoryChecks) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex83)
					{
						ProjectData.SetProjectError(ex83);
						Exception ex84 = ex83;
						ModUtlGlobalFunctions.ShowErrorMessage(ex84.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Physical Audit";
				frmPrgBar.lblStatus.Text = "Copying tblAuditRFID";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblAuditRFID') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblAuditRFID on insert into CandelaTrainingMode.dbo.tblAuditRFID (", dataRow[0]), ") select "), dataRow[0]), " from tblAuditRFID where AuditID in (select pcheck_id from CandelaTrainingMode.dbo.tblPhysicalInventoryChecks) set identity_insert CandelaTrainingMode.dbo.tblAuditRFID off")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex85)
					{
						ProjectData.SetProjectError(ex85);
						Exception ex86 = ex85;
						ModUtlGlobalFunctions.ShowErrorMessage(ex86.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying Customer Claims";
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblExchangeRequests";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblExchangeRequests') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblExchangeRequests (", dataRow[0]), ") select "), dataRow[0]), " from tblExchangeRequests  where 1 = 1  ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Issue_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex87)
					{
						ProjectData.SetProjectError(ex87);
						Exception ex88 = ex87;
						ModUtlGlobalFunctions.ShowErrorMessage(ex88.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblExchangeRequestItems";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblExchangeRequestItems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblExchangeRequestItems (", dataRow[0]), ") select "), dataRow[0]), " from tblExchangeRequestItems  where ")));
					strSQL.AppendLine(" erf_id in (select erf_id from CandelaTrainingMode.dbo.tblExchangeRequests) ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex89)
					{
						ProjectData.SetProjectError(ex89);
						Exception ex90 = ex89;
						ModUtlGlobalFunctions.ShowErrorMessage(ex90.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Customer Order & Alteration";
				frmPrgBar.lblStatus.Text = "Copying tblShopOrderAlteration";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopOrderAlteration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblShopOrderAlteration (", dataRow[0]), ") select "), dataRow[0]), " from tblShopOrderAlteration where 1=1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Order_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex91)
					{
						ProjectData.SetProjectError(ex91);
						Exception ex92 = ex91;
						ModUtlGlobalFunctions.ShowErrorMessage(ex92.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Customer Order & Alteration";
				frmPrgBar.lblStatus.Text = "Copying tblShopOrderDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopOrderDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblShopOrderDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblShopOrderDetail where order_altration_id in (select order_altration_id from CandelaTrainingMode.dbo.tblShopOrderAlteration) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex93)
					{
						ProjectData.SetProjectError(ex93);
						Exception ex94 = ex93;
						ModUtlGlobalFunctions.ShowErrorMessage(ex94.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Customer Order & Alteration";
				frmPrgBar.lblStatus.Text = "Copying tblCustomFieldsDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCustomFieldsDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCustomFieldsDetail on insert into CandelaTrainingMode.dbo.tblCustomFieldsDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblCustomFieldsDetail where Order_ID in (select order_altration_id from CandelaTrainingMode.dbo.tblShopOrderAlteration) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblCustomFieldsDetail off  ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex95)
					{
						ProjectData.SetProjectError(ex95);
						Exception ex96 = ex95;
						ModUtlGlobalFunctions.ShowErrorMessage(ex96.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shpt Accounting Transactions";
				frmPrgBar.lblStatus.Text = "Copying tblAccountTransactions";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAccountTransactions') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblAccountTransactions  (", dataRow[0]), ") select "), dataRow[0]), " from tblAccountTransactions where 1=1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(transaction_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex97)
					{
						ProjectData.SetProjectError(ex97);
						Exception ex98 = ex97;
						ModUtlGlobalFunctions.ShowErrorMessage(ex98.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Advance Order";
				frmPrgBar.lblStatus.Text = "Copying tblAdvanceOrder";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAdvanceOrder') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblAdvanceOrder  (", dataRow[0]), ") select "), dataRow[0]), " from tblAdvanceOrder where 1 = 1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(order_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex99)
					{
						ProjectData.SetProjectError(ex99);
						Exception ex100 = ex99;
						ModUtlGlobalFunctions.ShowErrorMessage(ex100.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Advance Order";
				frmPrgBar.lblStatus.Text = "Copying tblAdvanceOrderDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAdvanceOrderDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblAdvanceOrderDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblAdvanceOrderDetail where order_id in (select order_id from CandelaTrainingMode.dbo.tblAdvanceOrder) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex101)
					{
						ProjectData.SetProjectError(ex101);
						Exception ex102 = ex101;
						ModUtlGlobalFunctions.ShowErrorMessage(ex102.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Dispatch Order";
				frmPrgBar.lblStatus.Text = "Copying tblDispatchOrder";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDispatchOrder') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblDispatchOrder  (", dataRow[0]), ") select "), dataRow[0]), " from tblDispatchOrder where 1 = 1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(dispatch_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex103)
					{
						ProjectData.SetProjectError(ex103);
						Exception ex104 = ex103;
						ModUtlGlobalFunctions.ShowErrorMessage(ex104.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Dispatch Order";
				frmPrgBar.lblStatus.Text = "Copying tblDispatchOrderDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDispatchOrderDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblDispatchOrderDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblDispatchOrderDetail where dispatch_id in (select dispatch_id from CandelaTrainingMode.dbo.tblDispatchOrder) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex105)
					{
						ProjectData.SetProjectError(ex105);
						Exception ex106 = ex105;
						ModUtlGlobalFunctions.ShowErrorMessage(ex106.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Warehouse Transfer";
				frmPrgBar.lblStatus.Text = "Copying tblWarehouseTransfer";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblWarehouseTransfer') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblWarehouseTransfer  (", dataRow[0]), ") select "), dataRow[0]), " from tblWarehouseTransfer where 1 = 1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(warehouse_Transfer_Date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex107)
					{
						ProjectData.SetProjectError(ex107);
						Exception ex108 = ex107;
						ModUtlGlobalFunctions.ShowErrorMessage(ex108.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Warehouse Transfer";
				frmPrgBar.lblStatus.Text = "Copying tblWarehouseTransferDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblWarehouseTransferDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblWarehouseTransferDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblWarehouseTransferDetail where 1 = 1 ")));
					strSQL.AppendLine("  and warehouse_Transfer_id in (select warehouse_Transfer_id from CandelaTrainingMode.dbo.tblWarehouseTransfer) ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex109)
					{
						ProjectData.SetProjectError(ex109);
						Exception ex110 = ex109;
						ModUtlGlobalFunctions.ShowErrorMessage(ex110.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Stock Audit";
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblshopStockAudit";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblshopStockAudit') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblshopStockAudit  (", dataRow[0]), ") select "), dataRow[0]), " from tblshopStockAudit where 1 = 1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(shop_stock_audit_Date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex111)
					{
						ProjectData.SetProjectError(ex111);
						Exception ex112 = ex111;
						ModUtlGlobalFunctions.ShowErrorMessage(ex112.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblShopStockAuditDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblShopStockAuditDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblShopStockAuditDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblShopStockAuditDetail  ")));
					strSQL.AppendLine("  where shop_stock_audit_id in (select shop_stock_audit_id from CandelaTrainingMode.dbo.tblWarehouseTransfer) ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex113)
					{
						ProjectData.SetProjectError(ex113);
						Exception ex114 = ex113;
						ModUtlGlobalFunctions.ShowErrorMessage(ex114.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDefDiscounts ";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDiscounts') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefDiscounts on insert into CandelaTrainingMode.dbo.tblDefDiscounts (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDiscounts  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblDefDiscounts off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex115)
					{
						ProjectData.SetProjectError(ex115);
						Exception ex116 = ex115;
						ModUtlGlobalFunctions.ShowErrorMessage(ex116.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDefDiscountProducts ";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefDiscountProducts') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefDiscountProducts on insert into CandelaTrainingMode.dbo.tblDefDiscountProducts (", dataRow[0]), ") select "), dataRow[0]), " from tblDefDiscountProducts where discount_id in (select discount_ID from CandelaTrainingMode.dbo.tblDefDiscounts) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblDefDiscountProducts off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex117)
					{
						ProjectData.SetProjectError(ex117);
						Exception ex118 = ex117;
						ModUtlGlobalFunctions.ShowErrorMessage(ex118.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDiscountTemplateMain ";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDiscountTemplateMain') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDiscountTemplateMain on insert into CandelaTrainingMode.dbo.tblDiscountTemplateMain (", dataRow[0]), ") select "), dataRow[0]), " from tblDiscountTemplateMain where discount_id in (select discount_ID from CandelaTrainingMode.dbo.tblDefDiscounts) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblDiscountTemplateMain off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex119)
					{
						ProjectData.SetProjectError(ex119);
						Exception ex120 = ex119;
						ModUtlGlobalFunctions.ShowErrorMessage(ex120.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDiscountTemplateDetail ";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDiscountTemplateDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" set identity_insert CandelaTrainingMode.dbo.tblDiscountTemplateDetail on  insert into CandelaTrainingMode.dbo.tblDiscountTemplateDetail (", dataRow[0]), ") select "), dataRow[0]), " from tblDiscountTemplateDetail where TEMPLATE_MAIN_ID in (select TEMPLATE_MAIN_ID from CandelaTrainingMode.dbo.tblDiscountTemplateMain) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblDiscountTemplateDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex121)
					{
						ProjectData.SetProjectError(ex121);
						Exception ex122 = ex121;
						ModUtlGlobalFunctions.ShowErrorMessage(ex122.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tbldefdiscountProductsTier";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tbldefdiscountProductsTier') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldefdiscountProductsTier on insert into CandelaTrainingMode.dbo.tbldefdiscountProductsTier(", dataRow[0]), ") select "), dataRow[0]), " from tbldefdiscountProductsTier where discount_id in (select discount_ID from CandelaTrainingMode.dbo.tblDefDiscounts) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tbldefdiscountProductsTier off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex123)
					{
						ProjectData.SetProjectError(ex123);
						Exception ex124 = ex123;
						ModUtlGlobalFunctions.ShowErrorMessage(ex124.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrMaster";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrMaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrMaster on  insert into CandelaTrainingMode.dbo.tblStrMaster  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrMaster where 1 = 1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(str_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrMaster off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex125)
					{
						ProjectData.SetProjectError(ex125);
						Exception ex126 = ex125;
						ModUtlGlobalFunctions.ShowErrorMessage(ex126.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrMasterProductData";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrMasterProductData') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrMasterProductData on insert into CandelaTrainingMode.dbo.tblStrMasterProductData  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrMasterProductData where str_master_id in (select str_master_id from CandelaTrainingMode.dbo.tblStrMaster) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrMasterProductData off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex127)
					{
						ProjectData.SetProjectError(ex127);
						Exception ex128 = ex127;
						ModUtlGlobalFunctions.ShowErrorMessage(ex128.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrMasterShopData";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrMasterShopData') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrMasterShopData on insert into CandelaTrainingMode.dbo.tblStrMasterShopData  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrMasterShopData where str_master_id in (select str_master_id from CandelaTrainingMode.dbo.tblStrMaster) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrMasterShopData off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex129)
					{
						ProjectData.SetProjectError(ex129);
						Exception ex130 = ex129;
						ModUtlGlobalFunctions.ShowErrorMessage(ex130.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrMasterProductShopData";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrMasterProductShopData') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrMasterProductShopData on  insert into CandelaTrainingMode.dbo.tblStrMasterProductShopData  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrMasterProductShopData where str_productdata_id in (select str_productdata_id from CandelaTrainingMode.dbo.tblStrMasterProductData) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrMasterProductShopData off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex131)
					{
						ProjectData.SetProjectError(ex131);
						Exception ex132 = ex131;
						ModUtlGlobalFunctions.ShowErrorMessage(ex132.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrs";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrs') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrs on  insert into CandelaTrainingMode.dbo.tblStrs  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrs where str_master_id in (select str_master_id from CandelaTrainingMode.dbo.tblStrMaster) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrs off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex133)
					{
						ProjectData.SetProjectError(ex133);
						Exception ex134 = ex133;
						ModUtlGlobalFunctions.ShowErrorMessage(ex134.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrItems";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrItems') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblStrItems  (", dataRow[0]), ") select "), dataRow[0]), " from tblStrItems where str_id in (select str_id from CandelaTrainingMode.dbo.tblStrs) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex135)
					{
						ProjectData.SetProjectError(ex135);
						Exception ex136 = ex135;
						ModUtlGlobalFunctions.ShowErrorMessage(ex136.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrItemAdjustment";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrItemAdjustment') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					if (global::Utility.Utility.gblnDataLogEntry)
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrItemAdjustment on  insert into CandelaTrainingMode.dbo.tblStrItemAdjustment(", dataRow[0]), ") select "), dataRow[0]), " from tblStrItemAdjustment where str_item_id in (select str_item_id from CandelaTrainingMode.dbo.tblStrItems) ")));
						strSQL.AppendLine(" and str_ID IN (select str_id from CandelaTrainingMode.dbo.tblstrs)");
						strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrItemAdjustment off  ");
					}
					else
					{
						strSQL = new StringBuilder();
						strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrItemAdjustment on  insert into CandelaTrainingMode.dbo.tblStrItemAdjustment(", dataRow[0]), ") select "), dataRow[0]), " from tblStrItemAdjustment where str_item_id in (select str_item_id from CandelaTrainingMode.dbo.tblStrItems) ")));
						strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrItemAdjustment off  ");
					}
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex137)
					{
						ProjectData.SetProjectError(ex137);
						Exception ex138 = ex137;
						ModUtlGlobalFunctions.ShowErrorMessage(ex138.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrChain";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrChain') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrChain on  insert into CandelaTrainingMode.dbo.tblStrChain(", dataRow[0]), ") select "), dataRow[0]), " from tblStrChain where str_id in (select str_id from CandelaTrainingMode.dbo.tblStrs) ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrChain off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex139)
					{
						ProjectData.SetProjectError(ex139);
						Exception ex140 = ex139;
						ModUtlGlobalFunctions.ShowErrorMessage(ex140.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblProductsBlocked";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblProductsBlocked') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblProductsBlocked(", dataRow[0]), ") select "), dataRow[0]), " from tblProductsBlocked ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex141)
					{
						ProjectData.SetProjectError(ex141);
						Exception ex142 = ex141;
						ModUtlGlobalFunctions.ShowErrorMessage(ex142.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrRequest";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrRequest') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblStrRequest(", dataRow[0]), ") select "), dataRow[0]), " from tblStrRequest  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex143)
					{
						ProjectData.SetProjectError(ex143);
						Exception ex144 = ex143;
						ModUtlGlobalFunctions.ShowErrorMessage(ex144.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Stock Transfers (STR)";
				frmPrgBar.lblStatus.Text = "Copying tblStrRequestDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblStrRequestDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblStrRequestDetail on  insert into CandelaTrainingMode.dbo.tblStrRequestDetail(", dataRow[0]), ") select "), dataRow[0]), " from tblStrRequestDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblStrRequestDetail off   ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex145)
					{
						ProjectData.SetProjectError(ex145);
						Exception ex146 = ex145;
						ModUtlGlobalFunctions.ShowErrorMessage(ex146.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Closing";
				frmPrgBar.lblStatus.Text = "Copying tblShopDailyReport";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblShopDailyReport') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblShopDailyReport  (", dataRow[0]), ") select "), dataRow[0]), " from tblShopDailyReport where 1 = 1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(SDR_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex147)
					{
						ProjectData.SetProjectError(ex147);
						Exception ex148 = ex147;
						ModUtlGlobalFunctions.ShowErrorMessage(ex148.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Closing";
				frmPrgBar.lblStatus.Text = "Copying tblPosCashFlowReport";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPosCashFlowReport') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPosCashFlowReport  (", dataRow[0]), ") select "), dataRow[0]), " from tblPosCashFlowReport where 1 = 1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(SDR_date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex149)
					{
						ProjectData.SetProjectError(ex149);
						Exception ex150 = ex149;
						ModUtlGlobalFunctions.ShowErrorMessage(ex150.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Closing";
				frmPrgBar.lblStatus.Text = "Copying tblDefShopOpenBalance";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDefShopOpenBalance') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblDefShopOpenBalance  (", dataRow[0]), ") select "), dataRow[0]), " from tblDefShopOpenBalance where 1 = 1 ")));
					strSQL.AppendLine(" and convert(datetime, convert(varchar , left(transaction_time,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex151)
					{
						ProjectData.SetProjectError(ex151);
						Exception ex152 = ex151;
						ModUtlGlobalFunctions.ShowErrorMessage(ex152.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Closing";
				frmPrgBar.lblStatus.Text = "Copying tblPOSOpeningBalance";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPOSOpeningBalance') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPOSOpeningBalance  (", dataRow[0]), ") select "), dataRow[0]), " from tblPOSOpeningBalance where 1 = 1 ")));
					strSQL.AppendLine(" and convert(datetime, convert(varchar , left(transaction_time,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex153)
					{
						ProjectData.SetProjectError(ex153);
						Exception ex154 = ex153;
						ModUtlGlobalFunctions.ShowErrorMessage(ex154.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Closing";
				frmPrgBar.lblStatus.Text = "Copying tblShopCashmanagement";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblShopCashmanagement') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblShopCashmanagement  (", dataRow[0]), ") select "), dataRow[0]), " from tblShopCashmanagement where 1 = 1 ")));
					strSQL.AppendLine(" and convert(datetime, convert(varchar , left(start_time,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex155)
					{
						ProjectData.SetProjectError(ex155);
						Exception ex156 = ex155;
						ModUtlGlobalFunctions.ShowErrorMessage(ex156.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Closing";
				frmPrgBar.lblStatus.Text = "Copying tblPOSCashManagement";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPOSCashManagement') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPOSCashManagement  (", dataRow[0]), ") select "), dataRow[0]), " from tblPOSCashManagement where shopclosingid in (select Shopcashid from CandelaTrainingMode.dbo.tblShopCashmanagement) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex157)
					{
						ProjectData.SetProjectError(ex157);
						Exception ex158 = ex157;
						ModUtlGlobalFunctions.ShowErrorMessage(ex158.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Closing";
				frmPrgBar.lblStatus.Text = "Copying tblPOSCashManagementDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPOSCashManagementDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPOSCashManagementDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblPOSCashManagementDetail where  shopclosingid in (select shopclosingid from CandelaTrainingMode.dbo.tblPOSCashManagement) and POSCashManagementID in (select POSCashManagementID from CandelaTrainingMode.dbo.tblPOSCashManagement) ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex159)
					{
						ProjectData.SetProjectError(ex159);
						Exception ex160 = ex159;
						ModUtlGlobalFunctions.ShowErrorMessage(ex160.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Order";
				frmPrgBar.lblStatus.Text = "Copying tblShopOrderAttribute";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblShopOrderAttribute') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblShopOrderAttribute on  insert into CandelaTrainingMode.dbo.tblShopOrderAttribute(", dataRow[0]), ") select "), dataRow[0]), " from tblShopOrderAttribute  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblShopOrderAttribute off   ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex161)
					{
						ProjectData.SetProjectError(ex161);
						Exception ex162 = ex161;
						ModUtlGlobalFunctions.ShowErrorMessage(ex162.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Wastage Detail";
				frmPrgBar.lblStatus.Text = "Copying tblShopWastage";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblShopWastage') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblShopWastage on  insert into CandelaTrainingMode.dbo.tblShopWastage(", dataRow[0]), ") select "), dataRow[0]), " from tblShopWastage  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblShopWastage off   ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex163)
					{
						ProjectData.SetProjectError(ex163);
						Exception ex164 = ex163;
						ModUtlGlobalFunctions.ShowErrorMessage(ex164.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Shop Wastage Detail";
				frmPrgBar.lblStatus.Text = "Copying tblShopWastageDetails";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblShopWastageDetails') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblShopWastageDetails on  insert into CandelaTrainingMode.dbo.tblShopWastageDetails(", dataRow[0]), ") select "), dataRow[0]), " from tblShopWastageDetails  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblShopWastageDetails off   ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex165)
					{
						ProjectData.SetProjectError(ex165);
						Exception ex166 = ex165;
						ModUtlGlobalFunctions.ShowErrorMessage(ex166.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Customer Club Tables";
				frmPrgBar.lblStatus.Text = "Copying tblCampaignMembers";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblCampaignMembers') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine("set identity_insert CandelaTrainingMode.dbo.tblCampaignMembers on ");
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblCampaignMembers  (", dataRow[0]), ") select "), dataRow[0]), " from tblCampaignMembers ")));
					strSQL.AppendLine("set identity_insert CandelaTrainingMode.dbo.tblCampaignMembers off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex167)
					{
						ProjectData.SetProjectError(ex167);
						Exception ex168 = ex167;
						ModUtlGlobalFunctions.ShowErrorMessage(ex168.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblShopVoucherGeneration";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblShopVoucherGeneration') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblShopVoucherGeneration on insert into CandelaTrainingMode.dbo.tblShopVoucherGeneration (", dataRow[0]), ") select "), dataRow[0]), " from tblShopVoucherGeneration where 1=1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Voucher_Date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblShopVoucherGeneration off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex169)
					{
						ProjectData.SetProjectError(ex169);
						Exception ex170 = ex169;
						ModUtlGlobalFunctions.ShowErrorMessage(ex170.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.lblMain.Text = "Copying tblpurchasevoucherposted";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblpurchasevoucherposted') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblpurchasevoucherposted on insert into CandelaTrainingMode.dbo.tblpurchasevoucherposted (", dataRow[0]), ") select "), dataRow[0]), " from tblpurchasevoucherposted  where 1=1 ")));
					strSQL.AppendLine(" and  convert(datetime, convert(varchar , left(Voucher_Date,11),102),102) >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblpurchasevoucherposted off");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex171)
					{
						ProjectData.SetProjectError(ex171);
						Exception ex172 = ex171;
						ModUtlGlobalFunctions.ShowErrorMessage(ex172.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblcreditcardinfo";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblcreditcardinfo') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblcreditcardinfo ON  insert into CandelaTrainingMode.dbo.tblcreditcardinfo (", dataRow[0]), ") select "), dataRow[0]), " from tblcreditcardinfo where sale_id in (select Sale_id from CandelaTrainingMode.dbo.tblsales) set identity_insert CandelaTrainingMode.dbo.tblcreditcardinfo Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex173)
					{
						ProjectData.SetProjectError(ex173);
						Exception ex174 = ex173;
						ModUtlGlobalFunctions.ShowErrorMessage(ex174.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDefMemberCardRenewal";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefMemberCardRenewal') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefMemberCardRenewal ON  insert into CandelaTrainingMode.dbo.tblDefMemberCardRenewal (", dataRow[0]), ") select "), dataRow[0]), " from tblDefMemberCardRenewal set identity_insert CandelaTrainingMode.dbo.tblDefMemberCardRenewal Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex175)
					{
						ProjectData.SetProjectError(ex175);
						Exception ex176 = ex175;
						ModUtlGlobalFunctions.ShowErrorMessage(ex176.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblCardDispatchCategory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCardDispatchCategory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCardDispatchCategory ON  insert into CandelaTrainingMode.dbo.tblCardDispatchCategory (", dataRow[0]), ") select "), dataRow[0]), " from tblCardDispatchCategory set identity_insert CandelaTrainingMode.dbo.tblDefMemberCardRenewal Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex177)
					{
						ProjectData.SetProjectError(ex177);
						Exception ex178 = ex177;
						ModUtlGlobalFunctions.ShowErrorMessage(ex178.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblCardDispatchDtl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblCardDispatchDtl') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCardDispatchDtl ON  insert into CandelaTrainingMode.dbo.tblCardDispatchDtl (", dataRow[0]), ") select "), dataRow[0]), " from tblCardDispatchDtl set identity_insert CandelaTrainingMode.dbo.tblCardDispatchDtl Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex179)
					{
						ProjectData.SetProjectError(ex179);
						Exception ex180 = ex179;
						ModUtlGlobalFunctions.ShowErrorMessage(ex180.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDefTypeCategory";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDefTypeCategory') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDefTypeCategory ON  insert into CandelaTrainingMode.dbo.tblDefTypeCategory (", dataRow[0]), ") select "), dataRow[0]), " from tblDefTypeCategory set identity_insert CandelaTrainingMode.dbo.tblDefTypeCategory Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex181)
					{
						ProjectData.SetProjectError(ex181);
						Exception ex182 = ex181;
						ModUtlGlobalFunctions.ShowErrorMessage(ex182.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblDispatchManagment";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblDispatchManagment') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDispatchManagment ON  insert into CandelaTrainingMode.dbo.tblDispatchManagment (", dataRow[0]), ") select "), dataRow[0]), " from tblDispatchManagment set identity_insert CandelaTrainingMode.dbo.tblDispatchManagment Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex183)
					{
						ProjectData.SetProjectError(ex183);
						Exception ex184 = ex183;
						ModUtlGlobalFunctions.ShowErrorMessage(ex184.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblMemberPointsRedeemed ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberPointsRedeemed') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblMemberPointsRedeemed (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberPointsRedeemed  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex185)
					{
						ProjectData.SetProjectError(ex185);
						Exception ex186 = ex185;
						ModUtlGlobalFunctions.ShowErrorMessage(ex186.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblMemberPointsEarnings ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberPointsEarnings') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblMemberPointsEarnings (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberPointsEarnings ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex187)
					{
						ProjectData.SetProjectError(ex187);
						Exception ex188 = ex187;
						ModUtlGlobalFunctions.ShowErrorMessage(ex188.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblTransType ";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblTransType') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblTransType (", dataRow[0]), ") select "), dataRow[0]), " from tblTransType ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex189)
					{
						ProjectData.SetProjectError(ex189);
						Exception ex190 = ex189;
						ModUtlGlobalFunctions.ShowErrorMessage(ex190.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblMemberComplaint";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberComplaint') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblMemberComplaint ON  insert into CandelaTrainingMode.dbo.tblMemberComplaint (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberComplaint set identity_insert CandelaTrainingMode.dbo.tblMemberComplaint Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex191)
					{
						ProjectData.SetProjectError(ex191);
						Exception ex192 = ex191;
						ModUtlGlobalFunctions.ShowErrorMessage(ex192.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblStatus.Text = "Copying tblMemberComplaintDtl";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblMemberComplaintDtl') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblMemberComplaintDtl ON  insert into CandelaTrainingMode.dbo.tblMemberComplaintDtl (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberComplaintDtl set identity_insert CandelaTrainingMode.dbo.tblMemberComplaintDtl Off ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex193)
					{
						ProjectData.SetProjectError(ex193);
						Exception ex194 = ex193;
						ModUtlGlobalFunctions.ShowErrorMessage(ex194.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Data log";
				frmPrgBar.lblStatus.Text = "Copying tblDataLog";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tbldatalog') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldatalog on insert into CandelaTrainingMode.dbo.tbldatalog  (", dataRow[0]), ") select "), dataRow[0]), " from tbldatalog where 1 = 0 ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tbldatalog off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex195)
					{
						ProjectData.SetProjectError(ex195);
						Exception ex196 = ex195;
						ModUtlGlobalFunctions.ShowErrorMessage(ex196.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Data log";
				frmPrgBar.lblStatus.Text = "Copying tblDataLogShopWise";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDataLogShopWise') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDataLogShopWise on insert into CandelaTrainingMode.dbo.tblDataLogShopWise  (", dataRow[0]), ") select "), dataRow[0]), " from tblDataLogShopWise where 1=0 ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblDataLogShopWise off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex197)
					{
						ProjectData.SetProjectError(ex197);
						Exception ex198 = ex197;
						ModUtlGlobalFunctions.ShowErrorMessage(ex198.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Data log";
				frmPrgBar.lblStatus.Text = "Copying tblSMSLog";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblSMSLog') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblSMSLog on insert into CandelaTrainingMode.dbo.tblSMSLog  (", dataRow[0]), ") select "), dataRow[0]), " from tblSMSLog where 1=0 ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblSMSLog off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex199)
					{
						ProjectData.SetProjectError(ex199);
						Exception ex200 = ex199;
						ModUtlGlobalFunctions.ShowErrorMessage(ex200.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Data log";
				frmPrgBar.lblStatus.Text = "Copying tblDataLogShopWiseTemp";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblDataLogShopWiseTemp') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblDataLogShopWiseTemp on insert into CandelaTrainingMode.dbo.tblDataLogShopWiseTemp  (", dataRow[0]), ") select "), dataRow[0]), " from tblDataLogShopWiseTemp where 1=1 ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblDataLogShopWise off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex201)
					{
						ProjectData.SetProjectError(ex201);
						Exception ex202 = ex201;
						ModUtlGlobalFunctions.ShowErrorMessage(ex202.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Data log";
				frmPrgBar.lblStatus.Text = "Copying tbldatalogTemp";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tbldatalogTemp') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tbldatalogTemp on insert into CandelaTrainingMode.dbo.tbldatalogTemp  (", dataRow[0]), ") select "), dataRow[0]), " from tbldatalogTemp  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tbldatalogTemp off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex203)
					{
						ProjectData.SetProjectError(ex203);
						Exception ex204 = ex203;
						ModUtlGlobalFunctions.ShowErrorMessage(ex204.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Data log";
				frmPrgBar.lblStatus.Text = "Copying tblEventLog";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblEventLog') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblEventLog on insert into CandelaTrainingMode.dbo.tblEventLog  (", dataRow[0]), ") select "), dataRow[0]), " from tblEventLog  where 1=2")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblEventLog off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex205)
					{
						ProjectData.SetProjectError(ex205);
						Exception ex206 = ex205;
						ModUtlGlobalFunctions.ShowErrorMessage(ex206.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Purchase Return";
				frmPrgBar.lblStatus.Text = "Copying tblSupplierInvoiceHold";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblSupplierInvoiceHold') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblSupplierInvoiceHold  (", dataRow[0]), ") select "), dataRow[0]), " from tblSupplierInvoiceHold where 1 = 1 ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex207)
					{
						ProjectData.SetProjectError(ex207);
						Exception ex208 = ex207;
						ModUtlGlobalFunctions.ShowErrorMessage(ex208.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Purchase Return";
				frmPrgBar.lblStatus.Text = "Copying tblPurchaseOrderDetailHold";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPurchaseOrderDetailHold') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPurchaseOrderDetailHold  (", dataRow[0]), ") select "), dataRow[0]), " from tblPurchaseOrderDetailHold where 1 = 1 ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex209)
					{
						ProjectData.SetProjectError(ex209);
						Exception ex210 = ex209;
						ModUtlGlobalFunctions.ShowErrorMessage(ex210.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Purchase Return";
				frmPrgBar.lblStatus.Text = "Copying tblProductionInventoryHold";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblProductionInventoryHold') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblProductionInventoryHold  (", dataRow[0]), ") select "), dataRow[0]), " from tblProductionInventoryHold where 1 = 1 ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex211)
					{
						ProjectData.SetProjectError(ex211);
						Exception ex212 = ex211;
						ModUtlGlobalFunctions.ShowErrorMessage(ex212.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Purchase Return";
				frmPrgBar.lblStatus.Text = "Copying tblPurchaseOrdersHold";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPurchaseOrdersHold') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPurchaseOrdersHold  (", dataRow[0]), ") select "), dataRow[0]), " from tblPurchaseOrdersHold where 1 = 1 ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex213)
					{
						ProjectData.SetProjectError(ex213);
						Exception ex214 = ex213;
						ModUtlGlobalFunctions.ShowErrorMessage(ex214.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying tblCustomerReceiveable";
				frmPrgBar.lblStatus.Text = "Copying tblCustomerReceiveable";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblCustomerReceiveable') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblCustomerReceiveable  (", dataRow[0]), ") select "), dataRow[0]), " from tblCustomerReceiveable  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex215)
					{
						ProjectData.SetProjectError(ex215);
						Exception ex216 = ex215;
						ModUtlGlobalFunctions.ShowErrorMessage(ex216.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying tblBSDummyTable";
				frmPrgBar.lblStatus.Text = "Copying tblBSDummyTable";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblBSDummyTable') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblBSDummyTable  (", dataRow[0]), ") select "), dataRow[0]), " from tblBSDummyTable  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex217)
					{
						ProjectData.SetProjectError(ex217);
						Exception ex218 = ex217;
						ModUtlGlobalFunctions.ShowErrorMessage(ex218.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying tblAlertMessages";
				frmPrgBar.lblStatus.Text = "Copying tblAlertMessages";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAlertMessages') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblAlertMessages on insert into CandelaTrainingMode.dbo.tblAlertMessages  (", dataRow[0]), ") select "), dataRow[0]), " from tblAlertMessages  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblAlertMessages off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex219)
					{
						ProjectData.SetProjectError(ex219);
						Exception ex220 = ex219;
						ModUtlGlobalFunctions.ShowErrorMessage(ex220.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying tblAlertsMaster";
				frmPrgBar.lblStatus.Text = "Copying tblAlertsMaster";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAlertsMaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblAlertsMaster on insert into CandelaTrainingMode.dbo.tblAlertsMaster  (", dataRow[0]), ") select "), dataRow[0]), " from tblAlertsMaster  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblAlertsMaster off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex221)
					{
						ProjectData.SetProjectError(ex221);
						Exception ex222 = ex221;
						ModUtlGlobalFunctions.ShowErrorMessage(ex222.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying tblAlertsDetail";
				frmPrgBar.lblStatus.Text = "Copying tblAlertsDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblAlertsDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblAlertsDetail on insert into CandelaTrainingMode.dbo.tblAlertsDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblAlertsDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblAlertsDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex223)
					{
						ProjectData.SetProjectError(ex223);
						Exception ex224 = ex223;
						ModUtlGlobalFunctions.ShowErrorMessage(ex224.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Employee Attendance";
				frmPrgBar.lblStatus.Text = "Copying tblEmployeeAttendance";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblEmployeeAttendance') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblEmployeeAttendance (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblEmployeeAttendance where attendance_date >='" + dtDate.Value.ToString("yyyy-MM-dd") + "'");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex225)
					{
						ProjectData.SetProjectError(ex225);
						Exception ex226 = ex225;
						ModUtlGlobalFunctions.ShowErrorMessage(ex226.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Balance Sheet Format";
				frmPrgBar.lblStatus.Text = "Copying tblrptBalanceSheet_Formatted";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblrptBalanceSheet_Formatted') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblrptBalanceSheet_Formatted (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblrptBalanceSheet_Formatted ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex227)
					{
						ProjectData.SetProjectError(ex227);
						Exception ex228 = ex227;
						ModUtlGlobalFunctions.ShowErrorMessage(ex228.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Profit and Loss Format";
				frmPrgBar.lblStatus.Text = "Copying tblrptProftAndLossStatement_Formated";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblrptProftAndLossStatement_Formated') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblrptProftAndLossStatement_Formated (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblrptProftAndLossStatement_Formated ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex229)
					{
						ProjectData.SetProjectError(ex229);
						Exception ex230 = ex229;
						ModUtlGlobalFunctions.ShowErrorMessage(ex230.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Account Ledger";
				frmPrgBar.lblStatus.Text = "Copying tblrptAccountLedger";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblrptAccountLedger') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblrptAccountLedger (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblrptAccountLedger ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex231)
					{
						ProjectData.SetProjectError(ex231);
						Exception ex232 = ex231;
						ModUtlGlobalFunctions.ShowErrorMessage(ex232.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Daily Activity";
				frmPrgBar.lblStatus.Text = "Copying tblrptDailyActivity";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblrptDailyActivity') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblrptDailyActivity (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblrptDailyActivity ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex233)
					{
						ProjectData.SetProjectError(ex233);
						Exception ex234 = ex233;
						ModUtlGlobalFunctions.ShowErrorMessage(ex234.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying PAL Dummy Table";
				frmPrgBar.lblStatus.Text = "Copying tblPALDummyTable";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblPALDummyTable') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblPALDummyTable (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblPALDummyTable ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex235)
					{
						ProjectData.SetProjectError(ex235);
						Exception ex236 = ex235;
						ModUtlGlobalFunctions.ShowErrorMessage(ex236.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Bank Position";
				frmPrgBar.lblStatus.Text = "Copying tblRptBankPosition";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblRptBankPosition') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblRptBankPosition (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblRptBankPosition ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex237)
					{
						ProjectData.SetProjectError(ex237);
						Exception ex238 = ex237;
						ModUtlGlobalFunctions.ShowErrorMessage(ex238.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying tblMemberChildren";
				frmPrgBar.lblStatus.Text = "Copying tblMemberChildren";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblMemberChildren') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblMemberChildren on insert into CandelaTrainingMode.dbo.tblMemberChildren  (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberChildren  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblMemberChildren off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex239)
					{
						ProjectData.SetProjectError(ex239);
						Exception ex240 = ex239;
						ModUtlGlobalFunctions.ShowErrorMessage(ex240.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Member Points";
				frmPrgBar.lblStatus.Text = "Copying tblMemberPointsDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblMemberPointsDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblMemberPointsDetail on insert into CandelaTrainingMode.dbo.tblMemberPointsDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberPointsDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblMemberPointsDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex241)
					{
						ProjectData.SetProjectError(ex241);
						Exception ex242 = ex241;
						ModUtlGlobalFunctions.ShowErrorMessage(ex242.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Member Points";
				frmPrgBar.lblStatus.Text = "Copying tblMemberNetPoints";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblMemberNetPoints') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblMemberNetPoints on insert into CandelaTrainingMode.dbo.tblMemberNetPoints  (", dataRow[0]), ") select "), dataRow[0]), " from tblMemberNetPoints  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblMemberNetPoints off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex243)
					{
						ProjectData.SetProjectError(ex243);
						Exception ex244 = ex243;
						ModUtlGlobalFunctions.ShowErrorMessage(ex244.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Sales And Stock";
				frmPrgBar.lblStatus.Text = "Copying tblRptSalesAndStock";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblRptSalesAndStock') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblRptSalesAndStock (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblRptSalesAndStock ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex245)
					{
						ProjectData.SetProjectError(ex245);
						Exception ex246 = ex245;
						ModUtlGlobalFunctions.ShowErrorMessage(ex246.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Barcode Printer Template";
				frmPrgBar.lblStatus.Text = "Copying tblBarcodePrinterTemplate";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblBarcodePrinterTemplate') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblBarcodePrinterTemplate on insert into CandelaTrainingMode.dbo.tblBarcodePrinterTemplate  (", dataRow[0]), ") select "), dataRow[0]), " from tblBarcodePrinterTemplate  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblBarcodePrinterTemplate off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex247)
					{
						ProjectData.SetProjectError(ex247);
						Exception ex248 = ex247;
						ModUtlGlobalFunctions.ShowErrorMessage(ex248.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Barcode Printer Template";
				frmPrgBar.lblStatus.Text = "Copying tblBarcodePrinterTemplateDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblBarcodePrinterTemplateDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblBarcodePrinterTemplateDetail on insert into CandelaTrainingMode.dbo.tblBarcodePrinterTemplateDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblBarcodePrinterTemplateDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblBarcodePrinterTemplateDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex249)
					{
						ProjectData.SetProjectError(ex249);
						Exception ex250 = ex249;
						ModUtlGlobalFunctions.ShowErrorMessage(ex250.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Vandor Account Ledger";
				frmPrgBar.lblStatus.Text = "Copying tblVendorAccountLedgerwithDebitCredit";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblVendorAccountLedgerwithDebitCredit') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					string strSql = "SELECT count(*) FROM sys.identity_columns WHERE OBJECT_NAME(object_id) = 'tblVendorAccountLedgerwithDebitCredit'";
					DataRow dataRow2 = new DALReports().ReturnDataRow(strSql);
					if (dataRow2 != null && Operators.ConditionalCompareObjectEqual(dataRow2[0], "1", TextCompare: false))
					{
						strSQL.AppendLine("set identity_insert CandelaTrainingMode.dbo.tblVendorAccountLedgerwithDebitCredit on");
					}
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblVendorAccountLedgerwithDebitCredit (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tblVendorAccountLedgerwithDebitCredit ");
					if (dataRow2 != null && Operators.ConditionalCompareObjectEqual(dataRow2[0], "1", TextCompare: false))
					{
						strSQL.AppendLine("set identity_insert CandelaTrainingMode.dbo.tblVendorAccountLedgerwithDebitCredit off");
					}
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex251)
					{
						ProjectData.SetProjectError(ex251);
						Exception ex252 = ex251;
						ModUtlGlobalFunctions.ShowErrorMessage(ex252.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Receivable and Payable";
				frmPrgBar.lblStatus.Text = "Copying tbReceivableandPayable";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tbReceivableandPayable') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tbReceivableandPayable (", dataRow[0]), ") ")));
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(" select ", dataRow[0]), "  ")));
					strSQL.AppendLine(" from tbReceivableandPayable ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex253)
					{
						ProjectData.SetProjectError(ex253);
						Exception ex254 = ex253;
						ModUtlGlobalFunctions.ShowErrorMessage(ex254.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Labels";
				frmPrgBar.lblStatus.Text = "Copying TmpLabels";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('TmpLabels') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.TmpLabels on insert into CandelaTrainingMode.dbo.TmpLabels  (", dataRow[0]), ") select "), dataRow[0]), " from TmpLabels  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.TmpLabels off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex255)
					{
						ProjectData.SetProjectError(ex255);
						Exception ex256 = ex255;
						ModUtlGlobalFunctions.ShowErrorMessage(ex256.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmWOCost";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWOCost') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmWOCost on insert into CandelaTrainingMode.dbo.tblmmWOCost  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmWOCost  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmWOCost off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex257)
					{
						ProjectData.SetProjectError(ex257);
						Exception ex258 = ex257;
						ModUtlGlobalFunctions.ShowErrorMessage(ex258.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmGoodsTransfer";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmGoodsTransfer') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmGoodsTransfer on insert into CandelaTrainingMode.dbo.tblmmGoodsTransfer  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmGoodsTransfer  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmGoodsTransfer off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex259)
					{
						ProjectData.SetProjectError(ex259);
						Exception ex260 = ex259;
						ModUtlGlobalFunctions.ShowErrorMessage(ex260.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmGoodsTransferDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmGoodsTransferDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmGoodsTransferDetail on insert into CandelaTrainingMode.dbo.tblmmGoodsTransferDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmGoodsTransferDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmGoodsTransferDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex261)
					{
						ProjectData.SetProjectError(ex261);
						Exception ex262 = ex261;
						ModUtlGlobalFunctions.ShowErrorMessage(ex262.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmGoodsWastage";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmGoodsWastage') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmGoodsWastage on insert into CandelaTrainingMode.dbo.tblmmGoodsWastage  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmGoodsWastage  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmGoodsWastage off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex263)
					{
						ProjectData.SetProjectError(ex263);
						Exception ex264 = ex263;
						ModUtlGlobalFunctions.ShowErrorMessage(ex264.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmMaterialIssueDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmMaterialIssueDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmMaterialIssueDetail on insert into CandelaTrainingMode.dbo.tblmmMaterialIssueDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmMaterialIssueDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmMaterialIssueDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex265)
					{
						ProjectData.SetProjectError(ex265);
						Exception ex266 = ex265;
						ModUtlGlobalFunctions.ShowErrorMessage(ex266.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmMaterialIssueMaster";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmMaterialIssueMaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmMaterialIssueMaster on insert into CandelaTrainingMode.dbo.tblmmMaterialIssueMaster  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmMaterialIssueMaster  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmMaterialIssueMaster off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex267)
					{
						ProjectData.SetProjectError(ex267);
						Exception ex268 = ex267;
						ModUtlGlobalFunctions.ShowErrorMessage(ex268.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmMaterialReturnDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmMaterialReturnDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmMaterialReturnDetail on insert into CandelaTrainingMode.dbo.tblmmMaterialReturnDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmMaterialReturnDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmMaterialReturnDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex269)
					{
						ProjectData.SetProjectError(ex269);
						Exception ex270 = ex269;
						ModUtlGlobalFunctions.ShowErrorMessage(ex270.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmOperatorPayables";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmOperatorPayables') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmOperatorPayables on insert into CandelaTrainingMode.dbo.tblmmOperatorPayables  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmOperatorPayables  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmOperatorPayables off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex271)
					{
						ProjectData.SetProjectError(ex271);
						Exception ex272 = ex271;
						ModUtlGlobalFunctions.ShowErrorMessage(ex272.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmOperatorPayablesDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmOperatorPayablesDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmOperatorPayablesDetail on insert into CandelaTrainingMode.dbo.tblmmOperatorPayablesDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmOperatorPayablesDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmOperatorPayablesDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex273)
					{
						ProjectData.SetProjectError(ex273);
						Exception ex274 = ex273;
						ModUtlGlobalFunctions.ShowErrorMessage(ex274.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmReturnMaterial";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmReturnMaterial') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmReturnMaterial on insert into CandelaTrainingMode.dbo.tblmmReturnMaterial  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmReturnMaterial  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmReturnMaterial off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex275)
					{
						ProjectData.SetProjectError(ex275);
						Exception ex276 = ex275;
						ModUtlGlobalFunctions.ShowErrorMessage(ex276.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmrptworkorder";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmrptworkorder') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(" insert into CandelaTrainingMode.dbo.tblmmrptworkorder  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmrptworkorder  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex277)
					{
						ProjectData.SetProjectError(ex277);
						Exception ex278 = ex277;
						ModUtlGlobalFunctions.ShowErrorMessage(ex278.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmWOMaterialCost";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWOMaterialCost') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmWOMaterialCost on insert into CandelaTrainingMode.dbo.tblmmWOMaterialCost  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmWOMaterialCost  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmWOMaterialCost off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex279)
					{
						ProjectData.SetProjectError(ex279);
						Exception ex280 = ex279;
						ModUtlGlobalFunctions.ShowErrorMessage(ex280.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmWoOperationCost";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWoOperationCost') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmWoOperationCost on insert into CandelaTrainingMode.dbo.tblmmWoOperationCost  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmWoOperationCost  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmWoOperationCost off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex281)
					{
						ProjectData.SetProjectError(ex281);
						Exception ex282 = ex281;
						ModUtlGlobalFunctions.ShowErrorMessage(ex282.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmWOQtyDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWOQtyDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmWOQtyDetail on insert into CandelaTrainingMode.dbo.tblmmWOQtyDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmWOQtyDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmWOQtyDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex283)
					{
						ProjectData.SetProjectError(ex283);
						Exception ex284 = ex283;
						ModUtlGlobalFunctions.ShowErrorMessage(ex284.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmWorkOrderMaster";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWorkOrderMaster') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmWorkOrderMaster on insert into CandelaTrainingMode.dbo.tblmmWorkOrderMaster  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmWorkOrderMaster  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmWorkOrderMaster off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex285)
					{
						ProjectData.SetProjectError(ex285);
						Exception ex286 = ex285;
						ModUtlGlobalFunctions.ShowErrorMessage(ex286.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Production";
				frmPrgBar.lblStatus.Text = "Copying tblmmWOSeqDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblmmWOSeqDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblmmWOSeqDetail on insert into CandelaTrainingMode.dbo.tblmmWOSeqDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblmmWOSeqDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblmmWOSeqDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex287)
					{
						ProjectData.SetProjectError(ex287);
						Exception ex288 = ex287;
						ModUtlGlobalFunctions.ShowErrorMessage(ex288.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Requisition";
				frmPrgBar.lblStatus.Text = "Copying tblCRequisition";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblCRequisition') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCRequisition on insert into CandelaTrainingMode.dbo.tblCRequisition  (", dataRow[0]), ") select "), dataRow[0]), " from tblCRequisition  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblCRequisition off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex289)
					{
						ProjectData.SetProjectError(ex289);
						Exception ex290 = ex289;
						ModUtlGlobalFunctions.ShowErrorMessage(ex290.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Requisition";
				frmPrgBar.lblStatus.Text = "Copying tblCRequistionDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblCRequistionDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("set identity_insert CandelaTrainingMode.dbo.tblCRequistionDetail on insert into CandelaTrainingMode.dbo.tblCRequistionDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblCRequistionDetail  ")));
					strSQL.AppendLine(" set identity_insert CandelaTrainingMode.dbo.tblCRequistionDetail off ");
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex291)
					{
						ProjectData.SetProjectError(ex291);
						Exception ex292 = ex291;
						ModUtlGlobalFunctions.ShowErrorMessage(ex292.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Requisition";
				frmPrgBar.lblStatus.Text = "Copying tblTempPurchaseOrders";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblTempPurchaseOrders') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblTempPurchaseOrders  (", dataRow[0]), ") select "), dataRow[0]), " from tblTempPurchaseOrders  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex293)
					{
						ProjectData.SetProjectError(ex293);
						Exception ex294 = ex293;
						ModUtlGlobalFunctions.ShowErrorMessage(ex294.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				Application.DoEvents();
				frmPrgBar.lblMain.Text = "Copying Requisition";
				frmPrgBar.lblStatus.Text = "Copying tblTempPurchaseOrderDetail";
				frmPrgBar.PB.Maximum++;
				frmPrgBar.PBMain.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('tblTempPurchaseOrderDetail') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblTempPurchaseOrderDetail  (", dataRow[0]), ") select "), dataRow[0]), " from tblTempPurchaseOrderDetail  ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex295)
					{
						ProjectData.SetProjectError(ex295);
						Exception ex296 = ex295;
						ModUtlGlobalFunctions.ShowErrorMessage(ex296.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying tblSalespersonPayments";
				frmPrgBar.lblStatus.Text = "Copying tblSalespersonPayments";
				frmPrgBar.PB.Maximum++;
				dataRow = new DALReports().ReturnDataRow("declare @str varchar(1000) SELECT @str= coalesce(@str + ', ', '') + a.name FROM (SELECT name FROM sys.columns WHERE object_id = OBJECT_ID('dbo.tblSalespersonPayments') ) a select @str ");
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataRow[0])))
				{
					strSQL = new StringBuilder();
					strSQL.AppendLine(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("insert into CandelaTrainingMode.dbo.tblSalespersonPayments (", dataRow[0]), ") select "), dataRow[0]), " from tblSalespersonPayments ")));
					try
					{
						SQLHelper.ExecuteNonQuery(SQLHelper.CON_STR, CommandType.Text, strSQL.ToString(), null);
					}
					catch (Exception ex297)
					{
						ProjectData.SetProjectError(ex297);
						Exception ex298 = ex297;
						ModUtlGlobalFunctions.ShowErrorMessage(ex298.Message);
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
			}
			catch (Exception ex299)
			{
				ProjectData.SetProjectError(ex299);
				Exception ex300 = ex299;
				throw ex300;
			}
			object result = default(object);
			return result;
		}
	}

	public void CopyStoredProcedure()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value++;
				frmPrgBar.PB.Value = 0;
				frmPrgBar.lblMain.Text = "Copying Stored Procedures";
				DataTable dataTable = new DALReports().GetDataTable("select  * from sys.procedures inner join sysobjects on sysobjects.id = sys.procedures.Object_ID where type_desc='SQL_STORED_PROCEDURE' order by sysobjects.name");
				frmPrgBar.PB.Maximum += dataTable.Rows.Count + 10;
				foreach (DataRow row in dataTable.Rows)
				{
					StringBuilder stringBuilder = new StringBuilder();
					DataTable dataTable2 = new DALReports().GetDataTable(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("exec sp_helptext '", row[0]), "'")));
					foreach (DataRow row2 in dataTable2.Rows)
					{
						stringBuilder.Append(RuntimeHelpers.GetObjectValue(row2[0]));
					}
					try
					{
						Application.DoEvents();
						frmPrgBar.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject("Copying ", row[0]));
						SQLHelper.ExecuteNonQuery(bilder.ToString(), CommandType.Text, stringBuilder.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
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
	}

	public void CopyViews()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value = 0;
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying Views";
				DataTable dataTable = new DAL.DALReports().GetDataTable("select  * from sys.views inner join sysobjects on sysobjects.id = sys.Views.Object_ID where category = 0  and is_ms_shipped = 0  and  sysobjects.name like 'V%' order by sysobjects.name");
				frmPrgBar.PB.Maximum += dataTable.Rows.Count + 50;
				DataTable dataTable2 = default(DataTable);
				foreach (DataRow row in dataTable.Rows)
				{
					string text = "";
					string text2 = "";
					string text3 = "";
					while (true)
					{
						text = "";
						text3 = Conversions.ToString(row[0]);
						text = " DECLARE @sql NVARCHAR(MAX)  ";
						text += " SELECT @sql = definition  ";
						text += " FROM  sys.sql_modules ";
						text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(text + " WHERE [object_id] = OBJECT_ID('", Interaction.IIf(Operators.CompareString(text2, "", TextCompare: false) == 0, text3, text2)), "') "));
						text += " Select @sql ";
						if (Operators.CompareString(text2, "", TextCompare: false) == 0)
						{
							text3 = "";
						}
						text2 = "";
						try
						{
							dataTable2 = new DAL.DALReports().GetDataTable(text);
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							ProjectData.ClearProjectError();
						}
						try
						{
							Application.DoEvents();
							frmPrgBar.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject("Copying ", row[0]));
							SQLHelper.ExecuteNonQuery(bilder.ToString(), CommandType.Text, dataTable2.Rows[0][0].ToString(), null);
							if ((Operators.CompareString(text2, "", TextCompare: false) == 0) & (Operators.CompareString(text3, "", TextCompare: false) != 0))
							{
								continue;
							}
						}
						catch (Exception ex3)
						{
							ProjectData.SetProjectError(ex3);
							Exception ex4 = ex3;
							if (ex4.Message.Contains("Invalid object name 'dbo.v"))
							{
								string[] array = ex4.Message.Split('\'');
								text2 = array[1].ToString().Trim().Substring(4);
								ProjectData.ClearProjectError();
								continue;
							}
							ProjectData.ClearProjectError();
						}
						break;
					}
					frmPrgBar.PB.Value++;
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				ModUtlGlobalFunctions.ShowErrorMessage(ex6.Message);
				ProjectData.ClearProjectError();
			}
		}
	}

	public void CopyFunctions()
	{
		checked
		{
			try
			{
				frmPrgBar.PB.Value = 0;
				frmPrgBar.PBMain.Value++;
				frmPrgBar.lblMain.Text = "Copying Functions";
				DataTable dataTable = new DAL.DALReports().GetDataTable("select * from sys.objects where type in ('FN','TF')");
				frmPrgBar.PB.Maximum += dataTable.Rows.Count + 10;
				foreach (DataRow row in dataTable.Rows)
				{
					DataTable dataTable2 = new DAL.DALReports().GetDataTable(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("exec sp_helptext '", row[0]), "'")));
					StringBuilder stringBuilder = new StringBuilder();
					foreach (DataRow row2 in dataTable2.Rows)
					{
						stringBuilder.Append(RuntimeHelpers.GetObjectValue(row2[0]));
					}
					try
					{
						Application.DoEvents();
						frmPrgBar.lblStatus.Text = Conversions.ToString(Operators.ConcatenateObject("Copying ", row[0]));
						SQLHelper.ExecuteNonQuery(bilder.ToString(), CommandType.Text, stringBuilder.ToString(), null);
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
					frmPrgBar.PB.Value++;
				}
				Application.DoEvents();
				frmPrgBar.PBMain.Value++;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				ModUtlGlobalFunctions.ShowErrorMessage(ex4.Message);
				ProjectData.ClearProjectError();
			}
		}
	}
}
