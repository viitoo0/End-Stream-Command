using System;

public class CPHInline
{
	public bool Execute()
	{
		CPH.SetGlobalVar("endTime", "", false);
		CPH.SendMessage("Encerramento cancelado!");
		CPH.ObsSetGdiText("Cena Contador", "Contador", "00:00:00", 0);
		return true;
	}
}
