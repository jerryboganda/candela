using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Candela.HOWebService;
using Candela.My;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela;

[DesignerGenerated]
public class frmCustomerComent : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("txtcoments")]
	private TextBox _txtcoments;

	[AccessedThroughProperty("btnUpdate")]
	private Button _btnUpdate;

	[AccessedThroughProperty("txtcustomercode")]
	private TextBox _txtcustomercode;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("txtcustomername")]
	private TextBox _txtcustomername;

	[AccessedThroughProperty("lblname")]
	private Label _lblname;

	[AccessedThroughProperty("btnExitHelp")]
	private Button _btnExitHelp;

	[AccessedThroughProperty("btnOSK")]
	private Button _btnOSK;

	private string Con_Str;

	private Process OSK;

	private NameValueCollection mobjControlList;

	private int _userid;

	private int _CustomerId;

	private int _CustomerShopId;

	private string _CustomerName;

	private string _CustomerComment;

	private string _CustomerCode;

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

	internal virtual TextBox txtcoments
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtcoments;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			KeyEventHandler value2 = TextBox1_KeyDown;
			if (_txtcoments != null)
			{
				_txtcoments.KeyDown -= value2;
			}
			_txtcoments = value;
			if (_txtcoments != null)
			{
				_txtcoments.KeyDown += value2;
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
			EventHandler value2 = btnUpdate_Click;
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

	internal virtual TextBox txtcustomercode
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtcustomercode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtcustomercode = value;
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

	internal virtual TextBox txtcustomername
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtcustomername;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtcustomername = value;
		}
	}

	internal virtual Label lblname
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblname;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblname = value;
		}
	}

	internal virtual Button btnExitHelp
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnExitHelp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnExitHelp_Click;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click -= value2;
			}
			_btnExitHelp = value;
			if (_btnExitHelp != null)
			{
				_btnExitHelp.Click += value2;
			}
		}
	}

	internal virtual Button btnOSK
	{
		[DebuggerNonUserCode]
		get
		{
			return _btnOSK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler value2 = btnOSK_Click;
			if (_btnOSK != null)
			{
				_btnOSK.Click -= value2;
			}
			_btnOSK = value;
			if (_btnOSK != null)
			{
				_btnOSK.Click += value2;
			}
		}
	}

	public int userid
	{
		get
		{
			return _userid;
		}
		set
		{
			_userid = value;
		}
	}

	public int CustomerId
	{
		get
		{
			return _CustomerId;
		}
		set
		{
			_CustomerId = value;
		}
	}

	public int CustomerShopId
	{
		get
		{
			return _CustomerShopId;
		}
		set
		{
			_CustomerShopId = value;
		}
	}

	public string CustomerName
	{
		get
		{
			return _CustomerName;
		}
		set
		{
			_CustomerName = value;
		}
	}

	public string CustomerComment
	{
		get
		{
			return _CustomerComment;
		}
		set
		{
			_CustomerComment = value;
		}
	}

	public string CustomerCode
	{
		get
		{
			return _CustomerCode;
		}
		set
		{
			_CustomerCode = value;
		}
	}

	public frmCustomerComent()
	{
		base.KeyDown += frmCustomerComent_KeyDown;
		base.Load += frmCustomerComent_Load1;
		__ENCAddToList(this);
		Con_Str = string.Empty;
		_CustomerComment = "";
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
		this.txtcoments = new System.Windows.Forms.TextBox();
		this.btnUpdate = new System.Windows.Forms.Button();
		this.txtcustomercode = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.txtcustomername = new System.Windows.Forms.TextBox();
		this.lblname = new System.Windows.Forms.Label();
		this.btnExitHelp = new System.Windows.Forms.Button();
		this.btnOSK = new System.Windows.Forms.Button();
		this.SuspendLayout();
		this.Label1.AutoSize = true;
		this.Label1.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label = this.Label1;
		System.Drawing.Point location = new System.Drawing.Point(14, 170);
		label.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label2 = this.Label1;
		System.Drawing.Size size = new System.Drawing.Size(56, 13);
		label2.Size = size;
		this.Label1.TabIndex = 2;
		this.Label1.Text = "Comments";
		this.txtcoments.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.txtcoments;
		location = new System.Drawing.Point(149, 146);
		textBox.Location = location;
		this.txtcoments.Multiline = true;
		this.txtcoments.Name = "txtcoments";
		System.Windows.Forms.TextBox textBox2 = this.txtcoments;
		size = new System.Drawing.Size(315, 128);
		textBox2.Size = size;
		this.txtcoments.TabIndex = 3;
		System.Windows.Forms.Button button = this.btnUpdate;
		location = new System.Drawing.Point(416, 280);
		button.Location = location;
		this.btnUpdate.Name = "btnUpdate";
		System.Windows.Forms.Button button2 = this.btnUpdate;
		size = new System.Drawing.Size(48, 48);
		button2.Size = size;
		this.btnUpdate.TabIndex = 10;
		this.btnUpdate.Tag = "HideText";
		this.btnUpdate.UseVisualStyleBackColor = true;
		this.txtcustomercode.Enabled = false;
		this.txtcustomercode.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.txtcustomercode;
		location = new System.Drawing.Point(148, 60);
		textBox3.Location = location;
		this.txtcustomercode.Name = "txtcustomercode";
		System.Windows.Forms.TextBox textBox4 = this.txtcustomercode;
		size = new System.Drawing.Size(316, 33);
		textBox4.Size = size;
		this.txtcustomercode.TabIndex = 12;
		this.Label2.AutoSize = true;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label3 = this.Label2;
		location = new System.Drawing.Point(13, 70);
		label3.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label4 = this.Label2;
		size = new System.Drawing.Size(79, 13);
		label4.Size = size;
		this.Label2.TabIndex = 11;
		this.Label2.Text = "Customer Code";
		this.txtcustomername.Enabled = false;
		this.txtcustomername.Font = new System.Drawing.Font("Microsoft Sans Serif", 17f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.txtcustomername;
		location = new System.Drawing.Point(148, 103);
		textBox5.Location = location;
		this.txtcustomername.Name = "txtcustomername";
		System.Windows.Forms.TextBox textBox6 = this.txtcustomername;
		size = new System.Drawing.Size(316, 33);
		textBox6.Size = size;
		this.txtcustomername.TabIndex = 14;
		this.lblname.AutoSize = true;
		this.lblname.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label5 = this.lblname;
		location = new System.Drawing.Point(13, 113);
		label5.Location = location;
		this.lblname.Name = "lblname";
		System.Windows.Forms.Label label6 = this.lblname;
		size = new System.Drawing.Size(82, 13);
		label6.Size = size;
		this.lblname.TabIndex = 13;
		this.lblname.Text = "Customer Name";
		this.btnExitHelp.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button3 = this.btnExitHelp;
		location = new System.Drawing.Point(423, 6);
		button3.Location = location;
		this.btnExitHelp.Name = "btnExitHelp";
		System.Windows.Forms.Button button4 = this.btnExitHelp;
		size = new System.Drawing.Size(40, 38);
		button4.Size = size;
		this.btnExitHelp.TabIndex = 26;
		this.btnExitHelp.UseVisualStyleBackColor = true;
		this.btnOSK.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		System.Windows.Forms.Button button5 = this.btnOSK;
		location = new System.Drawing.Point(307, 6);
		button5.Location = location;
		this.btnOSK.Name = "btnOSK";
		System.Windows.Forms.Button button6 = this.btnOSK;
		size = new System.Drawing.Size(111, 38);
		button6.Size = size;
		this.btnOSK.TabIndex = 25;
		this.btnOSK.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
		size = new System.Drawing.Size(472, 335);
		this.ClientSize = size;
		this.Controls.Add(this.btnExitHelp);
		this.Controls.Add(this.btnOSK);
		this.Controls.Add(this.txtcustomername);
		this.Controls.Add(this.lblname);
		this.Controls.Add(this.txtcustomercode);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.btnUpdate);
		this.Controls.Add(this.txtcoments);
		this.Controls.Add(this.Label1);
		this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		this.MaximizeBox = false;
		this.MinimizeBox = false;
		this.Name = "frmCustomerComent";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Customer Information";
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void frmCustomerComent_Load(object sender, EventArgs e)
	{
		try
		{
			btnUpdate.Image = Image.FromFile(Application.StartupPath + "\\Images\\Update.ico");
			txtcustomername.Text = CustomerName;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void frmCustomerComent_KeyDown(object sender, KeyEventArgs e)
	{
	}

	private void frmCustomerComent_Load1(object sender, EventArgs e)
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
		txtcoments.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtcustomercode.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		txtcustomername.Font = new Font("Microsoft Sans Serif", 17f, FontStyle.Regular, GraphicsUnit.Point, 0);
		btnExitHelp.Image = Image.FromFile(Application.StartupPath + "\\Images\\exit_popups.jpg");
		btnOSK.Image = Image.FromFile(Application.StartupPath + "\\Images\\keyboard_popups.jpg");
		try
		{
			mobjControlList = ModUtlGlobalFunctions.GetFormSecurityControls(MyProject.Forms.frmCustomerInfo.Name);
			if (mobjControlList["btnUpdate"] == null)
			{
				btnUpdate.Enabled = false;
			}
			else
			{
				btnUpdate.Enabled = true;
			}
			string text = "";
			if (Operators.CompareString(CustomerComment, "", TextCompare: false) != 0)
			{
				text = CustomerComment;
			}
			else
			{
				DataRow dataRow = new DALReports().ReturnDataRow("select isnull(comments,'') from tblmemberinfo where shop_id='" + Conversions.ToString(CustomerShopId) + "' and member_id='" + Conversions.ToString(CustomerId) + "'");
				if (dataRow != null)
				{
					text = dataRow[0].ToString();
				}
			}
			txtcustomername.Text = CustomerName;
			txtcustomercode.Text = CustomerCode;
			txtcoments.Text = text;
			try
			{
				Con_Str = global::Utility.Utility.SymmetricEncryption.Decrypt(ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString, "f");
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception ex4 = ex3;
				Con_Str = ConfigurationManager.ConnectionStrings["CON_STR"].ConnectionString;
				ProjectData.ClearProjectError();
			}
		}
		catch (Exception ex5)
		{
			ProjectData.SetProjectError(ex5);
			Exception ex6 = ex5;
			ProjectData.ClearProjectError();
		}
	}

	private void btnUpdate_Click(object sender, EventArgs e)
	{
		object value = false;
		if (txtcoments.Text.Length > 250)
		{
			ModUtlGlobalFunctions.ShowErrorMessage("Comments cannot be more than 250 characters");
			txtcoments.Focus();
			return;
		}
		SqlConnection sqlConnection = new SqlConnection(Con_Str);
		SqlTransaction sqlTransaction = default(SqlTransaction);
		try
		{
			bool flag = false;
			try
			{
				if (!ModUtlVariables.gObjUserInfo.ShopInfo.IsReplicatedShop | (Conversions.ToDouble(global::Utility.Utility.SymmetricEncryption.Decrypt(global::Utility.Utility.GetSystemConfigurationValue("Version"), "f")) == 1.0))
				{
					flag = true;
					value = true;
				}
				else
				{
					Service service = new Service();
					flag = service.UpdateComment(CustomerId, CustomerShopId, txtcoments.Text.ToString());
					if (!flag)
					{
						MessageBox.Show("Unable to connect with server");
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				flag = false;
				MessageBox.Show("Unable to connect with server");
				ProjectData.ClearProjectError();
			}
			if (!flag)
			{
				return;
			}
			sqlConnection.Open();
			sqlTransaction = sqlConnection.BeginTransaction();
			string empty = string.Empty;
			string empty2 = string.Empty;
			object empty3 = string.Empty;
			empty2 = "update tblmemberinfo set comments='" + txtcoments.Text.ToString().Replace("'", "''") + "' where member_id=" + Conversions.ToString(CustomerId) + " and shop_id=" + Conversions.ToString(CustomerShopId) + "";
			using (SqlCommand sqlCommand = new SqlCommand(empty2))
			{
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandTimeout = 9000;
				sqlCommand.Connection = sqlConnection;
				sqlCommand.Transaction = sqlTransaction;
				sqlCommand.ExecuteNonQuery();
			}
			if (Conversions.ToBoolean(value))
			{
				string cmdText = "Insert Into tblDatalogtemp (time_stamp,sql_type,table_name,sql_statement,shop_ids,user_id,shop_id) Values (GetDate(),'UPDATE','tblMemberInfo','" + empty2.Replace("'", "''") + "',0,0,0)";
				using SqlCommand sqlCommand2 = new SqlCommand(cmdText);
				sqlCommand2.CommandType = CommandType.Text;
				sqlCommand2.CommandTimeout = 9000;
				sqlCommand2.Connection = sqlConnection;
				sqlCommand2.Transaction = sqlTransaction;
				sqlCommand2.ExecuteNonQuery();
			}
			sqlTransaction.Commit();
			Close();
		}
		catch (Exception ex3)
		{
			ProjectData.SetProjectError(ex3);
			Exception ex4 = ex3;
			MessageBox.Show(ex4.Message);
			sqlTransaction.Rollback();
			ProjectData.ClearProjectError();
		}
		finally
		{
			sqlConnection.Close();
		}
	}

	private void TextBox1_KeyDown(object sender, KeyEventArgs e)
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
			ProjectData.ClearProjectError();
		}
	}

	private void btnExitHelp_Click(object sender, EventArgs e)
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

	private void btnOSK_Click(object sender, EventArgs e)
	{
		try
		{
			object obj = "C:\\Windows\\WinSxS\\amd64_microsoft-windows-osk_31bf3856ad364e35_10.0.15063.0_none_bbd0aca592bd6ae9\\osk.exe";
			object obj2 = "C:\\windows\\system32\\osk.exe";
			if (!File.Exists(Conversions.ToString(obj)))
			{
				obj = "C:\\Windows\\winsxs\\amd64_microsoft-windows-osk_31bf3856ad364e35_6.1.7600.16385_none_06b1c513739fb828\\osk.exe";
				if (!File.Exists(Conversions.ToString(obj)))
				{
					obj = "C:\\windows\\system32\\osk.exe";
				}
			}
			object objectValue = RuntimeHelpers.GetObjectValue(Environment.Is64BitOperatingSystem ? obj : obj2);
			Type typeFromHandle = typeof(Process);
			object[] array = new object[1] { RuntimeHelpers.GetObjectValue(objectValue) };
			bool[] array2 = new bool[1] { true };
			object obj3 = NewLateBinding.LateGet(null, typeFromHandle, "Start", array, null, null, array2);
			if (array2[0])
			{
				objectValue = RuntimeHelpers.GetObjectValue(array[0]);
			}
			OSK = (Process)obj3;
			txtcoments.Focus();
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
