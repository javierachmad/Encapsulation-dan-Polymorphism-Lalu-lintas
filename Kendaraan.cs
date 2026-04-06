using System;

public class Kendaraan
{
	private int Kecepatan;
	private bool IsStop;

	public void SetKecepatan(int Kecepatan)
	{
		
	}
	
	public Kendaraan(bool isStop)
	{
		this.IsStop = isStop;
	}

	public virtual void Bergerak()
	{
		Console.WriteLine("Melaju");
	}

}

public class Bus: Kendaraan
{
    private static bool IsStop { get; set; }

    public Bus(bool isStop) : base(IsStop)
	{

	}

    public override void Bergerak()
    {

		Console.WriteLine("Bus maju");
    }
}