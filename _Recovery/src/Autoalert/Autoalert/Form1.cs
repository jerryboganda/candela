using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Autoalert;

[DesignerGenerated]
public class Form1 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("txtServerName")]
	private TextBox _txtServerName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtDBName")]
	private TextBox _txtDBName;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtUserName")]
	private TextBox _txtUserName;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("txtPass")]
	private TextBox _txtPass;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("SaveFileDialog1")]
	private SaveFileDialog _SaveFileDialog1;

	[AccessedThroughProperty("btnUnRegister")]
	private Button _btnUnRegister;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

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

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button2_Click;
			if (_Button2 != null)
			{
				_Button2.Click -= value2;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				_Button2.Click += value2;
			}
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button3_Click;
			if (_Button3 != null)
			{
				_Button3.Click -= value2;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				_Button3.Click += value2;
			}
		}
	}

	internal virtual TextBox txtServerName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtServerName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtServerName = value;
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

	internal virtual TextBox txtDBName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDBName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDBName = value;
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

	internal virtual TextBox txtUserName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtUserName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtUserName = value;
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

	internal virtual TextBox txtPass
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtPass;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtPass = value;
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

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button4_Click;
			if (_Button4 != null)
			{
				_Button4.Click -= value2;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				_Button4.Click += value2;
			}
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = Button5_Click;
			if (_Button5 != null)
			{
				_Button5.Click -= value2;
			}
			_Button5 = value;
			if (_Button5 != null)
			{
				_Button5.Click += value2;
			}
		}
	}

	internal virtual SaveFileDialog SaveFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SaveFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler value2 = SaveFileDialog1_FileOk;
			if (_SaveFileDialog1 != null)
			{
				_SaveFileDialog1.FileOk -= value2;
			}
			_SaveFileDialog1 = value;
			if (_SaveFileDialog1 != null)
			{
				_SaveFileDialog1.FileOk += value2;
			}
		}
	}

	internal virtual Button btnUnRegister
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnUnRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnUnRegister_Click;
			if (_btnUnRegister != null)
			{
				_btnUnRegister.Click -= value2;
			}
			_btnUnRegister = value;
			if (_btnUnRegister != null)
			{
				_btnUnRegister.Click += value2;
			}
		}
	}

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
		}
	}

	[DebuggerNonUserCode]
	public Form1()
	{
		base.Load += Form1_Load;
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
		this.Button2 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.txtServerName = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.txtDBName = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtUserName = new System.Windows.Forms.TextBox();
		this.Label3 = new System.Windows.Forms.Label();
		this.txtPass = new System.Windows.Forms.TextBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.SaveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
		this.btnUnRegister = new System.Windows.Forms.Button();
		this.ComboBox1 = new System.Windows.Forms.ComboBox();
		this.SuspendLayout();
		System.Windows.Forms.Button button = this.Button1;
		System.Drawing.Point location = new System.Drawing.Point(5, 185);
		button.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button2 = this.Button1;
		System.Drawing.Size size = new System.Drawing.Size(87, 23);
		button2.Size = size;
		this.Button1.TabIndex = 0;
		this.Button1.Text = "Button1";
		this.Button1.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button3 = this.Button2;
		location = new System.Drawing.Point(99, 185);
		button3.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button4 = this.Button2;
		size = new System.Drawing.Size(87, 23);
		button4.Size = size;
		this.Button2.TabIndex = 0;
		this.Button2.Text = "Inventory Report";
		this.Button2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button5 = this.Button3;
		location = new System.Drawing.Point(5, 214);
		button5.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button6 = this.Button3;
		size = new System.Drawing.Size(87, 23);
		button6.Size = size;
		this.Button3.TabIndex = 1;
		this.Button3.Text = "Encrypt Connection";
		this.Button3.UseVisualStyleBackColor = true;
		System.Windows.Forms.TextBox textBox = this.txtServerName;
		location = new System.Drawing.Point(103, 17);
		textBox.Location = location;
		this.txtServerName.Name = "txtServerName";
		System.Windows.Forms.TextBox textBox2 = this.txtServerName;
		size = new System.Drawing.Size(234, 21);
		textBox2.Size = size;
		this.txtServerName.TabIndex = 2;
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label = this.Label1;
		location = new System.Drawing.Point(12, 20);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		size = new System.Drawing.Size(88, 13);
		label2.Size = size;
		this.Label1.TabIndex = 3;
		this.Label1.Text = "Server Name:";
		System.Windows.Forms.TextBox textBox3 = this.txtDBName;
		location = new System.Drawing.Point(103, 44);
		textBox3.Location = location;
		this.txtDBName.Name = "txtDBName";
		System.Windows.Forms.TextBox textBox4 = this.txtDBName;
		size = new System.Drawing.Size(234, 21);
		textBox4.Size = size;
		this.txtDBName.TabIndex = 2;
		this.txtDBName.Text = "Candela";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(12, 47);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(71, 13);
		label4.Size = size;
		this.Label2.TabIndex = 3;
		this.Label2.Text = "Data Base:";
		System.Windows.Forms.TextBox textBox5 = this.txtUserName;
		location = new System.Drawing.Point(103, 71);
		textBox5.Location = location;
		this.txtUserName.Name = "txtUserName";
		System.Windows.Forms.TextBox textBox6 = this.txtUserName;
		size = new System.Drawing.Size(234, 21);
		textBox6.Size = size;
		this.txtUserName.TabIndex = 2;
		this.txtUserName.Text = "sa";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label3;
		location = new System.Drawing.Point(12, 74);
		label5.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label6 = this.Label3;
		size = new System.Drawing.Size(75, 13);
		label6.Size = size;
		this.Label3.TabIndex = 3;
		this.Label3.Text = "User Name:";
		System.Windows.Forms.TextBox textBox7 = this.txtPass;
		location = new System.Drawing.Point(103, 98);
		textBox7.Location = location;
		this.txtPass.Name = "txtPass";
		this.txtPass.PasswordChar = '*';
		System.Windows.Forms.TextBox textBox8 = this.txtPass;
		size = new System.Drawing.Size(234, 21);
		textBox8.Size = size;
		this.txtPass.TabIndex = 2;
		this.txtPass.Text = "lumensoft2003";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label4;
		location = new System.Drawing.Point(12, 101);
		label7.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label8 = this.Label4;
		size = new System.Drawing.Size(66, 13);
		label8.Size = size;
		this.Label4.TabIndex = 3;
		this.Label4.Text = "Password:";
		System.Windows.Forms.Button button7 = this.Button4;
		location = new System.Drawing.Point(262, 125);
		button7.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button8 = this.Button4;
		size = new System.Drawing.Size(75, 23);
		button8.Size = size;
		this.Button4.TabIndex = 4;
		this.Button4.Text = "Write File";
		this.Button4.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button button9 = this.Button5;
		location = new System.Drawing.Point(183, 125);
		button9.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button10 = this.Button5;
		size = new System.Drawing.Size(75, 23);
		button10.Size = size;
		this.Button5.TabIndex = 5;
		this.Button5.Text = "Test";
		this.Button5.UseVisualStyleBackColor = true;
		this.btnUnRegister.Font = new System.Drawing.Font("Verdana", 6.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this.btnUnRegister;
		location = new System.Drawing.Point(102, 125);
		button11.Location = location;
		this.btnUnRegister.Name = "btnUnRegister";
		System.Windows.Forms.Button button12 = this.btnUnRegister;
		size = new System.Drawing.Size(75, 23);
		button12.Size = size;
		this.btnUnRegister.TabIndex = 4;
		this.btnUnRegister.Text = "Un Register";
		this.btnUnRegister.UseVisualStyleBackColor = true;
		this.ComboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox1.FormattingEnabled = true;
		this.ComboBox1.Items.AddRange(new object[2] { "Candela", "GL" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox1;
		location = new System.Drawing.Point(12, 126);
		comboBox.Location = location;
		this.ComboBox1.Name = "ComboBox1";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox1;
		size = new System.Drawing.Size(85, 21);
		comboBox2.Size = size;
		this.ComboBox1.TabIndex = 6;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		size = new System.Drawing.Size(352, 155);
		this.ClientSize = size;
		this.Controls.Add(this.ComboBox1);
		this.Controls.Add(this.Button5);
		this.Controls.Add(this.btnUnRegister);
		this.Controls.Add(this.Button4);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.txtPass);
		this.Controls.Add(this.txtUserName);
		this.Controls.Add(this.txtDBName);
		this.Controls.Add(this.txtServerName);
		this.Controls.Add(this.Button3);
		this.Controls.Add(this.Button2);
		this.Controls.Add(this.Button1);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MaximizeBox = false;
		size = new System.Drawing.Size(360, 189);
		this.MaximumSize = size;
		size = new System.Drawing.Size(360, 189);
		this.MinimumSize = size;
		this.Name = "Form1";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Candela Connection Information";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
	}

	private void Button2_Click(object sender, EventArgs e)
	{
	}

	private void Button3_Click(object sender, EventArgs e)
	{
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		txtServerName.Text = Environment.MachineName + "\\SQLExpress";
		ComboBox1.SelectedIndex = 0;
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		if (isConnected("Password=" + txtPass.Text + ";Persist Security Info=True;User ID=" + txtUserName.Text.Trim() + ";Initial Catalog=" + txtDBName.Text.Trim() + ";Data Source=" + txtServerName.Text.Trim() + ""))
		{
			Interaction.MsgBox("Test Connection Succeeded", MsgBoxStyle.Information, "Lumensoft Technologies");
		}
		else
		{
			Interaction.MsgBox("Connection Failed", MsgBoxStyle.Critical, "Lumensoft Technologies");
		}
	}

	public bool isConnected(string ConnectionString)
	{
		bool result;
		try
		{
			SqlConnection sqlConnection = new SqlConnection();
			sqlConnection.ConnectionString = ConnectionString;
			sqlConnection.Open();
			sqlConnection.Close();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical, "Lumensoft Technologies");
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		SaveFileDialog1.FileName = "candela.exe.config";
		if (!isConnected("Password=" + txtPass.Text + ";Persist Security Info=True;User ID=" + txtUserName.Text.Trim() + ";Initial Catalog=" + txtDBName.Text.Trim() + ";Data Source=" + txtServerName.Text.Trim() + ""))
		{
			if (Interaction.MsgBox("Connection with current information is not succeeded\rDo you still want to write the file?", MsgBoxStyle.YesNo, "Lumensoft Technologies") == MsgBoxResult.Yes)
			{
				SaveFileDialog1.ShowDialog();
			}
		}
		else
		{
			SaveFileDialog1.ShowDialog();
		}
	}

	private void SaveFileDialog1_FileOk(object sender, CancelEventArgs e)
	{
		if (WriteConnectionString(SaveFileDialog1.FileName.ToString()))
		{
			Interaction.MsgBox("File writen successfully", MsgBoxStyle.Information, "Lumensoft Technologies");
		}
		else
		{
			e.Cancel = true;
		}
	}

	private bool WriteConnectionString(string FilePath)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = global::Utility.Utility.SymmetricEncryption.Encrypt("Password=" + txtPass.Text + ";Persist Security Info=True;User ID=" + txtUserName.Text + ";Initial Catalog=" + txtDBName.Text + ";Data Source=" + txtServerName.Text + "", "f");
		stringBuilder.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\" ?>");
		stringBuilder.AppendLine("<configuration>");
		stringBuilder.AppendLine("\t<connectionStrings>");
		stringBuilder.AppendLine("    <add connectionString=\"" + text + "\" name=\"CON_STR\"/>");
		stringBuilder.AppendLine("  </connectionStrings>");
		stringBuilder.AppendLine("  <appSettings>");
		stringBuilder.AppendLine("    <add key=\"StrUserName\"  value=\"" + global::Utility.Utility.SymmetricEncryption.Encrypt(txtUserName.Text, "f") + "\"/>");
		stringBuilder.AppendLine("    <add key=\"StrPassword\" value=\"" + global::Utility.Utility.SymmetricEncryption.Encrypt(txtPass.Text, "f") + "\"/>");
		stringBuilder.AppendLine("    <add key=\"StrDBServerName\" value=\"" + txtServerName.Text + "\"/>");
		stringBuilder.AppendLine("    <add key=\"StrDBName\" value=\"" + txtDBName.Text + "\"/>");
		stringBuilder.AppendLine("    <add key=\"ReportPath\" value=\"\\Candela New\\Candela New\\Candela\\Reports\"/>");
		stringBuilder.AppendLine("");
		stringBuilder.AppendLine("  </appSettings>\t");
		stringBuilder.AppendLine("    <system.diagnostics>");
		stringBuilder.AppendLine("        <sources>");
		stringBuilder.AppendLine("            <!-- This section defines the logging configuration for My.Application.Log -->");
		stringBuilder.AppendLine("            <source name=\"DefaultSource\" switchName=\"DefaultSwitch\">");
		stringBuilder.AppendLine("                <listeners>");
		stringBuilder.AppendLine("                    <add name=\"FileLog\"/>");
		stringBuilder.AppendLine("                    <!-- Uncomment the below section to write to the Application Event Log -->");
		stringBuilder.AppendLine("                    <!--<add name=\"EventLog\"/>-->");
		stringBuilder.AppendLine("                </listeners>");
		stringBuilder.AppendLine("            </source>");
		stringBuilder.AppendLine("        </sources>");
		stringBuilder.AppendLine("        <switches>");
		stringBuilder.AppendLine("            <add name=\"DefaultSwitch\" value=\"Information\" />");
		stringBuilder.AppendLine("        </switches>");
		stringBuilder.AppendLine("        <sharedListeners>");
		stringBuilder.AppendLine("            <add name=\"FileLog\"");
		stringBuilder.AppendLine("        type = \"Microsoft.VisualBasic.Logging.FileLogTraceListener, Microsoft.VisualBasic, Version=8.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a, processorArchitecture=MSIL\"");
		stringBuilder.AppendLine("                 initializeData=\"FileLogWriter\"/>");
		stringBuilder.AppendLine("            <!-- Uncomment the below section and replace APPLICATION_NAME with the name of your application to write to the Application Event Log -->");
		stringBuilder.AppendLine("            <!--<add name=\"EventLog\" type=\"System.Diagnostics.EventLogTraceListener\" initializeData=\"APPLICATION_NAME\"/> -->");
		stringBuilder.AppendLine("        </sharedListeners>");
		stringBuilder.AppendLine("    </system.diagnostics>");
		stringBuilder.AppendLine("</configuration>");
		bool result;
		try
		{
			StreamWriter streamWriter = new StreamWriter(FilePath);
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.AutoFlush = true;
			streamWriter.Close();
			result = true;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox("In Writing connection string: " + ex2.Message);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private void btnUnRegister_Click(object sender, EventArgs e)
	{
		SqlConnection sqlConnection = new SqlConnection();
		try
		{
			if (Interaction.MsgBox("This step will Un-Register candela.\rDo you want to proceed?", MsgBoxStyle.YesNo | MsgBoxStyle.Question, "Lumensoft Technologies") == MsgBoxResult.Yes && Interaction.MsgBox("Its not possible to rollback this step.\rDo you still want to proceed?", MsgBoxStyle.Exclamation | MsgBoxStyle.YesNo, "Lumensoft Technologies") == MsgBoxResult.Yes)
			{
				SqlCommand sqlCommand = new SqlCommand();
				string empty = string.Empty;
				sqlConnection.ConnectionString = "Password=" + txtPass.Text + ";Persist Security Info=True;User ID=" + txtUserName.Text.Trim() + ";Initial Catalog=" + txtDBName.Text.Trim() + ";Data Source=" + txtServerName.Text.Trim() + "";
				sqlConnection.Open();
				sqlCommand.Connection = sqlConnection;
				empty = ((ComboBox1.SelectedIndex != 0) ? "UPDATE tblGLConfiguration SET config_value = '' WHERE (config_name = 'GL_ID')" : "UPDATE tblRCMSConfiguration SET config_value = '' WHERE (config_name = 'CANDELA_ID')");
				sqlCommand.CommandText = empty;
				sqlCommand.ExecuteNonQuery();
				empty = ((ComboBox1.SelectedIndex != 0) ? "UPDATE tblGLConfiguration SET config_value = '' WHERE (config_name = 'GL_ID1')" : "UPDATE tblRCMSConfiguration SET config_value = '' WHERE (config_name = 'CANDELA_ID1')");
				sqlCommand.CommandText = empty;
				sqlCommand.ExecuteNonQuery();
				empty = ((ComboBox1.SelectedIndex != 0) ? "UPDATE tblGLConfiguration SET config_value = '' WHERE (config_name = 'GL_ID2')" : "UPDATE tblRCMSConfiguration SET config_value = '' WHERE (config_name = 'CANDELA_ID2')");
				sqlCommand.CommandText = empty;
				sqlCommand.ExecuteNonQuery();
				empty = ((ComboBox1.SelectedIndex != 0) ? "UPDATE tblGLConfiguration SET config_value = '' WHERE (config_name = 'GL_ID3')" : "UPDATE tblRCMSConfiguration SET config_value = '' WHERE (config_name = 'CANDELA_ID3')");
				sqlCommand.CommandText = empty;
				sqlCommand.ExecuteNonQuery();
				sqlConnection.Close();
				Interaction.MsgBox("Candela has been Un-Registered successfully.", MsgBoxStyle.Information, "Lumensoft Technologies");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox(ex2.Message, MsgBoxStyle.Critical);
			ProjectData.ClearProjectError();
		}
		finally
		{
			if (sqlConnection.State == ConnectionState.Open)
			{
				sqlConnection.Close();
			}
		}
	}
}
