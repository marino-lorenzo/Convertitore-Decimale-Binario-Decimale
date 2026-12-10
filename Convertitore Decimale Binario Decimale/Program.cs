int[] bin = new int[8];
int dec, decR;

do
{
    Console.WriteLine("Inserire un numero decimale tra 0 e 255 compresi");
    dec = int.Parse(Console.ReadLine());
    if (dec <= 0 && dec >= 255)
    {
        Console.WriteLine("Invalido, riprovare");
    }
} while (dec <= 0 && dec >= 255);

for (int i = 1; i <= 8; i++)
{
    if (dec % 2 == 0)
    {
        bin[bin.Length - i] = 0;
    }
    else
    {
        bin[bin.Length - i] = 1;
    }
    dec /= 2;
}

for (int i = 0; i < 8; i++)
{
    Console.Write(bin[i]);
}
