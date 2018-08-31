/*
 * Created by SharpDevelop.
 * User: tob1lr
 * Date: 08.02.2006
 * Time: 16:03
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */

using System;

//namespace BOSCH_Tools
//{
	/// <summary>
	/// Description of BOSCH_Plug_In.
	/// </summary>
	public interface BOSCH_Plug_In
	{
		void SetRepository(EA.Repository Repository);
		void Run();
	}
//}
