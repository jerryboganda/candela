using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmGridTemplateSettings : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("optSave")]
	private RadioButton _optSave;

	[AccessedThroughProperty("optClearAll")]
	private RadioButton _optClearAll;

	[AccessedThroughProperty("optDeleteSpecific")]
	private RadioButton _optDeleteSpecific;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("chk")]
	private CheckBox _chk;

	[AccessedThroughProperty("lstColumns")]
	private CheckedListBox _lstColumns;

	[AccessedThroughProperty("btnOk")]
	private Button _btnOk;

	private GridEX _MyGrid;

	private string _FormName;

	internal virtual RadioButton optSave
	{
		[DebuggerNonUserCode]
		get
		{
			return _optSave;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optSave = value;
		}
	}

	internal virtual RadioButton optClearAll
	{
		[DebuggerNonUserCode]
		get
		{
			return _optClearAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_optClearAll = value;
		}
	}

	internal virtual RadioButton optDeleteSpecific
	{
		[DebuggerNonUserCode]
		get
		{
			return _optDeleteSpecific;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = optDeleteSpecific_CheckedChanged;
			if (_optDeleteSpecific != null)
			{
				_optDeleteSpecific.CheckedChanged -= value2;
			}
			_optDeleteSpecific = value;
			if (_optDeleteSpecific != null)
			{
				_optDeleteSpecific.CheckedChanged += value2;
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

	internal virtual CheckBox chk
	{
		[DebuggerNonUserCode]
		get
		{
			return _chk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_chk = value;
		}
	}

	internal virtual CheckedListBox lstColumns
	{
		[DebuggerNonUserCode]
		get
		{
			return _lstColumns;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lstColumns = value;
		}
	}

	internal virtual Button btnOk
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOk;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOk_Click;
			if (_btnOk != null)
			{
				_btnOk.Click -= value2;
			}
			_btnOk = value;
			if (_btnOk != null)
			{
				_btnOk.Click += value2;
			}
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.optSave = new System.Windows.Forms.RadioButton();
		this.optClearAll = new System.Windows.Forms.RadioButton();
		this.optDeleteSpecific = new System.Windows.Forms.RadioButton();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.chk = new System.Windows.Forms.CheckBox();
		this.lstColumns = new System.Windows.Forms.CheckedListBox();
		this.btnOk = new System.Windows.Forms.Button();
		this.Panel1.SuspendLayout();
		this.SuspendLayout();
		this.optSave.AutoSize = true;
		this.optSave.Checked = true;
		this.optSave.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton = this.optSave;
		System.Drawing.Point location = new System.Drawing.Point(12, 12);
		radioButton.Location = location;
		this.optSave.Name = "optSave";
		System.Windows.Forms.RadioButton radioButton2 = this.optSave;
		System.Drawing.Size size = new System.Drawing.Size(54, 17);
		radioButton2.Size = size;
		this.optSave.TabIndex = 2;
		this.optSave.TabStop = true;
		this.optSave.Text = "Save";
		this.optSave.UseVisualStyleBackColor = true;
		this.optClearAll.AutoSize = true;
		this.optClearAll.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton3 = this.optClearAll;
		location = new System.Drawing.Point(12, 35);
		radioButton3.Location = location;
		this.optClearAll.Name = "optClearAll";
		System.Windows.Forms.RadioButton radioButton4 = this.optClearAll;
		size = new System.Drawing.Size(137, 17);
		radioButton4.Size = size;
		this.optClearAll.TabIndex = 3;
		this.optClearAll.TabStop = true;
		this.optClearAll.Text = "Clear All Templates";
		this.optClearAll.UseVisualStyleBackColor = true;
		this.optDeleteSpecific.AutoSize = true;
		this.optDeleteSpecific.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.RadioButton radioButton5 = this.optDeleteSpecific;
		location = new System.Drawing.Point(12, 58);
		radioButton5.Location = location;
		this.optDeleteSpecific.Name = "optDeleteSpecific";
		System.Windows.Forms.RadioButton radioButton6 = this.optDeleteSpecific;
		size = new System.Drawing.Size(110, 17);
		radioButton6.Size = size;
		this.optDeleteSpecific.TabIndex = 4;
		this.optDeleteSpecific.TabStop = true;
		this.optDeleteSpecific.Text = "Delete Specific";
		this.optDeleteSpecific.UseVisualStyleBackColor = true;
		this.Panel1.AutoScroll = true;
		this.Panel1.Controls.Add(this.chk);
		this.Panel1.Controls.Add(this.lstColumns);
		this.Panel1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Panel panel = this.Panel1;
		location = new System.Drawing.Point(155, 10);
		panel.Location = location;
		this.Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this.Panel1;
		size = new System.Drawing.Size(199, 305);
		panel2.Size = size;
		this.Panel1.TabIndex = 5;
		this.chk.AutoSize = true;
		System.Windows.Forms.CheckBox checkBox = this.chk;
		location = new System.Drawing.Point(13, 4);
		checkBox.Location = location;
		this.chk.Name = "chk";
		System.Windows.Forms.CheckBox checkBox2 = this.chk;
		size = new System.Drawing.Size(118, 17);
		checkBox2.Size = size;
		this.chk.TabIndex = 6;
		this.chk.Text = "Check/UnCheck";
		this.chk.UseVisualStyleBackColor = true;
		this.lstColumns.CheckOnClick = true;
		this.lstColumns.FormattingEnabled = true;
		System.Windows.Forms.CheckedListBox checkedListBox = this.lstColumns;
		location = new System.Drawing.Point(11, 25);
		checkedListBox.Location = location;
		this.lstColumns.Name = "lstColumns";
		System.Windows.Forms.CheckedListBox checkedListBox2 = this.lstColumns;
		size = new System.Drawing.Size(174, 260);
		checkedListBox2.Size = size;
		this.lstColumns.TabIndex = 5;
		this.btnOk.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this.btnOk;
		location = new System.Drawing.Point(12, 81);
		button.Location = location;
		this.btnOk.Name = "btnOk";
		System.Windows.Forms.Button button2 = this.btnOk;
		size = new System.Drawing.Size(137, 26);
		button2.Size = size;
		this.btnOk.TabIndex = 6;
		this.btnOk.Text = "OK";
		this.btnOk.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(155, 113);
		this.ClientSize = size;
		this.Controls.Add(this.btnOk);
		this.Controls.Add(this.Panel1);
		this.Controls.Add(this.optDeleteSpecific);
		this.Controls.Add(this.optClearAll);
		this.Controls.Add(this.optSave);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
		this.KeyPreview = true;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmGridTemplateSettings";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Grid Template Settings";
		this.Panel1.ResumeLayout(false);
		this.Panel1.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	public frmGridTemplateSettings()
	{
		base.KeyDown += frmGridTemplateSettings_KeyDown;
		base.KeyPress += frmGridTemplateSettings_KeyPress;
		base.KeyUp += frmGridTemplateSettings_KeyUp;
		base.Load += frmGridTemplateSettings_Load;
		__ENCAddToList(this);
		InitializeComponent();
	}

	public frmGridTemplateSettings(GridEX grd, string frmName)
		: this()
	{
		_MyGrid = grd;
		_FormName = frmName;
	}

	private void btnOk_Click(object sender, EventArgs e)
	{
		if (optSave.Checked)
		{
			ModUtlGlobalFunctions.saveGridTemplatete(_MyGrid, _FormName);
		}
		else if (optClearAll.Checked)
		{
			ModUtlGlobalFunctions.deleteGridTemplates(_MyGrid.Name, _FormName);
		}
		else if (optDeleteSpecific.Checked)
		{
			bool flag = false;
			string text = "";
			foreach (object checkedItem in lstColumns.CheckedItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(checkedItem);
				if (Operators.CompareString(objectValue.ToString(), "Default", TextCompare: false) != 0)
				{
					text = text + "'" + objectValue.ToString() + "',";
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				ModUtlGlobalFunctions.deleteDefault(_MyGrid.Name, _FormName, "", msgHide: false);
				lstColumns.Items.Remove("Default");
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMSGSpecificTemplatesDeleted"));
				Close();
				return;
			}
			text = text.Substring(0, checked(Strings.Len(text) - 1));
			string strSql = "Select TEMPLATE_MAIN_ID From tblReportTemplateMain Where TEMPLATE_NAME In (" + text + ") AND REPORT_REFERENCE = '" + _FormName + "'";
			DALReports dALReports = new DALReports();
			DataTable dataTable = dALReports.GetDataTable(strSql);
			string text2 = default(string);
			foreach (DataRow row in dataTable.Rows)
			{
				text2 += row["TEMPLATE_MAIN_ID"].ToString();
			}
			ModUtlGlobalFunctions.deleteSpecific(_MyGrid.Name, _FormName, text2);
			ModUtlGlobalFunctions.ShowValidationMessage(ModUtlGlobalFunctions.GetMessageString("gMSGSpecificTemplatesDeleted"));
		}
		Close();
	}

	private void optDeleteSpecific_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (optDeleteSpecific.Checked)
			{
				lstColumns.Items.Clear();
				Width = 370;
				Height = 354;
				string searchPattern = Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + _MyGrid.Name + "_" + _FormName + "$*";
				string[] files = Directory.GetFiles(Application.StartupPath + "\\GridLayouts\\", searchPattern);
				int num = 0;
				int num2 = files.Length - 1;
				num = 0;
				string text = default(string);
				while (true)
				{
					int num3 = num;
					int num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					text = text + Strings.Split(files[num], "$")[1].ToString() + ",";
					num++;
				}
				if (File.Exists(Application.StartupPath + "\\GridLayouts\\" + Conversions.ToString(ModUtlVariables.gObjUserInfo.GroupInfo.GroupID) + "_" + _MyGrid.Name + "_" + _FormName))
				{
					lstColumns.Items.Add("Default");
				}
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					return;
				}
				string strSql = "Select TEMPLATE_NAME, TEMPLATE_MAIN_ID From tblReportTemplateMain Where TEMPLATE_MAIN_ID In (" + text.Substring(0, Strings.Len(text) - 1) + ")";
				DALReports dALReports = new DALReports();
				DataTable dataTable = dALReports.GetDataTable(strSql);
				{
					foreach (DataRow row in dataTable.Rows)
					{
						lstColumns.Items.Add(row["TEMPLATE_NAME"].ToString());
					}
					return;
				}
			}
			Width = 163;
			Height = 152;
		}
	}

	private void frmGridTemplateSettings_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void frmGridTemplateSettings_KeyPress(object sender, KeyPressEventArgs e)
	{
	}

	private void frmGridTemplateSettings_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void frmGridTemplateSettings_Load(object sender, EventArgs e)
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
	}
}
