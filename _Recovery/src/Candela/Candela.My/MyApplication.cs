using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using DAL;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using Utility;

namespace Candela.My;

[EditorBrowsable(EditorBrowsableState.Never)]
[GeneratedCode("MyTemplate", "11.0.0.0")]
internal class MyApplication : WindowsFormsApplicationBase
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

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

	[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[DebuggerHidden]
	[STAThread]
	internal static void Main(string[] Args)
	{
		try
		{
			Application.SetCompatibleTextRenderingDefault(WindowsFormsApplicationBase.UseCompatibleTextRendering);
		}
		finally
		{
		}
		MyProject.Application.Run(Args);
	}

	private void MyApplication_Startup(object sender, StartupEventArgs e)
	{
		bool flag = false;
		if (!isPOSEnabledLogin())
		{
			MyProject.Application.MainForm = MyProject.Forms.frmLogin;
		}
		else
		{
			MyProject.Application.MainForm = MyProject.Forms.frmPOSLogin;
		}
	}

	private bool isPOSEnabledLogin()
	{
		bool flag = false;
		bool result = default(bool);
		try
		{
			string cON_STR = SQLHelper.CON_STR;
			if (!cON_STR.Contains("Data Source"))
			{
				cON_STR = global::Utility.Utility.SymmetricEncryption.Decrypt(cON_STR, "f");
				SQLHelper.CON_STR = cON_STR;
			}
			object machineName = Environment.MachineName;
			string strSql = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("select IsTouchPOSEnabled from tblComputerList where computer_name = '", machineName), "' "));
			DataTable dataTable = new DAL.DALReports().GetDataTable(strSql);
			flag = Conversions.ToBoolean(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])), 0, RuntimeHelpers.GetObjectValue(dataTable.Rows[0][0])));
			result = flag;
			return result;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			flag = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	[DebuggerStepThrough]
	public MyApplication()
		: base(AuthenticationMode.Windows)
	{
		base.Startup += MyApplication_Startup;
		__ENCAddToList(this);
		IsSingleInstance = false;
		EnableVisualStyles = true;
		SaveMySettingsOnExit = true;
		ShutdownStyle = ShutdownMode.AfterMainFormCloses;
	}

	[DebuggerStepThrough]
	protected override void OnCreateMainForm()
	{
		MainForm = MyProject.Forms.frmLogin;
	}
}
