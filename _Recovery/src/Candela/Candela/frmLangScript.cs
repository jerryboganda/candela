using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Janus.Windows.GridEX;
using Janus.Windows.GridEX.EditControls;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Candela;

[DesignerGenerated]
public class frmLangScript : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("btnCompile")]
	private Button _btnCompile;

	private DataTable dtLangScript;

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button1_Click;
			if (_Button1 != null)
			{
				_Button1.Click -= value2;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				_Button1.Click += value2;
			}
		}
	}

	internal virtual Button btnCompile
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnCompile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnCompile_Click;
			if (_btnCompile != null)
			{
				_btnCompile.Click -= value2;
			}
			_btnCompile = value;
			if (_btnCompile != null)
			{
				_btnCompile.Click += value2;
			}
		}
	}

	[DebuggerNonUserCode]
	public frmLangScript()
	{
		base.Load += frmLangScript_Load;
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
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.Button1 = new System.Windows.Forms.Button();
		this.btnCompile = new System.Windows.Forms.Button();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.Button1;
		System.Drawing.Point location = new System.Drawing.Point(55, 54);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		System.Drawing.Size size = new System.Drawing.Size(177, 45);
		button2.Size = size;
		this.Button1.TabIndex = 0;
		this.Button1.Text = "Generate Language Script";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.btnCompile;
		location = new System.Drawing.Point(92, 119);
		button3.Location = location;
		this.btnCompile.Name = "btnCompile";
		System.Windows.Forms.Button button4 = this.btnCompile;
		size = new System.Drawing.Size(109, 23);
		button4.Size = size;
		this.btnCompile.TabIndex = 1;
		this.btnCompile.Text = "Compile Script";
		this.btnCompile.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(292, 160);
		this.ClientSize = size;
		this.Controls.Add(this.btnCompile);
		this.Controls.Add(this.Button1);
		this.Name = "frmLangScript";
		this.Text = "Language Script";
		this.ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		StreamWriter streamWriter = default(StreamWriter);
		foreach (Form openForm in Application.OpenForms)
		{
			if (!(openForm is MDIParent1) & !(openForm is frmLangScript))
			{
				string name = openForm.Name;
				if (ModUtlVariables.strLangSQL == null)
				{
					ModUtlVariables.strLangSQL = new StringBuilder();
				}
				DataTable dataTable = Create_Language_Script(openForm, openForm.Name + "-" + openForm.Text);
				if (!Directory.Exists(Application.StartupPath + "\\LangScript"))
				{
					Directory.CreateDirectory(Application.StartupPath + "\\LangScript");
				}
				if (!File.Exists("\\LangScript\\" + name + ".txt"))
				{
					streamWriter = new StreamWriter(Application.StartupPath + "\\LangScript\\" + name + ".txt");
				}
				else
				{
					streamWriter.Write("");
				}
				streamWriter.Write(ModUtlVariables.strLangSQL.ToString());
				streamWriter.AutoFlush = true;
				ModUtlVariables.strLangSQL = null;
				streamWriter.Close();
				dtLangScript = null;
			}
		}
	}

	private DataTable Create_Language_Script(Control objCtrl, string frmName)
	{
		checked
		{
			string formName = Strings.Mid(frmName, 1, Strings.InStr(frmName, "-") - 1);
			string text = Strings.Mid(frmName, Strings.InStr(frmName, "-") + 1, Strings.Len(frmName));
			if (objCtrl is Form)
			{
				Write_TextFile(objCtrl.Name, "FormTitle", "FormTitle", objCtrl.Text);
			}
			int num = 0;
			foreach (Control control in objCtrl.Controls)
			{
				if (control is Form)
				{
					formName = control.Name;
				}
				if (control.HasChildren)
				{
					if (control is TabControl)
					{
						TabControl tabControl = (TabControl)control;
						foreach (TabPage tabPage in tabControl.TabPages)
						{
							string name = tabPage.Name;
							Write_TextFile(formName, "Tab", tabControl.Name + "." + name, tabPage.Text);
						}
					}
					else if (control is uiListControl)
					{
						uiListControl uiListControl2 = (uiListControl)control;
						Write_TextFile(formName, "utlList", uiListControl2.Name + ".lblHeading", uiListControl2.lblHeading.Text);
					}
					else if (control is GroupBox)
					{
						if (Operators.CompareString(control.Text, "", TextCompare: false) != 0)
						{
							Write_TextFile(formName, "GroupBox", control.Name, control.Text);
						}
					}
					else if (control is uiCtrlReportTemplate)
					{
						uiCtrlReportTemplate uiCtrlReportTemplate2 = (uiCtrlReportTemplate)control;
						Write_TextFile(formName, "utlReportTemplate", uiCtrlReportTemplate2.Name + ".lblRptTemp", uiCtrlReportTemplate2.btnManageTemplate.Text);
					}
					dtLangScript = Create_Language_Script(control, frmName);
				}
				if (control is Label)
				{
					Label label = (Label)control;
					Write_TextFile(formName, "Label", control.Name, control.Text);
				}
				else if (control is GridEX)
				{
					GridEX gridEX = (GridEX)control;
					if (gridEX.DataSource != null)
					{
						int num2 = gridEX.RootTable.Columns.Count - 1;
						int num3 = 0;
						while (true)
						{
							int num4 = num3;
							int num5 = num2;
							if (num4 <= num5)
							{
								if (gridEX.RootTable.Columns[num3].Visible)
								{
									Write_TextFile(formName, "Grid", gridEX.Name + "." + gridEX.RootTable.Columns[num3].Key, gridEX.RootTable.Columns[num3].Caption);
								}
								num3++;
								continue;
							}
							break;
						}
					}
				}
				else if (control is MultiColumnCombo)
				{
					MultiColumnCombo multiColumnCombo = (MultiColumnCombo)control;
					if (multiColumnCombo.DataSource != null)
					{
						int num6 = multiColumnCombo.DropDownList.Columns.Count - 1;
						int num7 = 0;
						while (true)
						{
							int num8 = num7;
							int num5 = num6;
							if (num8 <= num5)
							{
								if (multiColumnCombo.DropDownList.Columns[num7].Visible)
								{
									Write_TextFile(formName, "MultiColumnCombo", multiColumnCombo.Name + "." + multiColumnCombo.DropDownList.Columns[num7].Key, multiColumnCombo.DropDownList.Columns[num7].Caption);
								}
								num7++;
								continue;
							}
							break;
						}
					}
				}
				else if (control is Button)
				{
					Button button = (Button)control;
					Write_TextFile(formName, "CommandButtonToolTip", button.Name, Conversions.ToString(Interaction.IIf(Operators.CompareString(button.Text.Trim(), "", TextCompare: false) == 0, Strings.Mid(button.Name, 4, Strings.Len(button.Name)), button.Text)));
				}
				else if (control is CheckBox)
				{
					CheckBox checkBox = (CheckBox)control;
					Write_TextFile(formName, "CheckBox", checkBox.Name, checkBox.Text);
				}
				else if (control is RadioButton)
				{
					RadioButton radioButton = (RadioButton)control;
					Write_TextFile(formName, "RadioButton", radioButton.Name, radioButton.Text);
				}
				num++;
			}
			return dtLangScript;
		}
	}

	private void Write_TextFile(string FormName, string ControlType, string ControlName, string ControlValue)
	{
		string text = ((Operators.CompareString(ControlName, "Menu", TextCompare: false) != 0) ? ("dbo.GetFormID_LangScript('" + FormName + "')") : "9999");
		ModUtlVariables.strLangSQL.AppendLine("If not Exists(SELECT * FROM tblLanguageBasedControls WHERE FormID = dbo.GetFormID_LangScript('" + FormName + "') AND ControlType='" + ControlType + "' and ControlName='" + ControlName + "' ) \r\n  Begin \r\n  INSERT INTO [dbo].[tblLanguageBasedControls] ([FormID],[ControlType],[ControlName],[ENGL_US],[Urdu_PK],[Arabic_UAE]) \r\n  VALUES (" + text + ",'" + ControlType + "','" + ControlName + "',N'" + Strings.Replace(ControlValue, "'", "''") + "',N'', N'')");
		ModUtlVariables.strLangSQL.AppendLine("End");
		ModUtlVariables.strLangSQL.AppendLine("\r\n");
	}

	private void ExcelExport(DataTable dt)
	{
	}

	private string GetMenuDropdown(ToolStripMenuItem objMenuItem, string formID)
	{
		string result = default(string);
		try
		{
			foreach (object dropDownItem in objMenuItem.DropDownItems)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(dropDownItem);
				if (objectValue is ToolStripDropDownItem)
				{
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(objectValue, null, "Text", new object[0], null, null, null), formID, TextCompare: false))
					{
						result = Conversions.ToString(NewLateBinding.LateGet(objectValue, null, "Name", new object[0], null, null, null));
						return result;
					}
					if (Conversions.ToBoolean(NewLateBinding.LateGet(objectValue, null, "HasDropDownItems", new object[0], null, null, null)))
					{
						GetMenuDropdown((ToolStripMenuItem)objectValue, formID);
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
		return result;
	}

	public string GetMenuName(string formCaption)
	{
		checked
		{
			string name = default(string);
			try
			{
				MDIParent1 mDIParent = new MDIParent1();
				foreach (ToolStripMenuItem item in mDIParent.MenuStrip.Items)
				{
					int num = item.DropDownItems.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						if ((object)item.DropDownItems[num2].GetType() != typeof(ToolStripSeparator) && Operators.CompareString(item.DropDownItems[num2].Text, formCaption, TextCompare: false) == 0)
						{
							name = item.DropDownItems[num2].Name;
							return name;
						}
						num2++;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				throw ex2;
			}
			return name;
		}
	}

	private void btnCompile_Click(object sender, EventArgs e)
	{
		ReadDirectoryFiles(Application.StartupPath + "\\LangScript");
	}

	public object ReadDirectoryFiles(string Directory, string Extension = "*.txt", int Index = 1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		Collection collection = new Collection();
		string[] files = System.IO.Directory.GetFiles(Directory, Extension);
		string[] array = files;
		foreach (string path in array)
		{
			StreamReader streamReader = new StreamReader(path);
			stringBuilder.AppendLine(streamReader.ReadToEnd());
		}
		TextWriter textWriter = default(TextWriter);
		if (!File.Exists("\\LangScript\\CompileScript.sql"))
		{
			textWriter = new StreamWriter(Application.StartupPath + "\\LangScript\\CompileScript.sql");
		}
		else
		{
			textWriter.Write("");
		}
		textWriter.Write(stringBuilder.ToString());
		stringBuilder = null;
		textWriter.Flush();
		textWriter.Close();
		object result = default(object);
		return result;
	}

	private void frmLangScript_Load(object sender, EventArgs e)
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
